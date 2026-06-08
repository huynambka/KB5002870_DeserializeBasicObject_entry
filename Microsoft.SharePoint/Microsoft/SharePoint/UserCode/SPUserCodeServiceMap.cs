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

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F31 RID: 7985
	internal class SPUserCodeServiceMap : IValidatable, IDisposable
	{
		// Token: 0x17005F78 RID: 24440
		// (get) Token: 0x06013C76 RID: 81014 RVA: 0x007AC698 File Offset: 0x007AA898
		public static SPUserCodeServiceMap Current
		{
			get
			{
				return SPUserCodeServiceMap.CurrentServiceMap;
			}
		}

		// Token: 0x06013C77 RID: 81015 RVA: 0x007AC69F File Offset: 0x007AA89F
		internal static SPUserCodeServiceMap CreateInstance(bool enableOfflinePinging)
		{
			return new SPUserCodeServiceMap(enableOfflinePinging);
		}

		// Token: 0x06013C78 RID: 81016 RVA: 0x007AC6A8 File Offset: 0x007AA8A8
		private SPUserCodeServiceMap()
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
			{
				this.TryRefreshServiceInstances();
			}
			this.SpawnOfflinePingingProcess();
		}

		// Token: 0x06013C79 RID: 81017 RVA: 0x007AC70C File Offset: 0x007AA90C
		private SPUserCodeServiceMap(bool enableOfflinePinging)
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
			{
				this.TryRefreshServiceInstances();
			}
			if (enableOfflinePinging)
			{
				this.SpawnOfflinePingingProcess();
			}
		}

		// Token: 0x06013C7A RID: 81018 RVA: 0x007AC773 File Offset: 0x007AA973
		public void Validate()
		{
		}

		// Token: 0x06013C7B RID: 81019 RVA: 0x007AC778 File Offset: 0x007AA978
		[Conditional("DEBUG")]
		private void EnsureValid()
		{
			foreach (Guid guid in this.offlineServiceInstanceIds)
			{
			}
		}

		// Token: 0x06013C7C RID: 81020 RVA: 0x007AC7C4 File Offset: 0x007AA9C4
		public ReadOnlyCollection<SPUserCodeServiceInstance> GetAvailableServiceInstances()
		{
			ReadOnlyCollection<SPUserCodeServiceInstance> readOnlyCollection;
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7177606U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeServiceMap.GetAvailableServiceInstances"))
			{
				if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
				{
					List<SPUserCodeServiceInstance> copyOfAvailableServiceInstances = this.GetCopyOfAvailableServiceInstances();
					readOnlyCollection = copyOfAvailableServiceInstances.AsReadOnly();
				}
				else
				{
					lock (this.lockObject)
					{
						using (new ScopedValidator(this))
						{
							SPServiceInstanceDependencyCollection instances = SPUserCodeService.Local.Instances;
							List<SPUserCodeServiceInstance> list = new List<SPUserCodeServiceInstance>(instances.Count);
							foreach (SPServiceInstance spserviceInstance in instances)
							{
								SPUserCodeServiceInstance spuserCodeServiceInstance = (SPUserCodeServiceInstance)spserviceInstance;
								if (!this.offlineServiceInstanceIds.Contains(spuserCodeServiceInstance.Id))
								{
									if (spuserCodeServiceInstance.Status != SPObjectStatus.Online)
									{
										this.MarkServiceInstanceAsOffline(spuserCodeServiceInstance);
									}
									else
									{
										list.Add(spuserCodeServiceInstance);
									}
								}
							}
							readOnlyCollection = list.AsReadOnly();
						}
					}
				}
			}
			return readOnlyCollection;
		}

		// Token: 0x06013C7D RID: 81021 RVA: 0x007AC900 File Offset: 0x007AAB00
		public int GetAvailableServiceInstancesCount()
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
			{
				return this.GetCopyOfAvailableServiceInstances().Count;
			}
			return this.GetAvailableServiceInstances().Count;
		}

		// Token: 0x06013C7E RID: 81022 RVA: 0x007AC928 File Offset: 0x007AAB28
		public void MarkServiceInstanceAsOffline(SPUserCodeServiceInstance serverInstance)
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
			{
				this.SetServiceInstanceAsUnavailable(serverInstance);
				return;
			}
			lock (this.lockObject)
			{
				using (new ScopedValidator(this))
				{
					if (!this.offlineServiceInstanceIds.Contains(serverInstance.Id))
					{
						SPUserCodeTracing.SendTraceTag(1701392437U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Marking SPUserCodeServiceInstance on server {0} as OFFLINE.", new object[] { (serverInstance.Server == null) ? serverInstance.ServiceUrl : serverInstance.Server.Name });
						this.offlineServiceInstanceIds.Add(serverInstance.Id);
					}
				}
			}
		}

		// Token: 0x06013C7F RID: 81023 RVA: 0x007AC9FC File Offset: 0x007AABFC
		internal void MarkServiceInstanceAsOnline(SPUserCodeServiceInstance serverInstance)
		{
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
			{
				this.SetServiceInstanceAsAvailable(serverInstance);
				return;
			}
			using (new ScopedValidator(this))
			{
				if (this.offlineServiceInstanceIds.Contains(serverInstance.Id))
				{
					SPUserCodeTracing.SendTraceTag(1701392438U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Marking SPUserCodeServiceInstance on server {0} as ONLINE: {0}", new object[] { (serverInstance.Server == null) ? serverInstance.ServiceUrl : serverInstance.Server.Name });
					this.offlineServiceInstanceIds.Remove(serverInstance.Id);
				}
			}
		}

		// Token: 0x06013C80 RID: 81024 RVA: 0x007ACAA8 File Offset: 0x007AACA8
		private void SpawnOfflinePingingProcess()
		{
			new Thread(new ThreadStart(this.OfflinePingingProcessCallback))
			{
				Name = SPResource.GetString("UserCodeServiceOfflinePingingProcessThreadName", new object[0]),
				IsBackground = true
			}.Start();
		}

		// Token: 0x06013C81 RID: 81025 RVA: 0x007ACAEC File Offset: 0x007AACEC
		private void OfflinePingingProcessCallback()
		{
			int num = new Random().Next(30000);
			Thread.Sleep(num);
			for (;;)
			{
				try
				{
					Guid guid = Guid.NewGuid();
					ULS.CorrelationCloseExistingAndStartNew(guid);
					using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7177607U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeServiceMap.OfflinePingingProcessCallback"))
					{
						if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
						{
							this.RefreshServiceInstances();
						}
						else
						{
							lock (this.lockObject)
							{
								foreach (SPServiceInstance spserviceInstance in SPUserCodeService.Local.Instances)
								{
									SPUserCodeServiceInstance spuserCodeServiceInstance = (SPUserCodeServiceInstance)spserviceInstance;
									if (spuserCodeServiceInstance.Status != SPObjectStatus.Online)
									{
										this.MarkServiceInstanceAsOffline(spuserCodeServiceInstance);
									}
								}
							}
							List<SPUserCodeServiceInstance> list = new List<SPUserCodeServiceInstance>();
							Guid[] array;
							lock (this.lockObject)
							{
								array = this.offlineServiceInstanceIds.ToArray();
							}
							foreach (Guid guid2 in array)
							{
								SPUserCodeServiceInstance instance = this.GetInstance(guid2);
								if (instance != null && instance.Status == SPObjectStatus.Online)
								{
									SPUserCodeServiceMapServer spuserCodeServiceMapServer = new SPUserCodeServiceMapServer(instance);
									if (spuserCodeServiceMapServer.Ping())
									{
										ULS.SendTraceTag(7177608U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Contacted user code host at server {0}. Server will be in rotation.", new object[] { (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name });
										list.Add(instance);
									}
									else
									{
										ULS.SendTraceTag(7177609U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Failed to contact user code host at server {0}. Server will be taken out of rotation", new object[] { (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name });
									}
								}
							}
							lock (this.lockObject)
							{
								using (new ScopedValidator(this))
								{
									foreach (SPUserCodeServiceInstance spuserCodeServiceInstance2 in list)
									{
										this.MarkServiceInstanceAsOnline(spuserCodeServiceInstance2);
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1802057779U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Error while detecting which SPUserCodeServiceInstances are online. Exception: {0}", new object[] { ex.ToString() });
				}
				Thread.Sleep(30000);
			}
		}

		// Token: 0x06013C82 RID: 81026 RVA: 0x007ACE64 File Offset: 0x007AB064
		private SPUserCodeServiceInstance GetInstance(Guid id)
		{
			return SPFarm.Local.GetObject(id) as SPUserCodeServiceInstance;
		}

		// Token: 0x06013C83 RID: 81027 RVA: 0x007ACE78 File Offset: 0x007AB078
		private List<SPUserCodeServiceInstance> GetCopyOfAvailableServiceInstances()
		{
			List<SPUserCodeServiceInstance> list = null;
			bool flag = this.TryGetCopyOfAvailableServiceInstances(out list);
			if (flag)
			{
				ULS.SendTraceTag(7956683U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to get a copy of the available instances timed out, so will try once more.");
				flag = this.TryGetCopyOfAvailableServiceInstances(out list);
				if (flag)
				{
					ULS.SendTraceTag(7956684U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to get a copy of the available instances timed out. Will not attempt again.");
				}
			}
			return list;
		}

		// Token: 0x06013C84 RID: 81028 RVA: 0x007ACECC File Offset: 0x007AB0CC
		private bool TryGetCopyOfAvailableServiceInstances(out List<SPUserCodeServiceInstance> copyOfAvailableServiceInstances)
		{
			bool flag = false;
			copyOfAvailableServiceInstances = new List<SPUserCodeServiceInstance>();
			if (this.serviceInstanceLock.TryEnterReadLock(SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs))
			{
				try
				{
					if (this.availableServiceInstances.Count != 0)
					{
						foreach (object obj in this.availableServiceInstances)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							copyOfAvailableServiceInstances.Add((SPUserCodeServiceInstance)dictionaryEntry.Value);
						}
					}
					return flag;
				}
				finally
				{
					this.serviceInstanceLock.ExitReadLock();
				}
			}
			ULS.SendTraceTag(7956685U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Reading the available user code service instances timed out while waiting on the lock ({0} miliseconds).", new object[] { SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs });
			flag = true;
			return flag;
		}

		// Token: 0x06013C85 RID: 81029 RVA: 0x007ACFA4 File Offset: 0x007AB1A4
		private List<Guid> GetCopyOfUnavailableServiceInstanceIds()
		{
			List<Guid> list = null;
			bool flag = this.TryGetCopyOfUnavailableServiceInstanceIds(out list);
			if (flag)
			{
				ULS.SendTraceTag(7956686U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to get a copy of the unavailable instances timed out, so will try once more.");
				flag = this.TryGetCopyOfUnavailableServiceInstanceIds(out list);
				if (flag)
				{
					ULS.SendTraceTag(7956687U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to get a copy of the unavailable instances timed out. Will not attempt again.");
				}
			}
			return list;
		}

		// Token: 0x06013C86 RID: 81030 RVA: 0x007ACFF8 File Offset: 0x007AB1F8
		private bool TryGetCopyOfUnavailableServiceInstanceIds(out List<Guid> copyOfUnavailableServiceInstanceIds)
		{
			bool flag = false;
			copyOfUnavailableServiceInstanceIds = new List<Guid>();
			if (this.serviceInstanceLock.TryEnterReadLock(SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs))
			{
				try
				{
					if (this.unavailableServiceInstanceIds.Count != 0)
					{
						copyOfUnavailableServiceInstanceIds.AddRange(this.unavailableServiceInstanceIds);
					}
					return flag;
				}
				finally
				{
					this.serviceInstanceLock.ExitReadLock();
				}
			}
			ULS.SendTraceTag(7956688U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Reading the unavailable user code service instances timed out while waiting on the lock ({0} miliseconds).", new object[] { SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs });
			flag = true;
			return flag;
		}

		// Token: 0x06013C87 RID: 81031 RVA: 0x007AD088 File Offset: 0x007AB288
		private void RefreshServiceInstances()
		{
			Hashtable hashtable = new Hashtable();
			bool flag = false;
			bool flag2 = false;
			List<Guid> copyOfUnavailableServiceInstanceIds = this.GetCopyOfUnavailableServiceInstanceIds();
			if (copyOfUnavailableServiceInstanceIds != null && copyOfUnavailableServiceInstanceIds.Count != 0)
			{
				flag = true;
			}
			SPServiceInstanceDependencyCollection instances = SPUserCodeService.Local.Instances;
			foreach (SPServiceInstance spserviceInstance in instances)
			{
				SPUserCodeServiceInstance spuserCodeServiceInstance = (SPUserCodeServiceInstance)spserviceInstance;
				if (spuserCodeServiceInstance.Status == SPObjectStatus.Online)
				{
					bool flag3 = true;
					SPUserCodeServiceMapServer spuserCodeServiceMapServer = new SPUserCodeServiceMapServer(spuserCodeServiceInstance);
					if (flag && copyOfUnavailableServiceInstanceIds.Contains(spuserCodeServiceInstance.Id))
					{
						flag3 = spuserCodeServiceMapServer.Ping();
						if (flag3)
						{
							copyOfUnavailableServiceInstanceIds.Remove(spuserCodeServiceInstance.Id);
							flag2 = true;
							ULS.SendTraceTag(7956689U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Contacted user code host at server {0}. Service instance will be available.", new object[] { (spuserCodeServiceInstance.Server == null) ? spuserCodeServiceInstance.ServiceUrl : spuserCodeServiceInstance.Server.Name });
						}
						else
						{
							ULS.SendTraceTag(7956691U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Failed to contact user code host at server {0}. Service instance will not be available", new object[] { (spuserCodeServiceInstance.Server == null) ? spuserCodeServiceInstance.ServiceUrl : spuserCodeServiceInstance.Server.Name });
						}
					}
					if (flag3)
					{
						hashtable.Add(spuserCodeServiceInstance.Id, spuserCodeServiceInstance);
					}
				}
			}
			if (this.serviceInstanceLock.TryEnterWriteLock(SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs))
			{
				try
				{
					if (flag2)
					{
						this.unavailableServiceInstanceIds = copyOfUnavailableServiceInstanceIds;
					}
					this.availableServiceInstances = hashtable;
					return;
				}
				finally
				{
					this.serviceInstanceLock.ExitWriteLock();
				}
			}
			ULS.SendTraceTag(7956693U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Refreshing the user code service instance collections timed out while waiting on the lock ({0} miliseconds).", new object[] { SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs });
		}

		// Token: 0x06013C88 RID: 81032 RVA: 0x007AD280 File Offset: 0x007AB480
		private void TryRefreshServiceInstances()
		{
			try
			{
				this.RefreshServiceInstances();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7956695U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to refresh the user code service instances. Exception will be ignored. Exception is: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013C89 RID: 81033 RVA: 0x007AD2D0 File Offset: 0x007AB4D0
		private void SetServiceInstanceAsAvailable(SPUserCodeServiceInstance instance)
		{
			bool flag = this.TrySetServiceInstanceAsAvailable(instance);
			if (flag)
			{
				ULS.SendTraceTag(7956697U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to mark service instance as available timed out, so will try once more.");
				flag = this.TrySetServiceInstanceAsAvailable(instance);
				if (flag)
				{
					ULS.SendTraceTag(7956699U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to mark service instance as available timed out. Will not attempt again.");
				}
			}
		}

		// Token: 0x06013C8A RID: 81034 RVA: 0x007AD320 File Offset: 0x007AB520
		private bool TrySetServiceInstanceAsAvailable(SPUserCodeServiceInstance instance)
		{
			bool flag = false;
			if (null == instance)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7956701U, ULSCat.msoulscat_WSS_UserCode, "instance", typeof(ArgumentNullException));
			}
			if (this.serviceInstanceLock.TryEnterWriteLock(SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs))
			{
				try
				{
					this.unavailableServiceInstanceIds.Remove(instance.Id);
					if (!this.availableServiceInstances.ContainsKey(instance.Id))
					{
						this.availableServiceInstances.Add(instance.Id, instance);
					}
					goto IL_00B7;
				}
				finally
				{
					this.serviceInstanceLock.ExitWriteLock();
				}
			}
			ULS.SendTraceTag(7956703U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Adding an instance to the available user code service instance collection timed out while waiting on the lock ({0} miliseconds).", new object[] { SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs });
			flag = true;
			IL_00B7:
			if (!flag)
			{
				ULS.SendTraceTag(7956705U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully marked SPUserCodeServiceInstance on server {0} as available.", new object[] { (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name });
			}
			else
			{
				ULS.SendTraceTag(7956707U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to mark SPUserCodeServiceInstance on server {0} as available.", new object[] { (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name });
			}
			return flag;
		}

		// Token: 0x06013C8B RID: 81035 RVA: 0x007AD480 File Offset: 0x007AB680
		private void SetServiceInstanceAsUnavailable(SPUserCodeServiceInstance instance)
		{
			bool flag = this.TrySetServiceInstanceAsUnavailable(instance);
			if (flag)
			{
				ULS.SendTraceTag(7958529U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "First attempt to mark service instance as unavailable timed out, so will try once more.");
				flag = this.TrySetServiceInstanceAsUnavailable(instance);
				if (flag)
				{
					ULS.SendTraceTag(7958531U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Second attempt to mark service instance as unavailable timed out. Will not attempt again.");
				}
			}
		}

		// Token: 0x06013C8C RID: 81036 RVA: 0x007AD4D0 File Offset: 0x007AB6D0
		private bool TrySetServiceInstanceAsUnavailable(SPUserCodeServiceInstance instance)
		{
			bool flag = false;
			if (null == instance)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7958533U, ULSCat.msoulscat_WSS_UserCode, "instance", typeof(ArgumentNullException));
			}
			if (this.serviceInstanceLock.TryEnterWriteLock(SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs))
			{
				try
				{
					if (!this.unavailableServiceInstanceIds.Contains(instance.Id))
					{
						this.unavailableServiceInstanceIds.Add(instance.Id);
					}
					this.availableServiceInstances.Remove(instance.Id);
					goto IL_00B0;
				}
				finally
				{
					this.serviceInstanceLock.ExitWriteLock();
				}
			}
			flag = true;
			ULS.SendTraceTag(7958535U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Removing an instance from the user code service instance collections timed out while waiting on the lock ({0} miliseconds).", new object[] { SPUserCodeServiceMap.ServiceInstanceLockTimeoutMs });
			IL_00B0:
			if (!flag)
			{
				ULS.SendTraceTag(7958537U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully marked SPUserCodeServiceInstance on server {0} as unavailable.", new object[] { (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name });
			}
			else
			{
				ULS.SendTraceTag(7958539U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to mark SPUserCodeServiceInstance on server {0} as unavailable.", new object[] { (instance.Server == null) ? instance.ServiceUrl : instance.Server.Name });
			}
			return flag;
		}

		// Token: 0x06013C8D RID: 81037 RVA: 0x007AD628 File Offset: 0x007AB828
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06013C8E RID: 81038 RVA: 0x007AD637 File Offset: 0x007AB837
		protected virtual void Dispose(bool disposing)
		{
			if (this.hasBeenDisposed)
			{
				return;
			}
			if (this.serviceInstanceLock != null)
			{
				this.serviceInstanceLock.Dispose();
				this.serviceInstanceLock = null;
			}
			this.hasBeenDisposed = true;
		}

		// Token: 0x06013C8F RID: 81039 RVA: 0x007AD664 File Offset: 0x007AB864
		internal SPUserCodeServiceInstance TryGetLocalUserCodeServiceInstance()
		{
			try
			{
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(9209620U), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUserCodeServiceMap.TryGetLocalUserCodeServiceInstance"))
				{
					SPUserCodeServiceInstance local = SPUserCodeServiceInstance.Local;
					if (this.IsServiceInstanceAvailable(local))
					{
						ULS.SendTraceTag(9209621U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Found local SPUserCodeServiceInstance for this server.");
						return local;
					}
					ULS.SendTraceTag(9209622U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "The local SPUserCodeServiceInstance for this server is unavailable or is not provisioned.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9209623U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Error when finding the local SPUserCodeServiceInstance for this server. Exception will be ignored and operation will continue. Exception was: {0}", new object[] { ex.ToString() });
			}
			return null;
		}

		// Token: 0x06013C90 RID: 81040 RVA: 0x007AD728 File Offset: 0x007AB928
		private bool IsServiceInstanceAvailable(SPUserCodeServiceInstance instance)
		{
			if (null == instance)
			{
				ULS.SendTraceTag(9209624U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "The SPUserCodeServiceInstance is null. The service instance is not provisioned on the server.");
				return false;
			}
			if (instance.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(9209625U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "The status for the SPUserCodeServiceInstance on server {0} is not Online. Status is {1}.", new object[]
				{
					instance.Server.Name,
					instance.Status
				});
				return false;
			}
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.SandboxLoadBalancer, null))
			{
				List<Guid> copyOfUnavailableServiceInstanceIds = this.GetCopyOfUnavailableServiceInstanceIds();
				return copyOfUnavailableServiceInstanceIds == null || copyOfUnavailableServiceInstanceIds.Count == 0 || !copyOfUnavailableServiceInstanceIds.Contains(instance.Id);
			}
			bool flag2;
			lock (this.lockObject)
			{
				if (this.offlineServiceInstanceIds.Contains(instance.Id))
				{
					flag2 = false;
				}
				else
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x0400CF31 RID: 53041
		private const int OfflinePingingInterval = 30000;

		// Token: 0x0400CF32 RID: 53042
		private static readonly SPUserCodeServiceMap CurrentServiceMap = new SPUserCodeServiceMap();

		// Token: 0x0400CF33 RID: 53043
		private object lockObject = new object();

		// Token: 0x0400CF34 RID: 53044
		private readonly List<Guid> offlineServiceInstanceIds = new List<Guid>();

		// Token: 0x0400CF35 RID: 53045
		private static int ServiceInstanceLockTimeoutMs = 2000;

		// Token: 0x0400CF36 RID: 53046
		private ReaderWriterLockSlim serviceInstanceLock = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);

		// Token: 0x0400CF37 RID: 53047
		private Hashtable availableServiceInstances = new Hashtable();

		// Token: 0x0400CF38 RID: 53048
		private List<Guid> unavailableServiceInstanceIds = new List<Guid>();

		// Token: 0x0400CF39 RID: 53049
		private bool hasBeenDisposed;
	}
}
