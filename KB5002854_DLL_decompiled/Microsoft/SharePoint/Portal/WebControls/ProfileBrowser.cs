using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileBrowser : WebPartLoc, IScriptControl, IDesignTimeHtmlProvider
{
	private const string ProfileBrowserSilverlightControlId = "ProfileBrowserSilverlightControl";

	private const string _slUserType = "User";

	private const string _slOrganizationType = "Organization";

	private const string _regionResultSuffix = "_Region_Result";

	private ScriptManager m_scriptManager;

	private Panel m_container;

	private Panel m_simpleProfileBrowser;

	private TextBox m_persistData;

	private LinkButton m_treeViewButton;

	private LinkButton m_slViewButton;

	private bool m_onlyShowHtmlView;

	private ProfileType m_activeProfileType = ProfileType.User;

	private bool m_isSwitchedToHtmlView;

	private ProfileType ProfileType => m_activeProfileType;

	[Resources("ProfileBrowser_OnlyHTML_Text", "ProfileBrowser_DefaultValues_Text", "ProfileBrowser_OnlyHTML_Text")]
	[WebBrowsable(true)]
	public bool OnlyShowHtmlView
	{
		get
		{
			return m_onlyShowHtmlView;
		}
		set
		{
			m_onlyShowHtmlView = value;
		}
	}

	private bool IsSwitchedToHtmlView
	{
		get
		{
			return m_isSwitchedToHtmlView;
		}
		set
		{
			m_isSwitchedToHtmlView = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return StringResourceManager.GetString((LocStringId)7946);
	}

	private void Refresh()
	{
		if (m_persistData == null || string.IsNullOrEmpty(m_persistData.Text))
		{
			return;
		}
		if (m_persistData.Text.StartsWith(ProfileType.Organization.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			m_activeProfileType = ProfileType.Organization;
			return;
		}
		if (m_persistData.Text.StartsWith(ProfileType.User.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			m_activeProfileType = ProfileType.User;
			return;
		}
		throw new InvalidValueException(StringResourceManager.GetString((LocStringId)7264));
	}

	protected virtual IEnumerable<ScriptReference> GetScriptReferences()
	{
		ScriptReference scriptReference = new ScriptReference();
		scriptReference.Path = ((Control)(object)this).ResolveClientUrl("/_layouts/Silverlight.js");
		return new ScriptReference[1] { scriptReference };
	}

	protected virtual IEnumerable<ScriptDescriptor> GetScriptDescriptors()
	{
		ScriptControlDescriptor scriptControlDescriptor = new ScriptControlDescriptor("Microsoft.SharePoint.Portal.WebControls.ProfileBrowser", ((Control)(object)this).ClientID);
		return new ScriptDescriptor[1] { scriptControlDescriptor };
	}

	IEnumerable<ScriptReference> IScriptControl.GetScriptReferences()
	{
		return GetScriptReferences();
	}

	IEnumerable<ScriptDescriptor> IScriptControl.GetScriptDescriptors()
	{
		return GetScriptDescriptors();
	}

	protected override void OnInit(EventArgs e)
	{
		m_scriptManager = ScriptManager.GetCurrent(((Control)(object)this).Page);
		if (m_scriptManager != null && !m_scriptManager.EnablePartialRendering)
		{
			try
			{
				m_scriptManager.EnablePartialRendering = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(964326251u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, "Error setting EnablePartialRendering: " + ex.ToString());
				throw;
			}
		}
		((WebPart)this).Height = "552px";
		((WebPart)this).OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		m_simpleProfileBrowser = new Panel();
		m_simpleProfileBrowser.ID = "_SimpleProfileBrowser";
		((Control)(object)this).Controls.Add(m_simpleProfileBrowser);
		m_persistData = new TextBox();
		m_persistData.Style.Add("position", "absolute");
		m_persistData.Style.Add("display", "none");
		m_persistData.Attributes.Add("title", StringResourceManager.GetString((LocStringId)7946));
		((Control)(object)this).Controls.Add(m_persistData);
		m_container = new Panel();
		m_container.ID = "_Browser_Container";
		m_container.Style.Add("text-align", "center");
		m_container.Style.Add("border-bottom", "1px #91cdf2 solid");
		m_container.Style.Add("height", "97%");
		((Control)(object)this).Controls.Add(m_container);
		m_treeViewButton = new LinkButton();
		m_treeViewButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7956));
		m_treeViewButton.Style.Add("margin-bottom", "5px");
		m_treeViewButton.Style.Add("margin-left", "5px");
		m_treeViewButton.Click += delegate
		{
			IsSwitchedToHtmlView = true;
			m_container.Style.Add("height", "0%");
		};
		((Control)(object)this).Controls.Add(m_treeViewButton);
		m_slViewButton = new LinkButton();
		m_slViewButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7955));
		m_slViewButton.Style.Add("margin-bottom", "5px");
		m_slViewButton.Style.Add("margin-left", "5px");
		m_slViewButton.Click += delegate
		{
			IsSwitchedToHtmlView = false;
			m_container.Style.Add("height", "95%");
		};
		((Control)(object)this).Controls.Add(m_slViewButton);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		CssRegistration.Register("profilebrowser.css");
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ProfileBrowserScriptRes.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Core.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ProfileBrowserControl.js", false);
		if (SPContext.Current.IsDesignTime)
		{
			return;
		}
		try
		{
			RegisterScript();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1735288631u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, "ProfileBrowser: Error on prerender: {0}.", ex);
			if (((WebPart)(object)this).IsStandalone)
			{
				((Control)(object)this).Visible = false;
			}
		}
	}

	private void RegisterScript()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		string text = UrlUtility.EnsureNoTrailingSlash(contextWeb.Url);
		string text2 = string.Empty;
		string text3 = "LTR";
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			text3 = "RTL";
		}
		if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && SPContext.Current.Site != null && (SPPersistedObject)(object)SPContext.Current.Site.WebApplication != (SPPersistedObject)null && SPContext.Current.Site.WebApplication.CrossDomainPhotosEnabled)
		{
			UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.Current, IgnoreUserPrivacy: false, backwardCompatible: false);
			if (!UserProfileGlobal.IsUrlOnSameHostAndPort(userProfileManager.MySiteHostUrl))
			{
				text2 = "try\r\n                                                  {\r\n                                                    sender.GetHost().content.HierarchyChartObject.SetCrossDomainPhotoSettings('" + SPHttpUtility.EcmaScriptStringLiteralEncode(UserProfileGlobal.GetCrossDomainUserPhotoUrl(null, UserPhotoSize.Medium, null)) + "', true);\r\n                                                  }\r\n                                                  catch (err) { }";
			}
		}
		m_scriptManager.RegisterScriptControl<ProfileBrowser>(this);
		string text4 = "function CreateHierarchyChartControl(parentId, profileId, type, persistControlId, flowDirection, silverLightControlId)\r\n                {\r\n                    var initParam = profileId + ',' + type + ',' + persistControlId + ',' + flowDirection + ',' + silverLightControlId;\r\n                    var host = document.getElementById(parentId);\r\n\r\n                    host.setAttribute('width', '100%');\r\n                    host.setAttribute('height', '100%');\r\n                   \r\n                    Silverlight.createObject('/_layouts/ClientBin/hierarchychart.xap',\r\n                                                host,\r\n                                                silverLightControlId,\r\n\t\t                                    {\r\n                                                top: '30',\r\n\t\t\t                                    width: '100%',\r\n\t\t\t                                    height: '100%',\r\n                                                version: '4.0.50401.0',\r\n                                                isWindowless: 'true',\r\n                                                enableHtmlAccess: 'true'\r\n\t\t                                    },\r\n\t\t                                    {\r\n                                                onLoad: OnHierarchyChartLoaded\r\n                                            },\r\n                                            initParam,\r\n                                            null);\r\n                }\r\n\r\n                function OnHierarchyChartLoaded(sender)\r\n                {\r\n                    var params = sender.GetHost().InitParams.split(',');\r\n                    var profileId = params[0];\r\n                    var profileType = params[1];\r\n                    var persistControlId = params[2];\r\n                    var silverLightControlId = params[4];\r\n                    \r\n                    sender.GetHost().content.HierarchyChartObject.SetPersistControlId(persistControlId);\r\n                    sender.GetHost().content.HierarchyChartObject.SetSilverLightControlId(silverLightControlId);\r\n                    sender.GetHost().content.HierarchyChartObject.SetProfileServiceUrl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');\r\n                    " + text2 + "\r\n\r\n                    // Check if this is returning session, pulling out profile from cookie\r\n                    var lastVisitedProfile = GetLastVisitedProfile(persistControlId)\r\n                    if (lastVisitedProfile != null)\r\n                    {\r\n                        params = lastVisitedProfile.split(',');\r\n                        if (params.length > 1)\r\n                        {\r\n                            profileId = params[1];\r\n                            profileType = params[0];\r\n                        }\r\n                    }\r\n\r\n                    sender.GetHost().content.HierarchyChartObject.SetNewProfile(profileId, profileType);\r\n                }\r\n\r\n                function HideControls(controlIds)\r\n                {\r\n                    for (i=0; i < controlIds.length; i++)\r\n                    {\r\n                        var control = document.getElementById(controlIds[i]);\r\n                        if (control != null)\r\n                        {\r\n                            control.style.display = 'none';\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function GetLastVisitedProfile(persistControlId)\r\n                {\r\n                    var control = document.getElementById(persistControlId);\r\n                    return control.value;\r\n                }\r\n                ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__SilverLightHierarchyCreationScript__", text4);
		if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType") != null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
			if (value.StartsWith("User", StringComparison.OrdinalIgnoreCase))
			{
				m_activeProfileType = ProfileType.User;
			}
			else if (value.StartsWith("Organization", StringComparison.OrdinalIgnoreCase))
			{
				m_activeProfileType = ProfileType.Organization;
			}
		}
		text4 = "CreateHierarchyChartControl('" + m_container.ClientID + "', '";
		string empty = string.Empty;
		string empty2 = string.Empty;
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
		if (profilePropertyLoader != null && profilePropertyLoader.Type == ProfileType.User)
		{
			empty = profilePropertyLoader.ProfileLoaded["AccountName"].Value.ToString();
			empty2 = "User";
		}
		else if (profilePropertyLoader != null && profilePropertyLoader.Type == ProfileType.Organization)
		{
			empty = (profilePropertyLoader.LoadedProfile as OrganizationProfile).RecordId.ToString();
			empty2 = "Organization";
		}
		else
		{
			empty = ((SPPrincipal)contextWeb.CurrentUser).LoginName;
			empty2 = "User";
		}
		string text5 = string.Empty;
		UserProfile userProfile = ((profilePropertyLoader == null) ? null : ((profilePropertyLoader.ProfileLoaded != null) ? profilePropertyLoader.ProfileLoaded : profilePropertyLoader.ProfileCurrentUser));
		if (userProfile != null)
		{
			text5 = userProfile["AccountName"].Value.ToString();
		}
		string text6 = text4;
		text4 = text6 + SPHttpUtility.EcmaScriptStringLiteralEncode(empty) + "', '" + empty2 + "', '" + m_persistData.ClientID + "', '" + text3 + "','ProfileBrowserSilverlightControl');";
		string text7 = "function CreateProfileBrowser_" + ((Control)(object)this).ClientID + "()\r\n                 {\r\n                ";
		string empty3 = string.Empty;
		if (OnlyShowHtmlView || IsSwitchedToHtmlView)
		{
			m_treeViewButton.Visible = false;
			m_slViewButton.Visible = IsSwitchedToHtmlView;
			empty3 = "var tree = new SP.UI.Portal.SimpleProfileBrowser('" + SPHttpUtility.EcmaScriptStringLiteralEncode(empty) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "', '" + m_simpleProfileBrowser.ClientID + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "',false);";
			text7 = text7 + empty3 + "}";
		}
		else
		{
			m_treeViewButton.Visible = true;
			m_slViewButton.Visible = false;
			empty3 = "HideControls(['" + m_treeViewButton.ClientID + "']);\r\n                      var tree = new SP.UI.Portal.SimpleProfileBrowser('" + SPHttpUtility.EcmaScriptStringLiteralEncode(empty) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "', '" + m_simpleProfileBrowser.ClientID + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "',true);";
			string text8 = text7;
			text7 = text8 + "if (Silverlight.isInstalled('4.0.50401.0'))\r\n                      {\r\n                          " + text4 + "\r\n                      }\r\n                      else\r\n                      {\r\n                          " + empty3 + "\r\n                      }\r\n                  }\r\n                  ";
		}
		text7 = text7 + "_spBodyOnLoadFunctionNames.push(\"CreateProfileBrowser_" + ((Control)(object)this).ClientID + "\");\r\n                 ";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__SilverLightHierarchyCreation__" + ((Control)(object)this).ClientID, text7);
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
		if (!SPContext.Current.IsDesignTime && ((Control)(object)this).Page.IsPostBack)
		{
			((Control)(object)this).EnsureChildControls();
			Refresh();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		base.RenderWebPart(writer);
	}
}
