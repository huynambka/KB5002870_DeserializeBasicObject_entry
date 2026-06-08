using System;
using System.IdentityModel.Tokens;
using System.Runtime.InteropServices;
using System.Web.Configuration;
using System.Web.UI;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel.Pages;

public class IdentityModelSignInPageBase : UnsecuredLayoutsPageBase
{
	internal const string FederationLoginPageRequest = "FederationLoginPageRequest";

	protected override bool AllowAnonymousAccess => true;

	protected override bool AllowNullWeb => true;

	protected virtual bool CheckForFormsAccess => true;

	protected virtual bool CheckForFam => true;

	protected virtual bool AllowCaching => false;

	protected internal override bool DisableDeltaRedirect => true;

	protected virtual string LogPrefix => string.Empty;

	protected virtual Uri SiteUrl
	{
		get
		{
			Uri uri = null;
			if (((UnsecuredLayoutsPageBase)this).Web != null)
			{
				Uri uri2 = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
				uri = new Uri(uri2.GetComponents(UriComponents.SchemeAndServer, UriFormat.SafeUnescaped));
			}
			if (null == uri && ((Control)(object)this).Context != null)
			{
				uri = new Uri(SPAlternateUrl.ContextUri.GetComponents(UriComponents.SchemeAndServer, UriFormat.SafeUnescaped));
			}
			if (Uri.TryCreate(SPHttpUtility.UrlKeyValueDecode(RequestedPageLocation()), UriKind.RelativeOrAbsolute, out var result))
			{
				if (result.IsAbsoluteUri)
				{
					result = new Uri(result.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped), UriKind.Relative);
				}
				uri = new Uri(uri, result);
			}
			return uri;
		}
	}

	protected virtual int SiteUrlCompatibilityLevel
	{
		get
		{
			int result = 15;
			try
			{
				result = SPRequestModule.GetContextCompatibilityLevel(SiteUrl);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1681219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)20, "Exception trying get context compatibility level: {0}", new object[1] { ex.ToString() });
			}
			return result;
		}
	}

	protected virtual Uri AppliesTo
	{
		get
		{
			Uri result = null;
			Uri webApplicationUriForHttpContext = SPClaimProviderManager.GetWebApplicationUriForHttpContext();
			if (null == webApplicationUriForHttpContext)
			{
				ULS.SendTraceTag(1731421238u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, LogPrefix + "Could not determine a valid web application/zone for '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
				throw new InvalidOperationException();
			}
			Uri result2 = null;
			if (Uri.TryCreate(SPHttpUtility.UrlKeyValueDecode(RequestedPageLocation()), UriKind.RelativeOrAbsolute, out result2))
			{
				if (result2.IsAbsoluteUri)
				{
					result2 = new Uri(result2.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped), UriKind.Relative);
				}
				result = new Uri(webApplicationUriForHttpContext, result2);
			}
			return result;
		}
	}

	protected virtual void EstablishSessionWithToken(SecurityToken securityToken, SPSessionTokenWriteType sessionCookie)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		if (securityToken == null)
		{
			throw new ArgumentNullException("securityToken");
		}
		SPFederationAuthenticationModule fam = FederatedAuthentication.WSFederationAuthenticationModule as SPFederationAuthenticationModule;
		if (fam == null)
		{
			ULS.SendTraceTag(1430941u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Federated authentication module is missing for request '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			throw new InvalidOperationException();
		}
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			fam.SetPrincipalAndWriteSessionToken(securityToken, sessionCookie);
		});
	}

	protected virtual string RequestedPageLocation()
	{
		string text = null;
		if (((Control)(object)this).Context == null || ((Control)(object)this).Context.Request == null || !SPRequestParameterUtility.IsNotNull(((Page)this).Request))
		{
			text = null;
		}
		else if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl)) && SPUtilityInternal.StsContains(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl), "Authenticate.aspx") && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source")))
		{
			text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source");
		}
		else if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl)))
		{
			text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl);
		}
		if (text == null)
		{
			text = "/";
		}
		return text;
	}

	protected virtual void RedirectToSuccessUrl()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		if (((Control)(object)this).Context == null || ((Control)(object)this).Context.Request == null || !SPRequestParameterUtility.IsNotNull(((Page)this).Request))
		{
			text = null;
		}
		else if (SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Context.Request, "loginasanotheruser", "true", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source")))
		{
			text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source");
		}
		else if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl)))
		{
			text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, SPGlobal.strReturnUrl);
		}
		if (text == null)
		{
			text = "/";
		}
		ULS.SendTraceTag(1714582891u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, LogPrefix + "Successfully authenticated, redirecting to '{0}'.", new object[1] { text });
		SPRedirectFlags val = (SPRedirectFlags)0;
		if (SPControl.GetContextWeb(((Control)(object)this).Context) == null && Uri.IsWellFormedUriString(text, UriKind.Absolute) && (SPPersistedObject)(object)SPWebApplication.Lookup(new Uri(text), false) != (SPPersistedObject)null)
		{
			val = (SPRedirectFlags)2;
		}
		SPUtility.Redirect(text, val, ((Control)(object)this).Context);
	}

	protected override void OnPreInit(EventArgs e)
	{
		//IL_0033: Expected O, but got Unknown
		try
		{
			((UnsecuredLayoutsPageBase)this).OnPreInit(e);
			if (((Page)(object)this).MasterPageFile != null && !SPUtility.IsCompatibilityLevel15Up)
			{
				((Page)(object)this).MasterPageFile = "/" + SPUtility.ContextLayoutsFolder + "/simplev4.master";
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthzenImprovedLoggingForEscalations) && SPGlobal.GetIsSPO(true) && ((Exception)(object)ex2).InnerException is COMException)
			{
				string text = "COMException caught during sign in flow. Numerous occurrences of this event paired with 'fa44' in a short time indicates more than a transient database issue. Exception: '{1}'.";
				ULS.SendTraceTag(20289567u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)15, text, new object[1] { ((object)ex2).ToString() });
			}
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			if (((Control)(object)this).Context == null)
			{
				ULS.SendTraceTag(2187679u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get HttpContext for request.");
				throw new InvalidOperationException();
			}
			((Control)(object)this).Context.Request.ServerVariables["FederationLoginPageRequest"] = "1";
			if (CheckForFormsAccess && AuthenticationMode.Forms != SPSecurity.AuthenticationMode)
			{
				SPUtilityInternal.Send403(((Control)(object)this).Context, false);
			}
			if (!AllowCaching)
			{
				((Page)this).Response.Cache.SetNoStore();
			}
			((UnsecuredLayoutsPageBase)this).ShowStandardControls = false;
			((UnsecuredLayoutsPageBase)this).OnLoad(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17376476u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "OnLoad failed for IdentityModelSignInPageBase. Exception: '{0}'.", new object[1] { ex });
			throw;
		}
	}

	protected virtual void SetThreadCultureFromRequestedWeb()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		Uri siteUrl = SiteUrl;
		SPSite val = new SPSite(siteUrl.AbsoluteUri);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPUtility.SetThreadCulture(val2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
