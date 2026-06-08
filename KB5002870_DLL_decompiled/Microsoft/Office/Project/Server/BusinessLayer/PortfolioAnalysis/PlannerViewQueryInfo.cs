using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal abstract class PlannerViewQueryInfo : AnalysisDashboardQueryInfo
{
	protected LookupTypeInfo dateLookupType;

	protected TimeScaleClass.TimeScale timeScale;

	public PlannerViewQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, AnalysisDataSet analysisDataSet, LookupTableMultiLangDataSet lookupTableDataSet, TimeSpan utcOffset)
		: base(context, projectUids, filter, lookupTableDataSet, analysisDataSet, utcOffset)
	{
		timeScale = (TimeScaleClass.TimeScale)analysisDataSet.Analysis[0].TIME_SCALE;
		dateLookupType = Optimizer.BuildDateLookupType(analysisDataSet.Analysis[0].HORIZON_START_DATE, analysisDataSet.Analysis[0].HORIZON_END_DATE, timeScale, base.Context);
	}

	public PlannerViewQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, TimeScaleClass.TimeScale timeScale, DateTime horizonStartDate, DateTime horizonEndDate, LookupTableMultiLangDataSet lookupTableDataSet, Guid? forcedInAliasLookupTable, Guid? forcedOutAliasLookupTable, TimeSpan utcOffset)
		: base(context, projectUids, filter, lookupTableDataSet, forcedInAliasLookupTable, forcedOutAliasLookupTable, utcOffset)
	{
		this.timeScale = timeScale;
		dateLookupType = Optimizer.BuildDateLookupType(horizonStartDate, horizonEndDate, timeScale, base.Context);
	}

	protected override void AddPortfolioColumnsToDataSet(DataSet dataSet)
	{
		DataTable dataTable = dataSet.Tables[Name];
		dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName, typeof(double)));
		dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName, typeof(Guid)));
		dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Planner.OriginalStartDateColumnName, typeof(DateTime)));
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		IEnumerable<FieldDataElement> first = base.BuildFields().Apply(delegate(FieldDataElement field)
		{
			field.EditMode = (EditMode)0;
		});
		return first.Concat(new FieldDataElement[4]
		{
			new FieldDataElement(Name, Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName)
			{
				ConversionType = ConversionType.PercentWithDecimals,
				EditMode = (EditMode)0,
				SendLocalized = true,
				RollupType = RollupType.Sum
			},
			new FieldDataElement(Name, Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName)
			{
				ConversionType = ConversionType.Number,
				EditMode = (EditMode)0
			},
			new FieldDataElement(Name, Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName)
			{
				ConversionType = ConversionType.Guid,
				EditMode = (EditMode)3,
				SendLocalized = true
			},
			new FieldDataElement(Name, Planner.OriginalStartDateColumnName)
			{
				ConversionType = ConversionType.StartDate,
				EditMode = (EditMode)0,
				SendLocalized = true
			}
		});
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewManager viewManager, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewManager, viewProperties);
		val.RegisterPropLookupType(dateLookupType);
		val.GridFieldMap[Planner.OriginalStartDateColumnName].AssociateWithLookupTypeInfo(dateLookupType);
		val.GridFieldMap[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName].AssociateWithLookupTypeInfo(base.ForcedStatusLookupTypeInfo);
		val.GridFieldMap[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName].PropertyTypeId = ConversionType.String.ToString();
		return val;
	}

	protected override IList<GridColumn> InitializePortfolioGridColumns()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		GridColumn val = new GridColumn();
		val.FieldKey = Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName;
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("OPTIMIZER_PRIORITY_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 75;
		val.IsHidable = false;
		list.Add(val);
		GridColumn val2 = new GridColumn();
		val2.FieldKey = Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName;
		((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("OPTIMIZER_FORCE_STATUS_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val2).Width = 75;
		val2.IsHidable = false;
		list.Add(val2);
		GridColumn val3 = new GridColumn();
		val3.FieldKey = Planner.OriginalStartDateColumnName;
		((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("PLANNER_ORIGINAL_START_DATE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val3).Width = 75;
		val3.IsHidable = false;
		list.Add(val3);
		return list;
	}
}
