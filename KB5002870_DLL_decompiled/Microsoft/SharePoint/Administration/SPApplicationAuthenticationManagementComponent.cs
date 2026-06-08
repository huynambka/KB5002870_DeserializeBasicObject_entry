using System;

namespace Microsoft.SharePoint.Administration;

internal class SPApplicationAuthenticationManagementComponent
{
	private SPServiceContext m_ServiceContext;

	private string m_Realm;

	private object m_RealmLock = new object();

	protected SPServiceContext ServiceContext => m_ServiceContext;

	protected string HomeRealm
	{
		get
		{
			if (string.IsNullOrEmpty(m_Realm))
			{
				lock (m_RealmLock)
				{
					if (string.IsNullOrEmpty(m_Realm))
					{
						m_Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(ServiceContext);
					}
				}
			}
			return m_Realm;
		}
	}

	protected SPApplicationAuthenticationManagementComponent(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		m_ServiceContext = serviceContext;
	}

	protected SPAzureAccessControlDelegationServiceClient CreateDelegationServiceClient()
	{
		return SPAzureAccessControlDelegationServiceClient.GetClient(m_ServiceContext);
	}
}
