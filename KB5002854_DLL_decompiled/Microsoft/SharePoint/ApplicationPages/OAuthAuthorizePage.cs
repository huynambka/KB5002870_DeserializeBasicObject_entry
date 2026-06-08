using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class OAuthAuthorizePage : AppAuthorizePageBase
{
	private const char ScopeRightSeperator = '.';

	private string m_clientId;

	private string m_appId;

	private Uri m_redirectUri;

	private OAuthRequestResponseType m_responseType;

	protected PlaceHolder SiteUrlSection;

	protected Label LabelSiteUrl;

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "scope")))
			{
				return (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x1000);
			}
			return (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x2000000);
		}
	}

	internal override SPAppPrincipalIdentityProvider FallbackAppPrincipalIdentityProvider => GetAppPrincipalIdentityProviderForRequest();

	public OAuthAuthorizePage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.EnsureAuthentication();
		ValidateRequest();
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions(((LayoutsPageBase)this).RightsRequired))
			{
				throw new UnauthorizedAccessException();
			}
			base.OnLoad(e);
		}
		catch (UnauthorizedAccessException)
		{
			RedirectWithError("access_denied", null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((Control)(object)this).Context.Response.AddHeader("X-FRAME-OPTIONS", "DENY");
	}

	private void ValidateRequest()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "client_id");
		if (string.IsNullOrEmpty(value))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredQueryString", new object[1] { "client_id" }));
		}
		m_clientId = value;
		if (SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "response_type") == "code")
		{
			m_responseType = OAuthRequestResponseType.Code;
		}
		AppRegistration val = new AppRegistration(SPServiceContext.Current);
		SPAppPrincipalIdentityProvider appPrincipalIdentityProviderForRequest = GetAppPrincipalIdentityProviderForRequest();
		SPAppPrincipalIdentifier val2 = SPAppPrincipalIdentifier.Create(m_clientId, appPrincipalIdentityProviderForRequest, SPServiceContext.Current);
		SPAppPrincipalInfo val3 = val.GetAppInfo(val2, false);
		if (val3 == null)
		{
			val3 = LookupAppInfo(m_clientId);
		}
		if (val3 == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", new object[1] { m_clientId }));
		}
		m_appId = val3.Name;
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "redirect_uri");
		if (value2 != null)
		{
			Uri uri = new Uri(value2, UriKind.Absolute);
			if (!val3.IsAllowedRedirectUri(uri))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "redirect_uri" }));
			}
			m_redirectUri = uri;
		}
		else
		{
			if (val3.RedirectUrl == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppHasNoRedirectUrl", new object[1] { m_clientId }));
			}
			m_redirectUri = val3.RedirectUrl;
		}
		if (!SPAppPrincipalInfo.IsInternalAppPrincipal(m_appId))
		{
			IClaimsIdentity claimsIdentityFromContext = SPSecurityContext.GetClaimsIdentityFromContext();
			ClaimsIdentity val4 = (ClaimsIdentity)(object)((claimsIdentityFromContext is ClaimsIdentity) ? claimsIdentityFromContext : null);
			if (val4 == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoClaimsIdentity", new object[0]));
			}
		}
		if (m_responseType != OAuthRequestResponseType.Code)
		{
			ULS.SendTraceTag(3526977u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Invalid response type {0}.", new object[1] { m_responseType });
			RedirectWithError("unsupported_response_type", null);
		}
		bool flag = false;
		if ((val2.IdentityProvider == SPAppPrincipalIdentityProvider.Internal && m_responseType == OAuthRequestResponseType.Code) || (val2.IdentityProvider == SPAppPrincipalIdentityProvider.External && m_responseType == OAuthRequestResponseType.Code))
		{
			flag = true;
		}
		if (!flag)
		{
			ULS.SendTraceTag(3526978u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Invalid response type {0}. IdentityProvider={1}", new object[2]
			{
				m_responseType,
				((object)val2.IdentityProvider).ToString()
			});
			RedirectWithError("unsupported_response_type", null);
		}
		if (!TryGeneratePermissionXml(out var permissionXml, out var errorDescription))
		{
			RedirectWithError("invalid_scope", errorDescription);
		}
		base.ConsentUIAppPermXml = permissionXml;
		base.ExistingAppId = m_appId;
		base.NeedCreateApp = false;
		base.ConsentUIAppId = m_appId;
		base.ConsentUIAppTitle = val3.Title;
		base.ConsentUIAppRealm = val3.GetCommaSeparatedEndpointAuthorities();
		base.ConsentUIAppRedirectUrl = ((val3.RedirectUrl == null) ? string.Empty : val3.RedirectUrl.OriginalString);
		base.DisplayRawInput = false;
	}

	private bool TryGeneratePermissionXml(out string permissionXml, out string errorDescription)
	{
		permissionXml = string.Empty;
		errorDescription = string.Empty;
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "scope")))
		{
			permissionXml = SPAppPermissionProvider.EmptyPermissionRequestXml;
			return true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
		{
			string[] array = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "scope").Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			xmlWriter.WriteStartElement("AppPermissionRequests");
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string[] array3 = text.Split('.');
				if (array3.Length == 2)
				{
					string key = array3[0];
					string text2 = array3[1];
					if (!SPAppPermissionProvider.AliasMap.ContainsKey(key))
					{
						errorDescription = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidOAuthScope", new object[1] { text });
						return false;
					}
					if (string.Equals(text2, "FullControl", StringComparison.OrdinalIgnoreCase))
					{
						errorDescription = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidOAuthScope", new object[1] { text });
						return false;
					}
					xmlWriter.WriteStartElement("AppPermissionRequest");
					xmlWriter.WriteAttributeString("Scope", SPAppPermissionProvider.AliasMap[key]);
					xmlWriter.WriteAttributeString("Right", text2);
					xmlWriter.WriteEndElement();
					continue;
				}
				if (array3.Length == 3 && array3[0] == "List")
				{
					if (!Guid.TryParse(array3[1], out var result))
					{
						errorDescription = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidOAuthScope", new object[1] { text });
						return false;
					}
					string key2 = array3[0];
					string text3 = array3[2];
					if (string.Equals(text3, "FullControl", StringComparison.OrdinalIgnoreCase))
					{
						errorDescription = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidOAuthScope", new object[1] { text });
						return false;
					}
					xmlWriter.WriteStartElement("AppPermissionRequest");
					xmlWriter.WriteAttributeString("Scope", SPAppPermissionProvider.AliasMap[key2]);
					xmlWriter.WriteAttributeString("Right", text3);
					xmlWriter.WriteStartElement("Property");
					xmlWriter.WriteAttributeString("Name", "ListId");
					xmlWriter.WriteAttributeString("Value", result.ToString());
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
					continue;
				}
				errorDescription = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidOAuthScope", new object[1] { text });
				return false;
			}
			xmlWriter.WriteEndElement();
		}
		permissionXml = stringBuilder.ToString();
		return true;
	}

	private void RedirectWithError(string errorCode, string errorDescription)
	{
		if (m_redirectUri == null)
		{
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(errorCode))
		{
			throw new ArgumentNullException("errorCode");
		}
		string text = SPUtilityInternal.AppendQueryStringParameterToUrl(m_redirectUri.OriginalString, "error", errorCode);
		if (!string.IsNullOrEmpty(errorDescription))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "error_description", errorDescription);
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "state");
		if (!string.IsNullOrEmpty(value))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "state", value);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private void RedirectWithSuccess(string authCode)
	{
		if (m_redirectUri == null)
		{
			throw new InvalidOperationException();
		}
		string text = m_redirectUri.OriginalString;
		if (!SPAppPrincipalInfo.IsInternalAppPrincipal(m_appId))
		{
			if (string.IsNullOrEmpty(authCode))
			{
				throw new ArgumentNullException("authCode");
			}
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "code", authCode);
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "state");
		if (!string.IsNullOrEmpty(value))
		{
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "state", value);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	protected void BtnDeny_Click(object sender, EventArgs e)
	{
		RedirectWithError("access_denied", null);
	}

	protected void BtnAllow_Click(object sender, EventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (((Page)(object)this).IsValid)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
			}
			bool hasScope = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "scope"));
			ConsentAndRedirect(hasScope);
		}
	}

	private void ConsentAndRedirect(bool hasScope)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		string text = null;
		string errorDescription = null;
		string authCode = null;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (hasScope)
			{
				GrantAppAccess();
			}
			authCode = GetAuthorizationCode(m_clientId, m_redirectUri);
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1401673u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)20, "UnauthorizedAccessException when grant app access. AppId={0}, Exception={1}", new object[2]
			{
				base.ConsentUIAppId,
				ex.ToString()
			});
			text = "access_denied";
		}
		catch (Exception ex2)
		{
			if (SPUtility.FIsFatalException(ex2))
			{
				throw;
			}
			ULS.SendTraceTag(1401674u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)20, "Exception when grant app access. AppId={0}, Exception={1}", new object[2]
			{
				base.ConsentUIAppId,
				ex2.ToString()
			});
			text = "server_error";
			Exception ex3 = default(Exception);
			errorDescription = (errorDescription = SPUtility.GetErrorMessageFromException(ex2, false, ref ex3));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (text != null)
		{
			RedirectWithError(text, errorDescription);
		}
		else
		{
			RedirectWithSuccess(authCode);
		}
	}

	private string GetAuthorizationCode(string appIdentifier, Uri redirectUri)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (SPAppPrincipalInfo.IsInternalAppPrincipal(appIdentifier))
		{
			return string.Empty;
		}
		if (null == redirectUri)
		{
			throw new ArgumentNullException("redirectUri");
		}
		if (SPClaimEncodingManager.IsEncodedClaim(appIdentifier))
		{
			SPClaim val = SPClaimEncodingManager.DecodeClaim(appIdentifier);
			ULS.SendTraceTag(3526982u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "The app identifer {0} is encoded claim, use the decode value {1}", new object[2] { appIdentifier, val.Value });
			appIdentifier = val.Value;
		}
		SPIdentityContext current = SPIdentityContext.Current;
		if (current == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoClaimsIdentity", new object[0]));
		}
		SPApplicationAuthenticationManager manager = SPApplicationAuthenticationManager.GetManager(SPServiceContext.Current);
		SPApplicationDelegationCreationParameters val2 = new SPApplicationDelegationCreationParameters(SPApplicationDelegationUserPrincipal.Create(current), SPApplicationDelegationApplicationPrincipal.Create(appIdentifier), redirectUri);
		val2.Consent = (SPApplicationDelegationConsentType)2;
		SPApplicationDelegation val3 = null;
		try
		{
			val3 = manager.DelegationTable.CreateOrUpdateDelegation(val2);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1951760u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "OAuthAuthorize: failed to create/update delegation. Exception details:{0}.", new object[1] { ex.ToString() });
			throw new SPException(ex.Message, (Exception)ex);
		}
		return val3.AuthorizationCode;
	}

	private SPAppPrincipalIdentityProvider GetAppPrincipalIdentityProviderForRequest()
	{
		if (SPClaimEncodingManager.IsEncodedClaim(m_clientId))
		{
			return SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(m_clientId);
		}
		return SPAppPrincipalIdentityProvider.External;
	}
}
