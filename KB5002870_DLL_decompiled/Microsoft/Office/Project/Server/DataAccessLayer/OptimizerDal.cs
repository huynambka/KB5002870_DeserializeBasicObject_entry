using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class OptimizerDal : OptimizerDalBase
{
	private static TableInfo _Dependencies = new TableInfo("OptimizerDependencies", "MSP_OPTIMIZER_DEPENDENCIES", new string[8] { "DEPENDENCY_UID", "ANALYSIS_UID", "DEPENDENCY_NAME", "DEPENDENCY_DESCRIPTION", "DEPENDENCY_TYPE", "MOD_DATE", "LAST_UPDATED_BY_RES_UID", "CREATED_BY_RES_UID" }, new string[1] { "DEPENDENCY_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _DependencyDetails = new TableInfo("OptimizerDependencyDetails", "MSP_OPTIMIZER_DEPENDENCY_DETAILS", new string[3] { "DEPENDENCY_UID", "PROJ_UID", "POSITION" }, new string[2] { "DEPENDENCY_UID", "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _Analysis = new TableInfo("Analysis", "MSP_ANALYSES", new string[25]
	{
		"ANALYSIS_UID", "ANALYSIS_NAME", "ANALYSIS_DESCRIPTION", "ANALYSIS_TYPE", "DEPARTMENT_UID", "PRIORITIZATION_TYPE", "PRIORITIZATION_UID", "PROJECT_IMPACT_CF_UID", "HARD_CONSTRAINT_CF_UID", "HORIZON_START_DATE",
		"HORIZON_END_DATE", "ROLE_CUSTOM_FIELD_UID", "TIME_SCALE", "FILTER_RESOURCES_BY_DEP", "FILTER_RESOURCES_BY_RBS", "FILTER_RESOURCES_RBS_VAL", "USE_ALT_PROJ_DATES_FOR_RES_PLAN", "ALT_PROJ_START_DATE_CF_UID", "ALT_PROJ_END_DATE_CF_UID", "BOOKING_TYPE",
		"MOD_DATE", "LAST_UPDATED_BY_RES_UID", "CREATED_BY_RES_UID", "FORCE_IN_ALIAS_LT_UID", "FORCE_OUT_ALIAS_LT_UID"
	}, new string[1] { "ANALYSIS_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _AnalysisProjects = new TableInfo("AnalysisProjects", "MSP_ANALYSIS_PROJECTS", new string[11]
	{
		"ANALYSIS_UID", "PROJ_UID", "PRIORITY", "ABSOLUTE_PRIORITY", "ORIGINAL_START_DATE", "ORIGINAL_END_DATE", "START_DATE", "DURATION", "SNET", "FNLT",
		"LOCKED"
	}, new string[2] { "ANALYSIS_UID", "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _AnalysisPriorityData = new TableInfo("AnalysisPriorityData", "MSP_ANALYSIS_PRIORITY_DATA", new string[5] { "ANALYSIS_UID", "MD_PROP_UID", "WEIGHT", "MIN_VALUE", "MAX_VALUE" }, new string[2] { "ANALYSIS_UID", "MD_PROP_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _AnalysisProjectImpactValues = new TableInfo("AnalysisProjectImpact", "MSP_ANALYSIS_PROJECT_IMPACT_VALUES", new string[4] { "ANALYSIS_UID", "PROJ_UID", "DRIVER_UID", "LT_STRUCT_UID" }, new string[3] { "ANALYSIS_UID", "PROJ_UID", "DRIVER_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _AnalysisMetrics = new TableInfo("AnalysisMetrics", "MSP_ANALYSIS_METRICS", new string[5] { "ANALYSIS_UID", "METRIC_UID", "METRIC_NAME", "METRIC_TYPE", "METRIC_USAGE" }, new string[2] { "ANALYSIS_UID", "METRIC_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _AnalysisProjectRequirementsByRole = new TableInfo("AnalysisProjectRequirementsByRole", "MSP_ANALYSIS_PROJECT_REQUIREMENTS_BY_ROLE", new string[7] { "REQUIREMENT_UID", "ANALYSIS_UID", "PROJ_UID", "CUSTOM_FIELD_UID", "LT_STRUCT_UID", "START_DATE", "PROJECT_REQUIREMENT" }, new string[1] { "REQUIREMENT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _AnalysisPlannerRoleRates = new TableInfo("AnalysisRoleRates", "MSP_ANALYSIS_PLANNER_ROLE_RATES", new string[5] { "ANALYSIS_UID", "CUSTOM_FIELD_UID", "LT_STRUCT_UID", "STANDARD_RATE", "RATE_TABLE" }, new string[4] { "ANALYSIS_UID", "CUSTOM_FIELD_UID", "LT_STRUCT_UID", "RATE_TABLE" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _AnalysisPlannerRemainingCapacityByRole = new TableInfo("AnalysisRemainingCapacityByRole", "MSP_ANALYSIS_PLANNER_REM_CAPACITY_BY_ROLE", new string[7] { "REM_CAPACITY_UID", "ANALYSIS_UID", "CUSTOM_FIELD_UID", "LT_STRUCT_UID", "START_DATE", "END_DATE", "REM_CAPACITY" }, new string[1] { "REM_CAPACITY_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _OptimizerSolution = new TableInfo("Solution", "MSP_ANALYSIS_OPTIMIZER_SOLUTIONS", new string[9] { "ANALYSIS_UID", "SOLUTION_UID", "SOLUTION_NAME", "SOLUTION_DESCRIPTION", "FRONTIER_UID", "OPT_USE_DEPENDENCIES", "MOD_DATE", "LAST_UPDATED_BY_RES_UID", "CREATED_BY_RES_UID" }, new string[1] { "SOLUTION_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _OptimizerSolutionConstraints = new TableInfo("SolutionConstraints", "MSP_ANALYSIS_OPTIMIZER_SOLUTION_CONSTRAINTS", new string[4] { "SOLUTION_UID", "MD_PROP_UID", "MD_PROP_POS", "MAX_VALUE" }, new string[2] { "SOLUTION_UID", "MD_PROP_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _OptimizerSolutionConstraintValues = new TableInfo("SolutionConstraintValues", "MSP_ANALYSIS_OPTIMIZER_SOLUTION_CONSTRAINT_VALUES", new string[4] { "SOLUTION_UID", "MD_PROP_UID", "PROJ_UID", "NUM_VALUE" }, new string[3] { "SOLUTION_UID", "MD_PROP_UID", "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _OptimizerSolutionProjects = new TableInfo("SolutionProjects", "MSP_ANALYSIS_OPTIMIZER_SOLUTION_PROJECTS", new string[5] { "SOLUTION_UID", "PROJ_UID", "STATUS", "FORCE_STATUS", "FORCE_ALIAS_LT_STRUCT_UID" }, new string[2] { "SOLUTION_UID", "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _OptimizerSolutionStrategicAlignment = new TableInfo("SolutionStrategicAlignment", "MSP_ANALYSIS_OPTIMIZER_SOLUTION_STRATEGIC_ALIGNMENT", new string[4] { "SOLUTION_UID", "DRIVER_UID", "DRIVER_PRIORITY", "REVERSE_VALUE" }, new string[2] { "SOLUTION_UID", "DRIVER_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _OptimizerSolutionEfficientFrontiers = new TableInfo("SolutionEfficientFrontier", "MSP_ANALYSIS_EFFICIENT_FRONTIERS", new string[5] { "FRONTIER_UID", "ANALYSIS_UID", "POINT_UID", "X_VALUE", "Y_VALUE" }, new string[1] { "POINT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _PlannerSolutions = new TableInfo("Solutions", "MSP_ANALYSIS_PLANNER_SOLUTIONS", new string[18]
	{
		"SOLUTION_UID", "ANALYSIS_UID", "OPTIMIZER_SOLUTION_UID", "SOLUTION_NAME", "SOLUTION_DESCRIPTION", "CONSTRAINT_TYPE", "CONSTRAINT_VALUE", "FRONTIER_UID", "CREATED_DATE", "MOD_DATE",
		"CREATED_DATE", "CREATED_BY_RES_UID", "LAST_UPDATED_BY_RES_UID", "HIRING_TYPE", "OPT_ENF_SCHEDULING_CONS", "OPT_ENF_PROJ_DEP", "RATE_TABLE", "ALLOCATION_THRESHOLD"
	}, new string[1] { "SOLUTION_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _PlannerSolutionProjectRequirementsByRole = new TableInfo("SolutionProjectRequirementsByRole", "MSP_ANALYSIS_PLANNER_SOLUTION_PROJECT_REQUIREMENTS_BY_ROLE", new string[7] { "REQUIREMENT_UID", "SOLUTION_UID", "PROJ_UID", "CUSTOM_FIELD_UID", "LT_STRUCT_UID", "START_DATE", "ADDITIONAL_REQUIREMENT" }, new string[1] { "REQUIREMENT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _PlannerSolutionProjects = new TableInfo("SolutionProjects", "MSP_ANALYSIS_PLANNER_SOLUTION_PROJECTS", new string[8] { "SOLUTION_UID", "PROJ_UID", "NEW_START_DATE", "FORCE_STATUS", "STATUS", "RESOURCE_COST", "RESOURCE_WORK", "FORCE_ALIAS_LT_STRUCT_UID" }, new string[2] { "SOLUTION_UID", "PROJ_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _PlannerSolutionResHired = new TableInfo("SolutionResHired", "MSP_ANALYSIS_PLANNER_SOLUTION_RES_HIRED", new string[9] { "RES_HIRE_UID", "SOLUTION_UID", "CUSTOM_FIELD_UID", "LT_STRUCT_UID", "PROJ_UID", "START_DATE", "DURATION", "RESOURCE_COST", "RESOURCE_WORK" }, new string[1] { "RES_HIRE_UID" }, hasShadowTable: false, hasTimestamps: false);

	internal OptimizerDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public bool CheckDuplicateAnalysisName(string analysisName, Guid analysisuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CheckDuplicateAnalysisName", DAL.SubDal.CreateStoredProcedureParameter("@analysisName", analysisName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisuid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public bool CheckDuplicateOptimizerSolutionName(string solutionName, Guid solutionuid, Guid analysisuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CheckDuplicateSolutionName", DAL.SubDal.CreateStoredProcedureParameter("@solutionName", solutionName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisuid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public bool CheckDuplicateDependencyName(string dependencyName, Guid dependencyuid, Guid analysisuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CheckDuplicateDependencyName", DAL.SubDal.CreateStoredProcedureParameter("@dependencyName", dependencyName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@dependencyUid", dependencyuid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public DataSet ReadCustomFieldValuesForAnalysisProjects(Guid analysisUid, string customFieldUIDs, int lcid)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_OPTIMIZER_ReadCustomFieldValuesForAnalysisProjects", DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@customFieldUIDs", customFieldUIDs, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, DbType.Int32, ParameterDirection.Input));
		return dataSet;
	}

	public Guid GetTemporaryOptimizerSolutionUid(Guid analysisUid, Guid resourceUid)
	{
		Guid result = Guid.Empty;
		object obj = ExecuteStoredProcedureScalar("MSP_OPTIMIZER_GetTemporaryOptimizerSolution", DAL.SubDal.CreateStoredProcedureParameter("@ANALYSIS_UID", analysisUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@RESOURCE_UID", resourceUid, DbType.Guid, ParameterDirection.Input));
		if (obj != null)
		{
			result = new Guid(obj.ToString());
		}
		return result;
	}

	public Guid GetTemporaryPlannerSolutionUid(Guid optimizerSolutionUid, Guid resourceUid)
	{
		Guid result = Guid.Empty;
		object obj = ExecuteStoredProcedureScalar("MSP_PLANNER_GetTemporaryPlannerSolution", DAL.SubDal.CreateStoredProcedureParameter("@OPTSOL_UID", optimizerSolutionUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@RESOURCE_UID", resourceUid, DbType.Guid, ParameterDirection.Input));
		if (obj != null)
		{
			result = new Guid(obj.ToString());
		}
		return result;
	}

	public bool CheckDuplicatePlannerSolutionName(string solutionName, Guid solutionuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PLANNER_CheckDuplicateSolutionName", DAL.SubDal.CreateStoredProcedureParameter("@solutionName", solutionName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@solutionUid", solutionuid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public void CheckAnalysisSolutions(Guid analysisUid, out bool hasOptimizerSolutions, out bool hasPlannerSolutions)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retvalOpt", -1, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@retvalPln", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CheckAnalysisSolutions", DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2);
		hasOptimizerSolutions = (int)sqlParameter.Value == 1;
		hasPlannerSolutions = (int)sqlParameter2.Value == 1;
	}

	public DataSet ReadOptimizerMetricTotalsValuesForSolutions(Guid analysisUid, string solutionUIDs)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_OPTIMIZER_ReadMetricTotalsValuesForSolutions", DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@solutionUids", solutionUIDs, DbType.String, ParameterDirection.Input));
		return dataSet;
	}

	public DataSet ReadPlannerMetricTotalsValuesForSolutions(Guid analysisUid, string solutionUIDs)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_PLANNER_ReadMetricTotalsValuesForSolutions", DAL.SubDal.CreateStoredProcedureParameter("@analysisUid", analysisUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@solutionUids", solutionUIDs, DbType.String, ParameterDirection.Input));
		return dataSet;
	}

	public DataSet ReadOptimizerAnalysisMetrics(Guid analysisUid, int metric_type, int metric_usage)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_OPTIMIZER_ReadOptimizerAnalysisMetrics", DAL.SubDal.CreateStoredProcedureParameter("@ANALYSIS_UID", analysisUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@METRIC_TYPE", metric_type, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@METRIC_USAGE", metric_usage, DbType.Int32, ParameterDirection.Input));
		return dataSet;
	}

	public List<Guid> ReadCommittedSolutionsList()
	{
		List<Guid> list = new List<Guid>();
		using IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader("MSP_REPORTING_GET_COMMITTED_SOLUTION_IDS_LIST");
		while (projectServerDataReader.Read())
		{
			list.Add(projectServerDataReader.GetGuid(0));
		}
		return list;
	}

	public PlannerSolutionDataSet ReadPlannerEfficientFrontierTyped(Guid optimizerSolutionUid, Guid selectedSolutionUid)
	{
		PlannerSolutionDataSet plannerSolutionDataSet = null;
		plannerSolutionDataSet = new PlannerSolutionDataSet();
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["OPTIMIZER_SOLUTION_UID"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["MOD_DATE"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["CREATED_DATE"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["CREATED_BY_RES_UID"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["LAST_UPDATED_BY_RES_UID"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["CREATED_BY_RES_NAME"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["LAST_UPDATED_BY_RES_NAME"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["HIRING_TYPE"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["OPT_ENF_SCHEDULING_CONS"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["OPT_ENF_PROJ_DEP"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["RATE_TABLE"]);
		plannerSolutionDataSet.Tables["Solutions"].Columns.Remove(plannerSolutionDataSet.Tables["Solutions"].Columns["ALLOCATION_THRESHOLD"]);
		FillTypedDataSet(plannerSolutionDataSet, new string[1] { "Solutions" }, "MSP_PLANNER_ReadEfficientFrontier", DAL.SubDal.CreateStoredProcedureParameter("@optimizerSolutionUid", optimizerSolutionUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@selectedSolutionUid", selectedSolutionUid, DbType.Guid, ParameterDirection.Input));
		return plannerSolutionDataSet;
	}

	public void UpdateOptimizerDependenciesViaADONET(OptimizerDependencyDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(new TableInfo[2] { _Dependencies, _DependencyDetails }, ds);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void UpdateOptimizerAnalysisViaADONET(AnalysisDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(new TableInfo[7] { _Analysis, _AnalysisProjects, _AnalysisPriorityData, _AnalysisProjectImpactValues, _AnalysisPlannerRoleRates, _AnalysisProjectRequirementsByRole, _AnalysisPlannerRemainingCapacityByRole }, ds);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void UpdateOptimizerSolutionViaADONET(OptimizerSolutionDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(new TableInfo[6] { _OptimizerSolution, _OptimizerSolutionConstraints, _OptimizerSolutionProjects, _OptimizerSolutionConstraintValues, _OptimizerSolutionEfficientFrontiers, _OptimizerSolutionStrategicAlignment }, ds);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void UpdatePlannerSolutionViaADONET(PlannerSolutionDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(new TableInfo[5] { _PlannerSolutions, _PlannerSolutionProjects, _PlannerSolutionProjectRequirementsByRole, _PlannerSolutionResHired, _OptimizerSolutionEfficientFrontiers }, ds);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}
}
