using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.Reporting;

public class WorkflowReport : IReportingQuery, IReportDataSource, IDisposable
{
	public const string strParamAssociationId = "AssociationId";

	public const string strParamEventIds = "EventIds";

	internal const int cNumColumns = 13;

	internal const int iColumnWorkflowInstance = 0;

	internal const int iColumnWorkflowAssociation = 1;

	internal const int iColumnWorkflowTemplate = 2;

	internal const int iColumnList = 3;

	internal const int iColumnItem = 4;

	internal const int iColumnUser = 5;

	internal const int iColumnOccurred = 6;

	internal const int iColumnEvent = 7;

	internal const int iColumnGroup = 8;

	internal const int iColumnOutcome = 9;

	internal const int iColumnDuration = 10;

	internal const int iColumnDescription = 11;

	internal const int iColumnOtherData = 12;

	public const string strColumnWorkflowInstance = "WorkflowInstance";

	public const string strColumnWorkflowAssociation = "WorkflowAssociation";

	public const string strColumnWorkflowTemplate = "WorkflowTemplate";

	public const string strColumnList = "List";

	public const string strColumnItem = "Item";

	public const string strColumnUser = "User";

	public const string strColumnOccurred = "Occurred";

	public const string strColumnEvent = "Event";

	public const string strColumnGroup = "Group";

	public const string strColumnOutcome = "Outcome";

	public const string strColumnDuration = "Duration";

	public const string strColumnDescription = "Description";

	public const string strColumnOtherData = "Data";

	private SPWeb m_web;

	private SPListItemCollection m_items;

	private string[] m_rgstrColData = new string[13];

	private int m_iRowData;

	private Hashtable htAssociations;

	private Hashtable htLists;

	private SPList listAssociation;

	private Hashtable htListItems;

	public bool HasMoreData
	{
		get
		{
			if (m_items != null)
			{
				return m_iRowData < ((SPBaseCollection)m_items).Count;
			}
			return false;
		}
	}

	public void Dispose()
	{
		CloseWeb();
	}

	private void CloseWeb()
	{
		if (m_web != null)
		{
			m_web.Close();
			m_web = null;
		}
	}

	public void StartQuery(SPSite site, Hashtable query)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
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
			throw new ArgumentException("strListId");
		}
		string text2 = query["web"] as string;
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentException("strWebId");
		}
		SPWeb val = (m_web = site.OpenWeb(new Guid(text2)));
		SPList val2 = val.Lists[new Guid(text)];
		if (val2 != null && val != null)
		{
			string g = query["AssociationId"] as string;
			SPWorkflowAssociation association = GetAssociation(val2, new Guid(g));
			SPList val3 = val.Lists[association.HistoryListId];
			object obj = query["EventIds"];
			if (obj is int)
			{
				obj = new int[1] { (int)obj };
			}
			int[] eventIds = obj as int[];
			InitPrettyPrintInfo(val2);
			SPQuery val4 = new SPQuery();
			val4.Query = StrFormQuery(association, eventIds);
			m_items = val3.GetItems(val4);
		}
	}

	public void StartReport(Hashtable parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
	}

	public string[] GetNextDataRow()
	{
		SPListItem val = ((m_items != null && m_iRowData < ((SPBaseCollection)m_items).Count) ? m_items[m_iRowData++] : null);
		if (val == null)
		{
			m_rgstrColData = null;
		}
		else
		{
			m_rgstrColData[0] = ReportBase.StrPrettyPrintGuid(((SPItem)val)["WorkflowInstance"]);
			m_rgstrColData[1] = StrPrettyPrintAssociation(((SPItem)val)["WorkflowAssociation"]);
			m_rgstrColData[2] = ReportBase.StrPrettyPrintGuid(((SPItem)val)["WorkflowTemplate"]);
			m_rgstrColData[3] = StrPrettyPrintList(((SPItem)val)["List"]);
			m_rgstrColData[4] = StrPrettyPrintListItem(((SPItem)val)["Item"]);
			m_rgstrColData[5] = StrPrettyPrintUserName(((SPItem)val)["User"]);
			m_rgstrColData[6] = ReportBase.StrPrettyPrint(((SPItem)val)["Occurred"]);
			m_rgstrColData[7] = StrPrettyPrintEvent(((SPItem)val)["Event"]);
			m_rgstrColData[8] = ReportBase.StrPrettyPrint(((SPItem)val)["Group"]);
			m_rgstrColData[9] = ReportBase.StrPrettyPrint(((SPItem)val)["Outcome"]);
			m_rgstrColData[10] = StrPrettyPrintDuration(((SPItem)val)["Duration"]);
			m_rgstrColData[11] = ReportBase.StrPrettyPrint(((SPItem)val)["Description"]);
			m_rgstrColData[12] = ReportBase.StrPrettyPrint(((SPItem)val)["Data"]);
		}
		return m_rgstrColData;
	}

	public object[][,] RetrieveData(SPSite site, Hashtable query)
	{
		try
		{
			StartQuery(site, query);
			object[,] array = RgrgoFromItems();
			return new object[1][,] { array };
		}
		finally
		{
			CloseWeb();
		}
	}

	protected object[,] RgrgoFromItems()
	{
		object[,] array = new object[((m_items != null) ? ((SPBaseCollection)m_items).Count : 0) + 1, 13];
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
		return array;
	}

	private static void WriteHeaders(object[,] rgrgo)
	{
		rgrgo[0, 0] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_WorkflowInstance);
		rgrgo[0, 1] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_WorkflowAssociation);
		rgrgo[0, 2] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_WorkflowTemplate);
		rgrgo[0, 3] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_List);
		rgrgo[0, 4] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Item);
		rgrgo[0, 5] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_User);
		rgrgo[0, 6] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Occurred);
		rgrgo[0, 7] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Event);
		rgrgo[0, 8] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Group);
		rgrgo[0, 9] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Outcome);
		rgrgo[0, 10] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Duration);
		rgrgo[0, 11] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Description);
		rgrgo[0, 12] = Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportTemplate_Other);
	}

	protected void InitPrettyPrintInfo(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPWorkflowAssociationCollection workflowAssociations = list.WorkflowAssociations;
		SPWorkflowAssociation val = null;
		int num = 0;
		num = 0;
		htAssociations = new Hashtable();
		for (; num < ((SPBaseCollection)workflowAssociations).Count; num++)
		{
			val = workflowAssociations[num];
			htAssociations[val.Id] = val.Name;
		}
		htLists = new Hashtable();
		htLists[list.ID] = list.Title;
		listAssociation = list;
		htListItems = new Hashtable();
	}

	protected string StrPrettyPrintAssociation(object oAssociationId)
	{
		string text = null;
		if (oAssociationId != null)
		{
			Guid guid = new Guid(oAssociationId.ToString());
			text = htAssociations[guid] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = ReportBase.StrPrettyPrintGuid(guid);
			}
		}
		return text;
	}

	protected string StrPrettyPrintList(object oListId)
	{
		string text = null;
		if (oListId != null)
		{
			Guid guid = new Guid(oListId.ToString());
			text = htLists[guid] as string;
			if (string.IsNullOrEmpty(text))
			{
				text = ReportBase.StrPrettyPrintGuid(guid);
			}
		}
		return text;
	}

	protected string StrPrettyPrintListItem(object oListItemId)
	{
		string text = null;
		if (oListItemId != null)
		{
			int num = ((oListItemId is int) ? ((int)oListItemId) : int.Parse(oListItemId.ToString(), CultureInfo.InvariantCulture));
			text = htListItems[num] as string;
			if (string.IsNullOrEmpty(text))
			{
				try
				{
					SPListItem itemById = listAssociation.GetItemById(num);
					text = itemById.Name;
					htListItems[num] = text;
				}
				catch
				{
					text = ReportBase.StrPrettyPrint(num);
					htListItems[num] = text;
				}
			}
		}
		return text;
	}

	protected string StrPrettyPrintUserName(object oUserId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPFieldUserValue val = new SPFieldUserValue(listAssociation.ParentWeb, ReportBase.StrPrettyPrint(oUserId));
		return ((SPFieldLookupValue)val).LookupValue;
	}

	protected static string StrPrettyPrintEvent(object oEvent)
	{
		string result = null;
		if (oEvent != null)
		{
			int num = -1;
			try
			{
				num = int.Parse(ReportBase.StrPrettyPrint(oEvent), CultureInfo.InvariantCulture);
			}
			catch
			{
			}
			result = num switch
			{
				1 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_WorkflowStarted), 
				2 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_WorkflowCompleted), 
				3 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_WorkflowCancelled), 
				4 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_WorkflowDeleted), 
				5 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_TaskCreated), 
				6 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_TaskCompleted), 
				7 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_TaskModified), 
				8 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_TaskRolledBack), 
				9 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_TaskDeleted), 
				10 => Utility.GetResourceString(PolicyResourceManager.Ids.WorkflowReportEvent_WorkflowError), 
				_ => num.ToString(CultureInfo.InvariantCulture), 
			};
		}
		return result;
	}

	protected static string StrPrettyPrintDuration(object oDuration)
	{
		double num = 0.0;
		if (oDuration != null)
		{
			double num2 = (double)oDuration;
			num = num2 / 36000000000.0;
		}
		return ReportBase.StrPrettyPrint(num);
	}

	protected static SPWorkflowAssociation GetAssociation(SPList list, Guid associationId)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPWorkflowAssociation val = list.WorkflowAssociations[associationId];
		SPContentTypeCollection contentTypes = list.ContentTypes;
		for (int i = 0; i < ((SPBaseCollection)contentTypes).Count; i++)
		{
			if (val != null)
			{
				break;
			}
			SPContentType val2 = contentTypes[i];
			val = val2.WorkflowAssociations[associationId];
		}
		return val;
	}

	protected static string StrFormQuery(SPWorkflowAssociation wa, int[] eventIds)
	{
		string result = null;
		if (wa != null)
		{
			bool flag = eventIds != null && eventIds.Length > 0;
			StringBuilder stringBuilder = new StringBuilder("<OrderBy><FieldRef Name=\"Occurred\" Ascending=\"TRUE\"/></OrderBy><Where>");
			if (flag)
			{
				stringBuilder.Append("<And>");
			}
			AppendEqClause(stringBuilder, "WorkflowAssociation", "Text", wa.Id.ToString("B", CultureInfo.InvariantCulture));
			if (flag)
			{
				for (int i = 1; i < eventIds.Length; i++)
				{
					stringBuilder.Append("<Or>");
				}
				AppendEqClause(stringBuilder, "Event", "Text", eventIds[0].ToString(CultureInfo.InvariantCulture));
				for (int j = 1; j < eventIds.Length; j++)
				{
					AppendEqClause(stringBuilder, "Event", "Text", eventIds[j].ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append("</Or>");
				}
				stringBuilder.Append("</And>");
			}
			stringBuilder.Append("</Where>");
			result = stringBuilder.ToString();
		}
		return result;
	}

	private static void AppendEqClause(StringBuilder sb, string fieldName, string fieldType, string fieldValue)
	{
		sb.AppendFormat("<Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq>", fieldName, fieldType, fieldValue);
	}
}
