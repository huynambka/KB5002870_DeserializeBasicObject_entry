using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.DataEdit.Reporting;

internal class ReportingData
{
	private const int ROWLIMIT = 500000;

	private SvrDoc m_doc;

	private bool m_isResourcePlan;

	private DalDataAccess _dalDataAccess;

	private IPlatformContext _context;

	private System.Globalization.Calendar calendar;

	public CalendarWeekRule CalendarWeekRule;

	public DayOfWeek FirstDayOfWeek;

	private Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode? reportingTimephasedMode;

	private bool? reportingTPRollupFeatureEnabled;

	private FiscalPeriodDataSet.FiscalPeriodsDataTable fiscalPeriods;

	public bool ReportingTimephasedModeDisabled => ReportingTimephasedMode == Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode.Disabled;

	public Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode ReportingTimephasedMode
	{
		get
		{
			if (!reportingTimephasedMode.HasValue)
			{
				reportingTimephasedMode = (Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode)new Microsoft.Office.Project.Server.BusinessLayer.Admin(_context).GetReportingTimephasedMode();
			}
			return reportingTimephasedMode.Value;
		}
	}

	public bool ReportingTPRollupFeatureEnabled
	{
		get
		{
			if (!reportingTPRollupFeatureEnabled.HasValue)
			{
				reportingTPRollupFeatureEnabled = new Microsoft.Office.Project.Server.BusinessLayer.Admin(_context).IsReportingRollupFeatureEnabled();
			}
			return reportingTPRollupFeatureEnabled.Value;
		}
	}

	public FiscalPeriodDataSet.FiscalPeriodsDataTable FiscalPeriods
	{
		get
		{
			if (fiscalPeriods == null)
			{
				fiscalPeriods = _context.Dal.Operational.Admin.GetFiscalMonthsByYear(-1).FiscalPeriods;
			}
			return fiscalPeriods;
		}
	}

	internal ReportingData(DAL dal, Guid projGuid, bool isResourcePlan, bool bUseProjectResources)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		CodeToRunElevated val = null;
		calendar = (System.Globalization.Calendar)CultureInfo.InvariantCulture.Calendar.Clone();
		base._002Ector();
		_dalDataAccess = new DalDataAccess(dal, DataStoreEnum.PublishedStore);
		_context = dal.Context;
		if (ReportingTPRollupFeatureEnabled)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(_context.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
						try
						{
							CalendarWeekRule = (CalendarWeekRule)val3.RegionalSettings.FirstWeekOfYear;
							FirstDayOfWeek = (DayOfWeek)val3.RegionalSettings.FirstDayOfWeek;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		SvrDoc svrDoc = null;
		Guid globalDocGuid = _dalDataAccess.GetGlobalDocGuid();
		if (globalDocGuid != WinConst.s_bad_guid)
		{
			svrDoc = new SvrDoc(globalDocGuid, _dalDataAccess, null);
		}
		m_doc = new SvrDoc(projGuid, _dalDataAccess, svrDoc, bUseProjectResources);
		m_isResourcePlan = isResourcePlan;
		if (m_isResourcePlan)
		{
			m_doc.SetResourcePlanAssnCntr(new ResourcePlanAssnCntr(m_doc, svrDoc));
			m_doc.GetResourcePlanAssnCntr().LoadResourcePlanHeader();
		}
	}

	public ReportingAssignmentResourcePlanTimephasedDataSet GetAssignmentResourcePlanTimephasedDataSet(Guid[] entitiesGuidArray, int nIntervalLengthMinutes)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetAssignmentResourcePlanTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingAssignmentResourcePlanTimephasedDataSet reportingAssignmentResourcePlanTimephasedDataSet = new ReportingAssignmentResourcePlanTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		ULS.ShipAssertTag(926316656u, ULSCat.msoulscat_PS_ProjectOperations, m_isResourcePlan, "GetAssignmentResourcePlanTimephasedDataSet called for a ReportingData instance that was not created for resource plans");
		AssnCntr resourcePlanAssnCntr = m_doc.GetResourcePlanAssnCntr();
		m_doc.GetRscCntr();
		foreach (Guid guid in entitiesGuidArray)
		{
			AssnNode assnNode = resourcePlanAssnCntr.FindAssnNode(guid);
			if (assnNode == null)
			{
				ULS.SendTraceTag(909337963u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetAssignmentResourcePlanTimephasedDataSet called with an assignment UID '{0}' that is not present.", guid);
				continue;
			}
			DateTime dateTime = CommonFunc.GetIntervalStart(assnNode.dtStart, nIntervalLengthMinutes);
			DateTime dtFinish = assnNode.dtFinish;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			while (dateTime < dtFinish)
			{
				DateTime dateTime2 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingAssignmentResourcePlanTimephasedDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = reportingAssignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.NewAssignmentTimephasedDataRow();
					assignmentTimephasedDataRow.AssignmentUID = guid;
					assignmentTimephasedDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					assignmentTimephasedDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					assignmentTimephasedDataRow.ProjectUID = m_doc.docGuid;
					assignmentTimephasedDataRow.TaskUID = assnNode.taskGuid;
					assignmentTimephasedDataRow.AssignmentResourcePlanWork = System.Convert.ToDecimal(resourcePlanAssnCntr.GetPeriodWork(assnNode, dateTime, dateTime2));
					reportingAssignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.Rows.Add(assignmentTimephasedDataRow);
				}
				dateTime = dateTime2;
			}
		}
		return reportingAssignmentResourcePlanTimephasedDataSet;
	}

	public ReportingAssignmentCoreTimephasedDataSet GetAssignmentCoreTimephasedDataSet(Guid[] entitiesGuidArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetAssignmentCoreTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingAssignmentCoreTimephasedDataSet GetAssignmentCoreTimephasedDataSetPaged(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, out int index)
	{
		return GetAssignmentCoreTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index);
	}

	private ReportingAssignmentCoreTimephasedDataSet GetAssignmentCoreTimephasedDataSetInternal(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetAssignmentCoreTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingAssignmentCoreTimephasedDataSet reportingAssignmentCoreTimephasedDataSet = new ReportingAssignmentCoreTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		ULS.ShipAssertTag(926316657u, ULSCat.msoulscat_PS_ProjectOperations, !m_isResourcePlan, "GetAssignmentCoreTimephasedDataSet called for a ReportingData instance that was created for resource plans");
		AssnCntr assnCntr = m_doc.GetAssnCntr();
		RscCntr rscCntr = m_doc.GetRscCntr();
		try
		{
			assnCntr.UseWorkTimeBetweenCache = true;
			foreach (Guid guid in entitiesGuidArray)
			{
				AssnNode assnNode = assnCntr.FindAssnNode(guid);
				if (assnNode == null)
				{
					ULS.SendTraceTag(909337964u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetAssignmentCoreTimephasedDataSet called with an assignment UID '{0}' that is not present.", guid);
					index++;
					continue;
				}
				RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
				DateTime dateTime = assnNode.dtStart;
				if (assnNode.actualCostContour != null && ((Int64Contour)assnNode.actualCostContour).startDate < dateTime)
				{
					dateTime = ((Int64Contour)assnNode.actualCostContour).startDate;
				}
				DateTime dateTime2 = CommonFunc.GetIntervalStart(dateTime, nIntervalLengthMinutes);
				DateTime dateTime3 = assnNode.dtFinish;
				if (assnNode.actualCostContour != null && ((Int64Contour)assnNode.actualCostContour).finishDate > dateTime3)
				{
					dateTime3 = ((Int64Contour)assnNode.actualCostContour).finishDate;
				}
				if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime2, dateTime3, guid))
				{
					break;
				}
				assnCntr.SetWorkSpanFromAssnsCache(assnNode, ReportingTPRollupFeatureEnabled ? TimeSpan.FromTicks((GetRollupDate(dateTime2) - dateTime2).Ticks) : timeSpan);
				index++;
				if (!IsDateValidForFiscalPeriod(dateTime2))
				{
					continue;
				}
				while (dateTime2 < dateTime3)
				{
					DateTime dateTime4 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime2) : (dateTime2 + timeSpan));
					if (IsDateValidForFiscalPeriod(dateTime2))
					{
						ReportingAssignmentCoreTimephasedDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = reportingAssignmentCoreTimephasedDataSet.AssignmentTimephasedData.NewAssignmentTimephasedDataRow();
						assignmentTimephasedDataRow.AssignmentUID = guid;
						assignmentTimephasedDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime2, isByDayDate: true) : dateTime2);
						assignmentTimephasedDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime2);
						assignmentTimephasedDataRow.ProjectUID = m_doc.docGuid;
						assignmentTimephasedDataRow.TaskUID = assnNode.taskGuid;
						double periodRemainingCost = assnCntr.GetPeriodRemainingCost(assnNode, dateTime2, dateTime4);
						double periodActualCost = assnCntr.GetPeriodActualCost(assnNode, dateTime2, dateTime4);
						double periodRemainingOvtCost = assnCntr.GetPeriodRemainingOvtCost(assnNode, dateTime2, dateTime4);
						double periodActualOvtCost = assnCntr.GetPeriodActualOvtCost(assnNode, dateTime2, dateTime4);
						assignmentTimephasedDataRow.AssignmentCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(periodRemainingCost + periodActualCost));
						assignmentTimephasedDataRow.AssignmentOvertimeCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(periodRemainingOvtCost + periodActualOvtCost));
						assignmentTimephasedDataRow.AssignmentActualCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(periodActualCost));
						assignmentTimephasedDataRow.AssignmentActualOvertimeCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(periodActualOvtCost));
						if (assnNode.fMaterial)
						{
							assignmentTimephasedDataRow.AssignmentWork = 0m;
							assignmentTimephasedDataRow.AssignmentOvertimeWork = 0m;
							assignmentTimephasedDataRow.AssignmentActualWork = 0m;
							assignmentTimephasedDataRow.AssignmentActualOvertimeWork = 0m;
							if (rscNode.isEnt)
							{
								double periodRemainingWork = assnCntr.GetPeriodRemainingWork(assnNode, dateTime2, dateTime4);
								double periodActualWork = assnCntr.GetPeriodActualWork(assnNode, dateTime2, dateTime4);
								assignmentTimephasedDataRow.AssignmentMaterialWork = System.Convert.ToDecimal(assnNode.fCost ? 0.0 : (periodRemainingWork + periodActualWork));
								assignmentTimephasedDataRow.AssignmentMaterialActualWork = System.Convert.ToDecimal(periodActualWork);
							}
							else
							{
								assignmentTimephasedDataRow.AssignmentMaterialWork = 0m;
								assignmentTimephasedDataRow.AssignmentMaterialActualWork = 0m;
							}
						}
						else
						{
							double periodRemainingWork2 = assnCntr.GetPeriodRemainingWork(assnNode, dateTime2, dateTime4);
							double periodActualWork2 = assnCntr.GetPeriodActualWork(assnNode, dateTime2, dateTime4);
							double periodRemainingOvtWork = assnCntr.GetPeriodRemainingOvtWork(assnNode, dateTime2, dateTime4);
							double periodActualOvtWork = assnCntr.GetPeriodActualOvtWork(assnNode, dateTime2, dateTime4);
							assignmentTimephasedDataRow.AssignmentWork = System.Convert.ToDecimal(assnNode.fCost ? 0.0 : (periodRemainingWork2 + periodActualWork2));
							assignmentTimephasedDataRow.AssignmentOvertimeWork = System.Convert.ToDecimal(assnNode.fCost ? 0.0 : (periodRemainingOvtWork + periodActualOvtWork));
							assignmentTimephasedDataRow.AssignmentActualWork = System.Convert.ToDecimal(periodActualWork2);
							assignmentTimephasedDataRow.AssignmentActualOvertimeWork = System.Convert.ToDecimal(periodActualOvtWork);
							assignmentTimephasedDataRow.AssignmentMaterialWork = 0m;
							assignmentTimephasedDataRow.AssignmentMaterialActualWork = 0m;
						}
						reportingAssignmentCoreTimephasedDataSet.AssignmentTimephasedData.Rows.Add(assignmentTimephasedDataRow);
					}
					dateTime2 = dateTime4;
					num++;
				}
				assnCntr.ClearWorkSpanFromAssnsCache(assnNode);
			}
			assnCntr.UseWorkTimeBetweenCache = false;
			return reportingAssignmentCoreTimephasedDataSet;
		}
		finally
		{
			if (assnCntr != null)
			{
				assnCntr.UseWorkTimeBetweenCache = false;
			}
		}
	}

	internal void PreloadNCData(ReportingProjectData projectData)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		if (!ProjectDal.DataEditCaching.IsCachingEnabledForRequest(_context))
		{
			ULS.SendTraceTag(22074311u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Pre-loading node consistency data is disabled for project {0}.", m_doc.docGuid);
			return;
		}
		ULS.SendTraceTag(22074312u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Pre-loading node consistency data for project {0}.", m_doc.docGuid);
		SPMonitoredScope val = new SPMonitoredScope("Pre-loading node consistency data for project " + m_doc.docGuid.ToInvariantString());
		try
		{
			ULS.SendTraceTag(22074313u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Pre-loading node consistency data for {0} project assignments.", projectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList.Rows.Count);
			_dalDataAccess.GetProjectData((from r in projectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList.Rows.OfType<ReportingAssignmentListDataSet.AssignmentUidListRow>()
				select r.ProjectUID).ToArray(), from r in projectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList.Rows.OfType<ReportingAssignmentListDataSet.AssignmentUidListRow>()
				select r.AssignmentUID, ProjectDataType.Assignment);
			ULS.SendTraceTag(22074314u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Pre-loading node consistency data for {0} project assignment baselines.", projectData.m_assignmentGuidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset.Rows.Count);
			_dalDataAccess.GetProjectData((from r in projectData.m_assignmentGuidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset.Rows.OfType<ReportingBaselineAssignmentUidListDataSet.AssignmentBaselineDatasetRow>()
				select r.ProjectUID).ToArray(), from r in projectData.m_assignmentGuidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset.Rows.OfType<ReportingBaselineAssignmentUidListDataSet.AssignmentBaselineDatasetRow>()
				select r.AssignmentUID, ProjectDataType.AssignmentBaselines);
			ULS.SendTraceTag(22074315u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Pre-loading node consistency data for {0} project tasks.", projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Rows.Count);
			_dalDataAccess.GetProjectData((from r in projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Rows.OfType<ReportingTaskListDataSet.TaskUidListRow>()
				select r.ProjectUID).ToArray(), from r in projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Rows.OfType<ReportingTaskListDataSet.TaskUidListRow>()
				select r.TaskUID, ProjectDataType.AssignmentsForTask);
			_dalDataAccess.GetProjectData((from r in projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Rows.OfType<ReportingTaskListDataSet.TaskUidListRow>()
				select r.ProjectUID).ToArray(), from r in projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Rows.OfType<ReportingTaskListDataSet.TaskUidListRow>()
				select r.TaskUID, ProjectDataType.Task);
			ULS.SendTraceTag(22074316u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Pre-loading node consistency data for {0} project task baselines.", projectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset.Rows.Count);
			_dalDataAccess.GetProjectData((from r in projectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset.Rows.OfType<ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow>()
				select r.ProjectUID).ToArray(), from r in projectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset.Rows.OfType<ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow>()
				select r.TaskUID, ProjectDataType.TaskBaselines);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public ReportingAssignmentBudgetTimephasedDataSet GetAssignmentBudgetTimephasedDataSet(Guid[] entitiesGuidArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetAssignmentBudgetTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingAssignmentBudgetTimephasedDataSet GetAssignmentBudgetTimephasedDataSetPaged(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, out int index)
	{
		return GetAssignmentBudgetTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index);
	}

	private ReportingAssignmentBudgetTimephasedDataSet GetAssignmentBudgetTimephasedDataSetInternal(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetAssignmentBudgetTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingAssignmentBudgetTimephasedDataSet reportingAssignmentBudgetTimephasedDataSet = new ReportingAssignmentBudgetTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		ULS.ShipAssertTag(926316658u, ULSCat.msoulscat_PS_ProjectOperations, !m_isResourcePlan, "GetAssignmentBudgetTimephasedDataSet called for a ReportingData instance that was created for resource plans");
		AssnCntr assnCntr = m_doc.GetAssnCntr();
		RscCntr rscCntr = m_doc.GetRscCntr();
		foreach (Guid guid in entitiesGuidArray)
		{
			AssnNode assnNode = assnCntr.FindAssnNode(guid);
			if (assnNode == null)
			{
				ULS.SendTraceTag(909337965u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetAssignmentBudgetTimephasedDataSet called with an assignment UID '{0}' that is not present.", guid);
				index++;
				continue;
			}
			RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
			Int64ContourEx int64ContourEx = (assnNode.fCost ? ((Int64ContourEx)assnCntr.GetEffectiveBudgetCostContour(assnNode)) : ((Int64ContourEx)assnCntr.GetEffectiveBudgetWorkContour(assnNode)));
			DateTime startDate = ((Int64Contour)int64ContourEx).startDate;
			DateTime finishDate = ((Int64Contour)int64ContourEx).finishDate;
			DateTime dateTime = CommonFunc.GetIntervalStart(startDate, nIntervalLengthMinutes);
			if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime, finishDate, guid))
			{
				break;
			}
			index++;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			while (dateTime < finishDate)
			{
				DateTime dateTime2 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingAssignmentBudgetTimephasedDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = reportingAssignmentBudgetTimephasedDataSet.AssignmentTimephasedData.NewAssignmentTimephasedDataRow();
					assignmentTimephasedDataRow.AssignmentUID = guid;
					assignmentTimephasedDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					assignmentTimephasedDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					assignmentTimephasedDataRow.ProjectUID = m_doc.docGuid;
					assignmentTimephasedDataRow.TaskUID = assnNode.taskGuid;
					assignmentTimephasedDataRow.AssignmentCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodCost(assnNode, dateTime, dateTime2)));
					assignmentTimephasedDataRow.AssignmentOvertimeCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodOvtCost(assnNode, dateTime, dateTime2)));
					assignmentTimephasedDataRow.AssignmentActualCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodActualCost(assnNode, dateTime, dateTime2)));
					assignmentTimephasedDataRow.AssignmentActualOvertimeCost = System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodActualOvtCost(assnNode, dateTime, dateTime2)));
					if (assnNode.fMaterial)
					{
						assignmentTimephasedDataRow.AssignmentWork = 0m;
						assignmentTimephasedDataRow.AssignmentOvertimeWork = 0m;
						assignmentTimephasedDataRow.AssignmentActualWork = 0m;
						assignmentTimephasedDataRow.AssignmentActualOvertimeWork = 0m;
						if (rscNode.isEnt)
						{
							assignmentTimephasedDataRow.AssignmentMaterialWork = System.Convert.ToDecimal(assnCntr.GetPeriodWork(assnNode, dateTime, dateTime2));
							assignmentTimephasedDataRow.AssignmentMaterialActualWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualWork(assnNode, dateTime, dateTime2));
						}
						else
						{
							assignmentTimephasedDataRow.AssignmentMaterialWork = 0m;
							assignmentTimephasedDataRow.AssignmentMaterialActualWork = 0m;
						}
					}
					else
					{
						assignmentTimephasedDataRow.AssignmentWork = System.Convert.ToDecimal(assnCntr.GetPeriodWork(assnNode, dateTime, dateTime2));
						assignmentTimephasedDataRow.AssignmentOvertimeWork = System.Convert.ToDecimal(assnCntr.GetPeriodOvtWork(assnNode, dateTime, dateTime2));
						assignmentTimephasedDataRow.AssignmentActualWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualWork(assnNode, dateTime, dateTime2));
						assignmentTimephasedDataRow.AssignmentActualOvertimeWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualOvtWork(assnNode, dateTime, dateTime2));
						assignmentTimephasedDataRow.AssignmentMaterialWork = 0m;
						assignmentTimephasedDataRow.AssignmentMaterialActualWork = 0m;
					}
					assignmentTimephasedDataRow.AssignmentBudgetCost = System.Convert.ToDecimal(assnCntr.GetPeriodBudgetCost(assnNode, dateTime, dateTime2));
					if (assnNode.fMaterial)
					{
						assignmentTimephasedDataRow.AssignmentBudgetWork = 0m;
						assignmentTimephasedDataRow.AssignmentBudgetMaterialWork = System.Convert.ToDecimal(assnCntr.GetPeriodBudgetWork(assnNode, dateTime, dateTime2));
					}
					else
					{
						assignmentTimephasedDataRow.AssignmentBudgetWork = System.Convert.ToDecimal(assnCntr.GetPeriodBudgetWork(assnNode, dateTime, dateTime2));
						assignmentTimephasedDataRow.AssignmentBudgetMaterialWork = 0m;
					}
					reportingAssignmentBudgetTimephasedDataSet.AssignmentTimephasedData.Rows.Add(assignmentTimephasedDataRow);
				}
				dateTime = dateTime2;
			}
			num++;
		}
		return reportingAssignmentBudgetTimephasedDataSet;
	}

	public ReportingTaskCoreTimephasedDataSet GetTaskCoreTimephasedDataSet(Guid[] entitiesGuidArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetTaskCoreTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingTaskCoreTimephasedDataSet GetTaskCoreTimephasedDataSetPaged(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, out int index, TaskByDayCache cache)
	{
		return GetTaskCoreTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index, cache);
	}

	private ReportingTaskCoreTimephasedDataSet GetTaskCoreTimephasedDataSetInternal(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		return GetTaskCoreTimephasedDataSetInternal(entitiesGuidArray, nIntervalLengthMinutes, enforceMaxRowLimit, out index, null);
	}

	private ReportingTaskCoreTimephasedDataSet GetTaskCoreTimephasedDataSetInternal(Guid[] entitiesGuidArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index, TaskByDayCache cache)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetTaskCoreTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingTaskCoreTimephasedDataSet reportingTaskCoreTimephasedDataSet = new ReportingTaskCoreTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		TaskCntr taskCntr = m_doc.GetTaskCntr();
		foreach (Guid guid in entitiesGuidArray)
		{
			TaskNode taskNode = taskCntr.FindTaskNode(guid);
			if (taskNode == null)
			{
				ULS.SendTraceTag(909337966u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetTaskCoreTimephasedDataSet called with a task UID '{0}' that is not present.", guid);
				index++;
				continue;
			}
			DateTime dateTime = CommonFunc.GetIntervalStart(TaskCntr.GetStart(taskNode), nIntervalLengthMinutes);
			DateTime finish = TaskCntr.GetFinish(taskNode);
			if (dateTime == DateTime.MinValue || finish == DateTime.MaxValue)
			{
				ULS.SendTraceTag(16875717u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "GetTaskCoreTimephasedDataSet called with a task UID '{0}' that has invalid start date or end date", guid);
				index++;
				continue;
			}
			if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime, finish, guid))
			{
				break;
			}
			index++;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			double num2 = taskCntr.ComputeActualFixedCost(taskNode);
			bool flag = false;
			while (dateTime < finish)
			{
				DateTime dateTime2 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingTaskCoreTimephasedDataSet.TaskTimephasedDataRow taskTimephasedDataRow = reportingTaskCoreTimephasedDataSet.TaskTimephasedData.NewTaskTimephasedDataRow();
					taskTimephasedDataRow.TaskUID = guid;
					taskTimephasedDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					taskTimephasedDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					taskTimephasedDataRow.ProjectUID = m_doc.docGuid;
					double periodFixedCost = taskCntr.GetPeriodFixedCost(taskNode, dateTime, dateTime2);
					taskTimephasedDataRow.TaskFixedCost = System.Convert.ToDecimal(periodFixedCost);
					if (Math.Abs(num2) > Math.Abs(periodFixedCost))
					{
						taskTimephasedDataRow.TaskActualFixedCost = System.Convert.ToDecimal(periodFixedCost);
						num2 -= periodFixedCost;
					}
					else
					{
						taskTimephasedDataRow.TaskActualFixedCost = System.Convert.ToDecimal(num2);
						num2 = 0.0;
					}
					if (cache != null && !flag)
					{
						flag = true;
						HashSet<Guid> assignmentsByTask = cache.GetAssignmentsByTask(guid);
						HashSet<Guid> budgetAssignmentsByTask = cache.GetBudgetAssignmentsByTask(guid);
						bool flag2 = false;
						bool flag3 = false;
						if (taskCntr.NumAssns(taskNode) != assignmentsByTask.Count)
						{
							ULS.SendTraceTag(20252638u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Could not match task assignment count ({0}) to cached assignment count ({1}) for task {2}", taskCntr.NumAssns(taskNode), assignmentsByTask.Count, guid);
							flag2 = true;
						}
						if (taskCntr.NumAssns(taskNode) != budgetAssignmentsByTask.Count)
						{
							ULS.SendTraceTag(20252639u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Could not match task assignment count ({0}) to cached budget assignment count ({1}) for task {2}", taskCntr.NumAssns(taskNode), budgetAssignmentsByTask.Count, guid);
							flag3 = true;
						}
						if (flag2 || flag3)
						{
							AssnCntr assnCntr = m_doc.GetAssnCntr();
							assnCntr.UseWorkTimeBetweenCache = true;
							AssnNode[] taskAssignments = assnCntr.GetTaskAssignments(taskNode);
							foreach (AssnNode assnNode in taskAssignments)
							{
								if (assignmentsByTask.Contains(assnNode.guid) && budgetAssignmentsByTask.Contains(assnNode.guid))
								{
									continue;
								}
								if (AssnCntr.IsUnAssigned(assnNode))
								{
									ULS.SendTraceTag(20252640u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Assignment ({0}) was not added to task because it is unassigned", assnNode.guid);
									continue;
								}
								ULS.SendTraceTag(20252641u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Adding assignment {0} values to task", assnNode.guid);
								DateTime dateTime3 = dateTime;
								while (dateTime3 < finish)
								{
									DateTime dateTime4 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime3) : (dateTime3 + timeSpan));
									if (!assignmentsByTask.Contains(assnNode.guid))
									{
										cache.AddAssignment(guid, dateTime3, assnNode.guid, System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodCost(assnNode, dateTime3, dateTime4))), System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodActualCost(assnNode, dateTime3, dateTime4))), System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodWork(assnNode, dateTime3, dateTime4))), taskActualWork: System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodActualWork(assnNode, dateTime3, dateTime4))), taskOvertimeWork: System.Convert.ToDecimal(CommonFunc.GetValidCost(assnCntr.GetPeriodOvtWork(assnNode, dateTime3, dateTime4))));
									}
									if (!budgetAssignmentsByTask.Contains(assnNode.guid))
									{
										cache.AddBudgetAssignment(guid, dateTime3, assnNode.guid, System.Convert.ToDecimal(assnCntr.GetPeriodBudgetCost(assnNode, dateTime, dateTime2)), assnNode.fMaterial ? 0m : System.Convert.ToDecimal(assnCntr.GetPeriodBudgetWork(assnNode, dateTime, dateTime2)));
									}
									dateTime3 = dateTime4;
								}
							}
							assnCntr.UseWorkTimeBetweenCache = false;
						}
					}
					reportingTaskCoreTimephasedDataSet.TaskTimephasedData.Rows.Add(taskTimephasedDataRow);
				}
				dateTime = dateTime2;
				num++;
			}
		}
		return reportingTaskCoreTimephasedDataSet;
	}

	public ReportingAssignmentCoreBaselineTimephasedDataSet GetAssignmentCoreBaselineTimephasedDataSet(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetAssignmentCoreBaselineTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingAssignmentCoreBaselineTimephasedDataSet GetAssignmentCoreBaselineTimephasedDataSetPaged(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, out int index)
	{
		return GetAssignmentCoreBaselineTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index);
	}

	private ReportingAssignmentCoreBaselineTimephasedDataSet GetAssignmentCoreBaselineTimephasedDataSetInternal(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetAssignmentCoreBaselineTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingAssignmentCoreBaselineTimephasedDataSet reportingAssignmentCoreBaselineTimephasedDataSet = new ReportingAssignmentCoreBaselineTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		AssnCntr assnCntr = m_doc.GetAssnCntr();
		RscCntr rscCntr = m_doc.GetRscCntr();
		for (int i = 0; i < baselineEntityArray.Length; i++)
		{
			Guid entityUid = baselineEntityArray[i].EntityUid;
			int baselineNumber = baselineEntityArray[i].BaselineNumber;
			AssnNode assnNode = assnCntr.FindAssnNode(entityUid);
			if (assnNode == null)
			{
				ULS.SendTraceTag(909337967u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetAssignmentCoreBaselineTimephasedDataSet called with an assignment UID '{0}' that is not present.", entityUid);
				index++;
				continue;
			}
			assnCntr.EnsureBaselines(assnNode);
			RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
			short num2 = (short)baselineNumber;
			Baseline baseline = assnNode.GetBaseline(num2);
			if (baseline == null || (baseline.workContour == null && baseline.costContour == null))
			{
				index++;
				continue;
			}
			DateTime dtStart = ((baseline.workContour != null) ? ((Int64Contour)baseline.workContour).startDate : ((Int64Contour)baseline.costContour).startDate);
			DateTime dateTime = CommonFunc.GetIntervalStart(dtStart, nIntervalLengthMinutes);
			if (baseline.costContour != null && dateTime > ((Int64Contour)baseline.costContour).startDate)
			{
				dateTime = ((Int64Contour)baseline.costContour).startDate;
			}
			DateTime dateTime2 = ((baseline.workContour != null) ? ((Int64Contour)baseline.workContour).finishDate : ((Int64Contour)baseline.costContour).finishDate);
			if (baseline.costContour != null && dateTime2 < ((Int64Contour)baseline.costContour).finishDate)
			{
				dateTime2 = ((Int64Contour)baseline.costContour).finishDate;
			}
			if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime, dateTime2, entityUid))
			{
				break;
			}
			index++;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			bool fMaterial = assnNode.fMaterial;
			while (dateTime < dateTime2)
			{
				DateTime dateTime3 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingAssignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDataRow = reportingAssignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData.NewAssignmentTimephasedBaselineDataRow();
					assignmentTimephasedBaselineDataRow.AssignmentUID = entityUid;
					assignmentTimephasedBaselineDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					assignmentTimephasedBaselineDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					assignmentTimephasedBaselineDataRow.BaselineNumber = baselineNumber;
					assignmentTimephasedBaselineDataRow.ProjectUID = assnNode.projGuid;
					assignmentTimephasedBaselineDataRow.TaskUID = assnNode.taskGuid;
					assignmentTimephasedBaselineDataRow.AssignmentBaselineCost = System.Convert.ToDecimal(assnCntr.GetPeriodBaselineCost(assnNode, num2, dateTime, dateTime3));
					if (fMaterial)
					{
						assignmentTimephasedBaselineDataRow.AssignmentBaselineWork = 0m;
						if (rscNode.isEnt)
						{
							assignmentTimephasedBaselineDataRow.AssignmentBaselineMaterialWork = System.Convert.ToDecimal(assnCntr.GetPeriodBaselineWork(assnNode, num2, dateTime, dateTime3));
						}
						else
						{
							assignmentTimephasedBaselineDataRow.AssignmentBaselineMaterialWork = 0m;
						}
					}
					else
					{
						assignmentTimephasedBaselineDataRow.AssignmentBaselineWork = System.Convert.ToDecimal(assnCntr.GetPeriodBaselineWork(assnNode, num2, dateTime, dateTime3));
						assignmentTimephasedBaselineDataRow.AssignmentBaselineMaterialWork = 0m;
					}
					reportingAssignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData.AddAssignmentTimephasedBaselineDataRow(assignmentTimephasedBaselineDataRow);
				}
				dateTime = dateTime3;
				num++;
			}
		}
		return reportingAssignmentCoreBaselineTimephasedDataSet;
	}

	public ReportingAssignmentBudgetBaselineTimephasedDataSet GetAssignmentBudgetBaselineTimephasedDataSet(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetAssignmentBudgetBaselineTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingAssignmentBudgetBaselineTimephasedDataSet GetAssignmentBudgetBaselineTimephasedDataSetPaged(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, out int index)
	{
		return GetAssignmentBudgetBaselineTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index);
	}

	private ReportingAssignmentBudgetBaselineTimephasedDataSet GetAssignmentBudgetBaselineTimephasedDataSetInternal(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetAssignmentBudgetBaselineTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingAssignmentBudgetBaselineTimephasedDataSet reportingAssignmentBudgetBaselineTimephasedDataSet = new ReportingAssignmentBudgetBaselineTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		AssnCntr assnCntr = m_doc.GetAssnCntr();
		RscCntr rscCntr = m_doc.GetRscCntr();
		for (int i = 0; i < baselineEntityArray.Length; i++)
		{
			Guid entityUid = baselineEntityArray[i].EntityUid;
			int baselineNumber = baselineEntityArray[i].BaselineNumber;
			AssnNode assnNode = assnCntr.FindAssnNode(entityUid);
			if (assnNode == null)
			{
				ULS.SendTraceTag(926316659u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetAssignmentBudgetBaselineTimephasedDataSet called with an assignment UID '{0}' that is not present.", entityUid);
				index++;
				continue;
			}
			assnCntr.EnsureBaselines(assnNode);
			RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
			short num2 = (short)baselineNumber;
			Baseline baseline = assnNode.GetBaseline(num2);
			if (baseline == null)
			{
				index++;
				continue;
			}
			Int64ContourEx int64ContourEx = ((baseline.budgetWorkContour != null) ? ((Int64ContourEx)baseline.budgetWorkContour) : ((Int64ContourEx)baseline.budgetCostContour));
			if (int64ContourEx == null)
			{
				index++;
				continue;
			}
			DateTime dateTime = CommonFunc.GetIntervalStart(((Int64Contour)int64ContourEx).startDate, nIntervalLengthMinutes);
			DateTime finishDate = ((Int64Contour)int64ContourEx).finishDate;
			if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime, finishDate, entityUid))
			{
				break;
			}
			index++;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			bool fMaterial = assnNode.fMaterial;
			while (dateTime < finishDate)
			{
				DateTime dateTime2 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingAssignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDataRow = reportingAssignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineData.NewAssignmentTimephasedBaselineDataRow();
					assignmentTimephasedBaselineDataRow.AssignmentUID = entityUid;
					assignmentTimephasedBaselineDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					assignmentTimephasedBaselineDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					assignmentTimephasedBaselineDataRow.BaselineNumber = baselineNumber;
					assignmentTimephasedBaselineDataRow.ProjectUID = assnNode.projGuid;
					assignmentTimephasedBaselineDataRow.TaskUID = assnNode.taskGuid;
					assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetCost = System.Convert.ToDecimal(assnCntr.GetPeriodBaselineBudgetCost(assnNode, num2, dateTime, dateTime2));
					if (fMaterial)
					{
						assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetWork = 0m;
						if (rscNode.isEnt)
						{
							assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetMaterialWork = System.Convert.ToDecimal(assnCntr.GetPeriodBaselineBudgetWork(assnNode, num2, dateTime, dateTime2));
						}
						else
						{
							assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetMaterialWork = 0m;
						}
					}
					else
					{
						assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetWork = System.Convert.ToDecimal(assnCntr.GetPeriodBaselineBudgetWork(assnNode, num2, dateTime, dateTime2));
						assignmentTimephasedBaselineDataRow.AssignmentBaselineBudgetMaterialWork = 0m;
					}
					reportingAssignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineData.AddAssignmentTimephasedBaselineDataRow(assignmentTimephasedBaselineDataRow);
				}
				dateTime = dateTime2;
				num++;
			}
		}
		return reportingAssignmentBudgetBaselineTimephasedDataSet;
	}

	public ReportingTaskCoreBaselineTimephasedDataSet GetTaskBaselineCoreTimephasedDataSet(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetTaskBaselineCoreTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingTaskCoreBaselineTimephasedDataSet GetTaskBaselineCoreTimephasedDataSetPaged(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, out int index)
	{
		return GetTaskBaselineCoreTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index);
	}

	private ReportingTaskCoreBaselineTimephasedDataSet GetTaskBaselineCoreTimephasedDataSetInternal(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetTaskBaselineCoreTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingTaskCoreBaselineTimephasedDataSet reportingTaskCoreBaselineTimephasedDataSet = new ReportingTaskCoreBaselineTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		TaskCntr taskCntr = m_doc.GetTaskCntr();
		for (int i = 0; i < baselineEntityArray.Length; i++)
		{
			Guid entityUid = baselineEntityArray[i].EntityUid;
			int baselineNumber = baselineEntityArray[i].BaselineNumber;
			TaskNode taskNode = taskCntr.FindTaskNode(entityUid);
			if (taskNode == null)
			{
				ULS.SendTraceTag(909337968u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetTaskBaselineCoreTimephasedDataSet called with a task UID '{0}' that is not present.", entityUid);
				index++;
				continue;
			}
			taskCntr.EnsureBaselines(taskNode);
			short num2 = (short)baselineNumber;
			Baseline baseline = taskNode.GetBaseline(num2);
			if (baseline == null || (baseline.workContour == null && baseline.costContour == null))
			{
				index++;
				continue;
			}
			DateTime dtStart = ((baseline.workContour == null) ? ((Int64Contour)baseline.costContour).startDate : ((baseline.costContour != null) ? ((((Int64Contour)baseline.workContour).startDate >= ((Int64Contour)baseline.costContour).startDate) ? ((Int64Contour)baseline.costContour).startDate : ((Int64Contour)baseline.workContour).startDate) : ((Int64Contour)baseline.workContour).startDate));
			DateTime dateTime = CommonFunc.GetIntervalStart(dtStart, nIntervalLengthMinutes);
			DateTime dateTime2 = ((baseline.workContour == null) ? ((Int64Contour)baseline.costContour).finishDate : ((baseline.costContour != null) ? ((((Int64Contour)baseline.workContour).finishDate <= ((Int64Contour)baseline.costContour).finishDate) ? ((Int64Contour)baseline.costContour).finishDate : ((Int64Contour)baseline.workContour).finishDate) : ((Int64Contour)baseline.workContour).finishDate));
			if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime, dateTime2, entityUid))
			{
				break;
			}
			index++;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			_ = baseline.fixedCost * taskNode.pctComplete / 100.0;
			while (dateTime < dateTime2)
			{
				DateTime dateTime3 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingTaskCoreBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = reportingTaskCoreBaselineTimephasedDataSet.TaskTimephasedBaselineData.NewTaskTimephasedBaselineDataRow();
					taskTimephasedBaselineDataRow.ProjectUID = m_doc.docGuid;
					taskTimephasedBaselineDataRow.TaskUID = entityUid;
					taskTimephasedBaselineDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					taskTimephasedBaselineDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					taskTimephasedBaselineDataRow.BaselineNumber = baselineNumber;
					taskTimephasedBaselineDataRow.TaskBaselineCost = System.Convert.ToDecimal(taskCntr.GetPeriodBaselineCost(taskNode, num2, dateTime, dateTime3));
					taskTimephasedBaselineDataRow.TaskBaselineFixedCost = System.Convert.ToDecimal(taskCntr.GetPeriodBaselineFixedCost(taskNode, num2, dateTime, dateTime3));
					taskTimephasedBaselineDataRow.TaskBaselineWork = System.Convert.ToDecimal(taskCntr.GetPeriodBaselineWork(taskNode, num2, dateTime, dateTime3));
					reportingTaskCoreBaselineTimephasedDataSet.TaskTimephasedBaselineData.Rows.Add(taskTimephasedBaselineDataRow);
				}
				dateTime = dateTime3;
				num++;
			}
		}
		return reportingTaskCoreBaselineTimephasedDataSet;
	}

	public ReportingTaskBudgetBaselineTimephasedDataSet GetTaskBudgetBaselineTimephasedDataSet(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes)
	{
		int index = 0;
		return GetTaskBudgetBaselineTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: false, out index);
	}

	public ReportingTaskBudgetBaselineTimephasedDataSet GetTaskBudgetBaselineTimephasedDataSetPaged(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, out int index)
	{
		return GetTaskBudgetBaselineTimephasedDataSetInternal(baselineEntityArray, nIntervalLengthMinutes, enforceMaxRowLimit: true, out index);
	}

	private ReportingTaskBudgetBaselineTimephasedDataSet GetTaskBudgetBaselineTimephasedDataSetInternal(BaselineEntity[] baselineEntityArray, int nIntervalLengthMinutes, bool enforceMaxRowLimit, out int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		index = 0;
		int num = 0;
		if (nIntervalLengthMinutes <= 0)
		{
			throw new ReportException("Invalid call to GetTaskBudgetBaselineTimephasedDataSet. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		ReportingTaskBudgetBaselineTimephasedDataSet reportingTaskBudgetBaselineTimephasedDataSet = new ReportingTaskBudgetBaselineTimephasedDataSet();
		TimeSpan timeSpan = new TimeSpan(0, nIntervalLengthMinutes, 0);
		TaskCntr taskCntr = m_doc.GetTaskCntr();
		for (int i = 0; i < baselineEntityArray.Length; i++)
		{
			Guid entityUid = baselineEntityArray[i].EntityUid;
			int baselineNumber = baselineEntityArray[i].BaselineNumber;
			TaskNode taskNode = taskCntr.FindTaskNode(entityUid);
			if (taskNode == null)
			{
				ULS.SendTraceTag(929524339u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "GetTaskBudgetBaselineTimephasedDataSet called with a task UID '{0}' that is not present.", entityUid);
				index++;
				continue;
			}
			taskCntr.EnsureBaselines(taskNode);
			short num2 = (short)baselineNumber;
			Baseline baseline = taskNode.GetBaseline(num2);
			if (baseline == null || baseline.budgetWorkContour == null)
			{
				index++;
				continue;
			}
			DateTime dateTime = CommonFunc.GetIntervalStart(((Int64Contour)baseline.budgetWorkContour).startDate, nIntervalLengthMinutes);
			DateTime finishDate = ((Int64Contour)baseline.budgetWorkContour).finishDate;
			if (IsRowLimitReached(nIntervalLengthMinutes, enforceMaxRowLimit, num, dateTime, finishDate, entityUid))
			{
				break;
			}
			index++;
			if (!IsDateValidForFiscalPeriod(dateTime))
			{
				continue;
			}
			while (dateTime < finishDate)
			{
				DateTime dateTime2 = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime) : (dateTime + timeSpan));
				if (IsDateValidForFiscalPeriod(dateTime))
				{
					ReportingTaskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = reportingTaskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData.NewTaskTimephasedBaselineDataRow();
					taskTimephasedBaselineDataRow.ProjectUID = m_doc.docGuid;
					taskTimephasedBaselineDataRow.TaskUID = entityUid;
					taskTimephasedBaselineDataRow.TimeByDay = (ReportingTPRollupFeatureEnabled ? GetRollupDate(dateTime, isByDayDate: true) : dateTime);
					taskTimephasedBaselineDataRow.FiscalPeriodUID = GetFiscalPeriodUidForDate(dateTime);
					taskTimephasedBaselineDataRow.BaselineNumber = baselineNumber;
					taskTimephasedBaselineDataRow.TaskBaselineBudgetCost = System.Convert.ToDecimal(taskCntr.GetPeriodBaselineBudgetCost(taskNode, num2, dateTime, dateTime2));
					taskTimephasedBaselineDataRow.TaskBaselineBudgetWork = System.Convert.ToDecimal(taskCntr.GetPeriodBaselineBudgetWork(taskNode, num2, dateTime, dateTime2));
					reportingTaskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData.Rows.Add(taskTimephasedBaselineDataRow);
				}
				dateTime = dateTime2;
				num++;
			}
		}
		return reportingTaskBudgetBaselineTimephasedDataSet;
	}

	private static bool IsRowLimitReached(int nIntervalLengthMinutes, bool enforceMaxRowLimit, int rowCount, DateTime currStart, DateTime dtNodeEnd, Guid guid)
	{
		if (enforceMaxRowLimit && (double)rowCount + dtNodeEnd.Subtract(currStart).TotalMinutes / (double)nIntervalLengthMinutes > 500000.0)
		{
			if (rowCount == 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Reporting publish failed. The entity '{0}' is too large", new object[1] { guid });
				ULS.SendTraceTag(2488066u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			return true;
		}
		return false;
	}

	public DateTime GetRollupDate(DateTime date, bool isByDayDate = false)
	{
		return ReportingTimephasedMode switch
		{
			Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode.Weekly => GetDateForWeek(date, isByDayDate), 
			Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode.Monthly => GetDateForMonth(date, isByDayDate), 
			Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode.FiscalYear => GetDateForFiscalPeriod(date, isByDayDate), 
			_ => GetDateForDay(date, isByDayDate), 
		};
	}

	private DateTime GetDateForDay(DateTime date, bool isByDayDate = false)
	{
		DateTime dateTime = (isByDayDate ? date : date.AddDays(1.0));
		dateTime = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
		ULS.SendTraceTag(33572489u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "GetDateForDay returns {0} for date {1} with isEndOfDay set to {2}", dateTime, date, isByDayDate);
		return dateTime;
	}

	private DateTime GetDateForWeek(DateTime date, bool isByDayDate)
	{
		DateTime dateTime = date;
		int weekOfYear = calendar.GetWeekOfYear(date, CalendarWeekRule, FirstDayOfWeek);
		int num = weekOfYear;
		while (weekOfYear == num)
		{
			dateTime = dateTime.AddDays((!isByDayDate) ? 1 : (-1));
			num = calendar.GetWeekOfYear(dateTime, CalendarWeekRule, FirstDayOfWeek);
		}
		dateTime = (isByDayDate ? dateTime.AddDays(1.0) : dateTime);
		ULS.SendTraceTag(33572490u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "GetDateForWeek returns {0} for date {1} with isByDayDate set to {2}", dateTime, date, isByDayDate);
		return dateTime;
	}

	private DateTime GetDateForMonth(DateTime date, bool isByDayDate)
	{
		DateTime dateTime = new DateTime(date.Year, date.Month, 1);
		dateTime = (isByDayDate ? dateTime : dateTime.AddMonths(1));
		ULS.SendTraceTag(33572491u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "GetDateForMonth returns {0} for date {1} with isByDayDate set to {2}", dateTime, date, isByDayDate);
		return dateTime;
	}

	private DateTime GetDateForFiscalPeriod(DateTime date, bool isByDayDate)
	{
		DateTime dateTime = date;
		bool flag = false;
		foreach (FiscalPeriodDataSet.FiscalPeriodsRow row in FiscalPeriods.Rows)
		{
			if (date >= row.WFISCAL_PERIOD_START_DATE && date <= row.WFISCAL_PERIOD_FINISH_DATE)
			{
				flag = true;
				dateTime = (isByDayDate ? row.WFISCAL_PERIOD_START_DATE.Date : row.WFISCAL_PERIOD_FINISH_DATE.Date.AddDays(1.0));
				break;
			}
		}
		if (!flag)
		{
			dateTime = dateTime.Date.AddDays(1.0);
			ULS.SendTraceTag(33572492u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "No fiscal Period found. GetDateForFiscalPeriod returns {0} for date {1} with isByDayDate set to {2}", dateTime, date, isByDayDate);
		}
		ULS.SendTraceTag(33572493u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "GetDateForFiscalPeriod returns {0} for date {1} with isByDayDate set to {2}", dateTime, date, isByDayDate);
		return dateTime;
	}

	private bool IsDateValidForFiscalPeriod(DateTime date)
	{
		if (ReportingTPRollupFeatureEnabled && ReportingTimephasedMode == Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode.FiscalYear)
		{
			foreach (FiscalPeriodDataSet.FiscalPeriodsRow row in FiscalPeriods.Rows)
			{
				if (date >= row.WFISCAL_PERIOD_START_DATE && date <= row.WFISCAL_PERIOD_FINISH_DATE)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private Guid GetFiscalPeriodUidForDate(DateTime date)
	{
		Guid guid = Guid.Empty;
		if (ReportingTPRollupFeatureEnabled && ReportingTimephasedMode == Microsoft.Office.Project.Server.Library.Admin.ReportingTimephasedMode.FiscalYear)
		{
			foreach (FiscalPeriodDataSet.FiscalPeriodsRow row in FiscalPeriods.Rows)
			{
				if (date >= row.WFISCAL_PERIOD_START_DATE && date <= row.WFISCAL_PERIOD_FINISH_DATE)
				{
					guid = row.WFISCAL_PERIOD_UID;
					break;
				}
			}
		}
		ULS.SendTraceTag(33572494u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "GetFiscalPeriodUidForDate returns {0} for date {1} ", guid, date);
		return guid;
	}
}
