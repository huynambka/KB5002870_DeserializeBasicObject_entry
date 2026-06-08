using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationPrincipalCredentialsManager
{
	private SPServiceContext m_ServiceContext;

	private IApplicationPrincipalCredentialsManager m_ApplicationPrincipalCredentialsManager;

	private object m_ApplicationPrincipalCredentialsManagerLock = new object();

	private IApplicationPrincipalCredentialsManager CredentialsManager
	{
		get
		{
			if (m_ApplicationPrincipalCredentialsManager == null)
			{
				lock (m_ApplicationPrincipalCredentialsManagerLock)
				{
					if (m_ApplicationPrincipalCredentialsManager == null)
					{
						if (null != SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(m_ServiceContext))
						{
							m_ApplicationPrincipalCredentialsManager = new SPBECWebServiceApplicationAuthenticationManager(m_ServiceContext);
						}
						else
						{
							if (!(null != SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(m_ServiceContext)))
							{
								throw new NotSupportedException(SPResource.GetString("BECWebServiceNotConfigured"));
							}
							m_ApplicationPrincipalCredentialsManager = new SPOnlineApplicationPrincipalManager(m_ServiceContext);
						}
					}
				}
			}
			return m_ApplicationPrincipalCredentialsManager;
		}
	}

	internal static SPApplicationPrincipalCredentialsManager GetManager(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return new SPApplicationPrincipalCredentialsManager(serviceContext);
	}

	private SPApplicationPrincipalCredentialsManager(SPServiceContext serviceContext)
	{
		m_ServiceContext = serviceContext;
	}

	internal void AddApplicationPrincipalCredential(string nameIdentifier, SPApplicationPrincipalCredential credential)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		CredentialsManager.AddApplicationPrincipalCredential(nameIdentifier, credential);
	}

	internal IEnumerable<SPApplicationPrincipalCredentialReference> GetApplicationPrincipalCredentials(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		return CredentialsManager.GetApplicationPrincipalCredentials(nameIdentifier);
	}

	internal void DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference)
	{
		if (credentialReference == null)
		{
			throw new ArgumentNullException("credentialReference");
		}
		CredentialsManager.DeleteApplicationPrincipalCredential(credentialReference);
	}
}
