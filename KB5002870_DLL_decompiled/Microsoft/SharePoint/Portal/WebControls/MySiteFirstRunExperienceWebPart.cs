using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MySiteFirstRunExperienceWebPart : WebPartLoc
{
	internal enum FirstRunNotificationType
	{
		NoCNHosted,
		CNHostedNoSocial,
		IncludeCNHosted
	}

	private const int currentVersion = 16;

	internal static string firstRunKey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + 16.ToString(CultureInfo.InvariantCulture) + ".0\\NoFirstRun";

	internal static FirstRunNotificationType FirstRunNotificationText = FirstRunNotificationType.NoCNHosted;

	private static bool IsCNHosted
	{
		get
		{
			if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && ((SPPersistedObject)SPFarm.Local).Properties.ContainsKey("IsCNHosted"))
			{
				bool? flag = ((SPPersistedObject)SPFarm.Local).Properties["IsCNHosted"] as bool?;
				if (flag.HasValue)
				{
					return flag.Value;
				}
			}
			return false;
		}
	}

	public override void CreateWebPartMenu()
	{
		MySiteHostUtility.PreventWebPartMenuDeletion(((WebPart)this).WebPartMenu);
	}

	internal static bool SetO15FirstRunFlag(UserProfile userProfile, int curVersion)
	{
		bool result = true;
		try
		{
			SPContext.Current.Web.AllowUnsafeUpdates = true;
			userProfile.O15FirstRunExperience = curVersion;
			userProfile.Commit();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2421706u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, "Failed to set First Run Flag with message" + ex.Message + " and callstack " + ex.StackTrace);
			result = false;
		}
		finally
		{
			SPContext.Current.Web.AllowUnsafeUpdates = false;
		}
		return result;
	}

	[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\NoFirstRun")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected O, but got Unknown
		if (SPContext.Current == null || SPContext.Current.IsDesignTime || SPContext.Current.Web == null)
		{
			return;
		}
		UserProfile userProfile = null;
		try
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile(bCreateIfNotExist: false);
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Exception while retrieving user profile using MySiteFirstRunExperienceWebPart::RenderWebPart()");
			stringBuilder.Append("Message: ");
			stringBuilder.AppendLine(ex.Message);
			stringBuilder.Append("Stack Trace: ");
			stringBuilder.AppendLine(ex.StackTrace);
			ULS.SendTraceTag(2404821u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, stringBuilder.ToString());
		}
		if (userProfile == null || userProfile.O15FirstRunExperience >= 16)
		{
			return;
		}
		if (!(((Control)(object)this).Page is IPersonalPage personalPage))
		{
			ULS.SendTraceTag(2421707u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, "Not personal Page for first run dialog", userProfile.DisplayName);
			return;
		}
		bool flag = userProfile.O15FirstRunExperience == 14 && !string.IsNullOrEmpty(personalPage.PersonalSiteUrl);
		if (flag)
		{
			SPSite personalSite = personalPage.PersonalSite;
			if (personalSite == null || personalSite.CompatibilityLevel < 15)
			{
				ULS.SendTraceTag(2421708u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "My personal site has not been upgraded to V15 for {0}", userProfile.DisplayName);
				return;
			}
		}
		else if (!SocialUtility.CanUseSocialFeatures(SPContext.Current) || (userProfile.FeedPrivacyActivity.HasFlag(ActivitiesPrivacyOptions.All) && userProfile.IsPeopleListPublic))
		{
			if (!IsCNHosted)
			{
				SetO15FirstRunFlag(userProfile, 16);
				return;
			}
			FirstRunNotificationText = FirstRunNotificationType.CNHostedNoSocial;
		}
		else if (IsCNHosted)
		{
			FirstRunNotificationText = FirstRunNotificationType.IncludeCNHosted;
		}
		UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
		if (pageProfile != null && !pageProfile.IsSelf)
		{
			return;
		}
		ULS.SendTraceTag(2404822u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Set FirstRun Experience Flag to be {0} for user {1}", 16, userProfile.DisplayName);
		string text = string.Empty;
		string mySiteHostUrl = userProfile.UserProfileManager.MySiteHostUrl;
		if (!string.IsNullOrEmpty(mySiteHostUrl))
		{
			SPSite val = new SPSite(mySiteHostUrl);
			try
			{
				text = val.RootWeb.AllProperties["urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-O15FirstRunExperience"] as string;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (string.Compare(text, "OFF", StringComparison.OrdinalIgnoreCase) == 0 || !SPSocialSwitch.IsEnabled)
		{
			ULS.SendTraceTag(2404823u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Launch first run experience turned off by admin by checking mysitehostweb.Properties");
			SetO15FirstRunFlag(userProfile, 16);
			return;
		}
		bool flag2 = false;
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(firstRunKey);
				if (registryKey != null)
				{
					flag2 = true;
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(2404824u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, "Launch first run experience error when reading regkey");
			SetO15FirstRunFlag(userProfile, 16);
			return;
		}
		if (flag2)
		{
			ULS.SendTraceTag(2404825u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Launch first run experience turned off by regkey");
		}
		if (!SetO15FirstRunFlag(userProfile, 16) || flag2)
		{
			return;
		}
		if (!IsCNHosted)
		{
			FirstRunNotificationText = FirstRunNotificationType.NoCNHosted;
		}
		else
		{
			SPUserEngagement.WriteLog("FirstGallatinNotificationON", (Dictionary<string, object>)null);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPContext.Current.Web.Url + '/' + SPUtility.ContextLayoutsFolder + "/InitialSetup.aspx";
			if (flag)
			{
				text += "?HasMySite=1";
			}
		}
		string text2 = string.Format(CultureInfo.CurrentCulture, "SP.SOD.loadMultiple(['SP.UI.Dialog.js', 'core.js'], function() {{SP.UI.ModalDialog.showPlatformFirstRunDialog('{0}', RefreshOnDialogClose);}});", new object[1] { text });
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__LaunchFirtRunExperienceScript__", text2);
		ULS.SendTraceTag(2404826u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "register JavaScript to launch first run experience dialog for mysite {0}", mySiteHostUrl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
