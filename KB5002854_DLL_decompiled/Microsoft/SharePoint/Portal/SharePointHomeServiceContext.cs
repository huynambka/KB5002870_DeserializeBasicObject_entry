using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Microservices.Home.DataModel;
using Microsoft.SharePoint.Portal.GlobalEnums;
using Microsoft.SharePoint.Portal.Home;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(Name = "SharePointHomeServiceContext", ServerTypeId = "{9D7098D1-761F-4DA9-8A2A-BFD0E846CD4E}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[Serializable]
internal class SharePointHomeServiceContext
{
	private const string IsOAuthRequestVariableName = "IsOAuthRequest";

	private static Regex slotTemplate = new Regex("(\\d)(-sphome)", RegexOptions.Compiled);

	[NonSerialized]
	private SharePointHomePageContextBuilder contextBuilder;

	private string slotOverride;

	[NonSerialized]
	private SharePointHomePageRequestProcessor requestProcessor = new SharePointHomePageRequestProcessor();

	private List<string> urls;

	private string payload;

	private SharePointHomePageContext sharePointHomePageContext;

	private SharePointHomeDataCacheCollection sharePointHomePageCache;

	[ClientCallableProperty(SetProperty = false, RequiredRight = ResourceRight.None)]
	public List<string> Urls
	{
		get
		{
			if (urls == null)
			{
				VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharePointHomeMicroserviceToken);
			}
			return urls;
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None)]
	public string Payload
	{
		get
		{
			if (string.IsNullOrEmpty(payload))
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomeGetMicroservicePayloadMonitor", TaggingUtilities.ReserveTag(24926343u), TaggingUtilities.ReserveTag(24926344u), TaggingUtilities.ReserveTag(24926345u), SPComponentId.SPHome, SPFeatureId.SPHome_SharepointHome, SPOperationId.SPHome_SharepointHome_MicroservicePayload, (SPLogType)0);
				try
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					ApiContext apiContext = new ApiContext();
					SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
					string portalUrl = ((!ServerApplication.IsSPO) ? SharePointHomePageContextBuilder.MySiteHostUrl.TrimEnd('/') : CommonPointPublishingUtils.GetTenantPortalUrlFromSiteSubscription(siteSubscription).TrimEnd('/'));
					apiContext.PortalUrl = portalUrl;
					apiContext.MySiteUrl = ContextBuilder.MySiteUrl;
					apiContext.SearchCenterUrl = SearchCommon.GetSearchCenterUrl();
					apiContext.OfficeGraphEnabled = ContextBuilder.IsGraphEnabled;
					if (!SPKillSwitch.IsActivated(new Guid("641470A6-CF99-4FB6-A480-943FDD146326"), "4/19/2018", "ExperienceState in Api Context"))
					{
						apiContext.ExperienceState = ContextBuilder.ExperienceState;
					}
					payload = javaScriptSerializer.Serialize(apiContext);
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23381980u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Can't build payload: {0}", ex.ToString());
					sPReliabilityMonitor.UnexpectedFailure(string.Format(CultureInfo.InvariantCulture, "SharePointHomeGetMicroservicePayload exception {0}", new object[1] { ex.ToString() }));
				}
			}
			return payload;
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None)]
	public SharePointHomePageContext HomePageContext
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("D0358805-FC35-4F89-B43A-CAC35A907D4E"), "3/22/2018", "HomePageContext api") && sharePointHomePageContext == null)
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomeGetHomePageContextMonitor", TaggingUtilities.ReserveTag(36751512u), TaggingUtilities.ReserveTag(36751513u), TaggingUtilities.ReserveTag(36751514u), SPComponentId.SPHome, SPFeatureId.SPHome_SharepointHome, SPOperationId.SPHome_SharepointHome_HomePageContext, (SPLogType)0);
				try
				{
					bool isSharePointHomeSettingsFeatureEnabled = SharePointHomePageRequestProcessor.ActivateSharePointHomeSettingsFeature();
					SharePointHomePageContextBuilder sharePointHomePageContextBuilder = new SharePointHomePageContextBuilder(requestProcessor.FederatedDirectoryUser, isSharePointHomeSettingsFeatureEnabled);
					sharePointHomePageContext = sharePointHomePageContextBuilder.Build();
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36751515u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Can't build home page context: {0}", ex.ToString());
					sPReliabilityMonitor.UnexpectedFailure(string.Format(CultureInfo.InvariantCulture, "SharePointHomeGetHomePageContext exception {0}", new object[1] { ex.ToString() }));
				}
			}
			return sharePointHomePageContext;
		}
	}

	[ClientCallableProperty(SetProperty = false, ExcludeFromDefaultRetrieve = true, RequiredRight = ResourceRight.None)]
	public SharePointHomeDataCacheCollection HomePageCache
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("D0358805-FC35-4F89-B43A-CAC35A907D4E"), "3/22/2018", "HomePageContext api") && sharePointHomePageCache == null)
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomeGetHomePageContextMonitor", TaggingUtilities.ReserveTag(36751516u), TaggingUtilities.ReserveTag(36751517u), TaggingUtilities.ReserveTag(36751518u), SPComponentId.SPHome, SPFeatureId.SPHome_SharepointHome, SPOperationId.SPHome_SharepointHome_HomePageCache, (SPLogType)0);
				try
				{
					Dictionary<string, SharePointHomeDataCacheEntry> cacheEntries = SharePointHomePageDataCacheBuilder.BuildFromPersonalCache();
					sharePointHomePageCache = new SharePointHomeDataCacheCollection(cacheEntries);
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36751519u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Can't build home page context: {0}", ex.ToString());
					sPReliabilityMonitor.UnexpectedFailure(string.Format(CultureInfo.InvariantCulture, "SharePointHomeGetHomePageCache exception {0}", new object[1] { ex.ToString() }));
				}
			}
			return sharePointHomePageCache;
		}
	}

	internal SharePointHomePageContextBuilder ContextBuilder
	{
		get
		{
			if (contextBuilder == null)
			{
				contextBuilder = new SharePointHomePageContextBuilder(requestProcessor.FederatedDirectoryUser, isSharePointHomeSettingsFeatureEnabled: false);
			}
			return contextBuilder;
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.None)]
	public SharePointHomeServiceContext()
	{
	}

	public SharePointHomeServiceContext(SharePointHomePageContextBuilder contextBuilder, string slotOverride = null)
	{
		if (contextBuilder == null)
		{
			throw new ArgumentNullException("contextBuilder");
		}
		this.contextBuilder = contextBuilder;
		this.slotOverride = slotOverride;
	}
}
