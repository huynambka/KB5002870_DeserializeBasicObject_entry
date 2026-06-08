using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A7 RID: 935
	internal sealed class SPSecurityTokenServiceConnectionInformation
	{
		// Token: 0x06002CE5 RID: 11493 RVA: 0x001F1335 File Offset: 0x001EF535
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
			this.m_Realm = realm;
			this.m_DiscoveryConfiguration = discoveryConfiguration;
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002CE6 RID: 11494 RVA: 0x001F136C File Offset: 0x001EF56C
		internal Uri DelegationManagementServiceEndpointUri
		{
			get
			{
				ULS.SendTraceTag(1644558U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Delegation Management Service Endpoint Uri: {0}", new object[] { this.m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri.ToString() });
				return this.m_DiscoveryConfiguration.DelegationManagementServiceEndpointUri;
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002CE7 RID: 11495 RVA: 0x001F13B8 File Offset: 0x001EF5B8
		internal Uri DelegationTokenIssuanceEndpointUri
		{
			get
			{
				ULS.SendTraceTag(1644559U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Delegation Token Issuance Service Endpoint Uri: {0}", new object[] { this.m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri.ToString() });
				return this.m_DiscoveryConfiguration.DelegationTokenIssuanceEndpointUri;
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06002CE8 RID: 11496 RVA: 0x001F1404 File Offset: 0x001EF604
		internal Uri S2SEndpointUri
		{
			get
			{
				ULS.SendTraceTag(796185U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "S2S Endpoint Uri: {0}", new object[] { this.m_DiscoveryConfiguration.OAuthS2SEndpointUri.ToString() });
				return this.m_DiscoveryConfiguration.OAuthS2SEndpointUri;
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x001F1450 File Offset: 0x001EF650
		internal string SecurityTokenServiceScope
		{
			get
			{
				SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(this.m_DiscoveryConfiguration.SecurityTokenServiceName, null, this.m_Realm);
				string text = spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
				ULS.SendTraceTag(840153U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Built security token service scope: {0}", new object[] { text });
				return text;
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06002CEA RID: 11498 RVA: 0x001F14A0 File Offset: 0x001EF6A0
		internal string ClientNameIdentifier
		{
			get
			{
				SPApplicationPrincipalName spapplicationPrincipalName;
				if (SPSecurityTokenServiceManager.LocalOrThrow.PidEnabled)
				{
					spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents("00000003-0000-0ff1-ce00-000000000000", null, this.m_Realm);
				}
				else
				{
					spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents("microsoft.sharepoint", null, this.m_Realm);
				}
				string text = spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
				ULS.SendTraceTag(2131346U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Built client name identifier: {0}", new object[] { text });
				return text;
			}
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x001F150C File Offset: 0x001EF70C
		internal string GetSecurityTokenAppliesTo(Uri targetUri)
		{
			if (null == targetUri)
			{
				throw new ArgumentNullException("targetUri");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(this.m_DiscoveryConfiguration.SecurityTokenServiceName, targetUri.Authority, this.m_Realm);
			return spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationHostRealm);
		}

		// Token: 0x04002097 RID: 8343
		private string m_Realm;

		// Token: 0x04002098 RID: 8344
		private SPAzureAccessControlServiceDiscoveryConfiguration m_DiscoveryConfiguration;
	}
}
