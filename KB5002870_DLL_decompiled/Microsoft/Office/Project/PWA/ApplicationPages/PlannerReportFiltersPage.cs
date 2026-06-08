using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PlannerReportFiltersPage : PJWebPage
{
	protected ItemSwapper idProjSel;

	protected ItemSwapper idRoleSel;

	protected DropDownList idStartPeriod;

	protected DropDownList idStartYear;

	protected DropDownList idEndPeriod;

	protected DropDownList idEndYear;

	private Guid analysisUID;

	private Guid solutionUID;

	private AnalysisDataSet dsAnalysis;

	private PlannerSolutionDataSet dsSolution;

	private LookupTableDataSet ltds;

	protected bool isGranularityMonths;

	protected bool isRoleCustomFieldAvailable;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		AddClientIDReferences();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ProcessParameters();
			ReadData();
			InitTimeSel();
			InitProjSel();
			InitRoleSel();
		}
		LogUserEngagement("ResourceContraintReportFilters");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idStartPeriod);
		AddClientIDReference(idStartYear);
		AddClientIDReference(idEndPeriod);
		AddClientIDReference(idEndYear);
	}

	private void ProcessParameters()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			analysisUID = new Guid(GetQS("AnalysisUid"));
			solutionUID = new Guid(GetQS("SolutionUid"));
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}

	private void ReadData()
	{
		dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(analysisUID);
		dsSolution = base.PjContext.PSI.PortfolioAnalysesWebService.ReadPlannerSolution(solutionUID);
		if (dsAnalysis.Analysis.Count == 0 || dsSolution.Solutions.Count == 0)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		try
		{
			CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(new Guid[1] { dsAnalysis.Analysis[0].ROLE_CUSTOM_FIELD_UID }, autoCheckOut: false);
			if (customFieldDataSet.CustomFields.Count > 0)
			{
				ltds = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { customFieldDataSet.CustomFields[0].MD_LOOKUP_TABLE_UID }, autoCheckOut: false, PJContext.Current.PageLCID);
				isRoleCustomFieldAvailable = true;
			}
		}
		catch (Exception)
		{
			ltds = null;
			isRoleCustomFieldAvailable = false;
		}
		isGranularityMonths = dsAnalysis.Analysis[0].TIME_SCALE == 5;
	}

	private static DataTable InitItemSwapTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		return dataTable;
	}

	private void InitProjSel()
	{
		idProjSel.ShowBetaUpDownButtons = false;
		idProjSel.ShowRestoreAllButton = false;
		idProjSel.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("PLANNER_REPORT_FILTERS_PROJS_AVAIL"));
		idProjSel.LblAlphaList.Attributes.Add("accesskey", "$");
		idProjSel.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("PLANNER_REPORT_FILTERS_PROJS_SEL"));
		idProjSel.LblBetaList.Attributes.Add("accesskey", "$");
		idProjSel.BtnRestoreAll.Attributes.Add("accesskey", "$");
		idProjSel.BtnRestoreItem.Attributes.Add("accesskey", "$");
		idProjSel.BtnRemoveItem.Attributes.Add("accesskey", "$");
		DataTable dataTable = InitItemSwapTable();
		foreach (PlannerSolutionDataSet.SolutionProjectsRow row in dsSolution.SolutionProjects.Rows)
		{
			string text = row.Field<string>("PROJ_NAME");
			dataTable.Rows.Add(row.PROJ_UID, string.IsNullOrEmpty(text) ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_PROJECT") : text);
		}
		idProjSel.BetaSelect.DataSource = dataTable;
	}

	private void InitRoleSel()
	{
		idRoleSel.ShowBetaUpDownButtons = false;
		idRoleSel.ShowRestoreAllButton = false;
		idRoleSel.LblAlphaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("PLANNER_REPORT_FILTERS_ROLES_AVAIL"));
		idRoleSel.LblAlphaList.Attributes.Add("accesskey", "$");
		idRoleSel.LblBetaList.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("PLANNER_REPORT_FILTERS_ROLES_SEL"));
		idRoleSel.LblBetaList.Attributes.Add("accesskey", "$");
		idRoleSel.BtnRestoreAll.Attributes.Add("accesskey", "$");
		idRoleSel.BtnRestoreItem.Attributes.Add("accesskey", "$");
		idRoleSel.BtnRemoveItem.Attributes.Add("accesskey", "$");
		if (ltds == null)
		{
			return;
		}
		DataTable dataTable = InitItemSwapTable();
		foreach (LookupTableDataSet.LookupTableTreesRow row in ltds.LookupTableTrees.Rows)
		{
			dataTable.Rows.Add(row.LT_STRUCT_UID, row.IsLT_VALUE_FULLNull() ? (row.IsLT_VALUE_TEXTNull() ? string.Empty : row.LT_VALUE_TEXT) : row.LT_VALUE_FULL);
		}
		idRoleSel.BetaSelect.DataSource = dataTable;
	}

	private static ArrayList FillMonthList()
	{
		DateTimeFormatInfo dateTimeFormat = new CultureInfo(PJContext.Current.PageLCID).DateTimeFormat;
		string[] monthNames = dateTimeFormat.MonthNames;
		ArrayList arrayList = new ArrayList(monthNames);
		if (monthNames.Length > 12)
		{
			arrayList.RemoveRange(12, monthNames.Length - 12);
		}
		return arrayList;
	}

	private static ArrayList FillQuarterList()
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q1"));
		arrayList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q2"));
		arrayList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q3"));
		arrayList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q4"));
		return arrayList;
	}

	private void InitTimeSel()
	{
		AnalysisDataSet.AnalysisRow analysisRow = dsAnalysis.Analysis[0];
		if (!analysisRow.IsHORIZON_START_DATENull() && !analysisRow.IsHORIZON_END_DATENull())
		{
			ArrayList arrayList = ((!isGranularityMonths) ? FillQuarterList() : FillMonthList());
			DropDownList dropDownList = idStartPeriod;
			object dataSource = (idEndPeriod.DataSource = arrayList);
			dropDownList.DataSource = dataSource;
			idStartPeriod.DataBind();
			idEndPeriod.DataBind();
			if (isGranularityMonths)
			{
				idStartPeriod.SelectedIndex = analysisRow.HORIZON_START_DATE.Month - 1;
				idEndPeriod.SelectedIndex = analysisRow.HORIZON_END_DATE.Month - 1;
			}
			else
			{
				idStartPeriod.SelectedIndex = (analysisRow.HORIZON_START_DATE.Month - 1) / 3;
				idEndPeriod.SelectedIndex = (analysisRow.HORIZON_END_DATE.Month - 1) / 3;
			}
			ArrayList arrayList3 = new ArrayList();
			for (int i = analysisRow.HORIZON_START_DATE.Year; i <= analysisRow.HORIZON_END_DATE.Year; i++)
			{
				arrayList3.Add(i.ToString(CultureInfo.InvariantCulture));
			}
			DropDownList dropDownList2 = idStartYear;
			object dataSource2 = (idEndYear.DataSource = arrayList3);
			dropDownList2.DataSource = dataSource2;
			idStartYear.DataBind();
			idEndYear.DataBind();
			idStartYear.SelectedIndex = 0;
			idEndYear.SelectedIndex = idEndYear.Items.Count - 1;
		}
	}
}
