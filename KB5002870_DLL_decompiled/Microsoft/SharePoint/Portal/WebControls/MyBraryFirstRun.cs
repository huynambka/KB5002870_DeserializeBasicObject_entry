using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class MyBraryFirstRun : PersonalAdminPage
{
	protected Literal MyBraryFirstRun_WaitText;

	protected Literal MyBraryFirstRun_PageTitle;

	protected Literal MyBraryFirstRun_PageTitleInTitleArea;

	protected MySitePersonalSiteUpgradeOnNavigationWebPart MyBraryFirstRun_PersonalSiteCreationWebPart;

	private bool _isFirstVisit;

	private bool _personalSiteCreated;

	private bool _isUpaReadOnly;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		UserProfile ownerProfile = base.MyProfile;
		SPWeb web = SPContext.Current.Web;
		if (ownerProfile == null)
		{
			return;
		}
		_personalSiteCreated = ownerProfile.PersonalSiteInstantiationState == PersonalSiteInstantiationState.Created;
		MySiteFirstRunStatus mySiteFirstRunExperience = (MySiteFirstRunStatus)ownerProfile.MySiteFirstRunExperience;
		if (ShouldRedirect(ownerProfile, mySiteFirstRunExperience))
		{
			SPUtility.Redirect(MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(base.PersonalWeb), (SPRedirectFlags)0, HttpContext.Current);
		}
		else
		{
			if (mySiteFirstRunExperience.HasFlag(MySiteFirstRunStatus.TaskVideo))
			{
				return;
			}
			_isFirstVisit = true;
			Helpers.RunWithAllowUnsafeUpdates(web, delegate
			{
				ownerProfile.MySiteFirstRunExperience |= 4;
				try
				{
					ownerProfile.Commit();
				}
				catch (UpdateReadOnlyDatabaseException)
				{
					ULS.SendTraceTag(6571100u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Couldn't update UserProfile to mark them as having seen the First-Run Experience. UPA is read-only.");
					_isUpaReadOnly = true;
				}
			});
		}
	}

	private bool ShouldRedirect(UserProfile profile, MySiteFirstRunStatus status)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FirstRunStage");
		SPSite personalSite = profile.PersonalSite;
		try
		{
			return string.IsNullOrEmpty(value) && status.HasFlag(MySiteFirstRunStatus.TaskVideo) && personalSite != null;
		}
		finally
		{
			((IDisposable)personalSite)?.Dispose();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "sp.userprofiles.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.MySiteCommon.js", false);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPReliabilityMonitorBase.WriteStartTag(4585043u, "Mybrary First-Run Video Shown", null, default(Guid), (SPLogType)0);
		Literal myBraryFirstRun_PageTitle = MyBraryFirstRun_PageTitle;
		checked
		{
			string text = (MyBraryFirstRun_PageTitleInTitleArea.Text = HttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,MyBraryFirstRun_PageTitle", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
			myBraryFirstRun_PageTitle.Text = text;
			if (base.MyProfile == null || _isUpaReadOnly)
			{
				MyBraryFirstRun_WaitText.Text = HttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,MySiteSyncProv_NoDatabaseAvailableErrorText", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			}
			else if (!_personalSiteCreated)
			{
				MyBraryFirstRun_WaitText.Text = HttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,MySiteSyncProv_WaitText", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			}
			RegisterStartupScript();
			CssRegistration.Register("Themable/portal.css");
			SPReliabilityMonitorBase.WriteSuccessTag(4585045u, "Mybrary First-Run Video Shown", null, default(Guid), (SPLogType)0);
		}
	}

	private void RegisterStartupScript()
	{
		string editProfileUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current);
		string value = SPContext.Current.Site.Url + "/" + SPUtility.ContextLayoutsFolder + "/changephoto.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString());
		bool flag = false;
		if (SPContext.Current != null && !SPKillSwitch.IsActivated(new Guid("df2bff33-24c0-4a6f-b8a3-dcff4e97396e"), "1/10/2017", "Go to waiting page for OneDrive for Business FRE"))
		{
			string mySiteDocumentLibraryListDefaultViewUrl = MySiteDocumentLibraryUtil.MySiteDocumentLibraryListDefaultViewUrl;
			if (!string.IsNullOrEmpty(mySiteDocumentLibraryListDefaultViewUrl) && MySiteDocumentLibraryUtil.IsOneDriveNextUrl(mySiteDocumentLibraryListDefaultViewUrl))
			{
				flag = true;
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PersonalSiteCreated", _personalSiteCreated);
		dictionary.Add("PersonalSiteURL", _personalSiteCreated ? MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(base.PersonalWeb) : string.Empty);
		dictionary.Add("IsFirstVisit", _isFirstVisit);
		dictionary.Add("SyncProvisioningWaitTime", SiteSyncProvisioningManager.GetSiteSyncProvisioningWaitTime());
		dictionary.Add("EditProfileURL", editProfileUrl);
		dictionary.Add("ChangePhotoURL", value);
		checked
		{
			dictionary.Add("LongWaitText", SPUtility.GetLocalizedString("$Resources:spscore,MySiteSyncProv_LongWaitText", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			dictionary.Add("ErrorText", SPUtility.GetLocalizedString("$Resources:spscore,MySiteSyncProv_ErrorText", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			dictionary.Add("NoDatabaseAvailableErrorText", SPUtility.GetLocalizedString("$Resources:spscore,MySiteSyncProv_NoDatabaseAvailableErrorText", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			dictionary.Add("ShouldRedirectToOneDriveNext", flag);
			ScriptLink.RegisterScriptAfterUI((Page)(object)this, "ProfileBrowserScriptRes.resx", false);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = javaScriptSerializer.Serialize(dictionary);
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "SP.UI.MySiteCommon.OneDriveFirstRunManager", "EnsureScriptFunc('SP.UI.MySiteCommon.js', 'SP.UI.MySiteCommon.OneDriveFirstRunManager', function()\r\n                {\r\n                    SP.UI.MySiteCommon.OneDriveFirstRunManager.get_current().init(" + text + ");\r\n                });");
		}
	}
}
