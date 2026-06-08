using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class PlannerDashboardQueryInfo : PlannerViewQueryInfo
{
	private static readonly IDictionary<ImportantColumn, string> importantColumnMap = new Dictionary<ImportantColumn, string>
	{
		{
			ImportantColumn.OutlineText,
			"PROJ_NAME"
		},
		{
			ImportantColumn.Key,
			"PROJ_UID"
		},
		{
			ImportantColumn.Start,
			"TASK_START_DATE"
		},
		{
			ImportantColumn.Finish,
			"TASK_FINISH_DATE"
		},
		{
			ImportantColumn.ProjectType,
			"PROJ_TYPE"
		}
	};

	private AnalysisDataSet analysisDataSet;

	private PlannerSolutionDataSet dsSolution;

	private IDictionary<Guid, int> compareToProjectStatuses;

	private IDictionary<Guid, bool> unchangedStartDates;

	private LookupTypeInfo hasRequirementsLookupType;

	private DateTime ganttStartDate;

	private DateTime ganttEndDate;

	public IDictionary<Guid, object[]> Constraints { get; private set; }

	public int DefaultGanttZoomLevel { get; private set; }

	protected override IEnumerable<Guid> DeletedProjectUids => from row in dsSolution.SolutionProjects.Rows.OfType<PlannerSolutionDataSet.SolutionProjectsRow>()
		where row.IsPROJ_NAMENull()
		select row.PROJ_UID;

	public override bool GanttEnabled => true;

	public override GanttSourceType GanttSource => GanttSourceType.Task;

	public DateTime GanttStartDate { get; private set; }

	public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnMap;

	public IDictionary<string, object[]> SolutionData { get; private set; }

	public IDictionary<string, string> SolutionList { get; private set; }

	public PlannerDashboardQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Filter filter, AnalysisDataSet analysisDataSet, PlannerSolutionDataSet dsSolution, IDictionary<Guid, int> compareToProjectStatuses, IDictionary<Guid, bool> unchangedStartDates, LookupTableMultiLangDataSet lookupTableDataSet, TimeSpan utcOffset)
		: base(context, projectUids, filter, analysisDataSet, lookupTableDataSet, utcOffset)
	{
		this.analysisDataSet = analysisDataSet;
		this.dsSolution = dsSolution;
		this.compareToProjectStatuses = compareToProjectStatuses;
		this.unchangedStartDates = unchangedStartDates;
		InitializeHasRequirementsLookupType();
	}

	protected override void AddPortfolioColumnsToDataSet(DataSet dataSet)
	{
		base.AddPortfolioColumnsToDataSet(dataSet);
		DataTable dataTable = dataSet.Tables[Name];
		dataTable.Columns["TASK_START_DATE"].ReadOnly = false;
		dataTable.Columns["TASK_FINISH_DATE"].ReadOnly = false;
		dataTable.Columns["TASK_COMPLETE_THROUGH"].ReadOnly = false;
		if (compareToProjectStatuses != null && compareToProjectStatuses.Count > 0)
		{
			dataTable.Columns.Add(new DataColumn(Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName, typeof(sbyte)));
		}
		dataTable.Columns.Add(new DataColumn(Planner.HasRequirementsColumnName, typeof(int)));
		dataTable.Columns.Add(new DataColumn("_GRIDROWSTYLEID", typeof(object)));
	}

	protected override void AddPortfolioColumnValues(DataSet dataSet)
	{
		ganttStartDate = DateTime.MaxValue;
		ganttEndDate = DateTime.MinValue;
		Guid sOLUTION_UID = dsSolution.Solutions[0].SOLUTION_UID;
		Guid aNALYSIS_UID = dsSolution.Solutions[0].ANALYSIS_UID;
		int num = ((timeScale == TimeScaleClass.TimeScale.Months) ? 1 : 3);
		analysisDataSet.Relations.Add(new DataRelation("AnProjReq", new DataColumn[2]
		{
			analysisDataSet.AnalysisProjects.ANALYSIS_UIDColumn,
			analysisDataSet.AnalysisProjects.PROJ_UIDColumn
		}, new DataColumn[2]
		{
			analysisDataSet.AnalysisProjectRequirementsByRole.ANALYSIS_UIDColumn,
			analysisDataSet.AnalysisProjectRequirementsByRole.PROJ_UIDColumn
		}));
		foreach (DataRow row in dataSet.Tables[Name].Rows)
		{
			Guid guid = (Guid)row["PROJ_UID"];
			AnalysisDataSet.AnalysisProjectsRow analysisProjectsRow = analysisDataSet.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(aNALYSIS_UID, guid);
			PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow = dsSolution.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, guid);
			if (analysisProjectsRow == null || solutionProjectsRow == null)
			{
				base.Context.Error.AddArrayItemErrorTag(1681289059u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, guid, "ProjectUids", PSErrorID.PlannerInvalidProjectUid);
				continue;
			}
			row[Microsoft.Office.Project.Server.Library.Optimizer.PriorityColumnName] = analysisProjectsRow.PRIORITY * 100.0;
			row[Microsoft.Office.Project.Server.Library.Optimizer.StatusColumnName] = solutionProjectsRow.STATUS;
			row[Planner.OriginalStartDateColumnName] = analysisProjectsRow.START_DATE;
			row["TASK_START_DATE"] = ((unchangedStartDates != null && unchangedStartDates.ContainsKey(guid)) ? analysisProjectsRow.START_DATE : solutionProjectsRow.NEW_START_DATE);
			row["TASK_FINISH_DATE"] = ((DateTime)row["TASK_START_DATE"]).AddMonths(num * analysisProjectsRow.DURATION);
			row.SetField<DateTime?>("TASK_COMPLETE_THROUGH", null);
			row[Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName] = GetForcedLtStructUid(solutionProjectsRow);
			if (compareToProjectStatuses != null && compareToProjectStatuses.Count > 0)
			{
				sbyte b = System.Convert.ToSByte(solutionProjectsRow.STATUS - compareToProjectStatuses[guid]);
				row[Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName] = b;
			}
			row["_GRIDROWSTYLEID"] = ((solutionProjectsRow.LOCKED == 1) ? "locked" : null);
			row[Planner.HasRequirementsColumnName] = ((analysisProjectsRow.GetChildRows(analysisDataSet.Relations["AnProjReq"]).Length != 0) ? 1 : 0);
			if (analysisDataSet.Analysis[0].HORIZON_START_DATE < solutionProjectsRow.NEW_START_DATE && solutionProjectsRow.NEW_START_DATE < ganttStartDate)
			{
				ganttStartDate = solutionProjectsRow.NEW_START_DATE;
			}
			if ((DateTime)row["TASK_FINISH_DATE"] < analysisDataSet.Analysis[0].HORIZON_END_DATE && ganttEndDate < (DateTime)row["TASK_FINISH_DATE"])
			{
				ganttEndDate = (DateTime)row["TASK_FINISH_DATE"];
			}
		}
		if (ganttStartDate == DateTime.MaxValue)
		{
			ganttStartDate = analysisDataSet.Analysis[0].HORIZON_START_DATE;
		}
		if (ganttEndDate == DateTime.MinValue)
		{
			ganttEndDate = analysisDataSet.Analysis[0].HORIZON_END_DATE;
		}
		InitializeSolutionData(ganttStartDate, ganttEndDate);
	}

	protected override IEnumerable<FieldDataElement> BuildFields()
	{
		List<FieldDataElement> list = new List<FieldDataElement>();
		list.Add(new FieldDataElement(Name, Planner.HasRequirementsColumnName)
		{
			ConversionType = ConversionType.Number,
			EditMode = (EditMode)0,
			SendLocalized = true
		});
		list.Add(new FieldDataElement(Name, "TASK_START_DATE")
		{
			ConversionType = ConversionType.StartDate,
			EditMode = (EditMode)3,
			SendLocalized = true
		});
		list.Add(new FieldDataElement(Name, "TASK_FINISH_DATE")
		{
			ConversionType = ConversionType.FinishDate,
			EditMode = (EditMode)0,
			RollupType = RollupType.Maximum
		});
		List<FieldDataElement> list2 = list;
		if (compareToProjectStatuses != null && compareToProjectStatuses.Count > 0)
		{
			list2.Add(new FieldDataElement(Name, Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName)
			{
				ConversionType = ConversionType.Number,
				EditMode = (EditMode)0,
				SendLocalized = true
			});
		}
		return base.BuildFields().Concat(list2);
	}

	public override DateTime[] GetEarliestAndLatestDates()
	{
		return new DateTime[2]
		{
			analysisDataSet.Analysis[0].HORIZON_START_DATE,
			analysisDataSet.Analysis[0].HORIZON_END_DATE
		};
	}

	protected override Guid GetGanttSchemeUid(ViewManager viewManager)
	{
		return ViewConstants.GanttSchemeUidProjectCenter;
	}

	public override GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewManager viewManager, ViewPropertyGroup viewProperties)
	{
		GridSerializer val = base.InitializeGridSerializer(sortOrder, viewManager, viewProperties);
		val.RegisterPropLookupType(hasRequirementsLookupType);
		val.GridFieldMap["TASK_START_DATE"].AssociateWithLookupTypeInfo(dateLookupType);
		val.GridFieldMap[Planner.HasRequirementsColumnName].AssociateWithLookupTypeInfo(hasRequirementsLookupType);
		if (compareToProjectStatuses != null && compareToProjectStatuses.Count > 0)
		{
			val.GridFieldMap[Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName].AssociateWithLookupTypeInfo(base.MovedStatusLookupTypeInfo);
		}
		return val;
	}

	private void InitializeHasRequirementsLookupType()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		LookupTypeItem[] array = (LookupTypeItem[])(object)new LookupTypeItem[2];
		LookupTypeItem val = new LookupTypeItem((object)0, PSResourceManager.PSI.GetString("SHARED_NO", base.Context.LanguageCulture));
		val.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.StatusIn;
		array[0] = val;
		LookupTypeItem val2 = new LookupTypeItem((object)1, PSResourceManager.PSI.GetString("SHARED_YES", base.Context.LanguageCulture));
		val2.StyleId = Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.StatusOut;
		array[1] = val2;
		hasRequirementsLookupType = new LookupTypeInfo("HasReqLookupType", (IEnumerable<LookupTypeItem>)array);
	}

	protected override IList<GridColumn> InitializePortfolioGridColumns()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		IList<GridColumn> list = base.InitializePortfolioGridColumns();
		GridColumn val = new GridColumn();
		val.FieldKey = "TASK_START_DATE";
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("PLANNER_START_DATE_COLUMN_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val).Width = 75;
		val.IsHidable = false;
		list.Add(val);
		if (base.MainTable.Columns.Contains(Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName))
		{
			GridColumn val2 = new GridColumn();
			val2.FieldKey = Microsoft.Office.Project.Server.Library.Optimizer.MovedStatusColumnName;
			((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("OPTIMIZER_MOVED_STATUS_COLUMN_CAPTION", base.Context.LanguageCulture);
			((BaseGridColumn)val2).Width = 75;
			val2.IsHidable = false;
			list.Add(val2);
		}
		GridColumn val3 = new GridColumn();
		val3.FieldKey = Planner.HasRequirementsColumnName;
		((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("PLANNER_PROJ_HAS_REQ_CAPTION", base.Context.LanguageCulture);
		((BaseGridColumn)val3).Width = 75;
		val3.IsHidable = false;
		list.Add(val3);
		return list;
	}

	private void InitializeSolutionData(DateTime ganttStartDate, DateTime ganttEndDate)
	{
		TextConverter textConverter = new TextConverter(base.Context);
		textConverter.SetCurrency(base.ServerCurrency);
		textConverter.Cost.MultiplierEnabled = false;
		AnalysisDataSet.AnalysisRow analysisRow = analysisDataSet.Analysis[0];
		PlannerSolutionDataSet.SolutionsRow solutionsRow = dsSolution.Solutions[0];
		string text = ((solutionsRow.CONSTRAINT_TYPE == 0) ? textConverter.Cost.ToString(solutionsRow.CONSTRAINT_VALUE) : textConverter.Number.ToString(solutionsRow.CONSTRAINT_VALUE));
		Constraints = new Dictionary<Guid, object[]> { 
		{
			Planner.ConstraintUidAdditResCost,
			new string[1] { text }
		} };
		Guid optimizerSolutionUid = solutionsRow.OPTIMIZER_SOLUTION_UID;
		Guid temporaryPlannerSolutionUid = base.Context.Dal.Operational.Optimizer.GetTemporaryPlannerSolutionUid(optimizerSolutionUid, base.Context.ResId);
		object[] value = new object[6]
		{
			solutionsRow.OPT_ENF_SCHEDULING_CONS.ToString().ToLowerInvariant(),
			solutionsRow.OPT_ENF_PROJ_DEP.ToString().ToLowerInvariant(),
			solutionsRow.CONSTRAINT_TYPE,
			solutionsRow.HIRING_TYPE,
			solutionsRow.RATE_TABLE,
			solutionsRow.ALLOCATION_THRESHOLD * 100.0
		};
		object[] value2 = new object[3]
		{
			analysisRow.ROLE_CUSTOM_FIELD_UID,
			analysisRow.FILTER_RESOURCES_BY_DEP ? analysisRow.DEPARTMENT_UID : Guid.Empty,
			analysisRow.FILTER_RESOURCES_BY_RBS ? analysisRow.FILTER_RESOURCES_RBS_VAL : Guid.Empty
		};
		SolutionData = new Dictionary<string, object[]>
		{
			{
				"SolName",
				new string[1] { (solutionsRow.SOLUTION_UID == temporaryPlannerSolutionUid) ? PSResourceManager.PSI.GetString("PLANNER_SOLUTION_CURRENT", base.Context.LanguageCulture) : solutionsRow.SOLUTION_NAME }
			},
			{
				"SolTemp",
				new string[1] { temporaryPlannerSolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture) }
			},
			{ "SolOptions", value },
			{
				"SolProjects",
				base.ProjectUids.Cast<object>().ToArray()
			},
			{ "SolRoleFilterOptions", value2 }
		};
		SolutionList = (from row in analysisDataSet.AnalysisPlannerSolutions.Rows.OfType<AnalysisDataSet.AnalysisPlannerSolutionsRow>()
			where row.OPTIMIZER_SOLUTION_UID == optimizerSolutionUid
			select row).ToDictionary((AnalysisDataSet.AnalysisPlannerSolutionsRow row) => row.SOLUTION_UID.ToString(string.Empty, CultureInfo.InvariantCulture), (AnalysisDataSet.AnalysisPlannerSolutionsRow row) => row.SOLUTION_NAME);
		if (temporaryPlannerSolutionUid != Guid.Empty)
		{
			SolutionList.Add(temporaryPlannerSolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture), PSResourceManager.PSI.GetString("PLANNER_SOLUTION_CURRENT", base.Context.LanguageCulture));
		}
		GanttStartDate = ganttStartDate;
		int num = Math.Abs(12 * (ganttStartDate.Year - ganttEndDate.Year) + ganttStartDate.Month - ganttEndDate.Month) + ((ganttStartDate.Day < ganttEndDate.Day) ? 1 : 0);
		if (num > 48)
		{
			DefaultGanttZoomLevel = 9;
		}
		else if (num > 24)
		{
			DefaultGanttZoomLevel = 8;
		}
		else if (num > 12)
		{
			DefaultGanttZoomLevel = 7;
		}
		else if (num > 3)
		{
			DefaultGanttZoomLevel = 6;
		}
		else if (num > 1)
		{
			DefaultGanttZoomLevel = 5;
		}
		else
		{
			DefaultGanttZoomLevel = 4;
		}
	}

	public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
	{
		base.PopulateGroupingRows(gs, nodes);
		foreach (GroupingNode node in nodes)
		{
			GroupBy val = node.Criteria[node.Criteria.Count - 1];
			int num = System.Convert.ToInt32(val.DataValue, CultureInfo.InvariantCulture);
			((HierarchyNode)node).Row[ImportantColumnNames[ImportantColumn.OutlineText]] = ((num == 1) ? PSResourceManager.PSI.GetString("PLANNER_PROJECTS_IN_SOL_CAPTION", base.Context.LanguageCulture) : PSResourceManager.PSI.GetString("PLANNER_PROJECTS_OUT_SOL_CAPTION", base.Context.LanguageCulture));
			((HierarchyNode)node).Row["_GRIDROWSTYLEID"] = ((num == 1) ? Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupSelected : Microsoft.Office.Project.Server.Library.Optimizer.GridCellStyleIds.GroupUnselected);
		}
	}
}
