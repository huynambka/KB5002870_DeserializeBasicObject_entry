using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml;
using Cil;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.S2S.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Vroom.Exceptions;
using WinLive.SkyShared.Infrastructure.Utilities.Threading.Tasks;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPApplicationAuthenticationModule : IHttpModule
{
	internal static class SPApplicationAuthenticationHelper
	{
		public static string GetLoggedInUserNameOrDefault()
		{
			IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
			if (claimsIdentityFromContext == null)
			{
				SPGuestUserContextProperty withoutCreating = SPThreadContext.GetWithoutCreating<SPGuestUserContextProperty>();
				if (withoutCreating != null && withoutCreating.GuestUserContext != null && withoutCreating.GuestUserContext.IsAuthenticated)
				{
					return withoutCreating.GuestUserContext.Name;
				}
				return string.Empty;
			}
			return ((IIdentity)claimsIdentityFromContext).Name;
		}

		public static string GetLoggedInActorNameOrDefault()
		{
			IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
			if (claimsIdentityFromContext == null)
			{
				return string.Empty;
			}
			if (claimsIdentityFromContext.Actor == null)
			{
				return string.Empty;
			}
			return ((IIdentity)claimsIdentityFromContext.Actor).Name;
		}
	}

	private const string ADAL_ClientAuthenticate_Url = "/SP.OAuth.NativeClient/Authenticate";

	private const string ADAL_ClientChallenge_Header = "X-MS-CookieUri-Requested";

	private const string Application_AuthenticatenModule_Engaged = "Application_AuthenticatenModule_Engaged";

	private const string AuthHasRun = "RpsRequestModuleAuthHasRun";

	private const string MicrosoftNameIdentifierIssuer = "microsoft.sharepoint";

	private const int BypassFormDigestValidationForEmptyBearerHeader = 53015;

	private static readonly Guid ShareByLinkWithProofToken = new Guid("ceb20b8e-257b-4a86-9c26-ab109e704be3");

	private static readonly Guid UseUtilityLoadForSiteSubscription = new Guid("CE7AE541-ACBF-4204-88B1-68E01F1A1C05");

	private static readonly Guid VroomErrorFormatting = new Guid("C594A671-1168-4461-867F-040A9C47F005");

	private static readonly Guid IgnoreAuthenticationFor308Redirect = new Guid("b25cb297-d034-469d-83fb-f97625d0e898");

	private static readonly Guid LogClientIdAndTokenType = new Guid("e55817f2-bc2d-4ac0-b373-aa093692f8e2");

	private static readonly Guid CheckClaimsForLoopbackTokens = new Guid("712b4525-2ac5-4163-86ee-65e22457f45a");

	private static readonly Guid Avoid401SuppressionForExcelAddIn = new Guid("28615e16-1790-477d-9fe6-6663e66ec10c");

	private static readonly Guid CheckIsWorkflowClaim = new Guid("dab1cecc-467c-486e-aa7f-7a6cb38671af");

	private static readonly Guid TrustedNetworkStopSettingBypass = new Guid("28bd9e51-acba-43e5-b8f1-d62445b5187c");

	private static readonly Guid ReadTokenFromBodyForDocAspx = new Guid("bb00a0b1-4900-4f05-a775-eb8763fc2eb9");

	private static readonly Guid MarkMediaServiceRequestsForPolicy = new Guid("a5013c66-3d6f-4deb-aa95-3c17e4f36fd9");

	private static readonly Guid SetSiteLevelPolicyFlagsForAllMediaServiceRequests = new Guid("51b8b440-91a2-4b14-b16d-d90bf349e5c9");

	private SPJsonWebSecurityTokenHandler m_JsonWebSecurityTokenHandler;

	private static SPApplicationAuthenticationAllowedEndPoint[] s_AllowedEndPoints;

	private static SPApplicationAuthenticationAllowedEndPoint[] s_AllowedPreAuthEndPoints;

	private static SPApplicationAuthenticationAllowedEndPoint[] s_AllowedAppPlusUserWopiEndPoints;

	private static SPApplicationAuthenticationAllowedEndPoint[] s_AllowedQueryStringNoAuthEndPoints;

	private static readonly Regex mediaServiceUserAgentsRegex;

	private static readonly Guid IgnoreAuthenticationForThrottlingForVroomKillSwitch;

	private SPJsonWebSecurityTokenHandler JsonWebSecurityTokenHandler
	{
		get
		{
			if (m_JsonWebSecurityTokenHandler == null)
			{
				m_JsonWebSecurityTokenHandler = CreateJsonWebSecurityTokenHandler();
			}
			return m_JsonWebSecurityTokenHandler;
		}
	}

	internal static bool IsApplicationAuthenticationModuleEngaged
	{
		get
		{
			object obj = SPThreadContext.Get("Application_AuthenticatenModule_Engaged");
			if (obj == null || !(obj is bool))
			{
				return false;
			}
			return (bool)obj;
		}
	}

	public void Dispose()
	{
	}

	public void Init(HttpApplication context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.AuthenticateRequest += AuthenticateRequest;
		context.PreSendRequestHeaders += PreSendRequestHeaders;
	}

	private void AuthenticateRequest(object sender, EventArgs e)
	{
		//IL_0283: Expected O, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		using (ComponentTracer.Create(ComponentId.OAuth, "AuthenticateRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 227))
		{
			using SPIdentityReliabilityMonitorAuthenticateRequest sPIdentityReliabilityMonitorAuthenticateRequest = new SPIdentityReliabilityMonitorAuthenticateRequest(sender as HttpApplication, "/SP.OAuth.NativeClient/Authenticate");
			HttpApplication httpApplication = sender as HttpApplication;
			HttpContext context = httpApplication.Context;
			SPFederationAuthenticationModule current = SPFederationAuthenticationModule.Current;
			Guid guid = new Guid("ad8eafc4-9c6d-45f4-89a2-eb28c5f59c85");
			if (!SPKillSwitch.IsActivated(guid, "6/04/2016", "Clear Evo outgoing token context on thread."))
			{
				ULS.SendTraceTag(19224070u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Clear outgoing token context from SpThreadContext ");
				SPOutgoingContext val = null;
				SPThreadContext.Set<SPOutgoingContext>(val);
				SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
			}
			if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.OAuthCrossTenantFeature, "09/16/2016", "OAuth Cross Tenant Call."))
			{
				ULS.SendTraceTag(20227210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Clear cross tenant token context from SpThreadContext ");
				SPCrossTenantContext val2 = null;
				SPThreadContext.Set<SPCrossTenantContext>(val2);
				SPThreadContext.GetWithoutCreating<SPCrossTenantContext>();
			}
			if (!ShouldTryApplicationAuthentication(context, current))
			{
				sPIdentityReliabilityMonitorAuthenticateRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18990616u), "Not an OAuthRequest.");
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthPutAuthModuleProgressInContext) && SPUtility.IsOfficeClientIDCRLRequest(context))
				{
					SPThreadContext.Set("Application_AuthenticatenModule_Engaged", (object)true);
				}
				return;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthPutAuthModuleProgressInContext))
			{
				ULS.SendTraceTag(33568350u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Should Try Application Authentication.");
				SPThreadContext.Set("Application_AuthenticatenModule_Engaged", (object)true);
			}
			string tokenType = "";
			try
			{
				SPClaimsCounterScope val3 = new SPClaimsCounterScope();
				try
				{
					SPMonitoredScope val4 = new SPMonitoredScope("Application Authentication Pipeline", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						if (ConstructIClaimsPrincipalAndSetThreadIdentity(httpApplication, context, current, out tokenType))
						{
							OAuthMetricsEventHelper.LogOAuthMetricsEvent(tokenType, (QosErrorType)0, (string)null);
							if ((SPPersistedObject)null != (SPPersistedObject)(object)SPFarm.Local && SPFarm.Local.ServerDebugFlags != null && !SPFarm.Local.ServerDebugFlags.Contains(53015))
							{
								SPApplicationRequestHelper.SetIsAuthenticatedOAuthRequest(context?.Request);
							}
							if (!SPKillSwitch.IsActivated(LogClientIdAndTokenType, "01/10/2018", "Log Client Id and Token Type.") && SPAppRequestContext.Current != null)
							{
								ULS.SendTraceTag(34936077u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Client Id : {0}. Token Type : {1}.", new object[2]
								{
									SPAppRequestContext.Current.ClientId,
									tokenType
								});
							}
							ULS.SendTraceTag(1876947u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule Authentication finished successfully for user:{0} and actor:{1}", new object[2]
							{
								SPApplicationAuthenticationHelper.GetLoggedInUserNameOrDefault(),
								SPApplicationAuthenticationHelper.GetLoggedInActorNameOrDefault()
							});
							sPIdentityReliabilityMonitorAuthenticateRequest.Success();
						}
						else
						{
							OAuthMetricsEventHelper.LogOAuthMetricsEvent(tokenType, (QosErrorType)1, "Can't sign in using token.");
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			catch (SPOAuthException ex)
			{
				SPOAuthException ex2 = ex;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSupportOAuthErrorForPartners))
				{
					TryHandleAuthenticateRequestError(context, (Exception)(object)ex2);
				}
				else
				{
					try
					{
						SPOAuthExceptionSerializationData serializationData = ex2.GetSerializationData();
						context.Response.Headers["x-ms-diagnostics"] = serializationData.DiagnosticHeader;
						context.Response.Headers["SP-REQUEST-DIAGNOSTIC-BODY"] = serializationData.ErrorResponseBody;
						ULS.SendTraceTag(2377296u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Error authenticating request, Error details: Header: {0}, Body: {1}", new object[2] { serializationData.DiagnosticHeader, serializationData.ErrorResponseBody });
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(2377297u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Error serializing SPOAuthException: {0}, exception details: {1}", new object[2] { ex2, ex3 });
					}
				}
				sPIdentityReliabilityMonitorAuthenticateRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18695389u), ((Exception)(object)ex2).Message);
				OAuthMetricsEventHelper.LogOAuthMetricsEvent(tokenType, (QosErrorType)1, ((Exception)(object)ex2).Message);
				throw;
			}
			catch (FaultException ex4)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSupportOAuthErrorForPartners))
				{
					SPGenericOAuthException exception = new SPGenericOAuthException((Exception)ex4);
					TryHandleAuthenticateRequestError(context, (Exception)(object)exception);
				}
				else
				{
					try
					{
						SPOAuthExceptionSerializationData serializationData2 = ((SPOAuthException)new SPGenericOAuthException((Exception)ex4)).GetSerializationData();
						context.Response.Headers["x-ms-diagnostics"] = serializationData2.DiagnosticHeader;
						context.Response.Headers["SP-REQUEST-DIAGNOSTIC-BODY"] = serializationData2.ErrorResponseBody;
						ULS.SendTraceTag(2377298u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Error authenticating request, Error details { Header: {0}, Body: {1} }", new object[2] { serializationData2.DiagnosticHeader, serializationData2.ErrorResponseBody });
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(2377299u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Error serializing FaultException: {0}, exception details: {1}", new object[2] { ex4, ex5 });
					}
				}
				sPIdentityReliabilityMonitorAuthenticateRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18695390u), ex4.Message);
				OAuthMetricsEventHelper.LogOAuthMetricsEvent(tokenType, (QosErrorType)1, ex4.Message);
				throw;
			}
			catch (Exception ex6)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSupportOAuthErrorForPartners))
				{
					TryHandleAuthenticateRequestError(context, ex6);
				}
				else
				{
					ULS.SendTraceTag(2377300u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Failed to authenticate request, unknown error. Exception details: {0}", new object[1] { ex6 });
				}
				sPIdentityReliabilityMonitorAuthenticateRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18695391u), ex6.Message);
				OAuthMetricsEventHelper.LogOAuthMetricsEvent(tokenType, (QosErrorType)2, ex6.Message);
				throw;
			}
		}
	}

	internal static bool IsRPSAuthenticationModuleEngaged()
	{
		bool flag = false;
		try
		{
			if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items.Contains("RpsRequestModuleAuthHasRun"))
			{
				return (bool)HttpContext.Current.Items["RpsRequestModuleAuthHasRun"];
			}
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33698466u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Tried to check that this request has the authentication event run but got exception. Exception: '{0}'.", new object[1] { ex.Message });
			return false;
		}
	}

	private static void TryHandleAuthenticateRequestError(HttpContext httpContext, Exception exception)
	{
		try
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(22332750u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "httpContext", httpContext);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22332751u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "exception", exception);
			if (FileServiceHelper.IsCurrentRequestVroomCall(httpContext) && HandleVroomOAuthErrorLogic(httpContext, exception))
			{
				ULS.SendTraceTag(22332752u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "TryHandleAuthenticateRequestError: Error handled by Vroom API. Ex: '{0}'.", new object[1] { exception.ToString() });
			}
			else
			{
				ULS.SendTraceTag(22332753u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "TryHandleAuthenticateRequestError: Using default logic. Ex: '{0}'.", new object[1] { exception.ToString() });
				HandleDefaultOAuthErrorLogic(httpContext, exception);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22332754u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "TryHandleAuthenticateRequestError: Failure encountered. Exception: '{0}'. OriginalException: '{1}'.", new object[2]
			{
				ex.ToString(),
				exception.ToString()
			});
		}
	}

	private static bool HandleVroomOAuthErrorLogic(HttpContext httpContext, Exception exception)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(22332755u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "httpContext", httpContext);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22332756u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "exception", exception);
		if (!SPKillSwitch.IsActivated(VroomErrorFormatting, "07/28/2017", "VroomErrorFormatting"))
		{
			HttpResponseMessage errorResponseFromException = VroomExceptionConverter.GetErrorResponseFromException(exception);
			httpContext.Response.StatusCode = (int)errorResponseFromException.StatusCode;
			TaskExtensions.RunToCompletion(errorResponseFromException.Content.CopyToAsync(httpContext.Response.OutputStream), -1, default(CancellationToken));
			return true;
		}
		return false;
	}

	private static void HandleDefaultOAuthErrorLogic(HttpContext httpContext, Exception exception)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(22332757u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "httpContext", httpContext);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22332758u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "exception", exception);
		SPOAuthException ex = (SPOAuthException)(object)((exception is SPOAuthException) ? exception : null);
		if (ex != null)
		{
			try
			{
				SPOAuthExceptionSerializationData serializationData = ex.GetSerializationData();
				if (serializationData == null)
				{
					ULS.SendTraceTag(22332759u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "HandleDefaultOAuthErrorLogic: Could not build error details. Original exception: '{0}'.", new object[1] { ((object)ex).ToString() });
				}
				else
				{
					httpContext.Response.Headers["x-ms-diagnostics"] = serializationData.DiagnosticHeader;
					httpContext.Response.Headers["SP-REQUEST-DIAGNOSTIC-BODY"] = serializationData.ErrorResponseBody;
					ULS.SendTraceTag(22332760u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "HandleDefaultOAuthErrorLogic: Error authenticating request, Error details: Header: '{0}', Body: '{1}' ", new object[2] { serializationData.DiagnosticHeader, serializationData.ErrorResponseBody });
				}
				return;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22332761u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "HandleDefaultOAuthErrorLogic: Could not handle SPOAuthException. Ex: '{0}'. OriginalException: '{1}'.", new object[2]
				{
					ex2.ToString(),
					((object)ex).ToString()
				});
				return;
			}
		}
		ULS.SendTraceTag(22332762u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "HandleDefaultOAuthErrorLogic: Unknown error encountered. Original exception: '{0}'.", new object[1] { exception.ToString() });
	}

	private static bool ShouldTryApplicationAuthentication(HttpContext httpContext, SPFederationAuthenticationModule fam)
	{
		if (!IsClaimsMode((WSFederationAuthenticationModule)(object)fam))
		{
			ULS.SendTraceTag(2377301u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: This is not Claims-Enabled web application, can't try to perform application authentication.");
			return false;
		}
		string authorizationHeader = GetAuthorizationHeader(httpContext.Request);
		string accessToken = null;
		if (SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			if (TryMatchAllowedApplicationPreAuthEndPoint(SPAlternateUrl.ContextUri, out var ep))
			{
				string[] source = new string[3] { "wopiembedframe.aspx", "doc.aspx", "WopiFrame.aspx" };
				if (ep.RelativeEndPoint.EndsWith("wopiembedframe.aspx", StringComparison.OrdinalIgnoreCase) || (!SPKillSwitch.IsActivated(ReadTokenFromBodyForDocAspx, "03/21/2018", "Read token from body for doc.aspx") && source.Any((string x) => ep.RelativeEndPoint.EndsWith(x, StringComparison.OrdinalIgnoreCase))))
				{
					ULS.SendTraceTag(16783395u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Attempting to parse the accesstoken from the post body of wopiembedframe.aspx");
					TryParseOAuthTokenFromEncodedBody(httpContext.Request, out accessToken);
				}
			}
		}
		if (!string.IsNullOrEmpty(authorizationHeader) && accessToken == null)
		{
			if (false && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenBadgerToken) && SPApplicationRequestHelper.IsBadgerHeader(authorizationHeader))
			{
				ULS.SendTraceTag(34936078u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Authorization header contains Badger, Perform application authentication.");
			}
			else if (!SPApplicationRequestHelper.IsOAuthHeader(authorizationHeader))
			{
				ULS.SendTraceTag(2377303u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Authorization header doesn't contain Bearer, can't try to perform application authentication.");
				return false;
			}
		}
		else if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && !string.IsNullOrEmpty(accessToken))
		{
			ULS.SendTraceTag(16783424u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Found access token in the post body of wopiembedframe.aspx");
		}
		else
		{
			if ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) || !TryParseOAuthTokenFromQueryParam(httpContext.Request, out accessToken)) && (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenHashedProofToken) || !TryParseHashedProofTokenFromQueryParam(httpContext.Request, out accessToken)))
			{
				ULS.SendTraceTag(2377304u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: There is no Authorization header, can't try to perform application authentication.");
				return false;
			}
			ULS.SendTraceTag(17667010u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Found proof token in query string.");
		}
		if (!TryMatchAllowedApplicationEndPoint(SPAlternateUrl.ContextUri, out var _))
		{
			string text = ((SPAlternateUrl.ContextUri == null) ? null : SPAlternateUrl.ContextUri.AbsoluteUri);
			ULS.SendTraceTag(17105610u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Endpoint {0} is not allowed for Application Authentication.", new object[1] { text });
			return false;
		}
		return true;
	}

	private static string GetAuthorizationHeader(HttpRequest request)
	{
		return request?.Headers[HttpRequestHeader.Authorization.ToString()];
	}

	private bool ConstructIClaimsPrincipalAndSetThreadIdentity(HttpApplication httpApplication, HttpContext httpContext, SPFederationAuthenticationModule fam, out string tokenType)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected O, but got Unknown
		if (httpContext == null)
		{
			throw new ArgumentNullException("httpContext");
		}
		if (fam == null)
		{
			throw new ArgumentNullException("fam");
		}
		tokenType = "";
		SPIdentityProofToken identityProofToken = null;
		SPIncomingTokenContext tokenContext;
		using (ComponentTracer.Create(ComponentId.OAuthExtractValidateToken, "ConstructIClaimsPrincipalAndSetThreadIdentity", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 749))
		{
			if (!TryExtractAndValidateToken(httpContext, out tokenContext, out identityProofToken))
			{
				ULS.SendTraceTag(832154u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Couldn't find a valid token in the request.");
				return false;
			}
		}
		if (!SPKillSwitch.IsActivated(LogClientIdAndTokenType, "01/10/2018", "Log Client Id and Token Type."))
		{
			tokenType = ((object)tokenContext.IdentityType).ToString();
		}
		tokenContext.SetOnThread();
		if ((int)tokenContext.TokenType != 3 && httpApplication != null && !SPSecurityTokenServiceManager.LocalOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(SPAlternateUrl.ContextUri.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			SendSSLRequiredResponse(httpApplication);
		}
		SecurityToken securityToken = tokenContext.SecurityToken;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(1676608u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Token received is not JsonWebSecurityToken.");
			return false;
		}
		if (HandleAnonymousRequest(httpContext))
		{
			ULS.SendTraceTag(1951686u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Anonymous user + Application request, setting thread identity to anonymous.");
			if (SPIncomingTokenContext.IsLoopbackToken(val))
			{
				SetIncomingApplicationContext(val);
			}
			SetIncomingApplicationScope(val);
			return true;
		}
		if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.OauthTokenActorNotMatchVelocityCacheAccessDeniedBugFix, (FlightEnvironment)3))
		{
			if (tokenContext.Identity.Count <= 0)
			{
				ULS.SendTraceTag(7873600u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Identity missing.");
				return false;
			}
			IClaimsIdentity val2 = tokenContext.Identity[0];
			if (val2 == null)
			{
				ULS.SendTraceTag(7873569u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Incoming token doesn't have user identity.");
				return false;
			}
			IClaimsIdentity val3 = val2.Actor;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity))
			{
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyClientAppIdAsIdentity);
				bool flag2 = IsServiceAssertedAppV1(val2);
				if ((IsAppAssertedUserV1(val2) || (flag && flag2)) && SPIncomingServerToServerProtocolIdentityHandler.IsClientAppAsIdentityAllowed(val2))
				{
					ULS.SendTraceTag(17184970u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: ConstructIClaimsPrincipalAndSetThreadIdentity: App Asserted User V1 token, so making ClientAppId identity as incoming identity.");
					IClaimsIdentity val4 = (IClaimsIdentity)new ClaimsIdentity();
					Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "tid");
					Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "clientappid");
					if (flag && flag2)
					{
						if (singleClaim == null)
						{
							ULS.SendTraceTag(21084257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Tenant ID is null, so using incomingActorIdentity to get Tenant Id.");
							singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val3.Claims, "tid");
						}
						if (singleClaim2 == null)
						{
							ULS.SendTraceTag(21084258u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Client App Id is null, so using incomingActorIdentity to get Client App Id.");
							singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(val3.Claims, "clientappid");
						}
					}
					if (singleClaim != null && singleClaim2 != null && !string.IsNullOrEmpty(singleClaim2.Value) && !string.IsNullOrEmpty(singleClaim.Value))
					{
						val4.Claims.Add(new Claim(SPClaimTypes.NameId, singleClaim2.Value + "@" + singleClaim.Value));
						val3 = val4;
						ULS.SendTraceTag(17393538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Successfully generated client App Identity and set it as incomingActorIdentity. Client App Name Id: '{0}'", new object[1] { singleClaim2.Value + "@" + singleClaim.Value });
						if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StoreAssertingIdentity))
						{
							Claim singleClaim3 = SPClaimCollectionExtensions.GetSingleClaim(val2.Actor.Claims, "appid");
							tokenContext.TryToSetAssertingAppSetOnSharedRequestContext(singleClaim3.Value);
						}
					}
					else
					{
						ULS.SendTraceTag(17393539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Failed to generated client App Identity.");
					}
				}
				else
				{
					ULS.SendTraceTag(17184971u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: ConstructIClaimsPrincipalAndSetThreadIdentity: App Asserted User V1 token, so keep actor identity as incoming identity.");
				}
			}
			if (val3 != null)
			{
				ULS.SendTraceTag(7873570u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Incoming token contains actor. Trying to attach it to current thread. Incoming Actor Identity: '{0}'", new object[1] { ((IIdentity)val3).Name });
				IClaimsIdentity actorIdentity = SPIncomingServerToServerProtocolIdentityHandler.CreateLocalActorIdentity(SPAlternateUrl.ContextUri, val3);
				AttachActorIdentityToThread(actorIdentity);
			}
			else
			{
				ULS.SendTraceTag(7873571u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Incoming token does not contain an actor.");
			}
		}
		bool flag3 = false;
		using (tokenContext.CreatePerformanceScope())
		{
			bool flag4 = false;
			SessionSecurityToken sessionToken;
			using (ComponentTracer.Create(ComponentId.OAuthReadSessionTokenFromCache, "ConstructIClaimsPrincipalAndSetThreadIdentity", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 986))
			{
				flag4 = TryReadSessionTokenFromCache(val, out sessionToken);
			}
			if (flag4)
			{
				SPMonitoredScope val5 = new SPMonitoredScope("Setting thread identity using token from Cache", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					SignInFromCache(sessionToken);
					flag3 = true;
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenPassSharingSessionIdForAccessTokens))
				{
					ULS.SendTraceTag(23475350u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Signed in using token cache.");
				}
			}
			else
			{
				bool flag5 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenHashedProofToken);
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) && identityProofToken != null)
				{
					using (ComponentTracer.Create(ComponentId.OAuthSignInProofToken, "ConstructIClaimsPrincipalAndSetThreadIdentity", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 1010))
					{
						SignInProofToken(httpContext, val, identityProofToken);
					}
					ULS.SendTraceTag(17667011u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Signed in using proof token.");
					flag3 = true;
				}
				else if (SPIncomingTokenContext.IsLoopbackToken(val) && (!flag5 || !SPIdentityProofTokenUtilities.IsHashedProofToken(val)))
				{
					if (!SPIncomingTokenContext.RequiresAuthenticationToken(val))
					{
						SignInLoopbackToken(httpContext, val);
						ULS.SendTraceTag(2450382u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Signed in using loopback token.");
						flag3 = true;
					}
					else
					{
						ULS.SendTraceTag(6624838u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Cannot sign in using loopback token, since it has requiresAuthenticationToken flag.");
						flag3 = false;
					}
				}
				else if ((!flag5 || !SPIdentityProofTokenUtilities.IsHashedProofToken(val)) && TrySignInUsingUserLoginTokenCache(tokenContext))
				{
					ULS.SendTraceTag(2450383u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Signed in using user token cache.");
					flag3 = true;
				}
				else
				{
					SignInServerToServerToken(val);
					ULS.SendTraceTag(2450384u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Signed in by STS roundtrip.");
					flag3 = true;
				}
			}
		}
		if (flag3)
		{
			if (SPIncomingTokenContext.IsLoopbackToken(val))
			{
				SetIncomingApplicationContext(val);
			}
			ULS.SendTraceTag(6584270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: AuthenticatedWopi flight enabled.");
			_ = httpContext.Request.QueryString["access_token"];
			_ = httpContext.Request.Headers["X-WOPI-Proof"];
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppPlusUserProofToken) && tokenContext.IsHashedProofTokenScenario)
		{
			SPAppRequestContext.InitCurrent(httpContext);
		}
		return flag3;
	}

	private static bool IsAppAssertedUserV1(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, "ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("app_asserted_user_v1", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsServiceAssertedAppV1(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, "ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("service_asserted_app_v1", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsClientAppAssertionAllowed(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, "appid");
		if (singleClaim == null)
		{
			return false;
		}
		return SPEvoStsAppsPermManager.IsClientAppAssertionAllowed(singleClaim.Value);
	}

	private bool TrySignInUsingUserLoginTokenCache(SPIncomingTokenContext tokenContext)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected O, but got Unknown
		if (tokenContext == null)
		{
			throw new ArgumentNullException("tokenContext");
		}
		if (SPSecurityTokenServiceManager.LocalOrThrow.DisableCacheOptimizationForIncomingOAuthRequest)
		{
			ULS.SendTraceTag(2450385u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Using user token cache is disabled.");
			return false;
		}
		if ((int)tokenContext.IdentityType != 1 && (int)tokenContext.IdentityType != 3)
		{
			ULS.SendTraceTag(2450386u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: OAuth request has to be either User or User+App to try to use user token cache. Current request type:{0}.", new object[1] { ((object)tokenContext.IdentityType).ToString() });
			return false;
		}
		IClaimsIdentity val = tokenContext.Identity[0];
		if (val == null)
		{
			ULS.SendTraceTag(2450387u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Incoming token doesn't have user identity.");
			return false;
		}
		if (!TrySignInUserFromCache(tokenContext))
		{
			return false;
		}
		if (!SPConfigUtility.IsCodeEnabled(ExpFeatureId.OauthTokenActorNotMatchVelocityCacheAccessDeniedBugFix, (FlightEnvironment)3))
		{
			IClaimsIdentity val2 = val.Actor;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity))
			{
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyClientAppIdAsIdentity);
				bool flag2 = IsServiceAssertedAppV1(val);
				if ((IsAppAssertedUserV1(val) || (flag && flag2)) && IsClientAppAssertionAllowed(val.Actor))
				{
					ULS.SendTraceTag(17184972u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: App Asserted User V1 token, so make ClientAppId identity as incoming identity.");
					IClaimsIdentity val3 = (IClaimsIdentity)new ClaimsIdentity();
					Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "tid");
					Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "clientappid");
					if (flag && flag2)
					{
						if (singleClaim == null)
						{
							ULS.SendTraceTag(21084259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Tenant ID is null, so using incomingActorIdentity to get Tenant Id.");
							singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "tid");
						}
						if (singleClaim2 == null)
						{
							ULS.SendTraceTag(21084288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Client App ID is null, so using incomingActorIdentity to get Client App Id.");
							singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "clientappid");
						}
					}
					val3.Claims.Add(new Claim(SPClaimTypes.NameId, singleClaim2.Value + "@" + singleClaim.Value));
					val2 = val3;
				}
				else
				{
					ULS.SendTraceTag(17184973u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: This is not App Asserted User V1 token, so keep actor as incoming identity.");
				}
			}
			if (val2 != null)
			{
				ULS.SendTraceTag(2450388u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Incoming token contains actor. Trying to attach it to current thread. Incoming Actor Identity:{0}", new object[1] { ((IIdentity)val2).Name });
				IClaimsIdentity actorIdentity = SPIncomingServerToServerProtocolIdentityHandler.CreateLocalActorIdentity(SPAlternateUrl.ContextUri, val2);
				AttachActorIdentityToThread(actorIdentity);
			}
			else
			{
				ULS.SendTraceTag(2450389u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Incoming token does not contain an actor.");
			}
		}
		return true;
	}

	private void AttachActorIdentityToThread(IClaimsIdentity actorIdentity)
	{
		if (actorIdentity == null)
		{
			throw new ArgumentNullException("actorIdentity");
		}
		SPSecurity.SetIncomingAppIdentity(actorIdentity);
		ULS.SendTraceTag(2450390u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Attached actor identity to current thread. Actor Identity:{0}.", new object[1] { ((IIdentity)actorIdentity).Name });
	}

	private static bool TrySignInUserFromCache(SPIncomingTokenContext tokenContext)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		if (tokenContext == null)
		{
			throw new ArgumentNullException("tokenContext");
		}
		IClaimsIdentity val = tokenContext.Identity[0];
		if (val == null)
		{
			return false;
		}
		if (!TryBuildCacheKey(val, out var cacheKey))
		{
			ULS.SendTraceTag(2450391u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Failed to build cache key for user {0}", new object[1] { ((IIdentity)val).Name });
			return false;
		}
		SPTokenCache current = SPTokenCache.Current;
		if (current == null)
		{
			ULS.SendTraceTag(2450392u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)15, "SPApplicationAuthenticationModule: No token cache available");
			return false;
		}
		string text = string.Empty;
		SPMonitoredScope val2 = new SPMonitoredScope("Getting Site Subscription Id", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			text = ((!SPKillSwitch.IsActivated(UseUtilityLoadForSiteSubscription, "7/24/2017", "Use the SPUtility to load the site subscription from URI.")) ? current.GetSiteSubscriptionIdFromUri(SPAlternateUrl.ContextUri) : SPTokenCache.GetSubscriptionIdFromContext(SPAlternateUrl.ContextUri.AbsoluteUri));
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(2450393u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Looking up token cache. [SiteSubscriptionId: {0}], [CacheKey: {1}]", new object[2] { text, cacheKey });
		SecurityToken securityToken = current.TryGetCachedToken(text, cacheKey);
		SessionSecurityToken val3 = (SessionSecurityToken)(object)((securityToken is SessionSecurityToken) ? securityToken : null);
		if (val3 == null)
		{
			ULS.SendTraceTag(2450394u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: User token does not exist in token cache.");
			return false;
		}
		ULS.SendTraceTag(2450395u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Found user token in token cache.");
		SPMonitoredScope val4 = new SPMonitoredScope("Setting thread identity using token from Cache using User Login Token", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SignInFromCache(val3);
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		return true;
	}

	private static bool TryBuildCacheKey(IClaimsIdentity userIdentity, out string cacheKey)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Invalid comparison between Unknown and I4
		if (userIdentity == null)
		{
			throw new ArgumentNullException("userIdentity");
		}
		cacheKey = null;
		SPIdentityContext val = SPIdentityContext.Create(userIdentity);
		Claim val2 = null;
		Claim val3 = null;
		bool flag = true;
		foreach (JsonWebTokenClaim outboundS2SClaim in val.GetOutboundS2SClaims())
		{
			if (SPClaimTypes.Equals(outboundS2SClaim.ClaimType, "nameid"))
			{
				val2 = new Claim(SPClaimTypes.NameId, outboundS2SClaim.Value);
			}
			else if (SPClaimTypes.Equals(outboundS2SClaim.ClaimType, "nii"))
			{
				val3 = new Claim(SPClaimTypes.NameIdIssuer, outboundS2SClaim.Value);
			}
			else if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenFixOAuthCacheBugForACS))
			{
				ULS.SendTraceTag(2450396u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Can't reliably build a cache key. [ClaimType: {0}, ClaimValue:{1}] found in incoming token", new object[2] { outboundS2SClaim.ClaimType, outboundS2SClaim.Value });
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (val2 == null || val3 == null)
		{
			ULS.SendTraceTag(2450397u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Can't build a cache key, NameId claim or NameIdIssuer are null. [NameId:{0}], [NameIdIssuer:{1}]", new object[2] { val2, val3 });
			return false;
		}
		Claim val4 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToInternal(val3);
		if (val4 == null)
		{
			val4 = val3;
		}
		ULS.SendTraceTag(2450398u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Encoding cache key. Available values: [IdentityProvider:{0}] [NameId:{1}]", new object[2] { val4.Value, val2.Value });
		SPOriginalIssuerType originalIssuerTypeForIdentityProviderType = SPOriginalIssuers.GetOriginalIssuerTypeForIdentityProviderType(SPIdentityProviders.GetIdentityProviderType(val4.Value));
		string text = SPClaimProviderManager.EncodeProviderUserKey(originalIssuerTypeForIdentityProviderType, SPOriginalIssuers.GetIssuerIdentifier(val4.Value), val2.Value);
		if (string.IsNullOrEmpty(text))
		{
			if ((int)originalIssuerTypeForIdentityProviderType != 116)
			{
				ULS.SendTraceTag(3526869u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Generating Provider User Key failed for NameId: '{0}' and IdentityProvider: '{1}'", new object[2] { val2.Value, val4.Value });
			}
			return false;
		}
		ULS.SendTraceTag(2450399u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Decoding userKey {0}", new object[1] { text });
		SPClaim val5 = SPClaimEncodingManager.DecodeClaim(text);
		cacheKey = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(val5.ClaimType, val5.Value, val5.ValueType, val5.OriginalIssuer);
		ULS.SendTraceTag(2450400u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Generated cachekey {0}", new object[1] { cacheKey });
		return true;
	}

	private bool HandleAnonymousRequest(HttpContext context)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between I4 and Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between I4 and Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPIncomingOAuthIdentityType val = SPApplicationRequestHelper.IncomingOAuthIdentityType(context);
		if (5 == (int)val || 4 == (int)val)
		{
			ULS.SendTraceTag(21008713u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Anonymous OAuth request: true");
			return true;
		}
		return false;
	}

	private static void SignInFromCache(SessionSecurityToken sessionSecurityToken)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		SPSessionAuthenticationModule sessionModule = FederatedAuthentication.SessionAuthenticationModule as SPSessionAuthenticationModule;
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			((SessionAuthenticationModule)sessionModule).AuthenticateSessionSecurityToken(sessionSecurityToken, false);
		});
	}

	private static void SignInServerToServerToken(JsonWebSecurityToken token)
	{
		GetLocallyIssuedToken(token);
	}

	private void SignInLoopbackToken(HttpContext httpContext, JsonWebSecurityToken token)
	{
		if (IsGuestUser(token))
		{
			SetUserIdInThreadContext(httpContext, token);
		}
		else
		{
			GetLocallyIssuedTokenForLoopbackToken(token);
		}
		SetIncomingApplicationContext(token);
	}

	private void SignInProofToken(HttpContext httpContext, JsonWebSecurityToken token, SPIdentityProofToken proofIdentityToken)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected O, but got Unknown
			_ = SPAlternateUrl.ContextUri;
			SPAuthenticationSessionAttributes? val = (SPAuthenticationSessionAttributes)2;
			SecurityToken securityToken = SPSecurityContext.SecurityTokenForProofTokenAuthentication(proofIdentityToken.IdentityToken, proofIdentityToken.ProofToken, val);
			ULS.SendTraceTag(17667013u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Calling Authenticate User");
			IClaimsPrincipal val2 = SPFederationAuthenticationModule.AuthenticateUser(securityToken);
			SessionSecurityToken val3 = new SessionSecurityToken(val2, (string)null, (DateTime?)securityToken.ValidFrom, (DateTime?)securityToken.ValidTo);
			SPSessionAuthenticationModule sPSessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule as SPSessionAuthenticationModule;
			ULS.SendTraceTag(17667015u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Calling AuthenticateSessionSecurityToken");
			((SessionAuthenticationModule)sPSessionAuthenticationModule).AuthenticateSessionSecurityToken(val3, false);
			SPTokenCache current = SPTokenCache.Current;
			ULS.SendTraceTag(17667017u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Calling WriteToken");
			((SessionSecurityTokenHandler)current).WriteToken(val3);
		});
	}

	private void SetIncomingApplicationContext(JsonWebSecurityToken token)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(token, "appctx");
		if (singleClaim == null)
		{
			ULS.SendTraceTag(1680269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule token doesn't have application context claim");
		}
		else
		{
			SPThreadContext.Set<SPIncomingApplicationContext>(new SPIncomingApplicationContext(singleClaim.Value));
		}
	}

	private void SetIncomingApplicationContextForAuthenticatedWopiRequest(string wopiAccessToken, JsonWebSecurityToken authToken)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(wopiAccessToken))
		{
			throw new ArgumentNullException("wopiAccessToken");
		}
		if (authToken == null)
		{
			throw new ArgumentNullException("authToken");
		}
		JsonWebSecurityToken val = null;
		try
		{
			SecurityToken securityToken = ((JsonWebSecurityTokenHandler)JsonWebSecurityTokenHandler).ReadToken(wopiAccessToken);
			val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		}
		catch (SecurityTokenException ex)
		{
			ULS.SendTraceTag(6584272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Invalid access_token in query string. Exception: {0}", new object[1] { ex.ToString() });
			throw new SPInvalidTokenSignatureOAuthException(ex);
		}
		SPMonitoredScope val2 = new SPMonitoredScope("Verifying access_token");
		try
		{
			((SecurityTokenHandler)JsonWebSecurityTokenHandler).ValidateToken((SecurityToken)(object)val);
		}
		catch (SecurityTokenExpiredException ex2)
		{
			SecurityTokenExpiredException ex3 = ex2;
			ULS.SendTraceTag(6584273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: access_token in query string has expired [ValidFrom:'{0}'], [ValidTo:'{1}']. Exception: ", new object[3]
			{
				((SecurityToken)(object)val).ValidFrom,
				((SecurityToken)(object)val).ValidTo,
				((object)ex3).ToString()
			});
			throw new SPExpiredTokenOAuthException(((SecurityToken)(object)val).ValidFrom, ((SecurityToken)(object)val).ValidTo, ex3);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (SPIncomingTokenContext.IsLoopbackToken(val) && SPIncomingTokenContext.RequiresAuthenticationToken(val))
		{
			SPThreadContext.Set("IsAuthenticatedWopiRequest", (object)"true");
			if (!AreTokenClaimsMatching(val, "nameid", authToken, "puid"))
			{
				ULS.SendTraceTag(6624840u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: access_token in query string and token in Auth header are not issued for same user.");
				throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "AuthenticatedWopiAppOrUserMismatch", new object[0]), 401);
			}
			JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(val, "appctx");
			if (singleClaim == null || singleClaim.Value == null)
			{
				ULS.SendTraceTag(6624841u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: access_token in query string doesn't have application context claim");
				throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "AuthenticatedWopiAppOrUserMismatch", new object[0]), 401);
			}
			WopiTokenContext val3 = SPWOPIHost.ParseApplicationContext(singleClaim.Value);
			JsonWebTokenClaim singleClaim2 = SPClaimsUtility.GetSingleClaim(authToken, "appid");
			if (singleClaim2 == null || singleClaim2.Value == null)
			{
				ULS.SendTraceTag(6624842u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Auth token doesn't have appid claim");
				throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "AuthenticatedWopiAppOrUserMismatch", new object[0]), 401);
			}
			if (!string.Equals(val3.ApplicationId, singleClaim2.Value, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(6584274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: access_token in query string and token in Auth header are not issued for same app.");
				throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "AuthenticatedWopiAppOrUserMismatch", new object[0]), 401);
			}
			if (!DoesTokenContainAuthenticatedWopiRequiredScopes(authToken, val3))
			{
				throw new SPOAuthException("invalid_scope", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "AuthenticatedWopiMissingRequiredScope", new object[0]), 401);
			}
			SPThreadContext.Set<SPIncomingApplicationContext>(new SPIncomingApplicationContext(singleClaim.Value));
		}
	}

	private bool AreTokenClaimsMatching(JsonWebSecurityToken wopiToken, string wopiClaimType, JsonWebSecurityToken authToken, string authClaimType)
	{
		JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(wopiToken, wopiClaimType);
		JsonWebTokenClaim singleClaim2 = SPClaimsUtility.GetSingleClaim(authToken, authClaimType);
		if (singleClaim != null && singleClaim2 != null && string.Equals(singleClaim.Value, singleClaim2.Value, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(6624843u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: AreTokenClaimsMatching check passed. WOPI claim '{0}' value:'{1}', Auth claim '{2}' value:'{3}'", new object[4] { wopiClaimType, singleClaim.Value, authClaimType, singleClaim2.Value });
			return true;
		}
		ULS.SendTraceTag(6624844u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: AreTokenClaimsMatching check failed. WOPI claim '{0}' value:'{1}', Auth claim '{2}' value:'{3}'", new object[4]
		{
			wopiClaimType,
			(singleClaim == null) ? "null" : singleClaim.Value,
			authClaimType,
			(singleClaim2 == null) ? "null" : singleClaim2.Value
		});
		return false;
	}

	private bool DoesTokenContainAuthenticatedWopiRequiredScopes(JsonWebSecurityToken authToken, WopiTokenContext wopiTokenContext)
	{
		JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(authToken, "scp");
		if (singleClaim == null || singleClaim.Value == null)
		{
			ULS.SendTraceTag(7927128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Scope claim missing in auth token");
			return false;
		}
		List<string> source = new List<string>(singleClaim.Value.Trim().Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries));
		if (wopiTokenContext.HasEditLicense)
		{
			ULS.SendTraceTag(7927129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Validating scope claim of read-write authenticated WOPI request");
			if (!source.Contains("Files.ReadWrite.Selected", StringComparer.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(7927130u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Scope claim doesn't contain '{0}' in auth token", new object[1] { "Files.ReadWrite.Selected" });
				return false;
			}
		}
		else
		{
			ULS.SendTraceTag(7927131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Validating scope claim of read-only authenticated WOPI request");
			if (!source.Contains("Files.Read.Selected", StringComparer.OrdinalIgnoreCase) && !source.Contains("Files.ReadWrite.Selected", StringComparer.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(7927132u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Scope claim doesn't contain '{0}' or '{1}' in auth token", new object[2] { "Files.Read.Selected", "Files.ReadWrite.Selected" });
				return false;
			}
		}
		return true;
	}

	private void SetIncomingApplicationScope(JsonWebSecurityToken token)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		JsonWebTokenClaim applicationContextClaim = GetApplicationContextClaim(token);
		if (applicationContextClaim == null)
		{
			ULS.SendTraceTag(2462106u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule token doesn't have scope claim");
		}
		else if (SPKillSwitch.IsActivated(SPOAuthNativeClientAuthenticationService.MsTeamsAppIdKillSwitch, "4/16/2018", "Use of SPIncomingApplicationContext"))
		{
			if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAllowMicrosofTeamsToken, (FlightEnvironment)3))
			{
				JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(token, "appid");
				if (singleClaim != null)
				{
					ULS.SendTraceTag(34996896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule has the appId context claim. Value is {0}", new object[1] { singleClaim.Value });
					SPThreadContext.Set<SPIncomingApplicationContext>(new SPIncomingApplicationContext(applicationContextClaim.Value, singleClaim.Value));
				}
				else
				{
					ULS.SendTraceTag(34996897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule token doesn't have appIdClaim claim");
				}
			}
		}
		else
		{
			SPThreadContext.Set<SPIncomingApplicationContext>(new SPIncomingApplicationContext(applicationContextClaim.Value));
		}
	}

	private JsonWebTokenClaim GetApplicationContextClaim(JsonWebSecurityToken token)
	{
		JsonWebTokenClaim val = null;
		if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
		{
			ULS.SendTraceTag(18691916u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Reading wopi token app permission");
			val = SPClaimsUtility.GetSingleClaim(token, "wopi_ap");
			if (val != null)
			{
				return val;
			}
		}
		val = SPClaimsUtility.GetSingleClaim(token, "scope");
		if (val == null)
		{
			val = SPClaimsUtility.GetSingleClaim(token, "scp");
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, (SPContext)null, (SPWeb)null) && val == null)
			{
				val = SPClaimsUtility.GetSingleClaim(token, "roles");
			}
		}
		return val;
	}

	private void SetUserIdInThreadContext(HttpContext httpContext, JsonWebSecurityToken token)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(token, "nameid");
		JsonWebTokenClaim singleClaim2 = SPClaimsUtility.GetSingleClaim(token, "guestusertoken");
		if (singleClaim == null)
		{
			ULS.SendTraceTag(1680270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule User doesn't have 'nameid' claim");
			return;
		}
		if (singleClaim2 == null)
		{
			ULS.SendTraceTag(1680271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule User doesn't have 'guestusertoken' claim");
			return;
		}
		string value = singleClaim.Value;
		string value2 = singleClaim2.Value;
		ULS.SendTraceTag(1680272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule Setting Thread Context for guest user:{0}", new object[1] { value });
		SPMonitoredScope val = new SPMonitoredScope("SPApplicationAuthenticationModule Setting Thread Context Property for guest user", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPGuestUserContextProperty val2 = new SPGuestUserContextProperty(new SPGuestUserContext(value, value2));
			SPThreadContext.Set<SPGuestUserContextProperty>(val2);
			SPControl.SetContextWeb(httpContext, (SPWeb)null);
			SPControl.SetContextSite(httpContext, (SPSite)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool IsGuestUser(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (TryReadBooleanValueClaim(token, "isguestuser", out var booleanClaimValue))
		{
			return booleanClaimValue;
		}
		return false;
	}

	internal static bool TryReadBooleanValueClaim(JsonWebSecurityToken token, string claimType, out bool booleanClaimValue)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (string.IsNullOrWhiteSpace(claimType))
		{
			throw new ArgumentNullException("claimType");
		}
		booleanClaimValue = false;
		JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(token, claimType);
		if (singleClaim == null)
		{
			return false;
		}
		if (!bool.TryParse(singleClaim.Value, out booleanClaimValue))
		{
			return false;
		}
		return booleanClaimValue;
	}

	private static void GetLocallyIssuedTokenForLoopbackToken(JsonWebSecurityToken token)
	{
		GetLocallyIssuedToken(token);
	}

	private static void GetLocallyIssuedToken(JsonWebSecurityToken token)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Expected O, but got Unknown
			Uri contextUri = SPAlternateUrl.ContextUri;
			SecurityToken securityToken = SPSecurityContext.SecurityTokenForApplicationAuthentication(contextUri, (SecurityToken)(object)token, false);
			ULS.SendTraceTag(1906369u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Calling Authenticate User");
			IClaimsPrincipal val = SPFederationAuthenticationModule.AuthenticateUser(securityToken);
			if (SPConfigUtility.IsCodeEnabled(ExpFeatureId.OauthTokenActorNotMatchVelocityCacheAccessDeniedBugFix, (FlightEnvironment)3))
			{
				if (val != null && val.Identities.Count > 0)
				{
					IClaimsIdentity val2 = val.Identities[0];
					if (val2 == null)
					{
						ULS.SendTraceTag(7873601u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Incoming token doesn't have user identity.");
					}
					else
					{
						ULS.SendTraceTag(7873602u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Removing Actor from incoming token.");
						val2.Actor = null;
					}
				}
				else
				{
					ULS.SendTraceTag(7873603u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Can't get userIdentity from claimsPrincipal.");
				}
			}
			SessionSecurityToken val3 = new SessionSecurityToken(val, (string)null, (DateTime?)securityToken.ValidFrom, (DateTime?)securityToken.ValidTo);
			SPSessionAuthenticationModule sPSessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule as SPSessionAuthenticationModule;
			ULS.SendTraceTag(1906371u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Calling AuthenticateSessionSecurityToken");
			((SessionAuthenticationModule)sPSessionAuthenticationModule).AuthenticateSessionSecurityToken(val3, false);
			SPTokenCache current = SPTokenCache.Current;
			ULS.SendTraceTag(1906373u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Calling WriteToken");
			((SessionSecurityTokenHandler)current).WriteToken(val3);
		});
	}

	private static void SendSSLRequiredResponse(HttpApplication httpApplication)
	{
		if (httpApplication == null)
		{
			throw new ArgumentNullException("httpApplication");
		}
		HttpResponse response = httpApplication.Response;
		if (response == null)
		{
			throw new InvalidOperationException();
		}
		response.StatusCode = 403;
		response.AddHeader("x-ms-diagnostics", "30000000; reason=SSL is required");
		httpApplication.CompleteRequest();
	}

	private void PreSendRequestHeaders(object sender, EventArgs e)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Invalid comparison between I4 and Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Invalid comparison between I4 and Unknown
		using SPIdentityReliabilityMonitorChallengeRequest sPIdentityReliabilityMonitorChallengeRequest = new SPIdentityReliabilityMonitorChallengeRequest(sender as HttpApplication, "X-MS-CookieUri-Requested");
		if (sender == null)
		{
			sPIdentityReliabilityMonitorChallengeRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18695392u), "Sender is null");
			throw new ArgumentNullException("sender");
		}
		HttpApplication httpApplication = sender as HttpApplication;
		HttpContext context = httpApplication.Context;
		if (context == null)
		{
			sPIdentityReliabilityMonitorChallengeRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18695393u), "httpContext is null");
		}
		else if (context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated)
		{
			bool flag = IsBearerChallengeRequested(context);
			bool flag2 = SPThreadContext.GetWithoutCreating<SPGuestUserContextProperty>() != null;
			string text = context.Response.Headers["SP-REQUEST-DIAGNOSTIC-BODY"];
			context.Response.Headers.Remove("SP-REQUEST-DIAGNOSTIC-BODY");
			bool flag3 = false;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthPutAuthModuleProgressInContext))
			{
				flag3 = ShouldIgnoreAuthentication(context);
				ULS.SendTraceTag(33568351u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Should block OAuth challenge: {0}; current status code: {1}", new object[2]
				{
					flag3,
					context.Response.StatusCode
				});
			}
			else
			{
				flag3 = ShouldIgnoreAuthenticationForLayouts(context) | ShouldIgnoreAuthenticationForPolicyEnforcement(context) | ShouldIgnoreAuthenticationForRedirects(context) | ShouldIgnoreAuthenticationForThrottlingForVroom(context);
			}
			SPIncomingOAuthIdentityType val = SPApplicationRequestHelper.IncomingOAuthIdentityType(context);
			bool flag4 = true;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange) && !SPGlobal.IsSPO)
			{
				bool flag5 = SPUtility.IsClaimsTrustedAuthenticationOnly(SPAlternateUrl.ContextUri);
				bool flag6 = SPUtility.IsOfficeClientIDCRLRequest(context);
				bool flag7 = SPUtility.HasSPTrustedSecurityTokenIssuer();
				bool flag8 = SPUtility.IsBearerSuppressedForOfficeClients();
				ULS.SendTraceTag(19178771u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "IsClaimsTrustedAuthenticationOnly: '{0}', IsOfficeClientIDCRLRequest: '{1}', HasSPTrustedSecurityTokenIssuer: '{2}', ForceIdcrlForOfficeClients: '{3}'.", new object[4] { flag5, flag6, flag7, flag8 });
				if (flag8 && flag6)
				{
					ULS.SendTraceTag(38073364u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Suppressing 401 Bearer challenge for Office Clients since ForceIdcrlForOfficeClients is turned on");
					flag4 = false;
				}
				else if (!flag5 && flag6)
				{
					ULS.SendTraceTag(19178772u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Suppressing 401 Bearer challenge for Office Client since SP has configured MultiAuth.");
					flag4 = false;
				}
				else if (flag5 && flag6 && !flag7)
				{
					ULS.SendTraceTag(19178773u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Suppressing 401 Bearer challenge for Office Client since there is no SPTrustedSecurityTokenIssuer.");
					flag4 = false;
				}
			}
			if (flag && !flag2 && 4 != (int)val && 5 != (int)val && !flag3 && flag4)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OAuthTenantNotProvision500bug) && (SPServiceContext)null == SPServiceContext.Current)
				{
					ULS.SendTraceTag(8262149u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Couldn't retrieve SPServiceContext, it could be the site doesn't exist or the tenant didn't provision correctly.");
					sPIdentityReliabilityMonitorChallengeRequest.ExpectedFailure(TaggingUtilities.ReserveTag(18695394u), "Couldn't retrieve SPServiceContext, it could be the site doesn't exist or the tenant didn't provision correctly.");
					SPUtilityInternal.Send404(context);
				}
				if (!string.IsNullOrEmpty(text))
				{
					sPIdentityReliabilityMonitorChallengeRequest.Success(new Dictionary<string, object> { { "Success", "diagnosticBodyRequest != IsNullOrEmpty" } });
					context.Response.ClearContent();
					SPOAuthHttpChallenge.SetOAuthChallenge(context.Response);
					context.Response.Write(text);
					httpApplication.CompleteRequest();
				}
				else
				{
					sPIdentityReliabilityMonitorChallengeRequest.Success(new Dictionary<string, object> { { "Success", "Sending 401 OAuth Challenge" } });
					SPApplicationRequestHelper.Send401OAuthChallenge(httpApplication);
				}
			}
		}
		else if (context.User.Identity.IsAuthenticated)
		{
			sPIdentityReliabilityMonitorChallengeRequest.SuccessAndCleanup(new Dictionary<string, object> { { "Success", "User is authenticated" } });
		}
	}

	private bool IsUserAgentThatReliesOn401Challenge(HttpContext httpContext)
	{
		string[] source = new string[2] { "Microsoft.Data.Mashup", "CloudVideoClient.iPhone" };
		bool result = false;
		if (SPKillSwitch.IsActivated(Avoid401SuppressionForExcelAddIn, "03/09/2018", "Avoid 401 suppression for Excel add-in."))
		{
			ULS.SendTraceTag(36505757u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Avoid401SuppressionForExcelAddIn killswitch has been enabled.");
		}
		else if (httpContext == null)
		{
			ULS.SendTraceTag(36505758u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The httpContext is null so skipping excel add-in check.");
		}
		else if (httpContext.Request == null)
		{
			ULS.SendTraceTag(36505759u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The httpContext has null request property so skipping excel add-in check.");
		}
		else if (string.IsNullOrWhiteSpace(httpContext.Request.UserAgent))
		{
			ULS.SendTraceTag(36505760u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "UserAgent is empty so skipping excel add-in check.");
		}
		else if (source.Any((string x) => httpContext.Request.UserAgent.IndexOf(x, StringComparison.OrdinalIgnoreCase) > -1))
		{
			ULS.SendTraceTag(36505761u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "UserAgent is reliant on 401. So skipping 401 suppression.");
			result = true;
		}
		else
		{
			ULS.SendTraceTag(36505762u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "UserAgent is not reliant on 401. So performing other 401 suppression checks.");
		}
		return result;
	}

	private bool ShouldIgnoreAuthentication(HttpContext httpContext)
	{
		bool result = true;
		if (IsApplicationAuthenticationModuleEngaged || IsRPSAuthenticationModuleEngaged())
		{
			ULS.SendTraceTag(33568352u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "IsApplicationAuthenticationModuleEngaged: '{0}', IsRPSAuthenticationModuleEngaged: '{1}'.", new object[2]
			{
				IsApplicationAuthenticationModuleEngaged,
				IsRPSAuthenticationModuleEngaged()
			});
			result = ShouldIgnoreAuthenticationForLayouts(httpContext) | ShouldIgnoreAuthenticationForPolicyEnforcement(httpContext) | ShouldIgnoreAuthenticationForRedirects(httpContext) | ShouldIgnoreAuthenticationForThrottlingForVroom(httpContext);
		}
		else if (IsUserAgentThatReliesOn401Challenge(httpContext))
		{
			ULS.SendTraceTag(36505763u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "IsUserAgentThatReliesOn401Challenge: true.");
			result = ShouldIgnoreAuthenticationForLayouts(httpContext) | ShouldIgnoreAuthenticationForPolicyEnforcement(httpContext) | ShouldIgnoreAuthenticationForRedirects(httpContext) | ShouldIgnoreAuthenticationForThrottlingForVroom(httpContext);
		}
		else
		{
			ULS.SendTraceTag(33568353u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Authentication module was not engaged. Should ignore authentication and suppress bearer challenge");
		}
		return result;
	}

	private bool ShouldIgnoreAuthenticationForLayouts(HttpContext httpContext)
	{
		bool result = false;
		SPApplicationAuthenticationAllowedEndPoint endPoint;
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableNeverAuth, (SPContext)null, (SPWeb)null))
		{
			ULS.SendTraceTag(16869319u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The EnableNeverAuth feature is disabled so skipping checking for NeverAuthParam.");
		}
		else if (httpContext == null)
		{
			ULS.SendTraceTag(16869320u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The httpContext is null so so skipping checking for NeverAuthParam.");
		}
		else if (httpContext.Request == null)
		{
			ULS.SendTraceTag(16869321u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The httpContext has null request property so skipping checking for NeverAuthParam.");
		}
		else if (httpContext.Request.Url == null)
		{
			ULS.SendTraceTag(16869322u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The httpContext request has null uri property so skipping checking for NeverAuthParam.");
		}
		else if (!PageStateUtilities.IsLayoutsUrl(httpContext.Request.Url.ToString()))
		{
			ULS.SendTraceTag(16869323u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The request isn't a layouts URI so skipping checking for NeverAuthParam.");
		}
		else if (!TryMatchAllowedQueryStringNoAuthEndPoint(SPAlternateUrl.ContextUri, out endPoint))
		{
			ULS.SendTraceTag(16869324u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "The request isn't made to a page which allows NeverAuth to be specified in the query string");
		}
		else if (!SPRequestParameterUtility.TryGetValue<bool>(httpContext.Request, "NeverAuth"))
		{
			ULS.SendTraceTag(16869325u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "The NeverAuthParam is set to false.");
		}
		else
		{
			ULS.SendTraceTag(16869326u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "The NeverAuthParam is set to true.");
			result = true;
		}
		return result;
	}

	private bool ShouldIgnoreAuthenticationForRedirects(HttpContext httpContext)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(23371863u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "httpContext", httpContext);
		bool result = false;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthSupressChallengeFor301))
		{
			ULS.SendTraceTag(23371864u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Flight AuthZenOAuthSupressChallengeFor301 is turned off.");
		}
		else if (httpContext.Response.StatusCode == 301 || (!SPKillSwitch.IsActivated(IgnoreAuthenticationFor308Redirect, "11/06/2017", "Ignore authentication for 308 redirect.") && httpContext.Response.StatusCode == 308))
		{
			ULS.SendTraceTag(23371865u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Ignoring authentication since the response is {0} redirect.", new object[1] { httpContext.Response.StatusCode });
			result = true;
		}
		else
		{
			ULS.SendTraceTag(23371866u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Should NOT ignore authentication.");
		}
		return result;
	}

	private bool ShouldIgnoreAuthenticationForThrottlingForVroom(HttpContext httpContext)
	{
		return false;
	}

	private bool IsBearerChallengeRequested(HttpContext httpContext)
	{
		if (httpContext == null)
		{
			throw new ArgumentNullException("httpContext");
		}
		bool flag = false;
		string text = null;
		if (SPApplicationRequestHelper.IsOAuthRequest(httpContext))
		{
			ULS.SendTraceTag(4478156u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule.IsBearerChallengeRequested: Return true because the request is OAuth Request.");
			flag = true;
		}
		else if (httpContext.Request == null)
		{
			ULS.SendTraceTag(4478158u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule.IsBearerChallengeRequested: Return false because the request is null.");
			flag = false;
		}
		else if ((text = GetAuthorizationHeader(httpContext.Request)) == null)
		{
			ULS.SendTraceTag(4478159u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule.IsBearerChallengeRequested: Return false because there is no Bearer Authorization Header.");
			flag = false;
		}
		else if (SPApplicationRequestHelper.IsOAuthHeader(text))
		{
			ULS.SendTraceTag(4478160u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule.IsBearerChallengeRequested: Return true because there is a Beare Authorization header.");
			flag = true;
		}
		ULS.SendTraceTag(4478161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule.IsBearerChallengeRequested: Return '{0}'.", new object[1] { flag });
		return flag;
	}

	private bool TryReadSessionTokenFromCache(JsonWebSecurityToken token, out SessionSecurityToken sessionToken)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		sessionToken = null;
		SPTokenCache current = SPTokenCache.Current;
		if (current == null)
		{
			return false;
		}
		string subscriptionId = string.Empty;
		SPMonitoredScope val = new SPMonitoredScope("Getting Site Subscription Id", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			subscriptionId = ((!SPKillSwitch.IsActivated(UseUtilityLoadForSiteSubscription, "7/24/2017", "Use the SPUtility to load the site subscription from URI.")) ? SPUtility.GetSubscriptionIdFromContext(SPAlternateUrl.ContextUri.AbsoluteUri) : SPTokenCache.GetSubscriptionIdFromContext(SPAlternateUrl.ContextUri.AbsoluteUri));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		string cacheKeyFromClaim;
		if (SPIncomingTokenContext.IsLoopbackToken(token))
		{
			cacheKeyFromClaim = GetCacheKeyFromClaim(token);
			if (!string.IsNullOrEmpty(cacheKeyFromClaim))
			{
				SPMonitoredScope val2 = new SPMonitoredScope("Reading token from Cache using cacheKey claim value", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					SecurityToken securityToken = current.TryGetCachedToken(subscriptionId, cacheKeyFromClaim);
					sessionToken = (SessionSecurityToken)(object)((securityToken is SessionSecurityToken) ? securityToken : null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			else
			{
				ULS.SendTraceTag(2450401u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule.TryReadSessionTokenFromCache() couldn't find cacheKey claim. This is normal if this is a guest user.");
			}
			if (sessionToken != null)
			{
				return true;
			}
		}
		cacheKeyFromClaim = GetCacheKeyFromTokenSignature(token);
		SPMonitoredScope val3 = new SPMonitoredScope("Reading token from Cache using token signature", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SecurityToken securityToken2 = current.TryGetCachedToken(subscriptionId, cacheKeyFromClaim);
			sessionToken = (SessionSecurityToken)(object)((securityToken2 is SessionSecurityToken) ? securityToken2 : null);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		return null != sessionToken;
	}

	private static string GetCacheKeyFromClaim(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		JsonWebTokenClaim singleClaim = SPClaimsUtility.GetSingleClaim(token, "cachekey");
		if (singleClaim == null)
		{
			return string.Empty;
		}
		return singleClaim.Value;
	}

	private static string GetCacheKeyFromTokenSignature(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		string empty = string.Empty;
		try
		{
			return SPJsonWebSecurityBaseTokenHandler.GetTokenSignature(token);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(832157u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)15, "SPApplicationAuthenticationModule.TryReadTokenCache() failed: {0}", new object[1] { ex });
			throw;
		}
	}

	private bool TryExtractAndValidateToken(HttpContext httpContext, out SPIncomingTokenContext tokenContext, out SPIdentityProofToken identityProofToken)
	{
		//IL_05f8: Expected O, but got Unknown
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Expected O, but got Unknown
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Expected O, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		identityProofToken = null;
		if (httpContext == null)
		{
			throw new ArgumentNullException("httpContext");
		}
		tokenContext = null;
		string accessToken = null;
		if (false && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenBadgerToken) && TryParseBadgerToken(httpContext.Request, out accessToken))
		{
			ULS.SendTraceTag(34936079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Validate badger token.");
			ValidateBadgerToken(accessToken);
			return true;
		}
		if (!TryParseOAuthToken(httpContext.Request, out accessToken))
		{
			return false;
		}
		if (string.IsNullOrEmpty(accessToken))
		{
			ULS.SendTraceTag(832159u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Authorization header is present but doesn't contain any value.");
			return false;
		}
		try
		{
			string readableTokenString = GetReadableTokenString(accessToken);
			ULS.SendTraceTag(16798932u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "OAuth Token: {0}", new object[1] { readableTokenString });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16798933u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Exception while decoding token: {0}", new object[1] { ex.ToString() });
		}
		ULS.SendTraceTag(2472134u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "OAuth Request!");
		JsonWebSecurityToken val = null;
		SPIdentityProofToken val2 = null;
		string proofToken = null;
		try
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) && TryParseProofToken(httpContext.Request, out proofToken))
			{
				ULS.SendTraceTag(17667018u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Read Identity Proof Token");
				using (ComponentTracer.Create(ComponentId.OAuthCreateProofToken, "TryExtractAndValidateToken", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 2880))
				{
					val2 = SPIdentityProofTokenUtilities.CreateFromJsonWebToken(proofToken, accessToken);
				}
			}
			else
			{
				ULS.SendTraceTag(34936080u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Read Token");
				SecurityToken securityToken = ((JsonWebSecurityTokenHandler)JsonWebSecurityTokenHandler).ReadToken(accessToken);
				val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
			}
		}
		catch (SecurityTokenException ex2)
		{
			ULS.SendTraceTag(2377306u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Invalid token or signature. Exception: {0}", new object[1] { ex2.ToString() });
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenLogBadSecurityTokens))
			{
				ULS.SendTraceTag(6898630u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Invalid token '{0}'", new object[1] { accessToken });
			}
			throw new SPInvalidTokenSignatureOAuthException(ex2);
		}
		if (SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			if (SPIncomingTokenContext.IsPreAuthRequest(val))
			{
				SPApplicationAuthenticationAllowedEndPoint endPoint = null;
				if (!TryMatchAllowedApplicationPreAuthEndPoint(httpContext.Request.Url, out endPoint))
				{
					ULS.SendTraceTag(16783426u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: preauth token detected and this endpoint is not allowed. '{0}'", new object[1] { httpContext.Request.Url });
					throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessTokenOnEndPoint", new object[0]), 401);
				}
				ULS.SendTraceTag(16783425u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: preauth token detected and this endpoint is allowed. '{0}'", new object[1] { httpContext.Request.Url });
			}
			else if (SPIncomingTokenContext.IsAppPlusUserWopiRequest(val) || SPIncomingTokenContext.IsAppOnlyWopiRequest(val))
			{
				SPApplicationAuthenticationAllowedEndPoint endPoint2 = null;
				if (!TryMatchAllowedApplicationAppPlusUserWopiEndPoint(httpContext.Request.Url, out endPoint2))
				{
					ULS.SendTraceTag(17949987u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: appplususerwopi token detected and this endpoint is not allowed. '{0}'", new object[1] { httpContext.Request.Url });
					throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessTokenOnEndPoint", new object[0]), 401);
				}
				ULS.SendTraceTag(17949986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: appplususerwopi token detected and this endpoint is allowed. '{0}'", new object[1] { httpContext.Request.Url });
			}
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) && !string.IsNullOrEmpty(proofToken))
		{
			ULS.SendTraceTag(17667019u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Proof token found and is sent to be validated.");
			SecurityTokenHandler identityProofTokenHandler = SPClaimsUtility.GetIdentityProofTokenHandler();
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
			{
				identityProofTokenHandler.WriteToken(xmlWriter, (SecurityToken)(object)val2);
			}
			SPIdentityProofToken val3 = null;
			using (ComponentTracer.Create(ComponentId.OAuthReadToken, "TryExtractAndValidateToken", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 3004))
			{
				using XmlReader xmlReader = XmlReader.Create(new StringReader(stringBuilder.ToString()));
				SecurityToken securityToken2 = identityProofTokenHandler.ReadToken(xmlReader);
				val3 = (SPIdentityProofToken)(object)((securityToken2 is SPIdentityProofToken) ? securityToken2 : null);
			}
			ClaimsIdentityCollection identity = null;
			using (ComponentTracer.Create(ComponentId.OAuthValidateToken, "TryExtractAndValidateToken", "d:\\dbs\\el\\zlt\\dev\\sts\\identitymodel\\SPApplicationAuthenticationModule.cs", 3011))
			{
				identity = identityProofTokenHandler.ValidateToken((SecurityToken)(object)val3);
			}
			tokenContext = new SPIncomingTokenContext(val3.IdentityToken, identity);
			identityProofToken = val3;
			if (!SPKillSwitch.IsActivated(ShareByLinkWithProofToken, "03/29/2017", "ShareByLinkWithProofToken"))
			{
				tokenContext.IsProofTokenScenario = true;
			}
			ULS.SendTraceTag(17667020u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Verify if identity token is valid for current url.");
			SPClaimsUtility.VerifyProofTokenEndPointUrl(tokenContext);
			SPIncomingServerToServerProtocolIdentityHandler.SetRequestIncomingOAuthIdentityType(tokenContext, httpContext.Request);
			SPIncomingServerToServerProtocolIdentityHandler.SetRequestIncomingOAuthTokenType(tokenContext, httpContext.Request);
		}
		else if (TryParseProofToken(httpContext.Request, out proofToken))
		{
			ULS.SendTraceTag(1319188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Proof token found and is sent to be validated.");
			SPMonitoredScope val4 = new SPMonitoredScope("Verifying Token + Proof Token", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				ClaimsIdentityCollection identity2 = JsonWebSecurityTokenHandler.ValidateToken((SecurityToken)(object)val, proofToken);
				tokenContext = new SPIncomingTokenContext((SecurityToken)(object)val, identity2);
				SPIncomingServerToServerProtocolIdentityHandler.SetRequestIncomingOAuthIdentityType(tokenContext, httpContext.Request);
				SPIncomingServerToServerProtocolIdentityHandler.SetRequestIncomingOAuthTokenType(tokenContext, httpContext.Request);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		else
		{
			SPMonitoredScope val5 = new SPMonitoredScope("Verifying Token");
			try
			{
				ClaimsIdentityCollection identity3 = ((SecurityTokenHandler)JsonWebSecurityTokenHandler).ValidateToken((SecurityToken)(object)val);
				tokenContext = new SPIncomingTokenContext((SecurityToken)(object)val, identity3);
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenHashedProofToken) && SPIdentityProofTokenUtilities.IsHashedProofToken(val))
				{
					tokenContext.IsHashedProofTokenScenario = true;
					if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat() && val.IssuerToken != null)
					{
						SPIdentityProofTokenUtilities.ValidateHashedProofTokenAdditionally(val);
					}
					else
					{
						SPIdentityProofTokenUtilities.ValidateHashedProofToken(val, accessToken);
						SPClaimsUtility.VerifyProofTokenEndPointUrl(tokenContext);
					}
					if (!SPKillSwitch.IsActivated(ShareByLinkWithProofToken, "27/03/2017", "ShareByLinkWithProofToken"))
					{
						tokenContext.IsProofTokenScenario = true;
					}
				}
				SPIncomingServerToServerProtocolIdentityHandler.SetRequestIncomingOAuthIdentityType(tokenContext, httpContext.Request);
				SPIncomingServerToServerProtocolIdentityHandler.SetRequestIncomingOAuthTokenType(tokenContext, httpContext.Request);
			}
			catch (SecurityTokenExpiredException ex3)
			{
				SecurityTokenExpiredException ex4 = ex3;
				ULS.SendTraceTag(2377307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "SPApplicationAuthenticationModule: Token has expired [ValidFrom:'{0}'], [ValidTo:'{1}']. Exception: ", new object[3]
				{
					((SecurityToken)(object)val).ValidFrom,
					((SecurityToken)(object)val).ValidTo,
					((object)ex4).ToString()
				});
				throw new SPExpiredTokenOAuthException(((SecurityToken)(object)val).ValidFrom, ((SecurityToken)(object)val).ValidTo, ex4);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthAuthorizationActorToken))
		{
			if (!SPOAuthAuthorizationActorUtilities.TryHandleAuthorizationActorToken(httpContext.Request, JsonWebSecurityTokenHandler, tokenContext))
			{
				ULS.SendTraceTag(36788108u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Authorization Actor Token validation failed.");
				throw new AuthorizationActorException("Authorization Actor Token validation failed.");
			}
			ULS.SendTraceTag(36788107u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Successfully handled authorization actor token.");
		}
		val?.LogDump();
		return null != tokenContext;
	}

	private static bool IsOAuthRequestSubjectToPolicyEnforcement(HttpContext context, SPIncomingTokenContext tokenContext, out SPIncomingOAuthIdentityType incomingOAuthIdentityType, out SPIncomingTokenType incomingOAuthTokenType)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(19174295u), ULSCat.msoulscat_WSS_PolicyEnforcement, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19174296u), ULSCat.msoulscat_WSS_PolicyEnforcement, "tokenContext", tokenContext);
		if (!SPApplicationRequestHelper.IsOAuthRequest(context))
		{
			ULS.SendTraceTag(19174297u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)10, "IsOAuthRequestSubjectToPolicyEnforcement: Not an OAuth request but on OAuth path.");
			throw new InvalidOperationException();
		}
		incomingOAuthIdentityType = (SPIncomingOAuthIdentityType)(int)SPApplicationRequestHelper.IncomingOAuthIdentityType(context);
		incomingOAuthTokenType = (SPIncomingTokenType)(int)SPApplicationRequestHelper.IncomingOAuthTokenType(context);
		if ((int)incomingOAuthIdentityType == 0 || (int)incomingOAuthTokenType == 0)
		{
			ULS.SendTraceTag(19174298u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Incoming OAuth identity/token type not set. IdentityType: '{0}'. TokenType: '{1}'.", new object[2] { incomingOAuthIdentityType, incomingOAuthTokenType });
		}
		return IsOAuthRequestSubjectToPolicyEnforcement(tokenContext, incomingOAuthTokenType, incomingOAuthIdentityType);
	}

	private static bool IsOAuthRequestSubjectToPolicyEnforcement(SPIncomingTokenContext tokenContext, SPIncomingTokenType incomingOAuthTokenType, SPIncomingOAuthIdentityType incomingOAuthIdentityType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Invalid comparison between I4 and Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Invalid comparison between I4 and Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Invalid comparison between I4 and Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Invalid comparison between I4 and Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19174299u), ULSCat.msoulscat_WSS_PolicyEnforcement, "tokenContext", tokenContext);
		bool flag = false;
		if (IsLoopbackTokenRequest(tokenContext, incomingOAuthTokenType))
		{
			ULS.SendTraceTag(19174300u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Bypassing policy checks for WAC calls.");
			return false;
		}
		if (tokenContext.IsAppAssertedV1 && !string.IsNullOrEmpty(tokenContext.AppId) && SPEvoStsAppsPermManager.IsAllowedToBypassIP(tokenContext.AppId))
		{
			ULS.SendTraceTag(19797401u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "IPAddressEnforcement: AppAssertedUser: true, AppId exists. Belongs to exempt EvoStsApp:'{0}'. Therefore bypass IP restrictions", new object[1] { tokenContext.AppId });
			return false;
		}
		if (tokenContext.IsAppAssertedV1 && !string.IsNullOrEmpty(tokenContext.AppId) && !string.IsNullOrEmpty(tokenContext.ClientAppId) && SPEvoStsAppsPermManager.IsAppAndClientAppAllowedToBypassIP(tokenContext.AppId, tokenContext.ClientAppId))
		{
			ULS.SendTraceTag(21008714u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "IPAddressEnforcement: AppAssertedUser: true, AppId:'{0}'. ClientAppID:'{1}'. Therefore bypass IP restrictions", new object[2] { tokenContext.AppId, tokenContext.ClientAppId });
			return false;
		}
		if (!string.IsNullOrEmpty(tokenContext.AppId) && tokenContext.IsAppOnly)
		{
			ULS.SendTraceTag(25798083u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: ByPassing polcy checks for all Apps for AppOnly calls. AppId:'{0}'. AppOnly: true.", new object[1] { tokenContext.AppId });
			return false;
		}
		if (1 == (int)incomingOAuthIdentityType)
		{
			ULS.SendTraceTag(19953415u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: UserOnly: true. Therefore cannot bypass Policy");
			return true;
		}
		if (!SPKillSwitch.IsActivated(CheckIsWorkflowClaim, "03/08/2018", "CheckIsWorkflowClaim") && tokenContext.IsWorkflow)
		{
			ULS.SendTraceTag(36549600u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: IsWorkflow: true Therefore bypass all Policy for this call from Workflow");
			return false;
		}
		if (3 == (int)incomingOAuthIdentityType)
		{
			ULS.SendTraceTag(21591511u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: UserAndApplication: true Therefore cannot bypass Policy for this app");
			return true;
		}
		if (4 == (int)incomingOAuthIdentityType && 3 != (int)incomingOAuthTokenType)
		{
			ULS.SendTraceTag(19953416u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Anonymous user:true, Loopback:false. Therefore cannot bypass Policy");
			return true;
		}
		ULS.SendTraceTag(19953417u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Strict Enforcement logic: Cannot bypass Policy, Identity type: '{0}', TokenType: '{1}'.", new object[2] { incomingOAuthIdentityType, incomingOAuthTokenType });
		return true;
	}

	private static bool ValidateOAuthPoliciesEnhanced(HttpContext context, SPIncomingTokenContext tokenContext)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(23443403u), ULSCat.msoulscat_WSS_PolicyEnforcement, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23443404u), ULSCat.msoulscat_WSS_PolicyEnforcement, "tokenContext", tokenContext);
		if (!SPClaimsUtility.TryGetCurrentSiteSubscriptionSettings(out var settings, out var siteSubscriptionId) || settings == null || siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(23443406u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Could not load site subscription settings. None of the policies will be evaluated.");
			return true;
		}
		return true;
	}

	private static bool IsOAuthApplicationRequestSubjectToPolicy(SPIncomingTokenContext tokenContext, SPAuthenticationPolicyImplemented policy)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23443409u), ULSCat.msoulscat_WSS_PolicyEnforcement, "tokenContext", tokenContext);
		bool flag = false;
		if (!string.IsNullOrEmpty(tokenContext.AppId) && IsAppWhitelistedForPolicyCheckEnhanced(tokenContext.AppId, policy))
		{
			if (policy == SPAuthenticationPolicyImplemented.UnmanagedDevicesPolicyImplemented)
			{
				ULS.SendTraceTag(25180066u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Doing Policy checks for AppId: '{0}', Policy:'{1}'.", new object[2] { tokenContext.AppId, policy });
				if (!ValidateDeviceStateForPolicy(tokenContext))
				{
					ULS.SendTraceTag(25180067u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: This call wouldn't pass device policy, so return true for subject to policy.");
					return true;
				}
				ULS.SendTraceTag(25180096u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: This call passes device policy, so return false for subject to policy.");
				return false;
			}
			ULS.SendTraceTag(23443410u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Bypassing policy checks for AppId: '{0}', Policy:'{1}'.", new object[2] { tokenContext.AppId, policy });
			return false;
		}
		ULS.SendTraceTag(23443411u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "PolicyEnforcement: Strict Enforcement logic: Cannot bypass Policy");
		return true;
	}

	private static bool IsSiteSubscriptionSettingEnabled(SPSiteSubscriptionSettings settings, string propertyName)
	{
		SPArgumentHelper.LogAndThrowOnNull(0u, ULSCat.msoulscat_WSS_PolicyEnforcement, "settings", settings);
		bool result = default(bool);
		if (!settings.TryGetProperty(propertyName, ref result))
		{
			return false;
		}
		return result;
	}

	private static bool ValidateDeviceStateForPolicy(SPIncomingTokenContext tokenContext)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20017679u), ULSCat.msoulscat_WSS_PolicyEnforcement, "tokenContext", tokenContext);
		bool flag = !DoesApplicationContextImpliesDeviceStateIsInvalid(tokenContext);
		bool flag2 = SPClaimsUtility.ValidateDeviceStateForPolicy(tokenContext.SessionAttributes);
		if (!flag && flag2)
		{
			ULS.SendTraceTag(22299100u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "ValidateDeviceStateForPolicy: Inconsistent results. AppContext: '{0}'. TokenContext: '{1}'. Session attributes: '{2}'.", new object[3] { flag, flag2, tokenContext.SessionAttributes });
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	private static bool DoesApplicationContextImpliesDeviceStateIsInvalid(SPIncomingTokenContext tokenContext)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(21033949u), ULSCat.msoulscat_WSS_PolicyEnforcement, "tokenContext", tokenContext);
		bool result = false;
		WopiTokenContext wopiContext = tokenContext.WopiContext;
		if (wopiContext == null)
		{
			result = false;
		}
		return result;
	}

	private bool ShouldIgnoreAuthenticationForPolicyEnforcement(HttpContext httpContext)
	{
		return false;
	}

	private static bool IsLoopbackTokenRequest(SPIncomingTokenContext tokenContext, SPIncomingTokenType incomingTokenType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between I4 and Unknown
		bool result = false;
		if (tokenContext.Identity != null && 3 == (int)incomingTokenType && !string.IsNullOrEmpty(tokenContext.InternalNameIdentifierIssuer) && string.Equals(tokenContext.InternalNameIdentifierIssuer, "microsoft.sharepoint", StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	private static bool IsAppWhitelistedForPolicyCheckEnhanced(string appId, SPAuthenticationPolicyImplemented policy)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23443412u), ULSCat.msoulscat_WSS_PolicyEnforcement, "appId", appId);
		if ("00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b".StartsWith(appId, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(23443413u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "IsAppWhitelistedForPolicyCheck: SharePoint is the principal:'{0}'. Returning true", new object[1] { appId });
			return true;
		}
		if (SPEvoStsAppsPermManager.IsWellKnownEvoStsApp(appId))
		{
			if (SPEvoStsAppsPermManager.IsPolicyImplementedEnhanced(appId, policy))
			{
				ULS.SendTraceTag(23443414u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "IsAppWhitelistedForPolicyCheck: Evo WellKnownApp: '{0}', Policy:'{1}', IsPolicyImplemented:true. Therefore returning true", new object[2] { appId, policy });
				return true;
			}
			if (SPEvoStsAppsPermManager.IsAllowedToBypassIP(appId))
			{
				ULS.SendTraceTag(23443415u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "IsAppWhitelistedForPolicyCheck: Evo WellKnownApp: '{0}'. IsPolicyImplemented:false, IsAllowedToBypassIP:true.Therefore returning true", new object[1] { appId });
				return true;
			}
			ULS.SendTraceTag(23443416u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)100, "IsAppWhitelistedForPolicyCheck: Evo WellKnownApp: '{0}', Policy:'{1}', IsPolicyImplemented:false, IsAllowedToBypassIP:false. Therefore returning false", new object[2] { appId, policy });
			return false;
		}
		if (SPAcsAppsManager.IsPolicyTracked(appId))
		{
			if (SPAcsAppsManager.IsPolicyImplementedEnhanced(appId, policy))
			{
				ULS.SendTraceTag(23443417u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)50, "IsAppWhitelistedForPolicyCheck: ACS WellKnownApp: '{0}', Policy:'{1}', IsPolicyTracked:true, IsPolicyImplemented:true. Therefore returning true", new object[2] { appId, policy });
				return true;
			}
			ULS.SendTraceTag(23443418u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)100, "IsAppWhitelistedForPolicyCheck: ACS WellKnownApp:'{0}', Policy:'{1}', IsPolicyTracked:true, IsPolicyImplemented:false. Therefore returning false", new object[2] { appId, policy });
			return false;
		}
		ULS.SendTraceTag(23443419u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_PolicyEnforcement, (ULSTraceLevel)100, "IsAppWhitelistedForPolicyCheck: Not a WellKnownApp: '{0}'. Therefore returning false", new object[1] { appId });
		return false;
	}

	internal static bool TryMatchAllowedQueryStringNoAuthEndPoint(Uri uri, out SPApplicationAuthenticationAllowedEndPoint endPoint)
	{
		endPoint = null;
		return TryMatchAllowedApplicationEndPointCore(uri, out endPoint, s_AllowedQueryStringNoAuthEndPoints, "querystringnoauth");
	}

	internal static bool TryMatchAllowedApplicationPreAuthEndPoint(Uri uri, out SPApplicationAuthenticationAllowedEndPoint endPoint)
	{
		endPoint = null;
		return TryMatchAllowedApplicationEndPointCore(uri, out endPoint, s_AllowedPreAuthEndPoints, "preauth");
	}

	internal static bool TryMatchAllowedApplicationAppPlusUserWopiEndPoint(Uri uri, out SPApplicationAuthenticationAllowedEndPoint endPoint)
	{
		endPoint = null;
		return TryMatchAllowedApplicationEndPointCore(uri, out endPoint, s_AllowedAppPlusUserWopiEndPoints, "appplususerwopi");
	}

	internal static bool TryMatchAllowedApplicationEndPoint(Uri uri, out SPApplicationAuthenticationAllowedEndPoint endPoint)
	{
		endPoint = null;
		return TryMatchAllowedApplicationEndPointCore(uri, out endPoint, s_AllowedEndPoints, "oauth");
	}

	internal static bool TryMatchAllowedApplicationEndPointCore(Uri uri, out SPApplicationAuthenticationAllowedEndPoint endPoint, SPApplicationAuthenticationAllowedEndPoint[] allowedEndPoints, string endpointType)
	{
		if (null == uri)
		{
			throw new ArgumentNullException("uri");
		}
		if (!uri.IsAbsoluteUri)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "UriNotExpectedKind", new object[2]
			{
				UriKind.Absolute,
				UriKind.Relative
			}), "uri");
		}
		endPoint = null;
		Uri contextUri = SPAlternateUrl.ContextUri;
		CompareInfo compareInfo = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);
		foreach (SPApplicationAuthenticationAllowedEndPoint val in allowedEndPoints)
		{
			if (-1 != compareInfo.IndexOf(contextUri.AbsolutePath, val.RelativeEndPoint, CompareOptions.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18620639u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: IsAppAllowedEndPoint returned true because request endpoint matches:{0}  endpointType:{1}", new object[2] { endpointType, val.RelativeEndPoint });
				endPoint = val;
				return true;
			}
		}
		return false;
	}

	private static string GetReadableTokenString(string token)
	{
		string[] array = new string[4] { "family_name", "given_name", "name", "upn" };
		if (string.IsNullOrEmpty(token))
		{
			return token;
		}
		try
		{
			string[] array2 = token.Split('.');
			string text = array2[0];
			string text2 = array2[1];
			Dictionary<string, object> value = DeserializeFromJson(SPBase64UrlEncoder.Decode(text));
			Dictionary<string, object> dictionary = DeserializeFromJson(SPBase64UrlEncoder.Decode(text2));
			object value2 = null;
			if (dictionary.TryGetValue(SPServerToServerProtocolConstants.ActorTokenClaimType, out value2))
			{
				dictionary[SPServerToServerProtocolConstants.ActorTokenClaimType] = "...";
			}
			string[] array3 = array;
			foreach (string key in array3)
			{
				object value3 = null;
				if (dictionary.TryGetValue(key, out value3))
				{
					string text3 = value3 as string;
					text3 = "<name>" + text3 + "</name>";
					dictionary.Remove(key);
					dictionary.Add(key, text3);
				}
			}
			string text4 = SerializeToJson(dictionary);
			text4 = text4.Replace("\\u003c", "<");
			text4 = text4.Replace("\\u003e", ">");
			string text5 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				SerializeToJson(value),
				text4
			});
			if (value2 == null)
			{
				return text5;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}; actor: {1}", new object[2]
			{
				text5,
				GetReadableTokenString(value2 as string)
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16798934u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: GetReadableTokenString throw unexpected exception:{0}", new object[1] { ex.ToString() });
			return token;
		}
	}

	private static Dictionary<string, object> DeserializeFromJson(string value)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Deserialize<Dictionary<string, object>>(value);
	}

	private static string SerializeToJson(object value)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(value);
	}

	private bool TryParseProofToken(HttpRequest request, out string proofToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		proofToken = request.Headers["X-PROOF_TOKEN"];
		if (!string.IsNullOrWhiteSpace(proofToken))
		{
			return true;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) && TryParseProofTokenFromQueryParam(request, out proofToken))
		{
			return true;
		}
		return false;
	}

	public static string ReadBadgerToken(string authorizationHeader)
	{
		string text = authorizationHeader.Trim();
		if (text.StartsWith(SPServerToServerProtocolConstants.BadgerAuthenticationType, ignoreCase: true, CultureInfo.InvariantCulture))
		{
			string[] array = authorizationHeader.Split(' ');
			if (array.Length == 2 && array[0].Equals(SPServerToServerProtocolConstants.BadgerAuthenticationType, StringComparison.OrdinalIgnoreCase))
			{
				return array[1];
			}
		}
		return null;
	}

	private ClaimsPrincipal ValidateBadgerToken(string token)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		List<X509SecurityKey> list = new List<X509SecurityKey>();
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPTrustedSecurityTokenService providerByName = ((SPTrustedProviderCollection<SPTrustedSecurityTokenService>)(object)localOrThrow.TrustedSecurityTokenServices).GetProviderByName("Badger-Trust");
		if ((SPPersistedObject)null == (SPPersistedObject)(object)providerByName)
		{
			ULS.SendTraceTag(34936084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Badger trusted issuer does not exist.");
			throw new InvalidOperationException("badger SPTrustedSecurityTokenService does not exist.");
		}
		ULS.SendTraceTag(34936085u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Security Token Service: {0}.", new object[1] { ((SPPersistedObject)providerByName).Name });
		if (((SPTrustedProviderBase)providerByName).SigningCertificate != null)
		{
			list.Add(new X509SecurityKey(((SPTrustedProviderBase)providerByName).SigningCertificate));
			foreach (X509Certificate2 item in (ReadOnlyCollection<X509Certificate2>)(object)((SPTrustedProviderBase)providerByName).AdditionalSigningCertificates)
			{
				_ = item;
				list.Add(new X509SecurityKey(((SPTrustedProviderBase)providerByName).SigningCertificate));
			}
		}
		else
		{
			ULS.SendTraceTag(34936086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Security Token Service Provider certificate is null.");
		}
		TokenValidationParameters val = new TokenValidationParameters();
		val.ValidIssuer = "http://badger.svc.ms/v1.0/auth";
		val.ValidAudience = "https://onedrive.com/";
		val.IssuerSigningKeys = (IEnumerable<SecurityKey>)list;
		TokenValidationParameters val2 = val;
		JwtSecurityTokenHandler val3 = new JwtSecurityTokenHandler();
		SecurityToken securityToken = null;
		ULS.SendTraceTag(34936087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Validate badger token.");
		return val3.ValidateToken(token, val2, ref securityToken);
	}

	private bool TryParseBadgerToken(HttpRequest request, out string accessToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		accessToken = "";
		string authorizationHeader = GetAuthorizationHeader(request);
		if (!string.IsNullOrEmpty(authorizationHeader))
		{
			if (SPApplicationRequestHelper.IsBadgerHeader(authorizationHeader))
			{
				SPApplicationRequestHelper.SetIsOAuthRequest(request);
				accessToken = ReadBadgerToken(authorizationHeader);
				if (string.IsNullOrWhiteSpace(accessToken))
				{
					ULS.SendTraceTag(34936089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: No valid badger token exists in the Authorization header.");
				}
				return true;
			}
			ULS.SendTraceTag(34936088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: The contents of the Authorization Header are not recognized as an Badger request.");
			return false;
		}
		return false;
	}

	private bool TryParseOAuthToken(HttpRequest request, out string accessToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenHashedProofToken) && TryParseHashedProofTokenFromQueryParam(request, out accessToken))
		{
			SPApplicationRequestHelper.SetIsOAuthRequest(request);
			return true;
		}
		string proofToken = "";
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) && TryParseProofTokenFromQueryParam(request, out proofToken) && !string.IsNullOrEmpty(proofToken) && TryParseOAuthTokenFromQueryParam(request, out accessToken))
		{
			return true;
		}
		if (TryParseOAuthTokenFromAuthorizationHeader(request, out accessToken))
		{
			return true;
		}
		if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && TryParseOAuthTokenFromEncodedBody(request, out accessToken))
		{
			SPApplicationRequestHelper.SetIsOAuthRequest(request);
			return true;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenProofToken) && TryParseOAuthTokenFromQueryParam(request, out accessToken))
		{
			return true;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenLogInvalidOAuthHttpHeaders))
		{
			LogHttpHeader(request, (ULSTraceLevel)50, "TryParseOAuthToken failed to parse the following header:");
		}
		return false;
	}

	private static bool TryParseOAuthTokenFromAuthorizationHeader(HttpRequest request, out string accessToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		accessToken = "";
		string authorizationHeader = GetAuthorizationHeader(request);
		if (!string.IsNullOrEmpty(authorizationHeader))
		{
			if (SPApplicationRequestHelper.IsOAuthHeader(authorizationHeader))
			{
				SPApplicationRequestHelper.SetIsOAuthRequest(request);
				accessToken = OAuth2ProtectedResourceUtility.ReadToken(authorizationHeader);
				if (string.IsNullOrWhiteSpace(accessToken))
				{
					ULS.SendTraceTag(832193u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: No valid access token exists in the Authorization header, you should see a 401 challenge as a response to this request.");
				}
				return true;
			}
			ULS.SendTraceTag(832192u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: The contents of the Authorization Header are not recognized as an OAuth request.");
			return false;
		}
		return false;
	}

	private static bool TryParseOAuthTokenFromQueryParam(HttpRequest request, out string accessToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		accessToken = "";
		string text = request.QueryString["access_token"];
		if (!string.IsNullOrEmpty(text))
		{
			accessToken = text;
			SPApplicationRequestHelper.SetIsOAuthRequest(request);
			return true;
		}
		return false;
	}

	private static bool TryParseHashedProofTokenFromQueryParam(HttpRequest request, out string proofToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		proofToken = "";
		string text = null;
		if (FileServiceHelper.IsCurrentRequestVroomCall(request) && FileServiceHelper.TryGetTokenFromVroomSharesId(request, ref proofToken, ref text))
		{
			ULS.SendTraceTag(24479490u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "TryParseHashedProofTokenFromQueryParam: Token is embedded in shares id.");
			return true;
		}
		string text2 = request.QueryString["tempauth"];
		if (!string.IsNullOrEmpty(text2))
		{
			proofToken = text2;
			return true;
		}
		return false;
	}

	private static bool TryParseProofTokenFromQueryParam(HttpRequest request, out string proofToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		proofToken = "";
		string text = request.QueryString["prooftoken"];
		if (!string.IsNullOrEmpty(text))
		{
			proofToken = text;
			return true;
		}
		return false;
	}

	private static bool TryParseOAuthTokenFromEncodedBody(HttpRequest request, out string accessToken)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		accessToken = "";
		if (request.HttpMethod == "POST" && string.CompareOrdinal(request.ContentType, "application/x-www-form-urlencoded") == 0)
		{
			string text = request.Params["access_token"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				accessToken = text;
				return true;
			}
		}
		return false;
	}

	private static bool IsClaimsMode(WSFederationAuthenticationModule fam)
	{
		return fam != null;
	}

	private static SPJsonWebSecurityTokenHandler CreateJsonWebSecurityTokenHandler()
	{
		SPJsonWebSecurityTokenHandler sPJsonWebSecurityTokenHandler = new SPJsonWebSecurityTokenHandler(SPJsonWebSecurityTokenHandlerMode.OAuth2Point0);
		((SecurityTokenHandler)sPJsonWebSecurityTokenHandler).Configuration.IssuerTokenResolver = FederatedAuthentication.ServiceConfiguration.IssuerTokenResolver;
		return sPJsonWebSecurityTokenHandler;
	}

	private static void LogHttpHeader(HttpRequest request, ULSTraceLevel traceLevel, string msg)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (request == null || request.Headers == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(msg);
		stringBuilder.Append("\n");
		NameValueCollection headers = request.Headers;
		string[] allKeys = headers.AllKeys;
		string[] array = allKeys;
		foreach (string text in array)
		{
			stringBuilder.Append(text);
			stringBuilder.Append(":");
			string[] values = headers.GetValues(text);
			for (int j = 0; j < values.Length; j++)
			{
				stringBuilder.Append("<name>");
				stringBuilder.Append(values[j]);
				stringBuilder.Append("</name>");
				if (j < values.Length - 1)
				{
					stringBuilder.Append(", ");
				}
			}
			stringBuilder.Append("\n");
			if (stringBuilder.Length > 8192)
			{
				break;
			}
		}
		ULS.SendTraceTag(21103941u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, traceLevel, stringBuilder.ToString());
	}

	static SPApplicationAuthenticationModule()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected O, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected O, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Expected O, but got Unknown
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Expected O, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected O, but got Unknown
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Expected O, but got Unknown
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected O, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Expected O, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected O, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected O, but got Unknown
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Expected O, but got Unknown
		SPApplicationAuthenticationAllowedEndPoint[] array = (SPApplicationAuthenticationAllowedEndPoint[])(object)new SPApplicationAuthenticationAllowedEndPoint[21];
		SPApplicationAuthenticationAllowedEndPoint val = new SPApplicationAuthenticationAllowedEndPoint();
		val.RelativeEndPoint = "/_vti_bin/client.svc";
		val.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[0] = val;
		SPApplicationAuthenticationAllowedEndPoint val2 = new SPApplicationAuthenticationAllowedEndPoint();
		val2.RelativeEndPoint = "/_vti_bin/listdata.svc";
		val2.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[1] = val2;
		SPApplicationAuthenticationAllowedEndPoint val3 = new SPApplicationAuthenticationAllowedEndPoint();
		val3.RelativeEndPoint = "/_vti_bin/sites.asmx";
		val3.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[2] = val3;
		SPApplicationAuthenticationAllowedEndPoint val4 = new SPApplicationAuthenticationAllowedEndPoint();
		val4.RelativeEndPoint = "/_api/";
		val4.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[3] = val4;
		SPApplicationAuthenticationAllowedEndPoint val5 = new SPApplicationAuthenticationAllowedEndPoint();
		val5.RelativeEndPoint = "/_vti_bin/ExcelRest.aspx";
		val5.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[4] = val5;
		SPApplicationAuthenticationAllowedEndPoint val6 = new SPApplicationAuthenticationAllowedEndPoint();
		val6.RelativeEndPoint = "/_vti_bin/ExcelRest.ashx";
		val6.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[5] = val6;
		SPApplicationAuthenticationAllowedEndPoint val7 = new SPApplicationAuthenticationAllowedEndPoint();
		val7.RelativeEndPoint = "/_vti_bin/ExcelService.asmx";
		val7.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[6] = val7;
		SPApplicationAuthenticationAllowedEndPoint val8 = new SPApplicationAuthenticationAllowedEndPoint();
		val8.RelativeEndPoint = "/_vti_bin/PowerPivot16/UsageReporting.svc";
		val8.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[7] = val8;
		SPApplicationAuthenticationAllowedEndPoint val9 = new SPApplicationAuthenticationAllowedEndPoint();
		val9.RelativeEndPoint = "/_vti_bin/DelveApi.ashx";
		val9.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[8] = val9;
		SPApplicationAuthenticationAllowedEndPoint val10 = new SPApplicationAuthenticationAllowedEndPoint();
		val10.RelativeEndPoint = "/_vti_bin/DelveEmbed.ashx";
		val10.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[9] = val10;
		SPApplicationAuthenticationAllowedEndPoint val11 = new SPApplicationAuthenticationAllowedEndPoint();
		val11.RelativeEndPoint = "/_layouts/15/getpreview.ashx";
		val11.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[10] = val11;
		SPApplicationAuthenticationAllowedEndPoint val12 = new SPApplicationAuthenticationAllowedEndPoint();
		val12.RelativeEndPoint = "/_vti_bin/wopi.ashx";
		val12.ApplicationId = "wopi";
		array[11] = val12;
		SPApplicationAuthenticationAllowedEndPoint val13 = new SPApplicationAuthenticationAllowedEndPoint();
		val13.RelativeEndPoint = "/_layouts/15/userphoto.aspx";
		val13.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[12] = val13;
		SPApplicationAuthenticationAllowedEndPoint val14 = new SPApplicationAuthenticationAllowedEndPoint();
		val14.RelativeEndPoint = "/_layouts/15/online/handlers/SpoSuiteLinks.ashx";
		val14.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[13] = val14;
		SPApplicationAuthenticationAllowedEndPoint val15 = new SPApplicationAuthenticationAllowedEndPoint();
		val15.RelativeEndPoint = "/_layouts/15/wopiembedframe.aspx";
		val15.ApplicationId = "wopi";
		array[14] = val15;
		SPApplicationAuthenticationAllowedEndPoint val16 = new SPApplicationAuthenticationAllowedEndPoint();
		val16.RelativeEndPoint = "/_vti_bin/homeapi.ashx";
		val16.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[15] = val16;
		SPApplicationAuthenticationAllowedEndPoint val17 = new SPApplicationAuthenticationAllowedEndPoint();
		val17.RelativeEndPoint = "/_vti_bin/publiccdn.ashx";
		val17.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[16] = val17;
		SPApplicationAuthenticationAllowedEndPoint val18 = new SPApplicationAuthenticationAllowedEndPoint();
		val18.RelativeEndPoint = "/_vti_bin/TaxonomyInternalService.json/GetSuggestions";
		val18.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[17] = val18;
		SPApplicationAuthenticationAllowedEndPoint val19 = new SPApplicationAuthenticationAllowedEndPoint();
		val19.RelativeEndPoint = "/_layouts/15/download.aspx";
		val19.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[18] = val19;
		SPApplicationAuthenticationAllowedEndPoint val20 = new SPApplicationAuthenticationAllowedEndPoint();
		val20.RelativeEndPoint = "/_layouts/15/doc.aspx";
		val20.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[19] = val20;
		SPApplicationAuthenticationAllowedEndPoint val21 = new SPApplicationAuthenticationAllowedEndPoint();
		val21.RelativeEndPoint = "/_layouts/15/WopiFrame.aspx";
		val21.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array[20] = val21;
		s_AllowedEndPoints = array;
		SPApplicationAuthenticationAllowedEndPoint[] array2 = (SPApplicationAuthenticationAllowedEndPoint[])(object)new SPApplicationAuthenticationAllowedEndPoint[3];
		SPApplicationAuthenticationAllowedEndPoint val22 = new SPApplicationAuthenticationAllowedEndPoint();
		val22.RelativeEndPoint = "/_layouts/15/wopiembedframe.aspx";
		val22.ApplicationId = "wopi";
		array2[0] = val22;
		SPApplicationAuthenticationAllowedEndPoint val23 = new SPApplicationAuthenticationAllowedEndPoint();
		val23.RelativeEndPoint = "/_layouts/15/doc.aspx";
		val23.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array2[1] = val23;
		SPApplicationAuthenticationAllowedEndPoint val24 = new SPApplicationAuthenticationAllowedEndPoint();
		val24.RelativeEndPoint = "/_layouts/15/WopiFrame.aspx";
		val24.ApplicationId = "00000003-0000-0ff1-ce00-000000000000";
		array2[2] = val24;
		s_AllowedPreAuthEndPoints = array2;
		SPApplicationAuthenticationAllowedEndPoint[] array3 = (SPApplicationAuthenticationAllowedEndPoint[])(object)new SPApplicationAuthenticationAllowedEndPoint[1];
		SPApplicationAuthenticationAllowedEndPoint val25 = new SPApplicationAuthenticationAllowedEndPoint();
		val25.RelativeEndPoint = "/_vti_bin/wopi.ashx";
		val25.ApplicationId = "wopi";
		array3[0] = val25;
		s_AllowedAppPlusUserWopiEndPoints = array3;
		SPApplicationAuthenticationAllowedEndPoint[] array4 = (SPApplicationAuthenticationAllowedEndPoint[])(object)new SPApplicationAuthenticationAllowedEndPoint[1];
		SPApplicationAuthenticationAllowedEndPoint val26 = new SPApplicationAuthenticationAllowedEndPoint();
		val26.RelativeEndPoint = "/_layouts/15/download.aspx";
		array4[0] = val26;
		s_AllowedQueryStringNoAuthEndPoints = array4;
		mediaServiceUserAgentsRegex = new Regex("^(onedrivempc|onedrivemeta|odmta).*$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
		IgnoreAuthenticationForThrottlingForVroomKillSwitch = Guid.Parse("33db380c-b8ba-4215-929e-1c6469147103");
	}
}
