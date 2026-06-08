using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WorkflowStagesPage : PJWebPage
{
	private class PDPInfo : IComparable<PDPInfo>
	{
		private string name;

		private int position;

		public string Name => name;

		public int Position => position;

		public PDPInfo(string n, int p)
		{
			name = n;
			position = p;
		}

		public int CompareTo(PDPInfo PI)
		{
			return position - PI.Position;
		}
	}

	protected JSGrid stagesGrid;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idStageUID;

	protected Toolbar idToolbar;

	protected ToolbarButton btnNewStage;

	protected ToolbarButton btnDeleteStages;

	protected DataTable gridDataTable;

	private IDictionary<string, object> _initProperties;

	internal override ClientApi? JsApiType => ClientApi.WorkflowStages;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.WorkflowStages;
		}
	}

	public IDictionary<string, object> InitProperties
	{
		get
		{
			if (_initProperties == null)
			{
				_initProperties = new Dictionary<string, object>();
				_initProperties["PWASitePath"] = "";
				_initProperties["WebServiceName"] = "PWA.ASMX";
				_initProperties.Add("ServerInReadOnlyMode", base.PjContext != null && base.PjContext.IsReadOnly);
			}
			return _initProperties;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		idToolbar.PjContext = base.PjContext;
		btnNewStage.Toolbar = idToolbar;
		btnDeleteStages.Toolbar = idToolbar;
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_WORKFLOWSTAGES");
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack && idOperation.Value == "DeleteStage" && DeleteStage())
		{
			base.PjContext.RedirectPWAPage("Admin/WorkflowStages.aspx");
		}
		AddAccessKey();
		AddImages();
		PrepareDataSet();
		InitGrid();
		LogUserEngagement("WorkflowStages");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idOperation);
		AddClientIDReference(idStageUID);
		AddClientIDReference((Control)(object)stagesGrid);
	}

	public void AddAccessKey()
	{
		btnNewStage.AccessKey = "N";
		btnDeleteStages.AccessKey = "D";
	}

	public void AddImages()
	{
		btnNewStage.Image = PJUtility.PWAImagePath("newitem.gif");
		btnDeleteStages.Image = PJUtility.PWAImagePath("delete.gif");
	}

	private void PrepareDataSet()
	{
		WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadWorkflowStageList();
		char c = base.PjContext.PSI.AdminWebService.ReadServerListSeparator();
		string separator = c + " ";
		gridDataTable = new DataTable();
		gridDataTable.Locale = CultureInfo.InvariantCulture;
		gridDataTable.Columns.Add(new DataColumn("UID", typeof(Guid)));
		gridDataTable.Columns.Add(new DataColumn("NAME", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("PHASE_NAME", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("DESCRIPTION", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("PDPS", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("REQUIRED_CFS", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("READONLY_CFS", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("STRATEGIC", typeof(string)));
		gridDataTable.Columns.Add(new DataColumn("CHECKIN_REQUIRED", typeof(string)));
		gridDataTable.Columns["NAME"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_STAGES_COLUMN_TITLE");
		gridDataTable.Columns["DESCRIPTION"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_DESCRIPTION_COLUMN_TITLE");
		gridDataTable.Columns["PDPS"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_VISIBLE_PDPS_COLUMN_TITLE");
		gridDataTable.Columns["REQUIRED_CFS"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_REQUIRED_CFS_COLUMN_TITLE");
		gridDataTable.Columns["READONLY_CFS"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_READONLY_CFS_COLUMN_TITLE");
		gridDataTable.Columns["STRATEGIC"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_STRATEGIC_COLUMN_TITLE");
		gridDataTable.Columns["CHECKIN_REQUIRED"].Caption = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_CHECKIN_REQUIRED_COLUMN_TITLE");
		workflowDataSet.WorkflowStageCustomFields.DefaultView.Sort = "STAGE_UID";
		DataView defaultView = workflowDataSet.WorkflowStagePDPs.DefaultView;
		defaultView.Sort = "STAGE_UID";
		PDPListItem[] allPdpListItems = PDPListItem.GetAllPdpListItems(PJUtility.GetPDPListObject(base.PjContext));
		Dictionary<Guid, string> dictionary = allPdpListItems.ToDictionary((PDPListItem r) => r.UniqueId, (PDPListItem r) => r.DisplayName);
		foreach (WorkflowDataSet.WorkflowStageRow row in workflowDataSet.WorkflowStage.Rows)
		{
			string text2;
			string text3;
			string text4;
			string text = (text2 = (text3 = (text4 = string.Empty)));
			DataRowView[] array = workflowDataSet.WorkflowStageCustomFields.DefaultView.FindRows(new object[1] { row.STAGE_UID });
			if (array.Length > 0)
			{
				List<string> list = new List<string>(array.Length);
				List<string> list2 = new List<string>(array.Length);
				for (int num = 0; num < array.Length; num++)
				{
					WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = array[num].Row as WorkflowDataSet.WorkflowStageCustomFieldsRow;
					if (workflowStageCustomFieldsRow.REQUIRED)
					{
						list2.Add(workflowStageCustomFieldsRow.MD_PROP_NAME);
					}
					if (workflowStageCustomFieldsRow.READ_ONLY)
					{
						list.Add(workflowStageCustomFieldsRow.MD_PROP_NAME);
					}
				}
				list.Sort();
				list2.Sort();
				text2 = string.Join(separator, list.ToArray());
				text3 = string.Join(separator, list2.ToArray());
			}
			array = defaultView.FindRows(new object[1] { row.STAGE_UID });
			if (array.Length > 0)
			{
				List<PDPInfo> list3 = new List<PDPInfo>(array.Length);
				DataRowView[] array2 = array;
				foreach (DataRowView dataRowView in array2)
				{
					if (!dictionary.TryGetValue((Guid)dataRowView["PDP_UID"], out var value))
					{
						value = dataRowView["PDP_NAME"].ToString();
					}
					list3.Add(new PDPInfo(value, Convert.ToInt32(dataRowView["PDP_POSITION"])));
				}
				list3.Sort();
				string[] array3 = new string[array.Length];
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					array3[num3] = list3[num3].Name;
				}
				text = string.Join(separator, array3);
			}
			WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow = workflowDataSet.WorkflowStageStrategicImpact.FindBySTAGE_UID(row.STAGE_UID);
			if (workflowStageStrategicImpactRow != null)
			{
				switch (workflowStageStrategicImpactRow.BEHAVIOR)
				{
				case 0:
					text4 = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_STRATEGIC_IMPACT_SECTION_RADIO_GROUP_OPTION1");
					break;
				case 1:
					text4 = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_STRATEGIC_IMPACT_SECTION_RADIO_GROUP_OPTION2");
					break;
				case 2:
					text4 = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_STRATEGIC_IMPACT_SECTION_RADIO_GROUP_OPTION3");
					break;
				}
			}
			gridDataTable.Rows.Add(row.STAGE_UID, row.STAGE_NAME, row.PHASE_NAME, row.IsSTAGE_DESCRIPTIONNull() ? string.Empty : row.STAGE_DESCRIPTION, text, text3, text2, text4, row.CHECKIN_REQUIRED ? PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_CHECKIN_REQUIRED_COLUMN_VALUE_YES") : PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_CHECKIN_REQUIRED_COLUMN_VALUE_NO"));
		}
	}

	private void InitGrid()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_0120: Expected O, but got Unknown
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.core.js"), false);
		stagesGrid.JSControllerClassName = "PJ.JSStagesGrid";
		WorkflowStagesGridFields workflowStagesGridFields = new WorkflowStagesGridFields();
		GridSerializer val = new GridSerializer((SerializeMode)0, gridDataTable, "UID", new FieldOrderCollection((IEnumerable<string>)new string[2] { "PHASE_NAME", "NAME" }), (IEnumerable<GridField>)workflowStagesGridFields.GetGridFields(base.PjContext, gridDataTable), (IEnumerable<GridColumn>)workflowStagesGridFields.GetGridColumns(gridDataTable));
		gridDataTable.Columns.Add(val.GridRowStyleIdColumnName, typeof(object));
		GroupingUtilities.RegisterGroupingGridRowStyles(base.PjContext.PSI.PWAWebService.AdminGetGroupSettingsForGridTyped(), Admin.GenericGroupSchemeUid, val);
		string[] obj = new string[1] { "PHASE_NAME" };
		bool[] array = new bool[1];
		val.EnableGrouping(new FieldOrderCollection((IEnumerable<string>)obj, (IEnumerable<bool>)array), GroupingUtilities.GetGroupingGridRowStyleIds(Admin.GenericGroupSchemeUid), (IEnumerable<object>)null, new PopulateGroupingRows(PopulateGroupingRows), "NAME", true);
		stagesGrid.GridDataSerializer = val;
		stagesGrid.JsInitObject = InitProperties;
	}

	private void PopulateGroupingRows(IEnumerable<GroupingNode> nodes)
	{
		foreach (GroupingNode node in nodes)
		{
			GroupBy val = node.Criteria[node.Criteria.Count - 1];
			string text = Convert.ToString(val.DataValue, CultureInfo.InvariantCulture);
			((HierarchyNode)node).Row["NAME"] = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_PAGE_GRID_PHASE_NAME_COLUMN_TITLE"), new object[1] { text });
		}
	}

	protected bool DeleteStage()
	{
		bool toReturn = false;
		base.PjContext.TryPSITag(914526u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			string[] array = idStageUID.Value.Split(',');
			Guid[] array2 = new Guid[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array2[i];
				reference = new Guid(array[i]);
			}
			psi.WorkflowWebService.DeleteWorkflowStages(array2);
			toReturn = true;
		}, delegate(PSI psi, PSClientError errors)
		{
			toReturn = false;
			SetPageErrorHeader(PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_ERROR_TITLE"));
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					switch (allErrors[i].ErrId)
					{
					case PSErrorID.GeneralItemDoesNotExist:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_ERROR_WORKFLOW_STAGE_DOES_NOT_EXIST"));
						break;
					case PSErrorID.WorkflowStagesCannotDeleteStage:
						AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_ERROR_WORKFLOW_STAGE_CANNOT_DELETE"));
						break;
					case PSErrorID.WorkflowStagesProjectsInStage:
						AddPageError(string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGES_ERROR_STAGE_HAS_PROJECTS_CANNOT_DELETE"), new object[1] { allErrors[i].ErrorAttributes[0] }));
						break;
					default:
						AddPageError(PJUtility.GetLocalizedString("SHARED_UNKNOWN_ERROR"));
						break;
					}
				}
			}
		}, () => false);
		return toReturn;
	}
}
