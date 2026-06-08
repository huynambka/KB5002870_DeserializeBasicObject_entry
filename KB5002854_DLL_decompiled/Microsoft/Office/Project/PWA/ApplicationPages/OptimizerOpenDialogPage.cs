using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class OptimizerOpenDialogPage : PJWebPage
{
	protected XmlGrid idGrdAnalyses;

	protected HtmlGenericControl idGrdSolutionsAnalysesContainer;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idSolutionUID;

	protected Label headerStatusText;

	protected AnalysisDataSet dsAnalysesAndSolutions;

	private DataTable dtGrid;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.PortfolioOpenDialog;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.Analyses;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ANALYSES");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_PortfolioAnalysis_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_PortfolioAnalysis_Home }, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
		AddClientIDReferences();
		bool flag = false;
		if (((Control)(object)this).Page.IsPostBack)
		{
			try
			{
				if (idOperation.Value == "DeleteOptimizerSolution")
				{
					DeleteOptimizerSolution();
					LeavePage("PortfolioStrategy/Analyses.aspx?postdelete=1");
				}
				else if (idOperation.Value == "DeletePlannerSolution")
				{
					DeletePlannerSolution();
					LeavePage("PortfolioStrategy/Analyses.aspx?postdelete=1");
				}
				else if (idOperation.Value == "DeleteAnalysis")
				{
					DeleteAnalysis();
					LeavePage("PortfolioStrategy/Analyses.aspx?postdelete=1");
				}
				else if (idOperation.Value == "Print")
				{
					idGrdAnalyses.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
				}
				else if (idOperation.Value == "ExportExcel")
				{
					idGrdAnalyses.GridRendering = new ExportExcel(((Page)(object)this).Title);
				}
			}
			catch (SoapException e2)
			{
				PSClientError pSClientError = new PSClientError(e2);
				if (pSClientError.HasErrors)
				{
					PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
					for (int i = 0; i < allErrors.Length; i++)
					{
						HtmlInputHidden htmlInputHidden = idError;
						htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					}
					flag = true;
				}
			}
		}
		int qSNumber = GetQSNumber("postdelete");
		if (!flag && qSNumber == 1)
		{
			ShowHeaderMessage();
		}
		LogUserEngagement("Analyses");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		InitGrid();
	}

	protected void InitGrid()
	{
		base.PjContext.TryPSITag(1669280u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			dsAnalysesAndSolutions = psi.PortfolioAnalysesWebService.ReadAnalysisList();
			TimeSpan currentTimeZoneOffset = PJUtility.CurrentTimeZoneOffset;
			foreach (AnalysisDataSet.AnalysisRow item in dsAnalysesAndSolutions.Analysis)
			{
				if (!item.IsCREATED_DATENull())
				{
					item.CREATED_DATE = PJUtility.ConvertUtcToLocal(item.CREATED_DATE, currentTimeZoneOffset);
				}
				if (!item.IsMOD_DATENull())
				{
					item.MOD_DATE = PJUtility.ConvertUtcToLocal(item.MOD_DATE, currentTimeZoneOffset);
				}
			}
		}, null, () => false);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdAnalyses.GridStructure = GetAnalysesGridStruct();
		}
		FillAnalysesGrid();
	}

	private void FillAnalysesGrid()
	{
		dtGrid = new DataTable();
		dtGrid.Locale = CultureInfo.InvariantCulture;
		dtGrid.Columns.Add(new DataColumn("Guid", typeof(Guid)));
		dtGrid.Columns.Add(new DataColumn("Name", typeof(string)));
		dtGrid.Columns.Add(new DataColumn("Type", typeof(string)));
		dtGrid.Columns.Add(new DataColumn("ConstraintType", typeof(string)));
		dtGrid.Columns.Add(new DataColumn("DepartmentName", typeof(string)));
		dtGrid.Columns.Add(new DataColumn("PrioritizationType", typeof(string)));
		dtGrid.Columns.Add(new DataColumn("PrioritizationType1", typeof(int)));
		dtGrid.Columns.Add(new DataColumn("ModDate", typeof(DateTime)));
		dtGrid.Columns.Add(new DataColumn("ModBy", typeof(string)));
		dtGrid.Columns.Add(new DataColumn("Indentation", typeof(int)));
		dtGrid.Columns.Add(new DataColumn("ParentUid", typeof(Guid)));
		dtGrid.Columns.Add(new DataColumn("AnalysisUid", typeof(Guid)));
		dtGrid.Columns.Add(new DataColumn("IsPlannerSolution", typeof(bool)));
		dtGrid.Columns["ParentUid"].AllowDBNull = true;
		dtGrid.PrimaryKey = new DataColumn[1] { dtGrid.Columns["Guid"] };
		dsAnalysesAndSolutions.Analysis.DefaultView.Sort = "DEPARTMENT_NAME, ANALYSIS_NAME";
		foreach (DataRowView item in dsAnalysesAndSolutions.Analysis.DefaultView)
		{
			string text = string.Empty;
			if (item.Row.IsNull("ANALYSIS_UID"))
			{
				ULS.SendTraceTag(1669281u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "Analysis.aspx loading page, found a null AnalysisUID");
				continue;
			}
			Guid currentAnalysisId = (Guid)item["ANALYSIS_UID"];
			switch ((int)item["PRIORITIZATION_TYPE"])
			{
			case 0:
				text = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_PRIORITIZATION_TYPE_BINARY_USING_PRIORITIZATION");
				break;
			case 1:
				text = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_PRIORITIZATION_TYPE_BINARY_USING_CUSTOM_FIELDS");
				break;
			}
			string text2 = string.Empty;
			switch ((int)item["ANALYSIS_TYPE"])
			{
			case 0:
				text2 = PJUtility.GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_CONSTRAINT_TYPE_COST");
				break;
			case 2:
				text2 = PJUtility.GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_CONSTRAINT_TYPE_COST_SCHEDULING");
				break;
			}
			string localizedString = PJUtility.GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_ANALYSIS_TYPE");
			string text3 = ((item["DEPARTMENT_NAME"] == null) ? string.Empty : item["DEPARTMENT_NAME"].ToString());
			dtGrid.Rows.Add(currentAnalysisId, item["ANALYSIS_NAME"], localizedString, text2, text3, text, item["PRIORITIZATION_TYPE"], item["MOD_DATE"], (item["LAST_UPDATED_BY_RES_NAME"] == null) ? string.Empty : item["LAST_UPDATED_BY_RES_NAME"], 0, DBNull.Value, item["ANALYSIS_UID"], DBNull.Value);
			AnalysisDataSet.AnalysisOptimizerSolutionsRow[] array = (from row in dsAnalysesAndSolutions.AnalysisOptimizerSolutions.OfType<AnalysisDataSet.AnalysisOptimizerSolutionsRow>()
				where row.ANALYSIS_UID == currentAnalysisId
				orderby row.SOLUTION_NAME
				select row).ToArray();
			int num = (from row in dsAnalysesAndSolutions.AnalysisPlannerSolutions.OfType<AnalysisDataSet.AnalysisPlannerSolutionsRow>()
				where row.ANALYSIS_UID == currentAnalysisId
				select row).Count();
			AnalysisDataSet.AnalysisOptimizerSolutionsRow[] array2 = array;
			foreach (AnalysisDataSet.AnalysisOptimizerSolutionsRow analysisOptimizerSolutionsRow in array2)
			{
				localizedString = PJUtility.GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_SNAPSHOT_TYPE");
				bool flag = false;
				AnalysisDataSet.AnalysisPlannerSolutionsRow[] array3 = (AnalysisDataSet.AnalysisPlannerSolutionsRow[])dsAnalysesAndSolutions.AnalysisPlannerSolutions.Select("OPTIMIZER_SOLUTION_UID = '" + analysisOptimizerSolutionsRow["SOLUTION_UID"].ToString() + "'", "SOLUTION_NAME");
				if ((int)item["ANALYSIS_TYPE"] == 0 || (int)item["ANALYSIS_TYPE"] == 2 || (array3.Length != 0 && array3.Length < num))
				{
					flag = true;
					dtGrid.Rows.Add(analysisOptimizerSolutionsRow.SOLUTION_UID, analysisOptimizerSolutionsRow.SOLUTION_NAME, localizedString, PJUtility.GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_CONSTRAINT_TYPE_COST"), string.Empty, string.Empty, -1, analysisOptimizerSolutionsRow.MOD_DATE, analysisOptimizerSolutionsRow.IsLAST_UPDATED_BY_RES_NAMENull() ? string.Empty : analysisOptimizerSolutionsRow.LAST_UPDATED_BY_RES_NAME, 1, analysisOptimizerSolutionsRow.ANALYSIS_UID, analysisOptimizerSolutionsRow.ANALYSIS_UID, false);
				}
				if ((int)item["ANALYSIS_TYPE"] != 0)
				{
					AnalysisDataSet.AnalysisPlannerSolutionsRow[] array4 = array3;
					foreach (AnalysisDataSet.AnalysisPlannerSolutionsRow analysisPlannerSolutionsRow in array4)
					{
						dtGrid.Rows.Add(analysisPlannerSolutionsRow.SOLUTION_UID, analysisPlannerSolutionsRow.SOLUTION_NAME, localizedString, PJUtility.GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_CONSTRAINT_TYPE_SCHEDULING"), string.Empty, string.Empty, -1, analysisPlannerSolutionsRow.MOD_DATE, analysisPlannerSolutionsRow.IsLAST_UPDATED_BY_RES_NAMENull() ? string.Empty : analysisPlannerSolutionsRow.LAST_UPDATED_BY_RES_NAME, (!flag) ? 1 : 2, analysisPlannerSolutionsRow.OPTIMIZER_SOLUTION_UID, analysisPlannerSolutionsRow.ANALYSIS_UID, true);
					}
				}
			}
		}
		idGrdAnalyses.HeaderStyle.Height = new Unit(22);
		idGrdAnalyses.DataSource = dtGrid;
		idGrdAnalyses.AllowSorting = false;
		idGrdAnalyses.AllowPaging = false;
		idGrdAnalyses.BackImageUrl = "";
		idGrdAnalyses.DataBind();
	}

	protected XmlGridStructure GetAnalysesGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("Name", PJUtility.GetLocalizedString("OPTIMIZER_SHARED_NAME_LABEL"), "Name", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("Type", GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_TYPE_COLUMN_TITLE"), "Type", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("DepartmentName", GetLocalizedString("OPTIMIZER_SHARED_DEPARTMENT_LABEL"), "DepartmentName", editable: false, base.PjContext);
		XmlGridTextColumn value3 = new XmlGridTextColumn("ConstraintType", GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_CONSTRAINT_TYPE_COLUMN_TITLE"), "ConstraintType", editable: false, base.PjContext);
		XmlGridTextColumn value4 = new XmlGridTextColumn("PrioritizationType", GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSES_PRIORITIZATION_TYPE_COLUMN_TITLE"), "PrioritizationType", editable: false, base.PjContext);
		XmlGridTextColumn value5 = new XmlGridTextColumn("ModBy", GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_BY"), "ModBy", editable: false, base.PjContext);
		XmlGridDateColumn xmlGridDateColumn = new XmlGridDateColumn("ModDate", GetLocalizedString("OPTIMIZER_SHARED_GRID_LAST_UPDATED_DATE"), "ModDate", editable: false, DateFormatType.ShortDate, base.PjContext);
		xmlGridDateColumn.WrapText = true;
		xmlGridLinkColumn.Url = "javascript: Open('{10}', '{11}','{0}');";
		xmlGridLinkColumn.Tooltip = "{1}";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns.Add(value4);
		xmlGridStructure.Columns.Add(value5);
		xmlGridStructure.Columns.Add(xmlGridDateColumn);
		xmlGridStructure.KeyColumn = "Guid";
		xmlGridStructure.ChangelistProps.Add("Guid", "Guid");
		xmlGridStructure.ChangelistProps.Add("Indentation", "Indentation");
		xmlGridStructure.ChangelistProps.Add("IsPlannerSolution", "IsPlannerSolution");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		xmlGridStructure.GroupDisplayColumn = "Name";
		return xmlGridStructure;
	}

	public void DeleteOptimizerSolution()
	{
		Guid guid = new Guid(idSolutionUID.Value);
		base.PjContext.PSI.PortfolioAnalysesWebService.QueueDeleteOptimizerSolutions(new Guid[1] { guid }, new Guid[1] { PSUtility.NewSequentialUid() });
	}

	public void DeletePlannerSolution()
	{
		Guid guid = new Guid(idSolutionUID.Value);
		base.PjContext.PSI.PortfolioAnalysesWebService.QueueDeletePlannerSolutions(new Guid[1] { guid }, new Guid[1] { PSUtility.NewSequentialUid() });
	}

	private void ShowHeaderMessage()
	{
		headerStatusText.Text = GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSIS_QUEUE_DELETE_MSG");
		Label label = headerStatusText;
		label.Text = label.Text + "<br/>" + GetLocalizedString("OPTIMIZER_PORTFOLIO_ANALYSIS_QUEUE_DELETE_STILL_DISPLAYED_MSG");
		headerStatusText.ForeColor = Color.DarkGreen;
		headerStatusText.Visible = true;
	}

	public void DeleteAnalysis()
	{
		Guid guid = new Guid(idSolutionUID.Value);
		Guid guid2 = PSUtility.NewSequentialUid();
		base.PjContext.PSI.PortfolioAnalysesWebService.QueueDeleteAnalyses(new Guid[1] { guid }, new Guid[1] { guid2 });
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idSolutionUID);
	}
}
