using System;
using System.Net;
using System.Security.Permissions;
using Microsoft.IdentityModel.S2S.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D44 RID: 7492
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class OAuth2BearerCredentials : ICredentials
	{
		// Token: 0x17005A08 RID: 23048
		// (get) Token: 0x060128B3 RID: 75955 RVA: 0x0071C39B File Offset: 0x0071A59B
		// (set) Token: 0x060128B4 RID: 75956 RVA: 0x0071C3A3 File Offset: 0x0071A5A3
		internal Guid CorrelationId { get; private set; }

		// Token: 0x060128B5 RID: 75957 RVA: 0x0071C3AC File Offset: 0x0071A5AC
		static OAuth2BearerCredentials()
		{
			AuthenticationManager.Register(new OAuth2BearerAuthenticationModule());
		}

		// Token: 0x060128B6 RID: 75958 RVA: 0x0071C3B8 File Offset: 0x0071A5B8
		internal OAuth2BearerCredentials()
		{
			this.CorrelationId = ULS.CorrelationGetVisibleID();
			this.IsMultiTenantUrl = true;
		}

		// Token: 0x17005A09 RID: 23049
		// (get) Token: 0x060128B7 RID: 75959 RVA: 0x0071C3D2 File Offset: 0x0071A5D2
		// (set) Token: 0x060128B8 RID: 75960 RVA: 0x0071C3DA File Offset: 0x0071A5DA
		public bool IsMultiTenantUrl { get; set; }

		// Token: 0x060128B9 RID: 75961 RVA: 0x0071C3E4 File Offset: 0x0071A5E4
		internal Authorization Authenticate(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
		{
			if (challenges == null)
			{
				throw new ArgumentNullException("challenges");
			}
			if (webRequest == null)
			{
				throw new ArgumentNullException("webRequest");
			}
			string bearerToken = this.GetBearerToken(challenges, webRequest);
			if (bearerToken == null)
			{
				return null;
			}
			string text = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(bearerToken);
			if (webRequest.Headers != null && string.IsNullOrEmpty(webRequest.Headers["client-request-id"]))
			{
				Guid guid = ULS.CorrelationGetVisibleID();
				webRequest.Headers.Add("client-request-id", guid.ToString());
			}
			return new Authorization(text, true);
		}

		// Token: 0x060128BA RID: 75962
		internal abstract string GetBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest);

		// Token: 0x060128BB RID: 75963 RVA: 0x0071C46B File Offset: 0x0071A66B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public NetworkCredential GetCredential(Uri uri, string authType)
		{
			return null;
		}
	}
}
