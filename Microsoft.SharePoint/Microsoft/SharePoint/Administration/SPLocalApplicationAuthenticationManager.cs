using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A6 RID: 934
	internal sealed class SPLocalApplicationAuthenticationManager : IApplicationPrincipalManager
	{
		// Token: 0x06002CDF RID: 11487 RVA: 0x001F11D0 File Offset: 0x001EF3D0
		internal SPLocalApplicationAuthenticationManager(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x001F11F4 File Offset: 0x001EF3F4
		SPApplicationPrincipal IApplicationPrincipalManager.CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			ULS.SendTraceTag(20017346U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPLocalApplicationAuthenticationManager creating application principal");
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(this.m_ServiceContext);
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(creationParameters.ApplicationIdentifier, null, text);
			string text2 = spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
			List<string> list = new List<string>();
			return new SPApplicationPrincipal(text2, creationParameters.DisplayName, creationParameters.TrustedForDelegation, creationParameters.ApplicationEndpointAuthorities, list, creationParameters.RedirectAddresses);
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x001F126C File Offset: 0x001EF46C
		SPApplicationPrincipal IApplicationPrincipalManager.LookupApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipal spapplicationPrincipal = null;
			SPTrustedSecurityTokenService trustedSecurityTokenServiceByNameId = SPSecurityTokenServiceManager.LocalOrThrow.GetTrustedSecurityTokenServiceByNameId(nameIdentifier);
			if (null != trustedSecurityTokenServiceByNameId)
			{
				ULS.SendTraceTag(1951697U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "LookupApplicationPrincipal: Found a trusted provider with Name '{0}' matching applicationIdentitifer '{1}'", new object[] { trustedSecurityTokenServiceByNameId.Name, nameIdentifier });
				spapplicationPrincipal = new SPApplicationPrincipal(trustedSecurityTokenServiceByNameId.NameId, trustedSecurityTokenServiceByNameId.DisplayName, true, new List<string>(), new List<string>(), new List<Uri>());
			}
			return spapplicationPrincipal;
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x001F12F1 File Offset: 0x001EF4F1
		void IApplicationPrincipalManager.DeleteApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x001F1306 File Offset: 0x001EF506
		SPApplicationPrincipalConfiguration IApplicationPrincipalManager.GetApplicationPrincipalConfiguration(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			throw new NotSupportedException();
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x001F1320 File Offset: 0x001EF520
		void IApplicationPrincipalManager.SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
		{
			if (principalConfiguration == null)
			{
				throw new ArgumentNullException("principalConfiguration");
			}
			throw new NotSupportedException();
		}

		// Token: 0x04002096 RID: 8342
		private SPServiceContext m_ServiceContext;
	}
}
