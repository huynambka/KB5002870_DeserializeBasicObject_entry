using System;
using System.Web;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class SocialControlHelper
{
	private const string FLD_CheckUserAccess = "SocialData$CheckUserAccess";

	private const string FLD_IsLegacyUIVersion = "SocialData$IsLegacyUIVersion";

	private const string FLD_AvailableSocialItemType = "SocialData$AvailableSocialItemType";

	private const string FLD_ProfileURL = "SocialData$ProfileURL";

	private const string FLD_MySiteHostURL = "SocialData$MySiteHostURL";

	private const string FLD_MyProfileSettingsURL = "SocialData$MyProfileSettingsURL";

	private const string FLD_MyAlertsURL = "SocialData$MyAlertsURL";

	private const string FLD_MyLanguageAndRegionURL = "SocialData$MyLanguageAndRegionURL";

	internal static bool IsLegacyUIVersion
	{
		get
		{
			if (SPContext.Current.Web == null)
			{
				return true;
			}
			return SPContext.Current.Web.UIVersion < 4;
		}
	}

	internal static bool IsUserSettingsProviderAvailable
	{
		get
		{
			if (SPContext.Current.Site.WebApplication.UserSettingsProvider == null)
			{
				return false;
			}
			return true;
		}
	}

	internal static bool CheckUserAccess
	{
		get
		{
			string item = GetItem("SocialData$CheckUserAccess");
			if (string.IsNullOrEmpty(item))
			{
				if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
				{
					return false;
				}
				bool result = false;
				UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
				if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
				{
					try
					{
						result = proxy.CheckUserAccess(SPServiceContext.Current, UserProfileApplicationUserRights.UsePersonalFeatures);
					}
					catch (UserProfileException)
					{
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(6395293u, ULSCat.msoulscat_MOSS_SocialData, ex2, "SocialControlHelper: CheckUserAccess has an exception.");
					}
				}
				SetItem("SocialData$CheckUserAccess", result.ToString());
				return result;
			}
			return item.Equals(bool.TrueString);
		}
	}

	internal static SocialItemType AvailableSocialItemType
	{
		get
		{
			string item = GetItem("SocialData$AvailableSocialItemType");
			if (string.IsNullOrEmpty(item))
			{
				SocialItemType socialItemType;
				try
				{
					socialItemType = SocialDataGlobal.GetAvailableSocialItemType(HttpContext.Current);
				}
				catch (UserProfileException)
				{
					socialItemType = SocialItemType.None;
				}
				catch (Exception ex2)
				{
					socialItemType = SocialItemType.None;
					ULS.SendExceptionTag(6395294u, ULSCat.msoulscat_MOSS_SocialData, ex2, "SocialControlHelper: AvailableSocialItemType has an exception.");
				}
				SetItem("SocialData$AvailableSocialItemType", Convert.ToString(checked((uint)socialItemType), 16));
				return socialItemType;
			}
			return (SocialItemType)Convert.ToUInt32(item, 16);
		}
	}

	internal static string MySiteHostURL => GetItem("SocialData$MySiteHostURL");

	internal static string ProfileURL => GetItem("SocialData$ProfileURL");

	internal static string MyProfileSettingsURL => GetItem("SocialData$MyProfileSettingsURL");

	internal static string MyAlertsURL => GetItem("SocialData$MyAlertsURL");

	internal static string MyLanguageAndRegionURL => GetItem("SocialData$MyLanguageAndRegionURL");

	internal static bool IsDeprecateTagsAndNotesUIOn
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateTagsAndNotesUI);
			}
			return false;
		}
	}

	private static string GetItem(string key)
	{
		if (HttpContext.Current == null)
		{
			return null;
		}
		return HttpContext.Current.Items[key] as string;
	}

	private static void SetItem(string key, string value)
	{
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items[key] = value;
		}
	}

	internal static void EnsureProfileUrlsCached()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		if (!((SPPersistedObject)(object)proxy != (SPPersistedObject)null))
		{
			return;
		}
		Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
		string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, rawPartitionID);
		if (string.IsNullOrEmpty(mySitePortalUrl))
		{
			return;
		}
		if (string.IsNullOrEmpty(GetItem("SocialData$MySiteHostURL")))
		{
			string value = UrlUtility.EnsureTrailingSlash(mySitePortalUrl);
			SetItem("SocialData$MySiteHostURL", value);
		}
		if (string.IsNullOrEmpty(GetItem("SocialData$ProfileURL")))
		{
			string userProfileURL = UserProfileGlobal.GetUserProfileURL(string.Empty, string.Empty);
			SetItem("SocialData$ProfileURL", userProfileURL);
		}
		if (string.IsNullOrEmpty(GetItem("SocialData$MyProfileSettingsURL")))
		{
			string editProfileUrl = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current);
			SetItem("SocialData$MyProfileSettingsURL", editProfileUrl);
		}
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			if (string.IsNullOrEmpty(GetItem("SocialData$MyAlertsURL")))
			{
				string value2 = SPUrlUtility.CombineUrl(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder + "/mysubs.aspx");
				SetItem("SocialData$MyAlertsURL", value2);
			}
			if (string.IsNullOrEmpty(GetItem("SocialData$MyLanguageAndRegionURL")))
			{
				string strUrl = SPUrlUtility.CombineUrl(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder + "/regionalsetng.aspx?type=user");
				SPSite site = SPContext.Current.Site;
				string text = site.MakeFullUrl(HttpContext.Current.Request.RawUrl.ToString());
				text = SPHttpUtility.HtmlEncode(DeltaPage.RemoveDeltaQueryParameters(text));
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "source", text);
				SetItem("SocialData$MyLanguageAndRegionURL", strUrl);
			}
		}
	}
}
