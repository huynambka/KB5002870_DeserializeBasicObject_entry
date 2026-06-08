using System;
using System.Globalization;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035F2 RID: 13810
	internal abstract class AbstractConnectionManager : IConnectionManager
	{
		// Token: 0x060201EA RID: 131562 RVA: 0x00B1EB7C File Offset: 0x00B1CD7C
		public virtual void Initialize(ILobSystemInstance lobSystemInstance)
		{
			PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:Initialize");
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			if (properties.ContainsKey("NumberOfConnections"))
			{
				try
				{
					this.PoolSize = (int)properties["NumberOfConnections"];
					goto IL_0068;
				}
				catch (InvalidCastException ex)
				{
					throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractConnectionManager_cs0"), ex);
				}
			}
			this.PoolSize = -1;
			IL_0068:
			if (this.PoolSize < 1 && this.PoolSize != -1)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractConnectionManager_cs1"));
			}
			this.IsThrottled = this.PoolSize > -1;
			if (this.IsThrottled)
			{
				this.Pool = new Semaphore(this.PoolSize, this.PoolSize);
			}
			PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:Initialize");
		}

		// Token: 0x060201EB RID: 131563
		public abstract object GetConnection();

		// Token: 0x060201EC RID: 131564
		public abstract void CloseConnection(object connection);

		// Token: 0x060201ED RID: 131565 RVA: 0x00B1EC68 File Offset: 0x00B1CE68
		public virtual void FlushConnections()
		{
		}

		// Token: 0x1700A4C0 RID: 42176
		// (get) Token: 0x060201EE RID: 131566 RVA: 0x00B1EC6C File Offset: 0x00B1CE6C
		internal bool ShouldDisableIntranetConnections
		{
			get
			{
				bool? flag = SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool?;
				return flag != null && flag == true;
			}
		}

		// Token: 0x060201EF RID: 131567 RVA: 0x00B1ECB8 File Offset: 0x00B1CEB8
		protected void IncrementPool()
		{
			PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool");
			if (this.IsThrottled)
			{
				if (!this.Pool.WaitOne(AbstractConnectionManager.ConnectionPoolTimeout, true))
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool - Out of connections", new object[0]);
					}
					throw new ConnectionPoolFullException(this.PoolSize);
				}
				Interlocked.Increment(ref this.Count);
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool - Count=" + this.Count, new object[0]);
				}
			}
			PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool");
		}

		// Token: 0x060201F0 RID: 131568 RVA: 0x00B1ED74 File Offset: 0x00B1CF74
		protected void DecrementPool()
		{
			PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool");
			if (this.IsThrottled)
			{
				int num = this.Pool.Release();
				Interlocked.Decrement(ref this.Count);
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, string.Concat(new object[] { "AbstractConnectionManager:DecrementPool - Count=", this.Count, " previous free=", num }), new object[0]);
				}
			}
			PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool");
		}

		// Token: 0x060201F1 RID: 131569 RVA: 0x00B1EE14 File Offset: 0x00B1D014
		public void RaiseAuthenticationException(Exception e)
		{
			string text = null;
			ISecureStoreProvider secureStoreProvider = this.RetrieveSecureStoreInformation(out text);
			AbstractConnectionManager.RaiseAuthenticationException(e, secureStoreProvider, text);
		}

		// Token: 0x060201F2 RID: 131570 RVA: 0x00B1EE34 File Offset: 0x00B1D034
		protected virtual ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
		{
			targetAppId = null;
			return null;
		}

		// Token: 0x060201F3 RID: 131571 RVA: 0x00B1EE3C File Offset: 0x00B1D03C
		public static void RaiseAuthenticationException(Exception e, ISecureStoreProvider provider, string appId)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MessageExternalSystem"), new object[] { e.Message });
			AuthenticationException ex;
			if (provider == null || string.IsNullOrEmpty(appId))
			{
				ex = new AuthenticationException(text, e);
			}
			else
			{
				ICredentialEntry credentialEntry = provider as ICredentialEntry;
				Uri uri = null;
				if (credentialEntry != null)
				{
					try
					{
						using (new SPMonitoredScope("AbstractConnectionManager.RaiseAuthenticationException: ssoProviderType.GetCredentialManagementUrl: ssoProviderType : " + provider.GetType()))
						{
							uri = credentialEntry.GetCredentialManagementUrl(appId);
						}
					}
					catch (SecureStoreException)
					{
					}
				}
				ex = new SsoAuthenticationException(text, e, appId, uri);
			}
			throw ex;
		}

		// Token: 0x0401A470 RID: 107632
		public static int ConnectionPoolTimeout = 20000;

		// Token: 0x0401A471 RID: 107633
		protected int PoolSize = -1;

		// Token: 0x0401A472 RID: 107634
		protected Semaphore Pool;

		// Token: 0x0401A473 RID: 107635
		private int Count;

		// Token: 0x0401A474 RID: 107636
		protected bool IsThrottled;
	}
}
