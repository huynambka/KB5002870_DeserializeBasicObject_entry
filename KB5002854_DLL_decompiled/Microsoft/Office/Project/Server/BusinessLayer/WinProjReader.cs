using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Project.DataEdit.Reporting;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WinProjReader
{
	private Assembly WinProjAccessDll;

	public WinProjReader(IPlatformContext context)
	{
		try
		{
			WinProjAccessDll = Assembly.Load(string.Format(CultureInfo.InvariantCulture, "MS.Internal.Test.Automation.Office.OSG.Project.Reporting.WinProjHandlerForValidator, Version={0}, Culture=neutral, PublicKeyToken=48e046c834625a88", new object[1] { Assembly.GetExecutingAssembly().GetName().Version.ToString() }));
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to instantiate WinProjReader object: {0}", new object[1] { ex.Message }));
		}
	}

	public bool LaunchWinproj(string projectName)
	{
		_ = WinProjAccessDll == null;
		return true;
	}

	public void Shutdown()
	{
		_ = WinProjAccessDll == null;
	}

	public ReportingTaskTimephasedDataSet GetTaskTimephasedData(Guid projectUID, Guid[] taskGuidArray, out ReportingTaskCoreTimephasedDataSet taskCoreTimephasedDataset)
	{
		taskCoreTimephasedDataset = null;
		if (WinProjAccessDll == null)
		{
			return null;
		}
		return null;
	}

	public ReportingTaskBaselineTimephasedDataSet GetTaskBaselineTimephasedData(Guid projectUID, BaselineEntity[] taskBaselineArray, BaselineEntity[] taskBudgetBaselineArray)
	{
		if (WinProjAccessDll == null)
		{
			return null;
		}
		return null;
	}

	public ReportingAssignmentTimephasedDataSet GetAssignmentTimephasedData(Guid projectUID, List<Guid> regularAssignmentGuidList, List<Guid> projSummaryAssignmentGuidList, ReportingTaskCoreTimephasedDataSet taskCoreTimephasedDataSet, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping)
	{
		if (WinProjAccessDll == null)
		{
			return null;
		}
		return null;
	}

	public ReportingAssignmentBaselineTimephasedDataSet GetAssignmentBaselineTimephasedData(Guid projectUID, List<BaselineEntity> RegularAssignmentBaselineEntityList, List<BaselineEntity> ProjSummaryAssignmentBaselineEntityList, ReportingTaskBaselineTimephasedDataSet tasksBaselineTimephasedData, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping)
	{
		if (WinProjAccessDll == null)
		{
			return null;
		}
		return null;
	}

	public void GetAssignmentTimephasedDataForRegularAssignments(ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData, List<Guid> regularAssignmentGuidList, Guid projectUID)
	{
		_ = WinProjAccessDll == null;
	}

	public void GetAssignmentTimephasedDataForFixedCostAssignments(ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping, Hashtable listOfTasksWithFixedCost, ReportingTaskCoreTimephasedDataSet taskCoreTimephasedData)
	{
		_ = WinProjAccessDll == null;
	}

	public void GetAssignmentTimephasedDataForBudgetAssignments(ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData, List<Guid> projSummaryAssignmentGuidList, Guid projectUID)
	{
		_ = WinProjAccessDll == null;
	}

	public void GetAssignmentBaselineTimephasedDataForRegularAssignments(ref ReportingAssignmentBaselineTimephasedDataSet assignmentBaselineTimephasedData, Hashtable baselineEntities, Guid projectUID)
	{
		_ = WinProjAccessDll == null;
	}

	private static void GetAssignmentBaselineTimephasedDataForFixedCostAssignmentsInWinProj(ref ReportingAssignmentBaselineTimephasedDataSet assignmentBaselineTimephasedData, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping, Hashtable listOfTasksWithBaselineFixedCost, ReportingTaskBaselineTimephasedDataSet tasksBaselineTimephasedData)
	{
	}
}
