using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ImportanceMatrixPage : AnalysisWizardPage
{
	protected AnalysisDataSet dsAnalysis;

	protected LookupTableDataSet dsLookupTables;

	protected CustomFieldDataSet dsCustomFields;

	private string _itemStylePrefix = "_itemStyle_";

	protected string PROJ_UID_ColumnName = "PROJ_UID";

	protected string PROJ_NAME_ColumnName = "PROJ_NAME";

	private Dictionary<Guid, Dictionary<Guid, string>> impactTooltips;

	protected HtmlInputHidden idError;

	protected JSGrid _ImportanceMatrixGrid;

	protected PageProperty PageProp;

	protected Label lblProjectsNoReq;

	protected Panel noRequirementsPanel;

	protected HtmlInputHidden idXmlAnalysisData;

	private IDictionary<string, object> _initializationParams;

	private IDictionary<Type, ConversionType> _convTypeMap;

	private IList<LookupTypeItem> ImpactLookupType;

	private IDictionary<string, string[]> ImpactLookupStyles;

	internal override ClientApi? JsApiType => ClientApi.ProjectStrategicImpact;

	protected IDictionary<Type, ConversionType> ConvTypeMap
	{
		get
		{
			if (_convTypeMap == null)
			{
				_convTypeMap = new Dictionary<Type, ConversionType>();
				_convTypeMap[typeof(string)] = ConversionType.String;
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
			return PageGuid.ImportanceMatrix;
		}
	}

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected string SerializedImpactTooltips => Serializer.Shared.SerializeToJson((object)impactTooltips);

	protected bool HasPriorities => dsAnalysis.AnalysisProjectImpact.Count != 0;

	protected static string MakeDelayMessage()
	{
		return PJUtility.GetLocalizedString("ANALYSIS_PROPERTIES_SAVE_TIMEOUT_MESSAGE", PJUtility.FormatString("<a href=\"{0}\">{1}</a>", PJContext.Current.GetWebPartPageUrl("MyJobs.aspx"), PJUtility.GetLocalizedString("HOME_PERSONALSETTINGS_MY_JOBS_LINK")));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
	}

	protected override string ProcessCallback(string arg)
	{
		return new ImportanceMatrix().ProcessCallBack(arg);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		base.PJWebPage_OnLoad(e);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		AddClientIDReferences();
		ProcessParameters();
		ClearPageErrors();
		ReadData();
		DataTable dtSource = BuildProjectImportanceMatrix();
		InitJSGrid(dtSource);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_PROJECTSTRATEGICIMPACT");
		RibbonItem[] trimmedItems = ((dsAnalysis.Analysis[0].ANALYSIS_TYPE == 0) ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_StrategicImpact_Home_Navigate_AnalyzeResources } : null);
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_StrategicImpact_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_StrategicImpact_Home }, null, trimmedItems);
		idXmlAnalysisData.Value = GetAnalysisXml();
		LogUserEngagement("ProjectStrategicImpact");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idXmlAnalysisData);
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

	protected void ClearPageErrors()
	{
		idError.Value = string.Empty;
	}

	protected void CheckForProjectsWithoutReq()
	{
		if (dsAnalysis == null || dsAnalysis.Analysis.Count == 0 || dsAnalysis.Analysis[0].ANALYSIS_TYPE == 0)
		{
			return;
		}
		DataRelation relation = new DataRelation("AnProjReq", new DataColumn[2]
		{
			dsAnalysis.AnalysisProjects.ANALYSIS_UIDColumn,
			dsAnalysis.AnalysisProjects.PROJ_UIDColumn
		}, new DataColumn[2]
		{
			dsAnalysis.AnalysisProjectRequirementsByRole.ANALYSIS_UIDColumn,
			dsAnalysis.AnalysisProjectRequirementsByRole.PROJ_UIDColumn
		});
		dsAnalysis.Relations.Add(relation);
		int num = 0;
		foreach (AnalysisDataSet.AnalysisProjectsRow analysisProject in dsAnalysis.AnalysisProjects)
		{
			if (analysisProject.GetChildRows(relation).Length == 0)
			{
				num++;
			}
		}
		if (num > 0)
		{
			lblProjectsNoReq.Text = string.Format(null, PJUtility.GetLocalizedString("PLANNER_GENERIC_PROJECT_WITHOUT_REQUIREMENTS"), new object[2]
			{
				num,
				dsAnalysis.AnalysisProjects.Count
			});
			noRequirementsPanel.Visible = true;
		}
	}

	protected void ReadData()
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		dsAnalysis = new AnalysisDataSet();
		dsCustomFields = new CustomFieldDataSet();
		dsLookupTables = new LookupTableDataSet();
		try
		{
			dsAnalysis = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
			PageProp.Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_IMPORTANCEMATRIX_TITLE"), new object[1] { dsAnalysis.Analysis[0].ANALYSIS_NAME });
			dsCustomFields = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(new Guid[1] { dsAnalysis.Analysis[0].PROJECT_IMPACT_CF_UID }, autoCheckOut: false);
			if (dsCustomFields.CustomFields.Rows.Count == 0)
			{
				throw new SPException(PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_CUSTOMFIELD_INVALID"));
			}
			dsLookupTables = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { dsCustomFields.CustomFields[0].MD_LOOKUP_TABLE_UID }, autoCheckOut: false, PJContext.Current.PageLCID);
			if (dsLookupTables.LookupTables.Rows.Count == 0 || dsLookupTables.LookupTableTrees.Rows.Count == 0)
			{
				throw new SPException(PJUtility.GetLocalizedString("OPTIMIZER_SHARED_ERROR_LOOKUPTABLE_INVALID"));
			}
			if (dsAnalysis.Analysis[0].ANALYSIS_TYPE == 2)
			{
				CheckForProjectsWithoutReq();
			}
		}
		catch (Exception ex)
		{
			PJUtility.SendTraceTag(1715038518u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "ProjectStrategicImpact.ReadData: An unexpected exception occurred: {0}", ex);
			throw;
		}
	}

	protected DataTable BuildProjectImportanceMatrix()
	{
		DataTable dataTable = new DataTable("ProjectImpactValues");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn column = new DataColumn(PROJ_UID_ColumnName, typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn(PROJ_NAME_ColumnName, typeof(string));
		column.Caption = PJUtility.GetLocalizedString("OPTIMIZER_IMPORTANCEMATRIX_PROJECTS_DRIVERS_TITLE");
		dataTable.Columns.Add(column);
		DriverPrioritizationDataSet driverPrioritizationDataSet = base.PjContext.PSI.DriverWebService.ReadPrioritization(dsAnalysis.Analysis[0].PRIORITIZATION_UID);
		DataView defaultView = driverPrioritizationDataSet.PrioritizationEntries.DefaultView;
		defaultView.Sort = driverPrioritizationDataSet.PrioritizationEntries.DRIVER_NAMEColumn.ColumnName;
		foreach (DataRowView item in defaultView)
		{
			DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = item.Row as DriverPrioritizationDataSet.PrioritizationEntriesRow;
			column = new DataColumn(prioritizationEntriesRow.DRIVER_UID.ToString(), typeof(Guid));
			column.Caption = prioritizationEntriesRow.DRIVER_NAME;
			dataTable.Columns.Add(column);
		}
		Guid[] driverUidList = (from dr in driverPrioritizationDataSet.PrioritizationEntries.Rows.OfType<DriverPrioritizationDataSet.PrioritizationEntriesRow>()
			select dr.DRIVER_UID).ToArray();
		DriverDataSet driverDataSet = base.PjContext.PSI.PWAWebService.DriverReadDriverImpactStatements(driverUidList);
		impactTooltips = new Dictionary<Guid, Dictionary<Guid, string>>();
		foreach (DriverDataSet.DriverImpactStatementsRow driverImpactStatement in driverDataSet.DriverImpactStatements)
		{
			if (!driverImpactStatement.IsDESCRIPTIONNull())
			{
				if (!impactTooltips.ContainsKey(driverImpactStatement.DRIVER_UID))
				{
					impactTooltips.Add(driverImpactStatement.DRIVER_UID, new Dictionary<Guid, string>());
				}
				impactTooltips[driverImpactStatement.DRIVER_UID].Add(driverImpactStatement.LT_STRUCT_UID, PJUtility.TruncateForTooltip(driverImpactStatement.DESCRIPTION));
			}
		}
		foreach (AnalysisDataSet.AnalysisProjectsRow row in dsAnalysis.AnalysisProjects.Rows)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = row.PROJ_UID;
			dataRow[1] = (row.IsPROJ_NAMENull() ? PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_PROJECT") : row.PROJ_NAME);
			for (int num = 2; num < dataTable.Columns.Count; num++)
			{
				dataRow[num] = dsAnalysis.AnalysisProjectImpact.FindByANALYSIS_UIDPROJ_UIDDRIVER_UID(AnalysisUid, row.PROJ_UID, new Guid(dataTable.Columns[num].ColumnName))?.LT_STRUCT_UID ?? Guid.Empty;
			}
			dataTable.Rows.Add(dataRow);
		}
		dataTable.AcceptChanges();
		return dataTable;
	}

	private string GetAnalysisXml()
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		stringWriter.Write("<ROOT>");
		dsAnalysis.Analysis.WriteXml(stringWriter);
		dsAnalysis.AnalysisProjects.WriteXml(stringWriter);
		dsAnalysis.AnalysisProjectImpact.WriteXml(stringWriter);
		stringWriter.Write("</ROOT>");
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected void InitJSGrid(DataTable dtSource)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		_ImportanceMatrixGrid.JSControllerClassName = "PJ.ImportanceMatrixJSGrid";
		_ImportanceMatrixGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, dtSource, PROJ_UID_ColumnName, new FieldOrderCollection((IEnumerable<string>)new string[1] { PROJ_NAME_ColumnName }), (IEnumerable<GridField>)GetGridFields(dtSource), (IEnumerable<GridColumn>)GetGridColumns(dtSource));
		RegisterLookupTypes();
		InitGridInitializationParams();
		_ImportanceMatrixGrid.JsInitObject = _initializationParams;
	}

	private void RegisterLookupTypes()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected O, but got Unknown
		string text = _itemStylePrefix + Guid.Empty;
		ImpactLookupStyles = new Dictionary<string, string[]>(dsLookupTables.LookupTableTrees.Rows.Count + 1);
		ImpactLookupType = new List<LookupTypeItem>(dsLookupTables.LookupTableTrees.Rows.Count + 1);
		ImpactLookupStyles.Add(text, new string[2] { "#FFFFFF", "#000000" });
		IList<LookupTypeItem> impactLookupType = ImpactLookupType;
		LookupTypeItem val = new LookupTypeItem((object)Guid.Empty, PJUtility.GetLocalizedString("OPTIMIZER_IMPORTANCEMATRIX_PROJECT_IMPACT_NOT_SET"));
		val.StyleId = text;
		impactLookupType.Add(val);
		foreach (LookupTableDataSet.LookupTableTreesRow row in dsLookupTables.LookupTableTrees.Rows)
		{
			text = _itemStylePrefix + row.LT_STRUCT_UID;
			ImpactLookupStyles.Add(text, new string[2]
			{
				"#" + Color.FromArgb(row.LT_VALUE_DEFAULT_BACK_COLOR).Name.PadLeft(6, '0').ToUpperInvariant(),
				"#" + Color.FromArgb(row.LT_VALUE_DEFAULT_FORE_COLOR).Name.PadLeft(6, '0').ToUpperInvariant()
			});
			IList<LookupTypeItem> impactLookupType2 = ImpactLookupType;
			LookupTypeItem val2 = new LookupTypeItem((object)row.LT_STRUCT_UID, row.LT_VALUE_TEXT);
			val2.StyleId = text;
			impactLookupType2.Add(val2);
		}
		_ImportanceMatrixGrid.GridDataSerializer.RegisterPropLookupType(new LookupTypeInfo("ImpactLookupType", (IEnumerable<LookupTypeItem>)ImpactLookupType));
	}

	protected void InitGridInitializationParams()
	{
		_initializationParams = new Dictionary<string, object>(3);
		_initializationParams.Add("PWASitePath", "");
		_initializationParams.Add("WebServiceName", "PWA.ASMX");
		_initializationParams.Add("ImpactLookupStyles", ImpactLookupStyles);
		_initializationParams.Add("GridName", PageProp.Title);
		_initializationParams.Add("ServerInReadOnlyMode", base.PjContext != null && base.PjContext.IsReadOnly);
	}

	protected virtual IList<GridColumn> GetGridColumns(DataTable table)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		foreach (DataColumn column in table.Columns)
		{
			bool flag = column.ColumnName.Equals(PROJ_UID_ColumnName, StringComparison.OrdinalIgnoreCase);
			bool flag2 = column.ColumnName.Equals(PROJ_NAME_ColumnName, StringComparison.OrdinalIgnoreCase);
			if (!flag)
			{
				GridColumn val = new GridColumn();
				val.FieldKey = column.ColumnName;
				((BaseGridColumn)val).Name = column.Caption;
				val.IsVisible = true;
				val.IsHidable = false;
				val.IsResizable = true;
				((BaseGridColumn)val).Width = ((!flag2) ? 200 : 250);
				list.Add(val);
			}
		}
		return list;
	}

	protected virtual IList<GridField> GetGridFields(DataTable table)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		ValueLocalizer val = null;
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(base.PjContext);
		foreach (DataColumn column in table.Columns)
		{
			DataColumn dc = column;
			bool flag = dc.ColumnName.Equals(PROJ_UID_ColumnName, StringComparison.OrdinalIgnoreCase);
			bool flag2 = dc.ColumnName.Equals(PROJ_NAME_ColumnName, StringComparison.OrdinalIgnoreCase);
			GridField val2 = new GridField();
			val2.FieldKey = dc.ColumnName;
			val2.EditMode = (EditMode)((!flag && !flag2) ? 1 : 0);
			val2.SerializeDataValue = true;
			val2.PropertyTypeId = ((!flag && !flag2) ? "ImpactLookupType" : ConvTypeMap[dc.DataType].ToString());
			val2.SerializeLocalizedValue = true;
			object localizer;
			if (flag || flag2)
			{
				localizer = (object)(ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConvTypeMap[dc.DataType], toConvert));
			}
			else
			{
				if (val == null)
				{
					val = (ValueLocalizer)delegate(DataRow row, object toConvert)
					{
						string result = string.Empty;
						foreach (LookupTypeItem item in ImpactLookupType)
						{
							if (item.Value.Equals(toConvert))
							{
								result = ((object)item).ToString();
								break;
							}
						}
						return result;
					};
				}
				ValueLocalizer val3 = (val2.Localizer = val);
				localizer = val3;
			}
			val2.Localizer = (ValueLocalizer)localizer;
			if (flag2)
			{
				val2.DefaultCellStyleId = "HeaderStyle";
			}
			list.Add(val2);
		}
		return list;
	}
}
