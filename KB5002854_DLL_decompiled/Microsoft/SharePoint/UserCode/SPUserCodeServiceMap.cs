using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal class SPUserCodeServiceMap : IValidatable, IDisposable
{
	private const int OfflinePingingInterval = 30000;

	private static readonly SPUserCodeServiceMap CurrentServiceMap = new SPUserCodeServiceMap();

	private object lockObject = new object();

	private readonly List<Guid> offlineServiceInstanceIds = new List<Guid>();

	private static int ServiceInstanceLockTimeoutMs = 2000;

	private ReaderWriterLockSlim serviceInstanceLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

	private Hashtable availableServiceInstances = new Hashtable();

	private List<Guid> unavailableServiceInstanceIds = new List<Guid>();

	private bool hasBeenDisposed;

	public static SPUserCodeServiceMap Current => CurrentServiceMap;

	internal static SPUserCodeServiceMap CreateInstance(bool enableOfflinePinging)
	{
		return new SPUserCodeServiceMap(enableOfflinePinging);
	}

	private SPUserCodeServiceMap()
	{
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
		{
			TryRefreshServiceInstances();
		}
		SpawnOfflinePingingProcess();
	}

	private SPUserCodeServiceMap(bool enableOfflinePinging)
	{
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
		{
			TryRefreshServiceInstances();
		}
		if (enableOfflinePinging)
		{
			SpawnOfflinePingingProcess();
		}
	}

	public void Validate()
	{
	}

	[Conditional("DEBUG")]
	private void EnsureValid()
	{
		foreach (Guid offlineServiceInstanceId in offlineServiceInstanceIds)
		{
			_ = offlineServiceInstanceId;
		}
	}

	public ReadOnlyCollection<SPUserCodeServiceInstance> GetAvailableServiceInstances()
	{
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7177606u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeServiceMap.GetAvailableServiceInstances"))
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
			{
				List<SPUserCodeServiceInstance> copyOfAvailableServiceInstances = GetCopyOfAvailableServiceInstances();
				return copyOfAvailableServiceInstances.AsReadOnly();
			}
			lock (lockObject)
			{
				using (new ScopedValidator(this))
				{
					SPServiceInstanceDependencyCollection instances = SPUserCodeService.Local.Instances;
					List<SPUserCodeServiceInstance> list = new List<SPUserCodeServiceInstance>(instances.Count);
					foreach (SPUserCodeServiceInstance item in instances)
					{
						if (!offlineServiceInstanceIds.Contains(item.Id))
						{
							if (item.Status != SPObjectStatus.Online)
							{
								MarkServiceInstanceAsOffline(item);
							}
							else
							{
								list.Add(item);
							}
						}
					}
					return list.AsReadOnly();
				}
			}
		}
	}

	public int GetAvailableServiceInstancesCount()
	{
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
		{
			return GetCopyOfAvailableServiceInstances().Count;
		}
		return GetAvailableServiceInstances().Count;
	}

	public void MarkServiceInstanceAsOffline(SPUserCodeServiceInstance serverInstance)
	{
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
		{
			SetServiceInstanceAsUnavailable(serverInstance);
			return;
		}
		lock (lockObject)
		{
			using (new ScopedValidator(this))
			{
				if (!offlineServiceInstanceIds.Contains(serverInstance.Id))
				{
					SPUserCodeTracing.SendTraceTag(1701392437u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Marking SPUserCodeServiceInstance on server {0} as OFFLINE.", (serverInstance.Server == null) ? serverInstance.ServiceUrl : serverInstance.Server.Name);
					offlineServiceInstanceIds.Add(serverInstance.Id);
				}
			}
		}
	}

	internal void MarkServiceInstanceAsOnline(SPUserCodeServiceInstance serverInstance)
	{
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
		{
			SetServiceInstanceAsAvailable(serverInstance);
			return;
		}
		using (new ScopedValidator(this))
		{
			if (offlineServiceInstanceIds.Contains(serverInstance.Id))
			{
				SPUserCodeTracing.SendTraceTag(1701392438u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Marking SPUserCodeServiceInstance on server {0} as ONLINE: {0}", (serverInstance.Server == null) ? serverInstance.ServiceUrl : serverInstance.Server.Name);
				offlineServiceInstanceIds.Remove(serverInstance.Id);
			}
		}
	}

	private void SpawnOfflinePingingProcess()
	{
		Thread thread = new Thread(OfflinePingingProcessCallback);
		thread.Name = SPResource.GetString("UserCodeServiceOfflinePingingProcessThreadName");
		thread.IsBackground = true;
		thread.Start();
	}

	private void OfflinePingingProcessCallback()
	{
		int millisecondsTimeout = new Random().Next(30000);
		Thread.Sleep(millisecondsTimeout);
		while (true)
		{
			try
			{
				Guid guid = Guid.NewGuid();
				ULS.CorrelationCloseExistingAndStartNew(guid);
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7177607u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeServiceMap.OfflinePingingProcessCallback"))
				{
					if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
					{
						RefreshServiceInstances();
					}
					else
					{
						lock (lockObject)
						{
							foreach (SPUserCodeServiceInstance instance2 in SPUserCodeService.Local.Instances)
							{
								if (instance2.Status != SPObjectStatus.Online)
								{
									MarkServiceInstanceAsOffline(instance2);
								}
							}
						}
						List<SPUserCodeServiceInstance> list = new List<SPUserCodeServiceInstance>();
						Guid[] array;
						lock (lockObject)
						{
							array = offlineServiceInstanceIds.ToArray();
						}
						Guid[] array2 = array;
						foreach (Guid id in array2)
						{
							SPUserCodeServiceInstance instance = GetInstance(id);
							if (instance != null && instance.Status == SPObjectStatus.Online)
							{
								SPUserCodeServiceMapServer sPUserCodeServiceMapServer = new SPUserCodeServiceMapServer(instance);
								if (sPUserCodeServiceMapServer.Ping())
								{
									ULS.SendTraceTag(7177608u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Contacted user code host at server {0}. Server will be in rotation.", (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name);
									list.Add(instance);
								}
								else
								{
									ULS.SendTraceTag(7177609u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Failed to contact user code host at server {0}. Server will be taken out of rotation", (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name);
								}
							}
						}
						lock (lockObject)
						{
							using (new ScopedValidator(this))
							{
								foreach (SPUserCodeServiceInstance item in list)
								{
									MarkServiceInstanceAsOnline(item);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1802057779u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Error while detecting which SPUserCodeServiceInstances are online. Exception: {0}", ex.ToString());
			}
			Thread.Sleep(30000);
		}
	}

	private SPUserCodeServiceInstance GetInstance(Guid id)
	{
		return SPFarm.Local.GetObject(id) as SPUserCodeServiceInstance;
	}

	private List<SPUserCodeServiceInstance> GetCopyOfAvailableServiceInstances()
	{
		List<SPUserCodeServiceInstance> copyOfAvailableServiceInstances = null;
		if (TryGetCopyOfAvailableServiceInstances(out copyOfAvailableServiceInstances))
		{
			ULS.SendTraceTag(7956683u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to get a copy of the available instances timed out, so will try once more.");
			if (TryGetCopyOfAvailableServiceInstances(out copyOfAvailableServiceInstances))
			{
				ULS.SendTraceTag(7956684u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to get a copy of the available instances timed out. Will not attempt again.");
			}
		}
		return copyOfAvailableServiceInstances;
	}

	private bool TryGetCopyOfAvailableServiceInstances(out List<SPUserCodeServiceInstance> copyOfAvailableServiceInstances)
	{
		bool result = false;
		copyOfAvailableServiceInstances = new List<SPUserCodeServiceInstance>();
		if (serviceInstanceLock.TryEnterReadLock(ServiceInstanceLockTimeoutMs))
		{
			try
			{
				if (availableServiceInstances.Count != 0)
				{
					foreach (DictionaryEntry availableServiceInstance in availableServiceInstances)
					{
						copyOfAvailableServiceInstances.Add((SPUserCodeServiceInstance)availableServiceInstance.Value);
					}
				}
			}
			finally
			{
				serviceInstanceLock.ExitReadLock();
			}
		}
		else
		{
			ULS.SendTraceTag(7956685u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Reading the available user code service instances timed out while waiting on the lock ({0} miliseconds).", ServiceInstanceLockTimeoutMs);
			result = true;
		}
		return result;
	}

	private List<Guid> GetCopyOfUnavailableServiceInstanceIds()
	{
		List<Guid> copyOfUnavailableServiceInstanceIds = null;
		if (TryGetCopyOfUnavailableServiceInstanceIds(out copyOfUnavailableServiceInstanceIds))
		{
			ULS.SendTraceTag(7956686u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to get a copy of the unavailable instances timed out, so will try once more.");
			if (TryGetCopyOfUnavailableServiceInstanceIds(out copyOfUnavailableServiceInstanceIds))
			{
				ULS.SendTraceTag(7956687u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to get a copy of the unavailable instances timed out. Will not attempt again.");
			}
		}
		return copyOfUnavailableServiceInstanceIds;
	}

	private bool TryGetCopyOfUnavailableServiceInstanceIds(out List<Guid> copyOfUnavailableServiceInstanceIds)
	{
		bool result = false;
		copyOfUnavailableServiceInstanceIds = new List<Guid>();
		if (serviceInstanceLock.TryEnterReadLock(ServiceInstanceLockTimeoutMs))
		{
			try
			{
				if (unavailableServiceInstanceIds.Count != 0)
				{
					copyOfUnavailableServiceInstanceIds.AddRange(unavailableServiceInstanceIds);
				}
			}
			finally
			{
				serviceInstanceLock.ExitReadLock();
			}
		}
		else
		{
			ULS.SendTraceTag(7956688u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Reading the unavailable user code service instances timed out while waiting on the lock ({0} miliseconds).", ServiceInstanceLockTimeoutMs);
			result = true;
		}
		return result;
	}

	private void RefreshServiceInstances()
	{
		Hashtable hashtable = new Hashtable();
		bool flag = false;
		bool flag2 = false;
		List<Guid> copyOfUnavailableServiceInstanceIds = GetCopyOfUnavailableServiceInstanceIds();
		if (copyOfUnavailableServiceInstanceIds != null && copyOfUnavailableServiceInstanceIds.Count != 0)
		{
			flag = true;
		}
		SPServiceInstanceDependencyCollection instances = SPUserCodeService.Local.Instances;
		foreach (SPUserCodeServiceInstance item in instances)
		{
			if (item.Status != SPObjectStatus.Online)
			{
				continue;
			}
			bool flag3 = true;
			SPUserCodeServiceMapServer sPUserCodeServiceMapServer = new SPUserCodeServiceMapServer(item);
			if (flag && copyOfUnavailableServiceInstanceIds.Contains(item.Id))
			{
				flag3 = sPUserCodeServiceMapServer.Ping();
				if (flag3)
				{
					copyOfUnavailableServiceInstanceIds.Remove(item.Id);
					flag2 = true;
					ULS.SendTraceTag(7956689u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Contacted user code host at server {0}. Service instance will be available.", (item.Server == null) ? item.ServiceUrl : item.Server.Name);
				}
				else
				{
					ULS.SendTraceTag(7956691u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Failed to contact user code host at server {0}. Service instance will not be available", (item.Server == null) ? item.ServiceUrl : item.Server.Name);
				}
			}
			if (flag3)
			{
				hashtable.Add(item.Id, item);
			}
		}
		if (serviceInstanceLock.TryEnterWriteLock(ServiceInstanceLockTimeoutMs))
		{
			try
			{
				if (flag2)
				{
					unavailableServiceInstanceIds = copyOfUnavailableServiceInstanceIds;
				}
				availableServiceInstances = hashtable;
				return;
			}
			finally
			{
				serviceInstanceLock.ExitWriteLock();
			}
		}
		ULS.SendTraceTag(7956693u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Refreshing the user code service instance collections timed out while waiting on the lock ({0} miliseconds).", ServiceInstanceLockTimeoutMs);
	}

	private void TryRefreshServiceInstances()
	{
		try
		{
			RefreshServiceInstances();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7956695u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to refresh the user code service instances. Exception will be ignored. Exception is: {0}", ex.ToString());
		}
	}

	private void SetServiceInstanceAsAvailable(SPUserCodeServiceInstance instance)
	{
		if (TrySetServiceInstanceAsAvailable(instance))
		{
			ULS.SendTraceTag(7956697u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to mark service instance as available timed out, so will try once more.");
			if (TrySetServiceInstanceAsAvailable(instance))
			{
				ULS.SendTraceTag(7956699u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to mark service instance as available timed out. Will not attempt again.");
			}
		}
	}

	private bool TrySetServiceInstanceAsAvailable(SPUserCodeServiceInstance instance)
	{
		bool flag = false;
		if (null == instance)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7956701u, ULSCat.msoulscat_WSS_UserCode, "instance", typeof(ArgumentNullException));
		}
		if (serviceInstanceLock.TryEnterWriteLock(ServiceInstanceLockTimeoutMs))
		{
			try
			{
				unavailableServiceInstanceIds.Remove(instance.Id);
				if (!availableServiceInstances.ContainsKey(instance.Id))
				{
					availableServiceInstances.Add(instance.Id, instance);
				}
			}
			finally
			{
				serviceInstanceLock.ExitWriteLock();
			}
		}
		else
		{
			ULS.SendTraceTag(7956703u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Adding an instance to the available user code service instance collection timed out while waiting on the lock ({0} miliseconds).", ServiceInstanceLockTimeoutMs);
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(7956705u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully marked SPUserCodeServiceInstance on server {0} as available.", (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name);
		}
		else
		{
			ULS.SendTraceTag(7956707u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to mark SPUserCodeServiceInstance on server {0} as available.", (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name);
		}
		return flag;
	}

	private void SetServiceInstanceAsUnavailable(SPUserCodeServiceInstance instance)
	{
		if (TrySetServiceInstanceAsUnavailable(instance))
		{
			ULS.SendTraceTag(7958529u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to mark service instance as unavailable timed out, so will try once more.");
			if (TrySetServiceInstanceAsUnavailable(instance))
			{
				ULS.SendTraceTag(7958531u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to mark service instance as unavailable timed out. Will not attempt again.");
			}
		}
	}

	private bool TrySetServiceInstanceAsUnavailable(SPUserCodeServiceInstance instance)
	{
		bool flag = false;
		if (null == instance)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7958533u, ULSCat.msoulscat_WSS_UserCode, "instance", typeof(ArgumentNullException));
		}
		if (serviceInstanceLock.TryEnterWriteLock(ServiceInstanceLockTimeoutMs))
		{
			try
			{
				if (!unavailableServiceInstanceIds.Contains(instance.Id))
				{
					unavailableServiceInstanceIds.Add(instance.Id);
				}
				availableServiceInstances.Remove(instance.Id);
			}
			finally
			{
				serviceInstanceLock.ExitWriteLock();
			}
		}
		else
		{
			flag = true;
			ULS.SendTraceTag(7958535u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Removing an instance from the user code service instance collections timed out while waiting on the lock ({0} miliseconds).", ServiceInstanceLockTimeoutMs);
		}
		if (!flag)
		{
			ULS.SendTraceTag(7958537u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully marked SPUserCodeServiceInstance on server {0} as unavailable.", (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name);
		}
		else
		{
			ULS.SendTraceTag(7958539u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to mark SPUserCodeServiceInstance on server {0} as unavailable.", (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name);
		}
		return flag;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!hasBeenDisposed)
		{
			if (serviceInstanceLock != null)
			{
				serviceInstanceLock.Dispose();
				serviceInstanceLock = null;
			}
			hasBeenDisposed = true;
		}
	}

	internal SPUserCodeServiceInstance TryGetLocalUserCodeServiceInstance()
	{
		try
		{
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(9209620u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeServiceMap.TryGetLocalUserCodeServiceInstance"))
			{
				SPUserCodeServiceInstance local = SPUserCodeServiceInstance.Local;
				if (IsServiceInstanceAvailable(local))
				{
					ULS.SendTraceTag(9209621u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Found local SPUserCodeServiceInstance for this server.");
					return local;
				}
				ULS.SendTraceTag(9209622u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "The local SPUserCodeServiceInstance for this server is unavailable or is not provisioned.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9209623u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Error when finding the local SPUserCodeServiceInstance for this server. Exception will be ignored and operation will continue. Exception was: {0}", ex.ToString());
		}
		return null;
	}

	private bool IsServiceInstanceAvailable(SPUserCodeServiceInstance instance)
	{
		if (null == instance)
		{
			ULS.SendTraceTag(9209624u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "The SPUserCodeServiceInstance is null. The service instance is not provisioned on the server.");
			return false;
		}
		if (instance.Status != SPObjectStatus.Online)
		{
			ULS.SendTraceTag(9209625u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "The status for the SPUserCodeServiceInstance on server {0} is not Online. Status is {1}.", instance.Server.Name, instance.Status);
			return false;
		}
		if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer))
		{
			List<Guid> copyOfUnavailableServiceInstanceIds = GetCopyOfUnavailableServiceInstanceIds();
			if (copyOfUnavailableServiceInstanceIds == null || copyOfUnavailableServiceInstanceIds.Count == 0)
			{
				return true;
			}
			if (copyOfUnavailableServiceInstanceIds.Contains(instance.Id))
			{
				return false;
			}
			return true;
		}
		lock (lockObject)
		{
			if (offlineServiceInstanceIds.Contains(instance.Id))
			{
				return false;
			}
			return true;
		}
	}
}
