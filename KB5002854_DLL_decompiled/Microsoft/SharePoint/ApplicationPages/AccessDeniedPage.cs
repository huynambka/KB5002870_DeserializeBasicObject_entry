using System;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AccessDeniedPage : UnsecuredLayoutsPageBase
{
	protected Label LabelUserName;

	protected HyperLink HLinkLoginAsAnother;

	protected HyperLink HLinkRequestAccess;

	protected Panel PanelUserName;

	protected AccessRequestsDialog AccessRequestsDialog;

	private string CurrentUserName;

	protected override string MobilePageUrl
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			SPIisSettings iisSettingsWithFallback = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.GetIisSettingsWithFallback(((UnsecuredLayoutsPageBase)this).Site.Zone);
			string components = SPAlternateUrl.ContextUri.GetComponents(UriComponents.Query, UriFormat.SafeUnescaped);
			if (iisSettingsWithFallback.UseClaimsAuthentication && SPUtility.IsAnonymousAccess)
			{
				return SPMobileUtility.GetApplicationPath() + "mblmultilogin.aspx" + '?' + components;
			}
			return SPMobileUtility.GetApplicationPath() + "mbldenied.aspx";
		}
	}

	private void LogInAsAnotherUser()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SPIisSettings iisSettingsWithFallback = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.GetIisSettingsWithFallback(((UnsecuredLayoutsPageBase)this).Site.Zone);
		if (iisSettingsWithFallback.UseClaimsAuthentication)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSupportAnonymousTransitionInScenario) && SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				ULS.SendTraceTag(22873622u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "LogInAsAnotherUser: Skipping sign out logic for anonymous user.");
			}
			else
			{
				FederatedAuthentication.SessionAuthenticationModule.SignOut();
			}
			bool flag = iisSettingsWithFallback.UseWindowsClaimsAuthenticationProvider && iisSettingsWithFallback.ClaimsAuthenticationProviders.Count() == 1;
			string text = ((!flag) ? "Authenticate.aspx" : ((iisSettingsWithFallback.GetClaimsAuthenticationLoginRedirectionUrl() == null) ? null : SPUtility.EnsureUrlSkipsFormsAuthModuleRedirection(iisSettingsWithFallback.GetClaimsAuthenticationLoginRedirectionUrl().ToString(), false)));
			if (!string.IsNullOrEmpty(text))
			{
				SPUtility.Redirect(BuildRedirectUrl(text), (SPRedirectFlags)(flag ? 2 : 5), ((Control)(object)this).Context);
			}
		}
		SPUtility.HandleLoginAsAnotherUser(true);
	}

	private string BuildRedirectUrl(string redirectionUrl)
	{
		string text = redirectionUrl;
		text = ((text.IndexOf('?') != -1) ? (text + "&") : (text + "?"));
		string text2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source") ?? string.Empty;
		return text + "loginasanotheruser=true&Source=" + SPHttpUtility.UrlKeyValueEncode(text2);
	}

	private void CloseConnection()
	{
		((Control)(object)this).Context.Response.AppendHeader("Connection", "close");
		((Control)(object)this).Context.Response.Charset = "utf-8";
		HttpResponse response = HttpContext.Current.Response;
		response.StatusCode = 200;
		response.Clear();
		response.End();
	}

	protected virtual Guid SourceCorrelationId()
	{
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "correlation");
		if (!guid.HasValue)
		{
			guid = Guid.Empty;
		}
		return guid.Value;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((DeltaPage)this).SuppressDelta = true;
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
	}

	private void OnLoadFor14()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		try
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				return;
			}
			CodeToRunElevated val = null;
			if (SPSecurity.AuthenticationMode != AuthenticationMode.None)
			{
				string serverRelativeUrlFromUrl = ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/closeConnection.aspx?loginasanotheruser=true");
				string navigateUrl = "javascript:LoginAsAnother('" + SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrlFromUrl) + "', 1)";
				HLinkLoginAsAnother.NavigateUrl = navigateUrl;
			}
			else
			{
				HLinkLoginAsAnother.Visible = false;
			}
			PanelUserName.Visible = SPWebService.ContentService.ShowUserNameOnAccessDenied;
			bool requestAccessEnabled = true;
			SPObjectType val2 = (SPObjectType)0;
			Guid? gObject = null;
			if (!((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RequestAccessEnabled || !((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled)
			{
				requestAccessEnabled = false;
			}
			else if (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "type") == "list")
			{
				gObject = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "name");
				if (gObject.HasValue)
				{
					val2 = (SPObjectType)1;
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0020: Unknown result type (might be due to invalid IL or missing references)
							//IL_0026: Expected O, but got Unknown
							SPSite val3 = new SPSite(SPFarm.Local, new Uri(((UnsecuredLayoutsPageBase)this).Site.Url), true, SPSecurity.GetDefaultUserToken());
							try
							{
								SPWeb val4 = val3.OpenWeb(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl);
								try
								{
									requestAccessEnabled = false;
									try
									{
										SPList val5 = val4.Lists[gObject.Value];
										if (val5.RequestAccessEnabled)
										{
											requestAccessEnabled = true;
										}
									}
									catch (ArgumentException)
									{
									}
									catch (SPException)
									{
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
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
			}
			if (requestAccessEnabled)
			{
				HLinkRequestAccess.NavigateUrl = "reqacc.aspx?type=" + (((int)val2 == 0) ? "web" : ("list&name=" + SPHttpUtility.UrlKeyValueEncode(gObject.HasValue ? gObject.ToString() : string.Empty)));
			}
			else
			{
				HLinkRequestAccess.Visible = false;
			}
			LabelUserName.Text = SPHttpUtility.HtmlEncode(CurrentUserName);
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(3715542u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "AccessDeniedPage:OnLoadFor14(): Null reference exception. Exception: '{0}'", new object[1] { ex });
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			((UnsecuredLayoutsPageBase)this).OnLoad(e);
			((Page)this).Response.AddHeader(SPConstants.SharePointErrorHeader, "0");
			CurrentUserName = HttpContext.Current.User.Identity.Name;
			IIdentity identity = HttpContext.Current.User.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val != null)
			{
				CurrentUserName = SPClaimExtensionMethods.GetDisplayName(val);
			}
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "loginasanotheruser")) && SPSecurity.AuthenticationMode != AuthenticationMode.None)
			{
				LogInAsAnotherUser();
			}
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "closeConnection")))
			{
				CloseConnection();
			}
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(3715543u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "AccessDeniedPage:OnLoad(): Null reference exception. Exception: '{0}'", new object[1] { ex });
			throw;
		}
		OnLoadFor14();
	}

	protected override void TryToRedirectMobileAccess()
	{
		if (!SPUtility.IsCompatibilityLevel15Up && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "closeConnection")) && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "loginasanotheruser")))
		{
			((UnsecuredLayoutsPageBase)this).TryToRedirectMobileAccess();
		}
	}
}
