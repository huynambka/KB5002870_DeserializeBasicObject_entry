using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.OfficialFileWSProxy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.RecordsManagement.Reporting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Holds;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Hold
{
	public enum HoldProcessingResult
	{
		Success,
		Failure,
		InDropOffZone
	}

	internal enum HoldProcessingType
	{
		local,
		export
	}

	internal class HoldsListCache : IDisposable
	{
		private SPSite m_site;

		private SPWeb m_web;

		private bool m_assumeOwnership;

		private SPSite m_siteHub;

		private List<SPWeb> m_openedWebs;

		private Dictionary<string, SPList> m_holdsLists;

		private bool m_bCachedListsInited;

		public Dictionary<string, SPList> HoldsLists => m_holdsLists;

		public HoldsListCache(SPSite site, SPWeb web, bool assumeOwnership, SPUser user)
		{
			Init(site, web, assumeOwnership);
			CacheApplicableHoldsLists(web, user);
		}

		public HoldsListCache(SPSite site)
		{
			Init(site, null, assumeOwnership: false);
			EnsureCachedLists();
		}

		private void Init(SPSite site, SPWeb web, bool assumeOwnership)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			m_site = site;
			m_web = web;
			m_assumeOwnership = assumeOwnership;
			m_openedWebs = new List<SPWeb>();
			m_holdsLists = new Dictionary<string, SPList>();
		}

		private void CacheApplicableHoldsLists(SPWeb web, SPUser user)
		{
			SPList val = null;
			SPWeb web2 = null;
			GetApplicableHoldsListUrls(web, out var _, out var scApplicableParentHolds);
			StringEnumerator enumerator = scApplicableParentHolds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				try
				{
					val = GetListFromHoldUrl(web.Site, ref m_siteHub, enumerator.Current, out web2);
					if (val.DoesUserHavePermissions(user, (SPBasePermissions)1))
					{
						m_holdsLists.Add(enumerator.Current, val);
						m_openedWebs.Add(web2);
					}
					else
					{
						web2.Close();
					}
				}
				catch
				{
					ULS.SendTraceTag(880441446u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Unable to retrive holdsList from url ({0})", enumerator.Current);
				}
			}
			m_bCachedListsInited = true;
		}

		private void EnsureCachedLists()
		{
			if (!m_bCachedListsInited)
			{
				string blob = ((StringDictionary)(object)m_site.RootWeb.Properties)["_Holds_List_Cache_"];
				StringCollection scHoldsList = DeserializeHoldCache(blob);
				PopulateHoldsListsFromCache(scHoldsList);
				m_bCachedListsInited = true;
			}
		}

		private void PopulateHoldsListsFromCache(StringCollection scHoldsList)
		{
			StringEnumerator enumerator = scHoldsList.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				try
				{
					SPList listFromHoldUrlWrapper = GetListFromHoldUrlWrapper(current);
					m_holdsLists.Add(current, listFromHoldUrlWrapper);
				}
				catch
				{
					ULS.SendTraceTag(880441447u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Unable to retrive holdsList from url ({0})", current);
				}
			}
		}

		private SPList GetListFromHoldUrlWrapper(string holdListUrl)
		{
			SPWeb web;
			SPList listFromHoldUrl = GetListFromHoldUrl(m_site, ref m_siteHub, holdListUrl, out web);
			m_openedWebs.Add(web);
			return listFromHoldUrl;
		}

		public void Dispose()
		{
			if (m_openedWebs != null)
			{
				foreach (SPWeb openedWeb in m_openedWebs)
				{
					openedWeb.Close();
				}
				m_openedWebs = null;
			}
			if (m_siteHub != null)
			{
				m_siteHub.Close();
				m_siteHub = null;
			}
			if (m_web != null)
			{
				if (m_assumeOwnership)
				{
					m_web.Close();
				}
				m_web = null;
			}
			if (m_site != null)
			{
				if (m_assumeOwnership)
				{
					m_site.Close();
				}
				m_site = null;
			}
		}
	}

	private const string s_strHoldsListColumn_DisplayName = "Title";

	private const string s_strHoldsListColumn_DisplayLinkName = "LinkTitle";

	private const string s_strHoldsListColumn_CountInternal = "_dlc_HoldCount";

	private const string s_strHoldsNewFieldInternalName = "_dlc_Holds_Property";

	private const string s_strHoldsOldFieldInternalName = "_dlc_Holds";

	private const string s_strEdiscoveryClawHub = "eDiscovery_SiteSubscription_Hub";

	private const string s_strIsEdiscoveryClawHub = "Is_eDiscovery_SiteSubscription_Hub";

	private const string s_strEdiscoverySearchScope = "eDiscovery_SiteSubscription_SearchScope";

	internal const string s_guidHoldsField = "{8E069E34-1CBF-4522-A60D-4831525B8436}";

	internal const string s_strHoldsListCache = "_Holds_List_Cache_";

	internal const string strHoldEventDataTemplate = "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>";

	internal const string strNewHoldEventDataTemplate = "<data HoldId='{0}'><HoldName>{1}</HoldName><Description>{2}</Description><ManagedBy>{3}</ManagedBy></data>";

	private const string s_strWebProp_IsHoldEnabled = "IsHoldEnabled";

	private const string s_WebProp_HoldsListGuid = "HoldListID";

	private const string s_WebProp_HoldReportsListGuid = "HoldReportsListID";

	private const string s_strHoldExclusion = "HoldExcluded";

	private const string s_strBlockDeletion = "BlockDeletion";

	private const string s_strHasItemsOnHold = "HasItemsOnHold";

	private const string s_strHoldReportExtension = ".xlsx";

	private const string s_strHoldReportTemplateFileName = "hold.xlsx";

	private const string s_strLocalHold = "[local]/";

	private const string s_strExternalHold = "[external]/";

	private const string strCustomHoldProcessorRegistration = "_eDiscovery_CustomHoldsProcessor";

	private static string s_strActiveHoldsQueryNoOrderBy = string.Format(CultureInfo.InvariantCulture, "<Where><IsNull><FieldRef Name='{0}'/></IsNull></Where>", new object[1] { HoldsListColumn_HoldStatusInternal });

	private static string s_strHeldItemsQueryNoOrderBy = string.Format(CultureInfo.InvariantCulture, "<Where><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{1}</Value></Geq></Where>", new object[2]
	{
		FieldId.HoldRecordStatus.ToString(),
		4096
	});

	private static readonly string s_strHeldItemsQuery = s_strHeldItemsQueryNoOrderBy + ContentIterator.ItemEnumerationOrderByID;

	private static readonly string s_strHeldItemsQueryIndexedForList = s_strHeldItemsQueryNoOrderBy + ContentIterator.ItemEnumerationOrderByNVPField;

	private static readonly string IsDeletableQueryNoOrderBy = string.Format(CultureInfo.InvariantCulture, "<Where><Or><And><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{1}</Value></Geq><Leq><FieldRef Name='{0}'/><Value Type=\"Integer\">{2}</Value></Leq></And><And><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{3}</Value></Geq><Leq><FieldRef Name='{0}'/><Value Type=\"Integer\">{4}</Value></Leq></And></Or></Where>", FieldId.HoldRecordStatus, 4352, 4369, 256, 273);

	private static readonly string IsDeletableQueryIndexedForList = IsDeletableQueryNoOrderBy + ContentIterator.ItemEnumerationOrderByNVPField;

	private static readonly string IsDeletableQuery = IsDeletableQueryNoOrderBy + ContentIterator.ItemEnumerationOrderByID;

	private static readonly string HasRecordsQueryNoOrderBy = string.Format(CultureInfo.InvariantCulture, "<Where><Or><Or><And><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{1}</Value></Geq><Leq><FieldRef Name='{0}'/><Value Type=\"Integer\">{2}</Value></Leq></And><And><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{3}</Value></Geq><Leq><FieldRef Name='{0}'/><Value Type=\"Integer\">{4}</Value></Leq></And></Or><Or><And><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{5}</Value></Geq><Leq><FieldRef Name='{0}'/><Value Type=\"Integer\">{6}</Value></Leq></And><And><Geq><FieldRef Name='{0}'/><Value Type=\"Integer\">{7}</Value></Geq><Leq><FieldRef Name='{0}'/><Value Type=\"Integer\">{8}</Value></Leq></And></Or></Or></Where>", FieldId.HoldRecordStatus, 16, 17, 272, 273, 4112, 4113, 4368, 4369);

	internal static readonly string HasRecordsQueryIndexedForList = HasRecordsQueryNoOrderBy + ContentIterator.ItemEnumerationOrderByNVPField;

	internal static readonly string HasRecordsQuery = HasRecordsQueryNoOrderBy + ContentIterator.ItemEnumerationOrderByID;

	private static PerfmonManager perfmonManager;

	private static object lockObject = new object();

	internal static List<string> HoldRecordProperties = new List<string>
	{
		"ecm_RecordRestrictions",
		RecordFieldNames.ItemHoldRecordStatus,
		RecordFieldNames.ItemDeclaredRecord,
		"ecm_ItemIsLocked",
		"ecm_ItemLockHolders",
		"ecm_ItemDeleteBlockHolders",
		"IconOverlay",
		HoldsPropertyInternalName
	};

	internal static string s_strLockHoldItemsSettingString = "_dlc_holds_lockhelditemsetting";

	internal static string HoldsListColumn_CountInternal => "_dlc_HoldCount";

	public static string HoldsListColumn_ReportDateInternal => "_dlc_HoldReportDate";

	public static string HoldsListColumn_Description => "_dlc_Description";

	private static string HoldsListColumn_DescriptionFieldDef => "<Field Type='Note' DisplayName='$Resources:dlccore, HoldDiscoveryDescriptionFieldDisplayName;' StaticName='" + HoldsListColumn_Description + "' Name='" + HoldsListColumn_Description + "' Sealed='TRUE' />";

	public static string HoldsListColumn_ManagedBy => "_dlc_ManagedBy";

	private static string HoldsListColumn_ManagedByFieldDef => "<Field Type='User' List='UserInfo' DisplayName='$Resources:dlccore, HoldDiscoveryManagedByFieldDisplayName;' StaticName='" + HoldsListColumn_ManagedBy + "' Name='" + HoldsListColumn_ManagedBy + "' Sealed='TRUE' />";

	public static string HoldsListColumn_HoldStatusInternal => "_dlc_HoldStatus";

	private static string HoldsListColumn_HoldStatusInternalFieldDef => "<Field Type='HoldStatusField' DisplayName='$Resources:dlccore, HoldDiscoveryHoldStatusFieldDisplayName;' StaticName='" + HoldsListColumn_HoldStatusInternal + "' Name='" + HoldsListColumn_HoldStatusInternal + "' ShowInNewForm='FALSE' ShowInEditForm='FALSE' ShowInFileDlg='FALSE' ShowInDisplayForm='TRUE' Sealed='TRUE' ReadOnly='TRUE' />";

	public static string HoldsListColumn_HoldSearchQueries => "_dlc_HoldSearchQueries";

	internal static string HoldsListColumn_HoldSearchQueriesFieldDef => "<Field Type='Note' DisplayName='$Resources:dlccore, HoldDiscoveryQueriesFieldDisplayName;' StaticName='" + HoldsListColumn_HoldSearchQueries + "' Name='" + HoldsListColumn_HoldSearchQueries + "' ShowInNewForm='FALSE' ShowInEditForm='FALSE' ShowInFileDlg='FALSE' ShowInDisplayForm='FALSE' Sealed='TRUE' ReadOnly='TRUE' />";

	internal static string HoldsReportListColumn_SiteUrl => "_dlc_HoldReportList_SiteUrl";

	internal static string HoldsReportListColumn_SiteUrlFieldDef => "<Field Type='Text' DisplayName='$Resources:dlccore, HoldReports_SiteUrl;' StaticName='" + HoldsReportListColumn_SiteUrl + "' Name='" + HoldsReportListColumn_SiteUrl + "' Sealed='TRUE' />";

	internal static string HoldsReportListColumn_HoldItem => "_dlc_HoldReportList_HoldItem";

	internal static string HoldsReportListColumn_HoldItemFieldDef => "<Field Type='Text' DisplayName='$Resources:dlccore, HoldReports_HoldItem;' StaticName='" + HoldsReportListColumn_HoldItem + "' Name='" + HoldsReportListColumn_HoldItem + "' Sealed='TRUE' />";

	internal static string HoldsReportListColumn_HoldItemUrl => "_dlc_HoldReportList_HoldItemUrl";

	internal static string HoldsReportListColumn_HoldItemUrlFieldDef => "<Field Type='Text' DisplayName='$Resources:dlccore, HoldReports_HoldItemUrl;' StaticName='" + HoldsReportListColumn_HoldItemUrl + "' Name='" + HoldsReportListColumn_HoldItemUrl + "' Sealed='TRUE' />";

	internal static string HoldsFieldInternalName => "_dlc_Holds";

	internal static string HoldsLockName => "_dlc_holds_lock";

	internal static string SubmitFileHoldUrlPropertyName => "_dlc_hold_url";

	internal static string SubmitFileHoldCommentPropertyName => "_dlc_hold_comments";

	internal static string SubmitFileHoldIdPropertyName => "_dlc_hold_id";

	internal static string SubmitFileHoldSearchQuery => "_dlc_hold_searchqquery";

	internal static string SubmitFileHoldSearchContextUrl => "_dlc_hold_searchcontexturl";

	internal static int NumHoldCustomProcessingArgs => 5;

	internal static string SubmitFileHoldResult => "HoldsProcessingResult";

	public static string HoldsPropertyInternalName => "_dlc_Holds_Property";

	public static string HoldsRecordsStatusInternalName => FieldId.HoldRecordStatus.ToString();

	private static string HeldItemsQuery => s_strHeldItemsQuery;

	private static string HeldItemsQueryIndexedForList => s_strHeldItemsQueryIndexedForList;

	internal static string ActiveHoldsQuery => s_strActiveHoldsQueryNoOrderBy;

	public static string HoldECBItemFeatureGuid => "9E56487C-795A-4077-9425-54A1ECB84282";

	internal static string HoldsListGuid => "HoldListID";

	internal static string BlockWebDeletionProperty => "DLC_BlockWebDeletion";

	internal static string HoldReportListUpgraded => "_dlc_holdReport_Upgraded";

	internal static PerfmonManager PerfmonManager
	{
		get
		{
			if (perfmonManager == null)
			{
				lock (lockObject)
				{
					if (perfmonManager == null)
					{
						perfmonManager = new PerfmonManager(POID.DLCInstance_Obj);
					}
				}
			}
			return perfmonManager;
		}
	}

	private static string holdReportGroupbyHoldsQuery => "<GroupBy Collapse=\"FALSE\"><FieldRef Name=\"" + HoldsReportListColumn_HoldItem + "\" /></GroupBy>\r\n                    <OrderBy>\r\n                        <FieldRef Name=\"" + HoldsReportListColumn_SiteUrl + "\" />\r\n                    </OrderBy>";

	private static uint maxItemsInView => 100u;

	private Hold()
	{
	}

	public static bool ProvisionList(SPList list)
	{
		bool fUpdateReqd = false;
		if (ProvisionList(list, ref fUpdateReqd))
		{
			if (fUpdateReqd)
			{
				list.Update();
			}
			return true;
		}
		return false;
	}

	private static bool ProvisionList(SPList list, ref bool fUpdateReqd)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!IsHoldEnabled(list.ParentWeb) || IsHoldExclusion(list))
		{
			ULS.SendTraceTag(842020961u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Hold.ProvisionList called on a web ({0}) that does not have hold enabled or on a list ({1}) that is IsHoldExclusion", list.ParentWebUrl, list.Title);
			return false;
		}
		ULS.SendTraceTag(842020962u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold.ProvisionList on web ({0}) and list ({1})", list.ParentWebUrl, list.Title);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)3, 1000);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)9, 1000);
		SPField fieldToEnsure = list.ParentWeb.AvailableFields[FieldId.HoldRecordStatus];
		SPFieldCollection fields = list.Fields;
		bool flag = Records.EnsureListField(fields, fieldToEnsure);
		fUpdateReqd = fUpdateReqd || flag;
		if (!IsHoldUsed(list.ParentWeb))
		{
			MarkWebForHoldsUse(list.ParentWeb);
		}
		return true;
	}

	public static bool UnProvisionList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		ULS.SendTraceTag(842020964u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold.UnProvisionList on web ({0}) and list ({1})", list.ParentWebUrl, list.Title);
		AllowListDeletion(list, fAllow: true);
		return true;
	}

	public static bool ProvisionWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		CultureUtility.RunWithWebCulture(web, delegate
		{
			ULS.SendTraceTag(842020965u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold.ProvisionWeb on web ({0})", web.ServerRelativeUrl);
			SPList val = Utility.UniqueListManager.GetList("HoldListID", web, fThrowIfNotFound: false);
			if (val == null)
			{
				val = CreateHoldsList(web);
				ProvisionFieldsForHoldsList(val);
				ProtectSpecialList(val);
			}
			AddEventHandlersForHoldsList(val);
			val.Audit.AuditFlags = (SPAuditMaskType)(-1);
			val.Audit.Update();
			SPList list = Utility.UniqueListManager.GetList("HoldReportsListID", web, fThrowIfNotFound: false);
			if (list == null)
			{
				list = CreateHoldReportsList(web);
				ProvisionFieldsForHoldsReportList(list);
				list.EnableVersioning = true;
				ProtectSpecialList(list);
			}
			web.Audit.AuditFlags = (SPAuditMaskType)(-1);
			web.Audit.Update();
			MarkWebForHoldsUse(web);
			if (web.Site.RootWeb.ID == web.ID && string.Compare(web.WebTemplate, "OFFILE", StringComparison.OrdinalIgnoreCase) == 0)
			{
				SetLockHoldItemsProperty(web.Site, isLocked: false);
			}
			EnableHoldsAndBlockDelete(web, val, isOnUpgrade: false);
		});
		return true;
	}

	private static SPList CreateHoldsList(SPWeb web)
	{
		return Utility.UniqueListManager.EnsureSetupList("HoldListID", web, "$Resources:dlccore, HoldsListName;", "$Resources:dlccore, HoldsListDescription;", EcmCommonUrls.Id.HoldsList, (SPListTemplateType)100, fOnQuickLaunch: false, fHidden: true);
	}

	private static SPList CreateHoldReportsList(SPWeb web)
	{
		return Utility.UniqueListManager.EnsureSetupList("HoldReportsListID", web, "$Resources:dlccore, HoldReportsListName;", "$Resources:dlccore, HoldReportsListDescription;", EcmCommonUrls.Id.HoldReports, (SPListTemplateType)101, fOnQuickLaunch: false, fHidden: true);
	}

	internal static void EnableHoldsAndBlockDelete(SPWeb web, SPList list, bool isOnUpgrade)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		ElevatedSiteAndWebProcessor val2 = null;
		if (web.Url == web.Site.RootWeb.Url)
		{
			AddHoldsListToCache(web, list);
			AddHoldRecordSiteEventHandlers(web.Site);
		}
		else
		{
			SPSite site = web.Site;
			SPWeb rootWeb = web.Site.RootWeb;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					AddHoldsListToCache(webElev, list);
					AddHoldRecordSiteEventHandlers(siteElev);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, rootWeb, true, false, val);
		}
		if (isOnUpgrade)
		{
			return;
		}
		SPSite site2 = web.Site;
		if (val2 == null)
		{
			val2 = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
			{
				SPList val3 = webElev.Lists[list.ID];
				((SPSecurableObject)val3).BreakRoleInheritance(false);
				val3.AnonymousPermMask64 = (SPBasePermissions)0;
				val3.Update();
			};
		}
		CommonUtilities.RunWithElevatedSiteAndWebEx(site2, web, true, false, val2);
	}

	private static void AddEventHandlersForHoldsList(SPList list)
	{
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "Block Delete", typeof(HoldListEventReceiver), (SPEventReceiverType)3, 1000);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "New Hold", typeof(HoldListEventReceiver), (SPEventReceiverType)10001, 1000);
		ULS.SendTraceTag(1647930990u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Block Delete & Item Added event receivers added to List {0}.", list.RootFolder.Path);
	}

	private static void AddHoldRecordSiteEventHandlers(SPSite site)
	{
		SPEventReceiverDefinitionCollection eventReceivers = site.EventReceivers;
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, "ECM_HoldRecordPropertyPurgeEventReceiver", typeof(HoldRecordSiteEventReceiver), (SPEventReceiverType)1, 1000);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, "Web Deletion", typeof(HoldWebEventReceiver), (SPEventReceiverType)202, 1000);
		ULS.SendTraceTag(1698195065u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Block Web Delete (WebDeleting) & Purge Records and Holds Properties (ItemAdding) event handlers added to SPSite : {0}", site.Url);
	}

	internal static void ProvisionFieldsForHoldsReportList(SPList list)
	{
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsReportListColumn_SiteUrl, HoldsReportListColumn_SiteUrlFieldDef, fAddToDefaultView: true, (SPAddFieldOptions)12);
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsReportListColumn_HoldItem, HoldsReportListColumn_HoldItemFieldDef, fAddToDefaultView: false, (SPAddFieldOptions)12);
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsReportListColumn_HoldItemUrl, HoldsReportListColumn_HoldItemUrlFieldDef, fAddToDefaultView: false, (SPAddFieldOptions)12);
		list.Views.Add(SPUtility.GetLocalizedString("$Resources:dlccore, HoldReports_HoldViewName;", (string)null, list.ParentWeb.Language), list.DefaultView.ViewFields.ToStringCollection(), holdReportGroupbyHoldsQuery, maxItemsInView, true, true);
	}

	private static void ProvisionFieldsForHoldsList(SPList list)
	{
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsListColumn_Description, HoldsListColumn_DescriptionFieldDef, fAddToDefaultView: true, (SPAddFieldOptions)12);
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsListColumn_ManagedBy, HoldsListColumn_ManagedByFieldDef, fAddToDefaultView: true, (SPAddFieldOptions)12);
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsListColumn_HoldStatusInternal, HoldsListColumn_HoldStatusInternalFieldDef, fAddToDefaultView: true, (SPAddFieldOptions)12);
		Microsoft.Office.DocumentManagement.CommonUtility.EnsureSetupListField(list, HoldsListColumn_HoldSearchQueries, HoldsListColumn_HoldSearchQueriesFieldDef, fAddToDefaultView: false, (SPAddFieldOptions)12);
		Utility.EnsureSetupListDefaultView(list, new string[4] { "LinkTitle", HoldsListColumn_Description, HoldsListColumn_ManagedBy, HoldsListColumn_HoldStatusInternal }, fTryType: false);
	}

	private static void MarkWebForHoldsUse(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!((StringDictionary)(object)web.Properties).ContainsKey("IsHoldEnabled"))
		{
			ULS.SendTraceTag(842020966u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "s_strWebProp_IsHoldEnabled was not set on web ({0}), setting", web.ServerRelativeUrl);
			((StringDictionary)(object)web.Properties).Add("IsHoldEnabled", "true");
			web.Properties.Update();
		}
	}

	public static void NominateEdiscoverySuscriptionHub(SPSite site)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		if (siteSubscription == null)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionNoSubscriptionForSite));
		}
		SPServiceContext context = SPServiceContext.GetContext(site);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
		Guid guid = default(Guid);
		if (settings.TryGetProperty("eDiscovery_SiteSubscription_Hub", ref guid) && guid != site.ID)
		{
			SPSite val = new SPSite(guid);
			try
			{
				val.RootWeb.AllowUnsafeUpdates = true;
				((StringDictionary)(object)val.RootWeb.Properties)["Is_eDiscovery_SiteSubscription_Hub"] = bool.FalseString;
				val.RootWeb.Properties.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
			properties.SetValue("eDiscovery_SiteSubscription_Hub", site.ID);
			((SPSiteSubscriptionSettingsObject)properties).Update();
		}
		site.RootWeb.AllowUnsafeUpdates = true;
		((StringDictionary)(object)site.RootWeb.Properties)["Is_eDiscovery_SiteSubscription_Hub"] = bool.TrueString;
		site.RootWeb.Properties.Update();
	}

	public static SPSite GetEdiscoveryHub(SPSite site)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		if (siteSubscription == null)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionNoSubscriptionForSite));
		}
		SPSite result = null;
		SPServiceContext context = SPServiceContext.GetContext(site);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
		Guid guid = default(Guid);
		if (settings.TryGetProperty("eDiscovery_SiteSubscription_Hub", ref guid))
		{
			result = new SPSite(guid);
		}
		return result;
	}

	internal static bool IsEdiscoverySubscriptionHub(SPSite site)
	{
		try
		{
			string value = ((StringDictionary)(object)site.RootWeb.Properties)["Is_eDiscovery_SiteSubscription_Hub"];
			if (!string.IsNullOrEmpty(value) && bool.TryParse(value, out var result))
			{
				return result;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static void EnableEdiscoveryForAllSubscriptionSites(SPList clawHoldsList)
	{
		SPSiteSubscription siteSubscription = clawHoldsList.ParentWeb.Site.SiteSubscription;
		SPSiteSubscriptionSiteCollection sites = siteSubscription.Sites;
		IEnumerator<SPSite> typedEnumerator = ((SPBaseCollection)sites).GetTypedEnumerator<SPSite>();
		while (typedEnumerator.MoveNext())
		{
			SPWeb rootWeb = typedEnumerator.Current.RootWeb;
			rootWeb.AllowUnsafeUpdates = true;
			AddHoldsListToCache(rootWeb, clawHoldsList);
			AddHoldRecordSiteEventHandlers(typedEnumerator.Current);
		}
	}

	internal static void SaveSearchScopeOnHub(string searchScope, SPSite hubSite)
	{
		((StringDictionary)(object)hubSite.RootWeb.Properties)["eDiscovery_SiteSubscription_SearchScope"] = searchScope;
		hubSite.RootWeb.Properties.Update();
	}

	internal static string RetrieveSearchScopeOnHub(SPSite hubSite)
	{
		return ((StringDictionary)(object)hubSite.RootWeb.Properties)["eDiscovery_SiteSubscription_SearchScope"];
	}

	public static void RegisterCustomHoldProcessor(string strAssembly, string strClass, SPWebApplication webApp)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(strAssembly, "strAssembly");
		CommonUtilities.ConfirmNotNullOrEmptyString(strClass, "strClass");
		CommonUtilities.ConfirmNotNull((object)webApp, "webApp");
		IHoldsHandler holdsHandler = Utility.CreateInstanceOfType<IHoldsHandler>(strAssembly, strClass, fThrowOnError: true, fCacheInstances: true);
		CommonUtilities.ConfirmNotNull((object)holdsHandler, "ihhInstance");
		List<string> list = new List<string>(2);
		list.Add(strAssembly);
		list.Add(strClass);
		((SPPersistedObject)webApp).Properties["_eDiscovery_CustomHoldsProcessor"] = list;
		((SPPersistedObject)webApp).Update();
	}

	public static void UnRegisterCustomHoldProcessor(SPWebApplication webApp)
	{
		CommonUtilities.ConfirmNotNull((object)webApp, "webApp");
		((SPPersistedObject)webApp).Properties["_eDiscovery_CustomHoldsProcessor"] = null;
		((SPPersistedObject)webApp).Update();
	}

	internal static IHoldsHandler GetCustomHoldHandler(SPWebApplication webApp)
	{
		CommonUtilities.ConfirmNotNull((object)webApp, "webApp");
		IHoldsHandler result = null;
		object obj = ((SPPersistedObject)webApp).Properties["_eDiscovery_CustomHoldsProcessor"];
		if (obj != null)
		{
			List<string> list = null;
			try
			{
				list = (List<string>)obj;
				string text = list[0];
				string text2 = list[1];
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					result = Utility.CreateInstanceOfType<IHoldsHandler>(text, text2, fThrowOnError: true, fCacheInstances: true);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947482723u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Error Getting custom hold processor " + ex.Message, null);
			}
		}
		return result;
	}

	public static bool GetLockHoldItemsProperty(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		string strA = ((StringDictionary)(object)site.RootWeb.Properties)[s_strLockHoldItemsSettingString];
		if (string.Compare(strA, bool.FalseString, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return false;
		}
		return true;
	}

	public static void SetLockHoldItemsProperty(SPSite site, bool isLocked)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		((StringDictionary)(object)site.RootWeb.Properties)[s_strLockHoldItemsSettingString] = isLocked.ToString();
		site.RootWeb.Properties.Update();
	}

	internal static string HoldItemDisplayName(SPListItem hold, bool withWeb)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (withWeb)
		{
			stringBuilder.Append(hold.Web.Title);
			stringBuilder.Append(" : ");
			stringBuilder.Append(hold.Title);
		}
		else
		{
			stringBuilder.Append(hold.Title);
		}
		return stringBuilder.ToString();
	}

	internal static SPListItem GetHoldFromUrl(SPSite site, ref SPSite hubSite, string holdUrl, out SPWeb web)
	{
		SPList val = null;
		string holdListUrl = holdUrl.Substring(0, holdUrl.LastIndexOf('/'));
		string value = holdUrl.Substring(holdUrl.LastIndexOf('/') + 1);
		val = GetListFromHoldUrl(site, ref hubSite, holdListUrl, out web);
		return val.GetItemById(Convert.ToInt32(value, NumberFormatInfo.InvariantInfo));
	}

	internal static void RemoveHoldsFromCache(SPWeb web, StringCollection scHoldsToRemove)
	{
		string blob = ((StringDictionary)(object)web.Site.RootWeb.Properties)["_Holds_List_Cache_"];
		StringCollection stringCollection = DeserializeHoldCache(blob);
		StringEnumerator enumerator = scHoldsToRemove.GetEnumerator();
		while (enumerator.MoveNext())
		{
			stringCollection.Remove(enumerator.Current);
		}
		StringEnumerator enumerator2 = stringCollection.GetEnumerator();
		StringBuilder stringBuilder = new StringBuilder();
		while (enumerator2.MoveNext())
		{
			stringBuilder.Append(enumerator2.Current);
			stringBuilder.Append(';');
		}
		((StringDictionary)(object)web.Site.RootWeb.Properties)["_Holds_List_Cache_"] = stringBuilder.ToString();
	}

	internal static void GetApplicableHoldsListUrls(SPWeb web, out StringCollection scApplicableChildHolds, out StringCollection scApplicableParentHolds)
	{
		scApplicableChildHolds = new StringCollection();
		scApplicableParentHolds = new StringCollection();
		string blob = ((StringDictionary)(object)web.Site.RootWeb.Properties)["_Holds_List_Cache_"];
		StringCollection stringCollection = DeserializeHoldCache(blob);
		bool isChildHold = false;
		bool isParentHold = false;
		if (stringCollection == null || stringCollection.Count <= 0)
		{
			return;
		}
		StringEnumerator enumerator = stringCollection.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (IsThisHoldApplicable(web, enumerator.Current, out isChildHold, out isParentHold))
			{
				if (isChildHold)
				{
					scApplicableChildHolds.Add(enumerator.Current);
				}
				if (isParentHold)
				{
					scApplicableParentHolds.Add(enumerator.Current);
				}
			}
		}
	}

	private static bool IsThisHoldApplicable(SPWeb web, string holdUrl, out bool isChildHold, out bool isParentHold)
	{
		bool result = false;
		isChildHold = false;
		isParentHold = false;
		string text = ParseUrlAndGetHoldType(holdUrl, out var bIsLocalHold);
		if (bIsLocalHold)
		{
			text = SPUrlUtility.CombineUrl(web.Site.ServerRelativeUrl, text);
			string text2 = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "/");
			string webUrlFromRelativeHoldUrl = GetWebUrlFromRelativeHoldUrl(text);
			if (webUrlFromRelativeHoldUrl.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				isChildHold = true;
			}
			if (text2.StartsWith(webUrlFromRelativeHoldUrl, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				isParentHold = true;
			}
		}
		else
		{
			result = true;
			isParentHold = true;
		}
		return result;
	}

	internal static SPList GetListFromHoldUrl(SPSite localSite, ref SPSite hubSite, string holdListUrl, out SPWeb web)
	{
		SPList result = null;
		SPSite val = null;
		bool flag = false;
		web = null;
		hubSite = null;
		if (localSite == null)
		{
			throw new ArgumentException("localSite");
		}
		string text = ParseUrlAndGetHoldType(holdListUrl, out var bIsLocalHold);
		string text2 = null;
		if (bIsLocalHold)
		{
			val = localSite;
		}
		else
		{
			if (hubSite == null)
			{
				flag = true;
				hubSite = GetEdiscoveryHub(localSite);
			}
			val = hubSite;
		}
		if (val != null)
		{
			text = SPUrlUtility.CombineUrl(val.ServerRelativeUrl, text);
			text2 = GetWebUrlFromRelativeHoldUrl(text);
			web = val.OpenWeb(text2);
			try
			{
				result = web.GetList(text);
			}
			catch
			{
				if (flag && hubSite != null)
				{
					hubSite.Close();
					hubSite = null;
				}
				web.Close();
				web = null;
				throw;
			}
		}
		return result;
	}

	private static void AddHoldsListToCache(SPWeb web, SPList list)
	{
		string text = ((StringDictionary)(object)web.Properties)["_Holds_List_Cache_"];
		string holdSpecificUrl = GetHoldSpecificUrl(web.Site, list);
		string text2 = AddItemToHoldCache(holdSpecificUrl, text);
		if (text2 != text)
		{
			((StringDictionary)(object)web.Properties)["_Holds_List_Cache_"] = text2;
			web.Properties.Update();
			ULS.SendTraceTag(1647930992u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List {0} added to the holdslist cache for the rootweb {1}. New cache value {2}", list.RootFolder.Path, web.Url, text2);
		}
	}

	public static SPList GetHoldsList(SPWeb web)
	{
		return GetHoldsList(web, fThrowIfNotFound: true);
	}

	internal static SPList GetHoldsList(SPWeb web, bool fThrowIfNotFound)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return Utility.UniqueListManager.GetList("HoldListID", web, fThrowIfNotFound, PolicyResourceManager.Ids.ExceptionNoPermissionsOnHoldsList);
	}

	internal static SPListItem GetHold(SPWeb web, int holdID)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPList holdsList = GetHoldsList(web);
		if (holdsList == null)
		{
			throw new ArgumentException("web");
		}
		return holdsList.GetItemById(holdID);
	}

	internal static string GetHoldItemDisplayUrl(SPListItem hold)
	{
		string text = SPUrlUtility.CombineUrl(hold.ParentList.ParentWeb.Url, "/");
		text = SPUrlUtility.CombineUrl(text, hold.ParentList.RootFolder.Path.DecodedUrl);
		return SPUrlUtility.CombineUrl(text, "/DispForm.aspx?ID=" + ((SPItem)hold).ID);
	}

	internal static HoldInfo[] GetExternalHoldsInfo(string siteUrl)
	{
		OfficialFileProxy officialFileProxy = new OfficialFileProxy(siteUrl);
		officialFileProxy.Credentials = CredentialCache.DefaultCredentials;
		return officialFileProxy.GetHoldsInfo();
	}

	internal static bool SendFile(string officialFileWsUrl, SPListItem itemToSend, string holdDisplayUrl, string holdIdString, string comments, string holdSearchQuery, string searchContextUrl, out string strMessage)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		if (string.IsNullOrEmpty(officialFileWsUrl))
		{
			throw new ArgumentNullException("officialFileWsUrl");
		}
		if (itemToSend == null)
		{
			throw new ArgumentNullException("itemToSend");
		}
		if (string.IsNullOrEmpty(holdDisplayUrl))
		{
			throw new ArgumentNullException("holdDisplayUrl");
		}
		strMessage = string.Empty;
		RecordsRepositoryProperty[] properties = null;
		bool fileSubmittedSuccessfully = false;
		string additionalInfo = string.Empty;
		Uri itemUri = SPResourcePath.ToUri(SPUrlUtility.CombineUrl(itemToSend.Web.Path, itemToSend.File.Path));
		string contentType = ((object)itemToSend.ContentType).ToString();
		Uri destinationUri = new Uri(officialFileWsUrl);
		SPUser currentUser = itemToSend.Web.CurrentUser;
		string strCurrentUser = ((((SPPrincipal)currentUser).LoginName == "SHAREPOINT\\system") ? string.Empty : ((SPPrincipal)currentUser).Name);
		CommonUtilities.RunWithElevatedSiteAndWebEx(itemToSend.Web.Site, itemToSend.Web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected O, but got Unknown
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			SPListItem val = itemToSend;
			if (isNewUserToken)
			{
				val = CommonUtilities.GetListItemFromWeb(webElev, itemToSend.Path);
			}
			properties = RecordsRepositoryPropertiesFromListItem(val, holdDisplayUrl, comments, holdIdString, holdSearchQuery, searchContextUrl);
			SPFile.SendToOfficialFile(webElev, itemUri, val.File.OpenBinary(), properties, contentType, destinationUri, strCurrentUser, (SPOfficialFileSubmissionMode)0, (CustomFileSubmissionPostProcessing)delegate(XmlDocument xmlDataResponse)
			{
				string strMessage2 = string.Empty;
				fileSubmittedSuccessfully = AddToHold.AnalyzeSubmissionResult(xmlDataResponse, out strMessage2);
			}, ref additionalInfo);
		});
		return fileSubmittedSuccessfully;
	}

	internal static RecordsRepositoryProperty[] RecordsRepositoryPropertiesFromListItem(SPListItem item, string holdItemUrl, string holdComments, string holdIdString, string holdSearchQuery, string searchContextUrl)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		List<RecordsRepositoryProperty> propertiesForSubmission = SPOfficialFileHost.GetPropertiesForSubmission(item, (SPOfficialFileAction)0, true, (bool?)false);
		RecordsRepositoryProperty val = new RecordsRepositoryProperty();
		val.Name = SubmitFileHoldUrlPropertyName;
		val.Value = holdItemUrl;
		val.Type = OfficialFileCore.CustomContentType;
		val.Other = string.Empty;
		propertiesForSubmission.Add(val);
		val = new RecordsRepositoryProperty();
		val.Name = SubmitFileHoldCommentPropertyName;
		val.Value = holdComments;
		val.Type = OfficialFileCore.CustomContentType;
		val.Other = string.Empty;
		propertiesForSubmission.Add(val);
		val = new RecordsRepositoryProperty();
		val.Name = SubmitFileHoldIdPropertyName;
		val.Value = holdIdString;
		val.Type = OfficialFileCore.CustomContentType;
		val.Other = string.Empty;
		propertiesForSubmission.Add(val);
		val = new RecordsRepositoryProperty();
		val.Name = SubmitFileHoldSearchQuery;
		val.Value = holdSearchQuery;
		val.Type = OfficialFileCore.CustomContentType;
		val.Other = string.Empty;
		propertiesForSubmission.Add(val);
		val = new RecordsRepositoryProperty();
		val.Name = SubmitFileHoldSearchContextUrl;
		val.Value = searchContextUrl;
		val.Type = OfficialFileCore.CustomContentType;
		val.Other = string.Empty;
		propertiesForSubmission.Add(val);
		return propertiesForSubmission.ToArray();
	}

	public static Dictionary<string, SPList> GetAllHoldsLists(SPSite site)
	{
		HoldsListCache holdsListCache = null;
		holdsListCache = new HoldsListCache(site);
		return holdsListCache.HoldsLists;
	}

	internal static void AddSearchQueryToHold(SPListItem hold, string strSearchQueryToAdd, string strContextUrl, DateTime time)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		if (strSearchQueryToAdd == null)
		{
			throw new ArgumentNullException("strSearchQueryToAdd");
		}
		bool flag = true;
		string text = (string)((SPItem)hold)[HoldsListColumn_HoldSearchQueries];
		SearchQueries searchQueries = new SearchQueries();
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				searchQueries.DeserializeSearchQueries(text);
				foreach (SearchInfo query in searchQueries.QueryList)
				{
					if (string.Compare(query.Query, strSearchQueryToAdd, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(query.ContextUrl, strContextUrl, StringComparison.OrdinalIgnoreCase) == 0)
					{
						ULS.SendTraceTag(1650669410u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Search with Query = '{0}' has been already performed hence not updating the SearchQueries", strSearchQueryToAdd);
						flag = false;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1650669411u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to deserialize the search queries. Input param strSearchQueries = {0}. Exception : {1} StackTrace: {2}", text, ex.Message, ex.StackTrace);
			}
		}
		if (flag)
		{
			SearchInfo searchInfo = new SearchInfo();
			searchInfo.Query = strSearchQueryToAdd;
			searchInfo.ContextUrl = strContextUrl;
			searchInfo.DatePerfomed = ReportBase.StrPrettyPrint(time);
			searchQueries.QueryList.Add(searchInfo);
			((SPItem)hold)[HoldsListColumn_HoldSearchQueries] = searchQueries.SerializeSearchQueries();
			((SPItem)hold).Update();
			ULS.SendTraceTag(1650669412u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "New search query : {0} added to hold {1} successfully.", strSearchQueryToAdd, hold.Url);
		}
	}

	public static List<SPList> GetApplicableHoldsLists(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		List<SPList> list = null;
		using (HoldsListCache holdsListCache = GetApplicableHoldsListsInternal(web))
		{
			if (holdsListCache != null)
			{
				list = new List<SPList>();
				Dictionary<string, SPList>.Enumerator enumerator = holdsListCache.HoldsLists.GetEnumerator();
				while (enumerator.MoveNext())
				{
					list.Add(enumerator.Current.Value);
					ULS.SendTraceTag(1647930993u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "GetApplicableHoldsLists : Following holds list obtained : {0}", enumerator.Current.Value);
				}
			}
		}
		return list;
	}

	[Obsolete("Use GetHolds to get a list of all hold items")]
	public static SPFieldMultiChoiceValue GetAllHoldsForItem(SPListItem item)
	{
		return GetAllHoldsForItemInternal(item);
	}

	private static SPFieldMultiChoiceValue GetAllHoldsForItemInternal(SPListItem item)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.Properties == null)
		{
			throw new ArgumentException("item");
		}
		return new SPFieldMultiChoiceValue((string)item.Properties[HoldsPropertyInternalName]);
	}

	public static List<SPListItem> GetHolds(SPListItem item)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)item, "item");
		List<SPListItem> list = null;
		if (IsItemOnHold(item))
		{
			using HoldsListCache holdsListCache = GetApplicableHoldsListsInternal(item.Web);
			if (holdsListCache != null)
			{
				SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue(IsHoldEnabled(item.ParentList) ? ((string)item.Properties[HoldsPropertyInternalName]) : "");
				if (val.Count != 0)
				{
					list = new List<SPListItem>();
					for (int i = 0; i < val.Count; i++)
					{
						SPListItem holdFromUrlUsingHoldsListCache = GetHoldFromUrlUsingHoldsListCache(val[i], holdsListCache);
						list.Add(holdFromUrlUsingHoldsListCache);
					}
				}
			}
		}
		return list;
	}

	internal static HoldsListCache GetApplicableHoldsListsInternal(SPWeb web)
	{
		HoldsListCache holdsLists = null;
		SPUser currentUser = web.CurrentUser;
		try
		{
			CommonUtilities.RunElevatedIfNecessary(web.Site, web, (Action<bool>)delegate(bool elevated)
			{
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a8: Expected O, but got Unknown
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Expected O, but got Unknown
				SPSite siteElev = web.Site;
				SPWeb webElev = web;
				if (elevated)
				{
					siteElev = new SPSite(web.Site.ID, web.Site.Zone, SPUserToken.SystemAccount);
					siteElev.AllowUnsafeUpdates = true;
					webElev = siteElev.OpenWeb(web.ID);
				}
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(webElev, (CodeToRun)delegate
				{
					holdsLists = new HoldsListCache(siteElev, webElev, elevated, currentUser);
				});
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1647930994u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetApplicableHoldsListsInternal : Encountered following exception while attempting to obtain the holds lists {0}. Stack Trace : {1}", ex.Message, ex.StackTrace);
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionNoPermissionsOnHoldsList));
		}
		return holdsLists;
	}

	internal static SPListItem GetHoldFromUrlUsingHoldsListCache(string holdUrl, HoldsListCache holdsLists)
	{
		SPList val = null;
		string key = holdUrl.Substring(0, holdUrl.LastIndexOf('/'));
		string value = holdUrl.Substring(holdUrl.LastIndexOf('/') + 1);
		val = holdsLists.HoldsLists[key];
		return val.GetItemById(Convert.ToInt32(value, NumberFormatInfo.InvariantInfo));
	}

	public static SPList GetHoldReportsList(SPWeb web)
	{
		return GetHoldReportsList(web, fThrowIfNotFound: true);
	}

	internal static SPList GetHoldReportsList(SPWeb web, bool fThrowIfNotFound)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return Utility.UniqueListManager.GetList("HoldReportsListID", web, fThrowIfNotFound, PolicyResourceManager.Ids.IDS_Null);
	}

	[Obsolete("Use SetHold(item, hold, comments)")]
	public static void SetHold(int holdID, SPListItem item, string comments)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SetHold(item, GetHold(item.Web, holdID), comments);
	}

	[Obsolete("Use SetHold(items, hold, comments)")]
	public static bool SetHold(int holdID, SPListItemCollection items, string comments)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		bool result = true;
		if (((SPBaseCollection)items).Count > 0)
		{
			result = SetHold(items, GetHold(items[0].Web, holdID), comments);
		}
		return result;
	}

	public static void SetHold(SPListItem item, SPListItem hold, string comments)
	{
		MonitoredScopeWrapper.RunWithMonitoredScope("Hold.SetHold", 20, delegate
		{
			SetHoldInternal(item, hold, comments, validate: true);
		});
	}

	private static void SetHoldsParameterValidation(SPListItem item, SPListItem hold)
	{
		SPWeb web = hold.Web;
		SPWeb web2 = item.Web;
		string value = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "/");
		string text = SPUrlUtility.CombineUrl(web2.ServerRelativeUrl, "/");
		if (!text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.InvalidHold));
		}
		SPList holdsList = GetHoldsList(web);
		if (hold.ParentList.ID != holdsList.ID)
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.InvalidHold));
		}
	}

	internal static void SetHoldInternal(SPListItem item, SPListItem hold, string comments, bool validate)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Invalid comparison between Unknown and I4
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected I4, but got Unknown
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected O, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Invalid comparison between Unknown and I4
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)hold, "hold");
		if (validate)
		{
			SetHoldsParameterValidation(item, hold);
		}
		SPList list = item.ParentList;
		SPWeb val = list.ParentWeb;
		SPSite site = val.Site;
		SPResourcePath itemUrl = SPUrlUtility.CombineUrl(val.ServerRelativePath, item.Path);
		string strHoldID = GetHoldSpecificUrl(site, hold);
		ULS.SendTraceTag(842020967u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Seting hold ({0}) on list item ({1}), comments: {2}", strHoldID, SPResourcePath.GetDecodedUrlOrDefault(itemUrl), string.IsNullOrEmpty(comments) ? "(empty)" : comments);
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder))
		{
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionNoHoldOnFolder));
		}
		if ((int)item.FileSystemObjectType == 0 && item.File != null && (int)item.File.LockType != 2)
		{
			throw new InvalidOperationException();
		}
		((SPSecurableObject)item).CheckPermissions((SPBasePermissions)4);
		IHoldsHandler customHoldHandler = GetCustomHoldHandler(site.WebApplication);
		HoldHandlerResult holdHandlerResult = HoldHandlerResult.SuccessContintueProcessing;
		if (customHoldHandler != null)
		{
			try
			{
				holdHandlerResult = customHoldHandler.OnSetHold(item, hold);
				ULS.SendTraceTag(2020569201u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Custom Hold Processor returned : {0}", new object[1] { holdHandlerResult.ToString() }));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947482724u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Custom Hold Processor has thrown following exception : {0}", new object[1] { ex.Message }));
				throw;
			}
			if (holdHandlerResult == HoldHandlerResult.Cancel)
			{
				return;
			}
		}
		if (((SPItem)hold)[HoldsListColumn_HoldStatusInternal] != null)
		{
			ULS.SendTraceTag(842020970u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Item ({0}) passed to SetHold but hold is not active.", SPResourcePath.GetDecodedUrlOrDefault(itemUrl));
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionHoldPendingRelease));
		}
		bool flag = false;
		try
		{
			ElevatedSiteAndWebProcessor val2 = null;
			ElevatedSiteAndWebProcessor val3 = null;
			bool flag2 = false;
			bool flag3 = item.File != null;
			SPCheckOutType currentCheckOutType = (SPCheckOutType)2;
			if (flag3)
			{
				currentCheckOutType = item.File.CheckOutType;
			}
			if (flag3 && (int)currentCheckOutType != 2 && !Utility.IsFileCheckedOutByUser(item.File, 1073741823))
			{
				ULS.SendTraceTag(842020971u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Item ({0}) is checked out ({1}), checking in.", SPResourcePath.GetDecodedUrlOrDefault(itemUrl), (int)item.File.CheckOutType);
				item.File.CheckIn(Utility.GetResourceString(PolicyResourceManager.Ids.HoldForcedCheckIn));
				if ((int)item.FileSystemObjectType == 0 && item.File != null && (int)item.File.LockType != 2)
				{
					throw new InvalidOperationException();
				}
				currentCheckOutType = (SPCheckOutType)2;
				flag2 = true;
			}
			bool fHoldEnabledList = IsHoldEnabled(list);
			bool fHasItemsOnHold = fHoldEnabledList && HasItemsOnHold(list);
			if (!fHoldEnabledList || !fHasItemsOnHold)
			{
				SPWeb obj = val;
				if (val2 == null)
				{
					val2 = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
					{
						SPList val4 = webElev.Lists[list.ID];
						bool fUpdateReqd = false;
						if (!fHoldEnabledList)
						{
							ULS.SendTraceTag(842020968u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "ParentList ({0}) currently not flagged as having items on hold, Flagging as having items on hold (due to item: {1})", val4.ID.ToString("B", CultureInfo.InvariantCulture), SPResourcePath.GetDecodedUrlOrDefault(itemUrl));
							if (!ProvisionList(val4, ref fUpdateReqd))
							{
								throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionHoldNotEnabledForList));
							}
						}
						if (!fHasItemsOnHold)
						{
							SPFolder rootFolder = val4.RootFolder;
							rootFolder.Properties["HasItemsOnHold"] = bool.TrueString;
							rootFolder.Update();
							val4.AllowDeletion = false;
							fUpdateReqd = true;
						}
						if (fUpdateReqd)
						{
							val4.Update();
						}
					};
				}
				CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val2);
				val = site.OpenWeb(val.ID);
				flag = true;
				flag2 = true;
			}
			if (flag2)
			{
				item = val.GetListItem(itemUrl);
				list = item.ParentList;
			}
			SPFieldMultiChoiceValue allHoldsForItemInternal = GetAllHoldsForItemInternal(item);
			if (IsItemOnHold(allHoldsForItemInternal, strHoldID))
			{
				ULS.SendTraceTag(842020969u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Item ({0}) already on hold.", SPResourcePath.GetDecodedUrlOrDefault(itemUrl));
				throw new AlreadyOnHoldException();
			}
			if (HoldHandlerResult.SuccessContintueProcessing == holdHandlerResult)
			{
				SPSite site2 = val.Site;
				SPWeb obj2 = val;
				if (val3 == null)
				{
					val3 = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
					{
						//IL_0033: Unknown result type (might be due to invalid IL or missing references)
						SPListItem itemElev = item;
						if (isNewUserToken)
						{
							itemElev = CommonUtilities.GetListItemFromWeb(webElev, item.Path);
						}
						AddtoHoldsAsSystem(itemElev, strHoldID, currentCheckOutType);
					};
				}
				CommonUtilities.RunWithElevatedSiteAndWebEx(site2, obj2, true, false, val3);
			}
			ULS.SendTraceTag(4035484u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully set hold {0} on item {1}.", hold.Title, item.Url);
			Utility.WriteItemCustomAuditEvent(list, SPResourcePath.GetDecodedUrlOrDefault(itemUrl), PolicyResourceManager.Ids.AuditEvent_ItemHoldSet, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>", new object[3] { strHoldID, hold.Title, comments }));
		}
		finally
		{
			if (val != null && flag)
			{
				val.Close();
			}
		}
	}

	private static void AddtoHoldsAsSystem(SPListItem itemElev, string holdUrl, SPCheckOutType currentCheckOutType)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		bool flag = false;
		SPList parentList = itemElev.ParentList;
		SPWeb web = itemElev.Web;
		SPSite site = web.Site;
		SPResourcePath path = itemElev.Path;
		string text = "(empty)";
		bool flag2 = false;
		bool flag3 = itemElev.File != null;
		if (flag3 && !string.IsNullOrEmpty(itemElev.File.Name))
		{
			text = itemElev.File.Name;
		}
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			if (flag3 && (int)currentCheckOutType != 2)
			{
				itemElev.File.UndoCheckOut();
				ULS.SendTraceTag(963851629u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Undo Checkout for Item (File) Name: {0}: URL : {1}", text, SPResourcePath.GetDecodedUrlOrDefault(path));
				flag = true;
				itemElev = CommonUtilities.GetListItemFromWeb(web, path);
			}
			SPFieldMultiChoiceValue allHoldsForItemInternal = GetAllHoldsForItemInternal(itemElev);
			allHoldsForItemInternal.Add(holdUrl);
			itemElev.Properties[HoldsPropertyInternalName] = ((object)allHoldsForItemInternal).ToString();
			ULS.SendTraceTag(963851630u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Item's (URL : {0}) hold property updated. New value : {1}", SPResourcePath.GetDecodedUrlOrDefault(path), ((object)allHoldsForItemInternal).ToString());
			bool flag4 = IsItemOnHold(itemElev);
			if (!flag4)
			{
				ULS.SendTraceTag(963851631u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Adding item to hold");
				Records.SetHoldStatus(itemElev, value: true);
				Records.BlockItemForDeletionAsSystem(itemElev, HoldsLockName, blockItem: true, updateNow: false);
				ULS.SendTraceTag(963851632u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Delete lock : {0} added to item URL : {1}", HoldsLockName, SPResourcePath.GetDecodedUrlOrDefault(path));
				if (parentList.Fields.ContainsField(Expiration.ExpirationDateSavedFieldInternalName) && ((SPItem)itemElev)[Expiration.ExpirationDateFieldInternalName] != null && (!parentList.Fields.ContainsField(Policy.ExemptFieldInternalName) || !Policy.IsItemExempt(itemElev)))
				{
					((SPItem)itemElev)[Expiration.ExpirationDateSavedFieldInternalName] = ((SPItem)itemElev)[Expiration.ExpirationDateFieldInternalName];
					((SPItem)itemElev)[Expiration.ExpirationDateFieldInternalName] = null;
					ULS.SendTraceTag(963851633u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Expiration date moved to field {0} from {1}", Expiration.ExpirationDateSavedFieldInternalName.ToString(), Expiration.ExpirationDateFieldInternalName.ToString());
				}
			}
			if (!flag4 && GetLockHoldItemsProperty(site))
			{
				if (!Records.GetBoolIprProperty(parentList, "ecm_ListReadyForLocking"))
				{
					Records.ConfigureListForLockingAsSystem(parentList);
					if (itemElev.File == null || itemElev.File.ParentFolder == itemElev.ParentList.RootFolder)
					{
						itemElev.SystemUpdate();
						itemElev = CommonUtilities.GetListItemFromWeb(web, path);
					}
				}
				Records.LockItemAsSystem(itemElev, web, HoldsLockName);
				ULS.SendTraceTag(963851634u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Edit lock : {0} added to item URL : {1}", HoldsLockName, SPResourcePath.GetDecodedUrlOrDefault(path));
				flag2 = true;
			}
			else
			{
				itemElev.SystemUpdate();
			}
			if (!flag2 && flag && flag3)
			{
				itemElev.File.CheckOut();
				ULS.SendTraceTag(963851635u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Checkout Item (File) Name: {0}: URL : {1}", text, SPResourcePath.GetDecodedUrlOrDefault(path));
			}
		}
	}

	private static void RemoveFromHoldsAsSystem(SPListItem itemElev, SPFieldMultiChoiceValue holdsNewValue)
	{
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Invalid comparison between Unknown and I4
		bool flag = false;
		bool flag2 = true;
		SPWeb web = itemElev.Web;
		SPList parentList = itemElev.ParentList;
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			if (itemElev.File != null && Utility.IsFileCheckedOutByUser(itemElev.File, 1073741823) && Utility.HasCheckedInVersion(itemElev.File))
			{
				itemElev.File.UndoCheckOut();
				ULS.SendTraceTag(963851636u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Undo Checkout for Item (File) Name: {0}: URL : {1}", string.IsNullOrEmpty(itemElev.File.Name) ? "(empty)" : itemElev.File.Name, itemElev.Url);
				flag = true;
				itemElev = CommonUtilities.GetListItemFromWeb(web, itemElev.Path);
			}
			if (holdsNewValue.Count == 0)
			{
				ULS.SendTraceTag(963851637u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Number of holds on item = 0. Proceeding to clear locks");
				Records.SetHoldStatus(itemElev, value: false);
				Records.BlockItemForDeletionAsSystem(itemElev, HoldsLockName, blockItem: false, updateNow: false);
				ULS.SendTraceTag(963851638u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Delete lock : {0} removed from item URL : {1}", HoldsLockName, itemElev.Url);
				itemElev.Properties[HoldsPropertyInternalName] = null;
				ULS.SendTraceTag(963851639u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Item holds updated. Item not on any hold.");
				if (parentList.Fields.ContainsField(Expiration.ExpirationDateSavedFieldInternalName) && ((SPItem)itemElev)[Expiration.ExpirationDateSavedFieldInternalName] != null && (!parentList.Fields.ContainsField(Policy.ExemptFieldInternalName) || !Policy.IsItemExempt(itemElev)))
				{
					((SPItem)itemElev)[Expiration.ExpirationDateFieldInternalName] = ((SPItem)itemElev)[Expiration.ExpirationDateSavedFieldInternalName];
					((SPItem)itemElev)[Expiration.ExpirationDateSavedFieldInternalName] = null;
					ULS.SendTraceTag(963851640u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Expiration date moved to field {0} from {1}", Expiration.ExpirationDateFieldInternalName.ToString(), Expiration.ExpirationDateSavedFieldInternalName.ToString());
				}
				itemElev.SystemUpdate();
				if (Records.IsLocked(itemElev))
				{
					flag2 = Records.UnlockItemAsSystem(itemElev, web, HoldsLockName, isCheckedOutToSystem: false);
					ULS.SendTraceTag(963851641u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Edit lock : {0} removed from item URL : {1}. Item still locked = {2}", HoldsLockName, itemElev.Url, flag2.ToString());
					itemElev = CommonUtilities.GetListItemFromWeb(web, itemElev.Path);
				}
			}
			else
			{
				itemElev.Properties[HoldsPropertyInternalName] = ((object)holdsNewValue).ToString();
				itemElev.SystemUpdate();
				ULS.SendTraceTag(963851642u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Item holds updated. Item still on hold.");
			}
			if (flag && flag2 && itemElev.File != null && (int)itemElev.File.CheckOutType == 2)
			{
				itemElev.File.CheckOut();
				ULS.SendTraceTag(963851824u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Checkout Item (File) Name: {0}: URL : {1}", string.IsNullOrEmpty(itemElev.File.Name) ? "(empty)" : itemElev.File.Name, itemElev.Url);
			}
		}
	}

	public static bool SetHold(SPListItemCollection items, SPListItem hold, string comments)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		bool bSuccess = true;
		if (((SPBaseCollection)items).Count > 0)
		{
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessItems(items, delegate(SPListItem item)
			{
				SetHold(item, hold, comments);
			}, delegate
			{
				bSuccess = false;
				return false;
			});
		}
		return bSuccess;
	}

	[Obsolete("Use RemoveHold(item, hold, comments)")]
	public static void RemoveHold(int holdID, SPListItem item, string comments)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		RemoveHold(item, GetHold(item.Web, holdID), comments);
	}

	[Obsolete("Use RemoveHold(items, hold, comments")]
	public static bool RemoveHold(int holdID, SPListItemCollection items, string comments)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		bool result = true;
		if (((SPBaseCollection)items).Count > 0)
		{
			result = RemoveHold(items, GetHold(items[0].Web, holdID), comments);
		}
		return result;
	}

	public static void RemoveHold(SPListItem item, SPListItem hold, string comments)
	{
		MonitoredScopeWrapper.RunWithMonitoredScope("Hold.RemoveHold", 20, delegate
		{
			RemoveHoldImpl(item, hold, comments);
		});
	}

	private static void RemoveHoldImpl(SPListItem item, SPListItem hold, string comments)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		SPList parentList = item.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		SPSite site = parentWeb.Site;
		string text = SPUrlUtility.CombineUrl(parentWeb.ServerRelativeUrl, item.Path.DecodedUrl);
		string holdSpecificUrl = GetHoldSpecificUrl(site, hold);
		ULS.SendTraceTag(858942329u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Removing hold ({0}) on list item ({1}), comments: {2}", holdSpecificUrl, text, string.IsNullOrEmpty(comments) ? "(empty)" : comments);
		((SPSecurableObject)item).CheckPermissions((SPBasePermissions)4);
		((SPSecurableObject)hold.ParentList).CheckPermissions((SPBasePermissions)2048);
		SPFieldMultiChoiceValue val = null;
		if (item.Properties[HoldsPropertyInternalName] != null)
		{
			val = new SPFieldMultiChoiceValue((string)item.Properties[HoldsPropertyInternalName]);
			SPFieldMultiChoiceValue val2 = new SPFieldMultiChoiceValue();
			bool flag = false;
			for (int i = 0; i < val.Count; i++)
			{
				if (val[i] != holdSpecificUrl)
				{
					val2.Add(val[i]);
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemNotOnHold));
			}
			List<SPListItem> list = new List<SPListItem>();
			list.Add(hold);
			RemoveHoldProcessHeldItem(item, val2, list, bThrow: true);
			ULS.SendTraceTag(4035485u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully removed hold {0} from item {1}.", hold.Title, item.Url);
			Utility.WriteAuditEvent(item.Audit, PolicyResourceManager.Ids.AuditEvent_ItemHoldRemove, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>", new object[3]
			{
				holdSpecificUrl,
				((SPItem)hold)["Title"],
				comments
			}));
			return;
		}
		throw new InvalidDataException();
	}

	internal static bool RemoveHoldProcessHeldItem(SPListItem item, SPFieldMultiChoiceValue holdsNewValue, List<SPListItem> holds, bool bThrow)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		IHoldsHandler customHoldHandler = GetCustomHoldHandler(item.Web.Site.WebApplication);
		HoldHandlerResult holdHandlerResult = HoldHandlerResult.SuccessContintueProcessing;
		if (customHoldHandler != null)
		{
			try
			{
				holdHandlerResult = customHoldHandler.OnRemoveHold(item, holds);
				ULS.SendTraceTag(947482725u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Custom Hold Processor returned : {0}", new object[1] { holdHandlerResult.ToString() }));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947482726u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Custom Hold Processor has thrown following exception : {0}", new object[1] { ex.Message }));
				if (bThrow)
				{
					throw;
				}
				return false;
			}
			if (holdHandlerResult == HoldHandlerResult.Cancel)
			{
				return false;
			}
		}
		try
		{
			SPSite site = item.Web.Site;
			SPWeb web = item.Web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					//IL_004d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0053: Invalid comparison between Unknown and I4
					bool flag = isNewUserToken;
					if (flag && !Utility.HasCheckedInVersion(item.File))
					{
						flag = false;
						ULS.SendTraceTag(1966742u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "RemoveHoldProcessHeldItem: Item has no checked-in version.  Proceding with non-elevated instance.");
					}
					if (flag && item.File != null && (int)item.File.CheckOutType != 2 && !Utility.IsFileCheckedOutByUser(item.File, 1073741823))
					{
						SPUser currentUser = item.Web.CurrentUser;
						SPUser fileCheckedOutByUser = Utility.GetFileCheckedOutByUser(item.File);
						if (string.Equals(((SPPrincipal)currentUser).LoginName, ((SPPrincipal)fileCheckedOutByUser).LoginName, StringComparison.Ordinal))
						{
							flag = false;
							ULS.SendTraceTag(3446942u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "RemoveHoldProcessHeldItem: Current user has the item checked out.  Proceding with non-elevated instance.");
						}
					}
					SPListItem itemElev = item;
					if (flag)
					{
						itemElev = CommonUtilities.GetListItemFromWeb(webElev, item.Path);
					}
					RemoveFromHoldsAsSystem(itemElev, holdsNewValue);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, val);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(947482727u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error while removing item from hold.Exception : {0}", new object[1] { ex2.Message }));
			if (bThrow)
			{
				throw;
			}
			return false;
		}
		return true;
	}

	internal static void WriteHoldAuditLog(SPListItem item, SPListItem hold, string comments)
	{
		string text = null;
		string text2 = null;
		if (hold != null)
		{
			text = ((SPItem)hold).ID.ToString(CultureInfo.InvariantCulture);
			text2 = ((SPItem)hold)["Title"].ToString();
		}
		Utility.WriteAuditEvent(item.Audit, PolicyResourceManager.Ids.AuditEvent_ItemHoldRemove, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>", new object[3] { text, text2, comments }));
	}

	internal static void WriteHoldAuditLog(SPListItem item, string holdUrl)
	{
		Utility.WriteAuditEvent(item.Audit, PolicyResourceManager.Ids.AuditEvent_ItemHoldRemove, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>", new object[3]
		{
			holdUrl,
			string.Empty,
			string.Empty
		}));
	}

	public static bool RemoveHold(SPListItemCollection items, SPListItem hold, string comments)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		bool bSuccess = true;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessItems(items, delegate(SPListItem item)
		{
			RemoveHold(item, hold, comments);
		}, delegate
		{
			bSuccess = false;
			return false;
		});
		return bSuccess;
	}

	internal static string GetHoldSpecificUrl(SPSite currentSite, SPListItem item)
	{
		string text = "[local]/";
		if (item.Web.Site.ID != currentSite.ID)
		{
			text = "[external]/";
		}
		string text2 = SPResourcePath.GetDecodedUrlOrDefault(item.Path).Substring(0, SPResourcePath.GetDecodedUrlOrDefault(item.Path).LastIndexOf('/') + 1) + ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
		string text3 = item.Web.Site.ServerRelativeUrl.TrimEnd('/');
		string text4 = item.Web.ServerRelativeUrl.Substring(text3.Length);
		if (string.IsNullOrEmpty(text4))
		{
			return SPUrlUtility.CombineUrl(text, text2);
		}
		return SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(text, text4), text2);
	}

	private static string GetHoldSpecificUrl(SPSite currentSite, SPList item)
	{
		string text = "[local]/";
		if (item.ParentWeb.Site.ID != currentSite.ID)
		{
			text = "[external]/";
		}
		string text2 = item.ParentWeb.Site.ServerRelativeUrl.TrimEnd('/');
		string text3 = item.ParentWeb.ServerRelativeUrl.Substring(text2.Length);
		if (string.IsNullOrEmpty(text3))
		{
			return SPUrlUtility.CombineUrl(text, SPResourcePath.GetDecodedUrlOrDefault(item.RootFolder.Path));
		}
		return SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(text, text3), SPResourcePath.GetDecodedUrlOrDefault(item.RootFolder.Path));
	}

	internal static string GetWebUrlFromRelativeHoldUrl(string relativeHoldUrl)
	{
		if (string.IsNullOrEmpty(relativeHoldUrl))
		{
			throw new ArgumentNullException("relativeHoldUrl");
		}
		int num = relativeHoldUrl.LastIndexOf("/", StringComparison.Ordinal);
		if (num < 1)
		{
			throw new ArgumentNullException("relativeHoldUrl");
		}
		return relativeHoldUrl.Substring(0, 1 + relativeHoldUrl.LastIndexOf('/', num - 1));
	}

	private static string ParseUrlAndGetHoldType(string holdItemUrl, out bool bIsLocalHold)
	{
		bIsLocalHold = true;
		string text;
		if (holdItemUrl.StartsWith("[local]/", StringComparison.Ordinal))
		{
			text = holdItemUrl.Substring("[local]/".Length);
		}
		else
		{
			if (!holdItemUrl.StartsWith("[external]/", StringComparison.Ordinal))
			{
				throw new ArgumentException("holdItemUrl");
			}
			text = holdItemUrl.Substring("[external]/".Length);
			bIsLocalHold = false;
		}
		if (!text.StartsWith("/", StringComparison.Ordinal))
		{
			text = '/' + text;
		}
		return text;
	}

	[Obsolete("Holds are released asynchronously via a timer job. Use ReleaseHold to mark a hold as pending release.")]
	public static void RemoveHold(int holdID, SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!IsHoldUsed(web))
		{
			return;
		}
		SPListItem hold = GetHold(web, holdID);
		ContentIterator ci = new ContentIterator();
		ci.ProcessLists(web.Lists, delegate(SPList list)
		{
			if (IsHoldEnabled(list))
			{
				ci.ProcessListItems(list, HeldItemsQueryIndexedForList, fRecursive: true, delegate(SPListItemCollection items)
				{
					RemoveHold(items, hold, null);
				}, (SPListItemCollection items, Exception e) => false);
			}
		}, (SPList list, Exception e) => false);
		((SPItem)hold)[HoldsListColumn_HoldStatusInternal] = Utility.GetWebLangResourceString(web, PolicyResourceManager.Ids.HoldReadyForDelete);
		hold.SystemUpdate();
		hold = GetHold(web, holdID);
		((SPItem)hold).Delete();
	}

	public static void ReleaseHold(int holdID, SPWeb web, string comments)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ReleaseHold(GetHold(web, holdID), comments);
	}

	public static void ReleaseHold(SPListItem hold, string comments)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		if (string.IsNullOrEmpty(comments))
		{
			comments = string.Empty;
		}
		SPList parentList = hold.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		string itemUrl = SPUrlUtility.CombineUrl(parentWeb.ServerRelativeUrl, hold.Path.DecodedUrl);
		string title = hold.Title;
		string text = ((SPItem)hold).ID.ToString(CultureInfo.InvariantCulture);
		ULS.SendTraceTag(859205683u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Releasing hold ({0}) on web ({1}), comments: {2}", text, parentWeb.Path, string.IsNullOrEmpty(comments) ? "(empty)" : comments);
		((SPSecurableObject)hold).CheckPermissions((SPBasePermissions)2048);
		((SPItem)hold)[HoldsListColumn_HoldStatusInternal] = Utility.GetWebLangResourceString(parentWeb, PolicyResourceManager.Ids.HoldIsPendingRelease);
		hold.SystemUpdate();
		Utility.WriteItemCustomAuditEvent(parentList, itemUrl, PolicyResourceManager.Ids.AuditEvent_HoldRelease, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data HoldId='{0}'><HoldName>{1}</HoldName><UserComments>{2}</UserComments></data>", new object[3] { text, title, comments }));
	}

	public static bool IsItemOnHold(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return Records.IsOnHold(item);
	}

	public static bool IsItemOnHold(SPListItem item, int holdID)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.Properties == null)
		{
			throw new ArgumentException("item");
		}
		string strHoldID = holdID.ToString(CultureInfo.InvariantCulture);
		SPFieldMultiChoiceValue holdsValue = new SPFieldMultiChoiceValue((string)item.Properties[HoldsPropertyInternalName]);
		return IsItemOnHold(holdsValue, strHoldID);
	}

	private static bool IsItemOnHold(SPFieldMultiChoiceValue holdsValue, string strHoldID)
	{
		if (holdsValue != null && !string.IsNullOrEmpty(strHoldID))
		{
			for (int i = 0; i < holdsValue.Count; i++)
			{
				if (holdsValue[i] == strHoldID)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static string GetHoldReportName(SPSite itemSite, SPListItem hold)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		return ReportBase.GetReportFileName(ReportBase.TrimReportName(ReportNameGenerator(itemSite, hold, 0)), ".xlsx");
	}

	public static SPListItemCollection GetHoldReports(SPListItem hold)
	{
		CommonUtilities.ConfirmNotNull((object)hold, "hold");
		return GetHoldReports(hold, bOnlyOneReport: false);
	}

	public static string GetHoldReportName(SPListItem hold)
	{
		CommonUtilities.ConfirmNotNull((object)hold, "hold");
		string result = string.Empty;
		SPListItemCollection holdReports = GetHoldReports(hold, bOnlyOneReport: true);
		if (((SPBaseCollection)holdReports).Count > 0 && holdReports[0].File != null)
		{
			result = holdReports[0].File.Name;
		}
		return result;
	}

	private static SPListItemCollection GetHoldReports(SPListItem hold, bool bOnlyOneReport)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		SPList holdReportsList = GetHoldReportsList(hold.Web);
		string text = SPUrlUtility.CombineUrl(hold.Web.ServerRelativeUrl, hold.Path.DecodedUrl);
		string text2 = string.Format(CultureInfo.InvariantCulture, "<Where><Eq><FieldRef Name='{0}'/><Value Type=\"Text\">{1}</Value></Eq></Where>", new object[2] { HoldsReportListColumn_HoldItemUrl, text });
		string text3 = "<OrderBy><FieldRef Name='Modified' /></OrderBy>";
		if (bOnlyOneReport)
		{
			text2 += text3;
			val.RowLimit = 1u;
		}
		val.Query = text2;
		return holdReportsList.GetItems(val);
	}

	internal static ExcelTemplateReport GetHoldReport(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return new ExcelTemplateReport(site, Path.Combine(ReportingFeatureReceiver.GetReportTemplatesDirectory(site.CompatibilityLevel), "hold.xlsx"), typeof(HoldReport).FullName, typeof(HoldReportGenerator).FullName);
	}

	internal static void ProcessAndReport(SPWeb web, ContentIterator ci, HoldReportsWriter reportsWriter, bool removeMissingHolds)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		if (ci == null)
		{
			ci = new ContentIterator();
		}
		if (web.Features[DlcFeatureIds.Holds] != null)
		{
			SPList val = null;
			try
			{
				val = GetHoldReportsList(web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718366580u, ULSCat.msoulscat_DLC_Holds, ULSTraceLevel.High, "Trying to get hold report list for web {0} failed with the following exception:{1}.", web.ServerRelativeUrl, ex.Message);
			}
			if (val != null && !((SPSecurableObject)val).HasUniqueRoleAssignments && val.RootFolder.Properties[HoldReportListUpgraded] == null)
			{
				((SPSecurableObject)val).BreakRoleInheritance(false);
				val.AnonymousPermMask64 = (SPBasePermissions)0;
				val.Update();
			}
		}
		int pmh = PerfmonManager.PerfmonGetInstance(web.Site.ID);
		ci.ProcessLists(web.Lists, delegate(SPList list)
		{
			bool flag = Records.IsInPlaceRecordsEnabled(list);
			bool flag2 = IsHoldEnabled(list);
			if (flag || flag2)
			{
				if (ContentIterator.EnsureFieldIndexed(list, FieldId.HoldRecordStatus) == false)
				{
					ULS.SendTraceTag(1668115250u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold record status could not be indexed for list {0} in web {1}.", list.Title, list.ParentWebUrl);
				}
				if (!list.AllowDeletion && IsDeletable(list))
				{
					AllowListDeletion(list, GetAllowListDeletion(list));
					ULS.SendTraceTag(1668115251u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List {0} has no holds or records that block deletion.", list.RootFolder.Path);
				}
			}
			if (flag2)
			{
				bool fFirstBatch = true;
				ci.ProcessListItems(list, HeldItemsQueryIndexedForList, fRecursive: true, delegate(SPListItemCollection items)
				{
					if (fFirstBatch && ((SPBaseCollection)items).Count == 0 && HasItemsOnHold(list))
					{
						SPFolder rootFolder = list.RootFolder;
						rootFolder.Properties["HasItemsOnHold"] = bool.FalseString;
						rootFolder.Update();
						AllowListDeletion(list, GetAllowListDeletion(list));
						ULS.SendTraceTag(1647930995u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List {0} has no holds.", list.RootFolder.Path);
					}
					ci.ProcessItems(items, delegate(SPListItem item)
					{
						if (IsItemOnHold(item))
						{
							SPFieldMultiChoiceValue allHoldsForItemInternal = GetAllHoldsForItemInternal(item);
							if (allHoldsForItemInternal.Count != 0)
							{
								ULS.SendTraceTag(1647930996u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Item {0} is on {1} holds.", item.Path, allHoldsForItemInternal.Count);
								reportsWriter.WriteReportsAndProcessMissingHolds(allHoldsForItemInternal, item, removeMissingHolds);
								ULS.PerfmonInstanceIncrement(pmh, PCID.DlcHoldsProcessed_Total, 1L);
							}
						}
					}, null);
				}, null);
			}
		}, (SPList list, Exception e) => false);
	}

	internal static StringCollection DeserializeHoldCache(string blob)
	{
		StringCollection stringCollection = new StringCollection();
		if (!string.IsNullOrEmpty(blob))
		{
			string[] array = blob.Split(';');
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (!string.IsNullOrEmpty(value))
				{
					stringCollection.Add(value);
				}
			}
		}
		return stringCollection;
	}

	internal static bool IsItemInHoldCache(string item, string cache)
	{
		if (!string.IsNullOrEmpty(cache))
		{
			string[] array = cache.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text == item)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static string AddItemToHoldCache(string newItem, string cache)
	{
		if (!IsItemInHoldCache(newItem, cache))
		{
			cache = cache + ";" + newItem;
		}
		return cache;
	}

	internal static string ReportNameGenerator(SPSite itemSite, SPListItem hold, int reportNo)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		if (hold.Web.Site.ID != itemSite.ID)
		{
			stringBuilder.Append(itemSite.RootWeb.Title);
			stringBuilder.Append("_");
		}
		stringBuilder.Append(hold.Title);
		return ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, stringBuilder.ToString(), DateTime.MinValue, reportNo);
	}

	internal static Hashtable GetHoldReportParameters(SPListItem hold)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		Hashtable hashtable = new Hashtable();
		SPFieldLookupValue val = new SPFieldLookupValue((string)((SPItem)hold)[HoldsListColumn_ManagedBy]);
		hashtable["HoldName"] = hold.Title;
		hashtable["HoldDesc"] = (string)((SPItem)hold)[HoldsListColumn_Description];
		hashtable["HoldManager"] = val.LookupValue;
		hashtable["HoldDiscoveryQueries"] = (string)((SPItem)hold)[HoldsListColumn_HoldSearchQueries];
		hashtable["RptDate"] = ReportBase.StrPrettyPrint(DateTime.UtcNow);
		return hashtable;
	}

	public static void ProcessAndReport(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		using HoldReportsWriter reportsWriter = new HoldReportsWriter(web.Site);
		ProcessAndReport(web, null, reportsWriter, removeMissingHolds: true);
	}

	[Obsolete("Please use ProcessAndReport(SPWeb)")]
	public static void ProcessAndReport(SPWeb web, int holdID)
	{
		throw new NotSupportedException();
	}

	public static bool IsHoldEnabled(SPWeb web)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		bool flag = false;
		flag = IsHoldUsed(web);
		if (!flag)
		{
			StringCollection scChildHolds = null;
			StringCollection scParentHolds = null;
			CommonUtilities.RunWithElevatedSiteAndWebEx(web.Site, web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
			{
				GetApplicableHoldsListUrls(webElev, out scChildHolds, out scParentHolds);
			});
			flag = scParentHolds.Count > 0;
		}
		return flag;
	}

	public static bool IsHoldEnabledForCurrentUser(SPWeb web)
	{
		HoldsListCache applicableHoldsListsInternal = GetApplicableHoldsListsInternal(web);
		return applicableHoldsListsInternal.HoldsLists.Count > 0;
	}

	internal static bool IsHoldUsed(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return ((StringDictionary)(object)web.Properties).ContainsKey("IsHoldEnabled");
	}

	public static bool IsHoldEnabled(SPList list)
	{
		return CommonUtilities.IsHoldEnabled(list);
	}

	internal static void ProtectSpecialList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentException();
		}
		SPFolder rootFolder = list.RootFolder;
		rootFolder.Properties["HoldExcluded"] = bool.TrueString;
		rootFolder.Properties["BlockDeletion"] = bool.TrueString;
		rootFolder.Update();
		list.AllowDeletion = false;
		list.Update();
		ULS.SendTraceTag(1647930997u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List {0} marked for hold exclusion and block deletion", list.RootFolder.Path);
	}

	public static bool IsHoldExclusion(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentException();
		}
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder.Properties.ContainsKey("HoldExcluded"))
		{
			return bool.Parse((string)rootFolder.Properties["HoldExcluded"]);
		}
		return false;
	}

	internal static bool HasItemsOnHold(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentException();
		}
		bool result = false;
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder.Properties.ContainsKey("HasItemsOnHold"))
		{
			result = bool.Parse((string)rootFolder.Properties["HasItemsOnHold"]);
		}
		return result;
	}

	internal static bool IsDeletable(SPList list)
	{
		return IsDeletable(list, null);
	}

	internal static bool IsDeletable(SPList list, SPFolder folder)
	{
		//IL_00a4: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		bool canDeleteList = true;
		if (list == null)
		{
			return false;
		}
		try
		{
			SPField fldHoldRecordStatus = CommonUtilities.TryGetField(list.Fields, FieldId.HoldRecordStatus);
			if (fldHoldRecordStatus != null)
			{
				Guid listId = list.ID;
				Guid folderId = ((folder != null) ? folder.UniqueId : Guid.Empty);
				CommonUtilities.RunWithElevatedSiteAndWebEx(list.ParentWeb.Site, list.ParentWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					SPList list2 = webElev.Lists[listId];
					SPFolder folder2 = ((folderId == Guid.Empty) ? null : webElev.GetFolder(folderId));
					canDeleteList = !Microsoft.Office.DocumentManagement.CommonUtility.CheckIfListContainsEx((fldHoldRecordStatus.Indexed && folder == null) ? IsDeletableQueryIndexedForList : IsDeletableQuery, list2, folder2, fRecursive: true, fDefaultOnThrottle: false, overrideThrottling: true);
				});
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(9057993u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Exception caught in Hold.IsDelete method. Exception: {0}", ex2);
			canDeleteList = false;
		}
		return canDeleteList;
	}

	internal static bool CheckForItemsOnHold(SPList list, SPFolder folder)
	{
		if (HasItemsOnHold(list))
		{
			SPField val = CommonUtilities.TryGetField(list.Fields, FieldId.HoldRecordStatus);
			if (val != null)
			{
				return Microsoft.Office.DocumentManagement.CommonUtility.CheckIfListContainsEx(val.Indexed ? HeldItemsQueryIndexedForList : HeldItemsQuery, list, folder, fRecursive: true, fDefaultOnThrottle: true);
			}
		}
		return false;
	}

	internal static bool CheckForActiveHolds(SPList holdsList)
	{
		string strQuery = ActiveHoldsQuery + ContentIterator.ItemEnumerationOrderByID;
		return Microsoft.Office.DocumentManagement.CommonUtility.CheckIfListContains(strQuery, holdsList, holdsList.RootFolder, fRecursive: false);
	}

	public static bool GetAllowListDeletion(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentException();
		}
		bool result = true;
		SPFolder rootFolder = list.RootFolder;
		if (rootFolder.Properties.ContainsKey("BlockDeletion"))
		{
			result = !bool.Parse((string)rootFolder.Properties["BlockDeletion"]);
		}
		return result;
	}

	public static void AllowListDeletion(SPList list, bool fAllow)
	{
		if (list == null)
		{
			throw new ArgumentException();
		}
		SPFolder rootFolder = list.RootFolder;
		rootFolder.Properties["BlockDeletion"] = (fAllow ? bool.FalseString : bool.TrueString);
		rootFolder.Update();
		bool flag = HasItemsOnHold(list);
		if (list.AllowDeletion != (!flag && fAllow))
		{
			list.AllowDeletion = !flag && fAllow;
			list.Update();
		}
	}

	internal static void BlockWebDeletion(SPWeb web, string strProvider)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(strProvider))
		{
			throw new ArgumentNullException("strProvider");
		}
		bool flag = false;
		SPFieldMultiChoiceValue val = null;
		string value = ((StringDictionary)(object)web.Properties)[BlockWebDeletionProperty];
		if (!string.IsNullOrEmpty(value))
		{
			val = new SPFieldMultiChoiceValue(BlockWebDeletionProperty);
			if (!CheckIfProviderExists(val, strProvider))
			{
				val.Add(strProvider);
				flag = true;
			}
		}
		else
		{
			val = new SPFieldMultiChoiceValue(strProvider);
			flag = true;
		}
		if (flag)
		{
			SPEventReceiverDefinitionCollection sperdcol = web.Site.EventReceivers;
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(sperdcol.Web, (CodeToRun)delegate
			{
				Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(sperdcol, "Web Deletion", typeof(HoldWebEventReceiver), (SPEventReceiverType)202, 1000);
			});
			((StringDictionary)(object)web.Properties)[BlockWebDeletionProperty] = ((object)val).ToString();
			web.Properties.Update();
		}
	}

	internal static bool UnblockWebDeletion(SPWeb web, string strProvider)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(strProvider))
		{
			throw new ArgumentNullException("strProvider");
		}
		bool result = false;
		SPFieldMultiChoiceValue val = null;
		string text = ((StringDictionary)(object)web.Properties)[BlockWebDeletionProperty];
		if (!string.IsNullOrEmpty(text))
		{
			val = new SPFieldMultiChoiceValue(text);
			if (RemoveProviderIfExists(val, strProvider, out var newProviders))
			{
				((StringDictionary)(object)web.Properties)[BlockWebDeletionProperty] = ((object)newProviders).ToString();
				web.Properties.Update();
				result = true;
			}
		}
		return result;
	}

	internal static bool CheckIfProviderExists(SPFieldMultiChoiceValue providers, string strProvider)
	{
		bool result = false;
		if (providers != null)
		{
			for (int i = 0; i < providers.Count; i++)
			{
				if (providers[i] == strProvider)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static bool RemoveProviderIfExists(SPFieldMultiChoiceValue currentProviders, string strProvider, out SPFieldMultiChoiceValue newProviders)
	{
		bool result = false;
		newProviders = null;
		if (currentProviders != null)
		{
			for (int i = 0; i < currentProviders.Count; i++)
			{
				if (currentProviders[i] == strProvider)
				{
					result = true;
				}
				else
				{
					newProviders.Add(currentProviders[i].ToString());
				}
			}
		}
		return result;
	}
}
