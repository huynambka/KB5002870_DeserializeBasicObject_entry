using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.RecordsManagement.Reporting;

public class AuditReport : IReportingQuery, IReportDataSource, IDisposable
{
	public const string strParamEventIds = "EventIds";

	public const string strParamEventMask = "EventMask";

	public const string strParamEventSources = "EventSources";

	public const string strParamUserLogin = "UserLogin";

	public const string strParamRangeStart = "RangeStart";

	public const string strParamRangeEnd = "RangeEnd";

	public const string strParamRangePreviousDays = "RangePreviousDays";

	protected internal const int cColumns = 12;

	protected internal const int iColumnSiteId = 0;

	protected internal const int iColumnItemId = 1;

	protected internal const int iColumnItemType = 2;

	protected internal const int iColumnUserId = 3;

	protected internal const int iColumnDocLocation = 4;

	protected internal const int iColumnOccurred = 5;

	protected internal const int iColumnEvent = 6;

	protected internal const int iColumnEventName = 7;

	protected internal const int iColumnEventSource = 8;

	protected internal const int iColumnSourceName = 9;

	protected internal const int iColumnEventData = 10;

	protected internal const int iColumnAppId = 11;

	internal static readonly Guid[] ReportIds = new Guid[9]
	{
		new Guid("{DF9E0F20-F356-4115-9286-AC6EECBC03CE}"),
		new Guid("{9D17D03B-774C-43f9-A3C7-F0A36D981651}"),
		new Guid("{0419F825-F5C1-400d-A4FD-C53662121DD3}"),
		new Guid("{DEFF147E-8EE0-4dd5-80B3-22AFC8393B7C}"),
		new Guid("{DC686943-A739-4306-B56E-4493E270223D}"),
		new Guid("{265C1558-91FE-42ec-B941-493BA41B2D43}"),
		new Guid("{FDF74725-6A2C-4b2a-A316-7DB60B1598EE}"),
		new Guid("{40666CDA-8780-4a70-8C15-47546D66A7B6}"),
		new Guid("{F43C916F-4450-4737-B889-8078C9826841}")
	};

	internal static readonly PolicyResourceManager.Ids[] ReportNameIds = new PolicyResourceManager.Ids[9]
	{
		PolicyResourceManager.Ids.Reporting_OOBReportAuditViewsName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditModificationsName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditDeletesName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditContentTypesName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditPolicyName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditExpirationName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditAuditingName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditSecurityName,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditCustomName
	};

	internal static readonly string ReportCategory = "Auditing";

	internal static readonly PolicyResourceManager.Ids[] ReportSubcategoryIds = new PolicyResourceManager.Ids[9]
	{
		PolicyResourceManager.Ids.Reporting_OOBReportAuditContentActivitySubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditContentActivitySubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditContentActivitySubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditContentActivitySubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditInfoManagementSubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditInfoManagementSubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditSecuritySubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditSecuritySubcategory,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditCustomSubcategory
	};

	internal static readonly PolicyResourceManager.Ids[] ReportDescriptionIds = new PolicyResourceManager.Ids[9]
	{
		PolicyResourceManager.Ids.Reporting_OOBReportAuditViewsDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditModificationsDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditDeletesDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditContentTypesDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditPolicyDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditExpirationDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditAuditingDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditSecurityDescription,
		PolicyResourceManager.Ids.Reporting_OOBReportAuditCustomDescription
	};

	private string[] m_rgstrCustomEventSources;

	private SPSite m_site;

	private int m_siteCompatibilityLevel;

	private bool m_webOwnedByThis;

	private SPWeb m_web;

	private ReportPrettyPrintInfo m_prettyPrintInfo;

	private SPAuditQuery m_auditQuery;

	private SPAuditEntryCollection m_aecol;

	private SPAuditEntry m_aePeeked;

	private int m_offsetEventData;

	private int m_iRowData;

	private string[] m_rgstrColData = new string[12];

	public bool HasMoreData
	{
		get
		{
			if (m_aePeeked == null)
			{
				m_aePeeked = GetNextAuditEntry();
			}
			return m_aePeeked != null;
		}
	}

	internal static Hashtable[] GetAuditReportDefaultQueries()
	{
		SPAuditEventType[] rgae = (SPAuditEventType[])(object)new SPAuditEventType[1] { (SPAuditEventType)100 };
		int num = 0;
		Hashtable[] array = new Hashtable[ReportIds.Length];
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery((SPAuditEventType[])(object)new SPAuditEventType[1] { (SPAuditEventType)3 });
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery((SPAuditEventType[])(object)new SPAuditEventType[8]
		{
			(SPAuditEventType)5,
			(SPAuditEventType)17,
			(SPAuditEventType)4,
			(SPAuditEventType)1,
			(SPAuditEventType)2,
			(SPAuditEventType)10,
			(SPAuditEventType)12,
			(SPAuditEventType)13
		});
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery((SPAuditEventType[])(object)new SPAuditEventType[2]
		{
			(SPAuditEventType)4,
			(SPAuditEventType)10
		});
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery((SPAuditEventType[])(object)new SPAuditEventType[2]
		{
			(SPAuditEventType)6,
			(SPAuditEventType)8
		});
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery(rgae, new string[1] { Utility.GetResourceString(PolicyResourceManager.Ids.AuditSource_Policy) });
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery(rgae, new string[1] { Utility.GetResourceString(PolicyResourceManager.Ids.AuditSource_ExpirationPolicy) });
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery((SPAuditEventType[])(object)new SPAuditEventType[2]
		{
			(SPAuditEventType)14,
			(SPAuditEventType)50
		});
		array[num++] = ReportingFeatureReceiver.CreateAuditQuery((SPAuditEventType[])(object)new SPAuditEventType[11]
		{
			(SPAuditEventType)30,
			(SPAuditEventType)31,
			(SPAuditEventType)32,
			(SPAuditEventType)33,
			(SPAuditEventType)34,
			(SPAuditEventType)35,
			(SPAuditEventType)36,
			(SPAuditEventType)37,
			(SPAuditEventType)38,
			(SPAuditEventType)39,
			(SPAuditEventType)40
		});
		array[num++] = null;
		return array;
	}

	public void Dispose()
	{
		CloseWeb();
	}

	private void CloseWeb()
	{
		if (m_web != null)
		{
			if (m_webOwnedByThis)
			{
				m_web.Close();
			}
			m_web = null;
		}
	}

	public void StartQuery(SPSite site, Hashtable query)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected I4, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.Audit == null)
		{
			throw new ArgumentException("site");
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		string text = query["List"] as string;
		string text2 = query["web"] as string;
		if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			throw new ArgumentException("web");
		}
		string text3 = query["ID"] as string;
		if (!string.IsNullOrEmpty(text3) && string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("ID");
		}
		if (string.IsNullOrEmpty(text2))
		{
			m_web = site.RootWeb;
		}
		else
		{
			m_web = site.OpenWeb(new Guid(text2));
			m_webOwnedByThis = true;
		}
		SPWeb web = m_web;
		SPList val = ((web == null || string.IsNullOrEmpty(text)) ? null : web.Lists[new Guid(text)]);
		SPListItem val2 = ((val == null || string.IsNullOrEmpty(text3)) ? null : val.GetItemById(int.Parse(text3, CultureInfo.InvariantCulture)));
		object obj = query["EventIds"];
		if (obj is SPAuditEventType)
		{
			obj = new SPAuditEventType[1] { (SPAuditEventType)(int)(SPAuditEventType)obj };
		}
		SPAuditEventType[] array = obj as SPAuditEventType[];
		object obj2 = query["EventSources"];
		if (obj2 is string text4)
		{
			obj2 = new string[1] { text4 };
		}
		m_rgstrCustomEventSources = obj2 as string[];
		SPAuditQuery val3 = new SPAuditQuery(site);
		if (Utility.GetSPGlobalIsSPO() && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseUnifiedAuditStoreForReporting))
		{
			val3.RowLimit = 1048576u;
		}
		else
		{
			val3.RowLimit = 2000u;
		}
		if (val2 != null)
		{
			val3.RestrictToListItem(val2);
		}
		else if (val != null)
		{
			val3.RestrictToList(val);
		}
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				val3.AddEventRestriction(array[i]);
			}
		}
		if (m_rgstrCustomEventSources != null)
		{
			val3.AddEventRestriction((SPAuditEventType)100);
		}
		if (query.Contains("EventMask"))
		{
			SPAuditEventType[] array2 = AuditEventsFromAuditMask((SPAuditMaskType)query["EventMask"]);
			for (int j = 0; j < array2.Length; j++)
			{
				val3.AddEventRestriction(array2[j]);
			}
		}
		if (query.Contains("UserLogin"))
		{
			val3.RestrictToUser(((SPMember)web.SiteUsers[(string)query["UserLogin"]]).ID);
		}
		if (query.Contains("RangeStart"))
		{
			val3.SetRangeStart((DateTime)query["RangeStart"]);
		}
		if (query.Contains("RangeEnd"))
		{
			val3.SetRangeEnd((DateTime)query["RangeEnd"]);
		}
		if (query.Contains("RangePreviousDays") && !query.Contains("RangeStart") && !query.Contains("RangeEnd"))
		{
			DateTime value = DateTime.Now.Subtract(new TimeSpan((int)query["RangePreviousDays"], 0, 0, 0));
			value = DateTime.SpecifyKind(value, DateTimeKind.Local);
			val3.SetRangeStart(value);
		}
		InitPrettyPrintInfo();
		m_site = site;
		m_siteCompatibilityLevel = m_site.CompatibilityLevel;
		m_auditQuery = val3;
		m_aecol = m_site.Audit.GetEntries(m_auditQuery);
	}

	public void StartReport(Hashtable parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		parameters["SiteCompatLevel"] = m_siteCompatibilityLevel;
	}

	private SPAuditEntry GetNextAuditEntry()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		SPAuditEntry val = null;
		while (m_aecol != null && val == null)
		{
			while (m_iRowData < ((SPBaseCollection)m_aecol).Count && val == null)
			{
				val = m_aecol[m_iRowData];
				m_iRowData++;
				if (val != null && (int)val.Event == 100 && !IncludeCustomEvent(val))
				{
					val = null;
				}
			}
			if (val == null)
			{
				m_aecol = null;
				m_iRowData = 0;
				if (m_auditQuery.HasMoreItems == true)
				{
					m_aecol = m_site.Audit.GetEntries(m_auditQuery);
				}
			}
		}
		return val;
	}

	public string[] GetNextDataRow()
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		SPAuditEntry val = ((m_aePeeked != null) ? m_aePeeked : GetNextAuditEntry());
		if (val == null)
		{
			m_rgstrColData = null;
		}
		else
		{
			string text = null;
			if (m_offsetEventData > 0 || (val.EventData != null && val.EventData.Length > 30000))
			{
				StringBuilder stringBuilder = new StringBuilder(30006);
				if (m_offsetEventData > 0)
				{
					stringBuilder.Append("...");
				}
				if (m_offsetEventData + 30000 < val.EventData.Length)
				{
					stringBuilder.Append(val.EventData, m_offsetEventData, 30000);
					stringBuilder.Append("...");
					m_offsetEventData += 30000;
					m_aePeeked = val;
				}
				else
				{
					stringBuilder.Append(val.EventData, m_offsetEventData, val.EventData.Length - m_offsetEventData);
					m_offsetEventData = 0;
					m_aePeeked = null;
				}
				text = stringBuilder.ToString();
			}
			else
			{
				text = val.EventData;
				m_offsetEventData = 0;
				m_aePeeked = null;
			}
			m_rgstrColData[0] = ReportBase.StrPrettyPrint(val.SiteId);
			m_rgstrColData[1] = ReportBase.StrPrettyPrint(val.ItemId);
			m_rgstrColData[2] = StrPrettyPrintItemType(val.ItemType);
			m_rgstrColData[3] = m_prettyPrintInfo.StrPrettyPrintUserName(val.UserId);
			m_rgstrColData[4] = ReportBase.StrPrettyPrint(val.DocLocation);
			m_rgstrColData[5] = ReportBase.StrPrettyPrint(val.Occurred);
			m_rgstrColData[6] = StrPrettyPrintEvent(val.Event);
			m_rgstrColData[7] = ReportBase.StrPrettyPrint(val.EventName);
			m_rgstrColData[8] = StrPrettyPrintEventSource(val.EventSource);
			m_rgstrColData[9] = ReportBase.StrPrettyPrint(val.SourceName);
			m_rgstrColData[10] = ReportBase.StrPrettyPrint(text);
			m_rgstrColData[11] = m_prettyPrintInfo.StrPrettyPrintAppPrincipalName(val.AppPrincipalId);
		}
		return m_rgstrColData;
	}

	public object[][,] RetrieveData(SPSite site, Hashtable query)
	{
		try
		{
			StartQuery(site, query);
			object[,] array = RgrgoFromEntries();
			return new object[1][,] { array };
		}
		finally
		{
			CloseWeb();
		}
	}

	protected object[,] RgrgoFromEntries()
	{
		object[,] array = new object[((m_aecol != null) ? ((SPBaseCollection)m_aecol).Count : 0) + 1, 12];
		WriteHeaders(array);
		int num = 1;
		for (string[] nextDataRow = GetNextDataRow(); nextDataRow != null; nextDataRow = GetNextDataRow())
		{
			for (int i = 0; i < nextDataRow.Length; i++)
			{
				array[num, i] = nextDataRow[i];
			}
			num++;
		}
		if (m_aecol != null && num < ((SPBaseCollection)m_aecol).Count + 1)
		{
			object[,] array2 = new object[num, 12];
			Array.Copy(array, 0, array2, 0, num * (array.GetUpperBound(1) + 1));
			array = array2;
		}
		return array;
	}

	private static void WriteHeaders(object[,] rgrgo)
	{
		rgrgo[0, 0] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_SiteId);
		rgrgo[0, 1] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_ItemId);
		rgrgo[0, 2] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_ItemType);
		rgrgo[0, 3] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_UserId);
		rgrgo[0, 4] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_DocLocation);
		rgrgo[0, 5] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_Occurred);
		rgrgo[0, 6] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_Event);
		rgrgo[0, 7] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_EventName);
		rgrgo[0, 8] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_EventSource);
		rgrgo[0, 9] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_SourceName);
		rgrgo[0, 10] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_EventData);
		rgrgo[0, 11] = Utility.GetResourceString(PolicyResourceManager.Ids.AuditReportTemplate_AppId);
	}

	protected void InitPrettyPrintInfo()
	{
		m_prettyPrintInfo = new ReportPrettyPrintInfo(m_web);
	}

	protected static string StrPrettyPrintEvent(SPAuditEventType eventType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected I4, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		string text = null;
		switch (eventType - 1)
		{
		default:
			if ((int)eventType != 100)
			{
				break;
			}
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventCustom);
		case 0:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventCheckOut);
		case 1:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventCheckIn);
		case 2:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventView);
		case 3:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventDelete);
		case 4:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventUpdate);
		case 16:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventFileFragmentWrite);
		case 5:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventProfileChange);
		case 6:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventChildDelete);
		case 7:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSchemaChange);
		case 9:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventUndelete);
		case 10:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventWorkflow);
		case 11:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventCopy);
		case 12:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventMove);
		case 13:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventAuditMaskChange);
		case 14:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSearch);
		case 15:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventChildMove);
		case 29:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecGroupCreate);
		case 30:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecGroupDelete);
		case 31:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecGroupMemberAdd);
		case 32:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecGroupMemberDel);
		case 33:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleDefCreate);
		case 34:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleDefDelete);
		case 35:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleDefModify);
		case 36:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleDefBreakInherit);
		case 37:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleBindUpdate);
		case 38:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleBindInherit);
		case 39:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSecRoleBindBreakInherit);
		case 49:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventEventsDeleted);
		case 50:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventAppPermissionGrant);
		case 51:
			return Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventAppPermissionDelete);
		case 8:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 40:
		case 41:
		case 42:
		case 43:
		case 44:
		case 45:
		case 46:
		case 47:
		case 48:
			break;
		}
		return ((object)eventType).ToString();
	}

	protected static string StrPrettyPrintItemType(SPAuditItemType itemType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		return (itemType - 1) switch
		{
			0 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_ItemTypeDocument), 
			2 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_ItemTypeListItem), 
			3 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_ItemTypeList), 
			4 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_ItemTypeFolder), 
			5 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_ItemTypeWeb), 
			6 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_ItemTypeSite), 
			_ => ((object)itemType).ToString(), 
		};
	}

	protected static string StrPrettyPrintLocationType(SPAuditLocationType locationType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		return (locationType - -1) switch
		{
			0 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_LocationTypeInvalid), 
			1 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_LocationTypeUrl), 
			2 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_LocationTypeClientLocation), 
			_ => ((object)locationType).ToString(), 
		};
	}

	protected static string StrPrettyPrintEventSource(SPAuditEventSource eventSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		return (int)eventSource switch
		{
			0 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSourceSharePoint), 
			1 => Utility.GetResourceString(PolicyResourceManager.Ids.AuditingShared_EventSourceObjectModel), 
			_ => ((object)eventSource).ToString(), 
		};
	}

	public static SPAuditEventType[] AuditEventsFromAuditMask(SPAuditMaskType flags)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Invalid comparison between Unknown and I4
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected I4, but got Unknown
		Hashtable hashtable = new Hashtable();
		if ((flags & 1) != 0)
		{
			hashtable[(object)(SPAuditEventType)1] = (object)(SPAuditEventType)1;
		}
		if ((flags & 2) != 0)
		{
			hashtable[(object)(SPAuditEventType)2] = (object)(SPAuditEventType)2;
		}
		if ((flags & 4) != 0)
		{
			hashtable[(object)(SPAuditEventType)3] = (object)(SPAuditEventType)3;
		}
		if ((flags & 8) != 0)
		{
			hashtable[(object)(SPAuditEventType)4] = (object)(SPAuditEventType)4;
		}
		if ((flags & 0x10) != 0)
		{
			hashtable[(object)(SPAuditEventType)5] = (object)(SPAuditEventType)5;
			hashtable[(object)(SPAuditEventType)17] = (object)(SPAuditEventType)17;
		}
		if ((flags & 0x20) != 0)
		{
			hashtable[(object)(SPAuditEventType)6] = (object)(SPAuditEventType)6;
		}
		if ((flags & 0x40) != 0)
		{
			hashtable[(object)(SPAuditEventType)7] = (object)(SPAuditEventType)7;
		}
		if ((flags & 0x80) != 0)
		{
			hashtable[(object)(SPAuditEventType)8] = (object)(SPAuditEventType)8;
		}
		if ((flags & 0x100) != 0)
		{
			hashtable[(object)(SPAuditEventType)30] = (object)(SPAuditEventType)30;
			hashtable[(object)(SPAuditEventType)31] = (object)(SPAuditEventType)31;
			hashtable[(object)(SPAuditEventType)32] = (object)(SPAuditEventType)32;
			hashtable[(object)(SPAuditEventType)33] = (object)(SPAuditEventType)33;
			hashtable[(object)(SPAuditEventType)34] = (object)(SPAuditEventType)34;
			hashtable[(object)(SPAuditEventType)35] = (object)(SPAuditEventType)35;
			hashtable[(object)(SPAuditEventType)36] = (object)(SPAuditEventType)36;
			hashtable[(object)(SPAuditEventType)37] = (object)(SPAuditEventType)37;
			hashtable[(object)(SPAuditEventType)38] = (object)(SPAuditEventType)38;
			hashtable[(object)(SPAuditEventType)39] = (object)(SPAuditEventType)39;
			hashtable[(object)(SPAuditEventType)40] = (object)(SPAuditEventType)40;
			hashtable[(object)(SPAuditEventType)51] = (object)(SPAuditEventType)51;
			hashtable[(object)(SPAuditEventType)52] = (object)(SPAuditEventType)52;
		}
		if ((flags & 0x200) != 0)
		{
			hashtable[(object)(SPAuditEventType)10] = (object)(SPAuditEventType)10;
		}
		if ((flags & 0x800) != 0)
		{
			hashtable[(object)(SPAuditEventType)12] = (object)(SPAuditEventType)12;
		}
		if ((flags & 0x1000) != 0)
		{
			hashtable[(object)(SPAuditEventType)13] = (object)(SPAuditEventType)13;
		}
		if ((flags & -1) == -1)
		{
			hashtable[(object)(SPAuditEventType)100] = (object)(SPAuditEventType)100;
			hashtable[(object)(SPAuditEventType)50] = (object)(SPAuditEventType)50;
			hashtable[(object)(SPAuditEventType)14] = (object)(SPAuditEventType)14;
		}
		SPAuditEventType[] array = (SPAuditEventType[])(object)new SPAuditEventType[hashtable.Count];
		IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
		int num = 0;
		while (enumerator.MoveNext())
		{
			array[num] = (SPAuditEventType)(int)(SPAuditEventType)enumerator.Key;
			num++;
		}
		return array;
	}

	private bool IncludeCustomEvent(SPAuditEntry ae)
	{
		bool result = true;
		if (m_rgstrCustomEventSources != null)
		{
			int num = 0;
			for (num = 0; num < m_rgstrCustomEventSources.Length && !(ae.SourceName == m_rgstrCustomEventSources[num]); num++)
			{
			}
			if (num >= m_rgstrCustomEventSources.Length)
			{
				result = false;
			}
		}
		return result;
	}
}
