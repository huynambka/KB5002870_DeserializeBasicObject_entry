using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.IdentityModel.Claims;
using Microsoft.O365.ResourceDiscovery;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Delve;
using Microsoft.Office.Server.Search.DelveApi;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.Internal.UI.Pulse;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class Me : LayoutsPageBase
{
	public class YammerDocumentResponse
	{
		public string Id;

		public int Count;
	}

	private class FlushingControl : Control
	{
		private Action onRendered;

		public FlushingControl(Action onRendered)
		{
			this.onRendered = onRendered;
		}

		public override void RenderControl(HtmlTextWriter writer)
		{
			HttpContext.Current.Response.Flush();
			onRendered();
		}
	}

	private const string ServerQueryDataKey = "serverQueryData";

	private const string AadObjectIDParameterKey = "uid";

	private const string AadUserNameParameterKey = "UserName";

	private const string OriginParameterKey = "origin";

	private const string AppInsightsDevKey = "61d652fd-d340-4de6-8775-60b2410a2a50";

	private const string AppInsightsDogfoodKey = "73484049-1e0e-4979-a69f-e622b8a68449";

	private const string AppInsightsSpoProdKey = "06a47768-8d1e-4984-b5a3-617cf3077edb";

	private const string defaultLanguage = "en-US";

	private const string YammerCountsApi = "https://api.yammer.com/api/v1/count_messages_by_ogos";

	internal const string AzureCdn = "https://spowexdevrc.azurewebsites.net/rc/";

	internal const string LatestBuildNumber = "16.00.latest";

	private const int maxCountOfPeopleMRUList = 10;

	private static readonly Dictionary<ExpFeatureId, string> pulseFlights;

	private static readonly Guid LocalPeopleSourceGuid;

	private static readonly TimeSpan DelveAvailabilityQueryTimeout;

	private static readonly string[] pulseWebSupportedLanguages;

	private static readonly Dictionary<string, string> farmLabelToRegionMapping;

	private bool isHeartbeatUser;

	private static Lazy<ServiceEnvironment> spoEnvironment;

	private Lazy<UserProfile> userProfile;

	private Lazy<CultureInfo> culture;

	private Lazy<MiddleTierApi> middleTierApi;

	protected HtmlGenericControl configScript;

	protected HtmlGenericControl head;

	protected HtmlGenericControl body;

	protected HtmlGenericControl preCultureFlushScripts;

	protected HtmlGenericControl postCultureFlushScripts;

	protected HtmlGenericControl flushingContainer;

	protected HtmlGenericControl availabilityContainer;

	protected HtmlGenericControl availabilityFlushScripts;

	private PulseQuery cardsQuery;

	private PulseQuery personsQuery;

	private QueryResultControl queryResultControl;

	private static readonly bool defaultOptInAndOutStatus;

	private Lazy<ResourceCatalogPackage> resourceCatalog;

	internal Task<int> GetDelveServiceAvailabilityTask;

	internal Task<IDictionary<AvailabilityCheckedFeature, int>> GetFeatureAvailabilityTask;

	internal CancellationTokenSource DelveServiceAvailabilityCancellationTokenSource;

	private SPReliabilityMonitor pageMonitor;

	private Guid CurrentUserAadObjectId = Guid.Empty;

	private Guid CurrentDelveUserCrossPlatformId = Guid.Empty;

	internal static bool IsMobile
	{
		get
		{
			if (!string.IsNullOrEmpty(HttpContext.Current.Request.UserAgent))
			{
				return HttpContext.Current.Request.Browser.IsMobileDevice;
			}
			return false;
		}
	}

	internal bool IsGraphEnabledForCurrentUser
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("IsGraphEnabledForCurrentUser", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				return GetGraphEnabledValueFromUserProfile(userProfile.Value);
			}
			catch (Exception ex)
			{
				SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
				{
					{ "EventType", "Availability" },
					{
						"Message",
						"Failed to read user's OfficeGraphEnabled setting: " + ex.GetType()
					}
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return defaultOptInAndOutStatus;
		}
	}

	static Me()
	{
		pulseFlights = new Dictionary<ExpFeatureId, string>
		{
			{
				ExpFeatureId.PulseWebActivityTags,
				"ActivityTags"
			},
			{
				ExpFeatureId.PulseWebHashtags,
				"PulseWebHashtag"
			},
			{
				ExpFeatureId.PulseWebBlogging,
				"Blog"
			},
			{
				ExpFeatureId.PulseWebFallbackCards,
				"FallbackCards"
			},
			{
				ExpFeatureId.PulseWebYammer,
				"Yammer"
			},
			{
				ExpFeatureId.PulseWebYammerAuth,
				"YammerAuth"
			},
			{
				ExpFeatureId.DelveViralNotification,
				"ViralNotification"
			},
			{
				ExpFeatureId.DelveAvailability,
				"DelveAvailability"
			},
			{
				ExpFeatureId.PulseWebTNarrow,
				"TNarrow"
			},
			{
				ExpFeatureId.DelveFirstRun,
				"FirstRun"
			},
			{
				ExpFeatureId.PulseWebStoryCards,
				"StoryCards"
			},
			{
				ExpFeatureId.PulseWebTopicActions,
				"TopicActions"
			},
			{
				ExpFeatureId.PulseWebVideoCards,
				"VideoCards"
			},
			{
				ExpFeatureId.PulseWebExternalContent,
				"ExternalContent"
			},
			{
				ExpFeatureId.PulseWebDelveApiPeopleQueries,
				"DelveApiPeopleQueries"
			},
			{
				ExpFeatureId.DelveExecuteQueryOnServer,
				"ExecuteQueryOnServer"
			},
			{
				ExpFeatureId.PulseWebAddDocuments,
				"AddDocuments"
			},
			{
				ExpFeatureId.PulseWebAddDocumentsFromFilePicker,
				"AddDocumentsFromFilePicker"
			},
			{
				ExpFeatureId.PulseWebPeoplePages,
				"PeoplePages"
			},
			{
				ExpFeatureId.PulseWebSocialReadingList,
				"SocialReadingList"
			},
			{
				ExpFeatureId.PulseWebPadlock,
				"PulsePadlock"
			},
			{
				ExpFeatureId.PulseWebNonIndexedUsers,
				"TrendingInTenantFallback"
			},
			{
				ExpFeatureId.PulseWebAATest,
				"PulseWebAATest"
			},
			{
				ExpFeatureId.PulseWebResourceCatalog,
				"ResourceCatalog"
			},
			{
				ExpFeatureId.PulseWebForceFallback,
				"ForceFallback"
			},
			{
				ExpFeatureId.PulseWebAttachments,
				"Attachments"
			},
			{
				ExpFeatureId.ProfileHeaderIntegration,
				"ProfileHeaderIntegration"
			},
			{
				ExpFeatureId.WexUserProfileRedirectPatch,
				"RedirectPatch"
			},
			{
				ExpFeatureId.PulseWebSwitch,
				"Switch"
			},
			{
				ExpFeatureId.PulseWebSwitchActivityTags,
				"SwitchActivityTags"
			},
			{
				ExpFeatureId.PulseWebSwitchFinale,
				"SwitchFinale"
			},
			{
				ExpFeatureId.PulseWebAttachmentErrorMessage,
				"AttachmentErrorMessage"
			},
			{
				ExpFeatureId.PulseWebEnableStories,
				"EnableStories"
			},
			{
				ExpFeatureId.PulseWebInstantPeopleSearch,
				"InstantPeopleSearch"
			},
			{
				ExpFeatureId.PulseWebHybrid,
				"Hybrid"
			},
			{
				ExpFeatureId.DelveFollowingDocs,
				"FollowingDocs"
			},
			{
				ExpFeatureId.PointPublishingNewFriendlyUrls,
				"NewBlogUrls"
			},
			{
				ExpFeatureId.PointPublishingUsePPStart,
				"BlogUsePPStart"
			},
			{
				ExpFeatureId.PulseWebContentTypeFilter,
				"ContentTypeFilter"
			},
			{
				ExpFeatureId.PulseWebContentTypesWave1,
				"ContentTypesWave1"
			},
			{
				ExpFeatureId.PulseWebBoardsTidbits,
				"BoardsTidbits"
			},
			{
				ExpFeatureId.PulseWebMonitoringNextGen,
				"MonitoringNextGen"
			},
			{
				ExpFeatureId.ActivityTagPeople,
				"ActivityTagPeople"
			},
			{
				ExpFeatureId.PulseUserProfileSeparateCustomPropertyRequest,
				"SeparateCustomPropertyRequest"
			},
			{
				ExpFeatureId.EnableFeatureAvailabilityCheckResponse,
				"EnableFeatureAvailabilityCheckResponse"
			},
			{
				ExpFeatureId.PulseWebUseExperimentalCdn,
				"AzureCdn"
			},
			{
				ExpFeatureId.PulseWebClientFlight0,
				"ClientFlight0"
			},
			{
				ExpFeatureId.PulseWebClientFlight1,
				"ClientFlight1"
			},
			{
				ExpFeatureId.PulseWebClientFlight2,
				"ClientFlight2"
			},
			{
				ExpFeatureId.PulseWebClientFlight3,
				"ClientFlight3"
			},
			{
				ExpFeatureId.PulseWebClientFlight4,
				"ClientFlight4"
			},
			{
				ExpFeatureId.PulseWebClientFlight5,
				"ClientFlight5"
			},
			{
				ExpFeatureId.PulseWebClientFlight6,
				"ClientFlight6"
			},
			{
				ExpFeatureId.PulseWebClientFlight7,
				"ClientFlight7"
			},
			{
				ExpFeatureId.PulseWebClientFlight8,
				"ClientFlight8"
			},
			{
				ExpFeatureId.PulseWebClientFlight10,
				"ClientFlight10"
			},
			{
				ExpFeatureId.PulseWebClientFlight11,
				"ClientFlight11"
			},
			{
				ExpFeatureId.PulseWebClientFlight12,
				"ClientFlight12"
			},
			{
				ExpFeatureId.PulseWebClientFlight13,
				"ClientFlight13"
			},
			{
				ExpFeatureId.PulseWebClientFlight15,
				"ClientFlight15"
			},
			{
				ExpFeatureId.PulseWebClientFlight17,
				"ClientFlight17"
			},
			{
				ExpFeatureId.PulseWebClientFlight18,
				"ClientFlight18"
			},
			{
				ExpFeatureId.PulseWebClientFlight20,
				"ClientFlight20"
			},
			{
				ExpFeatureId.PulseWebClientFlight21,
				"ClientFlight21"
			},
			{
				ExpFeatureId.PulseWebClientFlight22,
				"ClientFlight22"
			},
			{
				ExpFeatureId.PulseWebClientFlight23,
				"ClientFlight23"
			},
			{
				ExpFeatureId.PulseWebClientFlight24,
				"ClientFlight24"
			},
			{
				ExpFeatureId.PulseWebClientFlight25,
				"ClientFlight25"
			},
			{
				ExpFeatureId.PulseWebClientFlight26,
				"ClientFlight26"
			},
			{
				ExpFeatureId.PulseWebClientFlight27,
				"ClientFlight27"
			},
			{
				ExpFeatureId.PulseWebClientFlight28,
				"ClientFlight28"
			},
			{
				ExpFeatureId.PulseWebClientFlight29,
				"ClientFlight29"
			},
			{
				ExpFeatureId.PulseWebClientFlight30,
				"ClientFlight30"
			},
			{
				ExpFeatureId.PulseWebClientFlight31,
				"ClientFlight31"
			},
			{
				ExpFeatureId.PulseWebClientFlight32,
				"ClientFlight32"
			},
			{
				ExpFeatureId.PulseWebClientFlight33,
				"ClientFlight33"
			},
			{
				ExpFeatureId.PulseWebClientFlight34,
				"ClientFlight34"
			},
			{
				ExpFeatureId.PulseWebClientFlight35,
				"ClientFlight35"
			},
			{
				ExpFeatureId.PulseWebClientFlight36,
				"ClientFlight36"
			},
			{
				ExpFeatureId.PulseWebClientFlight37,
				"ClientFlight37"
			},
			{
				ExpFeatureId.PulseWebClientFlight38,
				"ClientFlight38"
			},
			{
				ExpFeatureId.PulseWebClientFlight39,
				"ClientFlight39"
			},
			{
				ExpFeatureId.PulseWebClientFlight40,
				"ClientFlight40"
			},
			{
				ExpFeatureId.PulseWebClientFlight41,
				"ClientFlight41"
			},
			{
				ExpFeatureId.PulseWebClientFlight42,
				"ClientFlight42"
			},
			{
				ExpFeatureId.PulseWebClientFlight43,
				"ClientFlight43"
			},
			{
				ExpFeatureId.PulseWebClientFlight44,
				"ClientFlight44"
			},
			{
				ExpFeatureId.PulseWebClientFlight45,
				"ClientFlight45"
			},
			{
				ExpFeatureId.PulseWebClientFlight46,
				"ClientFlight46"
			},
			{
				ExpFeatureId.PulseWebClientFlight47,
				"ClientFlight47"
			},
			{
				ExpFeatureId.PulseWebClientFlight48,
				"ClientFlight48"
			},
			{
				ExpFeatureId.PulseWebClientFlight49,
				"ClientFlight49"
			},
			{
				ExpFeatureId.PulseWebClientFlight50,
				"ClientFlight50"
			},
			{
				ExpFeatureId.AnalyticsFailover,
				"AnalyticsFailover"
			}
		};
		LocalPeopleSourceGuid = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");
		DelveAvailabilityQueryTimeout = TimeSpan.FromMilliseconds(10000.0);
		pulseWebSupportedLanguages = new string[46]
		{
			"en-US", "es-ES", "ja-JP", "tr-TR", "fr-FR", "de-DE", "nb-NO", "ru-RU", "bg-BG", "ca-ES",
			"cs-CZ", "nl-NL", "da-DK", "el-GR", "et-EE", "eu-ES", "fi-FI", "gl-ES", "hr-HR", "hu-HU",
			"id-ID", "it-IT", "kk-KZ", "ko-KR", "lv-LV", "lt-LT", "ms-MY", "pl-PL", "pt-BR", "pt-PT",
			"ro-RO", "sk-SK", "sl-SI", "sv-SE", "th-TH", "uk-UA", "vi-VN", "zh-CN", "zh-TW", "ar-SA",
			"he-IL", "hi-IN", "sr-latn-CS", "sr-latn-RS", "sr-cyrl-CS", "sr-cyrl-RS"
		};
		farmLabelToRegionMapping = new Dictionary<string, string>
		{
			{ "edog", "msit" },
			{ "spdf", "msit" },
			{ "msit", "msit" },
			{ "emea", "eur" },
			{ "apac", "apc" },
			{ "aus", "aus" },
			{ "can", "can" },
			{ "ind", "ind" },
			{ "jpn", "jpn" },
			{ "kor", "kor" },
			{ "gbr", "gbr" },
			{ "latam", "lam" },
			{ "us", "nam" },
			{ "usa", "nam" }
		};
		defaultOptInAndOutStatus = true;
		spoEnvironment = new Lazy<ServiceEnvironment>(GetSpoEnvironment);
	}

	public Me()
	{
		culture = new Lazy<CultureInfo>(GetUserCultureInfo);
		Func<ResourceCatalogPackage> valueFactory = () => ResourceCatalogUtils.GetResourceCatalogPackage(((Page)this).Request);
		resourceCatalog = new Lazy<ResourceCatalogPackage>(valueFactory);
		userProfile = new Lazy<UserProfile>(GetCurrentUserProfile);
		middleTierApi = new Lazy<MiddleTierApi>(() => new MiddleTierApi(new DataAccessFactory(HttpContext.Current).CreateDelveApiContext()));
	}

	protected override void OnError(EventArgs e)
	{
		((TemplateControl)this).OnError(e);
		Exception lastError = ((Page)this).Server.GetLastError();
		ULS.SendTraceTag(7688403u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, (lastError != null) ? lastError.GetType().ToString() : "PageLifecycle failed");
		pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7627979u), lastError);
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)this).OnUnload(e);
		try
		{
			if (DelveServiceAvailabilityCancellationTokenSource != null)
			{
				DelveServiceAvailabilityCancellationTokenSource.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17044803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Disposing cancellation token for DelveAvailability caused an exception:[{0}]", ex.GetType());
		}
		pageMonitor.Success();
		pageMonitor.Dispose();
	}

	protected override void OnPreInit(EventArgs e)
	{
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Expected O, but got Unknown
		pageMonitor = new SPReliabilityMonitor("DelveMeAspx-PageLifecycle", TaggingUtilities.ReserveTag(7627976u), TaggingUtilities.ReserveTag(7627977u), TaggingUtilities.ReserveTag(7627978u), (SPLogType)0);
		if (((Page)this).Request == null)
		{
			pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394256u), "HttpRequest is null");
		}
		else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToNewURL) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzurePPE) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureMSIT) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureAPC) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureNAM) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureEUR) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureMove) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureProd) || IsConditionalDelveRedirectEnabled())
		{
			string uri;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzurePPE))
			{
				uri = "https://ppe.delve.office.com/";
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureMSIT))
			{
				uri = "https://msit.delve.office.com/";
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureAPC))
			{
				uri = "https://apc.delve.office.com/";
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureNAM))
			{
				uri = "https://nam.delve.office.com/";
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureEUR))
			{
				uri = "https://eur.delve.office.com/";
			}
			else if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureProd) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureMove))
			{
				uri = ((!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToNewURL)) ? "https://outlook.office.com/delve/delve.aspx" : "https://delve.office.com/delve/delve.aspx");
			}
			else
			{
				try
				{
					string text = null;
					if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && ((SPPersistedObject)SPFarm.Local).Properties != null && ((SPPersistedObject)SPFarm.Local).Properties.ContainsKey("FarmLabel"))
					{
						text = ((SPPersistedObject)SPFarm.Local).Properties["FarmLabel"] as string;
					}
					if (string.IsNullOrEmpty(text))
					{
						SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
						{
							{ "EventType", "Usage" },
							{ "Message", "FarmLabel is null or empty" }
						});
						uri = "https://delve.office.com/";
					}
					else if (text.StartsWith("US_2_", StringComparison.InvariantCultureIgnoreCase) || text.StartsWith("US_86_", StringComparison.InvariantCultureIgnoreCase))
					{
						SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
						{
							{ "EventType", "Usage" },
							{ "Message", "US_2 match" }
						});
						uri = "https://delve-gcc.office.com/";
					}
					else if (text.StartsWith("DEU_", StringComparison.InvariantCultureIgnoreCase))
					{
						SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
						{
							{ "EventType", "Usage" },
							{ "Message", "BlackForest match" }
						});
						uri = "https://delve.office.de/";
					}
					else
					{
						string key = text.Split('_')[0].ToLower();
						string value = null;
						if (farmLabelToRegionMapping.TryGetValue(key, out value))
						{
							SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
							{
								{ "EventType", "Usage" },
								{
									"Message",
									"Region match: " + value
								}
							});
							uri = "https://" + value + ".delve.office.com/";
						}
						else
						{
							SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
							{
								{ "EventType", "Usage" },
								{
									"Message",
									"No region matching label: " + text
								}
							});
							uri = "https://delve.office.com/";
						}
					}
				}
				catch (Exception ex)
				{
					SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
					{
						{ "EventType", "Usage" },
						{
							"Message",
							"Exception during redirect: " + ex.ToString()
						}
					});
					uri = "https://delve.office.com/";
				}
			}
			UriBuilder uriBuilder = new UriBuilder(uri);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(((Page)this).Request.Url.Query);
			nameValueCollection["spocorrelationid"] = ULS.CorrelationGet().ToString();
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebRedirectToAzureMove))
			{
				nameValueCollection["disableSWAP"] = "true";
			}
			DelveUtils.TryGetAadObjectId(userProfile.Value, out CurrentUserAadObjectId);
			try
			{
				nameValueCollection["redirectUserId"] = CurrentUserAadObjectId.ToString();
				nameValueCollection["redirectOrgId"] = ((object)SPContext.Current.SiteSubscription.Id).ToString();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22316003u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ex2.GetType().ToString());
			}
			uriBuilder.Query = nameValueCollection.ToString();
			string text2 = "NotDetermined";
			try
			{
				string userAgent = HttpContext.Current.Request.UserAgent;
				JsonSerializerSettings val = new JsonSerializerSettings();
				val.StringEscapeHandling = (StringEscapeHandling)1;
				text2 = JsonConvert.SerializeObject((object)userAgent, val);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(22335651u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ex3.GetType().ToString());
			}
			ULS.SendTraceTag(8459091u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Redirecting to new delve URL.");
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "information" },
				{
					"Message",
					$"RedirectToOLS#{{\"SPOCorrelationId\":\"{ULS.CorrelationGet()}\",\"userAAdObjectId\":\"{CurrentUserAadObjectId}\",\"uriHost\":\"{uriBuilder.Host}\",\"userAgent\":{text2}}}"
				}
			});
			pageMonitor.Success();
			((Page)this).Response.Redirect(uriBuilder.Uri.ToString());
		}
		else if ((MobileUtils.IsAndroidAppPromoEnabled() && MobileUtils.IsSupportedAndroidMobileRequest(((Page)this).Request)) || (MobileUtils.IsIOSAppPromoEnabled() && MobileUtils.IsSupportedIOSMobileRequest(((Page)this).Request)))
		{
			if (((UnsecuredLayoutsPageBase)this).Site == null)
			{
				pageMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8394257u), "Site is null");
			}
			else if (!MobileUtils.RedirectCookieOrRequestParamSetToTNarrow(((Page)this).Request))
			{
				pageMonitor.Success();
				((Page)this).Response.Redirect(MobileUtils.GetLayoutsFullPath(((UnsecuredLayoutsPageBase)this).Site, "DelveAppPromo.aspx"));
			}
		}
		((LayoutsPageBase)this).OnPreInit(e);
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["uid"]))
		{
			HandleAadObjectIdRequest();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-OnInit-FlightCheck", TaggingUtilities.ReserveTag(6636384u), TaggingUtilities.ReserveTag(6636385u), TaggingUtilities.ReserveTag(6636386u), (SPLogType)0);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		bool flag = false;
		try
		{
			isHeartbeatUser = XamHeartbeatUserHelper.IsCurrentUserXamHeartbeatUser();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175704u), ex);
			throw;
		}
		try
		{
			flag = IsCurrentUserExternalUser();
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175705u), ex2);
			throw;
		}
		if (isHeartbeatUser)
		{
			ULS.SendTraceTag(7209297u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "User is identified as XamHb user");
		}
		else if (flag)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8419298u), "External user - HandleAccessDenied");
			ULS.SendTraceTag(8397579u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "User is identified external user");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		else if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWeb))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6636387u), "PulseWeb flight not enabled - HandleAccessDenied");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		try
		{
			StartDelveQueries();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(7688404u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex3.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7431069u), ex3);
		}
		try
		{
			StartDelveAvailabilityQuery();
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(7872649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex4.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7872650u), ex4);
		}
		sPReliabilityMonitor.Success();
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("OnPreRender", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-OnPreRender", TaggingUtilities.ReserveTag(6636416u), TaggingUtilities.ReserveTag(6636417u), TaggingUtilities.ReserveTag(6636418u), (SPLogType)0);
			((Control)(object)this).Page.Header.Title = "Delve";
			try
			{
				AddBrowserCompatibilityScript();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175706u), ex);
				throw;
			}
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebTNarrow);
			if (IsMobile)
			{
				SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
				{
					{ "EventType", "usage" },
					{
						"Message",
						$"ClientType#{{\"Mobile\":true,UserAgent:\"{HttpContext.Current.Request.UserAgent}\",\"details\":{{}}}}"
					}
				});
				if (flag)
				{
					HtmlMeta htmlMeta = new HtmlMeta();
					htmlMeta.Name = "viewport";
					htmlMeta.Content = "user-scalable=0, width=device-width, initial-scale=1.0, maximum-scale=1.0";
					((Control)(object)this).Page.Header.Controls.Add(htmlMeta);
				}
			}
			else
			{
				SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
				{
					{ "EventType", "usage" },
					{
						"Message",
						$"ClientType#{{\"Mobile\":false,\"details\":{{}}}}"
					}
				});
			}
			try
			{
				DelveUtils.TryGetAadObjectId(userProfile.Value, out CurrentUserAadObjectId);
				CurrentDelveUserCrossPlatformId = DelveUtils.GetDelveUserCrossPlatformId(CurrentUserAadObjectId);
				AddPreCultureFlushPulseScriptsToPage();
				flushingContainer.Controls.Add(new FlushingControl(WritePostCultureFlushContent));
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175707u), ex2);
				throw;
			}
			AddQueryOnServerControls();
			if (IsDelveAvailabilityFlightEnabled())
			{
				availabilityContainer.Controls.Add(IsFeatureAvailabilityCheckFlightEnabled() ? new FlushingControl(WaitForFeatureAvailabilityResult) : new FlushingControl(WaitForDelveAvailabilityResult));
			}
			sPReliabilityMonitor.Success();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool CheckMySiteHasBeenProvisionedAndUserHasRootSiteApiPermissions()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool result = false;
		try
		{
			if (userProfile.Value != null && userProfile.Value.PersonalSite != null)
			{
				SPSiteSubscriptionSiteCollection sites = SPContext.Current.SiteSubscription.Sites;
				SPSite val = ((IEnumerable<SPSite>)sites).First((SPSite s) => ((object)s.ServerRelativePath).ToString() == "/" && s.Url.IndexOf("fundamental_donotdelete_", 0, StringComparison.InvariantCultureIgnoreCase) == -1);
				if (((SPSecurableObject)val.RootWeb).DoesUserHavePermissions((SPBasePermissions)137438953472L))
				{
					result = true;
				}
				else
				{
					ULS.SendTraceTag(20730657u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "UseRemoteAPIs permission missing on Root Site");
				}
			}
			else
			{
				ULS.SendTraceTag(20730658u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No MySite has been provisioned");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20730659u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Exception during checks: [{0}]", ex.Message);
		}
		ULS.SendTraceTag(20730688u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Checking for MySite status and Root Site API access took: {0}ms", stopwatch.ElapsedMilliseconds);
		return result;
	}

	private void HandleAadObjectIdRequest()
	{
		string text = string.Empty;
		bool flag = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Pulse-AadObjectID-Navigation", TaggingUtilities.ReserveTag(8261769u), TaggingUtilities.ReserveTag(8261770u), TaggingUtilities.ReserveTag(8261771u), (SPLogType)0))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (((Page)this).Request.QueryString["origin"] != null && Guid.TryParse(((Page)this).Request.QueryString["origin"], out var result))
			{
				dictionary.Add("TrackingGuid", result);
			}
			if (Guid.TryParse(((Page)this).Request.QueryString["uid"], out var result2))
			{
				dictionary.Add("AadObjectID", result2);
				try
				{
					Microsoft.Office.Server.Search.REST.SearchService searchService = new Microsoft.Office.Server.Search.REST.SearchService();
					string querytext = $"AadObjectID:{result2}";
					string selectProperties = "UserName";
					SearchResult results = searchService.Query(querytext, null, enableInterleaving: true, LocalPeopleSourceGuid, null, 0, 10, 0, selectProperties, -1, null, null, null, null, enableStemming: true, trimDuplicates: true, 15000, enableNicknames: false, enablePhonetic: false, enableFQL: false, null, bypassResultTypes: true, processBestBets: true, "PulseWebAadObjectIDNavigation", default(Guid), null, null, 0L);
					string userNameFromSearchResultOrDefault = GetUserNameFromSearchResultOrDefault(results);
					if (userNameFromSearchResultOrDefault != null)
					{
						text = $"{((Page)this).Request.Url.AbsolutePath}?p={userNameFromSearchResultOrDefault}";
						foreach (string key in ((Page)this).Request.QueryString.Keys)
						{
							if (!key.Equals("uid"))
							{
								text = $"{text}&{key}={((Page)this).Request.QueryString[key]}";
							}
						}
						dictionary.Add("UserName", userNameFromSearchResultOrDefault);
						dictionary.Add("RedirectUrl", text);
						flag = true;
						sPReliabilityMonitor.Success();
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261773u), "User not found by aadObjectID", dictionary);
						ULS.SendTraceTag(8261774u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "No user with AadObjectID: {0}", result2);
					}
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261775u), ex, dictionary);
					ULS.SendTraceTag(8261776u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Exception while querying for user with AadObjectID {0} - {1}", result2, ex.GetType());
				}
			}
			else
			{
				dictionary.Add("Parameter", ((Page)this).Request.QueryString["uid"]);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261777u), "Given uid value is not a valid GUID", dictionary);
				ULS.SendTraceTag(8261778u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Invalid parameter specified: {0}:{1}", "uid", ((Page)this).Request.QueryString["uid"]);
			}
		}
		if (flag)
		{
			((Page)this).Response.Redirect(text);
		}
	}

	private string GetUserNameFromSearchResultOrDefault(SearchResult results)
	{
		if (results != null && results.PrimaryQueryResult != null && results.PrimaryQueryResult.RelevantResults != null && results.PrimaryQueryResult.RelevantResults.Table != null && results.PrimaryQueryResult.RelevantResults.Table.Rows != null && results.PrimaryQueryResult.RelevantResults.Table.Rows.Count > 0)
		{
			string text = results.PrimaryQueryResult.RelevantResults.Table.Rows[0]["UserName"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return null;
	}

	private void AddPreCultureFlushPulseScriptsToPage()
	{
		AddExternalJsToControl(resourceCatalog.Value.GetResourceUrl("pulseprereqs", CultureInfo.InvariantCulture, ((Control)(object)this).Page), preCultureFlushScripts);
		AddExternalJsToControl(resourceCatalog.Value.GetResourceUrl("pulse", CultureInfo.InvariantCulture, ((Control)(object)this).Page), preCultureFlushScripts);
		AddExternalJsToControl(resourceCatalog.Value.GetResourceUrl("pulsemvvmonly", CultureInfo.InvariantCulture, ((Control)(object)this).Page), preCultureFlushScripts);
		AddAppInsightsScript();
	}

	private void WritePostCultureFlushContent()
	{
		AddExternalJsToControl(resourceCatalog.Value.GetResourceUrl("pulsestrings", culture.Value, ((Control)(object)this).Page), postCultureFlushScripts);
		AddConfigurationControl();
	}

	private void AddSharePointJsToHead(string url)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		ControlCollection controls = head.Controls;
		ScriptLink val = new ScriptLink();
		val.Language = "javascript";
		val.Defer = false;
		val.Name = url;
		val.Localizable = false;
		controls.Add((Control)(object)val);
	}

	private void AddExternalJsToControl(string url, Control c)
	{
		c.Controls.Add(new LiteralControl
		{
			Text = "<script src='" + SPHttpUtility.HtmlUrlAttributeEncode(url) + "'></script>"
		});
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
		if (IsQueryOnServerEnabled())
		{
			writer.Flush();
			HttpContext.Current.Response.Flush();
			queryResultControl.WaitTillFinished();
		}
	}

	private void AddQueryOnServerControls()
	{
		if (IsQueryOnServerEnabled())
		{
			((Control)(object)this).Page.Controls.Add(queryResultControl);
		}
	}

	internal static string[] GetActiveFlights()
	{
		IEnumerable<string> source = from item in pulseFlights
			where VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, item.Key)
			select item.Value;
		return source.ToArray();
	}

	private void AddUserData(Dictionary<string, object> clientData)
	{
		if (((UnsecuredLayoutsPageBase)this).Web != null)
		{
			if (((UnsecuredLayoutsPageBase)this).Web.CurrentUser != null)
			{
				clientData.Add("userId", ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.SystemUserKey);
				clientData.Add("userDisplayName", ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).Name);
				return;
			}
			ULS.SendTraceTag(19756488u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "this.Web.CurrentUser is null when getting userId in AddConfigurationControl");
			throw new NullReferenceException();
		}
		ULS.SendTraceTag(19756489u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "this.Web is null when getting userId in AddConfigurationControl");
		throw new NullReferenceException();
	}

	private void AddConfigurationControl()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("AddConfigurationControl", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-AddConfigurationControl", TaggingUtilities.ReserveTag(6650012u), TaggingUtilities.ReserveTag(6650013u), TaggingUtilities.ReserveTag(6650014u), (SPLogType)0);
			CultureInfo cultureInfo = null;
			CultureInfo cultureInfo2 = null;
			int? calendarType = null;
			DateTimeFormatInfo dateTimeFormatInfo = null;
			try
			{
				cultureInfo = culture.Value;
				cultureInfo2 = cultureInfo;
				bool? regionalSettingValue = GetRegionalSettingValue<bool?>("SPS-RegionalSettings-FollowWeb");
				dateTimeFormatInfo = (DateTimeFormatInfo)cultureInfo.DateTimeFormat.Clone();
				if (regionalSettingValue != true)
				{
					int? regionalSettingValue2 = GetRegionalSettingValue<int?>("SPS-Locale");
					calendarType = GetRegionalSettingValue<int?>("SPS-CalendarType");
					bool? regionalSettingValue3 = GetRegionalSettingValue<bool?>("SPS-Time24");
					if (regionalSettingValue2.HasValue)
					{
						cultureInfo2 = new CultureInfo(regionalSettingValue2.Value);
						dateTimeFormatInfo = (DateTimeFormatInfo)cultureInfo2.DateTimeFormat.Clone();
						if (regionalSettingValue3.HasValue && regionalSettingValue3 == true)
						{
							dateTimeFormatInfo.ShortTimePattern = ReplaceWith24HourClock(dateTimeFormatInfo.ShortTimePattern);
						}
						else if (!dateTimeFormatInfo.ShortTimePattern.Contains("t"))
						{
							dateTimeFormatInfo.ShortTimePattern = dateTimeFormatInfo.ShortTimePattern.Replace("H", "h") + " tt";
						}
					}
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175708u), ex);
				throw;
			}
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("script");
			htmlGenericControl.Attributes["type"] = "text/javascript";
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				try
				{
					if (userProfile.Value != null)
					{
						using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("DelveMeAspx-GetUserDataFromUPA", TaggingUtilities.ReserveTag(20305309u), TaggingUtilities.ReserveTag(20305310u), TaggingUtilities.ReserveTag(20305311u), (SPLogType)0);
						ProfileValueCollectionBase profileValueCollection = userProfile.Value.GetProfileValueCollection("PreferredName");
						if (profileValueCollection != null && !string.IsNullOrWhiteSpace(profileValueCollection.Value as string))
						{
							dictionary.Add("userDisplayName", profileValueCollection.Value);
							sPReliabilityMonitor2.Success();
						}
						else
						{
							sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(20305312u), "Profile Value Collection is null when getting userId and displayname from userprofile in AddConfigurationControl");
							AddUserData(dictionary);
						}
					}
					else
					{
						ULS.SendTraceTag(20305313u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "this.userProfile.Value is null when getting userId and displayname in AddConfigurationControl");
						AddUserData(dictionary);
					}
					dictionary.Add("userEmail", DelveUtils.GetUserName());
					dictionary.Add("userAadObjectId", CurrentUserAadObjectId);
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175709u), ex2);
					throw;
				}
				try
				{
					dictionary.Add("activeFlights", GetActiveFlights());
					dictionary.Add("isMobile", IsMobile);
					dictionary.Add("correlationId", ULS.CorrelationGet());
					dictionary.Add("currentCulture", new CultureInfoWrapper
					{
						name = cultureInfo.Name,
						lcid = cultureInfo.LCID,
						dateTimeFormat = dateTimeFormatInfo,
						numberFormat = cultureInfo2.NumberFormat,
						calendarType = calendarType
					});
					dictionary.Add("isRTL", cultureInfo.TextInfo.IsRightToLeft);
					dictionary.Add("isUserOptedOut", !IsGraphEnabledForCurrentUser);
				}
				catch (Exception ex3)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175710u), ex3);
					throw;
				}
				try
				{
					dictionary.Add("userProfileFlags", DelveSettings.GetFlags(userProfile.Value));
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(7688409u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex4.GetType().ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6650015u), ex4);
					SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
					{
						{ "EventType", "Availability" },
						{
							"Message",
							"Failed to load user profile flags " + ex4.GetType()
						}
					});
					ULS.SendTraceTag(6588486u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unable to read Delve flags, exception: {0}", ex4.GetType());
				}
				try
				{
					dictionary.Add("isYammerEnabled", YammerSwitch.IsEnabled);
				}
				catch (Exception ex5)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175711u), ex5);
					throw;
				}
				bool flag = true;
				dictionary.Add("isBlogEnabled", flag);
				dictionary.Add("isLoggingDisabled", IsClientLoggingDisabled());
				try
				{
					dictionary.Add("pulsePeopleMRU", DelveSettings.GetPulseMRUPeople(userProfile.Value));
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(7688410u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex6.GetType().ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6898378u), ex6);
				}
				try
				{
					dictionary.Add("farmId", GetContentFarmId());
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(18990305u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex7.ToString());
				}
				dictionary.Add("rcFiles", resourceCatalog.Value.GetResourceMap(new string[7] { "pulse", "praise", "shell(15|g[12])core(min|).*css", "shell(15|g[12])plus.*css", "shellplus(15|g[12])[mwn]", "shellcore(min|)(15|g[12])(nomvvm|).*", "shell(15|g[12])strings" }, true, cultureInfo, ((Control)(object)this).Page));
				dictionary.Add("useShellLoader", true);
				dictionary.Add("bypassPulseLoad", true);
				try
				{
					dictionary.Add("oneDriveUrl", GetUserPersonalUrl());
				}
				catch (Exception ex8)
				{
					ULS.SendTraceTag(8717649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex8.GetType().ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8717650u), ex8);
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebMonitoringNextGen))
				{
					dictionary.Add("spoEnvironment", spoEnvironment.Value.ToString());
				}
				if (!SPKillSwitch.IsActivated(new Guid("a0489c2c-7b84-4c26-a19b-8c6a9ce009e6"), "07/28/2016", "sharePointRootUrl in g_configData"))
				{
					dictionary.Add("sharePointRootUrl", GetSharePointRootUrl(SPServiceContext.Current));
				}
				try
				{
					InitializeQueryOnServer(dictionary);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "var g_configData = {0};", new object[1] { new JavaScriptSerializer().Serialize(dictionary) });
					if (cultureInfo.TextInfo.IsRightToLeft)
					{
						stringBuilder.Append("document.documentElement.dir = 'rtl';");
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "document.documentElement.lang = '{0}';", new object[1] { cultureInfo.Name });
					htmlGenericControl.InnerHtml = stringBuilder.ToString();
					configScript.Controls.Add(htmlGenericControl);
					LogUserInfo(cultureInfo.Name);
				}
				catch (Exception ex9)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175713u), ex9);
					throw;
				}
			}
			catch (Exception ex10)
			{
				ULS.SendTraceTag(7688411u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex10.GetType().ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6650016u), ex10);
				throw;
			}
			finally
			{
				htmlGenericControl.Dispose();
			}
			sPReliabilityMonitor.Success();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void StartDelveQueries()
	{
		if (IsQueryOnServerEnabled())
		{
			queryResultControl = new QueryResultControl(2);
			cardsQuery = new CardsQuery(((UnsecuredLayoutsPageBase)this).Site, queryResultControl);
			cardsQuery.ExecuteQuery();
			personsQuery = new PersonsQuery(((UnsecuredLayoutsPageBase)this).Site, queryResultControl);
			personsQuery.ExecuteQuery();
		}
	}

	private static int GetContentFarmId()
	{
		return SPFarm.Local.InitializationSettings.GetValue<int>("GridFarmId");
	}

	internal void InitializeQueryOnServer(IDictionary<string, object> clientData)
	{
		if (IsQueryOnServerEnabled())
		{
			clientData["serverQueryData"] = QueryResultControl.GetServerQueryHashes(cardsQuery, personsQuery);
		}
	}

	private CultureInfo GetUserCultureInfo()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetUserCultureInfo", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-GetUserCultureInfo", TaggingUtilities.ReserveTag(9175714u), TaggingUtilities.ReserveTag(9175715u), TaggingUtilities.ReserveTag(9175744u), (SPLogType)0);
			string[] array = null;
			try
			{
				array = GetUserPreferredLanguages();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175745u), ex);
				throw;
			}
			if (array.Length == 0)
			{
				if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Site.RootWeb == null || SPContext.Current.Site.RootWeb.UICulture == null)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9175746u), "A part of SPContext.Current.Site.RootWeb.UICulture is NULL. Returning default language.");
					return new CultureInfo("en-US");
				}
				CultureInfo uICulture = SPContext.Current.Site.RootWeb.UICulture;
				array = new string[1] { uICulture.Name };
			}
			string empty = string.Empty;
			if (!SPLanguageSettings.TryDetermineLanguage(pulseWebSupportedLanguages, array, ref empty))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9175747u), "Returning default language");
				return new CultureInfo("en-US");
			}
			sPReliabilityMonitor.Success();
			return CultureInfo.GetCultureInfo(empty);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal string[] GetUserPreferredLanguages()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetUserPreferredLanguages", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (userProfile.Value != null)
			{
				ProfileValueCollectionBase profileValueCollection = userProfile.Value.GetProfileValueCollection("SPS-MUILanguages");
				if (profileValueCollection != null && !string.IsNullOrWhiteSpace(profileValueCollection.Value as string))
				{
					return ((string)profileValueCollection.Value).Split(',');
				}
			}
		}
		catch (Exception ex)
		{
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "Availability" },
				{
					"Message",
					$"Failed to load user's preferred languages#{{\"Error:\"\"{ex.GetType()}\",\"details\":{{}}}}"
				}
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return new string[0];
	}

	internal void LogUserInfo(string bestMatchingLanguage)
	{
		if (string.IsNullOrEmpty(bestMatchingLanguage))
		{
			bestMatchingLanguage = "en-US";
		}
		string text = string.Join(",", from item in pulseFlights
			where VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, item.Key)
			select string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { item.Value }));
		string[] userPreferredLanguages = GetUserPreferredLanguages();
		string text2 = string.Join(",", userPreferredLanguages);
		string value = string.Format(CultureInfo.InvariantCulture, "UserInfo#{{\"Flights\":\"{0}\",\"PrefLangs\":\"{1}\",\"matchingLangs\":\"{2}\",\"Browser\":\"{3}\",\"BrowserVersion\":\"{4}\",\"details\":{{}}}}", text, text2, bestMatchingLanguage, HttpContext.Current.Request.Browser.Browser, HttpContext.Current.Request.Browser.Version);
		SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
		{
			{ "EventType", "Usage" },
			{ "Message", value }
		});
	}

	private UserProfile GetCurrentUserProfile()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Fetching User Profile", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			UserProfile userProfile = null;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-GetCurrentUserProfile", TaggingUtilities.ReserveTag(7872651u), TaggingUtilities.ReserveTag(7872652u), TaggingUtilities.ReserveTag(7872653u), (SPLogType)0))
			{
				try
				{
					ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
					userProfile = profileLoader.GetUserProfile();
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7872654u), ex);
					throw;
				}
				if (userProfile == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7872655u), "User Profile is null");
					return null;
				}
				sPReliabilityMonitor.Success();
			}
			return userProfile;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetUserPersonalUrl()
	{
		UserProfile value = userProfile.Value;
		string result = string.Empty;
		if (value != null && null != value.PersonalUrl)
		{
			result = value.PersonalUrl.ToString();
		}
		return result;
	}

	private static bool GetGraphEnabledValueFromUserProfile(UserProfile userProfile)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-GetGraphEnabledValueFromUserProfile", TaggingUtilities.ReserveTag(7608281u), TaggingUtilities.ReserveTag(7608282u), TaggingUtilities.ReserveTag(7608283u), (SPLogType)0);
		try
		{
			if (userProfile != null)
			{
				ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("OfficeGraphEnabled");
				if (profileValueCollection != null && profileValueCollection[0] != null)
				{
					sPReliabilityMonitor.Success();
					return (bool)profileValueCollection[0];
				}
			}
			ULS.SendTraceTag(7688412u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Null UserProfile passed to GetGraphEnabledValueFromUserProfile");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7608284u), "Null UserProfile passed to GetGraphEnabledValueFromUserProfile");
			return defaultOptInAndOutStatus;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7688413u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7608285u), ex);
			throw;
		}
	}

	[WebMethod]
	public static bool GetGraphEnabledForCurrentUser()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-GetGraphEnabledForCurrentUser", TaggingUtilities.ReserveTag(7608286u), TaggingUtilities.ReserveTag(7608287u), TaggingUtilities.ReserveTag(7608288u), (SPLogType)0);
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(7688414u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unauthorized access to GetGraphEnabledForCurrentUser Web method");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7608289u), "Unauthorized access to GetGraphEnabledForCurrentUser Web method");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
		{
			{ "EventType", "Usage" },
			{ "Message", "Read OfficeGraphEnabled setting using PageMethods" }
		});
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			UserProfile userProfile = profileLoader.GetUserProfile();
			sPReliabilityMonitor.Success();
			return GetGraphEnabledValueFromUserProfile(userProfile);
		}
		catch (Exception ex)
		{
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "Availability" },
				{
					"Message",
					"Failed to read user's OfficeGraphEnabled setting using PageMethods: " + ex.GetType()
				}
			});
			ULS.SendTraceTag(7688415u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7608290u), ex);
			throw;
		}
	}

	[WebMethod]
	public static string Test_2c62117f_3fdc_452c_99df_5bf5a8e71e80(string urlPart, string appId, int elevateMode, string backEndCookie1Name, string backEndCookie1Value, string backEndCookie2Name, string backEndCookie2Value, string backEndCookie3Name, string backEndCookie3Value, string acceptHeader, string referer, string acceptLanguage, string acceptUserAgent, string origin, bool keepLive)
	{
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		string text = "Test_2c62117f_3fdc_452c_99df_5bf5a8e71e80";
		StringBuilder stringBuilder = new StringBuilder();
		if (string.IsNullOrEmpty(appId))
		{
			appId = "00000002-0000-0ff1-ce00-000000000000";
		}
		string output = string.Format(CultureInfo.InvariantCulture, "{0} urlPart:{1} appId:{2} elevate:{3} backendCookie1Name:{4} backendCookie1:{5} backendCookie2Name:{6} backendCookie2:{7} backendCookie3Name:{8} backendCookie3:{9} acceptHeader:{10} referer:{11} acceptLanguage:{12} acceptUserAgent:{13} origin:{14} keepLive:{15}", text, urlPart, appId, elevateMode, backEndCookie1Name, string.IsNullOrEmpty(backEndCookie1Value) ? "empty" : "notempty", backEndCookie2Name, string.IsNullOrEmpty(backEndCookie2Value) ? "empty" : "notempty", backEndCookie3Name, string.IsNullOrEmpty(backEndCookie3Value) ? "empty" : "notempty", acceptHeader, referer, acceptLanguage, acceptUserAgent, origin, keepLive);
		ULS.SendTraceTag(7120785u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, output);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		HttpWebRequest httpWebRequest = null;
		string realm = ExchangeUtility.GetRealm(SPServiceContext.Current);
		try
		{
			CodeToRunElevated val = null;
			CodeToRunElevated val2 = null;
			string text2 = string.Format(CultureInfo.InvariantCulture, "https://sdfpilot.outlook.com/{0}", new object[1] { urlPart });
			httpWebRequest = (HttpWebRequest)WebRequest.Create(text2);
			httpWebRequest.Method = "GET";
			httpWebRequest.Timeout = 60000;
			SPOAuth2BearerCredentials tenantCredentials = null;
			switch (elevateMode)
			{
			case 0:
				tenantCredentials = SPOAuth2BearerCredentials.Create(appId, realm);
				break;
			case 1:
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						tenantCredentials = SPOAuth2BearerCredentials.Create(appId, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				break;
			case 2:
				tenantCredentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, (string)null, realm);
				break;
			case 3:
				if (val2 == null)
				{
					val2 = (CodeToRunElevated)delegate
					{
						tenantCredentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, (string)null, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val2);
				break;
			}
			httpWebRequest.Credentials = (ICredentials)tenantCredentials;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			httpWebRequest.Headers["client-request-id"] = ULS.CorrelationGetVisibleID().ToString();
			if (httpWebRequest.CookieContainer == null)
			{
				httpWebRequest.CookieContainer = new CookieContainer();
			}
			if (!string.IsNullOrEmpty(backEndCookie1Name) && !string.IsNullOrEmpty(backEndCookie1Value))
			{
				httpWebRequest.CookieContainer.Add(new Uri(text2), new Cookie(backEndCookie1Name, backEndCookie1Value));
			}
			if (!string.IsNullOrEmpty(backEndCookie2Name) && !string.IsNullOrEmpty(backEndCookie2Value))
			{
				httpWebRequest.CookieContainer.Add(new Uri(text2), new Cookie(backEndCookie2Name, backEndCookie2Value));
			}
			if (!string.IsNullOrEmpty(backEndCookie3Name) && !string.IsNullOrEmpty(backEndCookie3Value))
			{
				httpWebRequest.CookieContainer.Add(new Uri(text2), new Cookie(backEndCookie3Name, backEndCookie3Value));
			}
			httpWebRequest.Accept = (string.IsNullOrEmpty(acceptHeader) ? "*/*" : acceptHeader);
			if (!string.IsNullOrEmpty(referer))
			{
				httpWebRequest.Referer = referer;
			}
			if (!string.IsNullOrEmpty(acceptLanguage))
			{
				httpWebRequest.Headers["Accept-Language"] = acceptLanguage;
			}
			if (!string.IsNullOrEmpty(acceptUserAgent))
			{
				httpWebRequest.UserAgent = acceptUserAgent;
			}
			if (!string.IsNullOrEmpty(origin))
			{
				httpWebRequest.Headers["Origin"] = origin;
			}
			if (keepLive)
			{
				httpWebRequest.Connection = "Keep-Alive";
			}
			output = string.Format(CultureInfo.InvariantCulture, "{0} Webrequest setup completed. timeTaken:{1}ms", new object[2] { text, stopwatch.ElapsedMilliseconds });
			ULS.SendTraceTag(7120786u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, output);
			stringBuilder.AppendLine(output);
		}
		catch (Exception ex)
		{
			output = string.Format(CultureInfo.InvariantCulture, "{0} WebRequest setup exception:{1} timeTaken:{2}ms", new object[3] { text, ex, stopwatch.ElapsedMilliseconds });
			ULS.SendTraceTag(7120787u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, output);
			throw;
		}
		finally
		{
			stopwatch.Reset();
		}
		HttpWebResponse httpWebResponse = null;
		try
		{
			stopwatch.Start();
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			output = string.Format(CultureInfo.InvariantCulture, "{0} Web request completed. HTTP statusCode:{1}, executionTime:{2}ms", new object[3] { text, httpWebResponse.StatusCode, stopwatch.ElapsedMilliseconds });
			ULS.SendTraceTag(7120788u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, output);
			stringBuilder.AppendLine(output);
		}
		catch (WebException ex2)
		{
			output = string.Format(CultureInfo.InvariantCulture, "{0} Web exception when getting the response. executionTime:{1}ms, responseStatusCode:{2}, exception:{3}", text, stopwatch.ElapsedMilliseconds, (httpWebResponse != null) ? httpWebResponse.StatusCode.ToString() : string.Empty, ex2);
			ULS.SendTraceTag(7156233u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, output);
			if (ex2.Response != null)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} Exception response Headers...", new object[1] { text }));
				if (ex2.Response.Headers != null && ex2.Response.Headers.AllKeys != null)
				{
					string[] allKeys = ex2.Response.Headers.AllKeys;
					foreach (string text3 in allKeys)
					{
						stringBuilder2.AppendLine(string.Format(CultureInfo.InvariantCulture, "Key:{0} value:{1}", new object[2]
						{
							text3,
							ex2.Response.Headers[text3]
						}));
					}
				}
				ULS.SendTraceTag(7156234u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, stringBuilder2.ToString());
				stringBuilder2.Clear();
				stringBuilder2.AppendLine("Exception response...");
				using (StreamReader streamReader = new StreamReader(ex2.Response.GetResponseStream()))
				{
					stringBuilder2.AppendLine(streamReader.ReadToEnd());
				}
				ULS.SendTraceTag(7156235u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, stringBuilder2.ToString());
			}
			throw;
		}
		catch (Exception ex3)
		{
			output = string.Format(CultureInfo.InvariantCulture, "{0} Exception when getting the response. executionTime:{1}ms, exception:{2}", new object[3]
			{
				text,
				stopwatch.ElapsedMilliseconds,
				ex3.GetType()
			});
			ULS.SendTraceTag(7120790u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, output);
			throw;
		}
		finally
		{
			stopwatch.Reset();
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		stopwatch.Start();
		stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} Response Headers...", new object[1] { text }));
		int num2 = 0;
		if (httpWebResponse.Headers != null && httpWebResponse.Headers.AllKeys != null)
		{
			string[] allKeys2 = httpWebResponse.Headers.AllKeys;
			foreach (string text4 in allKeys2)
			{
				if (text4 == "Content-Length")
				{
					try
					{
						num2 = Convert.ToInt32(httpWebResponse.Headers[text4]);
						stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, " ## Content-Length:{0}", new object[1] { num2 }));
					}
					catch (FormatException)
					{
						stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, " ## Failed to read content-length from value:{0}", new object[2]
						{
							text4,
							httpWebResponse.Headers[text4]
						}));
					}
				}
				stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, " ## Key:{0} value:{1}", new object[2]
				{
					text4,
					httpWebResponse.Headers[text4]
				}));
			}
		}
		stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, "## timeToReadHeaders:{0}ms", new object[1] { stopwatch.ElapsedMilliseconds }));
		ULS.SendTraceTag(7156236u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, stringBuilder3.ToString());
		stringBuilder.Append(stringBuilder3);
		if (httpWebResponse != null)
		{
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder3.AppendLine(string.Format(CultureInfo.InvariantCulture, "## Response, content-size:{0}", new object[1] { num2 }));
			using (Stream stream = httpWebResponse.GetResponseStream())
			{
				int num4 = num2;
				if (num4 > 0 && num4 < 5242880)
				{
					byte[] array = new byte[num4];
					int num5 = 0;
					while (num4 > 0)
					{
						int num6 = stream.Read(array, num5, num4);
						if (num6 <= 0)
						{
							break;
						}
						num5 += num6;
						num4 -= num6;
					}
					stringBuilder4.AppendLine(Convert.ToBase64String(array, 0, num5));
				}
			}
			stringBuilder4.AppendLine(string.Format(CultureInfo.InvariantCulture, " ## timeToReadResponse:{0}ms", new object[1] { stopwatch.ElapsedMilliseconds }));
			ULS.SendTraceTag(7156237u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, stringBuilder4.ToString());
			stringBuilder.Append(stringBuilder4);
		}
		stopwatch.Stop();
		return stringBuilder.ToString();
	}

	internal static bool IsQueryOnServerEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveExecuteQueryOnServer);
	}

	internal static bool IsDelveAvailabilityFlightEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAvailability);
	}

	internal static bool IsFeatureAvailabilityCheckFlightEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFeatureAvailabilityCheckResponse);
	}

	internal bool IsClientLoggingDisabled()
	{
		if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "rc_adc"))
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebResourceCatalogAllowAzure);
		}
		return false;
	}

	[ScriptMethod(ResponseFormat = ResponseFormat.Json)]
	[WebMethod]
	public static int SetGraphEnabledForCurrentUser(bool enabled)
	{
		int result = 0;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-SetGraphEnabledForCurrentUser", TaggingUtilities.ReserveTag(7608291u), TaggingUtilities.ReserveTag(7608320u), TaggingUtilities.ReserveTag(7608321u), (SPLogType)0);
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(7688416u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unauthorized access to SetGraphEnabledForCurrentUser Web method");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7608322u), "Unauthorized access to SetGraphEnabledForCurrentUser Web method");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
		{
			{ "EventType", "Usage" },
			{
				"Message",
				"Set OfficeGraphEnabled using PageMethods: " + enabled
			}
		});
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			UserProfile userProfile = profileLoader.GetUserProfile();
			bool graphEnabledValueFromUserProfile = GetGraphEnabledValueFromUserProfile(userProfile);
			if (graphEnabledValueFromUserProfile != enabled)
			{
				ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("OfficeGraphEnabled");
				profileValueCollection.Value = enabled;
				userProfile.Commit();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7688417u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7608323u), ex);
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "Availability" },
				{
					"Message",
					"Failed to set user's OfficeGraphEnabled setting using PageMethods: " + ex.GetType()
				}
			});
			throw;
		}
		sPReliabilityMonitor.Success();
		return result;
	}

	[WebMethod]
	public static void SaveSettingsFlags(int flags)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-SaveSettingsFlags", TaggingUtilities.ReserveTag(7991955u), TaggingUtilities.ReserveTag(7991956u), TaggingUtilities.ReserveTag(7991957u), (SPLogType)0);
		if (!SPUtility.ValidateFormDigest())
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7991958u), "Unauthorized access to SaveSettingsFlags Web method");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			UserProfile userProfile = profileLoader.GetUserProfile();
			DelveSettings.SaveFlags(userProfile, flags);
		}
		catch (Exception ex)
		{
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "Availability" },
				{
					"Message",
					"Failed to update settings flag: " + ex.GetType()
				}
			});
			ULS.SendTraceTag(6588487u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unable to save Delve flags, exception: {0}", ex.GetType());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7991959u), ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	[WebMethod]
	public static void AddToPersonMru(PulsePersonMRU person)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-AddToPersonMru", TaggingUtilities.ReserveTag(6694804u), TaggingUtilities.ReserveTag(6694805u), TaggingUtilities.ReserveTag(6694806u), (SPLogType)0);
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(7688418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unauthorized access to AddToPersonMru Web method");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6694807u), "Unauthorized access to AddToPersonMru Web method");
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (person == null)
		{
			ULS.SendTraceTag(7688419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Person to set as top MRU is null");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6694808u), "Person to set as top MRU is null");
			throw new ArgumentNullException("Person to set as top MRU is null");
		}
		UserProfile userProfile = null;
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			userProfile = profileLoader.GetUserProfile();
		}
		catch (Exception)
		{
			ULS.SendTraceTag(7688448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Exception initializing UserProfile");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6898379u), "Exception initializing UserProfile");
		}
		string text = null;
		try
		{
			text = DelveSettings.GetPulseMRUPeople(userProfile);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7688449u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex2.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6898380u), ex2);
			throw;
		}
		List<PulsePersonMRU> list = new List<PulsePersonMRU>();
		try
		{
			if (!string.IsNullOrEmpty(text))
			{
				MemoryStream memoryStream = new MemoryStream(Encoding.Unicode.GetBytes(text));
				memoryStream.Position = 0L;
				using MemoryStream stream = memoryStream;
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<PulsePersonMRU>));
				list = (List<PulsePersonMRU>)dataContractJsonSerializer.ReadObject(stream);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(7688450u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex3.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6694809u), ex3);
			throw;
		}
		if (list != null)
		{
			list.RemoveAll((PulsePersonMRU p) => p.Email.Equals(person.Email, StringComparison.InvariantCultureIgnoreCase));
			if (list.Count >= 10)
			{
				list.RemoveAt(list.Count - 1);
			}
			list.Insert(0, person);
			try
			{
				MemoryStream memoryStream2 = new MemoryStream();
				memoryStream2.Position = 0L;
				using MemoryStream stream2 = memoryStream2;
				DataContractJsonSerializer dataContractJsonSerializer2 = new DataContractJsonSerializer(typeof(List<PulsePersonMRU>));
				dataContractJsonSerializer2.WriteObject(stream2, list);
				string text2 = null;
				using (StreamReader streamReader = new StreamReader(stream2))
				{
					streamReader.BaseStream.Position = 0L;
					text2 = streamReader.ReadToEnd();
				}
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(7688453u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to serialize people list (output json is null or empty)");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6694811u), "Failed to serialize people list (output json is null or empty)");
					throw new InvalidOperationException("Failed to serialize people list (output json is null or empty)");
				}
				try
				{
					DelveSettings.SavePulseMRUPeople(userProfile, text2);
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(7688452u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex4.GetType().ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6898381u), ex4);
					throw;
				}
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(7688454u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex5.GetType().ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6694812u), ex5);
				throw;
			}
			sPReliabilityMonitor.Success();
			return;
		}
		ULS.SendTraceTag(7688451u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Deserialized people list is null");
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6694810u), "Deserialized people list is null");
		throw new InvalidOperationException("Deserialized people list is null");
	}

	[WebMethod]
	public static Dictionary<string, YammerDocumentResponse> GetYammerCommentCounts(string[] urls)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebYammerAuth))
		{
			ULS.SendTraceTag(7403471u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetYammerCommentCounts: user not flighted");
			return new Dictionary<string, YammerDocumentResponse>();
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-GetYammerCommentCounts", TaggingUtilities.ReserveTag(7403472u), TaggingUtilities.ReserveTag(7403473u), TaggingUtilities.ReserveTag(7403474u), (SPLogType)0))
		{
			try
			{
				if (urls == null || urls.Length == 0)
				{
					ULS.SendTraceTag(7403475u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetYammerCommentCounts: empty request");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7403476u), "GetYammerCommentCounts: empty request");
				}
				else
				{
					string authenticationRealmForSiteSubscription = GetAuthenticationRealmForSiteSubscription(SPServiceContext.Current);
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://api.yammer.com/api/v1/count_messages_by_ogos");
					httpWebRequest.Method = "POST";
					httpWebRequest.ContentType = "application/json; charset=utf-8";
					httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, "00000005-0000-0ff1-ce00-000000000000", authenticationRealmForSiteSubscription);
					httpWebRequest.PreAuthenticate = true;
					httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
					Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
					dictionary.Add("urls", urls);
					string value = JsonConvert.SerializeObject((object)dictionary);
					using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
					{
						streamWriter.Write(value);
					}
					ULS.SendTraceTag(7403477u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetYammerCommentCounts: sending request to Yammer");
					HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						string text;
						using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
						{
							text = streamReader.ReadToEnd();
						}
						Dictionary<string, YammerDocumentResponse> result = JsonConvert.DeserializeObject<Dictionary<string, YammerDocumentResponse>>(text);
						ULS.SendTraceTag(7403478u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetYammerCommentCounts: Yammer call ended successfully");
						sPReliabilityMonitor.Success();
						return result;
					}
					ULS.SendTraceTag(7403479u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Yammer returned status code: " + httpWebResponse.StatusCode);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7403480u), "Yammer returned status code: " + httpWebResponse.StatusCode);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7403481u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "GetYammerCommentCounts: Yammer call failed" + ex.GetType());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7403482u), ex);
			}
		}
		return new Dictionary<string, YammerDocumentResponse>();
	}

	[WebMethod]
	public static string Test_62B6B1A4_3C9D_4371_8C39_C24149498AAB(int ep, bool extEp, string realm, string[] urls)
	{
		StringBuilder stringBuilder = new StringBuilder("Invocation 62B6B1A4_3C9D_4371_8C39_C24149498AAB ##");
		try
		{
			string text = (string.IsNullOrEmpty(realm) ? GetAuthenticationRealmForSiteSubscription(SPServiceContext.Current) : realm);
			stringBuilder.Append("sourceRealm: ").Append(text).Append(" ##");
			string text2 = "https://api.staging.yammer.com/api/v1/count_messages_by_ogos";
			switch (ep)
			{
			case 1:
				text2 = "https://api.yammer.com/api/v1/count_messages_by_ogos";
				break;
			case 2:
				text2 = "https://yammer.office365.com/api/v1/count_messages_by_ogos";
				break;
			}
			if (extEp)
			{
				text2 = $"{text2}?tenant_id={text}";
			}
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text2);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json; charset=utf-8";
			httpWebRequest.Credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.Current, "00000005-0000-0ff1-ce00-000000000000", text);
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
			dictionary.Add("urls", urls);
			string value = JsonConvert.SerializeObject((object)dictionary);
			using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
			{
				streamWriter.Write(value);
			}
			stringBuilder.Append("Sending request ##");
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			stringBuilder.Append("Got response ##");
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				string value2;
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
				{
					value2 = streamReader.ReadToEnd();
				}
				stringBuilder.Append("Response body: ").Append(value2).Append(" ##");
			}
			else
			{
				stringBuilder.Append("Status code: ").Append(httpWebResponse.StatusCode).Append(" ##");
			}
		}
		catch (WebException ex)
		{
			stringBuilder.Append("WebExceptionIn: ").Append(ex.Message).Append(" ##")
				.Append("ST: ")
				.Append(ex.StackTrace)
				.Append(" ##")
				.Append("Status: ")
				.Append(ex.Status)
				.Append(" ##");
			if (ex.Response != null)
			{
				stringBuilder.Append("Headers: ");
				for (int i = 0; i < ex.Response.Headers.Count; i++)
				{
					stringBuilder.Append(ex.Response.Headers.GetKey(i)).Append(" > ");
					string[] values = ex.Response.Headers.GetValues(i);
					foreach (string value3 in values)
					{
						stringBuilder.Append(value3).Append(" | ");
					}
				}
				stringBuilder.Append(" ##");
				using Stream stream = ex.Response.GetResponseStream();
				if (stream != null)
				{
					using StreamReader streamReader2 = new StreamReader(stream);
					stringBuilder.Append("Body: ").Append(streamReader2.ReadToEnd()).Append(" ##");
				}
			}
		}
		catch (Exception ex2)
		{
			stringBuilder.Append("Exception: ").Append(ex2.Message).Append(" ##")
				.Append("ST: ")
				.Append(ex2.StackTrace)
				.Append(" ##");
		}
		stringBuilder.Append("End 62B6B1A4_3C9D_4371_8C39_C24149498AAB ##");
		return stringBuilder.ToString();
	}

	private static string GetSharePointRootUrl(SPServiceContext serviceContext)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
		if (settings == null)
		{
			throw new InvalidOperationException();
		}
		string result = default(string);
		if (!settings.TryGetAdminProperty("PortalUrl", ref result))
		{
			ULS.SendTraceTag(19714446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not get PortalUrl property for site subscription.");
		}
		return result;
	}

	private static string GetAuthenticationRealmForSiteSubscription(SPServiceContext serviceContext)
	{
		string text = null;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
		if (settings == null)
		{
			throw new InvalidOperationException();
		}
		settings.TryGetAdminProperty("MS.SP.AuthRealm", ref text);
		if (string.IsNullOrEmpty(text))
		{
			text = ((object)serviceContext.SiteSubscriptionId).ToString();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((SPPersistedObject)SPFarm.Local).Id.ToString();
		}
		return text;
	}

	private void AddBrowserCompatibilityScript()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveBrowserSupport))
		{
			string script = string.Format("\r\n                    <script>\r\n                        if(window.history == null ||\r\n                           window.localStorage == null ||\r\n                           window.sessionStorage == null ||\r\n                           window.JSON == null)\r\n                        {{\r\n                            window.location.href='/{0}/{1}?ErrorText={2}';\r\n                        }}\r\n                    </script>\r\n                    ", SPUtility.ContextLayoutsFolder, "error.aspx", SPEncode.HtmlEncode(StringResourceManager.GetString(LocStringId.DelveBrowserIsNotSupportedWarning)));
			((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((Control)(object)this).Page.GetType(), Guid.NewGuid().ToString(), script);
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("noscript");
			htmlGenericControl.InnerHtml = HttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.DelveBrowserIsNotSupportedWarning));
			((Control)(object)this).Page.Controls.Add(htmlGenericControl);
		}
	}

	private string ReplaceWith24HourClock(string format)
	{
		string pattern = "^(?<openAMPM>\\s*t+\\s*)? (?(openAMPM) h+(?<nonHours>[^ht]+)$ | \\s*h+(?<nonHours>[^ht]+)\\s*t+)";
		return Regex.Replace(format, pattern, "HH${nonHours}", RegexOptions.IgnorePatternWhitespace);
	}

	private T GetRegionalSettingValue<T>(string propertyConstants)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(propertyConstants);
		try
		{
			if (userProfile.Value != null)
			{
				ProfileValueCollectionBase profileValueCollection = userProfile.Value.GetProfileValueCollection(propertyConstants);
				if (profileValueCollection != null)
				{
					return (T)profileValueCollection.Value;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042265u), ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, $"Failed to load user's regional settings: {propertyConstants}. Exception: {ex.ToString()}");
			SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
			{
				{ "EventType", "Availability" },
				{
					"Message",
					$"Failed to load user's regional settings {propertyConstants} property#{{\"Error:\"\"{ex.ToString()}\",\"details\":{{}}}}"
				}
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return default(T);
	}

	private void AddAppInsightsScript()
	{
		try
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebMonitoringNextGen) && !isHeartbeatUser)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042266u), ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Adding App Insights script");
				string appInsightsKey = GetAppInsightsKey();
				head.Controls.Add(new LiteralControl(string.Format("<script type=\"text/javascript\">\r\n                            var appInsights=window.appInsights||function(config){{\r\n                                function s(config){{t[config]=function(){{var i=arguments;t.queue.push(function(){{t[config].apply(t,i)}})}}}}var t={{config:config}},r=document,f=window,e=\"script\",o=r.createElement(e),i,u;for(o.src=config.url||\"//az416426.vo.msecnd.net/scripts/a/ai.0.js\",r.getElementsByTagName(e)[0].parentNode.appendChild(o),t.cookie=r.cookie,t.queue=[],i=[\"Event\",\"Exception\",\"Metric\",\"PageView\",\"Trace\"];i.length;)s(\"track\"+i.pop());return config.disableExceptionTracking||(i=\"onerror\",s(\"_\"+i),u=f[i],f[i]=function(config,r,f,e,o){{var s=u&&u(config,r,f,e,o);return s!==!0&&t[\"_\"+i](config,r,f,e,o),s}}),t\r\n                                }}({{\r\n                            instrumentationKey:\"{0}\",\r\n                            disableExceptionTracking: true\r\n                            }});\r\n\r\n                            window.appInsights=appInsights;\r\n                            appInsights.config.maxBatchInterval = 5000;\r\n\r\n                            window.appInsights.queue.push(function() {{\r\n                                window.appInsights.context.user.id = \"{1}\";\r\n                                window.document.cookie = \"ai_user={1};path=/\";\r\n                                window.appInsights.context.operation = null;\r\n                                appInsights.context.addTelemetryInitializer(function (envelope) {{\r\n                                    var telemetryItem = envelope.data.baseData;\r\n        \r\n                                    if (envelope.name == Microsoft.ApplicationInsights.Telemetry.PageView.envelopeType) {{\r\n                                        telemetryItem.url = '<PII/OII scrubbed>';\r\n                                    }}\r\n        \r\n                                    if (envelope.name == Microsoft.ApplicationInsights.Telemetry.Exception.envelopeType) {{\r\n                                        telemetryItem.handledAt = '<PII/OII scrubbed>';\r\n                                        if (telemetryItem.exceptions !== null && telemetryItem.exceptions.length > 0) {{\r\n                                            telemetryItem.exceptions[0].parsedStack = null;\r\n                                            telemetryItem.exceptions[0].stack = '<PII/OII scrubbed>';\r\n                                            telemetryItem.exceptions[0].hasFullStack = false;\r\n                                        }}\r\n                                    }}\r\n                                }});\r\n                            }});\r\n\r\n                            appInsights.trackEvent(\"AI Loaded\", {{\"pageCorrelationId\":\"{2}\"}});\r\n                        </script>", appInsightsKey, CurrentDelveUserCrossPlatformId, ULS.CorrelationGet())));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042267u), ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ex.Message);
		}
	}

	private static ServiceEnvironment GetSpoEnvironment()
	{
		try
		{
			return new SharePointOmUtilities().CurrentEnvironment;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042268u), ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, $"Failed to get current SPO Environment. Exception: {ex.ToString()}");
		}
		return ServiceEnvironment.TestInt;
	}

	private string GetAppInsightsKey()
	{
		string result = string.Empty;
		try
		{
			switch (spoEnvironment.Value)
			{
			case ServiceEnvironment.O365Test:
			case ServiceEnvironment.TestInt:
			case ServiceEnvironment.Onebox:
				result = "61d652fd-d340-4de6-8775-60b2410a2a50";
				break;
			case ServiceEnvironment.Edog:
				result = ((!SPRequestParameterUtility.HasParameter(((Page)this).Request, "rc_adc")) ? "73484049-1e0e-4979-a69f-e622b8a68449" : "61d652fd-d340-4de6-8775-60b2410a2a50");
				break;
			case ServiceEnvironment.Msit:
				result = "73484049-1e0e-4979-a69f-e622b8a68449";
				break;
			default:
				result = "06a47768-8d1e-4984-b5a3-617cf3077edb";
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042269u), ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, $"Failed to determine the App insights key. Exception: {ex.ToString()}");
		}
		return result;
	}

	internal void StartDelveAvailabilityQuery()
	{
		if (IsDelveAvailabilityFlightEnabled())
		{
			DelveServiceAvailabilityCancellationTokenSource = new CancellationTokenSource();
			if (IsFeatureAvailabilityCheckFlightEnabled())
			{
				GetFeatureAvailabilityTask = DelveUtils.QueryForFeatureAvailabilityAsync(middleTierApi.Value, DelveServiceAvailabilityCancellationTokenSource.Token);
			}
			else
			{
				GetDelveServiceAvailabilityTask = DelveUtils.QueryForServiceAvailabilityAsync(middleTierApi.Value, DelveServiceAvailabilityCancellationTokenSource.Token);
			}
		}
	}

	internal void AddDelveAvailabilityScript(int serviceAvailability)
	{
		ULS.SendTraceTag(7910037u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Calling FlushDelveAvailability");
		availabilityFlushScripts.Controls.Add(new LiteralControl($"<script>\r\n                             if (window.addEventListener)\r\n                             {{\r\n                                window.addEventListener('setDelveServiceAvailability', flushDelveAvailability);\r\n                             }}\r\n                             else if (window.attachEvent)\r\n                             {{\r\n                                window.attachEvent('setDelveServiceAvailability', flushDelveAvailability);\r\n                             }}\r\n\r\n                             if(typeof g_setDelveServiceAvailability !== 'undefined' && g_setDelveServiceAvailability)\r\n                             {{\r\n                                flushDelveAvailability();\r\n                             }}\r\n\r\n                             function flushDelveAvailability()\r\n                             {{\r\n                                if(typeof pulse !== 'undefined' &&\r\n                                   typeof pulse.Pulse !== 'undefined' &&\r\n                                   typeof pulse.Pulse.setServiceAvailability !== 'undefined')\r\n                                {{\r\n                                   pulse.Pulse.setServiceAvailability({serviceAvailability});\r\n                                   g_setDelveServiceAvailability = false;\r\n                                }}\r\n                             }}\r\n                           </script>"));
		ULS.SendTraceTag(7910038u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Called FlushDelveAvailability");
	}

	internal void AddFeatureAvailabilityScript(IDictionary<AvailabilityCheckedFeature, int> featureAvailabilityStatuses)
	{
		ULS.SendTraceTag(17117725u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Add FlushFeatureAvailability control.");
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		if (featureAvailabilityStatuses != null && featureAvailabilityStatuses.Count >= 2)
		{
			num = featureAvailabilityStatuses[AvailabilityCheckedFeature.Delve];
			num2 = featureAvailabilityStatuses[AvailabilityCheckedFeature.Weve];
			num3 = featureAvailabilityStatuses[AvailabilityCheckedFeature.SkypeForBusiness];
		}
		availabilityFlushScripts.Controls.Add(new LiteralControl($"<script>\r\n                             if (window.addEventListener) {{\r\n                                window.addEventListener('setDelveServiceAvailability', flushFeatureAvailability);\r\n                                window.addEventListener('setWeveServiceAvailability', flushFeatureAvailability);\r\n                                window.addEventListener('setSkypeServiceAvailability', flushFeatureAvailability);\r\n                             }}\r\n                             else if (window.attachEvent) {{\r\n                                window.attachEvent('setDelveServiceAvailability', flushFeatureAvailability);\r\n                                window.attachEvent('setWeveServiceAvailability', flushFeatureAvailability);\r\n                                window.attachEvent('setSkypeServiceAvailability', flushFeatureAvailability);\r\n                             }}\r\n\r\n                             if((typeof g_setDelveServiceAvailability !== 'undefined' && g_setDelveServiceAvailability) ||\r\n                                (typeof g_setWeveServiceAvailability !== 'undefined' && g_setWeveServiceAvailability) ||\r\n                                (typeof g_setSkypeServiceAvailability !== 'undefined' && g_setSkypeServiceAvailability)) {{\r\n                                flushFeatureAvailability();\r\n                             }}\r\n\r\n                             function flushFeatureAvailability() {{\r\n                                if(typeof pulse !== 'undefined' &&\r\n                                   typeof pulse.Pulse !== 'undefined') {{\r\n                                   if (typeof pulse.Pulse.setDelveServiceAvailability !== 'undefined') {{\r\n                                        pulse.Pulse.setDelveServiceAvailability({num});\r\n                                        g_setDelveServiceAvailability = false;\r\n                                   }}\r\n\r\n                                   if (typeof pulse.Pulse.setWeveServiceavailability !== 'undefined') {{\r\n                                        pulse.Pulse.setWeveServiceAvailability({num2});\r\n                                        g_setWeveServiceAvailability = false;\r\n                                   }}\r\n                                }}\r\n\r\n                                if (typeof PulseNextExports !== 'undefined' &&\r\n                                    typeof PulseNextExports.setSkypeServiceAvailability !== 'undefined') {{\r\n                                        PulseNextExports.setSkypeServiceAvailability({num3});\r\n                                        g_setSkypeServiceAvailability = false;\r\n                                }}\r\n                             }}\r\n                           </script>"));
		ULS.SendTraceTag(17117726u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Completed adding FlushFeatureAvailability control.");
	}

	internal void WaitForDelveAvailabilityResult()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-WaitForDelveAvailabilityResult", TaggingUtilities.ReserveTag(7872667u), TaggingUtilities.ReserveTag(7872668u), TaggingUtilities.ReserveTag(7872669u), (SPLogType)0);
		int serviceAvailability;
		if (GetDelveServiceAvailabilityTask == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7872670u), "GetDelveServiceAvailabilityTask is null");
			serviceAvailability = -1;
		}
		else
		{
			try
			{
				if (GetDelveServiceAvailabilityTask.Wait(DelveAvailabilityQueryTimeout))
				{
					serviceAvailability = GetDelveServiceAvailabilityTask.Result;
				}
				else
				{
					serviceAvailability = -1;
					string text = "Failed in getting Delve availability: GetDelveServiceAvailabilityTask timed out";
					ULS.SendTraceTag(7872671u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7872672u), text);
					if (DelveServiceAvailabilityCancellationTokenSource != null)
					{
						DelveServiceAvailabilityCancellationTokenSource.Cancel();
					}
				}
			}
			catch (OperationCanceledException ex)
			{
				string text2 = "Failed in getting Delve availability: GetDelveServiceAvailabilityTask timed out. Operation successfully canceled.";
				ULS.SendTraceTag(17044809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text2 + " Exp:[{0}]", ex.GetType());
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17044810u), text2);
				serviceAvailability = -1;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(7872673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryForServiceAvailabilityAsync: Wait for api call failed with exception of type {0} at {1}", ex2.GetType(), ex2.StackTrace);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7872674u), ex2);
				serviceAvailability = -1;
			}
		}
		try
		{
			AddDelveAvailabilityScript(serviceAvailability);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(7991960u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception of type {0} in AddDelveAvailabilityScript at {1}.", ex3.GetType(), ex3.StackTrace);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7991961u), ex3);
		}
		sPReliabilityMonitor.Success();
	}

	internal void WaitForFeatureAvailabilityResult()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-WaitForFeatureAvailabilityResult", TaggingUtilities.ReserveTag(17117727u), TaggingUtilities.ReserveTag(17117728u), TaggingUtilities.ReserveTag(17117729u), (SPLogType)0);
		IDictionary<AvailabilityCheckedFeature, int> featureAvailabilityStatuses;
		if (GetFeatureAvailabilityTask == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117730u), "GetFeatureAvailabilityTask is null");
			featureAvailabilityStatuses = DelveUtils.GetFeatureAvailabilityErrorCodes();
		}
		else
		{
			try
			{
				if (GetFeatureAvailabilityTask.Wait(DelveAvailabilityQueryTimeout))
				{
					featureAvailabilityStatuses = GetFeatureAvailabilityTask.Result;
				}
				else
				{
					featureAvailabilityStatuses = DelveUtils.GetFeatureAvailabilityErrorCodes();
					ULS.SendTraceTag(17117731u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed in getting Delve availability: GetFeatureAvailabilityTask timed out");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117760u), "Failed in getting Delve availability: GetFeatureAvailabilityTask timed out");
					if (DelveServiceAvailabilityCancellationTokenSource != null)
					{
						DelveServiceAvailabilityCancellationTokenSource.Cancel();
					}
				}
			}
			catch (OperationCanceledException ex)
			{
				ULS.SendTraceTag(17117761u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed in getting feature availabilities: GetFeatureAvailabilityTask timed out. Operation successfully canceled. Exp:[{0}]", ex.GetType());
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17117762u), "Failed in getting feature availabilities: GetFeatureAvailabilityTask timed out. Operation successfully canceled.");
				featureAvailabilityStatuses = DelveUtils.GetFeatureAvailabilityErrorCodes();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17117763u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryForFeatureAvailabilityAsync: Wait for api call failed with exception: {0}", ex2.GetType());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117764u), ex2);
				featureAvailabilityStatuses = DelveUtils.GetFeatureAvailabilityErrorCodes();
			}
		}
		try
		{
			AddFeatureAvailabilityScript(featureAvailabilityStatuses);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(17117765u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in AddDelveAvailabilityScript", ex3.GetType());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117766u), ex3);
		}
		sPReliabilityMonitor.Success();
	}

	internal bool IsCurrentUserExternalUser()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-IsCurrentUserExternalUser", TaggingUtilities.ReserveTag(9175752u), TaggingUtilities.ReserveTag(9175753u), TaggingUtilities.ReserveTag(9175754u), (SPLogType)0);
		IClaimsIdentity val;
		try
		{
			val = (IClaimsIdentity)Thread.CurrentPrincipal.Identity;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175755u), ex);
			throw;
		}
		if (val != null && val.Claims != null && ((UnsecuredLayoutsPageBase)this).Site != null && ((UnsecuredLayoutsPageBase)this).Site.SiteSubscription != null)
		{
			string empty = string.Empty;
			try
			{
				empty = string.Format(CultureInfo.InvariantCulture, "spo-grid-all-users/{0}", new object[1] { ((UnsecuredLayoutsPageBase)this).Site.SiteSubscription.Id });
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9175756u), ex2);
				throw;
			}
			foreach (Claim claim in val.Claims)
			{
				if (claim != null && string.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", claim.ClaimType, StringComparison.OrdinalIgnoreCase) && string.Equals("http://www.w3.org/2001/XMLSchema#string", claim.ValueType, StringComparison.OrdinalIgnoreCase) && string.Equals(empty, claim.Value, StringComparison.OrdinalIgnoreCase))
				{
					sPReliabilityMonitor.Success();
					return false;
				}
			}
		}
		sPReliabilityMonitor.Success();
		return true;
	}

	private bool IsConditionalDelveRedirectEnabled()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-IsConditionalDelveRedirectEnabled", TaggingUtilities.ReserveTag(9265671u), TaggingUtilities.ReserveTag(9265672u), TaggingUtilities.ReserveTag(9265673u), (SPLogType)0);
		try
		{
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebConditionalRedirectToNewURL) && new OlsUtils(middleTierApi.Value).HasCurrentUserExchangeOnlineEmailBox();
			if (flag)
			{
				ULS.SendTraceTag(9265674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "User has Exchange Online Email Box - can be redirected to Delve on OLS.");
			}
			sPReliabilityMonitor.Success();
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9265675u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ex.GetType().ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9265676u), ex);
			return false;
		}
	}
}
