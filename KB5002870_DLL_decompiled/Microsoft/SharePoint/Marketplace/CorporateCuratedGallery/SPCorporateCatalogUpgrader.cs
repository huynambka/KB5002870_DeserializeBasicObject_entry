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

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPCorporateCatalogUpgrader
{
	private const string AppSubtypeQueryFormat = "<Where>\r\n                <And>\r\n                    <Eq><FieldRef ID='{0}'/><Value Type='Integer'>{1}</Value></Eq>\r\n                    <Eq><FieldRef ID='{2}'/><Value Type='Boolean'>1</Value></Eq>\r\n                </And>\r\n            </Where>\r\n            <OrderBy Override='TRUE' UseIndexForOrderBy='TRUE' />";

	private const uint MaxItemsPerQuery = 100u;

	private static readonly Guid OldResourceIdFieldId = new Guid("4b628f5f-81cb-44cb-be34-0cd68fe690d3");

	private static readonly Guid OldScopeFieldId = new Guid("09f2c50c-fa47-419d-b14f-e0efdbcc845a");

	private static readonly string OldResourceIdFieldName = "ResourceId";

	private static readonly string OldScopeFieldName = "Scope";

	private static readonly Guid RemoveOldWebApiPermissionListFieldsKillSwitch = new Guid("{04CD2B85-1DFA-4614-872D-172133BDDC6D}");

	private static readonly Guid GetComponentListKillSwitch = new Guid("{67422A72-AC22-4A4C-AE80-9857AE46D41F}");

	private SPList corporateCatalog;

	private SPLog log;

	private static readonly string TenantAppCatalogProviderClassName = "SPTenantAppCatalogProvider";

	internal SPCorporateCatalogUpgrader(SPList corporateCatalog, SPLog log)
		: this(corporateCatalog, validateListTemplate: true, log)
	{
	}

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
			this.log.ErrorTag(2474061u, "List {0} was not created from the Corporate Catalog list template", corporateCatalog.Title);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_ListMustBeCorporateCatalog"));
		}
		this.corporateCatalog = corporateCatalog;
	}

	internal void UpdateViewFields(int baseViewID, IList<string> viewFieldsToBeRemoved, IList<string> viewFieldsToBeAdded)
	{
		SPCorporateCuratedGalleryHelper.UpdateViewFields(corporateCatalog, baseViewID, viewFieldsToBeRemoved, viewFieldsToBeAdded, log);
	}

	internal void EnsureDisabledContentView()
	{
		EnsureView(11, "$Resources:core,Marketplace_CorporateCatalog_DisabledContentView;", "<Where><Or><Eq><FieldRef Name=\"IsValidAppPackage\" /><Value Type=\"Boolean\">0</Value></Eq><Eq><FieldRef Name=\"IsAppPackageEnabled\" /><Value Type=\"Boolean\">0</Value></Eq></Or></Where>", "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "IsValidAppPackage", "FileLeafRef");
	}

	internal void EnsureView(int baseViewID, string viewName, string viewQuery, params string[] viewFields)
	{
		IList<SPView> viewsByBaseViewId = GetViewsByBaseViewId(corporateCatalog.Views, baseViewID);
		if (viewsByBaseViewId.Count != 0)
		{
			return;
		}
		log.InfoTag(2474062u, "Creating view with base view ID {0} for App Catalog on site {1}", baseViewID, corporateCatalog.ParentWebUrl);
		Dictionary<Guid, SPView> dictionary = new Dictionary<Guid, SPView>();
		foreach (SPView view in corporateCatalog.Views)
		{
			dictionary.Add(view.ID, view);
		}
		try
		{
			StringCollection stringCollection = new StringCollection();
			foreach (string value in viewFields)
			{
				stringCollection.Add(value);
			}
			corporateCatalog.Views.Add(viewName, stringCollection, viewQuery, null, null, 30u, bPaged: true, bMakeViewDefault: false, SPViewCollection.SPViewType.Html, bPersonalView: false, baseViewID);
			corporateCatalog.Update();
			log.InfoTag(2474063u, "Successfully created a view with base view ID {0} for App Catalog on site {1}", baseViewID, corporateCatalog.ParentWebUrl);
		}
		catch (Exception exception)
		{
			log.ErrorTag(2474064u, "Failed to create a view with base view ID {0} for App Catalog on site {1}.", exception, baseViewID, corporateCatalog.ParentWebUrl);
			foreach (SPView view2 in corporateCatalog.Views)
			{
				if (!dictionary.ContainsKey(view2.ID))
				{
					log.ErrorTag(2474065u, "Removing the view with ID {0} from App Catalog", view2.ID);
					corporateCatalog.Views.Delete(view2.ID);
					corporateCatalog.Update();
					log.InfoTag(2474066u, "Successfully removed the view with ID {0}", view2.ID);
					break;
				}
			}
			throw;
		}
	}

	internal void UpdateAllContentViews()
	{
		string[] viewFieldsToBeRemoved = new string[10] { "DocIcon", "LinkFilename", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Title", "AppVersion", "Modified", "Editor", "DownloadStatus" };
		string[] viewFieldsToBeAdded = new string[11]
		{
			"DocIcon", "LinkFilename", "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled",
			"FileLeafRef"
		};
		UpdateViewFields(1, viewFieldsToBeRemoved, viewFieldsToBeAdded);
	}

	internal void UpdateFeaturedViews()
	{
		string[] viewFieldsToBeRemoved = new string[8] { "DocIcon", "LinkFilename", "AppProductID", "AppMetadataLocale", "Title", "AppVersion", "AppShortDescription", "IsAppPackageEnabled" };
		string[] viewFieldsToBeAdded = new string[11]
		{
			"DocIcon", "LinkFilename", "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled",
			"FileLeafRef"
		};
		UpdateViewFields(10, viewFieldsToBeRemoved, viewFieldsToBeAdded);
	}

	internal void EnsureFieldsAndViews()
	{
		UpdateAllContentViews();
		UpdateFeaturedViews();
		EnsureDisabledContentView();
	}

	internal IList<SPView> GetViewsByBaseViewId(SPViewCollection views, int baseViewId)
	{
		string b = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { baseViewId });
		List<SPView> list = new List<SPView>();
		foreach (SPView view in views)
		{
			if (string.Equals(view.BaseViewID, b, StringComparison.OrdinalIgnoreCase))
			{
				log.InfoTag(2474067u, "Found View ID={0} with base view ID {1}", view.ID, baseViewId);
				list.Add(view);
			}
		}
		return list;
	}

	internal void EnsureDocIconAndLinkFilenameInViews()
	{
		UpdateViewFields(1, new string[9] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "FileLeafRef" }, new string[10] { "DocIcon", "Title", "LinkFilename", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled" });
		UpdateViewFields(10, new string[9] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "FileLeafRef" }, new string[10] { "DocIcon", "Title", "LinkFilename", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled" });
		UpdateViewFields(11, new string[10] { "Title", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled", "IsValidAppPackage", "FileLeafRef" }, new string[11]
		{
			"DocIcon", "Title", "LinkFilename", "AppVersion", "Edit", "AppProductID", "AppMetadataLocale", "IsDefaultAppMetadataLocale", "Modified", "IsAppPackageEnabled",
			"IsValidAppPackage"
		});
	}

	internal void UpdateAppSubtype()
	{
		string query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                <And>\r\n                    <Eq><FieldRef ID='{0}'/><Value Type='Integer'>{1}</Value></Eq>\r\n                    <Eq><FieldRef ID='{2}'/><Value Type='Boolean'>1</Value></Eq>\r\n                </And>\r\n            </Where>\r\n            <OrderBy Override='TRUE' UseIndexForOrderBy='TRUE' />", new object[3]
		{
			GuidConstants.AppSubtypeIDFieldID,
			1,
			GuidConstants.IsValidAppPackageFieldID
		});
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = query;
		sPQuery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name='{0}' />", new object[1] { "AppSubtypeID" });
		sPQuery.RowLimit = corporateCatalog.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		if (sPQuery.RowLimit > 100)
		{
			sPQuery.RowLimit = 100u;
		}
		do
		{
			SPListItemCollection items = corporateCatalog.GetItems(sPQuery);
			int count = items.Count;
			for (int i = 0; i < count; i++)
			{
				SPListItem sPListItem = items[i];
				sPListItem[GuidConstants.AppSubtypeIDFieldID] = 16;
				sPListItem.SystemUpdate();
			}
			sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
		}
		while (sPQuery.ListItemCollectionPosition != null);
	}

	internal void UpdateViewScope()
	{
		int count = corporateCatalog.Views.Count;
		string text = 11.ToString(CultureInfo.InvariantCulture);
		string text2 = 10.ToString(CultureInfo.InvariantCulture);
		for (int i = 0; i < count; i++)
		{
			string text3 = string.Empty;
			try
			{
				SPView sPView = corporateCatalog.Views[i];
				text3 = sPView.Title;
				log.InfoTag(2474068u, "Updating view {0}", text3);
				if (string.Equals(sPView.BaseViewID, text, StringComparison.Ordinal) || string.Equals(sPView.BaseViewID, text2, StringComparison.Ordinal))
				{
					if (sPView.Scope != SPViewScope.Recursive)
					{
						sPView.Scope = SPViewScope.Recursive;
						sPView.Update();
						log.InfoTag(2474069u, "Successfully updated view {0}.", text3);
					}
					else
					{
						log.InfoTag(2474070u, "The scope of view {0} is already recursive. Skip.", text3);
					}
				}
			}
			catch (Exception exception)
			{
				if (MarketplaceUtilities.IsCriticalException(exception))
				{
					log.ErrorTag(2474071u, "Failed to update view {0}.", exception, text3);
					throw;
				}
				log.WarningTag(2474072u, "Not able to update view {0}. Skip it.", exception, text3);
			}
		}
		log.InfoTag(2474073u, "Successfully updated all views with base view ID {0} or {1} for {2} on site {3}", text, text2, corporateCatalog.Title, corporateCatalog.ParentWebUrl);
	}

	internal void EnsureIsValidAppPackageFieldInViews()
	{
		UpdateViewFields(1, new string[0], new string[1] { "IsValidAppPackage" });
	}

	internal void IndexSolutionID()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpgradeIndexSolutionId", TaggingUtilities.ReserveTag(18401114u), TaggingUtilities.ReserveTag(18401115u), TaggingUtilities.ReserveTag(18401116u), SPLogType.Diagnostic);
		try
		{
			SPWeb parentWeb = corporateCatalog.ParentWeb;
			IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider = null;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(TenantAppCatalogProviderClassName, "SPCorporateCatalogUpgrader.IndexSolutionID");
				clientSideThirdPartyComponentProvider.Initialize(parentWeb);
			}
			else
			{
				clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(parentWeb);
			}
			SPList componentList = clientSideThirdPartyComponentProvider.GetComponentList(parentWeb);
			if (componentList == null)
			{
				ULS.SendTraceTag(18401117u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot upgrade solution ID column since cannot find component manifest list");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18401118u), "Component manifest list not found");
				return;
			}
			SPField sPField = componentList.Fields[Microsoft.SharePoint.ClientSideComponent.Constants.SolutionIdFieldId];
			sPField.Sealed = false;
			sPField.Update();
			sPField.Indexed = true;
			sPField.Sealed = true;
			sPField.Update();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	internal void DisableVersioningOnComponentManifestList()
	{
		SPWeb parentWeb = corporateCatalog.ParentWeb;
		IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
		{
			clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(TenantAppCatalogProviderClassName, "SPCorporateCatalogUpgrader.DisableVersioningOnComponentManifestList");
			clientSideThirdPartyComponentProvider.Initialize(parentWeb);
		}
		else
		{
			clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(parentWeb);
		}
		SPList componentList = clientSideThirdPartyComponentProvider.GetComponentList(parentWeb);
		if (componentList == null)
		{
			ULS.SendTraceTag(19253216u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot disable versioning on component manifest list since cannot find component manifest list");
			return;
		}
		componentList.EnableVersioning = false;
		componentList.Update();
	}

	internal void IndexSolutionType()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpgradeIndexSolutionType", TaggingUtilities.ReserveTag(19443868u), TaggingUtilities.ReserveTag(19443869u), TaggingUtilities.ReserveTag(19443870u), SPLogType.Diagnostic);
		try
		{
			SPWeb parentWeb = corporateCatalog.ParentWeb;
			SPList componentList;
			if (!SPKillSwitch.IsActivated(GetComponentListKillSwitch, "10/31/17", "Use local version of GetComponentList function"))
			{
				componentList = GetComponentList(parentWeb);
			}
			else
			{
				IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider = null;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(TenantAppCatalogProviderClassName, "SPCorporateCatalogUpgrader.IndexSolutionType");
					clientSideThirdPartyComponentProvider.Initialize(parentWeb);
				}
				else
				{
					clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(parentWeb);
				}
				componentList = clientSideThirdPartyComponentProvider.GetComponentList(parentWeb);
			}
			if (componentList == null)
			{
				ULS.SendTraceTag(19443871u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot upgrade solution Type column since cannot find component manifest list");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19443872u), "Component manifest list not found");
				return;
			}
			SPField sPField = componentList.Fields[Microsoft.SharePoint.ClientSideComponent.Constants.ClientComponentTypeFieldId];
			sPField.Sealed = false;
			sPField.Update();
			sPField.Indexed = true;
			sPField.Sealed = true;
			sPField.Update();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	internal void RemoveOldWebApiPermissionListFields()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveOldWebApiPermissionListFields", TaggingUtilities.ReserveTag(25282113u), TaggingUtilities.ReserveTag(25282114u), TaggingUtilities.ReserveTag(25282115u), SPLogType.Diagnostic);
		if (SPKillSwitch.IsActivated(RemoveOldWebApiPermissionListFieldsKillSwitch, "11/2/17", "Perform UpdateWebApiPermissionListFields Action"))
		{
			return;
		}
		try
		{
			SPWeb parentWeb = corporateCatalog.ParentWeb;
			string url = SPUrlUtility.CombineUrl(parentWeb.Site.ServerRelativeUrl, SPCorporateCatalogEventReceiver.WebApiPermissionRequestsListUrl);
			SPList sPList = parentWeb.TryGetListByUrl(url);
			if (sPList == null)
			{
				ULS.SendTraceTag(25282116u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot remove old web api permisison list fields because the web api permission list cannot be found.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25282117u), "Failed to retrieve the App Catalog Web Api Permission Requests List");
				return;
			}
			if (TryRemoveFieldFromCollection(sPList.Fields, OldResourceIdFieldId, OldResourceIdFieldName) | TryRemoveFieldFromCollection(sPList.Fields, OldScopeFieldId, OldScopeFieldName))
			{
				sPList.Update();
			}
			if (TryRemoveFieldFromCollection(parentWeb.Fields, OldResourceIdFieldId, OldResourceIdFieldName) | TryRemoveFieldFromCollection(parentWeb.Fields, OldScopeFieldId, OldScopeFieldName))
			{
				parentWeb.Update();
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	private bool TryRemoveFieldFromCollection(SPFieldCollection fields, Guid fieldId, string fieldName)
	{
		if (fields.Contains(fieldId))
		{
			fields.Delete(fieldName);
			return true;
		}
		return false;
	}

	private SPList GetComponentList(SPWeb web)
	{
		string url = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "Lists/ComponentManifests");
		SPList sPList = web.TryGetListByUrl(url);
		if (sPList == null)
		{
			ULS.SendTraceTag(25282118u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the App Catalog Component Manifests List");
		}
		return sPList;
	}
}
