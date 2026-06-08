using System;
using System.Collections.Specialized;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.ApplicationServices;

internal sealed class SPApplicationContextAccessTokenCreationParameters
{
	private SPIdentityContext m_UserIdentityContext;

	private OAuth2EndpointIdentity m_ApplicationEndPointIdentity;

	private SPApplicationContext m_ApplicationContext;

	private SPApplicationContextAccessTokenType m_TokenType;

	private SPApplicationDelegationConsentType m_ConsentValue;

	private NameValueCollection m_CreationClaims;

	internal NameValueCollection CreationClaims
	{
		get
		{
			if (m_CreationClaims == null)
			{
				m_CreationClaims = GetApplicationContextAccessTokenClaims();
			}
			return m_CreationClaims;
		}
	}

	internal string DiagnosticString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (CreationClaims != null)
			{
				string[] allKeys = CreationClaims.AllKeys;
				foreach (string text in allKeys)
				{
					stringBuilder.AppendFormat("{0} : {1}", text, CreationClaims[text]);
				}
			}
			if (m_ApplicationContext != null)
			{
				stringBuilder.AppendFormat("[RawApplicationContext: {0}]", m_ApplicationContext.DiagnosticString);
			}
			return stringBuilder.ToString();
		}
	}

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
			ULS.SendTraceTag(2397656u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationAccessTokenCreationParameters: is initialized with a wrong consent value. It has to be initialized with either Administrator or User consent values.");
			throw new ArgumentException(null, "consentValue");
		}
		m_UserIdentityContext = userIdentityContext;
		m_ApplicationEndPointIdentity = applicationEndPointIdentity;
		m_ApplicationContext = applicationContext;
		m_TokenType = tokenType;
		m_ConsentValue = consentValue;
	}

	private NameValueCollection GetApplicationContextAccessTokenClaims()
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (m_TokenType == SPApplicationContextAccessTokenType.ImplicitFlowAccessToken)
		{
			foreach (Claim implicitFlowClaim in m_UserIdentityContext.GetImplicitFlowClaims())
			{
				nameValueCollection.Add(implicitFlowClaim.ClaimType, implicitFlowClaim.Value);
			}
			nameValueCollection.Add("actor", m_ApplicationEndPointIdentity.ToString());
			foreach (Claim item in m_ApplicationContext.GetClaimsForImplicitFlowRequest())
			{
				nameValueCollection.Add(item.ClaimType, item.Value);
			}
		}
		else
		{
			foreach (Claim outboundApplicationContextTokenClaim in m_UserIdentityContext.GetOutboundApplicationContextTokenClaims())
			{
				nameValueCollection.Add(outboundApplicationContextTokenClaim.ClaimType, outboundApplicationContextTokenClaim.Value);
			}
			nameValueCollection.Add("clientId", m_ApplicationEndPointIdentity.ToString());
			foreach (Claim item2 in m_ApplicationContext.GetClaimsForContextAccessTokenRequest())
			{
				nameValueCollection.Add(item2.ClaimType, item2.Value);
			}
			nameValueCollection.Add("consent", GetConsentString(m_ConsentValue));
			nameValueCollection.Add("isBrowserHostedApp", GetTokenTypeString(m_TokenType));
		}
		return nameValueCollection;
	}

	private static string GetTokenTypeString(SPApplicationContextAccessTokenType tokenType)
	{
		if (tokenType == SPApplicationContextAccessTokenType.BrowserHostedAppToken)
		{
			return bool.TrueString;
		}
		return bool.FalseString;
	}

	private static string GetConsentString(SPApplicationDelegationConsentType consentValue)
	{
		return consentValue switch
		{
			SPApplicationDelegationConsentType.User => "userConsentProvided", 
			SPApplicationDelegationConsentType.Administrator => "administratorConsentProvided", 
			_ => "useExistingUserConsent", 
		};
	}
}
