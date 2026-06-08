using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Hybrid;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PersonalWebPartPage : WebPartPage, IPersonalPage
{
	private const string GlobalMySiteRedirectUrl = "/MySite.aspx?MySiteRedirect={0}&Source=SP";

	private const string MyDocViewPageName = "MyDocViewPage";

	private PersonalPageCommon m_objCommon;

	private bool m_shouldRegisterProfileHeaderScript;

	private static readonly Guid ODBDefaultToCloudKillSwitch = new Guid("cdfb3c94-615e-4831-9cf2-25786f01c83d");

	public bool IsPersonal => m_objCommon.IsPersonal;

	public SPSite PersonalSite => m_objCommon.PersonalSite;

	public SPWeb PersonalWeb => m_objCommon.PersonalWeb;

	public UserProfile Profile => m_objCommon.Profile;

	public UserProfile MyProfile => m_objCommon.MyProfile;

	public bool IsProfileError => m_objCommon.IsProfileError;

	public string PersonalSiteUrl => m_objCommon.PersonalSiteUrl;

	public string PersonalSiteLayoutsUrl => m_objCommon.PersonalSiteLayoutsUrl;

	public ProfilePropertyLoader ProfilePropertyLoader => m_objCommon.ProfilePropertyLoader;

	public SPSite HostSite => m_objCommon.HostSite;

	public SPWeb HostWeb => m_objCommon.HostWeb;

	public bool ShouldRegisterProfileHeaderScript => m_shouldRegisterProfileHeaderScript;

	public PersonalWebPartPage()
	{
		m_objCommon = new PersonalPageCommon();
	}

	protected override void OnInit(EventArgs e)
	{
		m_objCommon.OnInit((Page)(object)this);
		base.OnInit(e);
		m_shouldRegisterProfileHeaderScript = ShouldRegisterProfileHeaderScriptCheck();
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PersonalWebPartPage.OnLoad");
		try
		{
			if (Profile != null && !Profile.IsPlaceHolder)
			{
				PageUrlNormalization.SetUrl(Profile.PublicUrl);
				if (!SPKillSwitch.IsActivated(ODBDefaultToCloudKillSwitch, "2/12/2018", "SOX_OneDriveDefaultToCloud"))
				{
					try
					{
						HybridSettingsManager hybridSettingsManager = new HybridSettingsManager(SPServiceContext.Current);
						SPO365LinkSettings personalSiteLinkConfiguration = hybridSettingsManager.PersonalSiteLinkConfiguration;
						ULS.SendTraceTag(35136483u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.Medium, "OnedriveDefaultToCloudEnabled: ({0}), IsAudience: ({1})", personalSiteLinkConfiguration.OnedriveDefaultToCloudEnabled, AudienceManager.IsCurrentUserInAudienceOf(personalSiteLinkConfiguration.AudienceText, showUntargetedAudience: true));
						if (personalSiteLinkConfiguration.OnedriveDefaultToCloudEnabled && AudienceManager.IsCurrentUserInAudienceOf(personalSiteLinkConfiguration.AudienceText, showUntargetedAudience: true))
						{
							ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
							UserProfile userProfile = null;
							userProfile = profileLoader.GetUserProfile();
							if (userProfile != null)
							{
								ULS.SendTraceTag(35136512u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.Medium, "userProfile: ({0})", userProfile);
								string text = ((userProfile.HybridRemotePersonalSiteHostUrl == null) ? string.Empty : userProfile.HybridRemotePersonalSiteHostUrl.ToString());
								if (!string.IsNullOrEmpty(text))
								{
									ULS.SendTraceTag(35136513u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.Medium, "remoteMySiteUrl: ({0})", text);
									string text2 = SPUrlUtility.CombineUrl(text, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, string.Format(CultureInfo.InvariantCulture, "/MySite.aspx?MySiteRedirect={0}&Source=SP", new object[1] { "OneDriveDefaultToCloud" })));
									SPUtility.Redirect(text2, (SPRedirectFlags)1, HttpContext.Current);
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(35136514u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "Exception occurred in PersonalPage.OnLoad ({0})", ex.Message);
					}
				}
			}
			base.OnLoad(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		m_objCommon.Dispose();
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)(object)this).OnUnload(e);
		m_objCommon.Dispose();
	}

	protected override void OnPreRender(EventArgs e)
	{
		bool flag = IsMyDocViewPage();
		if (flag)
		{
			MySiteUserControlHelpers.LogMUIUserExperienceInMySites();
		}
		if (ShouldRegisterProfileHeaderScript)
		{
			RegisterProfileHeaderScript(Profile, (Page)(object)this);
			if (flag)
			{
				MyDocViewPage_RegisterMySiteDocumentsTitleScript();
			}
		}
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			((Ribbon)(object)current).TrimById("Ribbon.WebPartPage.Manage");
			((Ribbon)(object)current).TrimById("Ribbon.WebPartPage.Approval");
			((Ribbon)(object)current).TrimById("Ribbon.WebPartPage.Workflow");
			((Ribbon)(object)current).TrimById("Ribbon.WebPartInsert.Text");
			((Ribbon)(object)current).TrimById("Ribbon.WebPartInsert.Media");
			if (!(((Control)(object)this).Page is MySitePublicWebPartPage))
			{
				((Ribbon)(object)current).CommandUIVisible = true;
				((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
				((Ribbon)(object)current).TrimById("Ribbon.WebPartPage.Actions.MakeHomePage");
			}
		}
	}

	private bool IsMyDocViewPage()
	{
		bool result = false;
		string text = ((Control)(object)this).Page.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			result = text.IndexOf("MyDocViewPage", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return result;
	}

	private bool ShouldRegisterProfileHeaderScriptCheck()
	{
		bool result = false;
		if (Profile != null && !Profile.IsSelf && (Profile.IsPlaceHolder || (!MySiteUserControlHelpers.IsPersonPage(Profile, SPAlternateUrl.ContextUri, "Person.aspx") && !MySiteUserControlHelpers.IsPersonPage(Profile, SPAlternateUrl.ContextUri, "PersonImmersive.aspx"))))
		{
			result = !SPRequestParameterUtility.TryGetValue<bool>(((Control)(object)this).Page.Request, "MaintainUserChrome");
		}
		return result;
	}

	internal static void RegisterProfileHeaderScript(UserProfile profile, Page page)
	{
		if (!SPPageContentManager.IsStartupScriptRegistered(page, page.GetType(), "ProfileHeader"))
		{
			ScriptLink.RegisterOnDemand(page, "portal.js", false);
			ScriptLink.RegisterOnDemand(page, "SP.UI.MySiteCommon.js", false);
			ScriptLink.RegisterOnDemand(page, "clienttemplates.js", false);
			string personaJSON = MySiteUserControlHelpers.GetPersonaJSON(profile, "User", ProfilePropertyImage.ProfileImageSize.Medium);
			string text = "\r\n                            var context = new ContextInfo();\r\n                            context.Templates = {};\r\n                            context.ListData = {};\r\n                            context.ListData['UserData'] = " + personaJSON + ";\r\n                            context.ListData['UserDispUrl'] = '" + (profile.IsPlaceHolder ? "" : WCUtil.EcmaText(UserProfileGlobal.GetMySitePortalUrl(profile, UserProfileGlobal.GetProfilePage(), layouts: false))) + "';\r\n                            context.ListData['UserDispParam'] = '" + WCUtil.EcmaText("AccountName") + "';";
			if (!profile.IsPlaceHolder)
			{
				text += "\r\n                            SP.SOD.executeFunc('portal.js', 'MySite_RenderProfileHeader', function () {\r\n                                MySite_RenderProfileHeader(context);});";
			}
			SPPageContentManager.RegisterStartupScript(page, page.GetType(), "ProfileHeader", text);
		}
	}

	private void MyDocViewPage_RegisterMySiteDocumentsTitleScript()
	{
		checked
		{
			if (!SPPageContentManager.IsStartupScriptRegistered((Page)(object)this, ((object)this).GetType(), "MySite_RenderMySiteDocumentsTitleRegistered"))
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,DocumentsWeHaveInCommon_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string text = ((PersonalSite != null) ? PersonalSite.MakeFullUrl("Documents/Forms/SharedWithMe.aspx?DocumentsWeHaveInCommon=true") : "#");
				string empty = string.Empty;
				string text2 = ((Profile != null) ? Profile.DisplayName : string.Empty);
				if (!string.IsNullOrEmpty(text2))
				{
					string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,MySiteDocumentsTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					empty = string.Format(CultureInfo.CurrentCulture, localizedString2, new object[1] { text2 });
				}
				else
				{
					empty = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_MyDocuments_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				string text3 = ((Profile != null) ? UserProfile.GetMySiteDocumentLibraryFullUrl(Profile, defaultView: false) : "#");
				bool flag = false;
				string text4 = "\r\n                            document['HideMybraryBranding'] = true;\r\n                            if (typeof(document.mySiteDocCtx) == 'undefined' || document.mySiteDocCtx == null)\r\n                            {\r\n                                document.mySiteDocCtx = new ContextInfo();\r\n                            }\r\n                            document.mySiteDocCtx.ctx = context;\r\n                            document.mySiteDocCtx.Templates = {};\r\n                            document.mySiteDocCtx.ListData = {};" + (flag ? "\r\n                            document.mySiteDocCtx.ListData['hideRefLink'] = 'true'" : string.Empty) + "\r\n                            document.mySiteDocCtx.ListData['commonDocTitle'] = '" + WCUtil.EcmaText(localizedString) + "';\r\n                            document.mySiteDocCtx.ListData['commonDocUrl'] = '" + WCUtil.EcmaText(text) + "';\r\n                            document.mySiteDocCtx.ListData['mySiteDocTitle'] = '" + WCUtil.EcmaText(empty) + "';\r\n                            document.mySiteDocCtx.ListData['mySiteDocUrl'] = '" + WCUtil.EcmaText(text3) + "';\r\n                            SP.SOD.executeFunc('portal.js', 'MySite_RenderMySiteDocumentsTitle', function () {\r\n                                MySite_RenderMySiteDocumentsTitle(document.mySiteDocCtx, context);});";
				SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "MySite_RenderMySiteDocumentsTitleRegistered", text4);
			}
		}
	}
}
