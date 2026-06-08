using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Optimizer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OptimizerMain : BusinessObject
{
	private Guid analysisUid;

	private Guid prioritizationUid;

	private DriverPrioritizationDataSet prioritizationDataSet;

	private AnalysisDataSet analysisDataSet;

	private OptimizerSolutionDataSet solutionDataSet;

	private bool bPrioritizationScope;

	public OptimizerMain(IPlatformContext context, Guid _prioritizationUid, DriverPrioritizationDataSet _prioritizationDS)
		: base(context)
	{
		prioritizationUid = _prioritizationUid;
		prioritizationDataSet = _prioritizationDS;
		bPrioritizationScope = true;
	}

	public OptimizerMain(IPlatformContext context, Guid _analysisUid, AnalysisDataSet _analysisDS, DriverPrioritizationDataSet _prioritizationDS)
		: base(context)
	{
		analysisUid = _analysisUid;
		if (_analysisDS.Analysis[0].PRIORITIZATION_TYPE == 0)
		{
			prioritizationUid = _analysisDS.Analysis[0].PRIORITIZATION_UID;
		}
		analysisDataSet = _analysisDS;
		prioritizationDataSet = _prioritizationDS;
	}

	public OptimizerMain(IPlatformContext context, Guid _analysisUid, AnalysisDataSet _analysisDS, OptimizerSolutionDataSet _solutionDS)
		: base(context)
	{
		analysisUid = _analysisUid;
		if (_analysisDS.Analysis[0].PRIORITIZATION_TYPE == 0)
		{
			prioritizationUid = _analysisDS.Analysis[0].PRIORITIZATION_UID;
		}
		analysisDataSet = _analysisDS;
		solutionDataSet = _solutionDS;
	}

	public void CalculatePriorities(int step, List<double> inPriorities, out double consistencyRatio, out double weightsSum, List<double> priorities)
	{
		consistencyRatio = 0.0;
		weightsSum = 0.0;
		LoadImportanceMatrix(out var matrix);
		OptimizerWrapper optimizerWrapper = new OptimizerWrapper(0);
		optimizerWrapper.CalculateStepWeights(step, inPriorities, priorities, out consistencyRatio, out weightsSum, matrix);
	}

	public bool CalculateSolution(out OptimizerWrapper.OptimizerSolutionStatus SolutionStatus)
	{
		SolutionStatus = OptimizerWrapper.OptimizerSolutionStatus.solBadInput;
		if (solutionDataSet.Solution.Rows.Count != 0)
		{
			_ = solutionDataSet.Solution[0].SOLUTION_UID;
			Guid sOLUTION_UID = solutionDataSet.Solution[0].SOLUTION_UID;
			if (solutionDataSet.SolutionConstraints.Count == 0)
			{
				return false;
			}
			List<WeightStruct> list = new List<WeightStruct>();
			List<Guid> list2 = new List<Guid>();
			foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProject in solutionDataSet.SolutionProjects)
			{
				WeightStruct weightStruct = new WeightStruct();
				weightStruct.uniqueID = solutionProject.PROJ_UID;
				weightStruct.weight = analysisDataSet.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(analysisUid, solutionProject.PROJ_UID).PRIORITY;
				weightStruct.FIO = solutionProject.FORCE_STATUS;
				list.Add(weightStruct);
				list2.Add(solutionProject.PROJ_UID);
			}
			list2.Sort();
			list.Sort();
			int count = solutionDataSet.SolutionConstraints.Count;
			List<ConstraintStruct> list3 = new List<ConstraintStruct>(count);
			foreach (OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraint in solutionDataSet.SolutionConstraints)
			{
				ConstraintStruct constraintStruct = new ConstraintStruct();
				constraintStruct.constraints_values = new List<double>(list2.Count);
				constraintStruct.number_of_variables = list2.Count;
				constraintStruct.min_limit = 0.0;
				constraintStruct.max_limit = (double)solutionConstraint.MAX_VALUE;
				constraintStruct.points = 11;
				for (int i = 0; i < list2.Count; i++)
				{
					OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = solutionDataSet.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(sOLUTION_UID, solutionConstraint.MD_PROP_UID, list2[i]);
					if (solutionConstraintValuesRow == null)
					{
						constraintStruct.constraints_values.Add(0.0);
					}
					else
					{
						constraintStruct.constraints_values.Add((double)solutionConstraintValuesRow.NUM_VALUE);
					}
				}
				list3.Add(constraintStruct);
			}
			List<Dependencies> list4 = new List<Dependencies>();
			if (solutionDataSet.Solution.Count > 0 && solutionDataSet.Solution[0].OPT_USE_DEPENDENCIES)
			{
				OptimizerDependencyDataSet optimizerDependencyDataSet = _context.Dal.Operational.Optimizer.ReadDependenciesList();
				DataView defaultView = optimizerDependencyDataSet.OptimizerDependencyDetails.DefaultView;
				defaultView.Sort = optimizerDependencyDataSet.OptimizerDependencyDetails.DEPENDENCY_UIDColumn.ColumnName;
				for (int j = 0; j < optimizerDependencyDataSet.OptimizerDependencies.Count; j++)
				{
					Dependencies dependencies = new Dependencies();
					dependencies.Type = (Dependencies.DependencyType)optimizerDependencyDataSet.OptimizerDependencies[j].DEPENDENCY_TYPE;
					DataRowView[] array = defaultView.FindRows(optimizerDependencyDataSet.OptimizerDependencies[j].DEPENDENCY_UID);
					Array.Sort(array, delegate(DataRowView a, DataRowView b)
					{
						int num5 = (a.Row.IsNull("POSITION") ? 1 : ((int)a.Row["POSITION"]));
						int num6 = (b.Row.IsNull("POSITION") ? 1 : ((int)b.Row["POSITION"]));
						return (num5 > num6) ? 1 : ((num5 != num6) ? (-1) : 0);
					});
					int num = array.Length;
					if (num <= 0)
					{
						continue;
					}
					dependencies.Indexes = new int[num];
					bool flag = true;
					for (int num2 = 0; num2 < num; num2++)
					{
						OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow = (OptimizerDependencyDataSet.OptimizerDependencyDetailsRow)array[num2].Row;
						int num3 = list2.IndexOf(optimizerDependencyDetailsRow.PROJ_UID);
						if (num3 < 0)
						{
							flag = false;
							break;
						}
						dependencies.Indexes[num2] = num3;
					}
					if (flag)
					{
						list4.Add(dependencies);
					}
				}
			}
			OptimizerWrapper optimizerWrapper = new OptimizerWrapper(0);
			List<bool> list5 = new List<bool>(list2.Count);
			double objValue;
			bool flag2 = optimizerWrapper.CalculateSolution(list, list3, list3.Count, 0, bUseForceConstraintsFlag: true, list4, list5, null, out objValue);
			SolutionStatus = optimizerWrapper.SolutionStatus;
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow2 = solutionDataSet.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, list2[num4]);
				solutionProjectsRow2.STATUS = (byte)((flag2 && list5[num4]) ? 1 : 0);
			}
			if (!flag2 && optimizerWrapper.ErrorMsg.Length > 0)
			{
				_context.Error.SendTraceTag(1667921713u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, optimizerWrapper.ErrorMsg));
			}
			return flag2;
		}
		return false;
	}

	public bool CalculateEfficientFrontier()
	{
		if (solutionDataSet.Solution.Rows.Count != 0)
		{
			_ = solutionDataSet.Solution[0].SOLUTION_UID;
			Guid sOLUTION_UID = solutionDataSet.Solution[0].SOLUTION_UID;
			List<WeightStruct> list = new List<WeightStruct>();
			List<Guid> list2 = new List<Guid>();
			foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProject in solutionDataSet.SolutionProjects)
			{
				WeightStruct weightStruct = new WeightStruct();
				weightStruct.uniqueID = solutionProject.PROJ_UID;
				weightStruct.weight = analysisDataSet.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(analysisUid, solutionProject.PROJ_UID).PRIORITY;
				weightStruct.FIO = 2;
				list.Add(weightStruct);
				list2.Add(solutionProject.PROJ_UID);
			}
			list2.Sort();
			list.Sort();
			List<ConstraintStruct> list3 = new List<ConstraintStruct>(1);
			Guid hARD_CONSTRAINT_CF_UID = analysisDataSet.Analysis[0].HARD_CONSTRAINT_CF_UID;
			ConstraintStruct constraintStruct = new ConstraintStruct();
			constraintStruct.min_limit = 0.0;
			constraintStruct.max_limit = 0.0;
			constraintStruct.points = 11;
			constraintStruct.number_of_variables = list2.Count;
			constraintStruct.constraints_values = new List<double>(list2.Count);
			for (int i = 0; i < list2.Count; i++)
			{
				OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = solutionDataSet.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(sOLUTION_UID, hARD_CONSTRAINT_CF_UID, list2[i]);
				if (solutionConstraintValuesRow == null)
				{
					constraintStruct.constraints_values.Add(0.0);
					continue;
				}
				constraintStruct.constraints_values.Add((double)solutionConstraintValuesRow.NUM_VALUE);
				constraintStruct.max_limit += (double)solutionConstraintValuesRow.NUM_VALUE;
			}
			list3.Add(constraintStruct);
			OptimizerWrapper optimizerWrapper = new OptimizerWrapper(0);
			List<List<int>> decisionVars = new List<List<int>>(list2.Count);
			List<double> list4 = new List<double>();
			List<double> usedLimitVector = new List<double>();
			List<double> list5 = new List<double>();
			bool flag = optimizerWrapper.CalculateEfficientFrontier(list, list3, 0, bUseForceConstraintsFlag: false, new Dependencies[0], decisionVars, list4, list5, usedLimitVector);
			if (optimizerWrapper.ErrorMsg.Length > 0)
			{
				_context.Error.SendTraceTag(1667921714u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, optimizerWrapper.ErrorMsg));
			}
			if (!flag)
			{
				return false;
			}
			Guid fRONTIER_UID = PSUtility.NewSequentialUid();
			solutionDataSet.Solution[0].FRONTIER_UID = fRONTIER_UID;
			for (int j = 0; j < constraintStruct.points; j++)
			{
				OptimizerSolutionDataSet.SolutionEfficientFrontierRow solutionEfficientFrontierRow = solutionDataSet.SolutionEfficientFrontier.NewSolutionEfficientFrontierRow();
				solutionEfficientFrontierRow.FRONTIER_UID = fRONTIER_UID;
				solutionEfficientFrontierRow.ANALYSIS_UID = analysisUid;
				solutionEfficientFrontierRow.POINT_UID = PSUtility.NewSequentialUid();
				solutionEfficientFrontierRow.X_VALUE = (decimal)list4[j];
				solutionEfficientFrontierRow.Y_VALUE = (decimal)list5[j];
				solutionDataSet.SolutionEfficientFrontier.AddSolutionEfficientFrontierRow(solutionEfficientFrontierRow);
			}
			return true;
		}
		return false;
	}

	public void CalculateSolutionStrategicAlignment()
	{
		int num = 2;
		int num2 = 1;
		if (solutionDataSet.Solution.Rows.Count == 0)
		{
			return;
		}
		_ = solutionDataSet.Solution[0].SOLUTION_UID;
		Guid sOLUTION_UID = solutionDataSet.Solution[0].SOLUTION_UID;
		Guid hARD_CONSTRAINT_CF_UID = analysisDataSet.Analysis[0].HARD_CONSTRAINT_CF_UID;
		prioritizationDataSet = new Driver(_context).ReadPrioritization(prioritizationUid);
		double[][][] array = new double[num - num2][][];
		for (int num3 = num; num3 > num2; num3--)
		{
			LoadImportanceMatrix(out array[num3 - 2]);
		}
		DataView defaultView = solutionDataSet.SolutionProjects.DefaultView;
		defaultView.Sort = "PROJ_UID";
		List<double> list = new List<double>();
		for (int i = 0; i < defaultView.Count; i++)
		{
			OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow = defaultView[i].Row as OptimizerSolutionDataSet.SolutionProjectsRow;
			if (solutionProjectsRow.STATUS == 1)
			{
				OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = solutionDataSet.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(sOLUTION_UID, hARD_CONSTRAINT_CF_UID, solutionProjectsRow.PROJ_UID);
				list.Add((solutionConstraintValuesRow != null) ? ((double)solutionConstraintValuesRow.NUM_VALUE) : 0.0);
			}
			else
			{
				list.Add(0.0);
			}
		}
		OptimizerWrapper optimizerWrapper = new OptimizerWrapper(0);
		List<double> list2 = new List<double>();
		optimizerWrapper.CalculateDriversCosts(list.ToArray(), num, num2, list2, array);
		DataView defaultView2 = prioritizationDataSet.PrioritizationEntries.DefaultView;
		defaultView2.Sort = "DRIVER_UID";
		for (int j = 0; j < defaultView2.Count; j++)
		{
			DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = defaultView2[j].Row as DriverPrioritizationDataSet.PrioritizationEntriesRow;
			OptimizerSolutionDataSet.SolutionStrategicAlignmentRow solutionStrategicAlignmentRow = solutionDataSet.SolutionStrategicAlignment.NewSolutionStrategicAlignmentRow();
			solutionStrategicAlignmentRow.SOLUTION_UID = sOLUTION_UID;
			solutionStrategicAlignmentRow.DRIVER_UID = prioritizationEntriesRow.DRIVER_UID;
			solutionStrategicAlignmentRow.DRIVER_PRIORITY = prioritizationEntriesRow.DRIVER_PRIORITY;
			solutionStrategicAlignmentRow.REVERSE_VALUE = (decimal)list2[j];
			solutionDataSet.SolutionStrategicAlignment.AddSolutionStrategicAlignmentRow(solutionStrategicAlignmentRow);
		}
	}

	private void LoadImportanceMatrix(out double[][] matrix)
	{
		LookupTableDataSet lookupTableDataSet = null;
		lookupTableDataSet = ((!bPrioritizationScope) ? new LookupTable(_context).ReadLookupTablesByUids(new Guid[1] { LookupTables.PROJECT_IMPACT_LT_UID }, autoCheckOut: false, _context.LCID) : new LookupTable(_context).ReadLookupTablesByUids(new Guid[1] { LookupTables.RELATIVE_IMPORTANCE_LT_UID }, autoCheckOut: false, _context.LCID));
		FillMatrixRowsAndColumns(out var rows, out var columns);
		matrix = new double[rows.Count][];
		for (int i = 0; i < rows.Count; i++)
		{
			matrix[i] = new double[columns.Count];
		}
		Dictionary<Guid, double> dictionary = new Dictionary<Guid, double>(lookupTableDataSet.LookupTableTrees.Count);
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree in lookupTableDataSet.LookupTableTrees)
		{
			if (!lookupTableTree.IsLT_VALUE_DEFAULT_WEIGHTNull())
			{
				dictionary.Add(lookupTableTree.LT_STRUCT_UID, lookupTableTree.LT_VALUE_DEFAULT_WEIGHT);
			}
			else
			{
				dictionary.Add(lookupTableTree.LT_STRUCT_UID, 0.0);
			}
		}
		FillRelationValues(rows, columns, dictionary, matrix);
	}

	private void FillMatrixRowsAndColumns(out List<Guid> rows, out List<Guid> columns)
	{
		rows = new List<Guid>();
		columns = new List<Guid>();
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry in prioritizationDataSet.PrioritizationEntries)
		{
			if (prioritizationEntry.RowState != DataRowState.Deleted && prioritizationEntry.PRIORITIZATION_UID.CompareTo(prioritizationUid) == 0)
			{
				columns.Add(prioritizationEntry.DRIVER_UID);
				if (bPrioritizationScope)
				{
					rows.Add(prioritizationEntry.DRIVER_UID);
				}
			}
		}
		if (!bPrioritizationScope)
		{
			foreach (AnalysisDataSet.AnalysisProjectsRow analysisProject in analysisDataSet.AnalysisProjects)
			{
				if (analysisProject.RowState != DataRowState.Deleted && analysisProject.ANALYSIS_UID == analysisUid)
				{
					rows.Add(analysisProject.PROJ_UID);
				}
			}
		}
		rows.Sort();
		columns.Sort();
	}

	private void FillRelationValues(List<Guid> rowEntries, List<Guid> colEntries, Dictionary<Guid, double> weightsHashtable, double[][] matrix)
	{
		for (int i = 0; i < rowEntries.Count; i++)
		{
			for (int j = 0; j < colEntries.Count; j++)
			{
				matrix[i][j] = 0.0;
			}
		}
		if (bPrioritizationScope)
		{
			foreach (DriverPrioritizationDataSet.DriverRelationsRow driverRelation in prioritizationDataSet.DriverRelations)
			{
				if (driverRelation.RowState == DataRowState.Deleted || !(driverRelation.PRIORITIZATION_UID == prioritizationUid))
				{
					continue;
				}
				int num = rowEntries.BinarySearch(driverRelation.DRIVER1_UID);
				if (num >= 0)
				{
					int num2 = colEntries.BinarySearch(driverRelation.DRIVER2_UID);
					if (num2 >= 0 && weightsHashtable.TryGetValue(driverRelation.LT_STRUCT_UID, out var value))
					{
						matrix[num][num2] = value;
					}
				}
			}
			for (int k = 0; k < rowEntries.Count; k++)
			{
				matrix[k][k] = 1.0;
			}
			return;
		}
		foreach (AnalysisDataSet.AnalysisProjectImpactRow item in analysisDataSet.AnalysisProjectImpact)
		{
			if (item.RowState == DataRowState.Deleted || !(item.ANALYSIS_UID == analysisUid))
			{
				continue;
			}
			int num3 = rowEntries.BinarySearch(item.PROJ_UID);
			if (num3 >= 0)
			{
				int num4 = colEntries.BinarySearch(item.DRIVER_UID);
				if (num4 >= 0 && weightsHashtable.TryGetValue(item.LT_STRUCT_UID, out var value2))
				{
					matrix[num3][num4] = value2;
				}
			}
		}
	}
}
