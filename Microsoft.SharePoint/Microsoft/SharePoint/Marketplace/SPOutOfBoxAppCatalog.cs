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

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CF6 RID: 7414
	internal class SPOutOfBoxAppCatalog
	{
		// Token: 0x06012520 RID: 75040 RVA: 0x007077FC File Offset: 0x007059FC
		internal SPOutOfBoxAppCatalog(SPWeb web)
		{
			this.web = web;
		}

		// Token: 0x06012521 RID: 75041 RVA: 0x00707814 File Offset: 0x00705A14
		internal List<OfficeCategory> GetCategories()
		{
			List<OfficeCategory> list = new List<OfficeCategory>();
			foreach (string text in DefaultSPCategories.AllCategories)
			{
				list.Add(new OfficeCategory(new Dictionary<string, object>())
				{
					ID = text,
					Title = DefaultSPCategories.GetLocalizedTitle(text)
				});
			}
			return list;
		}

		// Token: 0x06012522 RID: 75042 RVA: 0x0070786C File Offset: 0x00705A6C
		internal List<SPAppMetadata> GetApps(string categoryId, string query, int maxApp)
		{
			List<SPAppMetadata> list = new List<SPAppMetadata>();
			if (maxApp <= 0)
			{
				return list;
			}
			List<SPAppMetadata> list2 = new List<SPAppMetadata>();
			if (this.web.DoesUserHavePermissions(SPBasePermissions.ManageLists))
			{
				list2.AddRange(this.AllListTemplateApps);
			}
			if (this.web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				list2.AddRange(this.AllFeatureApps);
			}
			IEnumerable<SPAppMetadata> enumerable = list2;
			if (!string.IsNullOrEmpty(categoryId))
			{
				enumerable = SPOutOfBoxAppCatalog.FilterAppsByCategory(enumerable, categoryId);
			}
			if (!string.IsNullOrEmpty(query))
			{
				enumerable = SPOutOfBoxAppCatalog.SearchApps(enumerable, query);
			}
			if (this.Sorted)
			{
				enumerable = SPOutOfBoxAppCatalog.SortAppsByTitle(enumerable, CultureInfo.CurrentUICulture);
			}
			foreach (SPAppMetadata spappMetadata in enumerable.Take<SPAppMetadata>(maxApp))
			{
				if (!this.ShouldFilterOutApp(spappMetadata))
				{
					list.Add(spappMetadata);
				}
			}
			return list;
		}

		// Token: 0x06012523 RID: 75043 RVA: 0x00707950 File Offset: 0x00705B50
		internal List<SPAppMetadata> GetPopularApps(int maxApp)
		{
			List<SPAppMetadata> list = new List<SPAppMetadata>();
			if (maxApp <= 0)
			{
				return list;
			}
			foreach (string text in SPOutOfBoxAppCatalog.popularOOBAppsIds)
			{
				try
				{
					SPAppMetadataDetail appDetails = this.GetAppDetails(text);
					SPOutOfBoxAppId spoutOfBoxAppId = new SPOutOfBoxAppId(text);
					if (!this.ShouldFilterOutApp(appDetails.BasicDetails))
					{
						if ((spoutOfBoxAppId.Type == SPOutOfBoxAppType.ListTemplate && this.web.DoesUserHavePermissions(SPBasePermissions.ManageLists)) || (spoutOfBoxAppId.Type == SPOutOfBoxAppType.Feature && this.web.DoesUserHavePermissions(SPBasePermissions.ManageWeb)))
						{
							list.Add(appDetails.BasicDetails);
						}
					}
				}
				catch
				{
				}
			}
			if (this.web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				list.AddRange(this.AllFeatureApps);
			}
			return list;
		}

		// Token: 0x06012524 RID: 75044 RVA: 0x00707A3C File Offset: 0x00705C3C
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
			if (flag && !SPOutOfBoxAppCatalog.IsAccessServicesProvisioned())
			{
				ULS.SendTraceTag(35136272U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "ShouldFilterOutApp: Access Services is not provisioned On-Prem. Should filter out.");
				return true;
			}
			return false;
		}

		// Token: 0x06012525 RID: 75045 RVA: 0x00707AAC File Offset: 0x00705CAC
		internal SPAppMetadataDetail GetAppDetails(string appIdString)
		{
			if (string.IsNullOrEmpty(appIdString))
			{
				throw new ArgumentNullException("appIdString");
			}
			SPAppMetadataDetail spappMetadataDetail = null;
			SPOutOfBoxAppId spoutOfBoxAppId = new SPOutOfBoxAppId(appIdString);
			switch (spoutOfBoxAppId.Type)
			{
			case SPOutOfBoxAppType.ListTemplate:
			{
				if (SpreadSheetImportWrapper.IsSpreadSheetImport(spoutOfBoxAppId.FeatureId, spoutOfBoxAppId.ListTemplateType))
				{
					return SpreadSheetImportWrapper.CreateAppMetadataDetail(CultureInfo.CurrentUICulture, this.web);
				}
				SPListTemplate splistTemplate = null;
				if (string.IsNullOrEmpty(spoutOfBoxAppId.CustomTemplateName))
				{
					splistTemplate = this.web.ListTemplates.FindServerTemplate(spoutOfBoxAppId.FeatureId, (int)spoutOfBoxAppId.ListTemplateType);
				}
				else
				{
					foreach (object obj in this.CustomListTemplateCollection)
					{
						SPListTemplate splistTemplate2 = (SPListTemplate)obj;
						if (string.CompareOrdinal(SPOutOfBoxAppId.GetOOBAppId(splistTemplate2), appIdString) == 0)
						{
							splistTemplate = splistTemplate2;
							break;
						}
					}
					if (splistTemplate == null)
					{
						SPListTemplateCollection listTemplates = this.web.ListTemplates;
						foreach (object obj2 in listTemplates)
						{
							SPListTemplate splistTemplate3 = (SPListTemplate)obj2;
							if (string.CompareOrdinal(SPOutOfBoxAppId.GetOOBAppId(splistTemplate3), appIdString) == 0)
							{
								splistTemplate = splistTemplate3;
								break;
							}
						}
					}
				}
				if (splistTemplate != null)
				{
					return this.CreateAppMetadataDetail(splistTemplate, spoutOfBoxAppId.CustomTemplateName);
				}
				SPOutOfBoxAppCatalog.HandleInvalidAppId(appIdString);
				return spappMetadataDetail;
			}
			case SPOutOfBoxAppType.Feature:
				try
				{
					SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(spoutOfBoxAppId.FeatureId);
					if (featureDefinition != null && this.IsAvailableFeatureApp(featureDefinition) && !this.IsFeatureActivated(featureDefinition))
					{
						spappMetadataDetail = this.CreateAppMetadataDetail(featureDefinition);
					}
					else
					{
						SPOutOfBoxAppCatalog.HandleInvalidAppId(appIdString);
					}
					return spappMetadataDetail;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1053572U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid definition for App with ID {0}", new object[] { appIdString });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_InvalidAppDefinition", new object[0]), ex);
				}
				break;
			}
			SPOutOfBoxAppCatalog.HandleInvalidAppId(appIdString);
			return spappMetadataDetail;
		}

		// Token: 0x06012526 RID: 75046 RVA: 0x00707CCC File Offset: 0x00705ECC
		internal Uri InstallApp(string appIdString)
		{
			Uri uri = null;
			SPOutOfBoxAppId spoutOfBoxAppId = new SPOutOfBoxAppId(appIdString);
			switch (spoutOfBoxAppId.Type)
			{
			case SPOutOfBoxAppType.ListTemplate:
				ULS.SendTraceTag(2359837U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Install request for list template through out of box app catalog");
				throw new InvalidOperationException();
			case SPOutOfBoxAppType.Feature:
				this.InstallFeatureApp(spoutOfBoxAppId.FeatureId);
				break;
			default:
				SPOutOfBoxAppCatalog.HandleInvalidAppId(appIdString);
				break;
			}
			return uri;
		}

		// Token: 0x1700590B RID: 22795
		// (get) Token: 0x06012527 RID: 75047 RVA: 0x00707D2A File Offset: 0x00705F2A
		internal SPOutOfBoxAppInstaller AppInstaller
		{
			get
			{
				if (this.appInstaller == null)
				{
					this.appInstaller = new SPOutOfBoxAppInstaller(this.web);
				}
				return this.appInstaller;
			}
		}

		// Token: 0x06012528 RID: 75048 RVA: 0x00707D4C File Offset: 0x00705F4C
		internal void InstallFeatureApp(Guid featureId)
		{
			SPFeatureDefinition featureDefinition = this.GetFeatureDefinition(featureId);
			if (featureDefinition == null)
			{
				ULS.SendTraceTag(889374U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Feature with specified ID {0} is not installed on current farm.", new object[] { featureId });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_FeatureNotInstalled", new object[] { featureId }));
			}
			if (this.IsAvailableFeatureApp(featureDefinition) && !this.IsFeatureActivated(featureDefinition))
			{
				this.AppInstaller.InstallFeatureApp(featureId, featureDefinition.FeatureDefinitionScope);
				return;
			}
			ULS.SendTraceTag(889375U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Feature with specified feature ID {0} cannot be installed as a SharePoint App.", new object[] { featureId });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_FeatureIsNotOOBApp", new object[] { featureId }));
		}

		// Token: 0x06012529 RID: 75049 RVA: 0x00707E33 File Offset: 0x00706033
		internal static IEnumerable<SPAppMetadata> SortAppsByTitle(IEnumerable<SPAppMetadata> appList, CultureInfo cultureInfo)
		{
			if (appList == null)
			{
				throw new ArgumentNullException("appList");
			}
			appList = appList.OrderBy<SPAppMetadata, string>((SPAppMetadata appMetadata) => appMetadata.Title, StringComparer.Create(cultureInfo, true));
			return appList;
		}

		// Token: 0x0601252A RID: 75050 RVA: 0x00707EE4 File Offset: 0x007060E4
		internal static IEnumerable<SPAppMetadata> SearchApps(IEnumerable<SPAppMetadata> appList, string query)
		{
			if (appList == null)
			{
				throw new ArgumentNullException("appList");
			}
			if (!string.IsNullOrEmpty(query))
			{
				appList = appList.Where<SPAppMetadata>((SPAppMetadata appMetadata) => (appMetadata.Title != null && appMetadata.Title.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0) || (appMetadata.ShortDescription != null && appMetadata.ShortDescription.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0) || (appMetadata.Publisher != null && appMetadata.Publisher.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0));
			}
			return appList;
		}

		// Token: 0x0601252B RID: 75051 RVA: 0x00707F54 File Offset: 0x00706154
		internal static IEnumerable<SPAppMetadata> FilterAppsByCategory(IEnumerable<SPAppMetadata> appList, string categoryId)
		{
			if (appList == null)
			{
				throw new ArgumentNullException("appList");
			}
			if (!string.IsNullOrEmpty(categoryId))
			{
				appList = appList.Where<SPAppMetadata>((SPAppMetadata appMetadata) => string.Equals(appMetadata.CategoryID, categoryId, StringComparison.Ordinal));
			}
			return appList;
		}

		// Token: 0x0601252C RID: 75052 RVA: 0x00707FA8 File Offset: 0x007061A8
		internal static bool IsAccessServicesProvisioned()
		{
			foreach (SPServiceInstance spserviceInstance in SPServer.Local.ServiceInstances)
			{
				try
				{
					if (spserviceInstance.GetType().ToString().IndexOf("AccessServicesWebServiceInstance", StringComparison.OrdinalIgnoreCase) != -1)
					{
						SPIisWebServiceInstance spiisWebServiceInstance = (SPIisWebServiceInstance)spserviceInstance;
						if (spiisWebServiceInstance.Status != SPObjectStatus.Online)
						{
							return false;
						}
						return true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35136273U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "IsAccessServicesProvisioned: An error occurred while retrieving information from the following service instance. Type: {0}, Id: {1}, Exception: {2}", new object[]
					{
						spserviceInstance.GetType().ToString(),
						spserviceInstance.Id.ToString(),
						ex.Message
					});
				}
			}
			ULS.SendTraceTag(35136274U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "IsAccessServicesProvisioned: Cannot find Access Services.");
			return false;
		}

		// Token: 0x0601252D RID: 75053 RVA: 0x007080B0 File Offset: 0x007062B0
		private void EnsureDefaultCategoryDictionary()
		{
			if (SPOutOfBoxAppCatalog.defaultCategoryDictionary != null)
			{
				return;
			}
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			List<string> list = new List<string> { "BlankCustom" };
			List<string> list2 = new List<string> { "Collaboration" };
			List<string> list3 = new List<string> { "Communication" };
			List<string> list4 = new List<string> { "Content" };
			List<string> list5 = new List<string> { "Data" };
			List<string> list6 = new List<string> { "Search" };
			List<string> list7 = new List<string> { "Tracking" };
			dictionary.Add("webpagelib", new List<string> { "Collaboration", "Content" });
			dictionary.Add("circulation", list3);
			dictionary.Add("imedic", list4);
			dictionary.Add("RecordLib", list5);
			dictionary.Add("doclib", list4);
			dictionary.Add("xmlform", list4);
			dictionary.Add("piclib", list4);
			dictionary.Add("AssetLibrary", list4);
			dictionary.Add("dcl", list5);
			dictionary.Add("ReportList", list5);
			dictionary.Add("sldlib", list4);
			dictionary.Add("announce", list3);
			dictionary.Add("contacts", new List<string> { "Communication", "Tracking" });
			dictionary.Add("discuss", list3);
			dictionary.Add("links", new List<string> { "Communication", "Content" });
			dictionary.Add("events", list7);
			dictionary.Add("tasks", list7);
			dictionary.Add("gantt", list7);
			dictionary.Add("issue", list7);
			dictionary.Add("survey", list5);
			dictionary.Add("custlist", list);
			dictionary.Add("gridlist", list);
			dictionary.Add("KPIList", list7);
			dictionary.Add("Tabs", list6);
			dictionary.Add("STS#0", list2);
			dictionary.Add("STS#1", list);
			dictionary.Add("STS#2", new List<string> { "Content", "Collaboration" });
			dictionary.Add("BLOG#0", list4);
			dictionary.Add("SGS#0", list2);
			dictionary.Add("ACCSRV#2", list7);
			dictionary.Add("BDR#0", list4);
			dictionary.Add("OFFILE#1", list5);
			dictionary.Add("SPSREPORTCENTER#0", list5);
			dictionary.Add("SPSMSITE#0", list);
			dictionary.Add("vispr#0", list4);
			dictionary.Add("CMSPUBLISHING#0", list4);
			dictionary.Add("BLANKINTERNET#2", list4);
			dictionary.Add("ENTERWIKI#0", new List<string> { "Collaboration", "Content" });
			dictionary.Add("agenda", list7);
			dictionary.Add("decision", list2);
			dictionary.Add("textbox", list2);
			dictionary.Add("thgbring", list7);
			dictionary.Add("objectiv", list7);
			dictionary.Add("TransMgmtLib", list4);
			dictionary.Add("xlatelist", list7);
			dictionary.Add("WebPartPage", list);
			dictionary.Add("CreatePublishingPage", new List<string> { "Content", "BlankCustom" });
			dictionary.Add("SpreadsheetImport", list);
			dictionary.Add("extlist", list5);
			dictionary.Add("pws#0", list7);
			dictionary.Add("visprus#0", list4);
			dictionary.Add("WikiPage", new List<string> { "Content", "BlankCustom" });
			dictionary.Add("admintasks", list7);
			dictionary.Add("distributionlists", list3);
			dictionary.Add("PPSWorkspaceLists", list4);
			dictionary.Add("BICenterSite#0", list5);
			dictionary.Add("EXPRESS#0", list2);
			SPOutOfBoxAppCatalog.defaultCategoryDictionary = dictionary;
		}

		// Token: 0x0601252E RID: 75054 RVA: 0x00708524 File Offset: 0x00706724
		private List<string> GetTemplateCategoryIds(SPListTemplate listTemplate)
		{
			List<string> list = null;
			if (this.DefaultCategoryDictionary.TryGetValue(listTemplate.InternalName, out list))
			{
				return list;
			}
			list = new List<string>();
			switch (listTemplate.CategoryType)
			{
			case SPListCategoryType.Libraries:
				list.Add("Content");
				return list;
			case SPListCategoryType.Communications:
				list.Add("Collaboration");
				return list;
			case SPListCategoryType.Tracking:
				list.Add("Tracking");
				return list;
			}
			list.Add("BlankCustom");
			return list;
		}

		// Token: 0x0601252F RID: 75055 RVA: 0x007085A4 File Offset: 0x007067A4
		private bool IsAvailableFeatureApp(SPFeatureDefinition featureDefinition)
		{
			SPFeatureScope spfeatureScope = SPFeatureScope.ScopeInvalid;
			bool flag = false;
			Guid guid = Guid.Empty;
			bool flag2 = false;
			try
			{
				flag2 = featureDefinition.ShowInStoreFront;
				spfeatureScope = featureDefinition.Scope;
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
			if (spfeatureScope != SPFeatureScope.Web || flag || guid == Guid.Empty)
			{
				return false;
			}
			if (featureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm && this.FeaturePackDefinitions != null && !this.FeaturePackDefinitions.Contains(featureDefinition))
			{
				return false;
			}
			if (!featureDefinition.SupportsLanguage(this.web.LanguageCulture))
			{
				return false;
			}
			List<SPRequiredFeature> list = new List<SPRequiredFeature>();
			List<SPFeatureDefinition> list2 = this.web.Features.CheckFeatureDependencies(featureDefinition, false, false, false, false, false, ref list);
			if (list.Count > 0)
			{
				return false;
			}
			foreach (SPFeatureDefinition spfeatureDefinition in list2)
			{
				if (!spfeatureDefinition.Hidden || spfeatureDefinition.Scope != featureDefinition.Scope)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06012530 RID: 75056 RVA: 0x007086C8 File Offset: 0x007068C8
		private bool IsFeatureActivated(SPFeatureDefinition featureDefinition)
		{
			SPFeature spfeature = this.web.Features[featureDefinition.FeatureId];
			return spfeature != null;
		}

		// Token: 0x06012531 RID: 75057 RVA: 0x007086F4 File Offset: 0x007068F4
		private SPAppMetadataDetail CreateAppMetadataDetail(SPFeatureDefinition featureDefinition)
		{
			return new SPAppMetadataDetail(new Dictionary<string, object>())
			{
				BasicDetails = this.CreateAppMetadata(featureDefinition),
				Description = featureDefinition.GetDescription(CultureInfo.CurrentUICulture)
			};
		}

		// Token: 0x06012532 RID: 75058 RVA: 0x0070872C File Offset: 0x0070692C
		private SPAppMetadata CreateAppMetadata(SPFeatureDefinition featureDefinition)
		{
			SPAppMetadata spappMetadata = new SPAppMetadata(new Dictionary<string, object>());
			spappMetadata.ID = SPOutOfBoxAppId.GetOOBAppId(featureDefinition);
			spappMetadata.Title = featureDefinition.GetTitle(CultureInfo.CurrentUICulture);
			spappMetadata.ShortDescription = featureDefinition.GetDescription(CultureInfo.CurrentUICulture);
			spappMetadata.License = new OfficeLicense();
			if (featureDefinition.Version != null)
			{
				spappMetadata.Version = featureDefinition.Version.ToString();
			}
			SPAppDisplayData appDisplayData = featureDefinition.GetAppDisplayData(CultureInfo.CurrentUICulture);
			Uri uri = ((appDisplayData == null) ? null : appDisplayData.ThumbnailUrl);
			if (uri != null)
			{
				string text = uri.ToString();
				if (uri.IsAbsoluteUri || text[0] == '/')
				{
					spappMetadata.ThumbnailUrl = text;
				}
				else
				{
					spappMetadata.ThumbnailUrl = SPUrlUtility.CombineUrl(this.web.ServerRelativeUrl, text);
				}
			}
			spappMetadata.Language = CultureInfo.CurrentUICulture.DisplayName;
			spappMetadata.CategoryID = "Collaboration";
			spappMetadata.Catalog = SPAppMetadataCatalogType.SharePoint;
			return spappMetadata;
		}

		// Token: 0x06012533 RID: 75059 RVA: 0x0070881C File Offset: 0x00706A1C
		private SPAppMetadataDetail CreateAppMetadataDetail(SPListTemplate listTemplate, string customTemplateName)
		{
			return new SPAppMetadataDetail(new Dictionary<string, object>())
			{
				BasicDetails = this.CreateAppMetadata(listTemplate, customTemplateName),
				Description = listTemplate.Description
			};
		}

		// Token: 0x06012534 RID: 75060 RVA: 0x00708850 File Offset: 0x00706A50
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
			if (SPMeeting.IsMeetingWorkspaceWeb(this.web))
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
			stringBuilder.AppendFormat(CultureInfo.CurrentCulture, "ListTemplate={0}{1}", new object[]
			{
				(int)type,
				stringBuilder2
			});
			string newPage = listTemplate.NewPage;
			if (!string.IsNullOrEmpty(newPage))
			{
				return SPOutOfBoxAppInstaller.AppendQueryString(newPage, stringBuilder.ToString());
			}
			return SPOutOfBoxAppInstaller.GetListCreationPageUrl(this.web, stringBuilder.ToString());
		}

		// Token: 0x06012535 RID: 75061 RVA: 0x007089D8 File Offset: 0x00706BD8
		private SPAppMetadata CreateAppMetadata(SPListTemplate listTemplate, string customTemplateName)
		{
			SPAppMetadata spappMetadata = new SPAppMetadata(new Dictionary<string, object>());
			spappMetadata.ID = SPOutOfBoxAppId.GetOOBAppId(listTemplate);
			spappMetadata.Title = listTemplate.Name;
			spappMetadata.ShortDescription = listTemplate.Description;
			spappMetadata.Language = CultureInfo.CurrentUICulture.DisplayName;
			spappMetadata.ThumbnailUrl = this.GetListTemplateImageUrl(listTemplate);
			spappMetadata.Catalog = SPAppMetadataCatalogType.SharePoint;
			spappMetadata.LinkUrl = this.GenerateListTemplateNewPageUrl(listTemplate, customTemplateName);
			spappMetadata.License = new OfficeLicense();
			List<string> templateCategoryIds = this.GetTemplateCategoryIds(listTemplate);
			if (templateCategoryIds != null && templateCategoryIds.Count > 0)
			{
				spappMetadata.CategoryID = templateCategoryIds[0];
			}
			return spappMetadata;
		}

		// Token: 0x06012536 RID: 75062 RVA: 0x00708A74 File Offset: 0x00706C74
		private string GetListTemplateImageUrl(SPListTemplate listTemplate)
		{
			string imageUrl = listTemplate.ImageUrl;
			SPListTemplateType type = listTemplate.Type;
			return this.GetHighResolutionImageUrl(imageUrl, type);
		}

		// Token: 0x06012537 RID: 75063 RVA: 0x00708A98 File Offset: 0x00706C98
		internal string GetHighResolutionImageUrl(string imageUrl, SPListTemplateType listTemplateType)
		{
			if (listTemplateType == SPListTemplateType.ExternalList)
			{
				imageUrl = SPUtility.MakeLayoutsUrlCore(this.web, SPUrlUtility.CombineUrl("Images", "ltebl.png"), null, false, false, 0, 0);
			}
			else if (!string.IsNullOrEmpty(imageUrl))
			{
				int num = imageUrl.LastIndexOf("/", StringComparison.Ordinal);
				if (num <= 0 || num + 2 >= imageUrl.Length)
				{
					imageUrl = null;
				}
				else
				{
					imageUrl = imageUrl.Substring(0, num + 1) + "l" + imageUrl.Substring(num + 2);
				}
			}
			return imageUrl;
		}

		// Token: 0x06012538 RID: 75064 RVA: 0x00708B1C File Offset: 0x00706D1C
		private static void HandleInvalidAppId(string appId)
		{
			ULS.SendTraceTag(889376U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App Id: {0}", new object[] { appId });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_OOBAppException_InvalidAppId", new object[] { appId }));
		}

		// Token: 0x06012539 RID: 75065 RVA: 0x00708B6C File Offset: 0x00706D6C
		private void AddListTemplatesAsApps(SPListTemplateCollection listTemplateCollection)
		{
			foreach (object obj in listTemplateCollection)
			{
				SPListTemplate splistTemplate = (SPListTemplate)obj;
				if (!splistTemplate.Hidden && !splistTemplate.Unique && splistTemplate.Name != null)
				{
					if (splistTemplate.Type == SPListTemplateType.ExternalList)
					{
						bool flag = false;
						if (this.web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
						{
							flag = true;
						}
						else if ((this.web.Site.DenyPermissionsMask & SPBasePermissions.AddAndCustomizePages) == SPBasePermissions.AddAndCustomizePages)
						{
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
							{
								ULS.SendTraceTag(2433602U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Permission to Add An External List if user is WebAdmin:{0}", new object[] { this.web.UserIsWebAdmin });
								flag = this.web.UserIsWebAdmin;
							}
						}
						if (!flag)
						{
							ULS.SendTraceTag(2433603U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "No Permission to Add An External List");
							continue;
						}
					}
					SPAppMetadata spappMetadata = this.CreateAppMetadata(splistTemplate, null);
					this.allListTemplateApps.Add(spappMetadata);
				}
			}
		}

		// Token: 0x0601253A RID: 75066 RVA: 0x00708CDC File Offset: 0x00706EDC
		private SPFeatureDefinition GetFeatureDefinition(Guid featureId)
		{
			SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[featureId];
			if (spfeatureDefinition == null)
			{
				spfeatureDefinition = this.web.Site.FeatureDefinitions[featureId];
			}
			return spfeatureDefinition;
		}

		// Token: 0x1700590C RID: 22796
		// (get) Token: 0x0601253B RID: 75067 RVA: 0x00708D1B File Offset: 0x00706F1B
		internal Dictionary<string, List<string>> DefaultCategoryDictionary
		{
			get
			{
				this.EnsureDefaultCategoryDictionary();
				return SPOutOfBoxAppCatalog.defaultCategoryDictionary;
			}
		}

		// Token: 0x1700590D RID: 22797
		// (get) Token: 0x0601253C RID: 75068 RVA: 0x00708D28 File Offset: 0x00706F28
		internal List<SPAppMetadata> AllListTemplateApps
		{
			get
			{
				if (this.allListTemplateApps == null)
				{
					this.allListTemplateApps = new List<SPAppMetadata>();
					this.AddListTemplatesAsApps(this.web.ListTemplates);
					this.AddListTemplatesAsApps(this.web.Site.GetCustomListTemplates(this.web));
					this.allListTemplateApps.Add(SpreadSheetImportWrapper.CreateAppMetadata(CultureInfo.CurrentUICulture, this.web));
				}
				return this.allListTemplateApps;
			}
		}

		// Token: 0x1700590E RID: 22798
		// (get) Token: 0x0601253D RID: 75069 RVA: 0x00708D98 File Offset: 0x00706F98
		internal List<SPAppMetadata> AllFeatureApps
		{
			get
			{
				if (this.allFeatureApps == null)
				{
					this.allFeatureApps = new List<SPAppMetadata>();
					List<SPFeatureDefinition> featureDefintionList = SPFarm.Local.FeatureDefinitions.GetFeatureDefintionList(this.web.Site.CompatibilityLevel, true);
					foreach (SPFeatureDefinition spfeatureDefinition in featureDefintionList)
					{
						if (!this.IsFeatureActivated(spfeatureDefinition) && this.IsAvailableFeatureApp(spfeatureDefinition))
						{
							SPAppMetadata spappMetadata = null;
							try
							{
								spappMetadata = this.CreateAppMetadata(spfeatureDefinition);
							}
							catch (SPException)
							{
								ULS.SendTraceTag(1053573U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid feature definition for feature {0}", new object[] { spfeatureDefinition.Id });
							}
							if (spappMetadata != null)
							{
								this.allFeatureApps.Add(spappMetadata);
							}
						}
					}
				}
				return this.allFeatureApps;
			}
		}

		// Token: 0x1700590F RID: 22799
		// (get) Token: 0x0601253E RID: 75070 RVA: 0x00708E88 File Offset: 0x00707088
		internal HashSet<SPFeatureDefinition> FeaturePackDefinitions
		{
			get
			{
				if (!this.featurePackDefinitionsInitialized)
				{
					SPSiteSubscription siteSubscription = this.web.Site.SiteSubscription;
					if (siteSubscription != null)
					{
						try
						{
							SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
							this.featurePackDefinitions = settings.GetFeaturePackFeatureDefinitions();
						}
						catch (SPException)
						{
							this.featurePackDefinitions = new HashSet<SPFeatureDefinition>();
						}
					}
					this.featurePackDefinitionsInitialized = true;
				}
				return this.featurePackDefinitions;
			}
		}

		// Token: 0x17005910 RID: 22800
		// (get) Token: 0x0601253F RID: 75071 RVA: 0x00708EF4 File Offset: 0x007070F4
		// (set) Token: 0x06012540 RID: 75072 RVA: 0x00708EFC File Offset: 0x007070FC
		internal bool Sorted
		{
			get
			{
				return this.sorted;
			}
			set
			{
				this.sorted = value;
			}
		}

		// Token: 0x17005911 RID: 22801
		// (get) Token: 0x06012541 RID: 75073 RVA: 0x00708F05 File Offset: 0x00707105
		internal SPListTemplateCollection CustomListTemplateCollection
		{
			get
			{
				if (this.customListTemplateCollection == null)
				{
					this.customListTemplateCollection = this.web.Site.GetCustomListTemplates(this.web);
				}
				return this.customListTemplateCollection;
			}
		}

		// Token: 0x0400C164 RID: 49508
		private const string ImageFolder = "Images";

		// Token: 0x0400C165 RID: 49509
		private const string ExternalListThumbnailImage = "ltebl.png";

		// Token: 0x0400C166 RID: 49510
		private SPWeb web;

		// Token: 0x0400C167 RID: 49511
		private HashSet<SPFeatureDefinition> featurePackDefinitions;

		// Token: 0x0400C168 RID: 49512
		private bool featurePackDefinitionsInitialized;

		// Token: 0x0400C169 RID: 49513
		private SPOutOfBoxAppInstaller appInstaller;

		// Token: 0x0400C16A RID: 49514
		private List<SPAppMetadata> allFeatureApps;

		// Token: 0x0400C16B RID: 49515
		private List<SPAppMetadata> allListTemplateApps;

		// Token: 0x0400C16C RID: 49516
		private static Dictionary<string, List<string>> defaultCategoryDictionary = null;

		// Token: 0x0400C16D RID: 49517
		private static List<string> popularOOBAppsIds = new List<string>
		{
			SPOutOfBoxAppId.GetOOBAppId(new Guid("00bfea71-e717-4e80-aa17-d0c71b360101"), SPListTemplateType.DocumentLibrary),
			SPOutOfBoxAppId.GetOOBAppId(new Guid("00bfea71-de22-43b2-a848-c05709900100"), SPListTemplateType.GenericList),
			SPOutOfBoxAppId.GetOOBAppId(new Guid("f9ce21f8-f437-4f7e-8bc6-946378c850f0"), SPListTemplateType.TasksWithTimelineAndHierarchy)
		};

		// Token: 0x0400C16E RID: 49518
		private bool sorted = true;

		// Token: 0x0400C16F RID: 49519
		private SPListTemplateCollection customListTemplateCollection;
	}
}
