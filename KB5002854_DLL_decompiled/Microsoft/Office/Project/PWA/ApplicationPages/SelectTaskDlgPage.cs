using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SelectTaskDlgPage : PJDlgPage
{
	protected Guid _tsUID;

	protected HtmlSelect idTSLineClassDropdown;

	protected TreePickerDropper _assignmentsTreePicker;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SelectTaskDlg;
		}
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		_tsUID = Guid.Empty;
		if (base.PjContext.Request["tsUID"] != null)
		{
			_tsUID = new Guid(base.PjContext.Request["tsUID"]);
		}
		DataSet dataSet = base.PjContext.PSI.PWAWebService.TimeSheetReadCurrentAssignments(_tsUID);
		idTSLineClassDropdown.DataSource = TimeSheetLineClassifications.Load(base.PjContext);
		idTSLineClassDropdown.DataTextField = "TS_LINE_CLASS_NAME";
		idTSLineClassDropdown.DataValueField = "TS_LINE_CLASS_UID";
		idTSLineClassDropdown.DataBind();
		if (dataSet.Tables[1].Rows.Count == 0)
		{
			idTSLineClassDropdown.Disabled = true;
		}
		InitTreePicker(dataSet);
	}

	private void InitTreePicker(DataSet dsAssignment)
	{
		TreePickerDataModel treePickerDataModel = new TreePickerDataModel("idDivTreePicker");
		treePickerDataModel.Data = GetTreePickerData(dsAssignment);
		_assignmentsTreePicker.FieldName = "Assignments";
		_assignmentsTreePicker.Model = treePickerDataModel;
		_assignmentsTreePicker.TargetDivID = "idDivTreePicker";
		_assignmentsTreePicker.CallbackFunction = "null";
		_assignmentsTreePicker.Width = 500;
		_assignmentsTreePicker.SelectionMode = SelectionModel.MultiSelect;
		_assignmentsTreePicker.SelectionOptions = SelectionOptions.LeafOnly;
		_assignmentsTreePicker.SearchOptions = SearchMode.Disabled;
	}

	private string GetTreePickerData(DataSet dsAssignment)
	{
		TPModelProducer model = new TPModelProducer();
		DataTable dataTable = dsAssignment.Tables[0];
		DataTable dataTable2 = dsAssignment.Tables[1];
		DataTable dataTable3 = dsAssignment.Tables[2];
		WebAdminDataSet.WebAdminDataTable webAdmin = base.PjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
		bool wADMIN_TS_ALLOW_PROJECT_LEVEL = webAdmin[0].WADMIN_TS_ALLOW_PROJECT_LEVEL;
		HashSet<Guid> hashSet = (from dr in dataTable.Rows.OfType<DataRow>()
			select dr.Field<Guid>("PROJ_UID")).ToSet();
		foreach (DataRow row2 in dataTable2.Rows)
		{
			Guid item = row2.Field<Guid>("PROJ_UID");
			string text = item.ToString(null, CultureInfo.InvariantCulture);
			if (hashSet.Contains(item) || !row2.Field<bool>("TASK_LOCKDOWN_BY_MANAGER"))
			{
				string text2 = (string)row2["PROJ_NAME"];
				model.Insert(text2, text2, text, null);
				if (wADMIN_TS_ALLOW_PROJECT_LEVEL)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary["validationType"] = 2.ToString(CultureInfo.InvariantCulture);
					dictionary["projName"] = text2;
					dictionary["projUid"] = text;
					model.Insert(text2, text2, PSUtility.NewSequentialUid().ToString(null, CultureInfo.InvariantCulture), text, dictionary);
				}
			}
		}
		foreach (DataRow row3 in dataTable3.Rows)
		{
			Guid guid = row3.Field<Guid>("TASK_UID");
			int num = row3.Field<short>("TASK_OUTLINE_LEVEL");
			Guid guid2 = ((num > 1) ? row3.Field<Guid>("TASK_PARENT_UID") : row3.Field<Guid>("PROJ_UID"));
			string text3 = row3.Field<string>("TASK_NAME");
			model.Insert(text3, text3, guid.ToString(null, CultureInfo.InvariantCulture), guid2.ToString(null, CultureInfo.InvariantCulture));
		}
		foreach (DataRow row4 in dataTable.Rows)
		{
			string text4 = row4.Field<Guid>("ASSN_UID").ToString(null, CultureInfo.InvariantCulture);
			int num2 = row4.Field<short>("TASK_OUTLINE_LEVEL");
			Guid guid3 = ((num2 > 1) ? row4.Field<Guid>("TASK_PARENT_UID") : row4.Field<Guid>("PROJ_UID"));
			string value = row4.Field<Guid>("PROJ_UID").ToString(null, CultureInfo.InvariantCulture);
			string taskName = GetTaskName(row4, "TASK_BASE_NAME");
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2["validationType"] = 1.ToString(CultureInfo.InvariantCulture);
			dictionary2["projName"] = row4.Field<string>("PROJ_NAME");
			dictionary2["projUid"] = value;
			dictionary2["assnUid"] = text4;
			dictionary2["taskUid"] = row4.Field<Guid>("TASK_UID").ToString(null, CultureInfo.InvariantCulture);
			dictionary2["taskName"] = taskName;
			string text5 = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("TIMESHEET_ADD_TASK_FORMAT"), new object[2]
			{
				row4.Field<int>("TASK_WINPROJ_UNIQUE_ID"),
				taskName
			});
			model.Insert(text5, text5, text4, guid3.ToString(null, CultureInfo.InvariantCulture), dictionary2);
		}
		List<KeyValuePair<string, TreePickerModelNode>> enumerable = (from node in model.Dict
			where !node.Value.Node.HasChildren && (node.Value.Node.NamedProperties == null || !node.Value.Node.NamedProperties.Any())
			select (node)).ToList();
		enumerable.Apply(delegate(KeyValuePair<string, TreePickerModelNode> node)
		{
			model.Dict[node.Value.Node.ParentId].Children.Remove(node.Value);
			model.Dict.Remove(node.Key);
		});
		return model.SerializeModelWithMaxJsonLength(160000000);
	}

	private static string GetTaskName(DataRow assnRow, string fieldName)
	{
		string text = (assnRow.IsNull(fieldName) ? string.Empty : ((string)assnRow[fieldName]));
		if (string.IsNullOrEmpty(text))
		{
			text = PJUtility.GetLocalizedString("WEBPARTS_TASKPART_UNNAMEDTASK_LBL");
		}
		return text;
	}
}
