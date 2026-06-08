using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FF7 RID: 4087
	internal sealed class SPApplicationContextAccessTokenCreationParameters
	{
		// Token: 0x0600A5E7 RID: 42471 RVA: 0x0043775C File Offset: 0x0043595C
		internal SPApplicationContextAccessTokenCreationParameters(SPIdentityContext userIdentityContext, OAuth2EndpointIdentity applicationEndPointIdentity, SPApplicationContext applicationContext, SPApplicationContextAccessTokenType tokenType, SPApplicationDelegationConsentType consentValue)
		{
			if (userIdentityContext == null)
			{
				throw new ArgumentNullException("userIdentityContext");
			}
			if (null == applicationEndPointIdentity)
			{
				throw new ArgumentNullException("applicationEndPointIdentity");
			}
			if (applicationContext == null)
			{
				throw new ArgumentNullException("applicationContext");
			}
			if (consentValue != SPApplicationDelegationConsentType.Administrator && consentValue != SPApplicationDelegationConsentType.User)
			{
				ULS.SendTraceTag(2397656U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationAccessTokenCreationParameters: is initialized with a wrong consent value. It has to be initialized with either Administrator or User consent values.");
				throw new ArgumentException(null, "consentValue");
			}
			this.m_UserIdentityContext = userIdentityContext;
			this.m_ApplicationEndPointIdentity = applicationEndPointIdentity;
			this.m_ApplicationContext = applicationContext;
			this.m_TokenType = tokenType;
			this.m_ConsentValue = consentValue;
		}

		// Token: 0x1700326F RID: 12911
		// (get) Token: 0x0600A5E8 RID: 42472 RVA: 0x004377F0 File Offset: 0x004359F0
		internal NameValueCollection CreationClaims
		{
			get
			{
				if (this.m_CreationClaims == null)
				{
					this.m_CreationClaims = this.GetApplicationContextAccessTokenClaims();
				}
				return this.m_CreationClaims;
			}
		}

		// Token: 0x17003270 RID: 12912
		// (get) Token: 0x0600A5E9 RID: 42473 RVA: 0x0043780C File Offset: 0x00435A0C
		internal string DiagnosticString
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (this.CreationClaims != null)
				{
					foreach (string text in this.CreationClaims.AllKeys)
					{
						stringBuilder.AppendFormat("{0} : {1}", text, this.CreationClaims[text]);
					}
				}
				if (this.m_ApplicationContext != null)
				{
					stringBuilder.AppendFormat("[RawApplicationContext: {0}]", this.m_ApplicationContext.DiagnosticString);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600A5EA RID: 42474 RVA: 0x00437884 File Offset: 0x00435A84
		private NameValueCollection GetApplicationContextAccessTokenClaims()
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (this.m_TokenType == SPApplicationContextAccessTokenType.ImplicitFlowAccessToken)
			{
				foreach (Claim claim in this.m_UserIdentityContext.GetImplicitFlowClaims())
				{
					nameValueCollection.Add(claim.ClaimType, claim.Value);
				}
				nameValueCollection.Add("actor", this.m_ApplicationEndPointIdentity.ToString());
				using (IEnumerator<Claim> enumerator2 = this.m_ApplicationContext.GetClaimsForImplicitFlowRequest().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Claim claim2 = enumerator2.Current;
						nameValueCollection.Add(claim2.ClaimType, claim2.Value);
					}
					return nameValueCollection;
				}
			}
			foreach (Claim claim3 in this.m_UserIdentityContext.GetOutboundApplicationContextTokenClaims())
			{
				nameValueCollection.Add(claim3.ClaimType, claim3.Value);
			}
			nameValueCollection.Add("clientId", this.m_ApplicationEndPointIdentity.ToString());
			foreach (Claim claim4 in this.m_ApplicationContext.GetClaimsForContextAccessTokenRequest())
			{
				nameValueCollection.Add(claim4.ClaimType, claim4.Value);
			}
			nameValueCollection.Add("consent", SPApplicationContextAccessTokenCreationParameters.GetConsentString(this.m_ConsentValue));
			nameValueCollection.Add("isBrowserHostedApp", SPApplicationContextAccessTokenCreationParameters.GetTokenTypeString(this.m_TokenType));
			return nameValueCollection;
		}

		// Token: 0x0600A5EB RID: 42475 RVA: 0x00437A4C File Offset: 0x00435C4C
		private static string GetTokenTypeString(SPApplicationContextAccessTokenType tokenType)
		{
			if (tokenType == SPApplicationContextAccessTokenType.BrowserHostedAppToken)
			{
				return bool.TrueString;
			}
			return bool.FalseString;
		}

		// Token: 0x0600A5EC RID: 42476 RVA: 0x00437A6C File Offset: 0x00435C6C
		private static string GetConsentString(SPApplicationDelegationConsentType consentValue)
		{
			switch (consentValue)
			{
			case SPApplicationDelegationConsentType.Administrator:
				return "administratorConsentProvided";
			case SPApplicationDelegationConsentType.User:
				return "userConsentProvided";
			default:
				return "useExistingUserConsent";
			}
		}

		// Token: 0x04005FBD RID: 24509
		private SPIdentityContext m_UserIdentityContext;

		// Token: 0x04005FBE RID: 24510
		private OAuth2EndpointIdentity m_ApplicationEndPointIdentity;

		// Token: 0x04005FBF RID: 24511
		private SPApplicationContext m_ApplicationContext;

		// Token: 0x04005FC0 RID: 24512
		private SPApplicationContextAccessTokenType m_TokenType;

		// Token: 0x04005FC1 RID: 24513
		private SPApplicationDelegationConsentType m_ConsentValue;

		// Token: 0x04005FC2 RID: 24514
		private NameValueCollection m_CreationClaims;
	}
}
