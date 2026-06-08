using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200037A RID: 890
	internal class SPApplicationAuthenticationManagementComponent
	{
		// Token: 0x06002A6F RID: 10863 RVA: 0x001EC756 File Offset: 0x001EA956
		protected SPApplicationAuthenticationManagementComponent(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x001EC784 File Offset: 0x001EA984
		protected SPServiceContext ServiceContext
		{
			get
			{
				return this.m_ServiceContext;
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002A71 RID: 10865 RVA: 0x001EC78C File Offset: 0x001EA98C
		protected string HomeRealm
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Realm))
				{
					lock (this.m_RealmLock)
					{
						if (string.IsNullOrEmpty(this.m_Realm))
						{
							this.m_Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(this.ServiceContext);
						}
					}
				}
				return this.m_Realm;
			}
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x001EC7F8 File Offset: 0x001EA9F8
		protected SPAzureAccessControlDelegationServiceClient CreateDelegationServiceClient()
		{
			return SPAzureAccessControlDelegationServiceClient.GetClient(this.m_ServiceContext);
		}

		// Token: 0x04001F7C RID: 8060
		private SPServiceContext m_ServiceContext;

		// Token: 0x04001F7D RID: 8061
		private string m_Realm;

		// Token: 0x04001F7E RID: 8062
		private object m_RealmLock = new object();
	}
}
