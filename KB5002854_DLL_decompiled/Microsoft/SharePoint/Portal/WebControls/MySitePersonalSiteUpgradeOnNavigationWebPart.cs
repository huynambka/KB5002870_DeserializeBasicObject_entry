using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.SiteHealth;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MySitePersonalSiteUpgradeOnNavigationWebPart : WebPartLoc, IDesignTimeHtmlProvider
{
	internal struct CreatePersonalSiteCallBackParam
	{
		internal UserProfile UserProfile;

		internal Guid WorkItemType;

		internal SPWorkItemCollection WorkItemCollection;

		internal Guid WorkItemId;
	}

	private enum RoleType
	{
		None,
		Educator,
		Student,
		Visitor,
		Owner,
		Member
	}

	private const int NotEnoughQuotaErrorCode = -2147023080;

	private static HashSet<int> globalInstalledLCIDs = null;

	private static object s_Lock = new object();

	private Guid EnqueuedWorkItemType { get; set; }

	public bool RedirectToErrorPage { get; set; }

	private static HashSet<int> GlobalInstalledLCIDs
	{
		get
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			if (globalInstalledLCIDs == null)
			{
				lock (s_Lock)
				{
					if (globalInstalledLCIDs == null)
					{
						globalInstalledLCIDs = new HashSet<int>();
						SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
						foreach (SPLanguage item in (SPBaseCollection)globalInstalledLanguages)
						{
							SPLanguage val = item;
							globalInstalledLCIDs.Add(val.LCID);
						}
					}
				}
			}
			return globalInstalledLCIDs;
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			WebPartTitleTranslator.TranslateTitle((WebPart)(object)this);
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Invalid comparison between Unknown and I4
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = false;
		UserProfile userProfile = null;
		try
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile(bCreateIfNotExist: false);
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Exception while retrieving user profile using MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart()");
			stringBuilder.Append("Message: ");
			stringBuilder.AppendLine(ex.Message);
			stringBuilder.Append("Stack Trace: ");
			stringBuilder.AppendLine(ex.StackTrace);
			ULS.SendTraceTag(1421978u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, stringBuilder.ToString());
		}
		if (userProfile != null)
		{
			UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.Current, IgnoreUserPrivacy: false, backwardCompatible: false);
			UserProfileApplicationProxy userProfileApplicationProxy = userProfileManager.UserProfileApplicationProxy;
			bool flag3 = (userProfile.PersonalSiteCapabilities & PersonalSiteCapabilities.Guest) == PersonalSiteCapabilities.Guest;
			bool flag4 = SPContext.Current != null && SPContext.Current.Site.WebApplication.IsUserLicensedForEntity("CloudStorage");
			bool flag5 = IsEDUUser(userProfile);
			bool flag6 = !userProfileApplicationProxy.CheckUserAccess(SPServiceContext.GetContext(HttpContext.Current), UserProfileApplicationUserRights.CreatePersonalSite);
			if (!flag4 && !flag6 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "CheckLicenseInAD") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBLicenseCheckInFD) && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				SPMonitoredScope val = new SPMonitoredScope("MySitePersonalSiteUpgradeOnNavigationWebPart.RenderWebPart:ODBLicenseCheckInFD");
				try
				{
					flag4 = SPContext.Current.Web.CurrentUser.IsLicensedForEntity("CloudStorage", true);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if ((flag3 && !flag4) || flag5 || flag6)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				string value = string.Format(CultureInfo.InvariantCulture, "Skipping auto-upgrade/instantiation from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because this user is a {0} user. ", new object[1] { flag5 ? "EDU" : (flag3 ? "Guest" : "Profile Only") });
				stringBuilder2.AppendLine(value);
				stringBuilder2.Append("[SPWeb Url= ");
				stringBuilder2.Append(userProfile.PersonalUrl);
				stringBuilder2.AppendLine("]");
				ULS.SendTraceTag(2155150u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, stringBuilder2.ToString());
				if (flag6 || flag3)
				{
					string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
					string absolutePath2 = userProfile.PublicUrl.AbsolutePath;
					if (!string.Equals(absolutePath2, absolutePath, StringComparison.OrdinalIgnoreCase))
					{
						SPUtility.Redirect(userProfile.PublicUrl.ToString(), (SPRedirectFlags)0, HttpContext.Current);
					}
				}
				return;
			}
			if (!(((Control)(object)this).Page is IPersonalPage { Profile: var profile } personalPage))
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.AppendLine("Skipping auto-upgrade/instantiation from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because IPersonalPage could not be accessed to retrieve the personal site. ");
				stringBuilder3.Append("[SPWeb Url= ");
				stringBuilder3.Append(userProfile.PersonalUrl);
				stringBuilder3.AppendLine("]");
				ULS.SendTraceTag(2155151u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, stringBuilder3.ToString());
				return;
			}
			if (profile != null && !profile.IsProfileOwner(userProfile))
			{
				StringBuilder stringBuilder4 = new StringBuilder();
				stringBuilder4.AppendLine("Skipping auto-upgrade from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because the current user is not the owner of the personal site. ");
				stringBuilder4.Append("[Logged in user account name = ");
				stringBuilder4.Append(userProfile.AccountName);
				stringBuilder4.AppendLine("]");
				stringBuilder4.Append("[*Page* user account name = ");
				stringBuilder4.Append(profile.AccountName);
				stringBuilder4.AppendLine("]");
				ULS.SendTraceTag(3454099u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder4.ToString());
				return;
			}
			SPSite personalSite = personalPage.PersonalSite;
			Uri personalUrl = userProfile.PersonalUrl;
			if (personalSite != null)
			{
				flag = true;
			}
			if (!string.IsNullOrEmpty(personalUrl.ToString()))
			{
				flag2 = true;
			}
			if (flag)
			{
				try
				{
					if (personalSite.CompatibilityLevel >= 15)
					{
						StringBuilder stringBuilder5 = new StringBuilder();
						stringBuilder5.AppendLine("Skipping auto-upgrade from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because this is not a v2v upgrade (the site is already at CompatibilityLevel15). ");
						stringBuilder5.Append("[SPWeb Url= ");
						stringBuilder5.Append(personalUrl);
						stringBuilder5.AppendLine("]");
						ULS.SendTraceTag(1713413u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder5.ToString());
						return;
					}
					Guid guid = new Guid("F661430E-C155-438e-A7C6-C68648F1B119");
					SPFeature val2 = personalSite.Features[guid];
					if (val2 != null && (int)((SPPersistedObject)val2.Definition).Status == 5)
					{
						StringBuilder stringBuilder6 = new StringBuilder();
						stringBuilder6.AppendLine("Skipping auto-upgrade from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because the personal site is already in the process of being upgraded. ");
						stringBuilder6.Append("[SPWeb Url= ");
						stringBuilder6.Append(personalUrl);
						stringBuilder6.AppendLine("]");
						ULS.SendTraceTag(1881054u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder6.ToString());
						return;
					}
					if (personalSite.ReadOnly || personalSite.WriteLocked)
					{
						StringBuilder stringBuilder7 = new StringBuilder();
						stringBuilder7.AppendLine("Skipping auto-upgrade from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because the personal site is in read-only mode. ");
						stringBuilder7.Append("[SPWeb Url= ");
						stringBuilder7.Append(personalUrl);
						stringBuilder7.AppendLine("]");
						ULS.SendTraceTag(1881055u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder7.ToString());
						return;
					}
					string mySiteHostUrl = userProfile.UserProfileManager.MySiteHostUrl;
					if (!string.IsNullOrEmpty(mySiteHostUrl))
					{
						SPSite val3 = new SPSite(mySiteHostUrl);
						try
						{
							if (val3.HasEvalSite() && val3.EvalSiteId.Equals(SPContext.Current.Site.ID))
							{
								StringBuilder stringBuilder8 = new StringBuilder();
								stringBuilder8.AppendLine("Skipping auto-upgrade from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because the host is an evaluation site. ");
								stringBuilder8.Append("[SPWeb Url= ");
								stringBuilder8.Append(personalUrl);
								stringBuilder8.AppendLine("]");
								stringBuilder8.Append("[MySiteHost Url= ");
								stringBuilder8.Append(mySiteHostUrl);
								stringBuilder8.AppendLine("]");
								ULS.SendTraceTag(1881056u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder8.ToString());
								return;
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					if (((Control)(object)this).DesignMode)
					{
						StringBuilder stringBuilder9 = new StringBuilder();
						stringBuilder9.AppendLine("Skipping auto-upgrade from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because the web part or the host is in design mode. ");
						stringBuilder9.Append("[SPWeb Url= ");
						stringBuilder9.Append(personalUrl);
						stringBuilder9.AppendLine("]");
						ULS.SendTraceTag(1881057u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder9.ToString());
						return;
					}
					SPWeb rootWeb = personalSite.RootWeb;
					try
					{
						int num = 1;
						uint upgradeReminderDelay = personalSite.WebApplication.UpgradeReminderDelay;
						try
						{
							SPTimeZone timeZone = rootWeb.RegionalSettings.TimeZone;
							DateTime upgradeReminderDate = personalSite.UpgradeReminderDate;
							num = DateTime.Compare(timeZone.UTCToLocalTime(DateTime.UtcNow).Date, upgradeReminderDate.Date);
						}
						catch (Exception ex2)
						{
							StringBuilder stringBuilder10 = new StringBuilder();
							stringBuilder10.AppendLine(string.Concat("Could not retrieve upgrade information for the personal site to determine last upgrade attempt. Triggering upgrade now. [SPWeb Url=", personalUrl, "]"));
							stringBuilder10.Append("Message: ");
							stringBuilder10.AppendLine(ex2.Message);
							stringBuilder10.Append("Stack Trace: ");
							stringBuilder10.AppendLine(ex2.StackTrace);
							ULS.SendTraceTag(1454748u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder10.ToString());
						}
						if (num < 0)
						{
							StringBuilder stringBuilder11 = new StringBuilder();
							stringBuilder11.Append("Skipping adding site to upgrade queue from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because the allotted time of ");
							stringBuilder11.Append(upgradeReminderDelay);
							stringBuilder11.AppendLine(" days to retry auto-upgrade has not elapsed. ");
							stringBuilder11.Append("[SPWeb Url= ");
							stringBuilder11.Append(personalUrl);
							stringBuilder11.AppendLine("]");
							ULS.SendTraceTag(1421987u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder11.ToString());
							return;
						}
						bool allowSelfServiceUpgrade = personalSite.AllowSelfServiceUpgrade;
						bool canUpgrade = personalSite.CanUpgrade;
						bool flag7 = personalSite.NeedsUpgradeByType(true, false);
						bool flag8 = MissingLanguagePack(checked((int)rootWeb.Language));
						if (!allowSelfServiceUpgrade || !canUpgrade || !flag7 || flag8)
						{
							StringBuilder stringBuilder12 = new StringBuilder();
							stringBuilder12.AppendLine("Skipping adding site to upgrade queue from MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() because one or more of the upgrade candidate criteria has not been met. [SPWeb Url=" + personalUrl.ToString() + "]");
							stringBuilder12.Append("SPSite.allowSelfServiceUpgrade == ");
							stringBuilder12.AppendLine(allowSelfServiceUpgrade.ToString());
							stringBuilder12.Append("SPSite.CanUpgrade == ");
							stringBuilder12.AppendLine(canUpgrade.ToString());
							stringBuilder12.Append("SPSite.NeedsUpgradeByType(true, false) == ");
							stringBuilder12.AppendLine(flag7.ToString());
							stringBuilder12.Append("missingLanguagePack == ");
							stringBuilder12.AppendLine(flag8.ToString());
							ULS.SendTraceTag(1421986u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder12.ToString());
							return;
						}
						UpgradePersonalSiteWithHealthCheck(personalSite, userProfile);
						MySiteFirstRunExperienceWebPart.SetO15FirstRunFlag(userProfile, 14);
					}
					finally
					{
						((IDisposable)rootWeb)?.Dispose();
					}
				}
				catch (Exception ex3)
				{
					StringBuilder stringBuilder13 = new StringBuilder();
					stringBuilder13.AppendLine("Exception while performing upgrade on site using MySitePersonalSiteUpgradeOnNavigationWebPart::RenderWebPart() [SPWeb Url=" + personalUrl.ToString() + "]");
					stringBuilder13.Append("Message: ");
					stringBuilder13.AppendLine(ex3.Message);
					stringBuilder13.Append("Stack Trace: ");
					stringBuilder13.AppendLine(ex3.StackTrace);
					ULS.SendTraceTag(1421979u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder13.ToString());
					personalSite.ExtendUpgradeReminderDate();
				}
			}
			else if (flag2)
			{
				try
				{
					CreatePersonalSite(userProfile, personalUrl);
					writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
					writer.AddAttribute(HtmlTextWriterAttribute.Value, EnqueuedWorkItemType.ToString());
					writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
					writer.AddAttribute(HtmlTextWriterAttribute.Id, "MySitePersonalSiteUpgrade_EnqueuedWorkItemType");
					writer.RenderBeginTag(HtmlTextWriterTag.Input);
					writer.RenderEndTag();
				}
				catch (Exception ex4)
				{
					StringBuilder stringBuilder14 = new StringBuilder();
					stringBuilder14.AppendLine("Exception while creating personal site using MySitePersonalSiteUpgradeOnNavigationWebPart::CreatePersonalSite() [SPWeb Url=" + personalUrl.ToString() + "]");
					stringBuilder14.Append("Message: ");
					stringBuilder14.AppendLine(ex4.Message);
					stringBuilder14.Append("Stack Trace: ");
					stringBuilder14.AppendLine(ex4.StackTrace);
					ULS.SendTraceTag(1421980u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, stringBuilder14.ToString());
					SPException ex5 = (SPException)(object)((ex4 is SPException) ? ex4 : null);
					if (ex5 != null && ex5.ErrorCode == -2147023080)
					{
						ULS.SendTraceTag(6066592u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, "MySitePersonalSiteUpgradeOnNavigationWebPart::CreatePersonalSite(). Exception while creating personal site: Not enough quota. [SPWeb Url=[{0}]]", personalUrl.ToString());
						if (RedirectToErrorPage)
						{
							throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,MySiteSyncProv_ErrorText", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
						}
					}
				}
			}
		}
		base.RenderWebPart(writer);
	}

	public override void CreateWebPartMenu()
	{
		MySiteHostUtility.PreventWebPartMenuDeletion(((WebPart)this).WebPartMenu);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private bool MissingLanguagePack(int LCID)
	{
		if (!GlobalInstalledLCIDs.Contains(LCID))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void UpgradePersonalSiteWithHealthCheck(SPSite spSite, UserProfile userProfile)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite", "SPSite argument cannot be null.");
		}
		bool passedAll = true;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			SPWeb rootWeb = spSite.RootWeb;
			HttpContext current = HttpContext.Current;
			try
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current = null;
				}
				rootWeb.AllowUnsafeUpdates = true;
				rootWeb.Update();
				try
				{
					passedAll = PerformPersonalSiteHealthCheck(spSite);
				}
				catch (Exception ex)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Exception while performing health check on site prior to upgrading using MySitePersonalSiteUpgradeOnNavigationWebPart::PerformPersonalSiteHealthCheck() [SPWeb Url=" + spSite.RootWeb.Url + "]");
					stringBuilder.Append("Message: ");
					stringBuilder.AppendLine(ex.Message);
					stringBuilder.Append("Stack Trace: ");
					stringBuilder.AppendLine(ex.StackTrace);
					ULS.SendTraceTag(1421981u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder.ToString());
					throw;
				}
				if (passedAll)
				{
					try
					{
						UpgradePersonalSite(spSite, userProfile);
						return;
					}
					catch (Exception ex2)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.AppendLine("Error upgrading site using MySitePersonalSiteUpgradeOnNavigationWebPart::UpgradePersonalSite() [SPWeb Url=" + spSite.RootWeb.Url + "]");
						stringBuilder2.Append("Message: ");
						stringBuilder2.AppendLine(ex2.Message);
						stringBuilder2.Append("Stack Trace: ");
						stringBuilder2.AppendLine(ex2.StackTrace);
						ULS.SendTraceTag(1421982u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder2.ToString());
						throw;
					}
				}
				spSite.ExtendUpgradeReminderDate();
			}
			catch (Exception ex3)
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.AppendLine("Error adding site to upgrade queue from MySitePersonalSiteUpgradeOnNavigationWebPart::UpgradePersonalSiteWithHealthCheck() [SPWeb Url=" + rootWeb.Url + "]");
				stringBuilder3.Append("Message: ");
				stringBuilder3.AppendLine(ex3.Message);
				stringBuilder3.Append("Stack Trace: ");
				stringBuilder3.AppendLine(ex3.StackTrace);
				ULS.SendTraceTag(1713414u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder3.ToString());
				throw;
			}
			finally
			{
				HttpContext.Current = current;
				rootWeb.AllowUnsafeUpdates = false;
				rootWeb.Update();
			}
		});
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal bool PerformPersonalSiteHealthCheck(SPSite spSite)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite", "SPSite argument cannot be null.");
		}
		int num = 0;
		int num2 = 0;
		string url = spSite.RootWeb.Url;
		try
		{
			SPSiteHealthChecker val = new SPSiteHealthChecker(spSite);
			List<SPSiteHealthRule> rules = val.Rules;
			foreach (SPSiteHealthRule item in rules)
			{
				SPSiteHealthResult val2 = item.Test();
				if ((int)val2.Status != 0)
				{
					if ((int)val2.Status == 2)
					{
						num = checked(num + 1);
					}
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Health check failed for rule ");
					stringBuilder.Append(((object)item).ToString());
					stringBuilder.Append("for site ");
					stringBuilder.Append(url);
					stringBuilder.Append(". ");
					if (item.IsRepairable)
					{
						stringBuilder.Append("This health rule failure IS repairable by the user. ");
					}
					else
					{
						stringBuilder.Append("This health rule failure IS NOT repairable by the user. ");
					}
					ULS.SendTraceTag(1421984u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder.ToString());
				}
				num2 = checked(num2 + 1);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("Processed ");
			stringBuilder2.Append(num2);
			stringBuilder2.Append(" for site ");
			stringBuilder2.Append(url);
			stringBuilder2.Append(" of which ");
			stringBuilder2.Append(checked(num2 - num));
			stringBuilder2.Append(" rules passed and ");
			stringBuilder2.Append(num);
			stringBuilder2.Append(" rules failed.");
			ULS.SendTraceTag(1421985u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder2.ToString());
			return 0 == num;
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.AppendLine("Exception running site health checks from MySitePersonalSiteUpgradeOnNavigationWebPart::PerformPersonalSiteHealthCheck() [SPWeb Url=" + url + "]");
			stringBuilder3.Append("Message: ");
			stringBuilder3.AppendLine(ex.Message);
			stringBuilder3.Append("Stack Trace: ");
			stringBuilder3.AppendLine(ex.StackTrace);
			ULS.SendTraceTag(1422017u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder3.ToString());
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void UpgradePersonalSite(SPSite spSite, UserProfile userProfile)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite", "SPSite argument cannot be null.");
		}
		if (userProfile == null)
		{
			throw new ArgumentNullException("userProfile", "UserProfile argument cannot be null.");
		}
		SPSite val = new SPSite(spSite.ID);
		try
		{
			try
			{
				val.RunUpgradeSiteSession(true, true, false);
			}
			catch (Exception ex)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Exception adding personal site to upgrade queue with SPSite::RunUpgradeSiteSession from MySitePersonalSiteUpgradeOnNavigationWebPart::UpgradePersonalSite() [SPSite Url=" + val.Url + "]");
				stringBuilder.Append("Message: ");
				stringBuilder.AppendLine(ex.Message);
				stringBuilder.Append("Stack Trace: ");
				stringBuilder.AppendLine(ex.StackTrace);
				ULS.SendTraceTag(1966683u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder.ToString());
				throw;
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("Successfully added site to upgrade queue using SPSite.RunUpgradeSiteSession() in UpgradePersonalSite()");
			stringBuilder2.Append("[SPSite Url=");
			stringBuilder2.Append(val.Url);
			stringBuilder2.Append("]");
			ULS.SendTraceTag(1422016u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder2.ToString());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void CreatePersonalSiteSyncFromWorkItemCallBack(object state)
	{
		CreatePersonalSiteCallBackParam createPersonalSiteCallBackParam = (CreatePersonalSiteCallBackParam)state;
		ULS.SendTraceTag(17848479u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "CreatePersonalSiteSyncFromWorkItemCallBack: calling UserProfile to create site for workItemType: " + createPersonalSiteCallBackParam.WorkItemType.ToString() + " with workItemId: " + createPersonalSiteCallBackParam.WorkItemId.ToString() + " for User: " + createPersonalSiteCallBackParam.UserProfile.AccountName);
		try
		{
			int num = -1;
			num = ((!(createPersonalSiteCallBackParam.WorkItemId != Guid.Empty) || createPersonalSiteCallBackParam.WorkItemCollection == null || ((SPBaseCollection)createPersonalSiteCallBackParam.WorkItemCollection).Count <= 0 || createPersonalSiteCallBackParam.WorkItemCollection[0] == null) ? createPersonalSiteCallBackParam.UserProfile.CreatePersonalSiteFromWorkItem(createPersonalSiteCallBackParam.WorkItemType) : createPersonalSiteCallBackParam.UserProfile.CreatePersonalSiteFromWorkItemCollection(createPersonalSiteCallBackParam.WorkItemCollection));
			ULS.SendTraceTag(17848480u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "CreatePersonalSiteSyncFromWorkItemCallBack: returned from UserProfile to create site for workItemType: " + createPersonalSiteCallBackParam.WorkItemType.ToString() + " with workItemId: " + createPersonalSiteCallBackParam.WorkItemId.ToString() + " for User: " + createPersonalSiteCallBackParam.UserProfile.AccountName + ", result = " + num);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17848481u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, "CreatePersonalSiteSyncFromWorkItemCallBack: exception from UserProfile to create site for workItemType: " + createPersonalSiteCallBackParam.WorkItemType.ToString() + " with workItemId: " + createPersonalSiteCallBackParam.WorkItemId.ToString() + " for User: " + createPersonalSiteCallBackParam.UserProfile.AccountName + ", Exception = " + ex.ToString());
		}
	}

	internal static void EnqueueAndUseODBThreadPoolPreprocessingIfEnabled(UserProfile userProfile)
	{
		EnqueueAndUseODBThreadPoolPreprocessingIfEnabled(userProfile, out var _, out var _);
	}

	internal static void EnqueueAndUseODBThreadPoolPreprocessingIfEnabled(UserProfile userProfile, out Guid workItemType, out Guid workItemId)
	{
		workItemType = Guid.Empty;
		workItemId = Guid.Empty;
		try
		{
			CreatePersonalSiteCallBackParam createPersonalSiteCallBackParam = new CreatePersonalSiteCallBackParam
			{
				UserProfile = userProfile,
				WorkItemType = Guid.Empty,
				WorkItemCollection = null,
				WorkItemId = Guid.Empty
			};
			bool flag = BaseSiteProvisioningManager.CheckCombineSiteProvWorkItemEnQDeQ();
			ULS.SendTraceTag(17848482u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "Enqueuing ODB Site Creation workItem in the ThreadPool: CombineEnQDeQ = " + flag + " for User = " + userProfile.AccountName);
			if (flag)
			{
				userProfile.CreatePersonalSiteWorkItem(out createPersonalSiteCallBackParam.WorkItemCollection);
				if (createPersonalSiteCallBackParam.WorkItemCollection != null && ((SPBaseCollection)createPersonalSiteCallBackParam.WorkItemCollection).Count > 0 && createPersonalSiteCallBackParam.WorkItemCollection[0] != null)
				{
					createPersonalSiteCallBackParam.WorkItemId = createPersonalSiteCallBackParam.WorkItemCollection[0].Id;
					createPersonalSiteCallBackParam.WorkItemType = createPersonalSiteCallBackParam.WorkItemCollection[0].Type;
					workItemId = createPersonalSiteCallBackParam.WorkItemId;
					ThreadPool.QueueUserWorkItem(CreatePersonalSiteSyncFromWorkItemCallBack, createPersonalSiteCallBackParam);
				}
				else
				{
					ULS.SendTraceTag(18669858u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "Not Enqueuing ODB Site Creation in the ThreadPool since a workItem already exists: " + workItemId.ToString() + " for User = " + userProfile.AccountName);
				}
			}
			else
			{
				userProfile.CreatePersonalSiteEnque(out workItemType);
				createPersonalSiteCallBackParam.WorkItemType = workItemType;
				ThreadPool.QueueUserWorkItem(CreatePersonalSiteSyncFromWorkItemCallBack, createPersonalSiteCallBackParam);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18401436u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Unexpected, "Error: Could not enqueue ODB Site Creation workItem in the ThreadPool: EXception = " + ex.ToString() + " for User = " + userProfile.AccountName);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void CreatePersonalSite(UserProfile userProfile, Uri personalSiteUrl)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (userProfile == null)
		{
			throw new ArgumentNullException("userProfile", "UserProfile argument cannot be null.");
		}
		if (personalSiteUrl == null)
		{
			throw new ArgumentNullException("personalSiteUrl", "Uri argument cannot be null.");
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_000e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Expected O, but got Unknown
					UserProfileManager userProfileManager = new UserProfileManager();
					UserProfileApplicationProxy userProfileApplicationProxy = userProfileManager.UserProfileApplicationProxy;
					string mySitePortalUrl = userProfileApplicationProxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, userProfileManager.PartitionID);
					SPSite val2 = new SPSite(PersonalSpaceGlobal.EnsureNoTrailingSlash(mySitePortalUrl));
					try
					{
						bool flag = false;
						bool flag2 = false;
						string empty = string.Empty;
						val2.GetSelfServiceSiteCreationSettings(ref flag, ref flag2, ref empty);
						bool canCreatePersonalSite = userProfile.CanCreatePersonalSite;
						bool flag3 = false;
						if (!flag || !canCreatePersonalSite || flag3)
						{
							StringBuilder stringBuilder2 = new StringBuilder();
							stringBuilder2.AppendLine(string.Concat("Skipping creation of personal site from MySitePersonalSiteUpgradeOnNavigationWebPart::CreatePersonalSite() because one or more of the creation criteria has not been met. [SPWeb Url=", personalSiteUrl, "]"));
							stringBuilder2.Append(personalSiteUrl.ToString());
							stringBuilder2.Append("]");
							stringBuilder2.Append("Self-Service Site Creation == ");
							stringBuilder2.AppendLine(flag.ToString());
							stringBuilder2.Append("Can Create Personal Site == ");
							stringBuilder2.AppendLine(canCreatePersonalSite.ToString());
							userProfile.AppendCanCreatePersonalSiteDiagnosticInformation(stringBuilder2);
							stringBuilder2.Append("Site or Page or Web Part is in design mode == ");
							stringBuilder2.AppendLine(flag3.ToString());
							ULS.SendTraceTag(1422018u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, stringBuilder2.ToString());
							string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
							string absolutePath2 = userProfile.PublicUrl.AbsolutePath;
							if (!string.Equals(absolutePath2, absolutePath, StringComparison.OrdinalIgnoreCase))
							{
								SPUtility.Redirect(userProfile.PublicUrl.ToString(), (SPRedirectFlags)0, HttpContext.Current);
							}
							return;
						}
						try
						{
							EnqueueAndUseODBThreadPoolPreprocessingIfEnabled(userProfile, out var workItemType, out var _);
							EnqueuedWorkItemType = workItemType;
						}
						catch (Exception ex2)
						{
							StringBuilder stringBuilder3 = new StringBuilder();
							stringBuilder3.AppendLine(string.Concat("Exception during queuing of personal site from MySitePersonalSiteUpgradeOnNavigationWebPart::CreatePersonalSite(). [SPWeb Url=", personalSiteUrl, "]"));
							stringBuilder3.Append("Message: ");
							stringBuilder3.AppendLine(ex2.Message);
							stringBuilder3.Append("Stack Trace: ");
							stringBuilder3.AppendLine(ex2.StackTrace);
							ULS.SendTraceTag(1966684u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Unexpected, stringBuilder3.ToString());
							throw;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Concat("Exception during creation of personal site from MySitePersonalSiteUpgradeOnNavigationWebPart::CreatePersonalSite(). [SPWeb Url=", personalSiteUrl, "]"));
			stringBuilder.Append("Message: ");
			stringBuilder.AppendLine(ex.Message);
			stringBuilder.Append("Stack Trace: ");
			stringBuilder.AppendLine(ex.StackTrace);
			ULS.SendTraceTag(1966685u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.High, stringBuilder.ToString());
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	private static bool IsEDUUser(UserProfile userProfile)
	{
		RoleType eduUserRoleFromProfile = GetEduUserRoleFromProfile(userProfile);
		if (eduUserRoleFromProfile == RoleType.Educator || eduUserRoleFromProfile == RoleType.Student)
		{
			return true;
		}
		return false;
	}

	private static RoleType GetEduUserRoleFromProfile(UserProfile userProfile)
	{
		if (userProfile == null)
		{
			throw new ArgumentNullException("userProfile", "UserProfile argument cannot be null.");
		}
		try
		{
			UserProfileValueCollection userProfileValueCollection = userProfile["EduUserRole"];
			return (userProfileValueCollection != null && userProfileValueCollection.Value != null) ? ((RoleType)userProfileValueCollection.Value) : RoleType.None;
		}
		catch (PropertyNotDefinedException)
		{
			ULS.SendTraceTag(2155152u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, string.Concat("User profile property 'EduUserRole' not found from from MySitePersonalSiteUpgradeOnNavigationWebPart::GetUserRoleFromProfile(). This should indicate that the current user is not an edudation user. [SPWeb Url=", userProfile.PersonalUrl, "]"));
		}
		catch (Exception ex2)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Concat("Error getting EduUserRole from MySitePersonalSiteUpgradeOnNavigationWebPart::GetUserRoleFromProfile() [SPWeb Url=", userProfile.PersonalUrl, "]"));
			stringBuilder.Append("Message: ");
			stringBuilder.AppendLine(ex2.Message);
			stringBuilder.Append("Inner Exception: ");
			stringBuilder.AppendLine(ex2.InnerException.Message);
			stringBuilder.Append("Stack Trace: ");
			stringBuilder.AppendLine(ex2.StackTrace);
			ULS.SendTraceTag(2155153u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, stringBuilder.ToString());
		}
		return RoleType.None;
	}
}
