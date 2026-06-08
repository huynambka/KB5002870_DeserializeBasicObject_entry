using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DocumentId
{
	internal const string strFieldValueInternalName = "_dlc_DocId";

	internal const string strFieldUrlInternalName = "_dlc_DocIdUrl";

	internal const string strFieldPersistIdInternalName = "_dlc_DocIdPersistId";

	internal const string strPropKeyItemGuid = "_dlc_DocIdItemGuid";

	internal const string strPropKeyIsMove = "_dlc_DocIdIsMove";

	internal const string IdParameter = "ID";

	internal const string HintUrlParameter = "hintUrl";

	private const string strHandlerName = "Document ID Generator";

	private const string SiteAssignmentEnabled = "docid_enabled";

	private const string SitePropAssemblyName = "docid_customProvider_assembly";

	private const string SitePropProviderClass = "docid_customProvider_class";

	private const string ZeroDocId = "000-00-0000";

	private static Guid s_guidUseSPResourcePath = new Guid("{D45E8C89-2165-4041-B88B-ABC7FF2B6F3D}");

	internal static Guid s_guidFeatureGuid = new Guid("{B50E3104-6812-424f-A011-CC90E6327318}");

	internal static Guid s_guidDocIdField = new Guid("{AE3E2A36-125D-45d3-9051-744B513536A6}");

	private static Guid s_guidDocIdUrlField = new Guid("{3B63724F-3418-461f-868B-7706F69B029C}");

	private static Guid s_guidDocIdPersistIdField = new Guid("{C010D384-479C-494f-968C-C413DBE3DE29}");

	private static Type handlerClassType = typeof(DocIdHandler);

	internal static Guid FeatureGuid => s_guidFeatureGuid;

	internal static bool IsZero(string idToCheck)
	{
		if (string.IsNullOrEmpty(idToCheck))
		{
			return false;
		}
		return "000-00-0000".Equals(idToCheck, StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsFeatureEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.Features == null)
		{
			throw new ArgumentException("site.Features");
		}
		return site.Features[FeatureGuid] != null;
	}

	public static bool IsAssignmentEnabled(SPWeb web)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string text = web.AllProperties["docid_enabled"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			return int.Parse(text, CultureInfo.InvariantCulture) != 0;
		}
		bool fEnabled = IsAssignmentEnabled(web.Site);
		CommonUtilities.RunWithElevatedSiteAndWebEx(web.Site, web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
		{
			SetAssignmentPropertyWeb(elevatedWeb, fEnabled);
		});
		return fEnabled;
	}

	public static bool IsAssignmentEnabled(SPSite site)
	{
		return FeatureUtility.IsDocIdAssignmentEnabled(site);
	}

	public static void EnableAssignment(SPSite site, bool fEnable)
	{
		EnableAssignment(site, fEnable, fScheduleAssignment: true, fOverwriteExistingIds: false);
	}

	public static void EnableAssignment(SPSite site, bool fEnable, bool fScheduleAssignment, bool fOverwriteExistingIds)
	{
		EnableAssignment(site, null, fEnable, fScheduleAssignment, fOverwriteExistingIds, fDocsetCtUpdateOnly: false);
	}

	public static void EnableAssignment(SPSite site, string prefix, bool fEnable, bool fScheduleAssignment, bool fOverwriteExistingIds, bool fDocsetCtUpdateOnly)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb == null || site.RootWeb.ContentTypes == null)
		{
			throw new ArgumentException("site.RootWeb.ContentTypes");
		}
		if (fEnable && !IsFeatureEnabled(site))
		{
			throw new InvalidOperationException("Assignment cannot be enabled with the feature deactivated");
		}
		if (DocIdHelpers.IsSiteTooBig(site))
		{
			DocIdEnableWorkitem.ScheduleWorkitem(site, prefix, fEnable, fScheduleAssignment, fOverwriteExistingIds, fDocsetCtUpdateOnly);
		}
		else
		{
			DocIdEnableWorkItemJobDefinition.EnableAssignment(site, prefix, fEnable, fScheduleAssignment, fOverwriteExistingIds, fDocsetCtUpdateOnly);
		}
		DocIdUiSettings docIdUiSettings = new DocIdUiSettings(fEnable, prefix);
		docIdUiSettings.Save(site);
	}

	public static void SetDefaultProvider(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SetProvider(site, null, bUpdateAllWebs: true);
	}

	public static void SetProvider(SPSite site, DocumentIdProvider iProvider)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (iProvider == null)
		{
			throw new ArgumentNullException("iProvider");
		}
		SetProvider(site, iProvider.GetType(), bUpdateAllWebs: true);
	}

	private static bool IsProviderSetInWebProps(Hashtable webProperties)
	{
		if (!string.IsNullOrEmpty(webProperties["docid_customProvider_class"] as string))
		{
			return !string.IsNullOrEmpty(webProperties["docid_customProvider_assembly"] as string);
		}
		return false;
	}

	private static void CopyProviderToWeb(SPWeb web, Hashtable rootWebProperties)
	{
		web.AllProperties["docid_customProvider_class"] = rootWebProperties["docid_customProvider_class"] as string;
		web.AllProperties["docid_customProvider_assembly"] = rootWebProperties["docid_customProvider_assembly"] as string;
		web.Update();
	}

	private static void SetProvider(SPSite site, Type providerType, bool bUpdateAllWebs)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb == null || site.RootWeb.AllProperties == null)
		{
			throw new ArgumentException("site.RootWeb.AllProperties");
		}
		ULS.SendTraceTag(1719152755u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/SetProvider: Setting provider {0} on site {1}", providerType, site.Url);
		if (providerType == null)
		{
			providerType = typeof(OobProvider);
		}
		site.RootWeb.AllProperties["docid_customProvider_class"] = providerType.FullName;
		site.RootWeb.AllProperties["docid_customProvider_assembly"] = Assembly.GetAssembly(providerType).FullName;
		site.RootWeb.Update();
		if (!bUpdateAllWebs)
		{
			return;
		}
		Hashtable rootWebProperties = site.RootWeb.AllProperties;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessSite(site, delegate(SPWeb web)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
			{
				CopyProviderToWeb(web, rootWebProperties);
			});
		}, null);
	}

	internal static DocumentIdProvider GetProvider(SPWeb web)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (SecurityUtilities.DoesUserHaveAccessToWebProperties(web) && IsProviderSetInWebProps(web.AllProperties))
		{
			return GetProvider(web.AllProperties);
		}
		DocumentIdProvider provider = null;
		CommonUtilities.RunWithElevatedSiteAndWebEx(web.Site, web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
		{
			if (!IsProviderSetInWebProps(elevatedSite.RootWeb.AllProperties))
			{
				SetProvider(elevatedSite, null, bUpdateAllWebs: false);
			}
			CopyProviderToWeb(elevatedWeb, elevatedSite.RootWeb.AllProperties);
			provider = GetProvider(elevatedWeb.AllProperties);
		});
		return provider;
	}

	public static DocumentIdProvider GetProvider(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return GetProvider(site.RootWeb);
	}

	internal static DocumentIdProvider GetProvider(Hashtable rootWebProperties)
	{
		string text = typeof(OobProvider).FullName;
		string text2 = rootWebProperties["docid_customProvider_assembly"] as string;
		if (string.IsNullOrEmpty(text2))
		{
			text2 = Assembly.GetExecutingAssembly().FullName;
		}
		else
		{
			text = rootWebProperties["docid_customProvider_class"] as string;
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		DocumentIdProvider documentIdProvider = null;
		try
		{
			Assembly assembly = Assembly.Load(text2);
			Type type = assembly.GetType(text, throwOnError: true, ignoreCase: false);
			return (DocumentIdProvider)Activator.CreateInstance(type);
		}
		catch (Exception ex)
		{
			if (ex is NullReferenceException || ex is SEHException)
			{
				throw;
			}
			throw new InvalidDocumentIdProviderException(text2 + ", " + text);
		}
	}

	public static string[] FindUrlsById(SPSite site, string docId)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		DocumentIdProvider iProvider = GetProvider(site);
		bool doCustomSearchBeforeDefaultSearch = iProvider.DoCustomSearchBeforeDefaultSearch;
		Func<string[]> func = () => DocIdLookup.DoSearch(site, docId);
		Func<string[]> func2 = () => iProvider.GetDocumentUrlsById(site, docId);
		string[] array = (doCustomSearchBeforeDefaultSearch ? func2 : func)();
		if (array == null || array.Length == 0)
		{
			array = (doCustomSearchBeforeDefaultSearch ? func : func2)();
		}
		return array;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "2cb1206a-d63a-45d9-8926-b4334ef89bc5", "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	public static string FindUrlById(SPSite site, string docId, string versionLabel)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string[] array = DocIdLookup.DoSearch(site, docId);
		if (array == null || array.Length == 0)
		{
			DocumentIdProvider provider = GetProvider(site);
			array = provider.GetDocumentUrlsById(site, docId);
		}
		if (array == null || array.Length != 1)
		{
			return null;
		}
		string text = array[0];
		SPSite val = new SPSite(text);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				SPFile file = val2.GetFile(text);
				if (file != null)
				{
					SPListItem item = file.Item;
					if (item != null)
					{
						SPListItemVersion versionFromLabel = item.Versions.GetVersionFromLabel(versionLabel);
						if (versionFromLabel != null)
						{
							return item.Web.Url + '/' + versionFromLabel.Url;
						}
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}

	internal static bool IsOobProvider(SPSite site)
	{
		return GetProvider(site) is OobProvider;
	}

	internal static void EnsureOobPrefix(SPSite site)
	{
		ULS.SendTraceTag(1630694713u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/EnsureOobPrefix: Entering");
		try
		{
			if (!IsOobProvider(site))
			{
				ULS.SendTraceTag(1630694753u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/EnsureOobPrefix: Non-OOB provider, not setting prefix");
				return;
			}
			string sitePrefix = OobProvider.GetSitePrefix(site);
			ULS.SendTraceTag(1630694754u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/EnsureOobPrefix: current prefix is '{0}'", sitePrefix);
			if (string.IsNullOrEmpty(sitePrefix))
			{
				string randomPrefix = OobProvider.RandomPrefix;
				ULS.SendTraceTag(1630694755u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/EnsureOobPrefix: new prefix will be '{0}'", randomPrefix);
				OobProvider.SetSitePrefix(site, randomPrefix);
			}
		}
		finally
		{
			ULS.SendTraceTag(1630694756u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID/EnsureOobPrefix: Leaving");
		}
	}

	internal static void SetAssignmentPropertyWeb(SPWeb web, bool fEnable)
	{
		((StringDictionary)(object)web.Properties)["docid_enabled"] = (fEnable ? "1" : "0");
		web.Properties.Update();
	}

	internal static void SetAssignmentProperty(SPSite site, bool fEnable)
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessSite(site, delegate(SPWeb web)
		{
			SetAssignmentPropertyWeb(web, fEnable);
		}, null);
		SetAssignmentPropertyWeb(site.RootWeb, fEnable);
	}

	internal static void RegisterUnregisterEventHandler(SPContentType ct, SPEventReceiverType eventReceiverType, int id, bool fRegister)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (fRegister)
		{
			CommonUtility.AddEventHandler(ct, "Document ID Generator", handlerClassType, eventReceiverType, id, (SPEventReceiverSynchronization)1);
		}
		else
		{
			CommonUtility.RemoveEventHandler(ct, "Document ID Generator", eventReceiverType);
		}
	}

	internal static void RegisterUnregisterEventHandlers(SPContentType ct, bool fRegister)
	{
		RegisterUnregisterEventHandler(ct, (SPEventReceiverType)10001, 1000, fRegister);
		RegisterUnregisterEventHandler(ct, (SPEventReceiverType)10002, 1001, fRegister);
		RegisterUnregisterEventHandler(ct, (SPEventReceiverType)10004, 1002, fRegister);
		RegisterUnregisterEventHandler(ct, (SPEventReceiverType)10006, 1003, fRegister);
	}

	internal static void RegisterUnregisterFields(SPContentType ct, bool fRegister)
	{
		if (fRegister)
		{
			RegisterFields(ct);
		}
	}

	internal static void RegisterFields(SPContentType ct)
	{
		CommonUtility.EnsureSetupListField(ct, "$Resources:dlccore,DocId_ColumnName_Value;", "_dlc_DocId", s_guidDocIdField, "$Resources:dlccore,DocId_ColumnDescription_Value;", (SPFieldType)2, fRequired: false, fReadOnly: true, fSealed: true, fHidden: false, fClientHidden: false, "ShowInDisplayForm=\"FALSE\" ShowInListSettings=\"FALSE\" ShowInVersionHistory=\"FALSE\" ShowInViewForms=\"FALSE\"");
		CommonUtility.EnsureSetupListField(ct, "$Resources:dlccore,DocId_ColumnName_URL;", "_dlc_DocIdUrl", s_guidDocIdUrlField, "$Resources:dlccore,DocId_ColumnDescription_URL;", (SPFieldType)11, fRequired: false, fReadOnly: true, fSealed: true, fHidden: false, fClientHidden: true, string.Format(CultureInfo.InvariantCulture, "ShowInDisplayForm=\"TRUE\" Sortable=\"FALSE\" AuthoringInfo=\"{0}\"", new object[1] { SPUtility.GetLocalizedString("$Resources:core,linked_to_document;", "core", (uint)CultureInfo.CurrentUICulture.LCID) }));
		CommonUtility.EnsureSetupListField(ct, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_ColumnName_PersistId), "_dlc_DocIdPersistId", s_guidDocIdPersistIdField, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_ColumnDescription_PersistId), (SPFieldType)8, fRequired: false, fReadOnly: true, fSealed: true, fHidden: true, fClientHidden: true, "");
	}

	internal static string GetUrlWithHint(SPListItem listItem, string docId)
	{
		return GetUrlForDocId(listItem, docId, fAddHint: true);
	}

	internal static string GetDocIdFromListItem(SPListItem item)
	{
		try
		{
			return item[FieldId.DocumentId] as string;
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
	}

	private static string GetUrlForDocId(SPListItem spListItem, string docId)
	{
		return GetUrlForDocId(spListItem, docId, fAddHint: false);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private static string GetUrlForDocId(SPListItem spListItem, string docId, bool fAddHint)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append(spListItem.Web.Url);
		stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(spListItem.Web) + "/DocIdRedir.aspx?ID=");
		stringBuilder.Append(HttpUtility.UrlEncode(docId));
		if (fAddHint)
		{
			stringBuilder.Append("&hintUrl=");
			stringBuilder.Append(HttpUtility.UrlEncode(spListItem.Url));
		}
		return stringBuilder.ToString();
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3", "668f6607-4c56-4fbf-918e-2fe4a3e6f6f2" })]
	private static bool SavingToDropOffZone(SPListItem spListItem)
	{
		SPWeb web = spListItem.Web;
		string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, spListItem.Url);
		string strUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, EcmCommonUrls.GetUrl(web, EcmCommonUrls.Id.DropOffZone));
		string value = UrlUtility.EnsureTrailingSlash(strUrl);
		return text.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	internal static void SaveDocId(SPListItem spListItem, string docId, bool bResetPersistIdField)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = string.IsNullOrEmpty(docId);
		if (flag2)
		{
			docId = "000-00-0000";
		}
		bool? flag3 = (bool?)spListItem[s_guidDocIdPersistIdField];
		string text = spListItem[s_guidDocIdField] as string;
		string text2 = (spListItem.Properties.ContainsKey("_dlc_DocIdItemGuid") ? (spListItem.Properties["_dlc_DocIdItemGuid"] as string) : null);
		string text3 = spListItem[s_guidDocIdUrlField] as string;
		if (bResetPersistIdField)
		{
			spListItem[s_guidDocIdPersistIdField] = false;
			if (spListItem.Properties.ContainsKey("_dlc_DocIdIsMove"))
			{
				spListItem.Properties.Remove("_dlc_DocIdIsMove");
			}
		}
		spListItem[s_guidDocIdField] = docId;
		spListItem.Properties["_dlc_DocIdItemGuid"] = spListItem.UniqueId.ToString();
		if (flag2)
		{
			spListItem[s_guidDocIdUrlField] = string.Empty;
		}
		else
		{
			SPFieldUrlValue val = null;
			val = new SPFieldUrlValue();
			val.Url = GetUrlForDocId(spListItem, docId);
			val.Description = docId;
			spListItem[s_guidDocIdUrlField] = val;
			if (SavingToDropOffZone(spListItem))
			{
				spListItem[s_guidDocIdPersistIdField] = true;
			}
		}
		bool? flag4 = flag3;
		bool? flag5 = (bool?)spListItem[s_guidDocIdPersistIdField];
		if (flag4 == true != (flag5 == true) || flag4.HasValue != flag5.HasValue || text != spListItem[s_guidDocIdField] as string || text2 != spListItem.UniqueId.ToString() || text3 != spListItem[s_guidDocIdUrlField] as string)
		{
			flag = true;
		}
		if (flag)
		{
			spListItem.SystemUpdate(false);
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal static bool AssignDocId(SPListItem spListItem)
	{
		bool flag = spListItem.Properties.ContainsKey(CommonUtility.StubPropertyKey);
		string text = null;
		if (!flag)
		{
			DocumentIdProvider provider = GetProvider(spListItem.Web);
			text = provider.GenerateDocumentId(spListItem);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
		}
		string url = spListItem.Url;
		SaveDocId(spListItem, text, bResetPersistIdField: false);
		ULS.SendTraceTag(3539603u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "FeatureUsageEvent: assigned Document ID {0} to item {1}", text, url);
		return true;
	}

	public static bool ResetDocId(SPListItem item)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SPContentTypeId contentTypeId = item.ContentTypeId;
		bool flag = false;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Document) || (flag = ((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet)))
		{
			bool flag2 = CommonUtilities.IsRecord(item);
			if (!flag)
			{
				SPFile file = item.File;
				if (!flag2 && file != null && ((int)file.CheckOutType == 0 || (int)file.CheckOutType == 1))
				{
					return false;
				}
			}
			if (flag2)
			{
				CommonUtilities.BypassLocks(item, (BypassLockedItemDelegateMethod)delegate(SPListItem argItem)
				{
					AssignDocId(argItem);
				});
			}
			else
			{
				AssignDocId(item);
			}
		}
		return true;
	}

	private static bool IsAspxFile(string filename)
	{
		return IsAspxFile(SPResourcePath.FromLegacyUrl(filename));
	}

	private static bool IsAspxFile(SPResourcePath filepath)
	{
		if (!SPResourcePath.IsNullOrEmpty(filepath))
		{
			return filepath.DecodedUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "a5517aa7-135b-4950-80d9-1768d9e6d27a", "3067afc8-5e8e-44c3-a4e3-21e7c229af83" })]
	internal static bool IsLinkCreation(SPItemEventProperties properties)
	{
		if (properties.BeforeProperties == null || properties.AfterProperties == null)
		{
			return false;
		}
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentId.IsLinkCreationKillSwitchId"))
		{
			if (!IsAspxFile(properties.BeforePath))
			{
				return IsAspxFile(properties.AfterPath);
			}
			return false;
		}
		if (!IsAspxFile(properties.BeforeUrl))
		{
			return IsAspxFile(properties.AfterUrl);
		}
		return false;
	}

	internal unsafe static bool DocIdEventReceiverCheck(SPListItem item, SPItemEventProperties eventProperties)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			return false;
		}
		if (!IsAssignmentEnabled(item.Web))
		{
			return false;
		}
		SPContentTypeId contentTypeId = item.ContentTypeId;
		object obj = SPContentTypeId.Empty;
		if (((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).Equals(obj))
		{
			string text = ((eventProperties != null) ? (eventProperties.AfterProperties["ContentTypeId"] as string) : (item.Properties["ContentTypeId"] as string));
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			((SPContentTypeId)(ref contentTypeId))._002Ector(text);
		}
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Document) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
		{
			return false;
		}
		return true;
	}

	internal static void ItemChangedInternal(SPItemEventProperties properties, bool fOverwrite)
	{
		if (properties.ListItemId <= 0 || !(properties.ListId != Guid.Empty))
		{
			return;
		}
		try
		{
			bool fPersistId = false;
			string beforeDocId = null;
			string afterDocId = null;
			try
			{
				beforeDocId = (string)properties.BeforeProperties["_dlc_DocId"];
				string text = ((properties.BeforeProperties["_dlc_DocIdPersistId"] != null) ? properties.BeforeProperties["_dlc_DocIdPersistId"].ToString() : string.Empty);
				if (!string.IsNullOrEmpty(text) && !bool.TryParse(text, out fPersistId))
				{
					if (text.Equals("1", StringComparison.OrdinalIgnoreCase))
					{
						fPersistId = true;
					}
					else
					{
						fPersistId = false;
					}
				}
			}
			catch (ArgumentException)
			{
			}
			try
			{
				afterDocId = (string)properties.AfterProperties["_dlc_DocId"];
			}
			catch (ArgumentException)
			{
			}
			string empty = string.Empty;
			try
			{
				empty = ((properties.AfterProperties["_dlc_DocIdPersistId"] != null) ? properties.AfterProperties["_dlc_DocIdPersistId"].ToString() : string.Empty);
				if (!fPersistId && !string.IsNullOrEmpty(empty) && !bool.TryParse(empty, out fPersistId))
				{
					if (empty.Equals("1", StringComparison.OrdinalIgnoreCase))
					{
						fPersistId = true;
					}
					else
					{
						fPersistId = false;
					}
				}
			}
			catch (ArgumentException)
			{
			}
			if (fPersistId && properties.AfterProperties["_dlc_DocIdIsMove"] == null)
			{
				fPersistId = false;
			}
			if (fPersistId)
			{
				fOverwrite = false;
			}
			bool fStubbed = properties.AfterProperties[CommonUtility.StubPropertyKey] != null;
			string existingId = (string.IsNullOrEmpty(afterDocId) ? beforeDocId : afterDocId);
			bool flag = false;
			flag |= fStubbed && !IsZero(existingId);
			flag = flag || fPersistId;
			flag = flag || fOverwrite;
			flag |= string.IsNullOrEmpty(existingId);
			if (!flag)
			{
				flag = !string.Equals(beforeDocId, afterDocId, StringComparison.OrdinalIgnoreCase);
			}
			if (!flag)
			{
				return;
			}
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("DocId.ItemChangedInternal", 1000u, 8, 1);
			bool shouldRetryTwice = !SPKillSwitch.IsActivated(new Guid("{10d7841b-128f-4141-b4e1-218ef9d67a68}"), "3/22/2018", "Retry doc ID assignment twice");
			EventReceiverUtility.RunAndHandleVersionConflictsEx(monitoredScopeWrapper, disableEventFiring: true, properties, delegate(SPListItem item)
			{
				if (DocIdEventReceiverCheck(item, properties))
				{
					if (fStubbed)
					{
						SaveDocId(item, null, bResetPersistIdField: false);
					}
					else
					{
						bool flag2 = fOverwrite && item.Properties.ContainsKey("_dlc_DocIdItemGuid") && string.Equals(item.Properties["_dlc_DocIdItemGuid"] as string, item.UniqueId.ToString(), StringComparison.OrdinalIgnoreCase);
						if (flag2 && item.Properties.ContainsKey("_dlc_DocId"))
						{
							existingId = (string.IsNullOrEmpty(item.Properties["_dlc_DocId"] as string) ? existingId : (item.Properties["_dlc_DocId"] as string));
						}
						if ((fOverwrite && !flag2) || string.IsNullOrEmpty(existingId))
						{
							AssignDocId(item);
						}
						else
						{
							if (!fPersistId && !string.IsNullOrEmpty(beforeDocId) && !string.IsNullOrEmpty(afterDocId) && !string.Equals(beforeDocId, afterDocId, StringComparison.OrdinalIgnoreCase))
							{
								string text2 = null;
								try
								{
									text2 = (string)properties.AfterProperties["_dlc_DocIdItemGuid"];
								}
								catch (ArgumentException)
								{
								}
								if (!string.IsNullOrEmpty(text2) && !string.Equals(text2, item.UniqueId.ToString(), StringComparison.OrdinalIgnoreCase))
								{
									existingId = beforeDocId;
								}
							}
							SaveDocId(item, existingId, fPersistId);
						}
					}
				}
			}, shouldRetryTwice);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(913011761u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Exception while assigning Document ID: {0}", ex4.Message);
			if (ex4 is NullReferenceException || ex4 is SEHException)
			{
				throw;
			}
			if (ex4 is SPException)
			{
				EventReceiverUtility.IsVersionConflictException(ex4);
			}
		}
	}
}
