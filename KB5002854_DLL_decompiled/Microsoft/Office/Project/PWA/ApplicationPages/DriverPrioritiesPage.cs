using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class DriverPrioritiesPage : AnalysisWizardPage
{
	protected const int CONSISTENCY_CHART_WIDTH = 492;

	protected const double CONSISTENCY_RATIO_THRESHHOLD = 0.75;

	protected Guid prioritizationUid;

	protected DriverPrioritizationDataSet dsPrioritization;

	protected DataTable dtPrioritiesTable;

	protected double ConsistencyRatioDbl;

	protected bool bPrioritizationIsManual;

	private bool bPrioritizationHasOneOrMoreInactiveDrivers;

	protected PageProperty PageProp;

	protected Panel lockedExplanation;

	protected Literal ConsistencyRatio;

	protected HtmlControl ConsistencyDiv;

	protected HtmlTableRow idRowInconsistency;

	protected HtmlTable idTableInconsistency;

	protected HtmlTableRow idPrioritizationContainsInactiveDrivers;

	protected JSGrid _PrioritiesGrid;

	private IDictionary<string, object> _initProperties;

	private IDictionary<Type, ConversionType> _convTypeMap;

	internal override ClientApi? JsApiType => ClientApi.DriverPriorities;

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
			return PageGuid.DriverPriorities;
		}
	}

	protected bool IsLocked => dsPrioritization.Prioritization[0].PRIORITIZATION_IS_USED_IN_ANALYSIS;

	protected bool IsPrioritizationComplete => dsPrioritization.Prioritization[0].PRIORITIZATION_IS_COMPLETE;

	protected int GetConsistencyChartLeftIndex()
	{
		if (!(ConsistencyRatioDbl < 0.0))
		{
			if (!(ConsistencyRatioDbl > 1.0))
			{
				return Convert.ToInt32(ConsistencyRatioDbl * 492.0);
			}
			return 492;
		}
		return 0;
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_DRIVERPRIORITIES");
		ProcessParameters();
		PreparePrioritizationData();
		InitRibbon();
		InitJSGrid(dtPrioritiesTable);
		lockedExplanation.Visible = IsLocked;
		LogUserEngagement("DriverPriorities");
		base.PJWebPage_OnLoad(e);
	}

	private void InitRibbon()
	{
		RibbonItem[] trimmedItems = (bPrioritizationIsManual ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_DriverPriorities_Home_Navigate_ReviewPriorities } : new RibbonItem[3]
		{
			RibbonItem.Ribbon_Tabs_DriverPriorities_Home_Values,
			RibbonItem.Ribbon_Tabs_DriverPriorities_Home_Values_Normalize,
			RibbonItem.Ribbon_Tabs_DriverPriorities_Home_Prioritization_Save
		});
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_DriverPriorities_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_DriverPriorities_Home }, null, trimmedItems);
	}

	private void ProcessParameters()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string qS = GetQS("PrioritizationUid");
			if (!string.IsNullOrEmpty(qS))
			{
				prioritizationUid = new Guid(qS);
				return;
			}
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}

	private void PreparePrioritizationData()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		dsPrioritization = new DriverPrioritizationDataSet();
		try
		{
			dsPrioritization = base.PjContext.PSI.DriverWebService.ReadPrioritization(prioritizationUid);
			PageProp.Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PAGE_TITLE_PRIORITIZATION"), new object[1] { dsPrioritization.Prioritization[0].PRIORITIZATION_NAME });
			bPrioritizationIsManual = dsPrioritization.Prioritization[0].PRIORITIZATION_IS_MANUAL;
			if (bPrioritizationIsManual)
			{
				ConsistencyDiv.Visible = false;
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry in dsPrioritization.PrioritizationEntries)
		{
			if (!prioritizationEntry.DRIVER_IS_ACTIVE)
			{
				bPrioritizationHasOneOrMoreInactiveDrivers = true;
				break;
			}
		}
		idPrioritizationContainsInactiveDrivers.Style.Add(HtmlTextWriterStyle.Display, bPrioritizationHasOneOrMoreInactiveDrivers ? "" : "none");
		TextConverter textConverter = new TextConverter(PJContext.Current);
		ConsistencyRatioDbl = dsPrioritization.Prioritization[0].CONSISTENCY_RATIO;
		ConsistencyRatio.Text = textConverter.ToString(ConversionType.Percent, -1, ConsistencyRatioDbl * 100.0);
		bool flag = ConsistencyRatioDbl < 0.75;
		idRowInconsistency.Style.Add("display", flag ? "" : "none");
		idTableInconsistency.Style.Add("display", flag ? "" : "none");
		dtPrioritiesTable = dsPrioritization.PrioritizationEntries.Copy();
		dtPrioritiesTable.TableName = "Priorities";
		dtPrioritiesTable.Constraints.Clear();
		for (int num = dtPrioritiesTable.Columns.Count - 1; num >= 0; num--)
		{
			DataColumn dataColumn = dtPrioritiesTable.Columns[num];
			if (dataColumn.ColumnName == dsPrioritization.PrioritizationEntries.DRIVER_UIDColumn.ColumnName)
			{
				dataColumn.ColumnName = "UID";
			}
			else if (dataColumn.ColumnName == dsPrioritization.PrioritizationEntries.DRIVER_NAMEColumn.ColumnName)
			{
				dataColumn.ColumnName = "NAME";
			}
			else if (dataColumn.ColumnName == dsPrioritization.PrioritizationEntries.DRIVER_PRIORITYColumn.ColumnName)
			{
				dataColumn.ColumnName = "PRIORITY";
			}
			else
			{
				dtPrioritiesTable.Columns.RemoveAt(num);
			}
		}
		dtPrioritiesTable.Columns["NAME"].Caption = PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_DRIVER_NAME");
		dtPrioritiesTable.Columns["PRIORITY"].Caption = PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIES_PRIORITY");
	}

	private void InitJSGrid(DataTable dtSource)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		foreach (DataRow row in dtSource.Rows)
		{
			if (row["PRIORITY"] != null && !(row["PRIORITY"] is DBNull))
			{
				row["PRIORITY"] = (double)row["PRIORITY"] * 100.0;
			}
		}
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
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		ValueLocalizer val = null;
		List<GridField> list = new List<GridField>();
		TextConverter tc = new TextConverter(base.PjContext);
		foreach (DataColumn column in table.Columns)
		{
			ValueLocalizer val2 = null;
			DataColumn dc = column;
			bool flag = dc.ColumnName.Equals("PRIORITY");
			bool flag2 = dc.ColumnName.Equals("NAME");
			GridField val3 = new GridField();
			val3.FieldKey = dc.ColumnName;
			val3.SerializeDataValue = true;
			if (flag)
			{
				val3.PropertyTypeId = "StrictPercent";
				val3.SerializeLocalizedValue = true;
				if (val == null)
				{
					val = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConversionType.Percent, toConvert));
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
			if (flag2)
			{
				val3.EditMode = (EditMode)0;
			}
			else if (flag)
			{
				val3.EditMode = (EditMode)(bPrioritizationIsManual ? 1 : 0);
			}
			list.Add(val3);
		}
		return list;
	}
}
