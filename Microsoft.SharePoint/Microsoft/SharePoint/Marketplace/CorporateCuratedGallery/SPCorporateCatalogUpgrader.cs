using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA5 RID: 7333
	internal class SPCorporateCatalogUpgrader
	{
		// Token: 0x0601228F RID: 74383 RVA: 0x006FB5E6 File Offset: 0x006F97E6
		internal SPCorporateCatalogUpgrader(SPList corporateCatalog, SPLog log)
			: this(corporateCatalog, true, log)
		{
		}

		// Token: 0x06012290 RID: 74384 RVA: 0x006FB5F4 File Offset: 0x006F97F4
		internal SPCorporateCatalogUpgrader(SPList corporateCatalog, bool validateListTemplate, SPLog log)
		{
			if (corporateCatalog == null)
			{
				throw new ArgumentNullException("corporateCatalog");
			}
			if (log == null)
			{
				throw new ArgumentNullException("log");
			}
			this.log = log;
			if (validateListTemplate && corporateCatalog.TemplateFeatureId != GuidConstants.CorporateCatalogFeatureID)
			{
				this.log.ErrorTag(2474061U, "List {0} was not created from the Corporate Catalog list template", new object[] { corporateCatalog.Title });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ListMustBeCorporateCatalog", new object[0]));
			}
			this.corporateCatalog = corporateCatalog;
		}

		// Token: 0x06012291 RID: 74385 RVA: 0x006FB687 File Offset: 0x006F9887
		internal void UpdateViewFields(int baseViewID, IList<string> viewFieldsToBeRemoved, IList<string> viewFieldsToBeAdded)
		{
			SPCorporateCuratedGalleryHelper.UpdateViewFields(this.corporateCatalog, baseViewID, viewFieldsToBeRemoved, viewFieldsToBeAdded, this.log);
		}

		// Token: 0x06012292 RID: 74386 RVA: 0x006FB6A0 File Offset: 0x006F98A0
		internal void EnsureDisabledContentView()
		{
			this.EnsureView(11, "$Resources:core,Marketplace_CorporateCatalog_DisabledContentView;", "<Where><Or><Eq><FieldRef Name=\"IsValidAppPackage\" /><Value Type=\"Boolean\">0</Value></Eq><Eq><FieldRef Name=\"IsAppPackageEnabled\" /><Value Type=\"Boolean\">0</Value></Eq></Or></Where>", new string[] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "IsValidAppPackage", "FileLeafRef" });
		}

		// Token: 0x06012293 RID: 74387 RVA: 0x006FB71C File Offset: 0x006F991C
		internal void EnsureView(int baseViewID, string viewName, string viewQuery, params string[] viewFields)
		{
			IList<SPView> viewsByBaseViewId = this.GetViewsByBaseViewId(this.corporateCatalog.Views, baseViewID);
			if (viewsByBaseViewId.Count == 0)
			{
				this.log.InfoTag(2474062U, "Creating view with base view ID {0} for App Catalog on site {1}", new object[]
				{
					baseViewID,
					this.corporateCatalog.ParentWebUrl
				});
				Dictionary<Guid, SPView> dictionary = new Dictionary<Guid, SPView>();
				foreach (object obj in this.corporateCatalog.Views)
				{
					SPView spview = (SPView)obj;
					dictionary.Add(spview.ID, spview);
				}
				try
				{
					StringCollection stringCollection = new StringCollection();
					foreach (string text in viewFields)
					{
						stringCollection.Add(text);
					}
					this.corporateCatalog.Views.Add(viewName, stringCollection, viewQuery, null, null, 30U, true, false, SPViewCollection.SPViewType.Html, false, baseViewID);
					this.corporateCatalog.Update();
					this.log.InfoTag(2474063U, "Successfully created a view with base view ID {0} for App Catalog on site {1}", new object[]
					{
						baseViewID,
						this.corporateCatalog.ParentWebUrl
					});
				}
				catch (Exception ex)
				{
					this.log.ErrorTag(2474064U, "Failed to create a view with base view ID {0} for App Catalog on site {1}.", ex, new object[]
					{
						baseViewID,
						this.corporateCatalog.ParentWebUrl
					});
					foreach (object obj2 in this.corporateCatalog.Views)
					{
						SPView spview2 = (SPView)obj2;
						if (!dictionary.ContainsKey(spview2.ID))
						{
							this.log.ErrorTag(2474065U, "Removing the view with ID {0} from App Catalog", new object[] { spview2.ID });
							this.corporateCatalog.Views.Delete(spview2.ID);
							this.corporateCatalog.Update();
							this.log.InfoTag(2474066U, "Successfully removed the view with ID {0}", new object[] { spview2.ID });
							break;
						}
					}
					throw;
				}
			}
		}

		// Token: 0x06012294 RID: 74388 RVA: 0x006FB9CC File Offset: 0x006F9BCC
		internal void UpdateAllContentViews()
		{
			string[] array = new string[] { "DocIcon", "LinkFilename", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Title", "AppVersion", "Modified", "Editor", "DownloadStatus" };
			string[] array2 = new string[]
			{
				"DocIcon", "LinkFilename", "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled",
				"FileLeafRef"
			};
			this.UpdateViewFields(1, array, array2);
		}

		// Token: 0x06012295 RID: 74389 RVA: 0x006FBAA4 File Offset: 0x006F9CA4
		internal void UpdateFeaturedViews()
		{
			string[] array = new string[] { "DocIcon", "LinkFilename", "AppProductID", "AppMetadataLocale", "Title", "AppVersion", "AppShortDescription", "IsAppPackageEnabled" };
			string[] array2 = new string[]
			{
				"DocIcon", "LinkFilename", "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled",
				"FileLeafRef"
			};
			this.UpdateViewFields(10, array, array2);
		}

		// Token: 0x06012296 RID: 74390 RVA: 0x006FBB68 File Offset: 0x006F9D68
		internal void EnsureFieldsAndViews()
		{
			this.UpdateAllContentViews();
			this.UpdateFeaturedViews();
			this.EnsureDisabledContentView();
		}

		// Token: 0x06012297 RID: 74391 RVA: 0x006FBB7C File Offset: 0x006F9D7C
		internal IList<SPView> GetViewsByBaseViewId(SPViewCollection views, int baseViewId)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { baseViewId });
			List<SPView> list = new List<SPView>();
			foreach (object obj in views)
			{
				SPView spview = (SPView)obj;
				if (string.Equals(spview.BaseViewID, text, StringComparison.OrdinalIgnoreCase))
				{
					this.log.InfoTag(2474067U, "Found View ID={0} with base view ID {1}", new object[] { spview.ID, baseViewId });
					list.Add(spview);
				}
			}
			return list;
		}

		// Token: 0x06012298 RID: 74392 RVA: 0x006FBC48 File Offset: 0x006F9E48
		internal void EnsureDocIconAndLinkFilenameInViews()
		{
			this.UpdateViewFields(1, new string[] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "FileLeafRef" }, new string[] { "DocIcon", "Title", "LinkFilename", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled" });
			this.UpdateViewFields(10, new string[] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "FileLeafRef" }, new string[] { "DocIcon", "Title", "LinkFilename", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled" });
			this.UpdateViewFields(11, new string[] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "IsValidAppPackage", "FileLeafRef" }, new string[]
			{
				"DocIcon", "Title", "LinkFilename", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled",
				"IsValidAppPackage"
			});
		}

		// Token: 0x06012299 RID: 74393 RVA: 0x006FBE98 File Offset: 0x006FA098
		internal void UpdateAppSubtype()
		{
			string text = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                <And>\r\n                    <Eq><FieldRef ID='{0}'/><Value Type='Integer'>{1}</Value></Eq>\r\n                    <Eq><FieldRef ID='{2}'/><Value Type='Boolean'>1</Value></Eq>\r\n                </And>\r\n            </Where>\r\n            <OrderBy Override='TRUE' UseIndexForOrderBy='TRUE' />", new object[]
			{
				GuidConstants.AppSubtypeIDFieldID,
				1,
				GuidConstants.IsValidAppPackageFieldID
			});
			SPQuery spquery = new SPQuery();
			spquery.Query = text;
			spquery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' />", new object[] { "AppSubtypeID" });
			spquery.RowLimit = this.corporateCatalog.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			if (spquery.RowLimit > 100U)
			{
				spquery.RowLimit = 100U;
			}
			do
			{
				SPListItemCollection items = this.corporateCatalog.GetItems(spquery);
				int count = items.Count;
				for (int i = 0; i < count; i++)
				{
					SPListItem splistItem = items[i];
					splistItem[GuidConstants.AppSubtypeIDFieldID] = 16;
					splistItem.SystemUpdate();
				}
				spquery.ListItemCollectionPosition = items.ListItemCollectionPosition;
			}
			while (spquery.ListItemCollectionPosition != null);
		}

		// Token: 0x0601229A RID: 74394 RVA: 0x006FBFA8 File Offset: 0x006FA1A8
		internal void UpdateViewScope()
		{
			int count = this.corporateCatalog.Views.Count;
			string text = 11.ToString(CultureInfo.InvariantCulture);
			string text2 = 10.ToString(CultureInfo.InvariantCulture);
			for (int i = 0; i < count; i++)
			{
				string text3 = string.Empty;
				try
				{
					SPView spview = this.corporateCatalog.Views[i];
					text3 = spview.Title;
					this.log.InfoTag(2474068U, "Updating view {0}", new object[] { text3 });
					if (string.Equals(spview.BaseViewID, text, StringComparison.Ordinal) || string.Equals(spview.BaseViewID, text2, StringComparison.Ordinal))
					{
						if (spview.Scope != SPViewScope.Recursive)
						{
							spview.Scope = SPViewScope.Recursive;
							spview.Update();
							this.log.InfoTag(2474069U, "Successfully updated view {0}.", new object[] { text3 });
						}
						else
						{
							this.log.InfoTag(2474070U, "The scope of view {0} is already recursive. Skip.", new object[] { text3 });
						}
					}
				}
				catch (Exception ex)
				{
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						this.log.ErrorTag(2474071U, "Failed to update view {0}.", ex, new object[] { text3 });
						throw;
					}
					this.log.WarningTag(2474072U, "Not able to update view {0}. Skip it.", ex, new object[] { text3 });
				}
			}
			this.log.InfoTag(2474073U, "Successfully updated all views with base view ID {0} or {1} for {2} on site {3}", new object[]
			{
				text,
				text2,
				this.corporateCatalog.Title,
				this.corporateCatalog.ParentWebUrl
			});
		}

		// Token: 0x0601229B RID: 74395 RVA: 0x006FC180 File Offset: 0x006FA380
		internal void EnsureIsValidAppPackageFieldInViews()
		{
			this.UpdateViewFields(1, new string[0], new string[] { "IsValidAppPackage" });
		}

		// Token: 0x0601229C RID: 74396 RVA: 0x006FC1AC File Offset: 0x006FA3AC
		internal void IndexSolutionID()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpgradeIndexSolutionId", TaggingUtilities.ReserveTag(18401114U), TaggingUtilities.ReserveTag(18401115U), TaggingUtilities.ReserveTag(18401116U), SPLogType.Diagnostic, null))
			{
				try
				{
					SPWeb parentWeb = this.corporateCatalog.ParentWeb;
					IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider;
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
					{
						clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPCorporateCatalogUpgrader.TenantAppCatalogProviderClassName, "SPCorporateCatalogUpgrader.IndexSolutionID");
						clientSideThirdPartyComponentProvider.Initialize(parentWeb);
					}
					else
					{
						clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(parentWeb);
					}
					SPList componentList = clientSideThirdPartyComponentProvider.GetComponentList(parentWeb);
					if (componentList == null)
					{
						ULS.SendTraceTag(18401117U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot upgrade solution ID column since cannot find component manifest list");
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18401118U), "Component manifest list not found", null);
						return;
					}
					SPField spfield = componentList.Fields[Microsoft.SharePoint.ClientSideComponent.Constants.SolutionIdFieldId];
					spfield.Sealed = false;
					spfield.Update();
					spfield.Indexed = true;
					spfield.Sealed = true;
					spfield.Update();
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0601229D RID: 74397 RVA: 0x006FC2D0 File Offset: 0x006FA4D0
		internal void DisableVersioningOnComponentManifestList()
		{
			SPWeb parentWeb = this.corporateCatalog.ParentWeb;
			IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPCorporateCatalogUpgrader.TenantAppCatalogProviderClassName, "SPCorporateCatalogUpgrader.DisableVersioningOnComponentManifestList");
				clientSideThirdPartyComponentProvider.Initialize(parentWeb);
			}
			else
			{
				clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(parentWeb);
			}
			SPList componentList = clientSideThirdPartyComponentProvider.GetComponentList(parentWeb);
			if (componentList == null)
			{
				ULS.SendTraceTag(19253216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot disable versioning on component manifest list since cannot find component manifest list");
				return;
			}
			componentList.EnableVersioning = false;
			componentList.Update();
		}

		// Token: 0x0601229E RID: 74398 RVA: 0x006FC348 File Offset: 0x006FA548
		internal void IndexSolutionType()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpgradeIndexSolutionType", TaggingUtilities.ReserveTag(19443868U), TaggingUtilities.ReserveTag(19443869U), TaggingUtilities.ReserveTag(19443870U), SPLogType.Diagnostic, null))
			{
				try
				{
					SPWeb parentWeb = this.corporateCatalog.ParentWeb;
					SPList splist;
					if (!SPKillSwitch.IsActivated(SPCorporateCatalogUpgrader.GetComponentListKillSwitch, "10/31/17", "Use local version of GetComponentList function"))
					{
						splist = this.GetComponentList(parentWeb);
					}
					else
					{
						IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider;
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
						{
							clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPCorporateCatalogUpgrader.TenantAppCatalogProviderClassName, "SPCorporateCatalogUpgrader.IndexSolutionType");
							clientSideThirdPartyComponentProvider.Initialize(parentWeb);
						}
						else
						{
							clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(parentWeb);
						}
						splist = clientSideThirdPartyComponentProvider.GetComponentList(parentWeb);
					}
					if (splist == null)
					{
						ULS.SendTraceTag(19443871U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot upgrade solution Type column since cannot find component manifest list");
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19443872U), "Component manifest list not found", null);
						return;
					}
					SPField spfield = splist.Fields[Microsoft.SharePoint.ClientSideComponent.Constants.ClientComponentTypeFieldId];
					spfield.Sealed = false;
					spfield.Update();
					spfield.Indexed = true;
					spfield.Sealed = true;
					spfield.Update();
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0601229F RID: 74399 RVA: 0x006FC48C File Offset: 0x006FA68C
		internal void RemoveOldWebApiPermissionListFields()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveOldWebApiPermissionListFields", TaggingUtilities.ReserveTag(25282113U), TaggingUtilities.ReserveTag(25282114U), TaggingUtilities.ReserveTag(25282115U), SPLogType.Diagnostic, null))
			{
				if (!SPKillSwitch.IsActivated(SPCorporateCatalogUpgrader.RemoveOldWebApiPermissionListFieldsKillSwitch, "11/2/17", "Perform UpdateWebApiPermissionListFields Action"))
				{
					try
					{
						SPWeb parentWeb = this.corporateCatalog.ParentWeb;
						string text = SPUrlUtility.CombineUrl(parentWeb.Site.ServerRelativeUrl, SPCorporateCatalogEventReceiver.WebApiPermissionRequestsListUrl);
						SPList splist = parentWeb.TryGetListByUrl(text);
						if (splist == null)
						{
							ULS.SendTraceTag(25282116U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot remove old web api permisison list fields because the web api permission list cannot be found.");
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25282117U), "Failed to retrieve the App Catalog Web Api Permission Requests List", null);
							return;
						}
						if (this.TryRemoveFieldFromCollection(splist.Fields, SPCorporateCatalogUpgrader.OldResourceIdFieldId, SPCorporateCatalogUpgrader.OldResourceIdFieldName) | this.TryRemoveFieldFromCollection(splist.Fields, SPCorporateCatalogUpgrader.OldScopeFieldId, SPCorporateCatalogUpgrader.OldScopeFieldName))
						{
							splist.Update();
						}
						if (this.TryRemoveFieldFromCollection(parentWeb.Fields, SPCorporateCatalogUpgrader.OldResourceIdFieldId, SPCorporateCatalogUpgrader.OldResourceIdFieldName) | this.TryRemoveFieldFromCollection(parentWeb.Fields, SPCorporateCatalogUpgrader.OldScopeFieldId, SPCorporateCatalogUpgrader.OldScopeFieldName))
						{
							parentWeb.Update();
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(ex, null);
						throw;
					}
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x060122A0 RID: 74400 RVA: 0x006FC5E4 File Offset: 0x006FA7E4
		private bool TryRemoveFieldFromCollection(SPFieldCollection fields, Guid fieldId, string fieldName)
		{
			if (fields.Contains(fieldId))
			{
				fields.Delete(fieldName);
				return true;
			}
			return false;
		}

		// Token: 0x060122A1 RID: 74401 RVA: 0x006FC5FC File Offset: 0x006FA7FC
		private SPList GetComponentList(SPWeb web)
		{
			string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "Lists/ComponentManifests");
			SPList splist = web.TryGetListByUrl(text);
			if (splist == null)
			{
				ULS.SendTraceTag(25282118U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the App Catalog Component Manifests List");
			}
			return splist;
		}

		// Token: 0x0400BD03 RID: 48387
		private const string AppSubtypeQueryFormat = "<Where>\r\n                <And>\r\n                    <Eq><FieldRef ID='{0}'/><Value Type='Integer'>{1}</Value></Eq>\r\n                    <Eq><FieldRef ID='{2}'/><Value Type='Boolean'>1</Value></Eq>\r\n                </And>\r\n            </Where>\r\n            <OrderBy Override='TRUE' UseIndexForOrderBy='TRUE' />";

		// Token: 0x0400BD04 RID: 48388
		private const uint MaxItemsPerQuery = 100U;

		// Token: 0x0400BD05 RID: 48389
		private static readonly Guid OldResourceIdFieldId = new Guid("4b628f5f-81cb-44cb-be34-0cd68fe690d3");

		// Token: 0x0400BD06 RID: 48390
		private static readonly Guid OldScopeFieldId = new Guid("09f2c50c-fa47-419d-b14f-e0efdbcc845a");

		// Token: 0x0400BD07 RID: 48391
		private static readonly string OldResourceIdFieldName = "ResourceId";

		// Token: 0x0400BD08 RID: 48392
		private static readonly string OldScopeFieldName = "Scope";

		// Token: 0x0400BD09 RID: 48393
		private static readonly Guid RemoveOldWebApiPermissionListFieldsKillSwitch = new Guid("{04CD2B85-1DFA-4614-872D-172133BDDC6D}");

		// Token: 0x0400BD0A RID: 48394
		private static readonly Guid GetComponentListKillSwitch = new Guid("{67422A72-AC22-4A4C-AE80-9857AE46D41F}");

		// Token: 0x0400BD0B RID: 48395
		private SPList corporateCatalog;

		// Token: 0x0400BD0C RID: 48396
		private SPLog log;

		// Token: 0x0400BD0D RID: 48397
		private static readonly string TenantAppCatalogProviderClassName = "SPTenantAppCatalogProvider";
	}
}
