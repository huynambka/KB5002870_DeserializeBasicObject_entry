using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ProjectPrioritiesPage : AnalysisWizardPage
{
	protected AnalysisDataSet dsAnalysis;

	protected PageProperty PageProp;

	protected JSGrid _PrioritiesGrid;

	private IDictionary<string, object> _initProperties;

	private IDictionary<Type, ConversionType> _convTypeMap;

	protected DataTable dtPrioritiesTable;

	protected IDictionary<string, object> InitProperties
	{
		get
		{
			if (_initProperties == null)
			{
				_initProperties = new Dictionary<string, object>();
				_initProperties["PWASitePath"] = "";
				_initProperties["WebServiceName"] = "PWA.ASMX";
				_initProperties["GridName"] = PageProp.Title;
				_initProperties["ServerInReadOnlyMode"] = base.PjContext != null && base.PjContext.IsReadOnly;
			}
			return _initProperties;
		}
	}

	protected IDictionary<Type, ConversionType> ConvTypeMap
	{
		get
		{
			if (_convTypeMap == null)
			{
				_convTypeMap = new Dictionary<Type, ConversionType>();
				_convTypeMap[typeof(string)] = ConversionType.String;
				_convTypeMap[typeof(double)] = ConversionType.Double;
				_convTypeMap[typeof(Guid)] = ConversionType.String;
			}
			return _convTypeMap;
		}
	}

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ProjectPriorities;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.ProjectPriorities;

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected bool PrioritizeUsingCustomFields => dsAnalysis.Analysis[0].PRIORITIZATION_TYPE == 1;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		base.PJWebPage_OnLoad(e);
		ProcessParameters();
		PrepareAnalysisData();
		InitJSGrid(dtPrioritiesTable);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PROJECTPRIORITIES");
		RibbonItem[] trimmedItems = ((dsAnalysis.Analysis[0].ANALYSIS_TYPE == 0) ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_ProjectPriorities_Home_Navigate_AnalyzeResources } : null);
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_ProjectPriorities_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ProjectPriorities_Home }, null, trimmedItems);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
		LogUserEngagement("ProjectPriorities");
	}

	private void ProcessParameters()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		AnalysisUid = GetQSGuid("analysisUid");
		CostSolutionUid = GetQSGuid("costSolutionUid");
		ResourceSolutionUid = GetQSGuid("resourceSolutionUid");
		if (AnalysisUid == Guid.Empty)
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
	}

	private void PrepareAnalysisData()
	{
		dsAnalysis = new AnalysisDataSet();
		try
		{
			dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
			PageProp.Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PAGE_TITLE_PROJECTS"), new object[1] { dsAnalysis.Analysis[0].ANALYSIS_NAME });
		}
		catch (Exception ex)
		{
			PJUtility.SendTraceTag(1715038514u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "ProjectPriorities.PrepareAnalysisData: An unexpected exception occurred: {0}", ex);
			throw;
		}
		AnalysisDataSet.AnalysisProjectsRow[] array = dsAnalysis.AnalysisProjects.Select("PROJ_NAME IS NULL") as AnalysisDataSet.AnalysisProjectsRow[];
		dsAnalysis.AnalysisProjects.PROJ_NAMEColumn.ReadOnly = false;
		AnalysisDataSet.AnalysisProjectsRow[] array2 = array;
		foreach (AnalysisDataSet.AnalysisProjectsRow analysisProjectsRow in array2)
		{
			analysisProjectsRow.PROJ_NAME = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_PROJECT");
		}
		dsAnalysis.AnalysisProjects.PROJ_NAMEColumn.ReadOnly = true;
		dtPrioritiesTable = dsAnalysis.AnalysisProjects.Copy();
		dtPrioritiesTable.TableName = "Priorities";
		dtPrioritiesTable.Constraints.Clear();
		for (int num = dtPrioritiesTable.Columns.Count - 1; num >= 0; num--)
		{
			DataColumn dataColumn = dtPrioritiesTable.Columns[num];
			if (dataColumn.ColumnName == dsAnalysis.AnalysisProjects.PROJ_UIDColumn.ColumnName)
			{
				dataColumn.ColumnName = "UID";
			}
			else if (dataColumn.ColumnName == dsAnalysis.AnalysisProjects.PROJ_NAMEColumn.ColumnName)
			{
				dataColumn.ColumnName = "NAME";
			}
			else if (dataColumn.ColumnName == dsAnalysis.AnalysisProjects.PRIORITYColumn.ColumnName)
			{
				dataColumn.ColumnName = "PRIORITY";
			}
			else
			{
				dtPrioritiesTable.Columns.RemoveAt(num);
			}
		}
		dtPrioritiesTable.Columns["NAME"].Caption = PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PROJECT_NAME");
		dtPrioritiesTable.Columns["PRIORITY"].Caption = PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PRIORITY");
	}

	private void InitJSGrid(DataTable dtSource)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		_PrioritiesGrid.JSControllerClassName = "PJ.PrioritiesJSGrid";
		_PrioritiesGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dtSource, "UID", new FieldOrderCollection((IEnumerable<string>)new string[2] { "PRIORITY", "NAME" }, (IEnumerable<bool>)new bool[2] { true, false }), (IEnumerable<GridField>)GetGridFields(dtSource), (IEnumerable<GridColumn>)GetGridColumns(dtSource));
		_PrioritiesGrid.JsInitObject = InitProperties;
	}

	protected virtual IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		foreach (DataColumn column in table.Columns)
		{
			bool flag = column.ColumnName.Equals("UID");
			bool flag2 = column.ColumnName.Equals("NAME");
			if (!flag)
			{
				GridColumn val = new GridColumn();
				val.FieldKey = column.ColumnName;
				((BaseGridColumn)val).Name = column.Caption;
				val.IsVisible = true;
				val.IsHidable = false;
				val.IsResizable = true;
				((BaseGridColumn)val).Width = (flag2 ? 400 : 100);
				list.Add(val);
			}
		}
		return list;
	}

	protected virtual IList<GridField> GetGridFields(DataTable table)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		ValueLocalizer val = null;
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(base.PjContext);
		foreach (DataColumn column in table.Columns)
		{
			ValueLocalizer val2 = null;
			DataColumn dc = column;
			bool flag = dc.ColumnName.Equals("PRIORITY");
			GridField val3 = new GridField();
			val3.FieldKey = dc.ColumnName;
			val3.SerializeDataValue = true;
			if (flag)
			{
				val3.PropertyTypeId = ConversionType.Percent.ToString();
				val3.SerializeLocalizedValue = true;
				if (val == null)
				{
					val = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConversionType.Percent, Convert.ToDouble(toConvert) * 100.0));
				}
				val3.Localizer = val;
			}
			else
			{
				val3.PropertyTypeId = ConvTypeMap[dc.DataType].ToString();
				val3.SerializeLocalizedValue = true;
				if (val2 == null)
				{
					val2 = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMap[dc.DataType], toConvert));
				}
				val3.Localizer = val2;
			}
			val3.EditMode = (EditMode)0;
			list.Add(val3);
		}
		return list;
	}
}
