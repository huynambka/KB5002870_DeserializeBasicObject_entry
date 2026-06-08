using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Home;

internal sealed class SharePointHomePageContextBuilder
{
	private const string defaultMicroserviceAPI = "_vti_bin/homeapi.ashx/";

	private const string UserVoiceEnabledPropertyName = "UserVoiceForFeedbackEnabled";

	private const string SharePointHomeExperienceStatePropertyName = "SharePointHomeExperienceState";

	private const string TenantGraphEnabledPropertyName = "GraphEnabled";

	private const string TenantModernSearchEnabledPropertyName = "ModernSearchEnabled";

	private const string UserGraphEnabledPropertyName = "OfficeGraphEnabled";

	private const string GroupCreationNewUXPropertyName = "GroupCreationNewUX";

	private static Guid alternateWebAppHostKillSwitch = new Guid("{84AB256F-E983-48C5-B556-5FDC3A73A82C}");

	private static Dictionary<ExpFeatureId, string> flights = new Dictionary<ExpFeatureId, string>
	{
		{
			ExpFeatureId.SiteCollectionIdFiltering,
			"SiteCollectionIdFiltering"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight0,
			"ClientFlight0"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight1,
			"ClientFlight1"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight2,
			"ClientFlight2"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight3,
			"ClientFlight3"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight4,
			"ClientFlight4"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight5,
			"ClientFlight5"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight6,
			"ClientFlight6"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight7,
			"ClientFlight7"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight8,
			"ClientFlight8"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight9,
			"ClientFlight9"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight10,
			"ClientFlight10"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight11,
			"ClientFlight11"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight13,
			"ClientFlight13"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight14,
			"ClientFlight14"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight15,
			"ClientFlight15"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight16,
			"ClientFlight16"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight18,
			"ClientFlight18"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight19,
			"ClientFlight19"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight20,
			"ClientFlight20"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight22,
			"ClientFlight22"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight23,
			"ClientFlight23"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight24,
			"ClientFlight24"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight25,
			"ClientFlight25"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight26,
			"ClientFlight26"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight27,
			"ClientFlight27"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight28,
			"ClientFlight28"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight29,
			"ClientFlight29"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight30,
			"ClientFlight30"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight31,
			"ClientFlight31"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight32,
			"ClientFlight32"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight33,
			"ClientFlight33"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight34,
			"ClientFlight34"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight35,
			"ClientFlight35"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight36,
			"ClientFlight36"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight37,
			"ClientFlight37"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight38,
			"ClientFlight38"
		},
		{
			ExpFeatureId.SharePointHomePortalFlight39,
			"ClientFlight39"
		}
	};

	private static Dictionary<ExpFeatureId, string> microserviceFlights = new Dictionary<ExpFeatureId, string>
	{
		{
			ExpFeatureId.SharePointHomeMicroserviceChangeLog,
			"SPHomeServiceChangeLog"
		},
		{
			ExpFeatureId.SharePointHomePersonalCache,
			"SPHomeServicePersonalCache"
		},
		{
			ExpFeatureId.SharePointHomeMicroserviceOLSAsPrimary,
			"SPHomeServiceOLSAsPrimary"
		}
	};

	private static SharePointHomeExperienceStateFlags[] experienceStateFlags = (SharePointHomeExperienceStateFlags[])(object)new SharePointHomeExperienceStateFlags[5]
	{
		(SharePointHomeExperienceStateFlags)1,
		(SharePointHomeExperienceStateFlags)32,
		(SharePointHomeExperienceStateFlags)256,
		(SharePointHomeExperienceStateFlags)2048,
		(SharePointHomeExperienceStateFlags)4096
	};

	private User federatedDirectoryUser;

	public bool IsOrgLinksProvisioned { get; set; }

	private static string[] ActiveFlights
	{
		get
		{
			IEnumerable<string> source = from flight in flights
				where VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, flight.Key)
				select flight.Value;
			return source.ToArray();
		}
	}

	private static bool IsRtl => SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID);

	private static string UserAcronym
	{
		get
		{
			string result = string.Empty;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharePointHomePortalFlight3))
			{
				try
				{
					result = SharePointHomeServiceManager.GenerateSimpleAcronym(((SPPrincipal)SPContext.Current.Web.CurrentUser).Name);
				}
				catch
				{
					return string.Empty;
				}
			}
			return result;
		}
	}

	private static string UserBannerColor
	{
		get
		{
			string result = string.Empty;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharePointHomePortalFlight3))
			{
				try
				{
					result = SharePointHomeServiceManager.GenerateBackgroundColor(((SPPrincipal)SPContext.Current.Web.CurrentUser).Name);
				}
				catch
				{
					return string.Empty;
				}
			}
			return result;
		}
	}

	private static bool IsGroupCreationNewUXEnabled
	{
		get
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Invalid comparison between Unknown and I4
			if (SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CreateGroupSiteFromSP) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CreateGroupSiteFromSP3)))
			{
				if (SPFarm.IsSPO)
				{
					string siteSubscriptionProperty = GetSiteSubscriptionProperty("GroupCreationNewUX");
					if (siteSubscriptionProperty != null)
					{
						bool result = true;
						if (bool.TryParse(siteSubscriptionProperty, out result))
						{
							return result;
						}
					}
					return true;
				}
				SiteCreationUserExperienceVersion siteCreationUserExperienceVersion = SPContext.Current.Site.WebApplication.SiteCreationUserExperienceVersion;
				if (IsSelfServiceSiteCreationEnabled && ((int)siteCreationUserExperienceVersion == 0 || (int)siteCreationUserExperienceVersion == 2))
				{
					ULS.SendTraceTag(35727110u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "SiteCreationUserExperienceVersion web app is set to '{0}' so IsGroupCreationNewUXEnabled will be set to true", ((object)SPContext.Current.Web.Site.WebApplication.SiteCreationUserExperienceVersion).ToString());
					return true;
				}
				ULS.SendTraceTag(35727111u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "SiteCreationUserExperienceVersion web app setting is set to '{0}' so IsGroupCreationNewUXEnabled will be set to false", ((object)SPContext.Current.Web.Site.WebApplication.SiteCreationUserExperienceVersion).ToString());
			}
			return false;
		}
	}

	private static bool IsSelfServiceSiteCreationEnabled
	{
		get
		{
			if (!SPFarm.IsSPO)
			{
				bool selfServiceSiteCreationEnabled = SPContext.Current.Web.Site.WebApplication.SelfServiceSiteCreationEnabled;
				bool showStartASiteMenuItem = SPContext.Current.Web.Site.WebApplication.ShowStartASiteMenuItem;
				ULS.SendTraceTag(38565018u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "SelfServiceSiteCreationEnabled web app setting is set to '{0}' and ShowStartASiteMenuItem web app setting is set to '{1}' so IsSelfServiceSiteCreationEnabled will be set to '{2}'", selfServiceSiteCreationEnabled, showStartASiteMenuItem, selfServiceSiteCreationEnabled && showStartASiteMenuItem);
				if (selfServiceSiteCreationEnabled)
				{
					return showStartASiteMenuItem;
				}
				return false;
			}
			ULS.SendTraceTag(35727113u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "ShowStartASiteMenuItem tenant setting is set to '{0}' so IsSelfServiceSiteCreationEnabled will be set to '{0}'", SPSelfServiceCreateHelper.ShowStartASiteMenuItem.ToString());
			return SPSelfServiceCreateHelper.ShowStartASiteMenuItem;
		}
	}

	private static bool IsUserVoiceEnabled
	{
		get
		{
			string value = ((!ServerApplication.IsSPO) ? "false" : GetSiteSubscriptionProperty("UserVoiceForFeedbackEnabled"));
			if (!bool.TryParse(value, out var result))
			{
				return true;
			}
			return result;
		}
	}

	private static string SearchCenterUrl
	{
		get
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected O, but got Unknown
			CodeToRunElevated val = null;
			string searchCenterUrl = null;
			try
			{
				return SearchCommon.GetSearchCenterUrl();
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendExceptionTag(19739396u, ULSCat.msoulscat_SPS_BusinessData, ex, "No access to get search center url");
			}
			if (string.IsNullOrEmpty(searchCenterUrl))
			{
				ULS.SendTraceTag(19739397u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Try to get search center url in elevated context");
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						searchCenterUrl = SearchCommon.GetSearchCenterUrl();
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			return searchCenterUrl;
		}
	}

	private bool IsMobile => HttpContext.Current.Request.Browser.IsMobileDevice;

	internal bool IsGraphEnabled
	{
		get
		{
			if (!SharePointHomePageUtilities.IsFlightEnabled(ExpFeatureId.GraphQueryEnabled))
			{
				return false;
			}
			if (!GetBooleanSiteSubscriptionProperty("GraphEnabled", defaultReturn: true))
			{
				return false;
			}
			return GetFederatedDirectoryUserProperty(User.BuiltInSchema.Properties.OfficeGraphEnabled, defaultReturn: true, failReturn: true, (SharePointHomeExperienceStateFlags)0);
		}
	}

	private bool IsModernSearchEnabled => GetBooleanSiteSubscriptionProperty("ModernSearchEnabled", defaultReturn: true);

	private bool ShowFirstRunExperience => GetUserSharePointHomeFirstRun();

	private bool ShowMobileUpsell => GetFederatedDirectoryUserProperty(User.BuiltInSchema.Properties.SharePointHomeExperienceState, defaultReturn: true, failReturn: false, (SharePointHomeExperienceStateFlags)32);

	private bool ShowCreateNewsTeachingBubble => GetFederatedDirectoryUserProperty(User.BuiltInSchema.Properties.SharePointHomeExperienceState, defaultReturn: true, failReturn: false, (SharePointHomeExperienceStateFlags)256);

	private string[] MicroserviceFlights
	{
		get
		{
			if (SharePointHomePageUtilities.IsFlightEnabled(ExpFeatureId.SharePointHomeAllowExternalAPI))
			{
				string text = SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "msflights");
				if (!string.IsNullOrEmpty(text))
				{
					return text.Split(',');
				}
			}
			IEnumerable<string> source = from flight in microserviceFlights
				where VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, flight.Key)
				select flight.Value;
			return source.ToArray();
		}
	}

	private string MicroserviceUrl
	{
		get
		{
			if (SharePointHomePageUtilities.IsFlightEnabled(ExpFeatureId.SharePointHomeAllowExternalAPI))
			{
				string text = SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "ms");
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (ServerApplication.IsSPO)
			{
				return contextUri.Scheme + Uri.SchemeDelimiter + contextUri.Host + "/_vti_bin/homeapi.ashx/";
			}
			return MySiteHostUrl.TrimEnd('/') + "/_vti_bin/homeapi.ashx/";
		}
	}

	internal string MySiteUrl
	{
		get
		{
			string result = string.Empty;
			if (federatedDirectoryUser != null)
			{
				IResource resource = ((DirectoryObject)federatedDirectoryUser).GetResource(User.BuiltInSchema.Resources.MySite);
				if (resource != null && ((IDirectoryObjectAttribute)resource).IsInitialized)
				{
					result = ((IDirectoryObjectAttribute)resource).Value as string;
				}
			}
			return result;
		}
	}

	internal static string MySiteHostUrl
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			string result = string.Empty;
			try
			{
				UserProfileManager userProfileManager = new UserProfileManager(SPServiceContext.Current);
				result = new SPSite(userProfileManager.MySiteHostUrl).Url;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(33859394u, ULSCat.msoulscat_SPS_BusinessData, ex, "SharePointHomePageContextBuilder-GetMySiteHostUrl: Unable to get mysite host url");
			}
			return result;
		}
	}

	internal long ExperienceState
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			long num = 0L;
			int num2 = 0;
			SharePointHomeExperienceStateFlags[] array = experienceStateFlags;
			checked
			{
				foreach (SharePointHomeExperienceStateFlags flag in array)
				{
					if (GetFederatedDirectoryUserProperty(User.BuiltInSchema.Properties.SharePointHomeExperienceState, defaultReturn: true, failReturn: false, flag))
					{
						num += 1L << num2;
					}
					num2++;
				}
				return num;
			}
		}
	}

	private static string AlternateWebAppHost
	{
		get
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			if (!SPFarm.IsSPO)
			{
				string selfServiceCreationAlternateUrl = SPContext.Current.Site.WebApplication.SelfServiceCreationAlternateUrl;
				if (string.IsNullOrEmpty(selfServiceCreationAlternateUrl))
				{
					ULS.SendTraceTag(36706112u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "AlternateWebAppHost is not set by the administrator");
					return string.Empty;
				}
				try
				{
					Uri uri = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(new Uri(selfServiceCreationAlternateUrl), (SPUrlZone?)SPContext.Current.Site.Zone);
					string leftPart = uri.GetLeftPart(UriPartial.Authority);
					ULS.SendTraceTag(36455636u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "AlternateWebAppHost will be set to '{0}'", leftPart);
					return leftPart;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(36706113u, ULSCat.msoulscat_SPS_BusinessData, ex, "Cannot rebase uri. AlternateWebAppHost will fallback and be set to '{0}'", selfServiceCreationAlternateUrl);
					return selfServiceCreationAlternateUrl;
				}
			}
			return string.Empty;
		}
	}

	public SharePointHomePageContextBuilder(User fbiUser, bool isSharePointHomeSettingsFeatureEnabled)
	{
		federatedDirectoryUser = fbiUser;
		IsOrgLinksProvisioned = isSharePointHomeSettingsFeatureEnabled;
	}

	public SharePointHomePageContext Build()
	{
		SharePointHomePageContext sharePointHomePageContext = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageContextBuilder-Build", TaggingUtilities.ReserveTag(19739393u), TaggingUtilities.ReserveTag(19739394u), TaggingUtilities.ReserveTag(19739395u), (SPLogType)0);
		TryGetVideoResourceTemplates(out var videoChannelUrlTemplate, out var videoPlayerUrlTemplate);
		bool flag = SPKillSwitch.IsActivated(alternateWebAppHostKillSwitch, "3/02/2018", "alternateWebAppHostSettings");
		SharePointHomePageContext sharePointHomePageContext2 = new SharePointHomePageContext();
		sharePointHomePageContext2.activeFlights = ActiveFlights;
		sharePointHomePageContext2.isGraphEnabled = IsGraphEnabled;
		sharePointHomePageContext2.isModernSearchEnabled = IsModernSearchEnabled;
		sharePointHomePageContext2.isLoggingUploadEnabled = true;
		sharePointHomePageContext2.isMobile = IsMobile;
		sharePointHomePageContext2.isOrgLinksProvisioned = IsOrgLinksProvisioned;
		sharePointHomePageContext2.isRtl = IsRtl;
		sharePointHomePageContext2.isSelfServiceSiteCreationEnabled = IsSelfServiceSiteCreationEnabled;
		sharePointHomePageContext2.isUserVoiceEnabled = IsUserVoiceEnabled;
		sharePointHomePageContext2.loadSuiteNav = true;
		sharePointHomePageContext2.microserviceUrl = MicroserviceUrl;
		sharePointHomePageContext2.microserviceFlights = MicroserviceFlights;
		sharePointHomePageContext2.searchCenterUrl = SearchCenterUrl;
		sharePointHomePageContext2.showFirstRunExperience = ShowFirstRunExperience;
		sharePointHomePageContext2.showMobileUpsell = ShowMobileUpsell;
		sharePointHomePageContext2.showCreateNewsTeachingBubble = ShowCreateNewsTeachingBubble;
		sharePointHomePageContext2.userAcronym = UserAcronym;
		sharePointHomePageContext2.userBannerColor = UserBannerColor;
		sharePointHomePageContext2.videoChannelUrlTemplate = videoChannelUrlTemplate;
		sharePointHomePageContext2.videoPlayerUrlTemplate = videoPlayerUrlTemplate;
		sharePointHomePageContext2.isGroupCreationNewUXEnabled = IsGroupCreationNewUXEnabled;
		sharePointHomePageContext2.mySiteUrl = MySiteUrl;
		sharePointHomePageContext2.experienceState = ExperienceState;
		sharePointHomePageContext2.alternateWebAppHost = ((!flag) ? AlternateWebAppHost : string.Empty);
		sharePointHomePageContext = sharePointHomePageContext2;
		sPReliabilityMonitor.Success();
		return sharePointHomePageContext;
	}

	private static string GetSiteSubscriptionProperty(string propertyName)
	{
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null)
			{
				string result = default(string);
				if (settings.TryGetProperty(propertyName, ref result))
				{
					return result;
				}
				return null;
			}
		}
		return null;
	}

	private static bool GetBooleanSiteSubscriptionProperty(string propertyName, bool defaultReturn)
	{
		bool result = false;
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null && settings.TryGetProperty(propertyName, ref result))
			{
				return result;
			}
		}
		return defaultReturn;
	}

	private static void TryGetVideoResourceTemplates(out string videoChannelUrlTemplate, out string videoPlayerUrlTemplate)
	{
		videoChannelUrlTemplate = string.Empty;
		videoPlayerUrlTemplate = string.Empty;
	}

	private bool GetFederatedDirectoryUserProperty(string propertyName, bool defaultReturn, bool failReturn, SharePointHomeExperienceStateFlags flag = (SharePointHomeExperienceStateFlags)0)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		IProperty val = null;
		bool result = false;
		if (federatedDirectoryUser != null)
		{
			val = ((DirectoryObject)federatedDirectoryUser).GetProperty(propertyName);
			if (val != null && ((IDirectoryObjectAttribute)val).IsInitialized)
			{
				if (((IDirectoryObjectAttribute)val).Value != null)
				{
					switch (propertyName)
					{
					case "SharePointHomeExperienceState":
					{
						SharePointHomeExperienceStateFlags val2 = (SharePointHomeExperienceStateFlags)((IDirectoryObjectAttribute)val).Value;
						result = (val2 & flag) == 0;
						break;
					}
					case "OfficeGraphEnabled":
						result = (bool)((IDirectoryObjectAttribute)val).Value;
						break;
					}
					return result;
				}
				return defaultReturn;
			}
			string output = string.Format(CultureInfo.InvariantCulture, "GetBooleanPropertyValue::FBIUser property {0} is null or uninitialized", new object[1] { propertyName });
			ULS.SendTraceTag(19739403u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, output);
		}
		else
		{
			ULS.SendTraceTag(19739404u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "GetBooleanPropertyValue::FBIUser is null");
		}
		return failReturn;
	}

	private bool GetUserSharePointHomeFirstRun()
	{
		PeopleManager peopleManager = new PeopleManager();
		return !peopleManager.GetMyProperties().SharePointHomeFirstRun;
	}
}
