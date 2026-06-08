using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationAuthenticationManager
{
	private SPServiceContext m_ServiceContext;

	private SPApplicationDelegationTable m_DelegationTable;

	private object m_DelegationTableLock = new object();

	private IApplicationPrincipalManager m_ApplicationPrincipalManager;

	private object m_ApplicationPrincipalManagerLock = new object();

	private IApplicationPrincipalManager m_LocalApplicationPrincipalManager;

	private object m_LocalApplicationPrincipalManagerLock = new object();

	internal SPApplicationDelegationTable DelegationTable
	{
		get
		{
			if (m_DelegationTable == null)
			{
				lock (m_DelegationTableLock)
				{
					if (m_DelegationTable == null)
					{
						m_DelegationTable = new SPApplicationDelegationTable(m_ServiceContext);
					}
				}
			}
			return m_DelegationTable;
		}
	}

	private IApplicationPrincipalManager ApplicationPrincipalManager
	{
		get
		{
			if (m_ApplicationPrincipalManager == null)
			{
				lock (m_ApplicationPrincipalManagerLock)
				{
					if (m_ApplicationPrincipalManager == null)
					{
						if (null != SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(m_ServiceContext))
						{
							m_ApplicationPrincipalManager = new SPBECWebServiceApplicationAuthenticationManager(m_ServiceContext);
						}
						else if (null != SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(m_ServiceContext))
						{
							m_ApplicationPrincipalManager = new SPOnlineApplicationPrincipalManager(m_ServiceContext);
						}
						else
						{
							m_ApplicationPrincipalManager = LocalApplicationPrincipalManager;
						}
					}
				}
			}
			return m_ApplicationPrincipalManager;
		}
	}

	private IApplicationPrincipalManager LocalApplicationPrincipalManager
	{
		get
		{
			if (m_LocalApplicationPrincipalManager == null)
			{
				lock (m_LocalApplicationPrincipalManagerLock)
				{
					if (m_LocalApplicationPrincipalManager == null)
					{
						m_LocalApplicationPrincipalManager = new SPLocalApplicationAuthenticationManager(m_ServiceContext);
					}
				}
			}
			return m_LocalApplicationPrincipalManager;
		}
	}

	internal static SPApplicationAuthenticationManager GetManager(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return new SPApplicationAuthenticationManager(serviceContext);
	}

	private SPApplicationAuthenticationManager(SPServiceContext serviceContext)
	{
		m_ServiceContext = serviceContext;
	}

	internal SPApplicationPrincipal CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		return ApplicationPrincipalManager.CreateApplicationPrincipal(creationParameters);
	}

	internal SPApplicationPrincipal LookupApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		SPApplicationPrincipal sPApplicationPrincipal = LocalApplicationPrincipalManager.LookupApplicationPrincipal(nameIdentifier);
		if (sPApplicationPrincipal == null && !(ApplicationPrincipalManager is SPLocalApplicationAuthenticationManager))
		{
			sPApplicationPrincipal = ApplicationPrincipalManager.LookupApplicationPrincipal(nameIdentifier);
		}
		return sPApplicationPrincipal;
	}

	internal void DeleteApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		ApplicationPrincipalManager.DeleteApplicationPrincipal(nameIdentifier);
	}

	internal SPApplicationPrincipalConfiguration GetApplicationPrincipalConfiguration(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		return ApplicationPrincipalManager.GetApplicationPrincipalConfiguration(nameIdentifier);
	}

	internal void SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
	{
		if (principalConfiguration == null)
		{
			throw new ArgumentNullException("principalConfiguration");
		}
		ApplicationPrincipalManager.SetApplicationPrincipalConfiguration(principalConfiguration);
	}
}
