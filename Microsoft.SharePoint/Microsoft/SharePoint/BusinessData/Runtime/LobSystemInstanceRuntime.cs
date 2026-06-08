using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003710 RID: 14096
	internal class LobSystemInstanceRuntime
	{
		// Token: 0x060209C1 RID: 133569 RVA: 0x00B535D0 File Offset: 0x00B517D0
		protected LobSystemInstanceRuntime()
		{
		}

		// Token: 0x1700A62A RID: 42538
		// (get) Token: 0x060209C2 RID: 133570 RVA: 0x00B535D8 File Offset: 0x00B517D8
		public static LobSystemInstanceRuntime Instance
		{
			get
			{
				if (LobSystemInstanceRuntime.instance == null)
				{
					lock (LobSystemInstanceRuntime.sync)
					{
						if (LobSystemInstanceRuntime.instance == null)
						{
							LobSystemInstanceRuntime.instance = new LobSystemInstanceRuntime();
						}
					}
				}
				return LobSystemInstanceRuntime.instance;
			}
		}

		// Token: 0x060209C3 RID: 133571 RVA: 0x00B53630 File Offset: 0x00B51830
		public void OpenConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
		{
			LobSystemInstanceRuntime.EnsureSystemTypeIsEnabled(thisLobSystemInstance);
			try
			{
				this.OpenConnectionInternal(thisLobSystemInstance, threadConnectionDictionary);
			}
			catch (SsoAuthenticationException ex)
			{
				bool flag = false;
				INamedPropertyDictionary properties = thisLobSystemInstance.GetProperties();
				if (!properties.ContainsKey("SsoProviderImplementation"))
				{
					throw;
				}
				ULS.SendTraceTag(1714971749U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Handling SSO AuthenticationException since SSO Provider is available for LobSystemInstance '" + thisLobSystemInstance.Name + "'");
				ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(properties, "SsoProviderImplementation");
				try
				{
					ssoProvider.DeleteCredentials(ex.TargetApplication);
					ULS.SendTraceTag(1714971750U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted SSO credentials");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1714971751U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Delete credentials failed: " + ex2.ToString());
					flag = true;
				}
				if (flag)
				{
					throw;
				}
				ULS.SendTraceTag(1714971752U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retrying OpenConnection on LobSystemInstance '" + thisLobSystemInstance.Name + "' after deleting credentials.");
				this.OpenConnectionInternal(thisLobSystemInstance, threadConnectionDictionary);
			}
		}

		// Token: 0x060209C4 RID: 133572 RVA: 0x00B53740 File Offset: 0x00B51940
		private void OpenConnectionInternal(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
		{
			lock (threadConnectionDictionary)
			{
				if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
				{
					throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs0"));
				}
				ULS.SendTraceTag(1714971753U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opening connection to SystemInstance: " + thisLobSystemInstance.Name);
				try
				{
					object connection = ConnectionManagerFactory.Value.GetConnectionManager(thisLobSystemInstance).GetConnection();
					threadConnectionDictionary[Thread.CurrentThread] = connection;
				}
				catch (InvalidCredentialException ex)
				{
					throw new Microsoft.BusinessData.Runtime.AuthenticationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_LobAccessDenied"), ex);
				}
				catch (global::System.Security.Authentication.AuthenticationException ex2)
				{
					throw new Microsoft.BusinessData.Runtime.AuthenticationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_LobAccessDenied"), ex2);
				}
			}
		}

		// Token: 0x060209C5 RID: 133573 RVA: 0x00B53820 File Offset: 0x00B51A20
		public void AssociateConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary, object connection)
		{
			lock (threadConnectionDictionary)
			{
				if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
				{
					throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs0"));
				}
				ULS.SendTraceTag(1714971754U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opening connection to SystemInstance: " + thisLobSystemInstance.Name);
				threadConnectionDictionary[Thread.CurrentThread] = connection;
			}
		}

		// Token: 0x060209C6 RID: 133574 RVA: 0x00B538A4 File Offset: 0x00B51AA4
		public object GetCurrentConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
		{
			object obj;
			lock (threadConnectionDictionary)
			{
				ULS.SendTraceTag(1714971755U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Checking for current connection to SystemInstance: " + thisLobSystemInstance.Name);
				if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
				{
					obj = threadConnectionDictionary[Thread.CurrentThread];
				}
				else
				{
					obj = null;
				}
			}
			return obj;
		}

		// Token: 0x060209C7 RID: 133575 RVA: 0x00B53918 File Offset: 0x00B51B18
		public void CloseConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
		{
			lock (threadConnectionDictionary)
			{
				if (!threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
				{
					throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs1"));
				}
				ULS.SendTraceTag(1714971756U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing connection to SystemInstance: " + thisLobSystemInstance.Name);
				object obj = threadConnectionDictionary[Thread.CurrentThread];
				ConnectionManagerFactory.Value.GetConnectionManager(thisLobSystemInstance).CloseConnection(obj);
				threadConnectionDictionary.Remove(Thread.CurrentThread);
			}
		}

		// Token: 0x060209C8 RID: 133576 RVA: 0x00B539BC File Offset: 0x00B51BBC
		public void DisassociateConnection(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
		{
			lock (threadConnectionDictionary)
			{
				if (!threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
				{
					throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_LobSystemInstance_cs1"));
				}
				ULS.SendTraceTag(1714971757U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closing connection to SystemInstance: " + thisLobSystemInstance.Name);
				object obj = threadConnectionDictionary[Thread.CurrentThread];
				threadConnectionDictionary.Remove(Thread.CurrentThread);
			}
		}

		// Token: 0x060209C9 RID: 133577 RVA: 0x00B53A4C File Offset: 0x00B51C4C
		public void FlushConnections(ILobSystemInstance thisLobSystemInstance, IDictionary<Thread, object> threadConnectionDictionary)
		{
			ConnectionManagerFactory.Value.GetConnectionManager(thisLobSystemInstance).FlushConnections();
		}

		// Token: 0x060209CA RID: 133578 RVA: 0x00B53A60 File Offset: 0x00B51C60
		internal static void EnsureSystemTypeIsEnabled(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = lobSystemInstance.GetLobSystem().Catalog as DatabaseBackedMetadataCatalog;
			if (databaseBackedMetadataCatalog != null)
			{
				BdcServiceApplicationProxy serviceApplicationProxy = databaseBackedMetadataCatalog.ServiceApplicationProxy;
				SystemType systemType = lobSystemInstance.GetLobSystem().SystemType;
				if (!serviceApplicationProxy.IsSystemTypeEnabled(systemType))
				{
					ULS.SendTraceTag(402002U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Execution of SystemType '{0}' is disabled. SystemType '{0}' can be enabled by executing the method 'EnableSystemType' on BdcServiceApplicationProxy in SharePoint Management Shell. Sample script to enable SystemType '{0}': $proxy=Get-SPServiceApplicationProxy | where {2}$_ -match \"{1}\"{3}; $proxy.EnableSystemType(\"{0}\", $true) Recycling of IIS (on all SharePoint machines within the farm) is required for this command to take effect.", new object[] { systemType, serviceApplicationProxy.Name, "{", "}" });
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x060209CB RID: 133579 RVA: 0x00B53AF4 File Offset: 0x00B51CF4
		internal static void EnsureBdcIsUnPartitioned(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = lobSystemInstance.GetLobSystem().Catalog as DatabaseBackedMetadataCatalog;
			if (databaseBackedMetadataCatalog != null)
			{
				SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions(databaseBackedMetadataCatalog.ServiceApplicationProxy);
				if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription || databaseBackedMetadataCatalog.PartitionId != SPServiceApplicationUtilities.DefaultPartitionId)
				{
					ULS.SendTraceTag(402003U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "BDC is in partitioned mode. Execution of SystemType '{0}' is not allowed in partitioned mode.", new object[] { lobSystemInstance.GetLobSystem().SystemType });
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x0401A9DD RID: 109021
		private static LobSystemInstanceRuntime instance;

		// Token: 0x0401A9DE RID: 109022
		private static object sync = new object();
	}
}
