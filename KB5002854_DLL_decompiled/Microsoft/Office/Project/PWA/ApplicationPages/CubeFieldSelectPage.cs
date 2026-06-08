using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CubeFieldSelectPage : PJWebPage
{
	private class GroupMeasureDescription
	{
		private int m_id;

		private HtmlInputCheckBox m_check;

		private string m_resId;

		internal int ID => m_id;

		internal HtmlInputCheckBox CheckBox => m_check;

		internal string IDS => m_resId;

		public GroupMeasureDescription(int id, HtmlInputCheckBox checkBox, string resID)
		{
			m_id = id;
			m_check = checkBox;
			m_resId = resID;
		}
	}

	private class CubeFieldSelectCallback : PJServerCallBack
	{
		private struct CubeFieldSelectForm
		{
			public Guid[] Dim_Project_PropUID_Add;

			public Guid[] Dim_Project_PropUID_Del;

			public Guid[] Dim_Resource_PropUID_Add;

			public Guid[] Dim_Resource_PropUID_Del;

			public Guid[] Dim_Task_PropUID_Add;

			public Guid[] Dim_Task_PropUID_Del;

			public Guid[] Dim_Assignment_PropUID_Add;

			public Guid[] Dim_Assignment_PropUID_Del;

			public Guid[] Measure_Project_PropUID_Add;

			public Guid[] Measure_Project_PropUID_Del;

			public Guid[] Measure_Resource_PropUID_Add;

			public Guid[] Measure_Resource_PropUID_Del;

			public Guid[] Measure_Task_PropUID_Add;

			public Guid[] Measure_Task_PropUID_Del;

			public Guid[] Measure_Assignment_PropUID_Add;

			public Guid[] Measure_Assignment_PropUID_Del;
		}

		protected override void ProcessRequest()
		{
			try
			{
				CubeFieldSelectForm cubeFieldSelectForm = new CubeFieldSelectForm
				{
					Dim_Project_PropUID_Add = null,
					Dim_Project_PropUID_Del = null,
					Dim_Resource_PropUID_Add = null,
					Dim_Resource_PropUID_Del = null,
					Dim_Task_PropUID_Add = null,
					Dim_Task_PropUID_Del = null,
					Dim_Assignment_PropUID_Add = null,
					Dim_Assignment_PropUID_Del = null
				};
				string inputAsString = GetInputAsString("OlapCubeSettingGuid");
				Guid guid = new Guid(inputAsString);
				CubeSettingsDataSet cubeSettingsDataSet = ((!base.PjContext.IsCentralAdmin) ? base.PjContext.PSI.CubeAdminWebService.ReadOlapDatabaseSetting(guid) : base.PjContext.InProc.CubeAdmin.ElevatedReadOlapDatabaseSetting(guid));
				CubeSettingsDataSet.CalculatedMembersDataTable calculatedMembers = cubeSettingsDataSet.CalculatedMembers;
				UpdateCalculatedMeasureInfo(calculatedMembers, "Project_MemberChangeList", OlapCubeType.ProjectNonTimephasedCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Resource_MemberChangeList", OlapCubeType.ResourceNonTimephasedCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "ResourceTP_MemberChangeList", OlapCubeType.ResourceTimephasedCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Task_MemberChangeList", OlapCubeType.TaskNonTimephasedCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Assignment_MemberChangeList", OlapCubeType.AssignmentNonTimephasedCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "AssignmentTP_MemberChangeList", OlapCubeType.AssignmentTimephasedCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Timesheet_MemberChangeList", OlapCubeType.TimesheetCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "EPMTimesheet_MemberChangeList", OlapCubeType.EpmTimesheetCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Issues_MemberChangeList", OlapCubeType.WssIssueCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Risks_MemberChangeList", OlapCubeType.WssRiskCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "Deliverables_MemberChangeList", OlapCubeType.WssDeliverableCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "MSP_Portfolio_Analyzer_MemberChangeList", OlapCubeType.PortfolioAnalyzerVirtualCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "MSP_Project_Timesheet_MemberChangeList", OlapCubeType.TimesheetVirtualCube);
				UpdateCalculatedMeasureInfo(calculatedMembers, "MSP_Project_WSS_MemberChangeList", OlapCubeType.WssVirtualCube);
				FillInFiledSelection(ref cubeFieldSelectForm.Dim_Project_PropUID_Add, ref cubeFieldSelectForm.Dim_Project_PropUID_Del, "Dim_Project_PropUID_Add", "Dim_Project_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Dim_Resource_PropUID_Add, ref cubeFieldSelectForm.Dim_Resource_PropUID_Del, "Dim_Resource_PropUID_Add", "Dim_Resource_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Dim_Task_PropUID_Add, ref cubeFieldSelectForm.Dim_Task_PropUID_Del, "Dim_Task_PropUID_Add", "Dim_Task_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Dim_Assignment_PropUID_Add, ref cubeFieldSelectForm.Dim_Assignment_PropUID_Del, "Dim_Assignment_PropUID_Add", "Dim_Assignment_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Measure_Project_PropUID_Add, ref cubeFieldSelectForm.Measure_Project_PropUID_Del, "Measure_Project_PropUID_Add", "Measure_Project_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Measure_Resource_PropUID_Add, ref cubeFieldSelectForm.Measure_Resource_PropUID_Del, "Measure_Resource_PropUID_Add", "Measure_Resource_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Measure_Task_PropUID_Add, ref cubeFieldSelectForm.Measure_Task_PropUID_Del, "Measure_Task_PropUID_Add", "Measure_Task_PropUID_Del");
				FillInFiledSelection(ref cubeFieldSelectForm.Measure_Assignment_PropUID_Add, ref cubeFieldSelectForm.Measure_Assignment_PropUID_Del, "Measure_Assignment_PropUID_Add", "Measure_Assignment_PropUID_Del");
				_ = guid == Guid.Empty;
				if (base.PjContext.IsCentralAdmin)
				{
					cubeSettingsDataSet = base.PjContext.InProc.PWA.ElevatedSetCubeFieldsSettingsFromListForMeasure(guid, cubeSettingsDataSet, cubeFieldSelectForm.Measure_Project_PropUID_Add, cubeFieldSelectForm.Measure_Project_PropUID_Del, cubeFieldSelectForm.Measure_Resource_PropUID_Add, cubeFieldSelectForm.Measure_Resource_PropUID_Del, cubeFieldSelectForm.Measure_Task_PropUID_Add, cubeFieldSelectForm.Measure_Task_PropUID_Del, cubeFieldSelectForm.Measure_Assignment_PropUID_Add, cubeFieldSelectForm.Measure_Assignment_PropUID_Del);
					cubeSettingsDataSet = base.PjContext.InProc.PWA.ElevatedSetCubeFieldsSettingsFromListForDimension(guid, cubeSettingsDataSet, cubeFieldSelectForm.Dim_Project_PropUID_Add, cubeFieldSelectForm.Dim_Project_PropUID_Del, cubeFieldSelectForm.Dim_Resource_PropUID_Add, cubeFieldSelectForm.Dim_Resource_PropUID_Del, cubeFieldSelectForm.Dim_Task_PropUID_Add, cubeFieldSelectForm.Dim_Task_PropUID_Del, cubeFieldSelectForm.Dim_Assignment_PropUID_Add, cubeFieldSelectForm.Dim_Assignment_PropUID_Del);
				}
				else
				{
					cubeSettingsDataSet = base.PjContext.PSI.PWAWebService.SetCubeFieldsSettingsFromListForMeasure(guid, cubeSettingsDataSet, cubeFieldSelectForm.Measure_Project_PropUID_Add, cubeFieldSelectForm.Measure_Project_PropUID_Del, cubeFieldSelectForm.Measure_Resource_PropUID_Add, cubeFieldSelectForm.Measure_Resource_PropUID_Del, cubeFieldSelectForm.Measure_Task_PropUID_Add, cubeFieldSelectForm.Measure_Task_PropUID_Del, cubeFieldSelectForm.Measure_Assignment_PropUID_Add, cubeFieldSelectForm.Measure_Assignment_PropUID_Del);
					cubeSettingsDataSet = base.PjContext.PSI.PWAWebService.SetCubeFieldsSettingsFromListForDimension(guid, cubeSettingsDataSet, cubeFieldSelectForm.Dim_Project_PropUID_Add, cubeFieldSelectForm.Dim_Project_PropUID_Del, cubeFieldSelectForm.Dim_Resource_PropUID_Add, cubeFieldSelectForm.Dim_Resource_PropUID_Del, cubeFieldSelectForm.Dim_Task_PropUID_Add, cubeFieldSelectForm.Dim_Task_PropUID_Del, cubeFieldSelectForm.Dim_Assignment_PropUID_Add, cubeFieldSelectForm.Dim_Assignment_PropUID_Del);
				}
				cubeSettingsDataSet = SetIntrinsicFieldsSelection(guid, cubeSettingsDataSet);
				string inputAsString2 = GetInputAsString("InactiveTasks");
				cubeSettingsDataSet.CubeSettings[0].WADMIN_IS_INACTIVETASKS_ENABLED = inputAsString2 == "true";
				if (base.PjContext.IsCentralAdmin)
				{
					base.PjContext.InProc.CubeAdmin.ElevatedUpdateOlapDatabaseSettings(guid, cubeSettingsDataSet);
				}
				else
				{
					base.PjContext.PSI.CubeAdminWebService.UpdateOlapDatabaseSettings(guid, cubeSettingsDataSet);
				}
			}
			catch (Exception ex)
			{
				base.Error = -1;
				base.Message = ex.Message;
			}
		}

		private void UpdateCalculatedMeasureInfo(CubeSettingsDataSet.CalculatedMembersDataTable dt, string changelistName, OlapCubeType cubeType)
		{
			string inputAsString = GetInputAsString(changelistName);
			inputAsString = decodeURI(inputAsString);
			XmlDocument xmlDocument = new XmlDocument();
			if (string.IsNullOrEmpty(inputAsString))
			{
				inputAsString = "<ChangeList />";
			}
			using (XmlReader reader = XmlReader.Create(new StringReader(inputAsString)))
			{
				xmlDocument.Load(reader);
			}
			Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
			XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes("/ChangeList/Add");
			XmlNodeList xmlNodeList2 = xmlDocument.DocumentElement.SelectNodes("/ChangeList/Delete");
			XmlNodeList xmlNodeList3 = xmlDocument.DocumentElement.SelectNodes("/ChangeList/Change");
			foreach (XmlElement item in xmlNodeList)
			{
				string attribute = item.GetAttribute("Row");
				Guid guid = PSUtility.NewSequentialUid();
				CubeSettingsDataSet.CalculatedMembersRow calculatedMembersRow = dt.NewCalculatedMembersRow();
				calculatedMembersRow.UID = guid;
				calculatedMembersRow.CubeID = (int)cubeType;
				calculatedMembersRow.MemberName = string.Empty;
				calculatedMembersRow.MemberDefinition = string.Empty;
				calculatedMembersRow.IsEnabled = true;
				dt.AddCalculatedMembersRow(calculatedMembersRow);
				dictionary.Add(attribute, guid);
			}
			foreach (XmlElement item2 in xmlNodeList2)
			{
				Guid uID = new Guid(item2.GetAttribute("Row"));
				CubeSettingsDataSet.CalculatedMembersRow calculatedMembersRow2 = dt.FindByUID(uID);
				calculatedMembersRow2.Delete();
			}
			foreach (XmlElement item3 in xmlNodeList3)
			{
				string attribute2 = item3.GetAttribute("Column");
				string attribute3 = item3.GetAttribute("Row");
				string attribute4 = item3.GetAttribute("Value");
				Guid uID2 = (dictionary.ContainsKey(attribute3) ? dictionary[attribute3] : new Guid(attribute3));
				CubeSettingsDataSet.CalculatedMembersRow calculatedMembersRow3 = dt.FindByUID(uID2);
				calculatedMembersRow3[attribute2] = attribute4;
			}
		}

		private void FillInFiledSelection(ref Guid[] rgAdd, ref Guid[] rgDel, string strAddName, string strDelName)
		{
			string[] stringArray = GetStringArray(strAddName, ',');
			string[] stringArray2 = GetStringArray(strDelName, ',');
			rgAdd = new Guid[stringArray.Length];
			for (int i = 0; i < stringArray.Length; i++)
			{
				ref Guid reference = ref rgAdd[i];
				reference = new Guid(stringArray[i]);
			}
			rgDel = new Guid[stringArray2.Length];
			for (int j = 0; j < stringArray2.Length; j++)
			{
				ref Guid reference2 = ref rgDel[j];
				reference2 = new Guid(stringArray2[j]);
			}
		}

		private string[] GetStringArray(string fldName, char sep)
		{
			string inputAsString = GetInputAsString(fldName);
			string[] array = ((inputAsString.Length > 0) ? inputAsString.Split(sep) : new string[0]);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = decodeURI(array[i]);
			}
			return array;
		}

		private CubeSettingsDataSet SetIntrinsicFieldsSelection(Guid olapDatabaseGuid, CubeSettingsDataSet cubeFieldSettingDS)
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			string inputAsString = GetInputAsString("UIGroupingSelection");
			List<BuiltInFieldsGroup> list = new List<BuiltInFieldsGroup>();
			try
			{
				string[] array = ((inputAsString.Length > 0) ? inputAsString.Split(',') : new string[0]);
				string[] array2 = array;
				foreach (string s in array2)
				{
					if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						list.Add((BuiltInFieldsGroup)result);
					}
				}
				BuiltInFieldsGroup[] array3 = new BuiltInFieldsGroup[list.Count];
				for (int j = 0; j < list.Count; j++)
				{
					array3[j] = list[j];
				}
				cubeFieldSettingDS = ((!base.PjContext.IsCentralAdmin) ? base.PjContext.PSI.PWAWebService.SetCubeFieldsSettingsFromListForGroupMeasure(olapDatabaseGuid, array3, cubeFieldSettingDS) : base.PjContext.InProc.PWA.ElevatedSetCubeFieldsSettingsFromListForGroupMeasure(olapDatabaseGuid, array3, cubeFieldSettingDS));
			}
			catch
			{
				throw new SPException(PJUtility.GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
			}
			return cubeFieldSettingDS;
		}

		private string decodeURI(string uriStr)
		{
			if (uriStr.Length <= 0)
			{
				return string.Empty;
			}
			return HttpUtility.UrlDecode(uriStr);
		}
	}

	protected PageProperty idPageProperty;

	protected HtmlInputCheckBox idSelectAll;

	protected HtmlInputCheckBox idChkBaseline;

	protected HtmlInputCheckBox idChkBaseline1;

	protected HtmlInputCheckBox idChkBaseline2;

	protected HtmlInputCheckBox idChkBaseline3;

	protected HtmlInputCheckBox idChkBaseline4;

	protected HtmlInputCheckBox idChkBaseline5;

	protected HtmlInputCheckBox idChkBaseline6;

	protected HtmlInputCheckBox idChkBaseline7;

	protected HtmlInputCheckBox idChkBaseline8;

	protected HtmlInputCheckBox idChkBaseline9;

	protected HtmlInputCheckBox idChkBaseline10;

	protected HtmlInputCheckBox idChkFieldCosts;

	protected HtmlInputCheckBox idChkFieldEarnedValue;

	protected HtmlInputCheckBox idChkFieldInactiveTasks;

	protected HtmlInputCheckBox idChkFieldWork;

	protected Toolbar idToolbar;

	protected ToolbarButton idAdd;

	protected ToolbarButton idDelete;

	private static List<GroupMeasureDescription> chkboxes = new List<GroupMeasureDescription>();

	private readonly string[] cubeEntityListStringIDs = new string[4] { "CUBEADMIN_FIELDSELECT_CubeEntityList_0", "CUBEADMIN_FIELDSELECT_CubeEntityList_1", "CUBEADMIN_FIELDSELECT_CubeEntityList_2", "CUBEADMIN_FIELDSELECT_CubeEntityList_3" };

	private readonly string[] cubeListNames = new string[14]
	{
		"CUBEADMIN_FIELDSELECT_CubeList_ProjectNonTimePhased", "CUBEADMIN_FIELDSELECT_CubeList_ResourceNonTimephased", "CUBEADMIN_FIELDSELECT_CubeList_ResourceTimephased", "CUBEADMIN_FIELDSELECT_CubeList_TaskNonTimephased", "CUBEADMIN_FIELDSELECT_CubeList_AssignmentNonTimephased", "CUBEADMIN_FIELDSELECT_CubeList_AssignmentTimephased", "CUBEADMIN_FIELDSELECT_CubeList_Timesheet", "CUBEADMIN_FIELDSELECT_CubeList_EPMTimesheet", "CUBEADMIN_FIELDSELECT_CubeList_Issues", "CUBEADMIN_FIELDSELECT_CubeList_Risks",
		"CUBEADMIN_FIELDSELECT_CubeList_Deliverables", "CUBEADMIN_FIELDSELECT_CubeList_MSP_Portfolio_Analyzer", "CUBEADMIN_FIELDSELECT_CubeList_MSP_Project_Timesheet", "CUBEADMIN_FIELDSELECT_CubeList_MSP_Project_WSS"
	};

	protected string g_operation;

	protected CubeSettingsDataSet cubeFieldSettingDS;

	protected DropDownList CubeOnCalMemberList;

	protected XmlGrid gridCalculatedMembers_Project;

	protected XmlGrid gridCalculatedMembers_Resource;

	protected XmlGrid gridCalculatedMembers_ResourceTP;

	protected XmlGrid gridCalculatedMembers_Task;

	protected XmlGrid gridCalculatedMembers_Assignment;

	protected XmlGrid gridCalculatedMembers_AssignmentTP;

	protected XmlGrid gridCalculatedMembers_timesheet;

	protected XmlGrid gridCalculatedMembers_epmTimesheet;

	protected XmlGrid gridCalculatedMembers_wssIssue;

	protected XmlGrid gridCalculatedMembers_wssRisk;

	protected XmlGrid gridCalculatedMembers_wssDeliverable;

	protected XmlGrid gridCalculatedMembers_portfolioAnalyzerVirtual;

	protected XmlGrid gridCalculatedMembers_timesheetVirtual;

	protected XmlGrid gridCalculatedMembers_wssVirtual;

	protected Guid olapDatabaseGuid;

	protected DropDownList EntityList_Dim;

	protected ItemSwapper idItemSwapperDimSection_Project;

	protected ItemSwapper idItemSwapperDimSection_Resource;

	protected ItemSwapper idItemSwapperDimSection_Task;

	protected ItemSwapper idItemSwapperDimSection_Assignment;

	protected DropDownList EntityList_Measure;

	protected ItemSwapper idItemSwapperMeasureSection_Project;

	protected ItemSwapper idItemSwapperMeasureSection_Resource;

	protected ItemSwapper idItemSwapperMeasureSection_Task;

	protected ItemSwapper idItemSwapperMeasureSection_Assignment;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CubeFieldSelect;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		idToolbar.PjContext = base.PjContext;
		idAdd.Toolbar = idToolbar;
		idDelete.Toolbar = idToolbar;
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CUBEFIELDSELECT");
		idAdd.AccessKey = "I";
		idDelete.AccessKey = "Z";
		idAdd.Image = PJUtility.PWAImagePath("InsertCalc.gif");
		idDelete.Image = PJUtility.PWAImagePath("DeleteCalc.gif");
		AddClientIDReferences();
		InitPage();
		if (!((Page)(object)this).IsPostBack)
		{
			InitCubeOnCalMemberList();
			InitEntityList_Dim(EntityList_Dim);
			InitEntityList_Dim(EntityList_Measure);
			InitCheckboxes();
		}
		if (cubeFieldSettingDS.CubeSettings.Count > 0)
		{
			idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("CUBEADMIN_FIELDSELECT_TITLE"), cubeFieldSettingDS.CubeSettings[0].WADMIN_CUBE_OLAP_SERVER, cubeFieldSettingDS.CubeSettings[0].WADMIN_CUBE_NAME);
			idChkFieldInactiveTasks.Checked = cubeFieldSettingDS.CubeSettings[0].WADMIN_IS_INACTIVETASKS_ENABLED;
		}
		else
		{
			idPageProperty.Title = string.Empty;
			idChkFieldInactiveTasks.Checked = false;
		}
		InitXmlGrid();
		InitBuiltInMeasures();
		InitidItemSwapperSection(idItemSwapperDimSection_Project, EpmCubeEntityType.Project, isMeasure: false);
		InitidItemSwapperSection(idItemSwapperDimSection_Resource, EpmCubeEntityType.Resource, isMeasure: false);
		InitidItemSwapperSection(idItemSwapperDimSection_Task, EpmCubeEntityType.Task, isMeasure: false);
		InitidItemSwapperSection(idItemSwapperDimSection_Assignment, EpmCubeEntityType.Assignment, isMeasure: false);
		InitidItemSwapperSection(idItemSwapperMeasureSection_Project, EpmCubeEntityType.Project, isMeasure: true);
		InitidItemSwapperSection(idItemSwapperMeasureSection_Resource, EpmCubeEntityType.Resource, isMeasure: true);
		InitidItemSwapperSection(idItemSwapperMeasureSection_Task, EpmCubeEntityType.Task, isMeasure: true);
		InitidItemSwapperSection(idItemSwapperMeasureSection_Assignment, EpmCubeEntityType.Assignment, isMeasure: true);
		AttachClientEventHandlers();
		LogUserEngagement("CubeFieldSelect");
	}

	protected void InitCheckboxes()
	{
		chkboxes.Clear();
		chkboxes.Add(new GroupMeasureDescription(0, idChkBaseline, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline"));
		chkboxes.Add(new GroupMeasureDescription(1, idChkBaseline1, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline1"));
		chkboxes.Add(new GroupMeasureDescription(2, idChkBaseline2, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline2"));
		chkboxes.Add(new GroupMeasureDescription(3, idChkBaseline3, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline3"));
		chkboxes.Add(new GroupMeasureDescription(4, idChkBaseline4, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline4"));
		chkboxes.Add(new GroupMeasureDescription(5, idChkBaseline5, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline5"));
		chkboxes.Add(new GroupMeasureDescription(6, idChkBaseline6, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline6"));
		chkboxes.Add(new GroupMeasureDescription(7, idChkBaseline7, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline7"));
		chkboxes.Add(new GroupMeasureDescription(8, idChkBaseline8, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline8"));
		chkboxes.Add(new GroupMeasureDescription(9, idChkBaseline9, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline9"));
		chkboxes.Add(new GroupMeasureDescription(10, idChkBaseline10, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Baseline10"));
		chkboxes.Add(new GroupMeasureDescription(11, idChkFieldCosts, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Costs"));
		chkboxes.Add(new GroupMeasureDescription(12, idChkFieldEarnedValue, "CUBEADMIN_FIELDSELECT_TITLE_Fields_EarnedValue"));
		chkboxes.Add(new GroupMeasureDescription(13, idChkFieldWork, "CUBEADMIN_FIELDSELECT_TITLE_Fields_Work"));
	}

	protected void InitPage()
	{
		olapDatabaseGuid = Guid.Empty;
		try
		{
			if (((Page)(object)this).IsPostBack)
			{
				cubeFieldSettingDS = ((Control)(object)this).ViewState["cubeFieldSettingDS"] as CubeSettingsDataSet;
				olapDatabaseGuid = (Guid)((Control)(object)this).ViewState["olapDatabaseGuid"];
				return;
			}
			string qS = GetQS("Action");
			if (string.IsNullOrEmpty(qS))
			{
				throw new ArgumentException("Invalid argument");
			}
			if (string.Compare(qS, "Set", StringComparison.OrdinalIgnoreCase) == 0)
			{
				string qS2 = GetQS("CubeDbUID");
				if (string.IsNullOrEmpty(qS2))
				{
					throw new ArgumentException("Invalid argument");
				}
				olapDatabaseGuid = new Guid(qS2);
				try
				{
					if (base.PjContext.IsCentralAdmin)
					{
						cubeFieldSettingDS = base.PjContext.InProc.CubeAdmin.ElevatedReadOlapDatabaseSetting(olapDatabaseGuid);
					}
					else
					{
						cubeFieldSettingDS = base.PjContext.PSI.CubeAdminWebService.ReadOlapDatabaseSetting(olapDatabaseGuid);
					}
				}
				catch (SoapException)
				{
					if (base.PjContext.IsCentralAdmin)
					{
						base.PjContext.RedirectPWAPage("CubeAdmin/CubeAnalysisAdmin.aspx?" + base.PjContext.SiteIdParameter);
					}
					else
					{
						base.PjContext.RedirectPWAPage("CubeAdmin/CubeAnalysisAdmin.aspx");
					}
				}
			}
			if (cubeFieldSettingDS != null)
			{
				((Control)(object)this).ViewState.Add("cubeFieldSettingDS", cubeFieldSettingDS);
				idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("CUBEADMIN_FIELDSELECT_TITLE"), cubeFieldSettingDS.CubeSettings[0].WADMIN_CUBE_OLAP_SERVER, cubeFieldSettingDS.CubeSettings[0].WADMIN_CUBE_NAME);
			}
			((Control)(object)this).ViewState.Add("olapDatabaseGuid", olapDatabaseGuid);
		}
		catch
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
			cubeFieldSettingDS = new CubeSettingsDataSet();
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(EntityList_Dim);
		AddClientIDReference(EntityList_Measure);
		AddClientIDReference(CubeOnCalMemberList);
	}

	private void AttachClientEventHandlers()
	{
		EntityList_Dim.Attributes.Add("OnChange", "OnEntityList_Dim()");
		EntityList_Measure.Attributes.Add("OnChange", "OnEntityList_Measure()");
		CubeOnCalMemberList.Attributes.Add("OnChange", "OnCubeOnCalMemberList()");
	}

	private void InitidItemSwapperSection(ItemSwapper idItemSwapper, EpmCubeEntityType selectedEntity, bool isMeasure)
	{
		idItemSwapper.ShowRemoveAllButton = true;
		idItemSwapper.ShowBetaUpDownButtons = false;
		idItemSwapper.ShowAlphaUpDownButtons = false;
		idItemSwapper.ShowRestoreAllButton = true;
		idItemSwapper.ListWidth = "15em";
		if (!isMeasure)
		{
			idItemSwapper.BetaListMaxItems = CubeUtility.GetMaxExtrinsicDimensions();
		}
		idItemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString(isMeasure ? "CBS_SELECT_ALPHA_LBL_MEASURE" : "CBS_SELECT_ALPHA_LBL_DIMENSION"));
		idItemSwapper.LblAlphaList.AccessKey = "B";
		idItemSwapper.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("CBS_SELECT_ALPHA_TOOLTIP");
		idItemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString(isMeasure ? "CBS_SELECT_BETA_LBL_MEASURE" : "CBS_SELECT_BETA_LBL_DIMENSION"));
		idItemSwapper.LblBetaList.AccessKey = "T";
		idItemSwapper.LblBetaList.ToolTip = PJUtility.GetLocalizedString("CBS_SELECT_BETA_TOOLTIP");
		idItemSwapper.BtnRestoreAll.InnerHtml = PJUtility.GetLocalizedString("CBS_SELECT_RESTOREALL_LBL");
		idItemSwapper.BtnRestoreAll.Attributes.Add("accesskey", "L");
		idItemSwapper.BtnRestoreAll.Attributes.Add("title", PJUtility.GetLocalizedString("CBS_SELECT_RESTOREALL_TITLE"));
		idItemSwapper.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("CBS_SELECT_RESTOREITEM_LBL");
		idItemSwapper.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("CBS_SELECT_RESTOREITEM_TITLE"));
		idItemSwapper.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("CBS_SELECT_REMOVEITEM_LBL");
		idItemSwapper.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("CBS_SELECT_REMOVEITEM_TITLE"));
		if (cubeFieldSettingDS == null)
		{
			return;
		}
		CubeSettingsDataSet.CubeFieldSettingsDataTable cubeFieldSettingsDataTable = (CubeSettingsDataSet.CubeFieldSettingsDataTable)cubeFieldSettingDS.CubeFieldSettings.Clone();
		CubeSettingsDataSet.CubeFieldSettingsRow[] source = (from row in cubeFieldSettingDS.CubeFieldSettings.OfType<CubeSettingsDataSet.CubeFieldSettingsRow>()
			where row.EntityType == (byte)selectedEntity && row.OlapRole == ((!isMeasure) ? 1 : 2) && !row.IsIntrinsic
			select row).ToArray();
		foreach (CubeSettingsDataSet.CubeFieldSettingsRow item in source.Where((CubeSettingsDataSet.CubeFieldSettingsRow row) => row.InCube))
		{
			cubeFieldSettingsDataTable.ImportRow(item);
		}
		cubeFieldSettingsDataTable.AcceptChanges();
		using DataView dataView = new DataView(cubeFieldSettingsDataTable);
		dataView.Sort = "PROP_NAME";
		CubeSettingsDataSet.CubeFieldSettingsDataTable cubeFieldSettingsDataTable2 = (CubeSettingsDataSet.CubeFieldSettingsDataTable)cubeFieldSettingDS.CubeFieldSettings.Clone();
		foreach (CubeSettingsDataSet.CubeFieldSettingsRow item2 in source.Where((CubeSettingsDataSet.CubeFieldSettingsRow row) => !row.InCube))
		{
			cubeFieldSettingsDataTable2.ImportRow(item2);
		}
		cubeFieldSettingsDataTable2.AcceptChanges();
		using DataView dataView2 = new DataView(cubeFieldSettingsDataTable2);
		dataView2.Sort = "PROP_NAME";
		idItemSwapper.AlphaSelect.DataTextField = "PROP_NAME";
		idItemSwapper.AlphaSelect.DataValueField = "PROP_UID";
		idItemSwapper.AlphaSelect.DataSource = dataView2.ToTable();
		idItemSwapper.BetaSelect.DataTextField = "PROP_NAME";
		idItemSwapper.BetaSelect.DataValueField = "PROP_UID";
		idItemSwapper.BetaSelect.DataSource = dataView.ToTable();
		idItemSwapper.TrackBetaListChanges = true;
	}

	private static void SliceDataTable(ref DataTable dTableResult, DataTable dTableIn, string filter)
	{
		dTableResult = dTableIn.Clone();
		DataRow[] array = dTableIn.Select(filter);
		for (int i = 0; i < array.Length; i++)
		{
			dTableResult.ImportRow(array[i]);
		}
		dTableResult.AcceptChanges();
	}

	private void InitEntityList_Dim(DropDownList dpList)
	{
		dpList.DataSource = CreateEntityListDataSource();
		dpList.DataTextField = "CubeTextField";
		dpList.DataValueField = "CubeValueField";
		dpList.DataBind();
		dpList.SelectedIndex = 0;
	}

	private void InitCubeOnCalMemberList()
	{
		CubeOnCalMemberList.DataSource = CreateCubeListDataSource();
		CubeOnCalMemberList.DataTextField = "CubeTextField";
		CubeOnCalMemberList.DataValueField = "CubeValueField";
		CubeOnCalMemberList.DataBind();
		CubeOnCalMemberList.SelectedIndex = 0;
	}

	private ICollection CreateCubeListDataSource()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("CubeTextField", typeof(string)));
		dataTable.Columns.Add(new DataColumn("CubeValueField", typeof(string)));
		for (int i = 0; i < Enum.GetValues(typeof(OlapCubeType)).Length; i++)
		{
			string localizedString = GetLocalizedString(cubeListNames[i]);
			dataTable.Rows.Add(CreateRow(localizedString, localizedString, dataTable));
		}
		return new DataView(dataTable);
	}

	private ICollection CreateEntityListDataSource()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("CubeTextField", typeof(string)));
		dataTable.Columns.Add(new DataColumn("CubeValueField", typeof(string)));
		for (int i = 0; i < Enum.GetValues(typeof(EpmCubeEntityType)).Length; i++)
		{
			string localizedString = GetLocalizedString(cubeEntityListStringIDs[i]);
			dataTable.Rows.Add(CreateRow(localizedString, localizedString, dataTable));
		}
		return new DataView(dataTable);
	}

	private static DataRow CreateRow(string Text, string Value, DataTable dt)
	{
		DataRow dataRow = dt.NewRow();
		dataRow[0] = Text;
		dataRow[1] = Value;
		return dataRow;
	}

	private void InitXmlGrid()
	{
		try
		{
			InitXmlGridInternal(gridCalculatedMembers_Project, "CubeID=0");
			InitXmlGridInternal(gridCalculatedMembers_Resource, "CubeID=1");
			InitXmlGridInternal(gridCalculatedMembers_ResourceTP, "CubeID=2");
			InitXmlGridInternal(gridCalculatedMembers_Task, "CubeID=3");
			InitXmlGridInternal(gridCalculatedMembers_Assignment, "CubeID=4");
			InitXmlGridInternal(gridCalculatedMembers_AssignmentTP, "CubeID=5");
			InitXmlGridInternal(gridCalculatedMembers_timesheet, "CubeID=6");
			InitXmlGridInternal(gridCalculatedMembers_epmTimesheet, "CubeID=7");
			InitXmlGridInternal(gridCalculatedMembers_wssIssue, "CubeID=8");
			InitXmlGridInternal(gridCalculatedMembers_wssRisk, "CubeID=9");
			InitXmlGridInternal(gridCalculatedMembers_wssDeliverable, "CubeID=10");
			InitXmlGridInternal(gridCalculatedMembers_portfolioAnalyzerVirtual, "CubeID=11");
			InitXmlGridInternal(gridCalculatedMembers_timesheetVirtual, "CubeID=12");
			InitXmlGridInternal(gridCalculatedMembers_wssVirtual, "CubeID=13");
		}
		catch
		{
			AddPageError(GetLocalizedString("CUBEADMIN_CUBEGENADMIN_SVR_Error"));
		}
	}

	private void InitBuiltInMeasures()
	{
		IEnumerable<CubeSettingsDataSet.CubeFieldSettingsRow> enumerable = from row in cubeFieldSettingDS.CubeFieldSettings.OfType<CubeSettingsDataSet.CubeFieldSettingsRow>()
			where row.OlapRole == 2 && row.IsIntrinsic
			select row;
		idSelectAll.Checked = false;
		foreach (GroupMeasureDescription chkbox in chkboxes)
		{
			chkbox.CheckBox.Checked = false;
		}
		foreach (CubeSettingsDataSet.CubeFieldSettingsRow item in enumerable)
		{
			if (!item.InCube)
			{
				continue;
			}
			if (item.PROP_ID == -1)
			{
				switch (item.PROP_TYPE)
				{
				case 3:
					chkboxes[11].CheckBox.Checked = true;
					break;
				case 2:
					chkboxes[13].CheckBox.Checked = true;
					break;
				case 4:
					chkboxes[12].CheckBox.Checked = true;
					break;
				}
			}
			else
			{
				chkboxes[item.PROP_ID].CheckBox.Checked = true;
			}
		}
		idSelectAll.Checked = !chkboxes.Any((GroupMeasureDescription checkedgroup) => !checkedgroup.CheckBox.Checked);
	}

	private void InitXmlGridInternal(XmlGrid grid, string filter)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			grid.GridStructure = GetGridStruct();
			grid.HeaderStyle.Height = new Unit(22);
			grid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		if (cubeFieldSettingDS != null)
		{
			DataTable dTableResult = null;
			SliceDataTable(ref dTableResult, cubeFieldSettingDS.CalculatedMembers, filter);
			grid.DataSource = dTableResult;
			grid.AllowSorting = false;
			grid.AllowPaging = false;
			grid.BackImageUrl = "";
			grid.OnPostValidation += gridCalculatedMembers_OnPostValidation;
			grid.DataBind();
		}
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn(PJUtility.GetLocalizedString("CBS_SELECT_GRIDCOLNAME1"), GetLocalizedString("CUBEADMIN_FIELDSELECT_MemberNameColumnTitle"), "MemberName", editable: true, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn(PJUtility.GetLocalizedString("CBS_SELECT_GRIDCOLNAME2"), GetLocalizedString("CUBEADMIN_FIELDSELECT_MemberDefinitionColumnTitle"), "MemberDefinition", editable: true, base.PjContext);
		xmlGridTextColumn.DefaultValue = "";
		xmlGridTextColumn2.DefaultValue = "";
		xmlGridStructure.KeyColumn = "UID";
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		return xmlGridStructure;
	}

	private void gridCalculatedMembers_OnPostValidation(XmlGrid sender, XmlGridEventArgs args)
	{
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CubeFieldSelectCallback();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
