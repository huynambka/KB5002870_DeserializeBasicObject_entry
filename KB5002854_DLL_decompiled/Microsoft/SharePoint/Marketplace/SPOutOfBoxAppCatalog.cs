using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SPOutOfBoxAppCatalog
{
	private const string ImageFolder = "Images";

	private const string ExternalListThumbnailImage = "ltebl.png";

	private SPWeb web;

	private HashSet<SPFeatureDefinition> featurePackDefinitions;

	private bool featurePackDefinitionsInitialized;

	private SPOutOfBoxAppInstaller appInstaller;

	private List<SPAppMetadata> allFeatureApps;

	private List<SPAppMetadata> allListTemplateApps;

	private static Dictionary<string, List<string>> defaultCategoryDictionary = null;

	private static List<string> popularOOBAppsIds = new List<string>
	{
		SPOutOfBoxAppId.GetOOBAppId(new Guid("00bfea71-e717-4e80-aa17-d0c71b360101"), SPListTemplateType.DocumentLibrary),
		SPOutOfBoxAppId.GetOOBAppId(new Guid("00bfea71-de22-43b2-a848-c05709900100"), SPListTemplateType.GenericList),
		SPOutOfBoxAppId.GetOOBAppId(new Guid("f9ce21f8-f437-4f7e-8bc6-946378c850f0"), SPListTemplateType.TasksWithTimelineAndHierarchy)
	};

	private bool sorted = true;

	private SPListTemplateCollection customListTemplateCollection;

	internal SPOutOfBoxAppInstaller AppInstaller
	{
		get
		{
			if (appInstaller == null)
			{
				appInstaller = new SPOutOfBoxAppInstaller(web);
			}
			return appInstaller;
		}
	}

	internal Dictionary<string, List<string>> DefaultCategoryDictionary
	{
		get
		{
			EnsureDefaultCategoryDictionary();
			return defaultCategoryDictionary;
		}
	}

	internal List<SPAppMetadata> AllListTemplateApps
	{
		get
		{
			if (allListTemplateApps == null)
			{
				allListTemplateApps = new List<SPAppMetadata>();
				AddListTemplatesAsApps(web.ListTemplates);
				AddListTemplatesAsApps(web.Site.GetCustomListTemplates(web));
				allListTemplateApps.Add(SpreadSheetImportWrapper.CreateAppMetadata(CultureInfo.CurrentUICulture, web));
			}
			return allListTemplateApps;
		}
	}

	internal List<SPAppMetadata> AllFeatureApps
	{
		get
		{
			if (allFeatureApps == null)
			{
				allFeatureApps = new List<SPAppMetadata>();
				List<SPFeatureDefinition> featureDefintionList = SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(web.Site.CompatibilityLevel, fFallback: true);
				foreach (SPFeatureDefinition item in featureDefintionList)
				{
					if (!IsFeatureActivated(item) && IsAvailableFeatureApp(item))
					{
						SPAppMetadata sPAppMetadata = null;
						try
						{
							sPAppMetadata = CreateAppMetadata(item);
						}
						catch (SPException)
						{
							ULS.SendTraceTag(1053573u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid feature definition for feature {0}", item.Id);
						}
						if (sPAppMetadata != null)
						{
							allFeatureApps.Add(sPAppMetadata);
						}
					}
				}
			}
			return allFeatureApps;
		}
	}

	internal HashSet<SPFeatureDefinition> FeaturePackDefinitions
	{
		get
		{
			if (!featurePackDefinitionsInitialized)
			{
				SPSiteSubscription siteSubscription = web.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					try
					{
						SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
						featurePackDefinitions = settings.GetFeaturePackFeatureDefinitions();
					}
					catch (SPException)
					{
						featurePackDefinitions = new HashSet<SPFeatureDefinition>();
					}
				}
				featurePackDefinitionsInitialized = true;
			}
			return featurePackDefinitions;
		}
	}

	internal bool Sorted
	{
		get
		{
			return sorted;
		}
		set
		{
			sorted = value;
		}
	}

	internal SPListTemplateCollection CustomListTemplateCollection
	{
		get
		{
			if (customListTemplateCollection == null)
			{
				customListTemplateCollection = web.Site.GetCustomListTemplates(web);
			}
			return customListTemplateCollection;
		}
	}

	internal SPOutOfBoxAppCatalog(SPWeb web)
	{
		this.web = web;
	}

	internal List<OfficeCategory> GetCategories()
	{
		List<OfficeCategory> list = new List<OfficeCategory>();
		string[] allCategories = DefaultSPCategories.AllCategories;
		foreach (string text in allCategories)
		{
			OfficeCategory officeCategory = new OfficeCategory(new Dictionary<string, object>());
			officeCategory.ID = text;
			officeCategory.Title = DefaultSPCategories.GetLocalizedTitle(text);
			list.Add(officeCategory);
		}
		return list;
	}

	internal List<SPAppMetadata> GetApps(string categoryId, string query, int maxApp)
	{
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		if (maxApp <= 0)
		{
			return list;
		}
		List<SPAppMetadata> list2 = new List<SPAppMetadata>();
		if (web.DoesUserHavePermissions(SPBasePermissions.ManageLists))
		{
			list2.AddRange(AllListTemplateApps);
		}
		if (web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			list2.AddRange(AllFeatureApps);
		}
		IEnumerable<SPAppMetadata> enumerable = list2;
		if (!string.IsNullOrEmpty(categoryId))
		{
			enumerable = FilterAppsByCategory(enumerable, categoryId);
		}
		if (!string.IsNullOrEmpty(query))
		{
			enumerable = SearchApps(enumerable, query);
		}
		if (Sorted)
		{
			enumerable = SortAppsByTitle(enumerable, CultureInfo.CurrentUICulture);
		}
		foreach (SPAppMetadata item in enumerable.Take(maxApp))
		{
			if (!ShouldFilterOutApp(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	internal List<SPAppMetadata> GetPopularApps(int maxApp)
	{
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		if (maxApp <= 0)
		{
			return list;
		}
		foreach (string popularOOBAppsId in popularOOBAppsIds)
		{
			try
			{
				SPAppMetadataDetail appDetails = GetAppDetails(popularOOBAppsId);
				SPOutOfBoxAppId sPOutOfBoxAppId = new SPOutOfBoxAppId(popularOOBAppsId);
				if (!ShouldFilterOutApp(appDetails.BasicDetails) && ((sPOutOfBoxAppId.Type == SPOutOfBoxAppType.ListTemplate && web.DoesUserHavePermissions(SPBasePermissions.ManageLists)) || (sPOutOfBoxAppId.Type == SPOutOfBoxAppType.Feature && web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))))
				{
					list.Add(appDetails.BasicDetails);
				}
			}
			catch
			{
			}
		}
		if (web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			list.AddRange(AllFeatureApps);
		}
		return list;
	}

	private bool ShouldFilterOutApp(SPAppMetadata appMetadata)
	{
		if (appMetadata.ID.IndexOf("D2B9EC23-526B-42C5-87B6-852BD83E0364", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return false;
		}
		bool flag = !SPGlobal.IsSPO;
		bool flag2 = false;
		if (appMetadata.LinkUrl.IndexOf("addalchemyapp.aspx", StringComparison.OrdinalIgnoreCase) > 0)
		{
			flag2 = true;
		}
		if (flag && flag2)
		{
			return true;
		}
		if (flag && !IsAccessServicesProvisioned())
		{
			ULS.SendTraceTag(35136272u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "ShouldFilterOutApp: Access Services is not provisioned On-Prem. Should filter out.");
			return true;
		}
		return false;
	}

	internal SPAppMetadataDetail GetAppDetails(string appIdString)
	{
		if (string.IsNullOrEmpty(appIdString))
		{
			throw new ArgumentNullException("appIdString");
		}
		SPAppMetadataDetail result = null;
		SPOutOfBoxAppId sPOutOfBoxAppId = new SPOutOfBoxAppId(appIdString);
		switch (sPOutOfBoxAppId.Type)
		{
		case SPOutOfBoxAppType.ListTemplate:
		{
			if (SpreadSheetImportWrapper.IsSpreadSheetImport(sPOutOfBoxAppId.FeatureId, sPOutOfBoxAppId.ListTemplateType))
			{
				result = SpreadSheetImportWrapper.CreateAppMetadataDetail(CultureInfo.CurrentUICulture, web);
				break;
			}
			SPListTemplate sPListTemplate = null;
			if (string.IsNullOrEmpty(sPOutOfBoxAppId.CustomTemplateName))
			{
				sPListTemplate = web.ListTemplates.FindServerTemplate(sPOutOfBoxAppId.FeatureId, (int)sPOutOfBoxAppId.ListTemplateType);
			}
			else
			{
				foreach (SPListTemplate item in CustomListTemplateCollection)
				{
					if (string.CompareOrdinal(SPOutOfBoxAppId.GetOOBAppId(item), appIdString) == 0)
					{
						sPListTemplate = item;
						break;
					}
				}
				if (sPListTemplate == null)
				{
					SPListTemplateCollection listTemplates = web.ListTemplates;
					foreach (SPListTemplate item2 in listTemplates)
					{
						if (string.CompareOrdinal(SPOutOfBoxAppId.GetOOBAppId(item2), appIdString) == 0)
						{
							sPListTemplate = item2;
							break;
						}
					}
				}
			}
			if (sPListTemplate != null)
			{
				result = CreateAppMetadataDetail(sPListTemplate, sPOutOfBoxAppId.CustomTemplateName);
			}
			else
			{
				HandleInvalidAppId(appIdString);
			}
			break;
		}
		case SPOutOfBoxAppType.Feature:
			try
			{
				SPFeatureDefinition featureDefinition = GetFeatureDefinition(sPOutOfBoxAppId.FeatureId);
				if (featureDefinition != null && IsAvailableFeatureApp(featureDefinition) && !IsFeatureActivated(featureDefinition))
				{
					result = CreateAppMetadataDetail(featureDefinition);
				}
				else
				{
					HandleInvalidAppId(appIdString);
				}
			}
			catch (SPException innerEx)
			{
				ULS.SendTraceTag(1053572u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid definition for App with ID {0}", appIdString);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_InvalidAppDefinition"), innerEx);
			}
			break;
		default:
			HandleInvalidAppId(appIdString);
			break;
		}
		return result;
	}

	internal Uri InstallApp(string appIdString)
	{
		Uri result = null;
		SPOutOfBoxAppId sPOutOfBoxAppId = new SPOutOfBoxAppId(appIdString);
		switch (sPOutOfBoxAppId.Type)
		{
		case SPOutOfBoxAppType.ListTemplate:
			ULS.SendTraceTag(2359837u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Install request for list template through out of box app catalog");
			throw new InvalidOperationException();
		case SPOutOfBoxAppType.Feature:
			InstallFeatureApp(sPOutOfBoxAppId.FeatureId);
			break;
		default:
			HandleInvalidAppId(appIdString);
			break;
		}
		return result;
	}

	internal void InstallFeatureApp(Guid featureId)
	{
		SPFeatureDefinition featureDefinition = GetFeatureDefinition(featureId);
		if (featureDefinition == null)
		{
			ULS.SendTraceTag(889374u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Feature with specified ID {0} is not installed on current farm.", featureId);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_FeatureNotInstalled", featureId));
		}
		if (IsAvailableFeatureApp(featureDefinition) && !IsFeatureActivated(featureDefinition))
		{
			AppInstaller.InstallFeatureApp(featureId, featureDefinition.FeatureDefinitionScope);
			return;
		}
		ULS.SendTraceTag(889375u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Feature with specified feature ID {0} cannot be installed as a SharePoint App.", featureId);
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_FeatureIsNotOOBApp", featureId));
	}

	internal static IEnumerable<SPAppMetadata> SortAppsByTitle(IEnumerable<SPAppMetadata> appList, CultureInfo cultureInfo)
	{
		if (appList == null)
		{
			throw new ArgumentNullException("appList");
		}
		appList = appList.OrderBy((SPAppMetadata appMetadata) => appMetadata.Title, StringComparer.Create(cultureInfo, ignoreCase: true));
		return appList;
	}

	internal static IEnumerable<SPAppMetadata> SearchApps(IEnumerable<SPAppMetadata> appList, string query)
	{
		if (appList == null)
		{
			throw new ArgumentNullException("appList");
		}
		if (!string.IsNullOrEmpty(query))
		{
			appList = appList.Where((SPAppMetadata appMetadata) => (appMetadata.Title != null && appMetadata.Title.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0) || (appMetadata.ShortDescription != null && appMetadata.ShortDescription.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0) || (appMetadata.Publisher != null && appMetadata.Publisher.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0));
		}
		return appList;
	}

	internal static IEnumerable<SPAppMetadata> FilterAppsByCategory(IEnumerable<SPAppMetadata> appList, string categoryId)
	{
		if (appList == null)
		{
			throw new ArgumentNullException("appList");
		}
		if (!string.IsNullOrEmpty(categoryId))
		{
			appList = appList.Where((SPAppMetadata appMetadata) => string.Equals(appMetadata.CategoryID, categoryId, StringComparison.Ordinal));
		}
		return appList;
	}

	internal static bool IsAccessServicesProvisioned()
	{
		foreach (SPServiceInstance serviceInstance in SPServer.Local.ServiceInstances)
		{
			try
			{
				if (serviceInstance.GetType().ToString().IndexOf("AccessServicesWebServiceInstance", StringComparison.OrdinalIgnoreCase) != -1)
				{
					SPIisWebServiceInstance sPIisWebServiceInstance = (SPIisWebServiceInstance)serviceInstance;
					if (sPIisWebServiceInstance.Status != SPObjectStatus.Online)
					{
						return false;
					}
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35136273u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "IsAccessServicesProvisioned: An error occurred while retrieving information from the following service instance. Type: {0}, Id: {1}, Exception: {2}", serviceInstance.GetType().ToString(), serviceInstance.Id.ToString(), ex.Message);
			}
		}
		ULS.SendTraceTag(35136274u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "IsAccessServicesProvisioned: Cannot find Access Services.");
		return false;
	}

	private void EnsureDefaultCategoryDictionary()
	{
		if (defaultCategoryDictionary == null)
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			List<string> list = new List<string>();
			list.Add("BlankCustom");
			List<string> value = list;
			List<string> list2 = new List<string>();
			list2.Add("Collaboration");
			List<string> value2 = list2;
			List<string> list3 = new List<string>();
			list3.Add("Communication");
			List<string> value3 = list3;
			List<string> list4 = new List<string>();
			list4.Add("Content");
			List<string> value4 = list4;
			List<string> list5 = new List<string>();
			list5.Add("Data");
			List<string> value5 = list5;
			List<string> list6 = new List<string>();
			list6.Add("Search");
			List<string> value6 = list6;
			List<string> list7 = new List<string>();
			list7.Add("Tracking");
			List<string> value7 = list7;
			dictionary.Add("webpagelib", new List<string> { "Collaboration", "Content" });
			dictionary.Add("circulation", value3);
			dictionary.Add("imedic", value4);
			dictionary.Add("RecordLib", value5);
			dictionary.Add("doclib", value4);
			dictionary.Add("xmlform", value4);
			dictionary.Add("piclib", value4);
			dictionary.Add("AssetLibrary", value4);
			dictionary.Add("dcl", value5);
			dictionary.Add("ReportList", value5);
			dictionary.Add("sldlib", value4);
			dictionary.Add("announce", value3);
			dictionary.Add("contacts", new List<string> { "Communication", "Tracking" });
			dictionary.Add("discuss", value3);
			dictionary.Add("links", new List<string> { "Communication", "Content" });
			dictionary.Add("events", value7);
			dictionary.Add("tasks", value7);
			dictionary.Add("gantt", value7);
			dictionary.Add("issue", value7);
			dictionary.Add("survey", value5);
			dictionary.Add("custlist", value);
			dictionary.Add("gridlist", value);
			dictionary.Add("KPIList", value7);
			dictionary.Add("Tabs", value6);
			dictionary.Add("STS#0", value2);
			dictionary.Add("STS#1", value);
			dictionary.Add("STS#2", new List<string> { "Content", "Collaboration" });
			dictionary.Add("BLOG#0", value4);
			dictionary.Add("SGS#0", value2);
			dictionary.Add("ACCSRV#2", value7);
			dictionary.Add("BDR#0", value4);
			dictionary.Add("OFFILE#1", value5);
			dictionary.Add("SPSREPORTCENTER#0", value5);
			dictionary.Add("SPSMSITE#0", value);
			dictionary.Add("vispr#0", value4);
			dictionary.Add("CMSPUBLISHING#0", value4);
			dictionary.Add("BLANKINTERNET#2", value4);
			dictionary.Add("ENTERWIKI#0", new List<string> { "Collaboration", "Content" });
			dictionary.Add("agenda", value7);
			dictionary.Add("decision", value2);
			dictionary.Add("textbox", value2);
			dictionary.Add("thgbring", value7);
			dictionary.Add("objectiv", value7);
			dictionary.Add("TransMgmtLib", value4);
			dictionary.Add("xlatelist", value7);
			dictionary.Add("WebPartPage", value);
			dictionary.Add("CreatePublishingPage", new List<string> { "Content", "BlankCustom" });
			dictionary.Add("SpreadsheetImport", value);
			dictionary.Add("extlist", value5);
			dictionary.Add("pws#0", value7);
			dictionary.Add("visprus#0", value4);
			dictionary.Add("WikiPage", new List<string> { "Content", "BlankCustom" });
			dictionary.Add("admintasks", value7);
			dictionary.Add("distributionlists", value3);
			dictionary.Add("PPSWorkspaceLists", value4);
			dictionary.Add("BICenterSite#0", value5);
			dictionary.Add("EXPRESS#0", value2);
			defaultCategoryDictionary = dictionary;
		}
	}

	private List<string> GetTemplateCategoryIds(SPListTemplate listTemplate)
	{
		List<string> value = null;
		if (DefaultCategoryDictionary.TryGetValue(listTemplate.InternalName, out value))
		{
			return value;
		}
		value = new List<string>();
		switch (listTemplate.CategoryType)
		{
		case SPListCategoryType.Libraries:
			value.Add("Content");
			break;
		case SPListCategoryType.Communications:
			value.Add("Collaboration");
			break;
		case SPListCategoryType.Tracking:
			value.Add("Tracking");
			break;
		default:
			value.Add("BlankCustom");
			break;
		}
		return value;
	}

	private bool IsAvailableFeatureApp(SPFeatureDefinition featureDefinition)
	{
		SPFeatureScope sPFeatureScope = SPFeatureScope.ScopeInvalid;
		bool flag = false;
		Guid guid = Guid.Empty;
		bool flag2 = false;
		try
		{
			flag2 = featureDefinition.ShowInStoreFront;
			sPFeatureScope = featureDefinition.Scope;
			flag = featureDefinition.Hidden;
			guid = featureDefinition.Id;
		}
		catch (SPException)
		{
		}
		if (!flag2)
		{
			return false;
		}
		if (sPFeatureScope != SPFeatureScope.Web || flag || guid == Guid.Empty)
		{
			return false;
		}
		if (featureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm && FeaturePackDefinitions != null && !FeaturePackDefinitions.Contains(featureDefinition))
		{
			return false;
		}
		if (!featureDefinition.SupportsLanguage(web.LanguageCulture))
		{
			return false;
		}
		List<SPRequiredFeature> missingFeatures = new List<SPRequiredFeature>();
		List<SPFeatureDefinition> list = web.Features.CheckFeatureDependencies(featureDefinition, fActivateHidden: false, fUpgrade: false, fForce: false, fThrowError: false, fMarkOnly: false, ref missingFeatures);
		if (missingFeatures.Count > 0)
		{
			return false;
		}
		foreach (SPFeatureDefinition item in list)
		{
			if (!item.Hidden || item.Scope != featureDefinition.Scope)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsFeatureActivated(SPFeatureDefinition featureDefinition)
	{
		SPFeature sPFeature = web.Features[featureDefinition.FeatureId];
		return sPFeature != null;
	}

	private SPAppMetadataDetail CreateAppMetadataDetail(SPFeatureDefinition featureDefinition)
	{
		SPAppMetadataDetail sPAppMetadataDetail = new SPAppMetadataDetail(new Dictionary<string, object>());
		sPAppMetadataDetail.BasicDetails = CreateAppMetadata(featureDefinition);
		sPAppMetadataDetail.Description = featureDefinition.GetDescription(CultureInfo.CurrentUICulture);
		return sPAppMetadataDetail;
	}

	private SPAppMetadata CreateAppMetadata(SPFeatureDefinition featureDefinition)
	{
		SPAppMetadata sPAppMetadata = new SPAppMetadata(new Dictionary<string, object>());
		sPAppMetadata.ID = SPOutOfBoxAppId.GetOOBAppId(featureDefinition);
		sPAppMetadata.Title = featureDefinition.GetTitle(CultureInfo.CurrentUICulture);
		sPAppMetadata.ShortDescription = featureDefinition.GetDescription(CultureInfo.CurrentUICulture);
		sPAppMetadata.License = new OfficeLicense();
		if (featureDefinition.Version != null)
		{
			sPAppMetadata.Version = featureDefinition.Version.ToString();
		}
		Uri uri = featureDefinition.GetAppDisplayData(CultureInfo.CurrentUICulture)?.ThumbnailUrl;
		if (uri != null)
		{
			string text = uri.ToString();
			if (uri.IsAbsoluteUri || text[0] == '/')
			{
				sPAppMetadata.ThumbnailUrl = text;
			}
			else
			{
				sPAppMetadata.ThumbnailUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, text);
			}
		}
		sPAppMetadata.Language = CultureInfo.CurrentUICulture.DisplayName;
		sPAppMetadata.CategoryID = "Collaboration";
		sPAppMetadata.Catalog = SPAppMetadataCatalogType.SharePoint;
		return sPAppMetadata;
	}

	private SPAppMetadataDetail CreateAppMetadataDetail(SPListTemplate listTemplate, string customTemplateName)
	{
		SPAppMetadataDetail sPAppMetadataDetail = new SPAppMetadataDetail(new Dictionary<string, object>());
		sPAppMetadataDetail.BasicDetails = CreateAppMetadata(listTemplate, customTemplateName);
		sPAppMetadataDetail.Description = listTemplate.Description;
		return sPAppMetadataDetail;
	}

	private string GenerateListTemplateNewPageUrl(SPListTemplate listTemplate, string customTemplateName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Guid featureId = listTemplate.FeatureId;
		SPListTemplateType type = listTemplate.Type;
		if (type == SPListTemplateType.InvalidType)
		{
			return string.Empty;
		}
		bool flag = !string.IsNullOrEmpty(customTemplateName);
		if (listTemplate.IsCustomTemplate || flag)
		{
			customTemplateName = (flag ? customTemplateName : listTemplate.InternalName);
			stringBuilder.Append("CustomTemplate=");
			stringBuilder.Append(SPEncode.UrlEncode(customTemplateName));
			stringBuilder.Append("&");
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		if (SPMeeting.IsMeetingWorkspaceWeb(web))
		{
			string text = null;
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["MtgLastTabVisited"];
			if (httpCookie != null && httpCookie.Value != null)
			{
				text = httpCookie.Value;
			}
			if (text != null)
			{
				stringBuilder2.Append("&DocUrlForWebPart=");
				stringBuilder2.Append(SPEncode.UrlEncode(text));
			}
			stringBuilder2.Append("&WebPartZoneID=Left");
		}
		if (featureId != Guid.Empty)
		{
			stringBuilder.Append("FeatureId=");
			stringBuilder.Append(SPEncode.UrlEncode(featureId.ToString("B", CultureInfo.InvariantCulture)));
			stringBuilder.Append("&");
		}
		stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "ListTemplate={0}{1}", new object[2]
		{
			(int)type,
			stringBuilder2
		});
		string newPage = listTemplate.NewPage;
		if (!string.IsNullOrEmpty(newPage))
		{
			return SPOutOfBoxAppInstaller.AppendQueryString(newPage, stringBuilder.ToString());
		}
		return SPOutOfBoxAppInstaller.GetListCreationPageUrl(web, stringBuilder.ToString());
	}

	private SPAppMetadata CreateAppMetadata(SPListTemplate listTemplate, string customTemplateName)
	{
		SPAppMetadata sPAppMetadata = new SPAppMetadata(new Dictionary<string, object>());
		sPAppMetadata.ID = SPOutOfBoxAppId.GetOOBAppId(listTemplate);
		sPAppMetadata.Title = listTemplate.Name;
		sPAppMetadata.ShortDescription = listTemplate.Description;
		sPAppMetadata.Language = CultureInfo.CurrentUICulture.DisplayName;
		sPAppMetadata.ThumbnailUrl = GetListTemplateImageUrl(listTemplate);
		sPAppMetadata.Catalog = SPAppMetadataCatalogType.SharePoint;
		sPAppMetadata.LinkUrl = GenerateListTemplateNewPageUrl(listTemplate, customTemplateName);
		sPAppMetadata.License = new OfficeLicense();
		List<string> templateCategoryIds = GetTemplateCategoryIds(listTemplate);
		if (templateCategoryIds != null && templateCategoryIds.Count > 0)
		{
			sPAppMetadata.CategoryID = templateCategoryIds[0];
		}
		return sPAppMetadata;
	}

	private string GetListTemplateImageUrl(SPListTemplate listTemplate)
	{
		string imageUrl = listTemplate.ImageUrl;
		SPListTemplateType type = listTemplate.Type;
		return GetHighResolutionImageUrl(imageUrl, type);
	}

	internal string GetHighResolutionImageUrl(string imageUrl, SPListTemplateType listTemplateType)
	{
		if (listTemplateType == SPListTemplateType.ExternalList)
		{
			imageUrl = SPUtility.MakeLayoutsUrlCore(web, SPUrlUtility.CombineUrl("Images", "ltebl.png"), null, webRelative: false, localizable: false);
		}
		else if (!string.IsNullOrEmpty(imageUrl))
		{
			int num = imageUrl.LastIndexOf("/", StringComparison.Ordinal);
			imageUrl = ((num > 0 && num + 2 < imageUrl.Length) ? (imageUrl.Substring(0, num + 1) + "l" + imageUrl.Substring(num + 2)) : null);
		}
		return imageUrl;
	}

	private static void HandleInvalidAppId(string appId)
	{
		ULS.SendTraceTag(889376u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App Id: {0}", appId);
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_InvalidAppId", appId));
	}

	private void AddListTemplatesAsApps(SPListTemplateCollection listTemplateCollection)
	{
		foreach (SPListTemplate item2 in listTemplateCollection)
		{
			if (item2.Hidden || item2.Unique || item2.Name == null)
			{
				continue;
			}
			if (item2.Type == SPListTemplateType.ExternalList)
			{
				bool flag = false;
				if (web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
				{
					flag = true;
				}
				else if ((web.Site.DenyPermissionsMask & SPBasePermissions.AddAndCustomizePages) == SPBasePermissions.AddAndCustomizePages)
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						ULS.SendTraceTag(2433602u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Permission to Add An External List if user is WebAdmin:{0}", web.UserIsWebAdmin);
						flag = web.UserIsWebAdmin;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(2433603u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "No Permission to Add An External List");
					continue;
				}
			}
			SPAppMetadata item = CreateAppMetadata(item2, null);
			allListTemplateApps.Add(item);
		}
	}

	private SPFeatureDefinition GetFeatureDefinition(Guid featureId)
	{
		SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId];
		if (sPFeatureDefinition == null)
		{
			sPFeatureDefinition = web.Site.FeatureDefinitions[featureId];
		}
		return sPFeatureDefinition;
	}
}
