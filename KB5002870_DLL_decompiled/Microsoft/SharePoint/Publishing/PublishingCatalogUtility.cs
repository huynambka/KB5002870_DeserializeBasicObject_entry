using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

public static class PublishingCatalogUtility
{
	private const string CatalogFieldAddedReceiverName = "Taxonomy Field Added";

	private const string CatalogFieldDeletedReceiverName = "Taxonomy Field Deleted";

	private const int MaxRefinablePropertyCount = 2000;

	private static readonly Guid MaxRefinablePropertyCountKillSwitch = new Guid("68cd90ca-126c-4dc3-90f6-6811edd5e785");

	internal static string[] AllowedFieldTypesForUrl = new string[5] { "TaxonomyFieldType", "Integer", "Number", "Text", "Counter" };

	public static void PublishCatalog(SPWeb parentWeb, SPList list, bool allowAnonymousAccess)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishCatalogSimple", TaggingUtilities.ReserveTag(6162448u), TaggingUtilities.ReserveTag(6162449u), TaggingUtilities.ReserveTag(6162450u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull(list, "list");
			CommonUtilities.ConfirmNotNull(parentWeb, "parentWeb");
			SetCatalogFlagOnFolder(list);
			UpdateCatalogAnonymousAccess(parentWeb, list, allowAnonymousAccess);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	public static void PublishCatalog(SPWeb parentWeb, SPList list, bool allowAnonymousAccess, IEnumerable<SPField> catalogItemKeyFields, IEnumerable<TaxonomyField> allListCategoryFields, TaxonomyField selectedCategoryField)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishCatalogWithKeys", TaggingUtilities.ReserveTag(6162451u), TaggingUtilities.ReserveTag(6162452u), TaggingUtilities.ReserveTag(6162453u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull(list, "list");
			CommonUtilities.ConfirmNotNull(parentWeb, "listParentWeb");
			List<string> list2 = new List<string>();
			List<CatalogTaxonomyFieldSettings> list3 = new List<CatalogTaxonomyFieldSettings>();
			if (catalogItemKeyFields != null && catalogItemKeyFields.Any())
			{
				foreach (SPField catalogItemKeyField in catalogItemKeyFields)
				{
					list2.Add(SearchUtilities.GetFieldManagedPropertyName(catalogItemKeyField));
				}
			}
			Guid guid = ((selectedCategoryField == null) ? Guid.Empty : ((SPField)selectedCategoryField).Id);
			if (allListCategoryFields != null && allListCategoryFields.Any())
			{
				foreach (TaxonomyField allListCategoryField in allListCategoryFields)
				{
					CatalogTaxonomyFieldSettings catalogTaxonomyFieldSettings = new CatalogTaxonomyFieldSettings();
					catalogTaxonomyFieldSettings.SetTaxonomyFieldProperties(allListCategoryField, SearchUtilities.GetFieldManagedPropertyName((SPField)(object)allListCategoryField));
					if (((SPField)allListCategoryField).Id == guid)
					{
						catalogTaxonomyFieldSettings.IsSelected = true;
					}
					list3.Add(catalogTaxonomyFieldSettings);
				}
			}
			else if (selectedCategoryField != null)
			{
				CatalogTaxonomyFieldSettings catalogTaxonomyFieldSettings2 = new CatalogTaxonomyFieldSettings();
				catalogTaxonomyFieldSettings2.SetTaxonomyFieldProperties(selectedCategoryField, SearchUtilities.GetFieldManagedPropertyName((SPField)(object)selectedCategoryField));
				catalogTaxonomyFieldSettings2.IsSelected = true;
				list3.Add(catalogTaxonomyFieldSettings2);
			}
			PublishCatalog(parentWeb, list, allowAnonymousAccess, list2, list3);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	public static bool GetIsPublishingCatalog(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder.Properties.ContainsKey("IsPublishingCatalog"))
		{
			string text = (string)rootFolder.GetProperty((object)"IsPublishingCatalog");
			if (text.Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static void UnPublishCatalog(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UnPublishCatalog", TaggingUtilities.ReserveTag(6162455u), TaggingUtilities.ReserveTag(1389842u), TaggingUtilities.ReserveTag(6162454u), (SPLogType)0);
		CommonUtilities.ConfirmNotNull(list, "list");
		ULS.SendTraceTag(6162455u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingCatalogUtility::UnPublishCatalog start.");
		try
		{
			SPFolder rootFolder = list.RootFolder;
			if (rootFolder == null)
			{
				sPReliabilityMonitor.ExpectedFailure(1389840u, "PublishingCatalogUtility::UnPublishCatalog root folder is null.");
				return;
			}
			ULS.SendTraceTag(1389841u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingCatalogUtility::UnPublishCatalog. Removing catalog flag from folder {0}", rootFolder.Url);
			rootFolder.Properties.Remove("IsPublishingCatalog");
			rootFolder.Properties.Remove("PublishingCatalogSettings");
			list.IndexedRootFolderPropertyKeys.Remove("IsPublishingCatalog");
			list.IndexedRootFolderPropertyKeys.Remove("PublishingCatalogSettings");
			rootFolder.Update();
			list.Update();
			UnRegisterCatalogEvents(list);
			DisableAnonymousAccess(list);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		ULS.SendTraceTag(1389842u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingCatalogUtility::UnPublishCatalog end.");
		sPReliabilityMonitor.Success();
	}

	public static bool GetCatalogConfiguration(SPList list, out CatalogShareSettings catalogSettings, out string selectedTaxonomyField)
	{
		ULS.SendTraceTag(1389846u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogUtilities::GetCatalogConfiguration start.");
		selectedTaxonomyField = string.Empty;
		catalogSettings = null;
		if (list == null || !GetIsPublishingCatalog(list))
		{
			return false;
		}
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder != null && rootFolder.Properties.ContainsKey("PublishingCatalogSettings"))
		{
			string serializedSettings = rootFolder.GetProperty((object)"PublishingCatalogSettings") as string;
			try
			{
				catalogSettings = CatalogShareSettings.GetCatalogShareSettings(serializedSettings);
				if (catalogSettings != null)
				{
					foreach (CatalogTaxonomyFieldSettings item in catalogSettings.TaxonomyFieldMap)
					{
						if (item.IsSelected)
						{
							selectedTaxonomyField = item.FieldManagedPropertyName;
							break;
						}
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1389847u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CatalogUtilities::GetCatalogConfiguration ArgumentException when deserializing settings. Consider clearing the property 'PublishingCatalogSettings' for list {0} via CSOM. {1}", rootFolder.ServerRelativeUrl, ex.Message);
				catalogSettings = null;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1389848u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CatalogUtilities::GetCatalogConfiguration Exception when deserializing settings. Consider clearing the property 'PublishingCatalogSettings' for list {0} via CSOM. {1}", rootFolder.ServerRelativeUrl, ex2.Message);
				catalogSettings = null;
			}
		}
		return true;
	}

	public static void PublishCatalog(SPWeb parentWeb, SPList list, bool? allowAnonymousAccess, IEnumerable<string> furlFields, IEnumerable<CatalogTaxonomyFieldSettings> taxFields)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishCatalogUI", TaggingUtilities.ReserveTag(6162456u), TaggingUtilities.ReserveTag(6162457u), TaggingUtilities.ReserveTag(6162458u), (SPLogType)0);
		try
		{
			CommonUtilities.ConfirmNotNull(list, "list");
			SetCatalogConfiguration(list, furlFields, taxFields);
			if (allowAnonymousAccess.HasValue && allowAnonymousAccess.HasValue)
			{
				UpdateCatalogAnonymousAccess(parentWeb, list, allowAnonymousAccess.Value);
			}
			RegisterCatalogEvents(list);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		sPReliabilityMonitor.Success();
	}

	public static bool GetIsFieldValueFriendlyForUrl(SPField catalogItemCandidateKeyField)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (catalogItemCandidateKeyField != null)
		{
			string text = catalogItemCandidateKeyField.TypeAsString;
			if ((int)catalogItemCandidateKeyField.Type == 0 && catalogItemCandidateKeyField.FieldTypeDefinition != null && text != "TaxonomyFieldType")
			{
				text = catalogItemCandidateKeyField.FieldTypeDefinition.BaseRenderingTypeName;
			}
			return AllowedFieldTypesForUrl.Contains(text, StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}

	public static List<CatalogConnectionSettings> GetPublishingCatalogs(SPSite site, int startRow, int numberOfRows, string filterText, out int totalNumberOfCatalogs)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		int totalRow = -1;
		List<CatalogConnectionSettings> availableCatalogsFromSearch = CatalogDiscovery.GetAvailableCatalogsFromSearch(startRow, numberOfRows, ref totalRow, filterText, site);
		totalNumberOfCatalogs = totalRow;
		return availableCatalogsFromSearch;
	}

	public static CatalogConnectionSettings GetPublishingCatalog(SPSite site, string catalogSitePath, Guid catalogId)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		CommonUtilities.ConfirmNotNull(catalogId, "catalogId");
		CommonUtilities.ConfirmNotNullOrEmptyString(catalogSitePath, "catalogSitePath");
		return CatalogDiscovery.GetCatalogInfoFromSearch(catalogId.ToString(), isID: true, site, catalogSitePath);
	}

	public static CatalogConnectionSettings GetPublishingCatalog(SPSite site, string catalogPath)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		return CatalogDiscovery.GetCatalogInfoFromSearch(catalogPath, isID: false, site);
	}

	private static void SetCatalogFlagOnFolder(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		ULS.SendTraceTag(1389835u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogSettings::SetCatalogFlagOnFolder start.");
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder == null)
		{
			ULS.SendTraceTag(1389836u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CatalogSettings::SetCatalogFlagOnFolder folder is null.");
			return;
		}
		ULS.SendTraceTag(1389837u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CatalogSettings::SetCatalogFlagOnFolder. Setting catalog flag on folder {0}", rootFolder.Url);
		rootFolder.SetProperty((object)"IsPublishingCatalog", (object)bool.TrueString);
		list.IndexedRootFolderPropertyKeys.Add("IsPublishingCatalog");
		rootFolder.Update();
		list.Update();
		ULS.SendTraceTag(1389838u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogSettings::SetCatalogFlagOnFolder end.");
	}

	internal static void SetCatalogConfiguration(SPList list, IEnumerable<string> furlFields, IEnumerable<CatalogTaxonomyFieldSettings> taxFields)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		ULS.SendTraceTag(1389843u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "CatalogUtilities::SetCatalogConfiguration start.");
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder == null)
		{
			ULS.SendTraceTag(1389844u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "CatalogUtilities::SetCatalogConfiguration folder is null.");
			return;
		}
		CatalogShareSettings catalogShareSettings = new CatalogShareSettings();
		if (furlFields != null)
		{
			catalogShareSettings.FurlFields = furlFields.ToList();
		}
		if (taxFields != null)
		{
			catalogShareSettings.TaxonomyFieldMap = taxFields.ToList();
		}
		string text = catalogShareSettings.Serialize();
		ULS.SendTraceTag(1389845u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CatalogUtilities::SetCatalogConfiguration. Setting catalog settings {0} on folder {1}", text, rootFolder.Url);
		rootFolder.SetProperty((object)"PublishingCatalogSettings", (object)text);
		list.IndexedRootFolderPropertyKeys.Add("PublishingCatalogSettings");
		SetCatalogFlagOnFolder(list);
	}

	internal static bool UpdateCatalogAnonymousAccess(SPWeb parentWeb, SPList list, bool allowAnonymousAccess)
	{
		if (allowAnonymousAccess)
		{
			return EnableAnonymousAccess(parentWeb, list);
		}
		return DisableAnonymousAccess(list);
	}

	internal static bool EnableAnonymousAccess(SPWeb parentWeb, SPList list)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(parentWeb, "parentWeb");
		CommonUtilities.ConfirmNotNull(list, "list");
		if (GetIsAnonAccessEnabled(list))
		{
			return false;
		}
		SPWeb firstUniqueAncestorWeb = parentWeb.FirstUniqueAncestorWeb;
		firstUniqueAncestorWeb.AnonymousPermMask64 = (SPBasePermissions)(firstUniqueAncestorWeb.AnonymousPermMask64 | 0x80000000u);
		((SPSecurableObject)list).BreakRoleInheritance(true);
		list.AnonymousPermMask64 = (SPBasePermissions)(list.AnonymousPermMask64 | 0x2000);
		return true;
	}

	internal static bool DisableAnonymousAccess(SPList list)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(list, "list");
		if (GetIsAnonAccessEnabled(list))
		{
			list.AnonymousPermMask64 = (SPBasePermissions)(list.AnonymousPermMask64 & -8193);
			return true;
		}
		return false;
	}

	internal static bool GetIsAnonAccessEnabled(SPList list)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I8
		if (list == null)
		{
			return false;
		}
		if (((SPSecurableObject)list).HasUniqueRoleAssignments)
		{
			return (long)(list.AnonymousPermMask64 & 0x2000) != 0;
		}
		return false;
	}

	internal static void RegisterCatalogEvents(SPList catalogList)
	{
		CommonUtilities.ConfirmNotNull(catalogList, "catalogList");
		ULS.SendTraceTag(2152070u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingCatalogUtility::RegisterCatalogEvents. Adding event handlers for list {0}", catalogList.Title);
		Type typeFromHandle = typeof(CatalogEventReceiver);
		CommonUtilities.AddEventHandler(catalogList.EventReceivers, "Taxonomy Field Added", typeFromHandle.Assembly.FullName, typeFromHandle.FullName, (SPEventReceiverType)10101, 101, (SPEventReceiverSynchronization)2);
		CommonUtilities.AddEventHandler(catalogList.EventReceivers, "Taxonomy Field Deleted", typeFromHandle.Assembly.FullName, typeFromHandle.FullName, (SPEventReceiverType)10103, 102, (SPEventReceiverSynchronization)2);
	}

	internal static void UnRegisterCatalogEvents(SPList catalogList)
	{
		CommonUtilities.ConfirmNotNull(catalogList, "catalogList");
		ULS.SendTraceTag(2152071u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingCatalogUtility::UnRegisterCatalogEvents. Removing event handlers from list {0}", catalogList.Title);
		CommonUtilities.RemoveEventHandler(catalogList.EventReceivers, "Taxonomy Field Added", (SPEventReceiverType)10101);
		CommonUtilities.RemoveEventHandler(catalogList.EventReceivers, "Taxonomy Field Deleted", (SPEventReceiverType)10103);
	}

	internal static IEnumerable<Refinement> GetManagedPropertiesPropertyForCatalog(SPSite site, string catalogSiteUrl, string catalogId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		if (site == null || string.IsNullOrEmpty(catalogId))
		{
			return null;
		}
		Guid result;
		bool flag = !Guid.TryParse(catalogId, out result);
		string format = "contentclass:sts_listitem spsiteUrl:{0} ListId:\"{1:B}\"";
		string[] value = new string[1] { "ManagedProperties" };
		string queryText = (flag ? string.Format(CultureInfo.InvariantCulture, "Path:{0}", new object[1] { SearchUtilities.PrepValueForSearch(catalogId) }) : string.Format(CultureInfo.InvariantCulture, format, new object[2] { catalogSiteUrl, result }));
		KeywordQuery val = new KeywordQuery(site);
		((Query)val).RowLimit = 1;
		((Query)val).TrimDuplicates = true;
		((Query)val).QueryText = queryText;
		KeywordQuery val2 = val;
		val2.SelectProperties.AddRange(value);
		ManagedPropertyInfoProvider val3 = new ManagedPropertyInfoProvider();
		long num = default(long);
		return val3.GetValuesForRefinableProperty(site, "ManagedProperties", val2, (!SPKillSwitch.IsActivated(MaxRefinablePropertyCountKillSwitch, "8/4/2016", "FastFX_IncreasedMaxPropertyCount")) ? 2000 : 100, ref num);
	}

	internal static Dictionary<string, Refinement> GetManagedPropertiesPropertyNamesForCatalog(SPSite site, CatalogConnectionSettings catalogInfo)
	{
		if (catalogInfo == null)
		{
			return null;
		}
		string catalogId = (string.IsNullOrEmpty(catalogInfo.CatalogId) ? catalogInfo.CatalogUrl : catalogInfo.CatalogId);
		IEnumerable<Refinement> managedPropertiesPropertyForCatalog = GetManagedPropertiesPropertyForCatalog(site, catalogInfo.CatalogSiteUrl, catalogId);
		if (managedPropertiesPropertyForCatalog != null)
		{
			Dictionary<string, Refinement> dictionary = new Dictionary<string, Refinement>(StringComparer.OrdinalIgnoreCase);
			{
				foreach (Refinement item in managedPropertiesPropertyForCatalog)
				{
					if (!dictionary.ContainsKey(item.RefinementValue))
					{
						dictionary.Add(item.RefinementValue, item);
					}
				}
				return dictionary;
			}
		}
		return null;
	}
}
