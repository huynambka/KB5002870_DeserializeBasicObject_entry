using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class LobSystemInstanceRuntime
{
	private static LobSystemInstanceRuntime instance;

	private static object sync = new object();

	public static LobSystemInstanceRuntime Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new LobSystemInstanceRuntime();
					}
				}
			}
			return instance;
		}
	}

	protected LobSystemInstanceRuntime()
	{
	}

	public void OpenConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
	{
		//IL_0014: Expected O, but got Unknown
		EnsureSystemTypeIsEnabled(thisLobSystemInstance);
		try
		{
			OpenConnectionInternal(thisLobSystemInstance, threadConnectionDictionary);
		}
		catch (SsoAuthenticationException ex)
		{
			SsoAuthenticationException ex2 = ex;
			bool flag = false;
			INamedPropertyDictionary properties = ((IMetadataObject)thisLobSystemInstance).GetProperties();
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SsoProviderImplementation"))
			{
				ULS.SendTraceTag(1714971749u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Handling SSO AuthenticationException since SSO Provider is available for LobSystemInstance '" + ((IMetadataStruct)thisLobSystemInstance).Name + "'");
				ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(properties, "SsoProviderImplementation");
				try
				{
					ssoProvider.DeleteCredentials(ex2.TargetApplication);
					ULS.SendTraceTag(1714971750u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted SSO credentials");
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1714971751u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Delete credentials failed: " + ex3.ToString());
					flag = true;
				}
				if (flag)
				{
					throw;
				}
				ULS.SendTraceTag(1714971752u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retrying OpenConnection on LobSystemInstance '" + ((IMetadataStruct)thisLobSystemInstance).Name + "' after deleting credentials.");
				OpenConnectionInternal(thisLobSystemInstance, threadConnectionDictionary);
				return;
			}
			throw;
		}
	}

	private void OpenConnectionInternal(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		lock (threadConnectionDictionary)
		{
			if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs0"));
			}
			ULS.SendTraceTag(1714971753u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opening connection to SystemInstance: " + ((IMetadataStruct)thisLobSystemInstance).Name);
			try
			{
				object connection = ConnectionManagerFactory.Value.GetConnectionManager(thisLobSystemInstance).GetConnection();
				threadConnectionDictionary[Thread.CurrentThread] = connection;
			}
			catch (InvalidCredentialException ex)
			{
				throw new AuthenticationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_LobAccessDenied"), (Exception)ex);
			}
			catch (AuthenticationException ex2)
			{
				throw new AuthenticationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_LobAccessDenied"), (Exception)ex2);
			}
		}
	}

	public void AssociateConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary, object connection)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		lock (threadConnectionDictionary)
		{
			if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs0"));
			}
			ULS.SendTraceTag(1714971754u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opening connection to SystemInstance: " + ((IMetadataStruct)thisLobSystemInstance).Name);
			threadConnectionDictionary[Thread.CurrentThread] = connection;
		}
	}

	public object GetCurrentConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
	{
		lock (threadConnectionDictionary)
		{
			ULS.SendTraceTag(1714971755u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Checking for current connection to SystemInstance: " + ((IMetadataStruct)thisLobSystemInstance).Name);
			if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				return threadConnectionDictionary[Thread.CurrentThread];
			}
			return null;
		}
	}

	public void CloseConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		lock (threadConnectionDictionary)
		{
			if (!threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs1"));
			}
			ULS.SendTraceTag(1714971756u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing connection to SystemInstance: " + ((IMetadataStruct)thisLobSystemInstance).Name);
			object obj = threadConnectionDictionary[Thread.CurrentThread];
			ConnectionManagerFactory.Value.GetConnectionManager(thisLobSystemInstance).CloseConnection(obj);
			threadConnectionDictionary.Remove(Thread.CurrentThread);
		}
	}

	public void DisassociateConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		lock (threadConnectionDictionary)
		{
			if (!threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs1"));
			}
			ULS.SendTraceTag(1714971757u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing connection to SystemInstance: " + ((IMetadataStruct)thisLobSystemInstance).Name);
			_ = threadConnectionDictionary[Thread.CurrentThread];
			threadConnectionDictionary.Remove(Thread.CurrentThread);
		}
	}

	public void FlushConnections(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
	{
		ConnectionManagerFactory.Value.GetConnectionManager(thisLobSystemInstance).FlushConnections();
	}

	internal static void EnsureSystemTypeIsEnabled(ILobSystemInstance lobSystemInstance)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (lobSystemInstance.GetLobSystem().Catalog is DatabaseBackedMetadataCatalog { ServiceApplicationProxy: var serviceApplicationProxy })
		{
			SystemType systemType = ((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType;
			if (!serviceApplicationProxy.IsSystemTypeEnabled(systemType))
			{
				ULS.SendTraceTag(402002u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Execution of SystemType '{0}' is disabled. SystemType '{0}' can be enabled by executing the method 'EnableSystemType' on BdcServiceApplicationProxy in SharePoint Management Shell. Sample script to enable SystemType '{0}': $proxy=Get-SPServiceApplicationProxy | where {2}$_ -match \"{1}\"{3}; $proxy.EnableSystemType(\"{0}\", $true) Recycling of IIS (on all SharePoint machines within the farm) is required for this command to take effect.", systemType, serviceApplicationProxy.Name, "{", "}");
				throw new InvalidOperationException();
			}
		}
	}

	internal static void EnsureBdcIsUnPartitioned(ILobSystemInstance lobSystemInstance)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (lobSystemInstance.GetLobSystem().Catalog is DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog)
		{
			SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions(databaseBackedMetadataCatalog.ServiceApplicationProxy);
			if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription || databaseBackedMetadataCatalog.PartitionId != SPServiceApplicationUtilities.DefaultPartitionId)
			{
				ULS.SendTraceTag(402003u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "BDC is in partitioned mode. Execution of SystemType '{0}' is not allowed in partitioned mode.", ((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType);
				throw new InvalidOperationException();
			}
		}
	}
}
