using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Reporting;

public sealed class FilePlanReport : IReportDataSource, IDisposable
{
	internal enum RowType
	{
		Invalid = -1,
		ListMetadata,
		ContentTypeSummaryRow,
		ContentTypeRetentionDetails,
		FolderRetentionDetails,
		FolderDetails
	}

	internal enum ListMetadataColumn
	{
		Type,
		Name,
		SiteName,
		Url,
		Description,
		ReportDate,
		CreatedBy,
		FolderCount,
		ItemCount,
		Versioning,
		ContentApproval,
		DraftVisibility,
		RetentionSource,
		RecordsKeeping,
		HasRecords,
		HasHolds,
		Count
	}

	internal enum ContentTypeSummaryColumn
	{
		Type,
		ContentType,
		PolicyName,
		PolicyDescription,
		Count
	}

	internal enum RetentionDetailsColumn
	{
		Type,
		Location,
		Schedule,
		Count
	}

	internal enum FolderDetailsColumn
	{
		Type,
		Folder,
		Path,
		Url,
		NumberOfItems,
		UniquePermissions,
		RetentionSchedule,
		RoutingRules,
		ContentTypes,
		Count
	}

	private enum State
	{
		FolderDetails,
		RetentionDetails,
		ListMetadata,
		ContentTypeSummary,
		Done
	}

	private struct ContentTypePolicyInfo
	{
		public Policy policy;

		public bool canFollowListExpiration;
	}

	private const string UniqueContentTypeOrder = "vti_contenttypeorder";

	private const string ItemChildCount = "ItemChildCount";

	private const string FolderChildCount = "FolderChildCount";

	private const string FolderSubFolderItemCount = "vti_foldersubfolderitemcount";

	private SPSite m_site;

	private SPWeb m_web;

	private SPList m_list;

	private string[] m_rgstrColData = new string[16];

	private int m_iFolder = -1;

	private SPFolderHierarchy m_folders;

	private State m_state;

	private int m_iCTSummary;

	private int m_iCTRetentionDetails;

	private List<KeyValuePair<string, ContentTypePolicyInfo>> m_lstCTPolicies;

	private int m_iFolderRetentionDetails;

	private List<KeyValuePair<string, string>> m_lstFolderPolicies = new List<KeyValuePair<string, string>>();

	private int m_cFoldersList;

	private int m_cItemsList;

	private List<int> m_uniqueScopeItemIds;

	private bool? m_fRoutingEnabledWeb;

	private Dictionary<string, ICollection<EcmDocumentRouterRule>> m_routingRules;

	private ListPolicySettings m_lbretention;

	private bool m_fListPolicyFromFolder;

	private RecordRestrictions m_DeclareRecordRestrictions;

	private RecordDeclarationPermissions m_DeclareRecordPermissions;

	private RecordDeclarationPermissions m_UndeclareRecordPermissions;

	private bool m_fListAllowManualRecordDeclaration;

	private bool m_fInPlaceRecordsEnabled;

	private static readonly string FolderViewFields = ContentIterator.FolderCoreViewFields + "<FieldRef Name=\"ItemChildCount\"/><FieldRef Name=\"FolderChildCount\"/>";

	bool IReportDataSource.HasMoreData => m_state != State.Done;

	private FilePlanReport()
	{
	}

	public static ReportBase Create(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		return new ExcelTemplateReport(list.ParentWeb.Site, Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_OOBReportFilePlanName, list.Title), Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_OOBReportFilePlanDescription), GetTemplateFileName(list.ParentWeb.Site.CompatibilityLevel), typeof(FilePlanReport).FullName, typeof(FilePlanReportGenerator).FullName);
	}

	public static int AggregateReports(SPList list, SPFolder folder)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		ReportBase report = Create(list);
		Hashtable hashtable = new Hashtable(2);
		hashtable["web"] = list.ParentWeb.ID.ToString();
		hashtable["List"] = list.ID.ToString();
		return report.AggregateReports(hashtable, folder, (int reportNo) => ReportBase.GenerateReportFileName(PolicyResourceManager.Ids.IDS_Null, report.DefaultReportName, DateTime.Now, reportNo));
	}

	void IDisposable.Dispose()
	{
		if (m_lstCTPolicies != null)
		{
			m_lstCTPolicies.ForEach(delegate(KeyValuePair<string, ContentTypePolicyInfo> pair)
			{
				if (pair.Value.policy != null)
				{
					pair.Value.policy.Dispose();
				}
			});
			m_lstCTPolicies = null;
		}
		m_routingRules = null;
		m_fRoutingEnabledWeb = null;
		if (m_web != null)
		{
			m_web.Close();
			m_web = null;
		}
	}

	void IReportDataSource.StartQuery(SPSite site, Hashtable query)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		string text = query["List"] as string;
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("List");
		}
		string text2 = query["web"] as string;
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentNullException("web");
		}
		m_site = site;
		m_web = m_site.OpenWeb(new Guid(text2));
		m_list = m_web.Lists[new Guid(text)];
		FetchContentTypes();
		FetchFolders();
		m_lbretention = new ListPolicySettings(m_list);
		m_fListPolicyFromFolder = m_lbretention.UseListPolicy;
	}

	void IReportDataSource.StartReport(Hashtable parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		parameters["List"] = m_list;
		FetchSettingsElevated();
	}

	private bool GetItemHasUniqueRoleAssignment(SPListItem item)
	{
		bool result = false;
		if (item != null)
		{
			result = m_uniqueScopeItemIds.BinarySearch(((SPItem)item).ID) >= 0;
		}
		return result;
	}

	private string GetItemRoutingRules(string strServerRelativeUrl)
	{
		string result = string.Empty;
		ICollection<EcmDocumentRouterRule> value = null;
		bool? fRoutingEnabledWeb = m_fRoutingEnabledWeb;
		if (fRoutingEnabledWeb == true && fRoutingEnabledWeb.HasValue && m_routingRules.TryGetValue(strServerRelativeUrl, out value))
		{
			int num = 0;
			int count = value.Count;
			StringBuilder stringBuilder = new StringBuilder(count * 260);
			foreach (EcmDocumentRouterRule item in value)
			{
				stringBuilder.Append(" - ");
				stringBuilder.Append((!string.IsNullOrEmpty(item.Description)) ? item.Description : item.Name);
				num++;
				if (num < count)
				{
					stringBuilder.Append("\n");
				}
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	string[] IReportDataSource.GetNextDataRow()
	{
		bool flag = false;
		while (m_state != State.Done && !flag)
		{
			switch (m_state)
			{
			case State.ListMetadata:
			{
				bool b = Records.HasRecords(m_list);
				bool b2 = Hold.CheckForItemsOnHold(m_list, null);
				m_rgstrColData[0] = ReportBase.StrPrettyPrint(RowType.ListMetadata);
				m_rgstrColData[2] = ReportBase.StrPrettyPrint(m_list.ParentWeb.Title);
				m_rgstrColData[1] = ReportBase.StrPrettyPrint(m_list.Title);
				m_rgstrColData[3] = ReportBase.StrPrettyPrint(m_site.MakeFullUrl(m_list.DefaultViewUrl));
				m_rgstrColData[4] = ReportBase.StrPrettyPrint(m_list.Description);
				m_rgstrColData[5] = ReportBase.StrPrettyPrint(DateTime.Now);
				m_rgstrColData[6] = ReportBase.StrPrettyPrint(((SPPrincipal)m_web.CurrentUser).Name);
				m_rgstrColData[7] = ReportBase.StrPrettyPrint(m_cFoldersList);
				m_rgstrColData[8] = ReportBase.StrPrettyPrint(m_cItemsList);
				m_rgstrColData[9] = ReportBase.StrPrettyPrint(StrVersioningInfo(m_list));
				m_rgstrColData[10] = ReportBase.StrPrettyPrintYesNo(m_list.EnableModeration);
				m_rgstrColData[11] = ReportBase.StrPrettyPrint(StrDraftVisibilityInfo(m_list));
				m_rgstrColData[12] = ReportBase.StrPrettyPrint(StrRetentionSource(m_list));
				m_rgstrColData[13] = ReportBase.StrPrettyPrint(StrRecordsKeepingInfo(m_list));
				m_rgstrColData[14] = ReportBase.StrPrettyPrintYesNo(b);
				m_rgstrColData[15] = ReportBase.StrPrettyPrintYesNo(b2);
				flag = true;
				m_state = ((m_iCTSummary < m_lstCTPolicies.Count) ? State.ContentTypeSummary : State.Done);
				break;
			}
			case State.ContentTypeSummary:
				if (m_iCTSummary < m_lstCTPolicies.Count)
				{
					string key2 = m_lstCTPolicies[m_iCTSummary].Key;
					string oStr = string.Empty;
					string text2 = string.Empty;
					if (m_fListPolicyFromFolder)
					{
						if (m_lstCTPolicies[m_iCTSummary].Value.canFollowListExpiration)
						{
							oStr = Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_ContentType_UsingLBRetention);
						}
					}
					else
					{
						Policy policy = m_lstCTPolicies[m_iCTSummary].Value.policy;
						if (policy != null)
						{
							oStr = policy.Name;
							text2 = policy.Description;
							if (string.IsNullOrEmpty(text2))
							{
								text2 = Utility.GetResourceString(PolicyResourceManager.Ids.LocationBasedPolicyDefaultDescription);
							}
						}
					}
					m_iCTSummary++;
					m_rgstrColData[0] = ReportBase.StrPrettyPrint(RowType.ContentTypeSummaryRow);
					m_rgstrColData[1] = ReportBase.StrPrettyPrint(key2);
					m_rgstrColData[2] = ReportBase.StrPrettyPrint(oStr);
					m_rgstrColData[3] = ReportBase.StrPrettyPrint(text2);
					flag = true;
				}
				if (m_iCTSummary >= m_lstCTPolicies.Count)
				{
					m_state = State.Done;
				}
				break;
			case State.FolderDetails:
			{
				bool fRootFolder;
				SPListItem nextFolderItem = GetNextFolderItem(out fRootFolder);
				if (fRootFolder || nextFolderItem != null)
				{
					int folderItemCount = GetFolderItemCount(m_list, nextFolderItem, fRootFolder);
					string text3 = (fRootFolder ? m_list.RootFolder.ServerRelativeUrl : SPUrlUtility.CombineUrl(m_web.ServerRelativeUrl, nextFolderItem.Url));
					ICollection folderContentTypeOrder = GetFolderContentTypeOrder(m_list, nextFolderItem, fRootFolder);
					bool itemHasUniqueRoleAssignment = GetItemHasUniqueRoleAssignment(nextFolderItem);
					string itemRoutingRules = GetItemRoutingRules(text3);
					m_cFoldersList++;
					m_cItemsList += folderItemCount;
					m_rgstrColData[0] = ReportBase.StrPrettyPrint(RowType.FolderDetails);
					m_rgstrColData[1] = (fRootFolder ? string.Empty : ReportBase.StrPrettyPrint(nextFolderItem.Name));
					m_rgstrColData[2] = ReportBase.StrPrettyPrint(text3);
					m_rgstrColData[3] = ReportBase.StrPrettyPrint(m_site.MakeFullUrl(text3));
					m_rgstrColData[4] = ReportBase.StrPrettyPrint(folderItemCount);
					m_rgstrColData[5] = (fRootFolder ? string.Empty : ReportBase.StrPrettyPrintYesNo(itemHasUniqueRoleAssignment));
					m_rgstrColData[6] = ReportBase.StrPrettyPrint(StrFolderRetentionSchedule(text3, fRootFolder));
					m_rgstrColData[7] = ReportBase.StrPrettyPrint(itemRoutingRules);
					m_rgstrColData[8] = ReportBase.StrPrettyPrint(StrFolderContentTypes(folderContentTypeOrder, fRootFolder));
					flag = true;
				}
				else
				{
					m_state = State.RetentionDetails;
				}
				break;
			}
			case State.RetentionDetails:
				if ((!m_fListPolicyFromFolder) ? (m_iCTRetentionDetails < m_lstCTPolicies.Count) : (m_iFolderRetentionDetails < m_lstFolderPolicies.Count))
				{
					string key;
					string text;
					if (!m_fListPolicyFromFolder && m_iCTRetentionDetails < m_lstCTPolicies.Count)
					{
						m_rgstrColData[0] = ReportBase.StrPrettyPrint(RowType.ContentTypeRetentionDetails);
						key = m_lstCTPolicies[m_iCTRetentionDetails].Key;
						PolicyItem policyItem = m_lstCTPolicies[m_iCTRetentionDetails].Value.policy?.Items[Expiration.PolicyId];
						m_iCTRetentionDetails++;
						if (policyItem == null)
						{
							break;
						}
						text = policyItem.CustomData;
					}
					else
					{
						m_rgstrColData[0] = ReportBase.StrPrettyPrint(RowType.FolderRetentionDetails);
						key = m_lstFolderPolicies[m_iFolderRetentionDetails].Key;
						text = m_lstFolderPolicies[m_iFolderRetentionDetails].Value;
						m_iFolderRetentionDetails++;
					}
					m_rgstrColData[1] = ReportBase.StrPrettyPrint(key);
					m_rgstrColData[2] = text;
					flag = true;
				}
				else
				{
					m_state = State.ListMetadata;
				}
				break;
			}
		}
		if (!flag && m_rgstrColData != null)
		{
			m_rgstrColData = null;
		}
		return m_rgstrColData;
	}

	private void FetchContentTypes()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		m_lstCTPolicies = new List<KeyValuePair<string, ContentTypePolicyInfo>>(((SPBaseCollection)m_list.ContentTypes).Count);
		foreach (SPContentType item in (SPBaseCollection)m_list.ContentTypes)
		{
			SPContentType val = item;
			ContentTypePolicyInfo value = new ContentTypePolicyInfo
			{
				canFollowListExpiration = (m_fListPolicyFromFolder && ListPolicySettings.CanItemsOfThisContentTypeExpire(val)),
				policy = Policy.GetPolicy(val)
			};
			m_lstCTPolicies.Add(new KeyValuePair<string, ContentTypePolicyInfo>(val.Name, value));
		}
		if (m_lstCTPolicies.Count > 1)
		{
			m_lstCTPolicies.Sort((KeyValuePair<string, ContentTypePolicyInfo> pairX, KeyValuePair<string, ContentTypePolicyInfo> pairY) => string.Compare(pairX.Key, pairY.Key, StringComparison.CurrentCulture));
		}
	}

	private SPListItem GetNextFolderItem(out bool fRootFolder)
	{
		fRootFolder = m_iFolder < 0;
		if (fRootFolder)
		{
			m_iFolder++;
			return null;
		}
		if (m_iFolder < m_folders.Count)
		{
			SPListItem result = m_folders[m_iFolder];
			m_iFolder++;
			return result;
		}
		return null;
	}

	private void FetchFolders()
	{
		m_folders = new SPFolderHierarchy(m_list, FolderViewFields, fViewFieldsOnly: false);
	}

	private static string StrVersioningInfo(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.EnableMinorVersions)
		{
			return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_Versioning_MajorMinorVersions);
		}
		if (list.EnableVersioning)
		{
			return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_Versioning_MajorVersions);
		}
		return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_Versioning_NoVersions);
	}

	private static string StrDraftVisibilityInfo(SPList list)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		DraftVisibilityType draftVersionVisibility = list.DraftVersionVisibility;
		return (int)draftVersionVisibility switch
		{
			0 => Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_DraftVisibility_Reader), 
			1 => Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_DraftVisibility_Author), 
			2 => Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_DraftVisibility_Approver), 
			_ => string.Empty, 
		};
	}

	private string StrRetentionSource(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (m_fListPolicyFromFolder)
		{
			return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_ListMetadata_RetentionSource_Folder);
		}
		return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_ListMetadata_RetentionSource_CT);
	}

	private string StrRecordsKeepingInfo(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (m_fInPlaceRecordsEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			switch (m_DeclareRecordRestrictions)
			{
			case RecordRestrictions.None:
				stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_recordbehavior_fyibuttondescription"));
				break;
			case RecordRestrictions.BlockDelete:
				stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_recordbehavior_nodeletebuttondescription"));
				break;
			default:
				stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_recordbehavior_nodeleteordeletebuttondescription"));
				break;
			}
			stringBuilder.Append("\n");
			stringBuilder.Append("\n");
			stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_declarebydescription"));
			stringBuilder.Append(" ");
			if (!m_fListAllowManualRecordDeclaration)
			{
				stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_declarebypolicybutton"));
			}
			else
			{
				switch (m_DeclareRecordPermissions)
				{
				case RecordDeclarationPermissions.AllListContributors:
					stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_declarebycontribbutton"));
					break;
				case RecordDeclarationPermissions.OnlyAdmins:
					stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_declarebyadminbutton"));
					break;
				case RecordDeclarationPermissions.OnlyPolicy:
					stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_declarebypolicybutton"));
					break;
				}
			}
			stringBuilder.Append("\n");
			stringBuilder.Append("\n");
			stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_undeclarebydescription"));
			stringBuilder.Append(" ");
			if (!m_fListAllowManualRecordDeclaration)
			{
				stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_undeclarebypolicybutton"));
			}
			else
			{
				switch (m_UndeclareRecordPermissions)
				{
				case RecordDeclarationPermissions.AllListContributors:
					stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_undeclarebycontribbutton"));
					break;
				case RecordDeclarationPermissions.OnlyAdmins:
					stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_undeclarebyadminbutton"));
					break;
				case RecordDeclarationPermissions.OnlyPolicy:
					stringBuilder.Append(Utility.GetWebPageResxResourceString("dlcpolicy", "recordkeepingsettings_permissions_undeclarebypolicybutton"));
					break;
				}
			}
			if (Records.ListUsesAutoDeclaration(list))
			{
				stringBuilder.Append("\n\n");
				stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_ListMetadata_RecordsKeeping_AutoDeclare));
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private void FetchSettingsElevated()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		ICollection<SPListItemInfo> uniqueScopeItemInfos = null;
		ICollection<EcmDocumentRouterRule> applicableRoutingRules = null;
		bool shouldFetchRoutingRules = false;
		if (!m_fRoutingEnabledWeb.HasValue)
		{
			m_fRoutingEnabledWeb = Microsoft.Office.DocumentManagement.CommonUtility.RoutingHelpers.IsRoutingEnabledInWeb(m_web);
			if (m_fRoutingEnabledWeb == true)
			{
				shouldFetchRoutingRules = true;
			}
		}
		ULS.SendTraceTag(1714893174u, ULSCat.msoulscat_DLC_Reporting, ULSTraceLevel.Verbose, "Start fetching data with arguments: shouldFetchRoutingRules = {0}.", shouldFetchRoutingRules.ToString());
		CommonUtilities.RunWithElevatedSiteAndWebEx(m_site, m_web, false, true, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			SPList listFromWeb = Utility.GetListFromWeb(webElev, m_list.RootFolder.Path);
			uniqueScopeItemInfos = listFromWeb.GetItemsWithUniquePermissions(int.MaxValue, true);
			m_uniqueScopeItemIds = new List<int>(uniqueScopeItemInfos.Count);
			if (uniqueScopeItemInfos.Count > 0)
			{
				foreach (SPListItemInfo item in uniqueScopeItemInfos)
				{
					m_uniqueScopeItemIds.Add(item.Id);
				}
				m_uniqueScopeItemIds.Sort();
			}
			if (shouldFetchRoutingRules)
			{
				EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(webElev);
				EcmDocumentRouterRuleCollection routingRuleCollection = ecmDocumentRoutingWeb.RoutingRuleCollection;
				m_routingRules = new Dictionary<string, ICollection<EcmDocumentRouterRule>>(routingRuleCollection.Count, StringComparer.OrdinalIgnoreCase);
				foreach (EcmDocumentRouterRule item2 in routingRuleCollection)
				{
					if (m_routingRules.TryGetValue(item2.TargetPath, out applicableRoutingRules))
					{
						List<EcmDocumentRouterRule> list = applicableRoutingRules as List<EcmDocumentRouterRule>;
						if (list == null)
						{
							list = new List<EcmDocumentRouterRule>(applicableRoutingRules);
							m_routingRules[item2.TargetPath] = list;
						}
						list.Add(item2);
					}
					else
					{
						m_routingRules[item2.TargetPath] = new EcmDocumentRouterRule[1] { item2 };
					}
				}
			}
			m_DeclareRecordRestrictions = Records.GetRecordDefinitionForSite(siteElev);
			m_DeclareRecordPermissions = Records.GetDeclareByPermissionsForSite(siteElev);
			m_UndeclareRecordPermissions = Records.GetUndeclareByPermissionsForSite(siteElev);
			m_fListAllowManualRecordDeclaration = Records.GetListAllowsManualRecordDeclaration(m_list, siteElev.RootWeb.Properties);
			m_fInPlaceRecordsEnabled = Records.IsInPlaceRecordsEnabled(siteElev);
		});
	}

	private static ICollection GetFolderContentTypeOrder(SPList list, SPListItem item, bool fRootFolder)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!fRootFolder && item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (fRootFolder)
		{
			return (ICollection)list.ContentTypes;
		}
		string text = (string)item.Properties["vti_contenttypeorder"];
		if (!string.IsNullOrEmpty(text))
		{
			SPContentTypeCollection contentTypes = list.ContentTypes;
			List<SPContentType> list2 = new List<SPContentType>();
			string[] array = text.Split(',');
			foreach (string text2 in array)
			{
				SPContentType val = contentTypes[new SPContentTypeId(text2)];
				if (val != null)
				{
					list2.Add(val);
				}
			}
			return list2;
		}
		return null;
	}

	private static string StrFolderContentTypes(ICollection colCTs, bool fRootFolder)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (colCTs != null && colCTs.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder(colCTs.Count * 150);
			int num = 0;
			foreach (SPContentType colCT in colCTs)
			{
				SPContentType val = colCT;
				stringBuilder.Append(" - ");
				stringBuilder.Append(val.Name);
				num++;
				if (num < colCTs.Count)
				{
					stringBuilder.Append("\n");
				}
			}
			return stringBuilder.ToString();
		}
		if (fRootFolder)
		{
			return string.Empty;
		}
		return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_Folder_InheritContentTypes);
	}

	private static int ParseItemCount(object objItemCount)
	{
		if (objItemCount != null)
		{
			if (objItemCount is string s)
			{
				return int.Parse(s, CultureInfo.InvariantCulture);
			}
			if (objItemCount is int)
			{
				return (int)objItemCount;
			}
		}
		return 0;
	}

	private int GetFolderItemCount(SPList list, SPListItem item, bool fRootFolder)
	{
		int num = 0;
		int num2 = 0;
		if (fRootFolder)
		{
			return list.RootFolder.ItemCount - m_folders.GetSubFolders(list.RootFolder.ServerRelativeUrl, recursive: false).Count;
		}
		num += ParseItemCount(((SPItem)item)["ItemChildCount"]);
		num2 = ParseItemCount(((SPItem)item)["FolderChildCount"]) - m_folders.GetSubFolders(item.Folder.ServerRelativeUrl, recursive: false).Count;
		return num + num2;
	}

	private string StrFolderRetentionSchedule(string strServerRelativeUrl, bool fRootFolder)
	{
		if (!m_fListPolicyFromFolder)
		{
			return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_Folder_NotUsingLBRetention);
		}
		string retentionSchedule = m_lbretention.GetRetentionSchedule(strServerRelativeUrl);
		if (!string.IsNullOrEmpty(retentionSchedule))
		{
			m_lstFolderPolicies.Add(new KeyValuePair<string, string>(strServerRelativeUrl, retentionSchedule));
			string text = m_lbretention.GetScheduleDescription(strServerRelativeUrl);
			if (string.IsNullOrEmpty(text))
			{
				text = Utility.GetResourceString(PolicyResourceManager.Ids.LocationBasedPolicyDefaultDescription);
			}
			return text;
		}
		if (fRootFolder)
		{
			return string.Empty;
		}
		return Utility.GetResourceString(PolicyResourceManager.Ids.FilePlanReport_Folder_InheritRetentionSchedule);
	}

	internal static string GetTemplateFileName(int siteCompatibilityLevel)
	{
		return Path.Combine(ReportingFeatureReceiver.GetReportTemplatesDirectory(siteCompatibilityLevel), "fileplan.xlsx");
	}
}
