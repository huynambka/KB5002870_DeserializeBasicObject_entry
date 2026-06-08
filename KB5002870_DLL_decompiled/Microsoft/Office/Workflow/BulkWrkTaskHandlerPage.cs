using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class BulkWrkTaskHandlerPage : ListPage
{
	protected Repeater m_rptrWrkTasks;

	protected Repeater m_rptrFilterInfo;

	protected Button m_btnSubmit;

	protected string m_strViewName;

	protected bool m_fContainsAdhocFilter;

	private static string s_ViewStatePrefixForTaskId = "TaskID";

	public override string PageToRedirectOnCancel => ((Page)(object)this).Request.QueryString["Source"];

	protected override void OnLoad(EventArgs ea)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(ea);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		((SPSecurableObject)base.List).CheckPermissions((SPBasePermissions)4);
		SPWorkflowAssociation val = null;
		SPWorkflowTemplate val2 = null;
		int num = 0;
		Guid empty = Guid.Empty;
		Guid empty2 = Guid.Empty;
		Guid empty3 = Guid.Empty;
		Guid empty4 = Guid.Empty;
		SPWorkflow val3 = null;
		Hashtable hashtable = new Hashtable();
		string text = null;
		string text2 = null;
		string text3 = null;
		Hashtable hashtable2 = new Hashtable();
		SPListItemCollectionPosition pos = null;
		ArrayList arrayList = null;
		do
		{
			arrayList = new ArrayList();
			SPListItemCollection listItems = Microsoft.Office.Workflow.BulkWrkTaskUtil.GetListItems(((Page)(object)this).Request.QueryString, Web, ref pos, ref arrayList);
			foreach (SPListItem item in (SPBaseCollection)listItems)
			{
				SPListItem val4 = item;
				num = (int)((SPItem)val4)["TaskType"];
				empty2 = new Guid((string)((SPItem)val4)["WorkflowInstanceID"]);
				val3 = new SPWorkflow(Web, empty2);
				empty4 = val3.AssociationId;
				if (!hashtable2.Contains(empty4))
				{
					val = val3.ParentAssociation;
					hashtable2[empty4] = val;
				}
				else
				{
					val = (SPWorkflowAssociation)hashtable2[empty4];
				}
				empty3 = val.BaseId;
				val2 = Web.WorkflowTemplates[empty3];
				if (val2 == null)
				{
					continue;
				}
				text = (string)val2["Task" + num.ToString(CultureInfo.InvariantCulture) + "_IsBulkActionable"];
				text2 = (string)val2["Task" + num.ToString(CultureInfo.InvariantCulture) + "_BulkActionableFormName"];
				text3 = (string)val2["Task" + num.ToString(CultureInfo.InvariantCulture) + "_FormURN"];
				if (!string.IsNullOrEmpty(text) && bool.Parse(text) && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text2))
				{
					empty = val4.UniqueId;
					BulkWorkflowTaskIdentifier key = new BulkWorkflowTaskIdentifier(num, empty3, empty);
					if (hashtable.Contains(key))
					{
						BulkWorkflowTaskInfo bulkWorkflowTaskInfo = (BulkWorkflowTaskInfo)hashtable[key];
						bulkWorkflowTaskInfo.OneMoreItem();
						hashtable[key] = bulkWorkflowTaskInfo;
					}
					else
					{
						string taskName = text2 + " (" + val.Name + ")";
						hashtable.Add(key, new BulkWorkflowTaskInfo(taskName));
					}
				}
			}
		}
		while (pos != null);
		if (hashtable.Count == 0)
		{
			throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("dlc", "BulkWrkTaskHandler_NoBulkActionableTasks"));
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("strRadioButtonName", typeof(int)));
		dataTable.Columns.Add(new DataColumn("strChecked", typeof(string)));
		dataTable.Columns.Add(new DataColumn("strTaskName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("strItemCount", typeof(string)));
		BulkWorkflowTaskIdentifier[] array = new BulkWorkflowTaskIdentifier[hashtable.Count];
		BulkWorkflowTaskInfo[] array2 = new BulkWorkflowTaskInfo[hashtable.Count];
		hashtable.Keys.CopyTo(array, 0);
		hashtable.Values.CopyTo(array2, 0);
		for (int i = 0; i < hashtable.Count; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			BulkWorkflowTaskInfo bulkWorkflowTaskInfo2 = array2[i];
			dataRow["strChecked"] = ((i == 0) ? "CHECKED" : string.Empty);
			dataRow["strTaskName"] = bulkWorkflowTaskInfo2.TaskName;
			dataRow["strItemCount"] = bulkWorkflowTaskInfo2.CountOfItems;
			dataRow["strRadioButtonName"] = i;
			dataTable.Rows.Add(dataRow);
			BulkWorkflowTaskIdentifier bulkWorkflowTaskIdentifier = array[i];
			((Control)(object)this).ViewState[s_ViewStatePrefixForTaskId + i] = bulkWorkflowTaskIdentifier.ToStringAsQueryParam();
		}
		m_rptrWrkTasks.DataSource = dataTable;
		m_rptrWrkTasks.DataBind();
		m_strViewName = base.List.Views[new Guid(((Page)(object)this).Request.QueryString["View"])].Title;
		if (m_fContainsAdhocFilter = arrayList.Count > 0)
		{
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add(new DataColumn("strFilterField", typeof(string)));
			dataTable.Columns.Add(new DataColumn("strFilterValue", typeof(string)));
			for (int j = 0; j < arrayList.Count; j++)
			{
				DataRow dataRow = dataTable.NewRow();
				Microsoft.Office.Workflow.FilterField filterField = (Microsoft.Office.Workflow.FilterField)arrayList[j];
				dataRow["strFilterField"] = filterField.DisplayName;
				dataRow["strFilterValue"] = filterField.Value;
				dataTable.Rows.Add(dataRow);
			}
			m_rptrFilterInfo.DataSource = dataTable;
			m_rptrFilterInfo.DataBind();
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		int num = int.Parse(((Page)(object)this).Request["rbTasks"], CultureInfo.InvariantCulture);
		string text = (string)((Control)(object)this).ViewState[s_ViewStatePrefixForTaskId + num];
		SPUtility.Redirect("BulkWrkTaskIP.aspx" + CommonUtility.CurrentUri.Query + "&" + text, (SPRedirectFlags)69, ((Control)(object)this).Context);
	}
}
