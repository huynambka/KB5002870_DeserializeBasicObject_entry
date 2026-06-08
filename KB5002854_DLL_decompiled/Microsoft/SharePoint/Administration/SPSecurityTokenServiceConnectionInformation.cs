using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPSecurityTokenServiceConnectionInformation
{
	private string m_Realm;

	private SPAzureAccessControlServiceDiscoveryConfiguration m_DiscoveryConfiguration;

	internal Uri DelegationManagementServiceEndpointUri
	{
		get
		{
			ULS.SendTraceTag(1644558u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Delegation Management Service Endpoint Uri: {0}", m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri.ToString());
			return m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri;
		}
	}

	internal Uri DelegationTokenIssuanceEndpointUri
	{
		get
		{
			ULS.SendTraceTag(1644559u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Delegation Token Issuance Service Endpoint Uri: {0}", m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri.ToString());
			return m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri;
		}
	}

	internal Uri S2SEndpointUri
	{
		get
		{
			ULS.SendTraceTag(796185u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "S2S Endpoint Uri: {0}", m_DiscoveryConfiguration.OAuthS2SEndpointUri.ToString());
			return m_DiscoveryConfiguration.OAuthS2SEndpointUri;
		}
	}

	internal string SecurityTokenServiceScope
	{
		get
		{
			SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(m_DiscoveryConfiguration.SecurityTokenServiceName, null, m_Realm);
			string text = sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
			ULS.SendTraceTag(840153u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Built security token service scope: {0}", text);
			return text;
		}
	}

	internal string ClientNameIdentifier
	{
		get
		{
			SPApplicationPrincipalName sPApplicationPrincipalName = ((!SPSecurityTokenServiceManager.LocalOrThrow.PidEnabled) ? SPApplicationPrincipalName.CreateFromComponents("microsoft.sharepoint", null, m_Realm) : SPApplicationPrincipalName.CreateFromComponents("00000003-0000-0ff1-ce00-000000000000", null, m_Realm));
			string text = sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
			ULS.SendTraceTag(2131346u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Built client name identifier: {0}", text);
			return text;
		}
	}

	internal SPSecurityTokenServiceConnectionInformation(string realm, SPAzureAccessControlServiceDiscoveryConfiguration discoveryConfiguration)
	{
		if (string.IsNullOrEmpty(realm))
		{
			throw new ArgumentNullException("realm");
		}
		if (discoveryConfiguration == null)
		{
			throw new ArgumentNullException("discoveryConfiguration");
		}
		m_Realm = realm;
		m_DiscoveryConfiguration = discoveryConfiguration;
	}

	internal string GetSecurityTokenAppliesTo(Uri targetUri)
	{
		if (null == targetUri)
		{
			throw new ArgumentNullException("targetUri");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(m_DiscoveryConfiguration.SecurityTokenServiceName, targetUri.Authority, m_Realm);
		return sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationHostRealm);
	}
}
