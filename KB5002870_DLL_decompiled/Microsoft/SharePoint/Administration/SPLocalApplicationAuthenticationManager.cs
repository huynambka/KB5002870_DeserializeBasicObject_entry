using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPLocalApplicationAuthenticationManager : IApplicationPrincipalManager
{
	private SPServiceContext m_ServiceContext;

	internal SPLocalApplicationAuthenticationManager(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		m_ServiceContext = serviceContext;
	}

	SPApplicationPrincipal IApplicationPrincipalManager.CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		ULS.SendTraceTag(20017346u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPLocalApplicationAuthenticationManager creating application principal");
		string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(m_ServiceContext);
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(creationParameters.ApplicationIdentifier, null, realm);
		string nameIdentifier = sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
		List<string> applicationPrincipalNames = new List<string>();
		return new SPApplicationPrincipal(nameIdentifier, creationParameters.DisplayName, creationParameters.TrustedForDelegation, creationParameters.ApplicationEndpointAuthorities, applicationPrincipalNames, creationParameters.RedirectAddresses);
	}

	SPApplicationPrincipal IApplicationPrincipalManager.LookupApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		SPApplicationPrincipal result = null;
		SPTrustedSecurityTokenService trustedSecurityTokenServiceByNameId = SPSecurityTokenServiceManager.LocalOrThrow.GetTrustedSecurityTokenServiceByNameId(nameIdentifier);
		if (null != trustedSecurityTokenServiceByNameId)
		{
			ULS.SendTraceTag(1951697u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "LookupApplicationPrincipal: Found a trusted provider with Name '{0}' matching applicationIdentitifer '{1}'", trustedSecurityTokenServiceByNameId.Name, nameIdentifier);
			result = new SPApplicationPrincipal(trustedSecurityTokenServiceByNameId.NameId, trustedSecurityTokenServiceByNameId.DisplayName, trustedForDelegation: true, new List<string>(), new List<string>(), new List<Uri>());
		}
		return result;
	}

	void IApplicationPrincipalManager.DeleteApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
	}

	SPApplicationPrincipalConfiguration IApplicationPrincipalManager.GetApplicationPrincipalConfiguration(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		throw new NotSupportedException();
	}

	void IApplicationPrincipalManager.SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
	{
		if (principalConfiguration == null)
		{
			throw new ArgumentNullException("principalConfiguration");
		}
		throw new NotSupportedException();
	}
}
