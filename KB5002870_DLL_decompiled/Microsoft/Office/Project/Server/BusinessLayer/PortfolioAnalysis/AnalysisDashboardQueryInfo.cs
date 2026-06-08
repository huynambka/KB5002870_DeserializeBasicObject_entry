using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal abstract class AnalysisDashboardQueryInfo : AnalysisViewQueryInfo
{
	private LookupTableMultiLangDataSet lookupTableDataSet;

	private Guid? forcedInAliasLookupTable;

	private Guid? forcedOutAliasLookupTable;

	protected LookupTypeInfo MovedStatusLookupTypeInfo { get; private set; }

	protected LookupTypeInfo ForcedStatusLookupTypeInfo { get; private set; }

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName }, (IEnumerable<bool>)new bool[1] { true });

	protected abstract IEnumerable<Guid> DeletedProjectUids { get; }

	public override bool EditingEnabled => true;

	protected override FieldOrderCollection GroupOrder => new FieldOrderCollection((IEnumerable<string>)new string[1] { Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName }, (IEnumerable<bool>)new bool[1] { true });

	public override bool ShouldDoPostSliceCustomFieldsQuery => false;

	protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.ANALYSIS;

	public AnalysisDashboardQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, LookupTableMultiLangDataSet lookupTableDataSet, Guid? forcedInAliasLookupTable, Guid? forcedOutAliasLookupTable, TimeSpan utcOffset)
		: base(context, projectUids, filter, utcOffset)
	{
		this.forcedInAliasLookupTable = forcedInAliasLookupTable;
		this.forcedOutAliasLookupTable = forcedOutAliasLookupTable;
		this.lookupTableDataSet = lookupTableDataSet;
		InitializeForcedStatusLookupType();
		InitializeMovedStatusLookupType();
	}

	public AnalysisDashboardQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, LookupTableMultiLangDataSet lookupTableDataSet, AnalysisDataSet analysisDataSet, TimeSpan utcOffset)
		: this(context, projectUids, filter, lookupTableDataSet, GetForcedInAlias(analysisDataSet), GetForcedOutAlias(analysisDataSet), utcOffset)
	{
	}

	protected abstract void AddPortfolioColumnsToDataSet(DataSet dataSet);

	protected abstract void AddPortfolioColumnValues(DataSet dataSet);

	private static void AddPortfolioGridCellStyles(GridSerializer gridSerializer)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		IDictionary<string, CellStyle> cellStyles = gridSerializer.CellStyles;
		string groupSelected = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupSelected;
		CellStyle val = new CellStyle();
		val.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.GroupSelectedBackground;
		val.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.GroupSelectedForeground;
		cellStyles.Add(groupSelected, val);
		IDictionary<string, CellStyle> cellStyles2 = gridSerializer.CellStyles;
		string groupUnselected = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupUnselected;
		CellStyle val2 = new CellStyle();
		val2.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.GroupUnselectedBackground;
		val2.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.GroupUnselectedForeground;
		cellStyles2.Add(groupUnselected, val2);
		IDictionary<string, CellStyle> cellStyles3 = gridSerializer.CellStyles;
		string forcedIn = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.ForcedIn;
		CellStyle val3 = new CellStyle();
		val3.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.ForceInBackground;
		val3.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.ForceInForeground;
		cellStyles3.Add(forcedIn, val3);
		IDictionary<string, CellStyle> cellStyles4 = gridSerializer.CellStyles;
		string forcedOut = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.ForcedOut;
		CellStyle val4 = new CellStyle();
		val4.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.ForceOutBackground;
		val4.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.ForceOutForeground;
		cellStyles4.Add(forcedOut, val4);
		gridSerializer.CellStyles.Add(Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.Auto, new CellStyle());
		IDictionary<string, CellStyle> cellStyles5 = gridSerializer.CellStyles;
		string movedIn = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.MovedIn;
		CellStyle val5 = new CellStyle();
		val5.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.MovedInBackground;
		val5.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.MovedInForeground;
		cellStyles5.Add(movedIn, val5);
		IDictionary<string, CellStyle> cellStyles6 = gridSerializer.CellStyles;
		string movedOut = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.MovedOut;
		CellStyle val6 = new CellStyle();
		val6.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.MovedOutBackground;
		val6.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.MovedOutForeground;
		cellStyles6.Add(movedOut, val6);
		gridSerializer.CellStyles.Add(Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.Unchanged, new CellStyle());
		IDictionary<string, CellStyle> cellStyles7 = gridSerializer.CellStyles;
		string statusIn = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.StatusIn;
		CellStyle val7 = new CellStyle();
		val7.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.StatusInBackground;
		val7.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.StatusInForeground;
		cellStyles7.Add(statusIn, val7);
		IDictionary<string, CellStyle> cellStyles8 = gridSerializer.CellStyles;
		string statusOut = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.StatusOut;
		CellStyle val8 = new CellStyle();
		val8.BackgroundColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.StatusOutBackground;
		val8.TextColor = Microsoft.Office.Project.Server.Library.Optimizer.Colors.StatusOutForeground;
		cellStyles8.Add(statusOut, val8);
		gridSerializer.CellStyles.Add(Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.Priority, new CellStyle());
	}

	private static Guid? GetForcedInAlias(AnalysisDataSet analysisDataSet)
	{
		if (!analysisDataSet.Analysis[0].IsFORCE_IN_ALIAS_LT_UIDNull())
		{
			return analysisDataSet.Analysis[0].FORCE_IN_ALIAS_LT_UID;
		}
		return null;
	}

	protected Guid GetForcedLtStructUid(DataRow solutionRow)
	{
		if (solutionRow.IsNull("FORCE_ALIAS_LT_VALUE_FULL") || lookupTableDataSet == null || !MatchForcedStatus(solutionRow.Field<Guid>("FORCE_ALIAS_LT_STRUCT_UID"), (Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus)solutionRow.Field<byte>("FORCE_STATUS")))
		{
			return (byte)solutionRow["FORCE_STATUS"] switch
			{
				0 => Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid, 
				1 => Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid, 
				_ => Microsoft.Office.Project.Server.Library.Optimizer.AutoUid, 
			};
		}
		return (Guid)solutionRow["FORCE_ALIAS_LT_STRUCT_UID"];
	}

	private static Guid? GetForcedOutAlias(AnalysisDataSet analysisDataSet)
	{
		if (!analysisDataSet.Analysis[0].IsFORCE_OUT_ALIAS_LT_UIDNull())
		{
			return analysisDataSet.Analysis[0].FORCE_OUT_ALIAS_LT_UID;
		}
		return null;
	}

	private void InitializeForcedStatusLookupType()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		List<LookupTypeItem> list = new List<LookupTypeItem>();
		LookupTypeItem val = new LookupTypeItem((object)Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid, PSResourceManager.PSI.GetString("OPTIMIZER_FORCE_STATUS_IN_TEXT", base.Context.LanguageCulture));
		val.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.ForcedIn;
		list.Add(val);
		if (lookupTableDataSet != null && forcedInAliasLookupTable.HasValue)
		{
			foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValue in lookupTableDataSet.LookupTableValues)
			{
				if (lookupTableValue.LT_UID == forcedInAliasLookupTable.Value)
				{
					LookupTypeItem val2 = new LookupTypeItem((object)lookupTableValue.LT_STRUCT_UID, lookupTableValue.LT_VALUE_FULL);
					val2.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.ForcedIn;
					list.Add(val2);
				}
			}
		}
		LookupTypeItem val3 = new LookupTypeItem((object)Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid, PSResourceManager.PSI.GetString("OPTIMIZER_FORCE_STATUS_OUT_TEXT", base.Context.LanguageCulture));
		val3.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.ForcedOut;
		list.Add(val3);
		if (lookupTableDataSet != null && forcedOutAliasLookupTable.HasValue)
		{
			foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValue2 in lookupTableDataSet.LookupTableValues)
			{
				if (lookupTableValue2.LT_UID == forcedOutAliasLookupTable.Value)
				{
					LookupTypeItem val4 = new LookupTypeItem((object)lookupTableValue2.LT_STRUCT_UID, lookupTableValue2.LT_VALUE_FULL);
					val4.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.ForcedOut;
					list.Add(val4);
				}
			}
		}
		LookupTypeItem val5 = new LookupTypeItem((object)Microsoft.Office.Project.Server.Library.Optimizer.AutoUid, PSResourceManager.PSI.GetString("OPTIMIZER_FORCE_STATUS_AUTO_TEXT", base.Context.LanguageCulture));
		val5.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.Auto;
		list.Add(val5);
		ForcedStatusLookupTypeInfo = new LookupTypeInfo("ForceStatusLookupType", (IEnumerable<LookupTypeItem>)list);
	}

	protected override IEnumerable<GridColumn> InitializeGridColumns(IEnumerable<PWAViewReportField> viewFields)
	{
		IEnumerable<GridColumn> source = base.InitializeGridColumns(viewFields);
		IEnumerable<GridColumn> portfolioColumns = InitializePortfolioGridColumns();
		List<GridColumn> list = source.Where((GridColumn column) => column.FieldKey != "TASK_START_DATE" || !portfolioColumns.Any((GridColumn c) => c.FieldKey == "TASK_START_DATE")).ToList();
		int num = list.FindIndex((GridColumn column) => column.FieldKey == "PROJ_NAME");
		if (num == -1)
		{
			base.Context.Error.AddGeneralErrorTag(1681289017u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Invalid Portfolio Analysis View: Missing Project Name", PSErrorID.GeneralInvalidObject);
			return portfolioColumns.Concat(list);
		}
		int count = num + 1;
		return list.Take(count).Concat(portfolioColumns).Concat(list.Skip(count));
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewManager viewManager, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewManager, viewProperties);
		AddPortfolioGridCellStyles(val);
		val.RegisterPropLookupType(MovedStatusLookupTypeInfo);
		val.RegisterPropLookupType(ForcedStatusLookupTypeInfo);
		return val;
	}

	private void InitializeMovedStatusLookupType()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		LookupTypeItem[] array = (LookupTypeItem[])(object)new LookupTypeItem[3];
		LookupTypeItem val = new LookupTypeItem((object)System.Convert.ToSByte(1), PSResourceManager.PSI.GetString("OPTIMIZER_MOVED_STATUS_IN_TEXT", base.Context.LanguageCulture));
		val.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.MovedIn;
		array[0] = val;
		LookupTypeItem val2 = new LookupTypeItem((object)System.Convert.ToSByte(-1), PSResourceManager.PSI.GetString("OPTIMIZER_MOVED_STATUS_OUT_TEXT", base.Context.LanguageCulture));
		val2.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.MovedOut;
		array[1] = val2;
		LookupTypeItem val3 = new LookupTypeItem((object)System.Convert.ToSByte(0), PSResourceManager.PSI.GetString("OPTIMIZER_MOVED_STATUS_UNCHANGED_TEXT", base.Context.LanguageCulture));
		val3.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.Unchanged;
		array[2] = val3;
		MovedStatusLookupTypeInfo = new LookupTypeInfo("MovedStatusLookupType", (IEnumerable<LookupTypeItem>)array);
	}

	protected abstract IList<GridColumn> InitializePortfolioGridColumns();

	private bool MatchForcedStatus(Guid lookupTableStructUid, Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus foredStatus)
	{
		LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = lookupTableDataSet.LookupTableValues.FindByLT_STRUCT_UIDLCID(lookupTableStructUid, base.Context.LCID);
		if (lookupTableValuesRow == null || (foredStatus == Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceIn && !forcedInAliasLookupTable.HasValue) || (foredStatus == Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceIn && lookupTableValuesRow.LT_UID != forcedInAliasLookupTable.Value))
		{
			return false;
		}
		if (lookupTableValuesRow == null || (foredStatus == Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceOut && !forcedOutAliasLookupTable.HasValue) || (foredStatus == Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceOut && lookupTableValuesRow.LT_UID != forcedOutAliasLookupTable.Value))
		{
			return false;
		}
		if (foredStatus == Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.Auto)
		{
			return false;
		}
		return true;
	}

	public override DataSet Query()
	{
		DataSet dataSet = base.Query();
		IEnumerable<Guid> deletedProjectUids = DeletedProjectUids;
		if (deletedProjectUids != null)
		{
			deletedProjects = deletedProjectUids.ToSet();
			if (deletedProjects.Count != 0)
			{
				foreach (Guid deletedProject in deletedProjects)
				{
					DataRow dataRow = dataSet.Tables[Name].NewRow();
					dataRow["PROJ_UID"] = deletedProject;
					dataRow["PROJ_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_PROJECT", base.Context.LanguageCulture);
					dataRow["PROJ_TYPE"] = 0;
					dataRow["PROJ_OPT_CURRENCY_CODE"] = base.ServerCurrency;
					dataSet.Tables[Name].Rows.Add(dataRow);
				}
			}
		}
		if (dataSet != null)
		{
			AddPortfolioColumnsToDataSet(dataSet);
			AddPortfolioColumnValues(dataSet);
		}
		return dataSet;
	}
}
