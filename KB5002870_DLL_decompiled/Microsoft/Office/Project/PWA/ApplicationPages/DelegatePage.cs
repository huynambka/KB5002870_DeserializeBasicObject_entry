using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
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
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class DelegatePage : PJWebPage
{
	protected TextConvBox dtStart;

	protected DatePickerLink dtStartPicker;

	protected HtmlTextArea txtComments;

	protected PWAButton BtnSubmitTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnSubmitBottom;

	protected PWAButton BtnCancelBottom;

	protected JSGrid TaskGrid;

	protected HtmlInputHidden hdnTaskGridChanges;

	protected HtmlInputHidden hdnTaskGridSortState;

	private IDictionary<Type, ConversionType> ConvTypeMap = new Dictionary<Type, ConversionType>
	{
		{
			typeof(string),
			ConversionType.String
		},
		{
			typeof(Guid),
			ConversionType.String
		},
		{
			typeof(object),
			ConversionType.String
		},
		{
			typeof(DateTime),
			ConversionType.Date
		}
	};

	protected Guid projGuid = Guid.Empty;

	protected Guid assnGuid = Guid.Empty;

	protected Guid resGuid = Guid.Empty;

	protected DelegationFilterType curMode = DelegationFilterType.MyAssignments;

	protected DelegationDataSet ds;

	protected List<Guid> selectedUids;

	protected bool fSubmit;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Delegate;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (((Page)(object)this).Request.QueryString["ProjID"] != null)
		{
			curMode = DelegationFilterType.Project;
			projGuid = new Guid(((Page)(object)this).Request.QueryString["ProjID"].ToString());
		}
		if (((Page)(object)this).Request.QueryString["AssnID"] != null)
		{
			curMode = DelegationFilterType.SingleAssignment;
			assnGuid = new Guid(((Page)(object)this).Request.QueryString["AssnID"].ToString());
		}
		selectedUids = new List<Guid>();
		string text = ((Page)(object)this).Request.Form.Get("selectedUids");
		if (!string.IsNullOrEmpty(text))
		{
			GuidListParser guidListParser = new GuidListParser(text, int.MaxValue);
			while (guidListParser.MoveNext())
			{
				selectedUids.Add(guidListParser.Current);
			}
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_DELEGATE");
		FillDataSet();
		if (ds != null && ds.DelegatableAssignments.Rows.Count == 0)
		{
			DisableUI();
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SetupStartDate();
		}
		InitJSGrid();
		RegisterControls();
		((Control)(object)this).Page.DataBind();
		LogUserEngagement("Delegate");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		if (fSubmit && ((Control)(object)this).Page.IsValid)
		{
			Submit();
		}
	}

	private void RegisterControls()
	{
		AddClientIDReference(dtStart);
		AddClientIDReference(txtComments);
		AddClientIDReference(BtnSubmitTop);
		AddClientIDReference(BtnCancelTop);
		AddClientIDReference(BtnSubmitBottom);
		AddClientIDReference(BtnCancelBottom);
		AddClientIDReference(hdnTaskGridChanges);
		AddClientIDReference(hdnTaskGridSortState);
	}

	private void FillDataSet()
	{
		Guid empty = Guid.Empty;
		switch (curMode)
		{
		case DelegationFilterType.Project:
			empty = projGuid;
			break;
		case DelegationFilterType.SingleAssignment:
			empty = assnGuid;
			break;
		}
		ds = base.PjContext.PSI.StatusingWebService.ReadAssignmentsForDelegation(curMode, empty);
		if (ds == null || selectedUids.Count <= 0)
		{
			return;
		}
		ds.DelegatableAssignments.Rows.OfType<DelegationDataSet.DelegatableAssignmentsRow>().Apply(delegate(DelegationDataSet.DelegatableAssignmentsRow dr)
		{
			if (!selectedUids.Contains(dr.ASSN_UID))
			{
				dr.Delete();
			}
		});
		ds.AcceptChanges();
	}

	private void DisableUI()
	{
		SetPageErrorHeader(PJUtility.GetLocalizedString("STATUSING_DELEGATE_NOASSNFOUND_ERR_HEADER"));
		AddPageError(PJUtility.GetLocalizedString("STATUSING_DELEGATE_NOASSNFOUND_ERR"));
		BtnSubmitTop.Enabled = false;
		BtnSubmitBottom.Enabled = false;
		dtStart.Enabled = false;
		dtStartPicker.Visible = false;
		txtComments.Disabled = true;
	}

	private void SetupStartDate()
	{
		if (ds.DelegatableAssignments.Rows.Count == 1)
		{
			dtStart.DataSource = ds.DelegatableAssignments.Rows[0].GetValue<DateTime>("ASSN_START_DATE");
		}
		else if (ds.DelegatableAssignments.Rows.Count > 1)
		{
			var anon = (from dr in ds.DelegatableAssignments.Rows.OfType<DelegationDataSet.DelegatableAssignmentsRow>()
				select new
				{
					StartDate = dr.ASSN_START_DATE
				} into dr
				orderby dr.StartDate
				select dr).First();
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			dtStart.DataSource = ((anon.StartDate < todaysLocalDate) ? todaysLocalDate : anon.StartDate);
		}
		else
		{
			dtStart.DataSource = PJUtility.GetTodaysLocalDate();
		}
	}

	private void InitJSGrid()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0134: Expected O, but got Unknown
		KeyValuePair<string, bool> jsGridSortState = GetJsGridSortState();
		DataTable dataTable = BuildJsGridDataSource();
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.teammembers.js"), false);
		TaskGrid.JSControllerClassName = "PJ.TaskGridSatellite";
		TaskGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dataTable, "ASSN_UID", new FieldOrderCollection((IEnumerable<string>)new string[1] { jsGridSortState.Key }, (IEnumerable<bool>)new bool[1] { jsGridSortState.Value }), (IEnumerable<GridField>)GetGridFields(dataTable), (IEnumerable<GridColumn>)GetGridColumns(dataTable));
		dataTable.Columns.Add(TaskGrid.GridDataSerializer.GridRowStyleIdColumnName, typeof(object));
		GroupingUtilities.RegisterGroupingGridRowStyles(base.PjContext.PSI.PWAWebService.AdminGetGroupSettingsForGridTyped(), Admin.GenericGroupSchemeUid, TaskGrid.GridDataSerializer);
		TaskGrid.GridDataSerializer.EnableGrouping(new FieldOrderCollection((IEnumerable<string>)new string[1] { "PROJ_UID" }), GroupingUtilities.GetGroupingGridRowStyleIds(Admin.GenericGroupSchemeUid), (IEnumerable<object>)null, new PopulateGroupingRows(PopulateGroupingRows), "TASK_NAME", true);
		AddAssignableResourcesPropTypes();
		TaskGrid.JsInitObject = new Dictionary<string, object>
		{
			{ "PWASitePath", "" },
			{ "WebServiceName", "PWA.ASMX" },
			{
				"ServerInReadOnlyMode",
				base.PjContext != null && base.PjContext.IsReadOnly
			}
		};
	}

	private KeyValuePair<string, bool> GetJsGridSortState()
	{
		KeyValuePair<string, bool> result;
		if (string.IsNullOrEmpty(hdnTaskGridSortState.Value))
		{
			result = new KeyValuePair<string, bool>("TASK_NAME", value: false);
		}
		else
		{
			string[] array = hdnTaskGridSortState.Value.Split(',');
			result = new KeyValuePair<string, bool>(array[0], Convert.ToBoolean(array[1]));
		}
		return result;
	}

	private DataTable BuildJsGridDataSource()
	{
		DataTable dataTable = ds.DelegatableAssignments.Copy();
		dataTable.Constraints.Clear();
		dataTable.Columns["TASK_NAME"].Caption = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_TASKNAME");
		dataTable.Columns["ASSN_START_DATE"].Caption = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_START");
		dataTable.Columns["ASSN_FINISH_DATE"].Caption = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_FINISH");
		dataTable.Columns["RES_NAME"].Caption = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_CURRENTRES");
		dataTable.Columns["NewRes"].Caption = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_REASSIGNTO");
		UpdateNewResField(dataTable);
		return dataTable;
	}

	private void UpdateNewResField(DataTable dtDelegations)
	{
		dtDelegations.Rows.OfType<DelegationDataSet.DelegatableAssignmentsRow>().Apply(delegate(DelegationDataSet.DelegatableAssignmentsRow dr)
		{
			if (dr.IsNewResNull())
			{
				dr.NewRes = Guid.Empty;
			}
		});
		if (((Page)(object)this).IsPostBack)
		{
			ApplyCurrentChanges(dtDelegations);
		}
	}

	private void ApplyCurrentChanges(DataTable dtDelegations)
	{
		IDictionary<Guid, Guid> CurrentDelegations = SerializerHelpers.DeserializeDictionary<Guid, Guid>(hdnTaskGridChanges.Value);
		(from dr in dtDelegations.Rows.OfType<DelegationDataSet.DelegatableAssignmentsRow>()
			where CurrentDelegations.Keys.Contains(dr.ASSN_UID)
			select dr).Apply(delegate(DelegationDataSet.DelegatableAssignmentsRow dr)
		{
			dr.NewRes = CurrentDelegations[dr.ASSN_UID];
		});
	}

	private void AddAssignableResourcesPropTypes()
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		Dictionary<Guid, Dictionary<Guid, string>> dictionary = (from row in ds.TeamMembers.Rows.OfType<DataRow>()
			group row by row.Field<Guid>("PROJ_UID")).ToDictionary((IGrouping<Guid, DataRow> group) => group.Key, (IGrouping<Guid, DataRow> group) => group.ToDictionary((DataRow row) => row.Field<Guid>("RES_UID"), (DataRow row) => row.Field<string>("RES_NAME")));
		foreach (KeyValuePair<Guid, Dictionary<Guid, string>> item in dictionary)
		{
			string assignableResourcesPropTypeName = GetAssignableResourcesPropTypeName(item.Key);
			List<LookupTypeItem> list = ((IEnumerable<KeyValuePair<Guid, string>>)item.Value).Select((Func<KeyValuePair<Guid, string>, LookupTypeItem>)((KeyValuePair<Guid, string> entry) => new LookupTypeItem((object)entry.Key, entry.Value))).OrderBy((LookupTypeItem lui) => lui.LocalString, StringComparer.CurrentCulture).ToList();
			list.Insert(0, new LookupTypeItem((object)Guid.Empty, PJUtility.GetLocalizedString("STATUSING_DELEGATE_SELECT_RESOURCE_TEXT")));
			GridSerializer gridDataSerializer = TaskGrid.GridDataSerializer;
			LookupTypeInfo val = new LookupTypeInfo(assignableResourcesPropTypeName, (IEnumerable<LookupTypeItem>)list);
			val.ShowImage = false;
			val.ShowText = true;
			val.LimitToList = true;
			gridDataSerializer.RegisterPropLookupType(val);
		}
		List<LookupTypeItem> list2 = ds.TeamMembers.Rows.OfType<DataRow>().Select((Func<DataRow, LookupTypeItem>)((DataRow row) => new LookupTypeItem((object)row.Field<Guid>("RES_UID"), row.Field<string>("RES_NAME")))).ToList();
		list2.Insert(0, new LookupTypeItem((object)Guid.Empty, PJUtility.GetLocalizedString("STATUSING_DELEGATE_SELECT_RESOURCE_TEXT")));
		GridSerializer gridDataSerializer2 = TaskGrid.GridDataSerializer;
		LookupTypeInfo val2 = new LookupTypeInfo("Team_All", (IEnumerable<LookupTypeItem>)list2);
		val2.ShowImage = false;
		val2.ShowText = true;
		val2.LimitToList = true;
		gridDataSerializer2.RegisterPropLookupType(val2);
	}

	private static string GetAssignableResourcesPropTypeName(Guid projectUid)
	{
		return "Team_" + projectUid.ToString("d", CultureInfo.InvariantCulture);
	}

	private IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		GridColumn val = new GridColumn();
		val.FieldKey = "TASK_NAME";
		((BaseGridColumn)val).Name = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_TASKNAME");
		val.IsSortable = true;
		val.IsHidable = false;
		((BaseGridColumn)val).Width = 350;
		list.Add(val);
		GridColumn val2 = new GridColumn();
		val2.FieldKey = "RES_NAME";
		((BaseGridColumn)val2).Name = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_CURRENTRES");
		val2.IsSortable = true;
		val2.IsHidable = false;
		((BaseGridColumn)val2).Width = 300;
		list.Add(val2);
		GridColumn val3 = new GridColumn();
		val3.FieldKey = "NewRes";
		((BaseGridColumn)val3).Name = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_REASSIGNTO");
		val3.IsHidable = false;
		((BaseGridColumn)val3).Width = 300;
		list.Add(val3);
		GridColumn val4 = new GridColumn();
		val4.FieldKey = "ASSN_START_DATE";
		((BaseGridColumn)val4).Name = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_START");
		val4.IsSortable = true;
		val4.IsHidable = false;
		((BaseGridColumn)val4).Width = 150;
		list.Add(val4);
		GridColumn val5 = new GridColumn();
		val5.FieldKey = "ASSN_FINISH_DATE";
		((BaseGridColumn)val5).Name = PJUtility.GetLocalizedString("STATUSING_DELEGATE_GRID_FINISH");
		val5.IsSortable = true;
		val5.IsHidable = false;
		((BaseGridColumn)val5).Width = 150;
		list.Add(val5);
		return list;
	}

	private IList<GridField> GetGridFields(DataTable table)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		TextConverter tc = new TextConverter(base.PjContext);
		List<GridField> list = new List<GridField>();
		foreach (DataColumn column in table.Columns)
		{
			ValueLocalizer val = null;
			GridField field = new GridField();
			field.FieldKey = column.ColumnName;
			field.SerializeDataValue = true;
			if (column.ColumnName.Equals("NewRes"))
			{
				field.EditMode = (EditMode)1;
				field.PropertyTypeId = "Team_All";
			}
			else
			{
				field.EditMode = (EditMode)0;
				field.PropertyTypeId = ConvTypeMap[column.DataType].ToString();
				field.SerializeLocalizedValue = true;
				GridField obj = field;
				if (val == null)
				{
					val = (ValueLocalizer)delegate(DataRow row, object toConvert)
					{
						ConversionType conversionType = ConvTypeMap[table.Columns[field.FieldKey].DataType];
						return (conversionType != ConversionType.Date) ? tc.ToString(conversionType, toConvert) : tc.ToString(conversionType, 1, toConvert);
					};
				}
				obj.Localizer = val;
			}
			list.Add(field);
		}
		return list;
	}

	private void PopulateGroupingRows(IEnumerable<GroupingNode> nodes)
	{
		foreach (GroupingNode node in nodes)
		{
			((HierarchyNode)node).Row["TASK_NAME"] = ((HierarchyNode)node).Children[0].Row["PROJ_NAME"];
		}
	}

	protected void Submit()
	{
		ApplyCurrentChanges(ds.DelegatableAssignments);
		if (ds.HasChanges())
		{
			DelegationDataSet changes = ds.GetChanges() as DelegationDataSet;
			ds.AcceptChanges();
			base.PjContext.TryPSITag(1091664u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				psi.StatusingWebService.DelegateAssignments(changes, (DateTime)dtStart.DataSource, txtComments.InnerText);
				LeavePage();
			}, delegate(PSI psi, PSClientError err)
			{
				SetPageErrorHeader(PJUtility.GetLocalizedString("STATUSING_DELEGATE_ERRTEXT"));
				AddPageError(err);
			}, () => false);
		}
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (e.CommandName == "Cancel")
		{
			LeavePage();
		}
		if (e.CommandName == "Submit")
		{
			fSubmit = true;
		}
	}
}
