using System;
using System.Collections.Specialized;
using System.IdentityModel.Tokens;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D53 RID: 7507
	[ClientCallableType(Name = "NativeClient", ServerTypeId = "{5B5B3A87-6976-4485-96A7-55A324AF6CE0}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPOAuthNativeClientAuthenticationService
	{
		// Token: 0x06012938 RID: 76088 RVA: 0x00720ADE File Offset: 0x0071ECDE
		[ClientCallableMethod(RequiredRight = ResourceRight.None)]
		public SPOAuthNativeClientAuthenticationService()
		{
		}

		// Token: 0x17005A20 RID: 23072
		// (get) Token: 0x06012939 RID: 76089 RVA: 0x00720AE8 File Offset: 0x0071ECE8
		internal static SPOAuthNativeClientAuthenticationService.SPOAuthNativeClientAuthenticationServiceEndPoints EndPointsForCurrentRequestOrThrow
		{
			get
			{
				if (null == SPAlternateUrl.ContextUri)
				{
					ULS.SendTraceTag(4478223U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPAlternateUrl.ContextUri is not available.");
					throw new InvalidOperationException();
				}
				SPOAuthNativeClientAuthenticationService.SPOAuthNativeClientAuthenticationServiceEndPoints spoauthNativeClientAuthenticationServiceEndPoints = new SPOAuthNativeClientAuthenticationService.SPOAuthNativeClientAuthenticationServiceEndPoints();
				Uri siteCollectionUri = SPOAuthNativeClientAuthenticationService.GetSiteCollectionUri(SPAlternateUrl.ContextUri);
				if (null != siteCollectionUri)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthSupportFilesDomain))
					{
						Uri contextUri = SPAlternateUrl.ContextUri;
						if (Uri.Compare(siteCollectionUri, contextUri, UriComponents.Host, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0)
						{
							ULS.SendTraceTag(25523156U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: Using primaryUri to build the native client authentication endpoint.");
							spoauthNativeClientAuthenticationServiceEndPoints.CookieUri = new Uri(siteCollectionUri.AbsoluteUri.TrimEnd(new char[] { '/' }) + "/_api/SP.OAuth.NativeClient/Authenticate");
						}
						else
						{
							ULS.SendTraceTag(25523157U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Using alternateUri to build the native client authentication endpoint.");
							spoauthNativeClientAuthenticationServiceEndPoints.CookieUri = new Uri(contextUri.Scheme + Uri.SchemeDelimiter + contextUri.Host + "/_api/SP.OAuth.NativeClient/Authenticate");
						}
					}
					else
					{
						spoauthNativeClientAuthenticationServiceEndPoints.CookieUri = new Uri(siteCollectionUri.AbsoluteUri.TrimEnd(new char[] { '/' }) + "/_api/SP.OAuth.NativeClient/Authenticate");
					}
				}
				else
				{
					ULS.SendTraceTag(5010721U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler: Couldn't construct Cookie Uri");
				}
				return spoauthNativeClientAuthenticationServiceEndPoints;
			}
		}

		// Token: 0x0601293A RID: 76090 RVA: 0x00720C2C File Offset: 0x0071EE2C
		[ClientCallableMethod(RequiredRight = ResourceRight.None)]
		public void Authenticate()
		{
			try
			{
				ULS.SendTraceTag(4478226U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: OAuthNativeAuthenticationFlow Feature is ON.");
				if (SPOAuthNativeClientAuthenticationService.IsCallerAuthorized())
				{
					this.SetResponseCookies();
				}
				else
				{
					SPOAuthNativeClientAuthenticationService.SendUserImpersonationRequired();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6657625U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler: Authenticate() threw an exception. e:{0}", new object[] { ex.ToString() });
				throw new ClientServiceException
				{
					ErrorInformation = new ErrorInformation(),
					ErrorInformation = 
					{
						HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Forbidden)
					}
				};
			}
		}

		// Token: 0x0601293B RID: 76091 RVA: 0x00720CC8 File Offset: 0x0071EEC8
		public static bool IsServiceRequest()
		{
			return SPOAuthNativeClientAuthenticationService.IsServiceRequest(null);
		}

		// Token: 0x0601293C RID: 76092 RVA: 0x00720CE0 File Offset: 0x0071EEE0
		public static bool IsServiceRequest(HttpRequest request)
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			bool flag;
			if (!contextUri.AbsolutePath.EndsWith("/_api/SP.OAuth.NativeClient/Authenticate", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4850659U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: No, Uri doesn't have cookie endpoint uri. Actual Path: '{0}'.", new object[] { contextUri.AbsolutePath });
				flag = false;
			}
			else if (request != null && string.IsNullOrEmpty(request.Headers[HttpRequestHeader.Authorization.ToString()]))
			{
				ULS.SendTraceTag(4850688U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: No, Authorization Header is empty.");
				flag = false;
			}
			else if (!SPOAuthNativeClientAuthenticationService.IsCallerAuthorized())
			{
				ULS.SendTraceTag(4850689U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: No, Caller was not authorized to use this endpoint.");
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(4850690U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeClient:IsServiceRequest: Yes.");
				flag = true;
			}
			ULS.SendTraceTag(4850691U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Request to uri '{0}' is{1} a service request.", new object[]
			{
				contextUri.GetLeftPart(UriPartial.Path),
				flag ? string.Empty : " not "
			});
			return flag;
		}

		// Token: 0x0601293D RID: 76093 RVA: 0x00720DE4 File Offset: 0x0071EFE4
		internal static bool IsOutlookClient(HttpContext httpContext)
		{
			bool flag = false;
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			HttpRequest request = httpContext.Request;
			if (request == null)
			{
				ULS.SendTraceTag(37065377U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "httpContext is null.");
				return false;
			}
			string userAgent = request.UserAgent;
			if (string.IsNullOrEmpty(userAgent))
			{
				ULS.SendTraceTag(37065378U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "User-Agent is empty");
				flag = false;
			}
			else if (userAgent.ToLower().Contains("Microsoft Office Outlook".ToLower()))
			{
				ULS.SendTraceTag(37065379U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "User-Agent contains '{0}'.", new object[] { "Microsoft Office Outlook" });
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601293E RID: 76094 RVA: 0x00720E8C File Offset: 0x0071F08C
		private static Uri GetSiteCollectionUri(Uri requestUri)
		{
			if (null == requestUri)
			{
				throw new ArgumentNullException("requestUri");
			}
			Uri uri = requestUri;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid empty3 = Guid.Empty;
			Guid empty4 = Guid.Empty;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			Uri uri2 = null;
			try
			{
				SPFarm local = SPFarm.Local;
				SPUrlZone spurlZone;
				string text5;
				SPSite.LookupSiteInfo(local, false, false, ref uri, out flag, out empty, out empty2, out empty3, out empty4, out spurlZone, out text5, out flag2, out flag3, out text, out text2, out text3, out text4, out uri2);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(4478228U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "LookupSiteInfo failed for {0}", new object[] { uri.ToString() });
			}
			return uri2;
		}

		// Token: 0x0601293F RID: 76095 RVA: 0x00720F50 File Offset: 0x0071F150
		private static bool IsCallerAuthorized()
		{
			bool flag = false;
			string text = string.Empty;
			SPIncomingApplicationContext withoutCreating;
			if ((withoutCreating = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>()) == null)
			{
				ULS.SendTraceTag(4478229U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, No application context is set. Is this an OAuth Native Client Call?.");
			}
			else if (string.IsNullOrWhiteSpace(text = withoutCreating.Context))
			{
				ULS.SendTraceTag(4478230U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, No application context string is set. Does the app have user impersonation scope?.");
			}
			else if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenNativeClientUserImpersonationScopeMismatch, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = text.IndexOf("user_impersonation", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				ULS.SendTraceTag(7864737U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Client context doesn't have user impersonation rights. Expected: '*{0}', Found: '{1}'.", new object[] { "user_impersonation", text });
			}
			else if (!SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenNativeClientUserImpersonationScopeMismatch, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = text.Equals("user_impersonation", StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(4478231U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Client context doesn't have user impersonation rights. Expected: '{0}', Found: '{1}'.", new object[] { "user_impersonation", text });
			}
			else if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = SPOAuthNativeClientAuthenticationService.IsCurrentAppRequestNativeClientUsingTokenContext()))
			{
				ULS.SendTraceTag(6148444U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Not a native flow request using token context.");
			}
			else if (!SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, SPConfigUtility.FlightEnvironment.OnPremAndSPO) && !(flag = SPOAuthNativeClientAuthenticationService.IsCurrentAppRequestNativeClient()))
			{
				ULS.SendTraceTag(4478232U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: No, Not a native flow request");
			}
			else
			{
				ULS.SendTraceTag(4478233U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler:IsCallerAuthorized: Yes");
				flag = true;
			}
			if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAllowMicrosofTeamsToken, SPConfigUtility.FlightEnvironment.OnPremAndSPO))
			{
				if (SPKillSwitch.IsActivated(SPOAuthNativeClientAuthenticationService.MsTeamsAppIdKillSwitch, "4/16/2018", "Use of SPIncomingApplicationContext"))
				{
					if (!flag && !string.IsNullOrEmpty(withoutCreating.AppId))
					{
						ULS.SendTraceTag(34996898U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: AppId = {0}.", new object[] { withoutCreating.AppId });
						flag = withoutCreating.AppId.Equals("1fec8e78-bce4-4aaf-ab1b-5451cc387264", StringComparison.OrdinalIgnoreCase) || withoutCreating.AppId.Equals("5e3ce6c0-2b1f-4285-8d4b-75ee78787346", StringComparison.OrdinalIgnoreCase);
						if (flag)
						{
							ULS.SendTraceTag(34996899U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: true since AppId = {0} overrides the permissions.", new object[] { withoutCreating.AppId });
						}
					}
				}
				else if (!flag)
				{
					if (SPAppRequestContext.Current != null && !string.IsNullOrEmpty(SPAppRequestContext.Current.ClientId))
					{
						string clientId = SPAppRequestContext.Current.ClientId;
						ULS.SendTraceTag(36983774U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: AppId = {0}.", new object[] { clientId });
						flag = clientId.Equals("1fec8e78-bce4-4aaf-ab1b-5451cc387264", StringComparison.OrdinalIgnoreCase) || clientId.Equals("5e3ce6c0-2b1f-4285-8d4b-75ee78787346", StringComparison.OrdinalIgnoreCase);
						if (flag)
						{
							ULS.SendTraceTag(36983775U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: true since AppId = {0} overrides the permissions.", new object[] { clientId });
						}
					}
					else
					{
						ULS.SendTraceTag(36983776U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsCallerAuthorized: Unable for find CurrentAppId.");
					}
				}
			}
			return flag;
		}

		// Token: 0x06012940 RID: 76096 RVA: 0x00721240 File Offset: 0x0071F440
		public static bool IsFedAuthCookieRequest()
		{
			bool flag = false;
			try
			{
				ULS.SendTraceTag(21804238U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsFedAuthCookieRequest: Get FedAuth cookie parameter from query string.");
				string text = HttpUtility.ParseQueryString(SPAlternateUrl.ContextUri.Query).Get("FedAuthCookie");
				bool.TryParse(text, out flag);
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(21586970U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsFedAuthCookieRequest: Query string argument is null.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21586971U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:IsFedAuthCookieRequest: Some unkown exception {0}.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06012941 RID: 76097 RVA: 0x007212EC File Offset: 0x0071F4EC
		private static bool IsCurrentAppRequestNativeClientUsingTokenContext()
		{
			bool flag = false;
			IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
			if (withoutCreating == null)
			{
				ULS.SendTraceTag(6148445U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, no identity context set on the thread.");
			}
			else if (withoutCreating.TokenType != SPIncomingTokenType.NativeFlow)
			{
				ULS.SendTraceTag(6148446U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, token type is not native flow. It's {0}.", new object[] { withoutCreating.TokenType.ToString() });
			}
			else
			{
				ULS.SendTraceTag(6148447U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler:IsNativeFlowApp: Yes");
				flag = true;
			}
			return flag;
		}

		// Token: 0x06012942 RID: 76098 RVA: 0x00721374 File Offset: 0x0071F574
		private static bool IsCurrentAppRequestNativeClient()
		{
			bool flag = false;
			string appIdentifier;
			SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier;
			if (SPAppRequestContext.Current == null)
			{
				ULS.SendTraceTag(4478234U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, not an application request.");
			}
			else if (string.IsNullOrWhiteSpace(appIdentifier = SPAppRequestContext.Current.AppIdentifier))
			{
				ULS.SendTraceTag(4478235U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, No app identifier associated with incoming application request.");
			}
			else if ((identityProviderForEncodedAppIdentifier = SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appIdentifier)) == null)
			{
				ULS.SendTraceTag(4478236U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, couldn't determine AppPrincipalIdentityProvider for incoming app request.");
			}
			else if (!(flag = identityProviderForEncodedAppIdentifier == SPAppPrincipalIdentityProvider.Native))
			{
				ULS.SendTraceTag(4478237U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:IsNativeFlowApp: No, AppPrincipalIdentityProvider is of type: '{0}'.", new object[] { identityProviderForEncodedAppIdentifier.IdentityProviderType.ToString() });
			}
			else
			{
				ULS.SendTraceTag(4478238U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler:IsNativeFlowApp: Yes");
				flag = true;
			}
			return flag;
		}

		// Token: 0x06012943 RID: 76099 RVA: 0x0072144C File Offset: 0x0071F64C
		private void ValidateBrowserSignIn()
		{
			ULS.SendTraceTag(23651994U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:SetResponseCookies: Validate browser sign in allowed before issuing the cookie.");
			IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
			if (withoutCreating == null)
			{
				ULS.SendTraceTag(23651995U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find IIdentityContext on current thread.");
				throw new InvalidOperationException();
			}
			SecurityToken securityToken = withoutCreating.SecurityToken;
			if (securityToken == null)
			{
				ULS.SendTraceTag(23651996U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find identityToken on current thread.");
				throw new InvalidOperationException();
			}
			IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(securityToken);
			if (claimsIdentityFromSecurityToken == null)
			{
				ULS.SendTraceTag(23651997U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find claimIdentity on current thread.");
				throw new InvalidOperationException();
			}
			Claim singleClaim = claimsIdentityFromSecurityToken.Claims.GetSingleClaim(SPServerToServerProtocolConstants.ControlsClaimType);
			if (singleClaim == null)
			{
				ULS.SendTraceTag(23651998U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:SetResponseCookies: Controls claim does not exist on incoming token, so skip browser singin validation.");
				return;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string[] array = javaScriptSerializer.Deserialize<string[]>(singleClaim.Value);
			foreach (string text in array)
			{
				if (string.Equals(text, SPServerToServerProtocolConstants.NoBrowserSignIn, StringComparison.InvariantCultureIgnoreCase))
				{
					string text2 = string.Format("No-Cookie Claim does exist, don't issue the cookie.", new object[0]);
					ULS.SendTraceTag(23651999U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler: SetResponseCookies: {0}", new object[] { text2 });
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06012944 RID: 76100 RVA: 0x007215B8 File Offset: 0x0071F7B8
		private void SetResponseCookies()
		{
			IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
			if (withoutCreating == null)
			{
				ULS.SendTraceTag(4478239U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPOAuthNativeFlowHandler:SetResponseCookies: Cannot find IIdentityContext on current thread.");
				throw new InvalidOperationException();
			}
			SecurityToken identityToken = withoutCreating.SecurityToken;
			Uri appliesTo = SPAlternateUrl.ContextUri;
			SPAuthenticationSessionAttributes? sessionAttributes = new SPAuthenticationSessionAttributes?(SPAuthenticationSessionAttributes.IsSmartClient | withoutCreating.SessionAttributes);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenValidateBrowserSignin))
			{
				this.ValidateBrowserSignIn();
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenNativeClientFedAuthCookie) && SPOAuthNativeClientAuthenticationService.IsFedAuthCookieRequest())
			{
				ULS.SendTraceTag(21804239U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler:SetResponseCookies: Fed Auth cookie request, set session attribute to browser.");
				sessionAttributes = new SPAuthenticationSessionAttributes?(SPAuthenticationSessionAttributes.IsBrowser | withoutCreating.SessionAttributes);
			}
			SecurityContext.RunAsProcess(delegate
			{
				identityToken = SPSecurityContext.SecurityTokenForNativeApplicationAuthentication(appliesTo, identityToken, SPFormsAuthenticationOption.None, sessionAttributes, true);
			});
			IClaimsIdentity claimsIdentityFromSecurityToken = SPSecurityContext.GetClaimsIdentityFromSecurityToken(identityToken);
			GenericXmlSecurityToken genericXmlSecurityToken = identityToken as GenericXmlSecurityToken;
			if (genericXmlSecurityToken != null)
			{
				identityToken = SPSecurityContext.GetSecurityToken(genericXmlSecurityToken);
			}
			claimsIdentityFromSecurityToken.BootstrapToken = identityToken;
			Microsoft.IdentityModel.Tokens.SessionSecurityToken sessionSecurityToken = new Microsoft.IdentityModel.Tokens.SessionSecurityToken(new ClaimsPrincipal(new IClaimsIdentity[] { claimsIdentityFromSecurityToken }), null, new DateTime?(identityToken.ValidFrom), new DateTime?(identityToken.ValidTo));
			SessionAuthenticationModule sessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule;
			sessionAuthenticationModule.AuthenticateSessionSecurityToken(sessionSecurityToken, true);
		}

		// Token: 0x06012945 RID: 76101 RVA: 0x00721710 File Offset: 0x0071F910
		private static void SendUserImpersonationRequired()
		{
			IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
			SPIncomingApplicationContext withoutCreating2 = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>();
			ULS.SendTraceTag(4478240U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Monitorable, "SPOAuthNativeFlowHandler: Sending 403 response since caller doesn't have User_Impersonation scope. Token Scope: '{0}', Diagnostics:[{1}]", new object[]
			{
				(withoutCreating2 != null) ? withoutCreating2.Context : "",
				(withoutCreating != null) ? SPOAuthNativeClientAuthenticationService.SPIIdentityContextDiagnostics.Create(withoutCreating).ToString() : ""
			});
			throw new ClientServiceException
			{
				ErrorInformation = new ErrorInformation(),
				ErrorInformation = 
				{
					HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Forbidden)
				}
			};
		}

		// Token: 0x06012946 RID: 76102 RVA: 0x0072179C File Offset: 0x0071F99C
		internal static bool RequestRequiresCookieEndPoint(HttpRequest httpRequest)
		{
			if (httpRequest == null)
			{
				throw new ArgumentNullException("httpRequest");
			}
			bool flag = false;
			NameValueCollection headers = httpRequest.Headers;
			string text = string.Empty;
			if (headers == null)
			{
				ULS.SendTraceTag(4478241U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: No request headers. Cookie Uri not required.");
				flag = false;
			}
			else if (string.IsNullOrWhiteSpace(text = headers["X-MS-CookieUri-Requested"]))
			{
				ULS.SendTraceTag(4478242U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: No cookie required header present.");
				flag = false;
			}
			else if (string.Equals(text, "t", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4478243U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOAuthNativeFlowHandler: Cookie-required-header is present with value True. Will include cookie_uri in 401 bearer challenge.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x06012947 RID: 76103 RVA: 0x00721838 File Offset: 0x0071FA38
		internal static bool IsCurrentAppRequestSupportTenantURI(HttpRequest httpRequest)
		{
			if (httpRequest == null)
			{
				throw new ArgumentNullException("httpRequest");
			}
			bool flag = false;
			NameValueCollection headers = httpRequest.Headers;
			string text = string.Empty;
			if (headers == null)
			{
				ULS.SendTraceTag(6946820U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Native client HttpRequest is NULL.");
				flag = false;
			}
			else if (string.IsNullOrWhiteSpace(text = headers["X-FeatureVersion"]))
			{
				ULS.SendTraceTag(6946821U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: No feature version header present.");
				flag = false;
			}
			else if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(6946822U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Current client request CommonURI in Authorization End Point.");
				flag = false;
			}
			else if (string.Equals(text, "1", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(6946823U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOAuthNativeFlowHandler: Current client request TenantURI in Authorization End Point.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400C3B2 RID: 50098
		private const string microsoftTeamsClientAppId = "1fec8e78-bce4-4aaf-ab1b-5451cc387264";

		// Token: 0x0400C3B3 RID: 50099
		private const string microsoftTeamsWebClientAppId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346";

		// Token: 0x0400C3B4 RID: 50100
		internal const string OutlookUserAgentPrefix = "Microsoft Office Outlook";

		// Token: 0x0400C3B5 RID: 50101
		internal static readonly Guid MsTeamsAppIdKillSwitch = new Guid("07aa5688-79c8-41c9-8b29-9d8602903115");

		// Token: 0x02001D54 RID: 7508
		internal class SPOAuthNativeClientAuthenticationServiceEndPoints
		{
			// Token: 0x17005A21 RID: 23073
			// (get) Token: 0x06012949 RID: 76105 RVA: 0x0072190D File Offset: 0x0071FB0D
			// (set) Token: 0x0601294A RID: 76106 RVA: 0x00721915 File Offset: 0x0071FB15
			public Uri CookieUri { get; set; }

			// Token: 0x0400C3B6 RID: 50102
			internal const string CookieEndPointRelativeUri = "/_api/SP.OAuth.NativeClient/Authenticate";
		}

		// Token: 0x02001D55 RID: 7509
		internal class SPOAuthNativeClientAuthenticationServiceHeader
		{
			// Token: 0x0400C3B8 RID: 50104
			public const string CookieUriRequiredHeader = "X-MS-CookieUri-Requested";

			// Token: 0x0400C3B9 RID: 50105
			public const string FeatureVersionHeader = "X-FeatureVersion";
		}

		// Token: 0x02001D56 RID: 7510
		internal class SPOAuthNativeClientAuthenticationServiceHeaderValue
		{
			// Token: 0x0400C3BA RID: 50106
			public const string TrueString = "t";

			// Token: 0x0400C3BB RID: 50107
			public const string FalseString = "f";

			// Token: 0x0400C3BC RID: 50108
			public const string Version_Zero = "0";

			// Token: 0x0400C3BD RID: 50109
			public const string Version_One = "1";
		}

		// Token: 0x02001D57 RID: 7511
		internal class SPIIdentityContextDiagnostics
		{
			// Token: 0x17005A22 RID: 23074
			// (get) Token: 0x0601294E RID: 76110 RVA: 0x00721936 File Offset: 0x0071FB36
			// (set) Token: 0x0601294F RID: 76111 RVA: 0x0072193E File Offset: 0x0071FB3E
			public IIdentityContext IdentityContext { get; private set; }

			// Token: 0x17005A23 RID: 23075
			// (get) Token: 0x06012950 RID: 76112 RVA: 0x00721947 File Offset: 0x0071FB47
			// (set) Token: 0x06012951 RID: 76113 RVA: 0x0072194F File Offset: 0x0071FB4F
			public string ActorNameId { get; private set; }

			// Token: 0x06012952 RID: 76114 RVA: 0x00721958 File Offset: 0x0071FB58
			private SPIIdentityContextDiagnostics()
			{
			}

			// Token: 0x06012953 RID: 76115 RVA: 0x00721960 File Offset: 0x0071FB60
			public static SPOAuthNativeClientAuthenticationService.SPIIdentityContextDiagnostics Create(IIdentityContext identityContext)
			{
				if (identityContext == null)
				{
					throw new ArgumentNullException("identityContext");
				}
				ClaimsIdentityCollection identity = identityContext.Identity;
				string text = string.Empty;
				IClaimsIdentity claimsIdentity;
				SPIdentityClaimSet spidentityClaimSet;
				Claim nameId;
				if (identity == null || identity.Count == 0)
				{
					ULS.SendTraceTag(6148448U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Couldn't find a single identity.");
				}
				else if ((claimsIdentity = identity[0]) == null)
				{
					ULS.SendTraceTag(6148449U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Identity is null.");
				}
				else if (claimsIdentity.Actor == null)
				{
					ULS.SendTraceTag(6148450U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Actor is null.");
				}
				else if ((spidentityClaimSet = SPIdentityClaimSet.CreateFromClaimsIdentity(claimsIdentity)) == null)
				{
					ULS.SendTraceTag(6148451U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Couldn't read actor claims.");
				}
				else if ((nameId = spidentityClaimSet.NameId) == null)
				{
					ULS.SendTraceTag(6148480U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIIdentityContextDiagnostics: Actor nameid claim is null.");
				}
				else
				{
					text = nameId.Value;
					ULS.SendTraceTag(6148481U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIIdentityContextDiagnostics: Actor name id claim value is '{0}'.", new object[] { text });
				}
				return new SPOAuthNativeClientAuthenticationService.SPIIdentityContextDiagnostics
				{
					IdentityContext = identityContext,
					ActorNameId = text
				};
			}

			// Token: 0x06012954 RID: 76116 RVA: 0x00721A89 File Offset: 0x0071FC89
			public override string ToString()
			{
				return string.Format("[IdentityType: {0}, TokenType: {1}, Actor: {2}]", this.IdentityContext.IdentityType.ToString(), this.IdentityContext.TokenType.ToString(), this.ActorNameId);
			}
		}
	}
}
