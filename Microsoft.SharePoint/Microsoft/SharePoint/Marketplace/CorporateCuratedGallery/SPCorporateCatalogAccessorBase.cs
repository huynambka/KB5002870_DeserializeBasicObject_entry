using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C94 RID: 7316
	internal abstract class SPCorporateCatalogAccessorBase : ISPCorporateCatalogAccessor, IDisposable
	{
		// Token: 0x06012147 RID: 74055
		public abstract void Dispose();

		// Token: 0x17005802 RID: 22530
		// (get) Token: 0x06012148 RID: 74056
		protected abstract SPAppMetadataCatalogType Catalog { get; }

		// Token: 0x06012149 RID: 74057 RVA: 0x006F425C File Offset: 0x006F245C
		public List<SPAppMetadata> GetApps(SPAppSubtype subtype, string category, CorporateCatalogSortOption sort, string keyword, uint maxApp, out bool tooManyApps)
		{
			List<SPAppMetadata> list = new List<SPAppMetadata>();
			tooManyApps = false;
			if (!SPAppSubtypeHelper.IsValidSubtype(subtype))
			{
				SPCorporateCatalogAccessorBase.HandleInvalidSubtype(subtype);
			}
			else if (!SPAppSubtypeHelper.DoesExcludeAllSubtypes(subtype))
			{
				string text = SPCorporateCatalogAccessorBase.BuildQueryForGetApps(subtype, CultureInfo.CurrentUICulture.LCID);
				IEnumerable<SPCorporateCatalogAppMetadata> enumerable = this.GetApps(text, 500U, false, false);
				if (enumerable.Count<SPCorporateCatalogAppMetadata>() >= 500)
				{
					tooManyApps = true;
					return list;
				}
				if (!string.IsNullOrEmpty(keyword))
				{
					enumerable = enumerable.Where<SPCorporateCatalogAppMetadata>((SPCorporateCatalogAppMetadata appMetadata) => SPCorporateCatalogAccessorBase.ContainsString(appMetadata.Title, keyword) || SPCorporateCatalogAccessorBase.ContainsString(appMetadata.ShortDescription, keyword) || SPCorporateCatalogAccessorBase.ContainsString(appMetadata.Description, keyword) || SPCorporateCatalogAccessorBase.ContainsString(appMetadata.Publisher, keyword));
				}
				if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "All", StringComparison.OrdinalIgnoreCase))
				{
					enumerable = enumerable.Where<SPCorporateCatalogAppMetadata>((SPCorporateCatalogAppMetadata appMetadata) => appMetadata.CategoryID != null && string.Equals(appMetadata.CategoryID, category, StringComparison.CurrentCultureIgnoreCase));
				}
				enumerable = SPCorporateCatalogAccessorBase.RemoveDuplicateApps(enumerable);
				enumerable = SPCorporateCatalogAccessorBase.Sort(enumerable, sort);
				int num = 0;
				foreach (SPAppMetadata spappMetadata in enumerable)
				{
					list.Add(spappMetadata);
					num++;
					if ((long)num > (long)((ulong)maxApp))
					{
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x0601214A RID: 74058 RVA: 0x006F43AC File Offset: 0x006F25AC
		private static bool IsAppDeployable(SPListItem listItem)
		{
			bool flag = true;
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				bool? flag2 = listItem[GuidConstants.IsClientSideSolutionFieldID] as bool?;
				if (flag2 != null && flag2.Value)
				{
					bool? flag3 = listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] as bool?;
					bool? flag4 = (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature") ? new bool?(false) : (listItem[GuidConstants.SkipFeatureDeploymentFieldID] as bool?));
					if (flag3 == null || !flag3.Value || (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature") && flag4 != null && flag4.Value))
					{
						flag = false;
						ULS.SendTraceTag(21517642U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Client side application filtered because it is not deployable");
					}
				}
			}
			return flag;
		}

		// Token: 0x0601214B RID: 74059 RVA: 0x006F4490 File Offset: 0x006F2690
		protected SPFile Add(SPFileCreationInformation parameters)
		{
			return this.CorporateCatalog.RootFolder.Files.Add(parameters);
		}

		// Token: 0x0601214C RID: 74060 RVA: 0x006F44A8 File Offset: 0x006F26A8
		internal List<SPCorporateCatalogAppMetadata> GetApps(string queryString, uint maxApp, bool returnUndeployedApps = false, bool queryAllFields = false)
		{
			string text = null;
			List<SPCorporateCatalogAppMetadata> list = new List<SPCorporateCatalogAppMetadata>();
			int num = 0;
			uint num2 = maxApp;
			if (num2 > this.site.WebApplication.MaxItemsPerThrottledOperation)
			{
				num2 = this.site.WebApplication.MaxItemsPerThrottledOperation;
			}
			using (new SPMonitoredScope("SPCorporateCatalogAccessor.GetApps", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPRequestUsageCounter()
			}))
			{
				string text2 = string.Empty;
				if (!queryAllFields)
				{
					if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
					{
						text2 = SPCorporateCatalogAccessorBase.ViewFieldsForAppMetadataLegacy;
					}
					else if (SPKillSwitch.IsActivated(SPCorporateCatalogAppMetadata.DeployCurrentVersionKillSwitch, "11/14/2017", "Kill switch for the ALM deploy fix"))
					{
						text2 = SPCorporateCatalogAccessorBase.ViewFieldsForAppMetadataLegacyBeforeDeployCurrentVersion;
					}
					else
					{
						text2 = SPCorporateCatalogAccessorBase.ViewFieldsForAppMetadata;
					}
				}
				for (;;)
				{
					SPListItemCollection splistItemCollection;
					text = this.GetListItems(queryString, num2, text2, text, out splistItemCollection);
					if (splistItemCollection != null)
					{
						foreach (object obj in splistItemCollection)
						{
							SPListItem splistItem = (SPListItem)obj;
							Guid guid = Guid.Empty;
							try
							{
								if (returnUndeployedApps || SPCorporateCatalogAccessorBase.IsAppDeployable(splistItem))
								{
									guid = splistItem.UniqueId;
									list.Add(new SPCorporateCatalogAppMetadata(splistItem, this.clientWeb)
									{
										Catalog = this.Catalog
									});
									num++;
								}
							}
							catch (Exception ex)
							{
								if (MarketplaceUtilities.IsCriticalException(ex))
								{
									ULS.SendTraceTag(20726242U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Caught a critical exception reading the list item with ID {0}. {1}", new object[] { guid, ex });
									throw;
								}
								ULS.SendTraceTag(20726243U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Skip the list item with ID {0} since caught an exception while reading the item: {1}", new object[] { guid, ex });
							}
						}
						if ((long)num >= (long)((ulong)maxApp))
						{
							break;
						}
					}
					if (text == null)
					{
						goto Block_10;
					}
				}
				return list;
				Block_10:;
			}
			return list;
		}

		// Token: 0x0601214D RID: 74061 RVA: 0x006F46D0 File Offset: 0x006F28D0
		public List<SPCorporateCatalogAppMetadata> GetAllApps(uint maxApp)
		{
			return this.GetAllApps(maxApp, false, false);
		}

		// Token: 0x0601214E RID: 74062 RVA: 0x006F46DC File Offset: 0x006F28DC
		internal List<SPCorporateCatalogAppMetadata> GetAllApps(uint maxApp, bool returnUndeployedApps, bool queryAllFields)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "<Where><And>{0}{1}</And></Where>", new object[]
			{
				SPCorporateCatalogAccessorBase.GetCTypeExpression(),
				SPCorporateCatalogAccessorBase.GetValidPackageExpression()
			});
			return this.GetApps(text, maxApp, returnUndeployedApps, queryAllFields);
		}

		// Token: 0x0601214F RID: 74063 RVA: 0x006F471C File Offset: 0x006F291C
		internal List<InternalAppStateInfo> GetLatestAppStates()
		{
			ULS.SendTraceTag(20726272U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Fetching the app states from the app catalog at url {0}.", new object[] { SPUtility.GetFullUrl(this.CorporateCatalog.ParentWeb.Site, this.CorporateCatalog.DefaultViewUrl) });
			SPCorporateCatalogAccessorBase.SPAppStateFilter spappStateFilter = new SPCorporateCatalogAccessorBase.SPAppStateFilter(this);
			List<InternalAppStateInfo> appStates = spappStateFilter.GetAppStates();
			ULS.SendTraceTag(20726273U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Fetched the app states from the app catalog at url {0}.", new object[] { SPUtility.GetFullUrl(this.CorporateCatalog.ParentWeb.Site, this.CorporateCatalog.DefaultViewUrl) });
			return appStates;
		}

		// Token: 0x06012150 RID: 74064 RVA: 0x006F47BA File Offset: 0x006F29BA
		public List<InternalAppStateInfo> GetAppStates(ref string pagingInfo)
		{
			return this.GetAppStates(ref pagingInfo, this.site.WebApplication.MaxItemsPerThrottledOperation);
		}

		// Token: 0x06012151 RID: 74065 RVA: 0x006F47D4 File Offset: 0x006F29D4
		internal List<InternalAppStateInfo> GetAppStates(ref string pagingInfo, uint maxApp)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                    <And>\r\n                        <And>\r\n                            <Eq><FieldRef ID='{0}'/><Value Type='Boolean'>1</Value></Eq>\r\n                            <Eq><FieldRef ID='{1}'/><Value Type='Boolean'>1</Value></Eq>\r\n                        </And>\r\n                        <BeginsWith>\r\n                            <FieldRef ID='{2}'/>\r\n                            <Value Type='Text'>{3}</Value>\r\n                        </BeginsWith>\r\n                    </And>\r\n                </Where>\r\n                <GroupBy>\r\n                    <FieldRef ID='{4}' />\r\n                </GroupBy>", new object[]
			{
				GuidConstants.StatusFieldID,
				GuidConstants.IsValidAppPackageFieldID,
				GuidConstants.ContentTypeIDFieldID,
				"0x01010C",
				GuidConstants.ProductIDFieldID
			});
			SPListItemCollection splistItemCollection = null;
			List<InternalAppStateInfo> list = new List<InternalAppStateInfo>();
			pagingInfo = this.GetListItems(text, maxApp, SPCorporateCatalogAccessorBase.ViewFieldsForAppState, pagingInfo, out splistItemCollection);
			if (splistItemCollection != null)
			{
				foreach (object obj in splistItemCollection)
				{
					SPListItem splistItem = (SPListItem)obj;
					InternalAppStateInfo internalAppStateInfo = null;
					if (this.TryCreateAppStateInfo(splistItem, out internalAppStateInfo))
					{
						list.Add(internalAppStateInfo);
					}
					else
					{
						ULS.SendTraceTag(20726274U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Cannot create app state info from the list item with id '{0}'. Skip it.", new object[] { splistItem.UniqueId });
					}
				}
			}
			return list;
		}

		// Token: 0x06012152 RID: 74066 RVA: 0x006F48EC File Offset: 0x006F2AEC
		internal string GetListItems(string queryString, uint rowLimit, string viewFields, string pagingInfo, out SPListItemCollection listItemCollection)
		{
			string text = null;
			if (rowLimit < 1U || rowLimit > this.site.WebApplication.MaxItemsPerThrottledOperation)
			{
				ULS.SendTraceTag(20726275U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Specified row limit {0} is out of range.", new object[] { rowLimit });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_RowLimitOutOfRange", new object[0]));
			}
			using (new SPMonitoredScope("SPCorporateCatalogAccessor.GetListItems", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPRequestUsageCounter()
			}))
			{
				SPQuery spquery = new SPQuery();
				spquery.Query = queryString;
				spquery.RowLimit = rowLimit;
				spquery.ViewFieldsOnly = true;
				if (!string.IsNullOrEmpty(viewFields))
				{
					spquery.ViewFields = viewFields;
				}
				spquery.ViewAttributes = "Scope=\"Recursive\"";
				if (!string.IsNullOrEmpty(pagingInfo))
				{
					spquery.ListItemCollectionPosition = new SPListItemCollectionPosition(pagingInfo);
				}
				bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
				try
				{
					SPSecurity.CatchAccessDeniedException = false;
					listItemCollection = this.CorporateCatalog.GetItems(spquery);
				}
				finally
				{
					SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
				}
				if (listItemCollection.ListItemCollectionPosition != null)
				{
					text = listItemCollection.ListItemCollectionPosition.PagingInfo;
				}
			}
			return text;
		}

		// Token: 0x06012153 RID: 74067 RVA: 0x006F4A28 File Offset: 0x006F2C28
		public List<SPAppMetadata> GetFeaturedApps(SPAppSubtype subtype, uint maxApp)
		{
			string text = null;
			if (!SPAppSubtypeHelper.IsValidSubtype(subtype))
			{
				SPCorporateCatalogAccessorBase.HandleInvalidSubtype(subtype);
			}
			else if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				text = SPCorporateCatalogAccessorBase.BuildQueryForGetFeaturedApps(subtype, CultureInfo.CurrentUICulture.LCID);
			}
			else
			{
				text = SPCorporateCatalogAccessorBase.BuildQueryForGetFeaturedApps(subtype, CultureInfo.CurrentUICulture.LCID);
			}
			List<SPAppMetadata> list = new List<SPAppMetadata>();
			IEnumerable<SPCorporateCatalogAppMetadata> apps = this.GetApps(text, maxApp, false, false);
			int num = 0;
			foreach (SPCorporateCatalogAppMetadata spcorporateCatalogAppMetadata in SPCorporateCatalogAccessorBase.RemoveDuplicateApps(apps))
			{
				list.Add(spcorporateCatalogAppMetadata);
				num++;
				if ((long)num >= (long)((ulong)maxApp))
				{
					break;
				}
			}
			return list;
		}

		// Token: 0x06012154 RID: 74068 RVA: 0x006F4AD8 File Offset: 0x006F2CD8
		internal SPAppMetadataDetail GetAppDetails(string id)
		{
			Guid appID = SPCorporateCatalogAccessorBase.GetAppID(id);
			SPAppMetadataDetail spappMetadataDetail = null;
			try
			{
				SPListItem itemByUniqueId = this.CorporateCatalog.GetItemByUniqueId(appID);
				spappMetadataDetail = new SPCorporateCatalogAppMetadataDetail(itemByUniqueId, this.clientWeb, this.Catalog);
			}
			catch (ArgumentException)
			{
			}
			if (spappMetadataDetail == null)
			{
				spappMetadataDetail = this.GetAppDetailsByProductID(appID);
			}
			return spappMetadataDetail;
		}

		// Token: 0x06012155 RID: 74069 RVA: 0x006F4B88 File Offset: 0x006F2D88
		public SPAppMetadataDetail GetAppDetailsByProductID(Guid productID)
		{
			Version maxVersion = null;
			string text;
			if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
			{
				text = SPCorporateCatalogAccessorBase.ViewFieldsForAppMetadataDetailsLegacy;
			}
			else
			{
				text = SPCorporateCatalogAccessorBase.ViewFieldsForAppMetadataDetails;
			}
			List<SPListItem> list = this.ProcessAllListItemsWithSpecifiedProductID<SPListItem>(productID, text, delegate(SPListItem listItem, ref List<SPListItem> resultList)
			{
				Version appVersion = SPCorporateCatalogAccessorBase.GetAppVersion(listItem);
				if (appVersion != null)
				{
					if (maxVersion == null || appVersion > maxVersion)
					{
						maxVersion = appVersion;
						resultList = new List<SPListItem>();
					}
					resultList.Add(listItem);
				}
				return false;
			});
			if (list.Count == 0)
			{
				ULS.SendTraceTag(20726276U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The SharePoint App with ID {0} does not exist in Corporate Catalog.", new object[] { productID });
				throw new SPException(SPResource.GetString("CorpCuratedGalleryException_AppDetailsRemoved", new object[0]));
			}
			SPListItem splistItem = null;
			SPListItem splistItem2 = null;
			foreach (SPListItem splistItem3 in list)
			{
				string text2 = splistItem3[GuidConstants.MetadataLocaleFieldID] as string;
				int num;
				if (!string.IsNullOrWhiteSpace(text2) && int.TryParse(text2, out num) && num == CultureInfo.CurrentUICulture.LCID)
				{
					splistItem = splistItem3;
					break;
				}
				if (splistItem2 == null)
				{
					object obj = splistItem3[GuidConstants.IsDefaultMetadataLocaleFieldID];
					if (obj != null && (bool)obj)
					{
						splistItem2 = splistItem3;
					}
				}
			}
			if (splistItem != null)
			{
				return new SPCorporateCatalogAppMetadataDetail(splistItem, this.clientWeb, this.Catalog);
			}
			if (splistItem2 != null)
			{
				return new SPCorporateCatalogAppMetadataDetail(splistItem2, this.clientWeb, this.Catalog);
			}
			return new SPCorporateCatalogAppMetadataDetail(list[0], this.clientWeb, this.Catalog);
		}

		// Token: 0x06012156 RID: 74070 RVA: 0x006F4D08 File Offset: 0x006F2F08
		public List<OfficeCategory> GetCategories()
		{
			List<OfficeCategory> list = new List<OfficeCategory>();
			SPFieldChoice spfieldChoice = this.CorporateCatalog.Fields[GuidConstants.SPAppCategoryFieldID] as SPFieldChoice;
			list.Add(new OfficeCategory(new Dictionary<string, object>())
			{
				ID = "All",
				Title = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_CategoryAll", new object[0])
			});
			if (spfieldChoice != null)
			{
				foreach (string text in spfieldChoice.Choices)
				{
					list.Add(new OfficeCategory(new Dictionary<string, object>())
					{
						ID = text,
						Title = text
					});
				}
			}
			return list;
		}

		// Token: 0x06012157 RID: 74071 RVA: 0x006F4DE0 File Offset: 0x006F2FE0
		internal Stream GetAppPackage(string id)
		{
			Guid appID = SPCorporateCatalogAccessorBase.GetAppID(id);
			Stream stream = null;
			try
			{
				SPListItem itemByUniqueId = this.CorporateCatalog.GetItemByUniqueId(appID);
				if (itemByUniqueId.File == null)
				{
					ULS.SendTraceTag(20726277U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The SharePoint App with list item unique ID {0} does not exist in Corporate Catalog.", new object[] { appID });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_AppWithSpecifiedIDNotExist", new object[] { id }));
				}
				if (itemByUniqueId != null)
				{
					stream = itemByUniqueId.File.OpenBinaryStream();
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(20726278U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The SharePoint App with list item unique ID {0} does not exist in Corporate Catalog.", new object[] { appID });
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_AppWithSpecifiedIDNotExist", new object[] { id });
				throw new SPException(@string, ex);
			}
			return stream;
		}

		// Token: 0x06012158 RID: 74072 RVA: 0x006F4ED0 File Offset: 0x006F30D0
		internal Stream GetAppPackage(int listItemId)
		{
			SPListItem listItemById = this.GetListItemById(listItemId, new string[0]);
			if (listItemById == null || listItemById.File == null)
			{
				ULS.SendTraceTag(20726279U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The SharePoint App with list item Id {0} does not exist in Corporate Catalog.", new object[] { listItemId });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_AppWithSpecifiedIDNotExist", new object[] { listItemId }));
			}
			return listItemById.File.OpenBinaryStream();
		}

		// Token: 0x06012159 RID: 74073 RVA: 0x006F4F50 File Offset: 0x006F3150
		internal Stream GetAppPackageByProductID(string productIdString)
		{
			string appIdWithProductID = this.GetAppIdWithProductID(productIdString, null);
			return this.GetAppPackage(appIdWithProductID);
		}

		// Token: 0x0601215A RID: 74074 RVA: 0x006F4F70 File Offset: 0x006F3170
		internal Stream GetAppPackageByProductID(Guid productID, Version appVersion)
		{
			string appIdWithProductID = this.GetAppIdWithProductID(productID.ToString("B", CultureInfo.InvariantCulture), appVersion);
			return this.GetAppPackage(appIdWithProductID);
		}

		// Token: 0x0601215B RID: 74075 RVA: 0x006F502C File Offset: 0x006F322C
		internal string GetAppIdWithProductID(string productIdString, Version appVersion)
		{
			Guid guid;
			if (!Guid.TryParse(productIdString, out guid))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", new object[] { productIdString }));
			}
			Version maxVersion = null;
			string viewFieldsXml = SPCorporateCatalogAccessorBase.GetViewFieldsXml(new Guid[]
			{
				GuidConstants.VersionFieldID,
				SPBuiltInFieldId.FileLeafRef,
				SPBuiltInFieldId.UniqueId
			});
			List<SPListItem> list = this.ProcessAllListItemsWithSpecifiedProductID<SPListItem>(guid, viewFieldsXml, delegate(SPListItem listItem, ref List<SPListItem> resultList)
			{
				Version appVersion2 = SPCorporateCatalogAccessorBase.GetAppVersion(listItem);
				if (appVersion != null)
				{
					if (appVersion2 == appVersion && listItem.File != null)
					{
						resultList.Add(listItem);
						return true;
					}
				}
				else if (maxVersion == null || maxVersion < appVersion2)
				{
					if (maxVersion != null)
					{
						resultList = new List<SPListItem>();
					}
					resultList.Add(listItem);
					maxVersion = appVersion2;
				}
				return false;
			});
			if (list.Count <= 0)
			{
				return null;
			}
			return list[0].UniqueId.ToString("B", CultureInfo.InvariantCulture);
		}

		// Token: 0x0601215C RID: 74076 RVA: 0x006F5130 File Offset: 0x006F3330
		internal Version[] GetAppVersions(Guid productID)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' />", new object[] { "AppVersion" });
			List<Version> list = this.ProcessAllListItemsWithSpecifiedProductID<Version>(productID, text, delegate(SPListItem listItem, ref List<Version> resultList)
			{
				Version appVersion = SPCorporateCatalogAccessorBase.GetAppVersion(listItem);
				if (appVersion != null && !resultList.Contains(appVersion))
				{
					resultList.Add(appVersion);
				}
				return false;
			});
			return list.ToArray();
		}

		// Token: 0x0601215D RID: 74077 RVA: 0x006F518C File Offset: 0x006F338C
		internal static string BuildQueryForGetApps(SPAppSubtype subtype, int lcid)
		{
			string ctypeExpression = SPCorporateCatalogAccessorBase.GetCTypeExpression();
			string enabledExpression = SPCorporateCatalogAccessorBase.GetEnabledExpression();
			string validPackageExpression = SPCorporateCatalogAccessorBase.GetValidPackageExpression();
			string languageExpression = SPCorporateCatalogAccessorBase.GetLanguageExpression(lcid);
			string text = null;
			if (!SPAppSubtypeHelper.IsValidSubtype(subtype))
			{
				SPCorporateCatalogAccessorBase.HandleInvalidSubtype(subtype);
			}
			else if (SPAppSubtypeHelper.DoesIncludeAllSubtypes(subtype))
			{
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					text = SPCorporateCatalogAccessorBase.GetQueryAllExpressions(new string[] { ctypeExpression, enabledExpression, validPackageExpression, languageExpression });
				}
				else
				{
					text = SPCorporateCatalogAccessorBase.GetQueryAllExpressions(new string[] { ctypeExpression, enabledExpression, validPackageExpression, languageExpression });
				}
			}
			else
			{
				string subtypeFilterExpression = SPCorporateCatalogAccessorBase.GetSubtypeFilterExpression(subtype);
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					text = SPCorporateCatalogAccessorBase.GetQueryAllExpressions(new string[] { subtypeFilterExpression, ctypeExpression, enabledExpression, validPackageExpression, languageExpression });
				}
				else
				{
					text = SPCorporateCatalogAccessorBase.GetQueryAllExpressions(new string[] { subtypeFilterExpression, ctypeExpression, enabledExpression, validPackageExpression, languageExpression });
				}
			}
			return text;
		}

		// Token: 0x0601215E RID: 74078 RVA: 0x006F5294 File Offset: 0x006F3494
		internal static string BuildQueryForGetFeaturedApps(SPAppSubtype subtype, int lcid)
		{
			string text;
			if (SPAppSubtypeHelper.DoesIncludeAllSubtypes(subtype))
			{
				text = SPCorporateCatalogAccessorBase.GetQueryAllExpressions(new string[]
				{
					SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{B9D82342-9580-4BA1-9742-174CFCCBC77F}"),
					SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{0985248F-8044-4C6F-B535-EB3AC2773D44}"),
					SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{01DF698E-7495-428C-A04F-99C8EDA6B3CD}"),
					SPCorporateCatalogAccessorBase.GetLanguageExpression(lcid)
				});
			}
			else
			{
				text = SPCorporateCatalogAccessorBase.GetQueryAllExpressions(new string[]
				{
					SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{B9D82342-9580-4BA1-9742-174CFCCBC77F}"),
					SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{0985248F-8044-4C6F-B535-EB3AC2773D44}"),
					SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{01DF698E-7495-428C-A04F-99C8EDA6B3CD}"),
					SPCorporateCatalogAccessorBase.GetSubtypeFilterExpression(subtype),
					SPCorporateCatalogAccessorBase.GetLanguageExpression(lcid)
				});
			}
			return text;
		}

		// Token: 0x17005803 RID: 22531
		// (get) Token: 0x0601215F RID: 74079 RVA: 0x006F5334 File Offset: 0x006F3534
		private SPList CorporateCatalog
		{
			get
			{
				if (this.corporateCatalog == null)
				{
					this.corporateCatalog = this.site.RootWeb.Lists.GetListById(this.corporateCatalogId, false);
					if (this.corporateCatalog == null)
					{
						ULS.SendTraceTag(20726280U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "A Corporate Catalog does not exist on the hosting site {0}.", new object[] { this.site.RootWeb.ServerRelativeUrl });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_CorporateCatalogNotExist", new object[] { this.corporateCatalogId, this.hostSiteId }));
					}
				}
				return this.corporateCatalog;
			}
		}

		// Token: 0x06012160 RID: 74080 RVA: 0x006F53E8 File Offset: 0x006F35E8
		private bool TryCreateAppStateInfo(SPListItem listItem, out InternalAppStateInfo appStateInfo)
		{
			appStateInfo = null;
			if (listItem.Fields[GuidConstants.ProductIDFieldID] == null)
			{
				ULS.SendTraceTag(20726282U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Product ID field does not exist.");
				return false;
			}
			string text = listItem[GuidConstants.ProductIDFieldID] as string;
			Guid guid;
			if (string.IsNullOrWhiteSpace(text) || !Guid.TryParse(text, out guid))
			{
				ULS.SendTraceTag(20726281U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid product Id '{0}'", new object[] { text });
				return false;
			}
			if (listItem.Fields[GuidConstants.VersionFieldID] == null)
			{
				ULS.SendTraceTag(20726284U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Version field does not exist.");
				return false;
			}
			string text2 = listItem[GuidConstants.VersionFieldID] as string;
			Version version;
			if (string.IsNullOrWhiteSpace(text2) || !Version.TryParse(text2, out version))
			{
				ULS.SendTraceTag(20726283U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid app version '{0}' for app with product Id '{0}'", new object[] { text2, guid });
				return false;
			}
			appStateInfo = new InternalAppStateInfo(guid, this.webApplicationId, this.subscriptionId, version, AppState.OK);
			return true;
		}

		// Token: 0x06012161 RID: 74081 RVA: 0x006F5504 File Offset: 0x006F3704
		private SPListItem GetListItemById(int listItemId, params string[] fields)
		{
			SPListItem itemByIdSelectedFields;
			try
			{
				itemByIdSelectedFields = this.CorporateCatalog.GetItemByIdSelectedFields(listItemId, fields);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(20726285U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The SharePoint App with list item ID {0} does not exist in Corporate Catalog.", new object[] { listItemId });
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_AppWithSpecifiedIDNotExist", new object[] { listItemId });
				throw new SPException(@string, ex);
			}
			return itemByIdSelectedFields;
		}

		// Token: 0x06012162 RID: 74082 RVA: 0x006F5588 File Offset: 0x006F3788
		private static Guid GetAppID(string idString)
		{
			Guid guid;
			if (!Guid.TryParse(idString, out guid))
			{
				ULS.SendTraceTag(20726286U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid SharePoint App ID: {0}.", new object[] { idString });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidAppID", new object[] { idString }));
			}
			return guid;
		}

		// Token: 0x06012163 RID: 74083 RVA: 0x006F55E4 File Offset: 0x006F37E4
		private string GetQueryForSpecifiedProductID(Guid productID)
		{
			return string.Format(CultureInfo.InvariantCulture, "\r\n                <Where>\r\n                    <And>\r\n                        <Eq><FieldRef ID='{0}'/><Value Type='Guid'>{1}</Value></Eq>\r\n                        <Eq><FieldRef ID='{2}'/><Value Type='Boolean'>1</Value></Eq>\r\n                    </And>\r\n                </Where>", new object[]
			{
				GuidConstants.ProductIDFieldID,
				productID,
				GuidConstants.StatusFieldID
			});
		}

		// Token: 0x06012164 RID: 74084 RVA: 0x006F5630 File Offset: 0x006F3830
		private static void HandleInvalidSubtype(SPAppSubtype subtype)
		{
			ULS.SendTraceTag(20726287U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "Invalid App subtype {0}.", new object[] { subtype });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidAppSubtype", new object[] { subtype }));
		}

		// Token: 0x06012165 RID: 74085 RVA: 0x006F568C File Offset: 0x006F388C
		private static string GetSubtypeFilterExpression(SPAppSubtype subtype)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<In><FieldRef ID='{0}' /><Values>", new object[] { GuidConstants.AppSubtypeIDFieldID });
			foreach (object obj in Enum.GetValues(typeof(SPAppSubtype)))
			{
				SPAppSubtype spappSubtype = (SPAppSubtype)obj;
				if (spappSubtype != SPAppSubtype.All && spappSubtype != SPAppSubtype.None && (subtype & spappSubtype) == spappSubtype)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type='Integer'>{0}</Value>", new object[] { (int)spappSubtype });
				}
			}
			stringBuilder.Append("</Values></In>");
			return stringBuilder.ToString();
		}

		// Token: 0x06012166 RID: 74086 RVA: 0x006F575C File Offset: 0x006F395C
		private List<T> ProcessAllListItemsWithSpecifiedProductID<T>(Guid productID, string viewFields, ProcessListItem<T> filterListItem)
		{
			uint num = 30U;
			if (num > this.site.WebApplication.MaxItemsPerThrottledOperation)
			{
				num = this.site.WebApplication.MaxItemsPerThrottledOperation;
			}
			string queryForSpecifiedProductID = this.GetQueryForSpecifiedProductID(productID);
			SPListItemCollection splistItemCollection = null;
			string text = null;
			List<T> list = new List<T>();
			do
			{
				text = this.GetListItems(queryForSpecifiedProductID, num, viewFields, text, out splistItemCollection);
				foreach (object obj in splistItemCollection)
				{
					SPListItem splistItem = (SPListItem)obj;
					bool flag = filterListItem(splistItem, ref list);
					if (flag)
					{
						return list;
					}
				}
			}
			while (text != null);
			return list;
		}

		// Token: 0x06012167 RID: 74087 RVA: 0x006F5818 File Offset: 0x006F3A18
		private static Version GetAppVersion(SPListItem item)
		{
			string text = item[GuidConstants.VersionFieldID] as string;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			Version version;
			if (!Version.TryParse(text, out version))
			{
				return null;
			}
			return version;
		}

		// Token: 0x06012168 RID: 74088 RVA: 0x006F5850 File Offset: 0x006F3A50
		private static string GetViewFieldsXml(Guid[] viewFieldIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Guid guid in viewFieldIds)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef ID='{0}' />", new object[] { guid });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06012169 RID: 74089 RVA: 0x006F58AC File Offset: 0x006F3AAC
		private static string GetQueryAllExpressions(params string[] expressions)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			int i;
			for (i = 0; i < expressions.Length - 1; i++)
			{
				stringBuilder.Append("<And>");
				stringBuilder.Append(expressions[i]);
			}
			stringBuilder.Append(expressions[i]);
			for (i = 0; i < expressions.Length - 1; i++)
			{
				stringBuilder.Append("</And>");
			}
			stringBuilder.Append("</Where>");
			return stringBuilder.ToString();
		}

		// Token: 0x0601216A RID: 74090 RVA: 0x006F592C File Offset: 0x006F3B2C
		private static string GetBooleanFieldIsTrueExpression(string fieldId)
		{
			return string.Format(CultureInfo.InvariantCulture, "<{0}><FieldRef ID='{1}'/><Value Type='{2}'>{3}</Value></{0}>", new object[] { "Eq", fieldId, "Boolean", "1" });
		}

		// Token: 0x0601216B RID: 74091 RVA: 0x006F596C File Offset: 0x006F3B6C
		private static string GetValidPackageExpression()
		{
			return SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{01DF698E-7495-428C-A04F-99C8EDA6B3CD}");
		}

		// Token: 0x0601216C RID: 74092 RVA: 0x006F5978 File Offset: 0x006F3B78
		private static string GetCTypeExpression()
		{
			return string.Format(CultureInfo.InvariantCulture, "<{0}><FieldRef ID='{1}'/><Value Type='{2}'>{3}</Value></{0}>", new object[] { "BeginsWith", "{03e45e84-1992-4d42-9116-26f756012634}", "Text", "0x01010C" });
		}

		// Token: 0x0601216D RID: 74093 RVA: 0x006F59BE File Offset: 0x006F3BBE
		private static string GetEnabledExpression()
		{
			return SPCorporateCatalogAccessorBase.GetBooleanFieldIsTrueExpression("{0985248F-8044-4C6F-B535-EB3AC2773D44}");
		}

		// Token: 0x0601216E RID: 74094 RVA: 0x006F59CC File Offset: 0x006F3BCC
		private static string GetLanguageExpression(int lcid)
		{
			return string.Format(CultureInfo.InvariantCulture, "<Or><Eq><FieldRef ID='{0}' /><Value Type='Text'>{1}</Value></Eq><Eq><FieldRef ID='{2}' /><Value Type='Boolean'>1</Value></Eq></Or>", new object[]
			{
				GuidConstants.MetadataLocaleFieldID,
				lcid,
				GuidConstants.IsDefaultMetadataLocaleFieldID
			});
		}

		// Token: 0x0601216F RID: 74095 RVA: 0x006F5A2C File Offset: 0x006F3C2C
		private static IEnumerable<SPCorporateCatalogAppMetadata> Sort(IEnumerable<SPCorporateCatalogAppMetadata> apps, CorporateCatalogSortOption sort)
		{
			IEnumerable<SPCorporateCatalogAppMetadata> enumerable;
			switch (sort)
			{
			case CorporateCatalogSortOption.ByTitleAscending:
				enumerable = apps.OrderBy<SPCorporateCatalogAppMetadata, string>((SPCorporateCatalogAppMetadata appMetadata) => appMetadata.Title, StringComparer.Create(CultureInfo.CurrentCulture, true));
				break;
			case CorporateCatalogSortOption.ByDateDescending:
				enumerable = apps.OrderByDescending<SPCorporateCatalogAppMetadata, DateTime>((SPCorporateCatalogAppMetadata appMetadata) => appMetadata.License.AppearanceDate);
				break;
			default:
				enumerable = apps;
				break;
			}
			return enumerable;
		}

		// Token: 0x06012170 RID: 74096 RVA: 0x006F5AE0 File Offset: 0x006F3CE0
		private static IEnumerable<SPCorporateCatalogAppMetadata> RemoveDuplicateApps(IEnumerable<SPCorporateCatalogAppMetadata> apps)
		{
			IEnumerable<SPCorporateCatalogAppMetadata> enumerable = apps.OrderBy<SPCorporateCatalogAppMetadata, SPCorporateCatalogAccessorBase.AppMetadataKey>((SPCorporateCatalogAppMetadata appMetadata) => new SPCorporateCatalogAccessorBase.AppMetadataKey
			{
				ProductId = appMetadata.ProductId,
				Version = appMetadata.Version,
				IsDefaultAppMetadataLocale = appMetadata.IsDefaultLanguage
			}, new SPCorporateCatalogAccessorBase.AppMetadataKeyComparer());
			List<SPCorporateCatalogAppMetadata> list = new List<SPCorporateCatalogAppMetadata>();
			Guid guid = Guid.Empty;
			string text = null;
			foreach (SPCorporateCatalogAppMetadata spcorporateCatalogAppMetadata in enumerable)
			{
				if (guid != spcorporateCatalogAppMetadata.ProductId || !string.Equals(text, spcorporateCatalogAppMetadata.Version))
				{
					list.Add(spcorporateCatalogAppMetadata);
					guid = spcorporateCatalogAppMetadata.ProductId;
					text = spcorporateCatalogAppMetadata.Version;
				}
			}
			return list;
		}

		// Token: 0x06012171 RID: 74097 RVA: 0x006F5B98 File Offset: 0x006F3D98
		private static bool ContainsString(string str1, string str2)
		{
			return str1 != null && str1.IndexOf(str2, StringComparison.CurrentCultureIgnoreCase) >= 0;
		}

		// Token: 0x0400BCB1 RID: 48305
		private const string OpEq = "Eq";

		// Token: 0x0400BCB2 RID: 48306
		private const string OpNeq = "Neq";

		// Token: 0x0400BCB3 RID: 48307
		private const string OpContains = "Contains";

		// Token: 0x0400BCB4 RID: 48308
		private const string OpBeginsWith = "BeginsWith";

		// Token: 0x0400BCB5 RID: 48309
		private const string TypeNote = "Note";

		// Token: 0x0400BCB6 RID: 48310
		private const string TypeText = "Text";

		// Token: 0x0400BCB7 RID: 48311
		private const string TypeBoolean = "Boolean";

		// Token: 0x0400BCB8 RID: 48312
		private const string TypeChoice = "Choice";

		// Token: 0x0400BCB9 RID: 48313
		private const string Yes = "1";

		// Token: 0x0400BCBA RID: 48314
		private const string No = "0";

		// Token: 0x0400BCBB RID: 48315
		private const string OperationFormat = "<{0}><FieldRef ID='{1}'/><Value Type='{2}'>{3}</Value></{0}>";

		// Token: 0x0400BCBC RID: 48316
		private const string OrderByFormat = "<OrderBy><FieldRef ID='{0}' Ascending = '{1}'/></OrderBy>";

		// Token: 0x0400BCBD RID: 48317
		private const string FieldrefByNameFormat = "<FieldRef Name='{0}' />";

		// Token: 0x0400BCBE RID: 48318
		private const string FieldrefByIDFormat = "<FieldRef ID='{0}' />";

		// Token: 0x0400BCBF RID: 48319
		private const string ViewAttributeRecursiveScope = "Scope=\"Recursive\"";

		// Token: 0x0400BCC0 RID: 48320
		private const string xpathToChoice = "/Field/CHOICES/CHOICE";

		// Token: 0x0400BCC1 RID: 48321
		internal static Guid SiteCollectionCatalogKillSwitch = new Guid("{AD36CA0B-DFB1-4074-8C88-6492E2D7B78E}");

		// Token: 0x0400BCC2 RID: 48322
		private static string ViewFieldsForAppMetadataDetails = SPCorporateCatalogAccessorBase.GetViewFieldsXml(SPCorporateCatalogAppMetadataDetail.FieldIds);

		// Token: 0x0400BCC3 RID: 48323
		private static string ViewFieldsForAppMetadataDetailsLegacy = SPCorporateCatalogAccessorBase.GetViewFieldsXml(SPCorporateCatalogAppMetadataDetail.FieldIdsLegacy);

		// Token: 0x0400BCC4 RID: 48324
		private static string ViewFieldsForAppMetadata = SPCorporateCatalogAccessorBase.GetViewFieldsXml(SPCorporateCatalogAppMetadata.FieldIds);

		// Token: 0x0400BCC5 RID: 48325
		private static string ViewFieldsForAppMetadataLegacy = SPCorporateCatalogAccessorBase.GetViewFieldsXml(SPCorporateCatalogAppMetadata.FieldIdsLegacy);

		// Token: 0x0400BCC6 RID: 48326
		private static string ViewFieldsForAppMetadataLegacyBeforeDeployCurrentVersion = SPCorporateCatalogAccessorBase.GetViewFieldsXml(SPCorporateCatalogAppMetadata.FieldIdsLegacyBeforeDeployCurrentVersion);

		// Token: 0x0400BCC7 RID: 48327
		private static string ViewFieldsForAppState = SPCorporateCatalogAccessorBase.GetViewFieldsXml(InternalAppStateInfo.FieldIds);

		// Token: 0x0400BCC8 RID: 48328
		protected Guid hostSiteId;

		// Token: 0x0400BCC9 RID: 48329
		protected Guid corporateCatalogId;

		// Token: 0x0400BCCA RID: 48330
		protected SPSite site;

		// Token: 0x0400BCCB RID: 48331
		private SPList corporateCatalog;

		// Token: 0x0400BCCC RID: 48332
		protected SPWeb clientWeb;

		// Token: 0x0400BCCD RID: 48333
		protected Guid subscriptionId;

		// Token: 0x0400BCCE RID: 48334
		protected Guid webApplicationId;

		// Token: 0x02001C95 RID: 7317
		internal class SPAppStateFilter
		{
			// Token: 0x06012178 RID: 74104 RVA: 0x006F5C2A File Offset: 0x006F3E2A
			internal SPAppStateFilter(ISPCorporateCatalogAccessor corporateCatalogAccessor)
			{
				if (corporateCatalogAccessor == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(20726288U, ULSCat.msoulscat_WSS_AppMarketplace, "corporateCatalogAccessor", typeof(ArgumentNullException));
				}
				this.corporateCatalogAccessor = corporateCatalogAccessor;
			}

			// Token: 0x06012179 RID: 74105 RVA: 0x006F5C68 File Offset: 0x006F3E68
			private List<InternalAppStateInfo> GetAppStatesCollectionOfNextProductId()
			{
				List<InternalAppStateInfo> list = new List<InternalAppStateInfo>();
				Guid guid = Guid.Empty;
				InternalAppStateInfo currentAppStateInfo;
				while ((currentAppStateInfo = this.GetCurrentAppStateInfo()) != null && (guid == Guid.Empty || currentAppStateInfo.ProductIdAsGuid == guid))
				{
					if (guid == Guid.Empty)
					{
						guid = currentAppStateInfo.ProductIdAsGuid;
					}
					list.Add(currentAppStateInfo);
					this.RemoveCurrentAppStateInfo();
				}
				return list;
			}

			// Token: 0x0601217A RID: 74106 RVA: 0x006F5CCC File Offset: 0x006F3ECC
			private void RemoveCurrentAppStateInfo()
			{
				if (this.allAppStateInfoCollection.Count > 0)
				{
					this.allAppStateInfoCollection.RemoveAt(0);
				}
			}

			// Token: 0x0601217B RID: 74107 RVA: 0x006F5CE8 File Offset: 0x006F3EE8
			private InternalAppStateInfo GetCurrentAppStateInfo()
			{
				InternalAppStateInfo internalAppStateInfo = null;
				if (this.allAppStateInfoCollection.Count == 0 && !this.endOfCatalog)
				{
					this.allAppStateInfoCollection.AddRange(this.corporateCatalogAccessor.GetAppStates(ref this.pagingInfo));
					if (this.pagingInfo == null)
					{
						this.endOfCatalog = true;
					}
				}
				if (this.allAppStateInfoCollection.Count != 0)
				{
					internalAppStateInfo = this.allAppStateInfoCollection[0];
				}
				else
				{
					this.endOfCatalog = true;
				}
				return internalAppStateInfo;
			}

			// Token: 0x0601217C RID: 74108 RVA: 0x006F5D70 File Offset: 0x006F3F70
			internal List<InternalAppStateInfo> GetAppStates()
			{
				List<InternalAppStateInfo> list = new List<InternalAppStateInfo>();
				List<InternalAppStateInfo> list2 = this.GetAppStatesCollectionOfNextProductId();
				while (list2.Count > 0)
				{
					list2.Sort((InternalAppStateInfo first, InternalAppStateInfo second) => second.Version.CompareTo(first.Version));
					list.Add(list2[0]);
					list2 = this.GetAppStatesCollectionOfNextProductId();
				}
				return list;
			}

			// Token: 0x0400BCD3 RID: 48339
			private ISPCorporateCatalogAccessor corporateCatalogAccessor;

			// Token: 0x0400BCD4 RID: 48340
			private List<InternalAppStateInfo> allAppStateInfoCollection = new List<InternalAppStateInfo>();

			// Token: 0x0400BCD5 RID: 48341
			private string pagingInfo;

			// Token: 0x0400BCD6 RID: 48342
			private bool endOfCatalog;
		}

		// Token: 0x02001C96 RID: 7318
		private class AppMetadataKey
		{
			// Token: 0x17005804 RID: 22532
			// (get) Token: 0x0601217E RID: 74110 RVA: 0x006F5DCD File Offset: 0x006F3FCD
			// (set) Token: 0x0601217F RID: 74111 RVA: 0x006F5DD5 File Offset: 0x006F3FD5
			internal Guid ProductId { get; set; }

			// Token: 0x17005805 RID: 22533
			// (get) Token: 0x06012180 RID: 74112 RVA: 0x006F5DDE File Offset: 0x006F3FDE
			// (set) Token: 0x06012181 RID: 74113 RVA: 0x006F5DE6 File Offset: 0x006F3FE6
			internal string Version { get; set; }

			// Token: 0x17005806 RID: 22534
			// (get) Token: 0x06012182 RID: 74114 RVA: 0x006F5DEF File Offset: 0x006F3FEF
			// (set) Token: 0x06012183 RID: 74115 RVA: 0x006F5DF7 File Offset: 0x006F3FF7
			internal bool IsDefaultAppMetadataLocale { get; set; }
		}

		// Token: 0x02001C97 RID: 7319
		private class AppMetadataKeyComparer : IComparer<SPCorporateCatalogAccessorBase.AppMetadataKey>
		{
			// Token: 0x06012185 RID: 74117 RVA: 0x006F5E08 File Offset: 0x006F4008
			public int Compare(SPCorporateCatalogAccessorBase.AppMetadataKey key1, SPCorporateCatalogAccessorBase.AppMetadataKey key2)
			{
				if (key1.ProductId != key2.ProductId)
				{
					return key1.ProductId.CompareTo(key2.ProductId);
				}
				if (!string.Equals(key1.Version, key2.Version, StringComparison.OrdinalIgnoreCase))
				{
					return string.Compare(key1.Version, key2.Version, StringComparison.OrdinalIgnoreCase);
				}
				return key1.IsDefaultAppMetadataLocale.CompareTo(key2.IsDefaultAppMetadataLocale);
			}
		}
	}
}
