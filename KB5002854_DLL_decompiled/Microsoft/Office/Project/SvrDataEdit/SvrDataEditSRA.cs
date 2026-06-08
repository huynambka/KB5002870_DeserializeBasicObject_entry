using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class SvrDataEditSRA : ISvrEditSRA
{
	private const string AvailabilityRowName = "Availability";

	private const string CapacityRowName = "Capacity";

	private DAL.StoreDal m_storeDal;

	private DataStoreEnum m_store;

	private SvrDoc m_global;

	private IPlatformContext m_context;

	private TimePhasedDataAccess m_sraDataDataAccess;

	private bool m_siteUsesEngagement;

	public SvrDoc global
	{
		get
		{
			if (m_global == null)
			{
				ULS.SendTraceTag(959805050u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Get Global Doc GUID.");
				try
				{
					Guid globalDocGuid = DataAccess.GetGlobalDocGuid();
					if (globalDocGuid != WinConst.s_bad_guid)
					{
						m_global = new SvrDoc(globalDocGuid, DataAccess, null);
					}
					else
					{
						ULS.SendTraceTag(959805232u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Failed to obtain Global Doc GUID.");
					}
				}
				catch (Exception)
				{
					ULS.SendTraceTag(959805233u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception obtaining Global Doc GUID.");
					throw;
				}
			}
			return m_global;
		}
	}

	public ISvrDataAccess DataAccess => (ISvrDataAccess)(((object)m_sraDataDataAccess) ?? ((object)m_storeDal.Dataedit));

	public SvrDataEditSRA(IPlatformContext context, DataStoreEnum store)
		: this(context, store, clearErrors: true)
	{
	}

	public SvrDataEditSRA(IPlatformContext context, DataStoreEnum store, bool clearErrors)
	{
		if (context == null)
		{
			throw new ArgumentException("No platform context");
		}
		m_context = context;
		if (clearErrors)
		{
			m_context.Error.ClearAllErrors();
		}
		m_store = store;
		m_storeDal = new DAL.StoreDal(m_context.Dal, m_store);
		m_siteUsesEngagement = Engagement.IsResourceEngagementsFeatureEnabled(m_context);
	}

	public bool ExecuteUpdateSRA(Guid projectUID, bool fDelete)
	{
		bool flag = false;
		try
		{
			TimeSpan timeout = TimeSpan.FromSeconds(1.0);
			DataSet allEnterpriseResourcesForSRAUpdate = m_context.Dal.Operational.Assignment.GetAllEnterpriseResourcesForSRAUpdate(projectUID);
			if (allEnterpriseResourcesForSRAUpdate != null && allEnterpriseResourcesForSRAUpdate.Tables[0].Rows.Count >= 1)
			{
				HashSet<Guid> hashSet = allEnterpriseResourcesForSRAUpdate.Tables[0].AsEnumerable().ToSet((DataRow dr) => (Guid)dr[0]);
				StatusingPageLoadDataSet dataset = m_context.Dal.Operational.Project.ReadProjectDataForSRAs(projectUID, hashSet);
				m_sraDataDataAccess = new TimePhasedDataAccess(dataset, m_storeDal.Dataedit);
				foreach (Guid item in hashSet)
				{
					int num = 0;
					m_context.Error.SendTraceTag(2131739u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Medium, "ExecuteUpdateSRA for ProjectUid: {0} ResUid:{1}", projectUID, item);
					while (!UpdateSummaryResourceAssignments(projectUID, item, fDelete))
					{
						m_context.Error.SendTraceTag(2131740u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.High, "UpdateSummaryResourceAssignments failed with ProjUid:{0}, ResUid:{1}", projectUID, item);
						Thread.Sleep(timeout);
						num++;
						if (num > 3)
						{
							return false;
						}
					}
				}
			}
			return true;
		}
		finally
		{
			m_sraDataDataAccess = null;
		}
	}

	private void BeginTransaction()
	{
		m_context.Dal.BeginTransaction();
	}

	private void CommitTransaction()
	{
		m_context.Dal.CommitTransaction();
	}

	private void RollbackTransaction()
	{
		m_context.Dal.RollbackTransaction();
	}

	public bool UpdateSummaryResourceAssignments(Guid docGuid, Guid rscGuid, bool fProjBeingDeleted)
	{
		return UpdateSummaryResourceAssignments(docGuid, rscGuid, null, fProjBeingDeleted);
	}

	public bool UpdateSummaryResourceAssignmentsFromTimephasedData(Guid docGuid, Guid rscGuid, SRATimephasedData sraTimePhasedData)
	{
		return UpdateSummaryResourceAssignments(docGuid, rscGuid, sraTimePhasedData, fProjBeingDeleted: false);
	}

	public bool UpdateSummaryResourceAssignments(Guid docGuid, Guid rscGuid, SRATimephasedData sraTimePhasedData, bool fProjBeingDeleted)
	{
		ULS.SendTraceTag(959805234u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Update Summary Resource Assignment. ProjUid={0}, ResUid={1}", docGuid, rscGuid);
		Guid summaryResourceAssignmentUid = DataAccess.GetSummaryResourceAssignmentUid(SRADoc.serverSRAProjGuid, rscGuid);
		if (summaryResourceAssignmentUid == Guid.Empty)
		{
			RecreateServerLevelSummaryResourceAssignment(rscGuid, createNew: true);
		}
		else if (!m_storeDal.Dataedit.ValidateServerLevelSummaryResourceAssignment(rscGuid, summaryResourceAssignmentUid))
		{
			ULS.SendTraceTag(1650669433u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.High, "Node Consistency Message: Recreating Server Level Summary Resource Assignment. ResUid={0}", rscGuid);
			RecreateServerLevelSummaryResourceAssignment(rscGuid, createNew: false);
		}
		bool flag = false;
		bool flag2 = false;
		SRADoc sRADoc = new SRADoc(Guid.Empty, DataAccess, global);
		try
		{
			BeginTransaction();
			summaryResourceAssignmentUid = DataAccess.LockServerLevelSummaryResourceAssignment(rscGuid);
			if (summaryResourceAssignmentUid != Guid.Empty && !m_context.Error.HasErrors)
			{
				flag2 = true;
				short bookingType = 0;
				if (sraTimePhasedData == null)
				{
					DataSet bookingTypeForSRA = m_storeDal.Project.GetBookingTypeForSRA(docGuid, rscGuid);
					if (bookingTypeForSRA != null && bookingTypeForSRA.Tables[0].Rows.Count == 1)
					{
						bookingType = System.Convert.ToInt16(bookingTypeForSRA.Tables[0].Rows[0][0]);
					}
				}
				sRADoc.UpdateSRAs(docGuid, rscGuid, bookingType, sraTimePhasedData, fProjBeingDeleted, Engagement.IsResourceEngagementsFeatureEnabled(m_context));
				CommitTransaction();
				flag = true;
			}
		}
		catch (Exception)
		{
			if (flag2)
			{
				throw;
			}
		}
		finally
		{
			if (!flag)
			{
				RollbackTransaction();
				if (!flag2)
				{
					ULS.SendTraceTag(3453326u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Could not lock Summary Resource Assignment. ProjUid={0}, ResUid={1}", docGuid, rscGuid);
				}
				else
				{
					ULS.SendTraceTag(959805235u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Message: Error Updating Summary Resource Assignment. ProjUid={0}, ResUid={1}", docGuid, rscGuid);
				}
			}
		}
		return flag;
	}

	private void CreateBlankSummaryResourceAssignment(Guid rscGuid)
	{
		ULS.SendTraceTag(959805236u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Create New Summary Resource Assignment. ResUid={0}", rscGuid);
		SRADoc sRADoc = new SRADoc(Guid.Empty, DataAccess, global);
		try
		{
			BeginTransaction();
			sRADoc.SaveBlankServerLevelSRA(rscGuid);
			CommitTransaction();
		}
		catch
		{
			RollbackTransaction();
			ULS.SendTraceTag(959805237u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Message: Exception Creating New Summary Resource Assignment. ResUid={0}", rscGuid);
		}
	}

	internal void UpgradeSRAsForResource(Guid rscGuid)
	{
		SRADoc sRADoc = new SRADoc(Guid.Empty, DataAccess, global);
		if (sRADoc.ConvertRemainingWorkContourToElapsed(rscGuid))
		{
			Guid summaryResourceAssignmentUid = DataAccess.GetSummaryResourceAssignmentUid(SRADoc.serverSRAProjGuid, rscGuid);
			RecreateServerLevelSummaryResourceAssignment(rscGuid, summaryResourceAssignmentUid == Guid.Empty);
		}
		else
		{
			DataAccess.DeleteSummaryResourceAssignment(SRADoc.serverSRAProjGuid, rscGuid);
		}
	}

	public bool RecreateServerLevelSummaryResourceAssignment(Guid rscGuid)
	{
		return RecreateServerLevelSummaryResourceAssignment(rscGuid, createNew: true);
	}

	public bool RecreateServerLevelSummaryResourceAssignment(Guid rscGuid, bool createNew)
	{
		ULS.SendTraceTag(959805238u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Recreate Server Level Summary Resource Assignment. ResUid={0}", rscGuid);
		bool flag = false;
		bool flag2 = false;
		SRADoc sRADoc = new SRADoc(Guid.Empty, DataAccess, global);
		if (createNew)
		{
			CreateBlankSummaryResourceAssignment(rscGuid);
		}
		try
		{
			BeginTransaction();
			Guid guid = DataAccess.LockServerLevelSummaryResourceAssignment(rscGuid);
			if (guid != Guid.Empty && !m_context.Error.HasErrors)
			{
				flag2 = true;
				sRADoc.RecreateServerLevelSRA(rscGuid, guid);
				CommitTransaction();
				flag = true;
			}
		}
		catch (Exception)
		{
			if (flag2)
			{
				ULS.SendTraceTag(959805239u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Message: Exception Recreating Server Level Summary Resource Assignment. ResUid={0}", rscGuid);
				throw;
			}
		}
		finally
		{
			if (!flag)
			{
				RollbackTransaction();
				if (!flag2)
				{
					ULS.SendTraceTag(3453327u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Could not lock Summary Resource Assignment. ResUid={0}", rscGuid);
				}
			}
		}
		return flag;
	}

	public void GetResUsageAndAvailability(Guid[] rscUIDs, DataSet ds, bool includeProposedBookings, bool includeResPlanUtilization, short timescale)
	{
		HashSet<Guid> projUidsToIncludeProposedBookings;
		if (includeProposedBookings)
		{
			ReportingProjectsListDataSet projectList = m_context.Dal.Operational.Project.GetProjectList();
			IEnumerable<Guid> collection = from row in projectList.ListOfProjects.OfType<ReportingProjectsListDataSet.ListOfProjectsRow>()
				select row.ProjectUID;
			projUidsToIncludeProposedBookings = new HashSet<Guid>(collection);
		}
		else
		{
			projUidsToIncludeProposedBookings = new HashSet<Guid>();
		}
		GetResUsageAndAvailability(rscUIDs, ds, projUidsToIncludeProposedBookings, includeProposedBookings, includeResPlanUtilization, timescale);
	}

	public void GetResUsageAndAvailability(Guid[] rscUIDs, DataSet ds, HashSet<Guid> projUidsToIncludeProposedBookings, bool includeProposedBookingsForProjectLevelSRAs, bool includeResPlanUtilization, short timescale)
	{
		DataTable dataTable = ds.Tables[0];
		DataRow dataRow = dataTable.Rows[0];
		DataRow dataRow2 = dataTable.Rows[dataTable.Rows.Count - 1];
		DateTime startDate = (DateTime)dataRow["StartDate"];
		DateTime endDate = (DateTime)dataRow2["EndDate"];
		ReportingResourceCapacityPlanningDataSet reportingResourceCapacityPlanningDataSet = null;
		if (m_siteUsesEngagement)
		{
			Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(m_context);
			reportingResourceCapacityPlanningDataSet = optimizer.GetOptimizerWork(rscUIDs, timescale, startDate, endDate, includeProposedBookings: true);
			(from row in reportingResourceCapacityPlanningDataSet.ResourceAssignmentData.OfType<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow>()
				where row.BookingType == 1m && !projUidsToIncludeProposedBookings.Contains(row.ProjectUID)
				select row).Apply(delegate(ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow r)
			{
				r.Delete();
			});
			reportingResourceCapacityPlanningDataSet.AcceptChanges();
		}
		SvrDoc svrDoc = new SvrDoc(SRADoc.serverSRAProjGuid, DataAccess, global);
		ProjectLevelSRACntr projectLevelSRACntr = new ProjectLevelSRACntr(svrDoc, global);
		SRADoc.LoadResources(svrDoc, rscUIDs);
		svrDoc.SetSRACntr(projectLevelSRACntr);
		for (int num = 0; num < rscUIDs.Length; num++)
		{
			projectLevelSRACntr.LoadAllProjectLevelSRAs(rscUIDs[num], includeProposedBookingsForProjectLevelSRAs, loadResources: true);
		}
		GetResUsageAndAvailability(projectLevelSRACntr, ds, includeResPlanUtilization, reportingResourceCapacityPlanningDataSet);
	}

	private short ExtractResourcePlanUtilization(Guid ProjUid)
	{
		ResourcePlanDal resourcePlanDal = new ResourcePlanDal(m_context.Dal, DataStoreEnum.PublishedStore);
		resourcePlanDal.GetResourcePlanDataTyped(ProjUid, out var resourcePlanUtilizationType, out var _);
		if (System.Convert.IsDBNull(resourcePlanUtilizationType))
		{
			DataSet dataSet = m_context.Dal.Operational.Timesheet.ReadTimesheetLines(ProjUid);
			if (dataSet.Tables[0].Rows.Count <= 0)
			{
				return System.Convert.ToInt16(ResourcePlanConst.UtilizationType.s_utilization_from_assignments);
			}
			return System.Convert.ToInt16(ResourcePlanConst.UtilizationType.s_utilization_admin_time);
		}
		return (short)resourcePlanUtilizationType;
	}

	public void GetResUsageAndAvailability(AssnCntr assnCntr, DataSet ds, bool includeResPlanUtilization, ReportingResourceCapacityPlanningDataSet assignmentDataSet = null)
	{
		RscCntr rscCntr = assnCntr.doc.GetRscCntr();
		CalCntr calCntr = assnCntr.doc.GetCalCntr();
		DataTable dataTable = ds.Tables[0];
		DataTable dataTable2 = ds.Tables[1];
		int count = dataTable.Rows.Count;
		int num = rscCntr.NumHelems();
		int num2 = 8 - ((!includeResPlanUtilization) ? 1 : 0);
		Dictionary<Guid, IEnumerable<IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow>>> dictionary = null;
		if (m_siteUsesEngagement && assignmentDataSet.ResourceAssignmentData != null)
		{
			dictionary = (from r in assignmentDataSet.ResourceAssignmentData.Rows.OfType<ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow>()
				group r by r.ResourceUID).ToDictionary((IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> grp) => grp.Key, (IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> grp) => from r in grp
				orderby r.ProjectName
				group r by r.ProjectUID);
		}
		ITimephasedWorkUnitTranslator workTranslator = new TimephasedDataToDataRowWorkTranslator();
		for (int num3 = 0; num3 < num; num3++)
		{
			RscNode node = rscCntr.GetNode(num3);
			if (node == null || node.type != 0)
			{
				continue;
			}
			CalNode calNode = calCntr.FindCalNode(node.calGuid, createResCalIfNotFound: true);
			if (calNode == null)
			{
				ULS.ShipAssertTag(926316900u, ULSCat.msoulscat_PS_ProjectOperations, false, "the resource does not have a calendar");
				continue;
			}
			IRscData rscData = node.GetRscData();
			UnitMultiplier unitMultiplier = ReportingResourceSerializer.GetUnitMultiplier(rscData);
			DataRow dataRow = CreateTimephasedRow(dataTable2, PSUtility.NewSequentialUid(), "Capacity", node.name, Microsoft.Office.Project.Server.Library.Resource.TimePhasedRowType.Capacity, Guid.Empty, node.guid, node.bookingType, -1, includeResPlanUtilization);
			DataRow dataRow2 = CreateTimephasedRow(dataTable2, PSUtility.NewSequentialUid(), "Availability", node.name, Microsoft.Office.Project.Server.Library.Resource.TimePhasedRowType.Availability, Guid.Empty, node.guid, node.bookingType, -1, includeResPlanUtilization);
			for (int num4 = 0; num4 < count; num4++)
			{
				int columnIndex = num2 + num4;
				if (!node.isInactive)
				{
					DataRow dataRow3 = dataTable.Rows[num4];
					DateTime dtStart = (DateTime)dataRow3[0];
					DateTime dtEnd = (DateTime)dataRow3[1];
					long capacity = CalCntr.GetCapacity(unitMultiplier, calNode, dtStart, dtEnd);
					dataRow[columnIndex] = capacity / 10000;
				}
				else
				{
					dataRow[columnIndex] = 0;
				}
				dataRow2[columnIndex] = dataRow[columnIndex];
			}
			if (m_siteUsesEngagement)
			{
				if (!dictionary.TryGetValue(node.guid, out var value))
				{
					continue;
				}
				foreach (IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> item in value)
				{
					ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow resourceAssignmentDataRow = item.First();
					DataRow dataRow4 = CreateTimephasedRow(dataTable2, PSUtility.NewSequentialUid(), resourceAssignmentDataRow.ProjectName, resourceAssignmentDataRow.ResourceName, Microsoft.Office.Project.Server.Library.Resource.TimePhasedRowType.Assignment, item.Key, resourceAssignmentDataRow.ResourceUID, (short)resourceAssignmentDataRow.BookingType, (short)resourceAssignmentDataRow.UtilSetting, includeResPlanUtilization);
					PopulateTimephasedDataRowFromDataSet(dataRow4, item, num2, dataTable);
					for (int num5 = num2; num5 < dataTable2.Columns.Count; num5++)
					{
						dataRow2[num5] = (float)dataRow2[num5] - (float)dataRow4[num5];
					}
				}
				continue;
			}
			int nextLoadedAssn = assnCntr.GetNextLoadedAssn(node.guid, -1);
			short utilization = -1;
			while (nextLoadedAssn != -1)
			{
				AssnNode node2 = assnCntr.GetNode(nextLoadedAssn);
				if (includeResPlanUtilization)
				{
					utilization = ExtractResourcePlanUtilization(node2.projGuid);
				}
				DataRow dataRow5 = CreateTimephasedRow(dataTable2, PSUtility.NewSequentialUid(), node2.name, node.name, Microsoft.Office.Project.Server.Library.Resource.TimePhasedRowType.Assignment, node2.projGuid, node2.rscGuid, node2.bookingType, utilization, includeResPlanUtilization);
				PopulateTimephasedDataRow(dataRow5, num2, dataTable, assnCntr, node2, workTranslator, bIsSRA: true);
				for (int num6 = num2; num6 < dataTable2.Columns.Count; num6++)
				{
					dataRow2[num6] = (float)dataRow2[num6] - (float)dataRow5[num6];
				}
				nextLoadedAssn = assnCntr.GetNextLoadedAssn(node.guid, nextLoadedAssn);
			}
		}
	}

	internal static DataRow CreateTimephasedRow(DataTable timephasedTable, Guid itemGuid, string projName, string resName, Microsoft.Office.Project.Server.Library.Resource.TimePhasedRowType rowType, Guid projUID, Guid resUID, short bookingType, short utilization, bool includeUtilization)
	{
		DataRow dataRow = timephasedTable.NewRow();
		dataRow[0] = itemGuid;
		dataRow[1] = projName;
		dataRow[3] = (int)rowType;
		dataRow[2] = resName;
		dataRow[4] = projUID;
		dataRow[5] = resUID;
		dataRow[6] = bookingType;
		if (includeUtilization)
		{
			dataRow[7] = utilization;
		}
		timephasedTable.Rows.Add(dataRow);
		return dataRow;
	}

	internal static void PopulateTimephasedDataRowFromDataSet(DataRow assignmentRow, IGrouping<Guid, ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow> projectLevelAssignments, int timephasedColumnStartIndex, DataTable datesTable)
	{
		int count = datesTable.Rows.Count;
		int i = 0;
		ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow[] array = projectLevelAssignments.ToArray();
		int num = array.Length;
		for (int j = 0; j < count; j++)
		{
			if (num <= 0)
			{
				continue;
			}
			DataRow dataRow = datesTable.Rows[j];
			DateTime dateTime = (DateTime)dataRow["StartDate"];
			DateTime dateTime2 = (DateTime)dataRow["EndDate"];
			int columnIndex = timephasedColumnStartIndex + j;
			assignmentRow[columnIndex] = 0.0;
			for (; i < num; i++)
			{
				ReportingResourceCapacityPlanningDataSet.ResourceAssignmentDataRow resourceAssignmentDataRow = array[i];
				if (!(resourceAssignmentDataRow.TimeByDay < dateTime2) || !(resourceAssignmentDataRow.TimeByDay >= dateTime))
				{
					break;
				}
				float num2 = (float)resourceAssignmentDataRow.AssignmentWork;
				num2 /= 100f;
				float num3 = (float)assignmentRow[columnIndex];
				assignmentRow[columnIndex] = num3 + num2;
			}
		}
	}

	private static void PopulateTimephasedDataRow(DataRow sraRow, int timephasedColumnStartIndex, DataTable datesTable, AssnCntr assnCntr, AssnNode sraNode, ITimephasedWorkUnitTranslator workTranslator, bool bIsSRA)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		DateTime remainderStartDate = assnCntr.GetRemainderStartDate(sraNode);
		assnCntr.EnsureRemainingWorkContour(sraNode, fForLoad: false);
		int count = datesTable.Rows.Count;
		RelTime timeEnd_ = default(RelTime);
		for (int i = 0; i < count; i++)
		{
			DataRow dataRow = datesTable.Rows[i];
			DateTime dateTime = (DateTime)dataRow[0];
			DateTime dateTime2 = (DateTime)dataRow[1];
			int columnIndex = timephasedColumnStartIndex + i;
			if (dateTime2 <= remainderStartDate)
			{
				sraRow[columnIndex] = 0;
				continue;
			}
			RelTime timeStart_ = RelTime.op_Implicit(0);
			if (bIsSRA)
			{
				if (dateTime > remainderStartDate)
				{
					((RelTime)(ref timeStart_))._002Ector(dateTime - SRAHelperClass.BaseSraDate);
				}
				((RelTime)(ref timeEnd_))._002Ector(dateTime2 - SRAHelperClass.BaseSraDate);
			}
			else
			{
				if (dateTime > remainderStartDate)
				{
					timeStart_ = assnCntr.RemainingWorkTimeBetween(sraNode, sraNode.dtStart, dateTime, fRestrict: true);
				}
				timeEnd_ = assnCntr.RemainingWorkTimeBetween(sraNode, sraNode.dtStart, dateTime2, fRestrict: true);
			}
			double valueBetween = sraNode.remainingWorkContour.GetValueBetween(timeStart_, timeEnd_, RelTime.op_Implicit(0));
			TimeSpan timeSpan = dateTime2.Date - dateTime.Date;
			if (dateTime2.TimeOfDay.Ticks > 0)
			{
				timeSpan = timeSpan.Add(TimeSpan.FromDays(1.0));
			}
			sraRow[columnIndex] = workTranslator.Translate(valueBetween, dateTime, dateTime2);
		}
	}

	public bool UpdateResourcePlan(Guid projGuid, ResourcePlanDataSet ds, bool timephasedFTE, int revisionRank, int revisionCounter)
	{
		ULS.SendTraceTag(959805240u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Update Resource Plan. ProjUid={0}", projGuid);
		try
		{
			DataTable dates = ds.Dates;
			ResourcePlanDataSet.PlanResourcesDataTable planResources = ds.PlanResources;
			int timephasedColumnStartIndex = planResources.Columns.Count - dates.Rows.Count;
			SvrDoc svrDoc = new SvrDoc(projGuid, DataAccess, global);
			ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(svrDoc, global);
			resourcePlanAssnCntr.LoadResourcePlanHeader();
			ResourcePlanDataSet.UtilizationRow utilizationRow = (ResourcePlanDataSet.UtilizationRow)ds.Utilization.Rows[0];
			resourcePlanAssnCntr.utilizationType = (ResourcePlanConst.UtilizationType)utilizationRow.RESPLAN_UTILIZATION_TYPE;
			if (resourcePlanAssnCntr.utilizationType == ResourcePlanConst.UtilizationType.s_utilization_from_both)
			{
				resourcePlanAssnCntr.utilizationDate = utilizationRow.RESPLAN_UTILIZATION_DATE;
			}
			DateTime startDate = (resourcePlanAssnCntr.finishDate = WinConst.s_bad_date);
			resourcePlanAssnCntr.startDate = startDate;
			ResourcePlanDataRowToTimephasedWorkTranslatorDispatcher resourcePlanDataRowToTimephasedWorkTranslatorDispatcher = new ResourcePlanDataRowToTimephasedWorkTranslatorDispatcher(m_context, svrDoc, timephasedFTE);
			foreach (ResourcePlanDataSet.PlanResourcesRow item in planResources)
			{
				SRATimephasedData sRATimephasedData = null;
				Guid rscGuid = Guid.Empty;
				Guid assnGuid = Guid.Empty;
				short num = 0;
				if (item.RowState == DataRowState.Added || item.RowState == DataRowState.Modified)
				{
					if (!item.IsASSN_UIDNull())
					{
						assnGuid = item.ASSN_UID;
					}
					else
					{
						if (item.RowState != DataRowState.Added)
						{
							return false;
						}
						assnGuid = PSUtility.NewSequentialUid();
					}
					num = item.ASSN_BOOKING_TYPE;
					rscGuid = item.RES_UID;
					RscNode rscNode = SRADoc.LoadResource(svrDoc, rscGuid);
					if (rscNode == null)
					{
						continue;
					}
					try
					{
						sRATimephasedData = DataRowToTimephasedData(svrDoc.GetRscCntr(), rscNode, dates, item, timephasedColumnStartIndex, resourcePlanDataRowToTimephasedWorkTranslatorDispatcher.GetWorkTranslator(item.RES_UID));
					}
					catch (ApplicationException)
					{
						ULS.ShipAssertTag(959472249u, ULSCat.msoulscat_PS_ProjectOperations, false, "Assignment work value greater than capacity.");
						return false;
					}
					if (!resourcePlanAssnCntr.UpdateResourcePlanAssignment(assnGuid, rscGuid, num, sRATimephasedData, item.RowState))
					{
						return false;
					}
				}
				if (item.RowState == DataRowState.Unchanged)
				{
					resourcePlanAssnCntr.UpdateResourcePlanDates(assnGuid, rscGuid);
				}
			}
			SaveResourcePlan(m_context, ds.PlanAssignmentCustomFields, resourcePlanAssnCntr, revisionRank, revisionCounter);
			return true;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959805241u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Message: Exception Updating Resource Plan. ProjUid={0}", projGuid);
			throw;
		}
	}

	public bool PublishResourcePlan(Guid projGuid, DataStoreEnum store)
	{
		ULS.SendTraceTag(959805281u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Publish Resource Plan. ProjUid={0}", projGuid);
		try
		{
			SvrDoc svrDoc = new SvrDoc(projGuid, DataAccess, global);
			ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(svrDoc, global);
			resourcePlanAssnCntr.LoadResourcePlanHeader();
			Guid[] allResourcesInResourcePlan = svrDoc.dataAccess.GetAllResourcesInResourcePlan(projGuid);
			if (allResourcesInResourcePlan != null)
			{
				for (int i = 0; i < allResourcesInResourcePlan.Length; i++)
				{
					SRADoc.LoadResource(svrDoc, allResourcesInResourcePlan[i]);
					AssnNode assnNode = resourcePlanAssnCntr.FindResourcePlanAssnNode(allResourcesInResourcePlan[i]);
					assnNode.fIsNew = true;
				}
			}
			int revRank = 0;
			int revCount = 0;
			m_storeDal.ResourcePlan.GetLatestRevisionCounter(projGuid, out revRank, out revCount);
			DataStoreEnum store2 = m_store;
			DAL.StoreDal storeDal = m_storeDal;
			m_store = store;
			m_storeDal = new DAL.StoreDal(m_context.Dal, m_store);
			svrDoc.dataAccess = DataAccess;
			IAssnData[] assnToSave = resourcePlanAssnCntr.GetAssnToSave();
			if (!(DataAccess is DalDataAccess))
			{
				throw new InvalidOperationException("This can only be called when the DataAccess is a DalDataAccess");
			}
			AuditLogger.LogAudit(m_context, (SharePointAuditOperation)235, (ProjectEntity)18);
			((DalDataAccess)DataAccess).UpdateResourcePlan(m_context, Guid.Empty, resourcePlanAssnCntr.doc.docGuid, (short)resourcePlanAssnCntr.utilizationType, resourcePlanAssnCntr.utilizationDate, resourcePlanAssnCntr.startDate, resourcePlanAssnCntr.finishDate, assnToSave, null, revCount);
			m_store = store2;
			m_storeDal = storeDal;
			return true;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959805282u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception publishing Resource Plan. ProjUid={0}", projGuid);
			throw;
		}
	}

	public Guid[] ReadResourcesInResourcePlan(Guid projGuid)
	{
		ULS.SendTraceTag(959805283u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Read Resources in Resource Plan. ProjUid={0}", projGuid);
		try
		{
			SvrDoc doc = new SvrDoc(projGuid, DataAccess, global);
			ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(doc, global);
			if (!resourcePlanAssnCntr.LoadResourcePlanHeader())
			{
				return null;
			}
			return DataAccess.GetAllResourcesInResourcePlan(projGuid);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959805284u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception Reading Resources in Resource Plan. ProjUid={0}", projGuid);
			throw;
		}
	}

	public void AddTimephasedDataToResourcePlansDS(Guid projGuid, ResourcePlanDataSet ds, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE)
	{
		ResourcePlanDataSet.PlanResourcesDataTable planResources = ds.PlanResources;
		int count = planResources.Columns.Count;
		DataTable dates = ds.Dates;
		Microsoft.Office.Project.Server.BusinessLayer.Resource.AddTimephasedStructureToResAvailabilityDataTables(dates, planResources, startDate, endDate, timeScale, m_context);
		SvrDoc svrDoc = new SvrDoc(projGuid, DataAccess, global);
		ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(svrDoc, global);
		resourcePlanAssnCntr.LoadResourcePlanHeader();
		ResourcePlanDataSet.UtilizationRow utilizationRow;
		if (ds.Utilization.Rows.Count < 1)
		{
			utilizationRow = ds.Utilization.NewUtilizationRow();
			utilizationRow.PROJ_UID = projGuid;
		}
		else
		{
			utilizationRow = (ResourcePlanDataSet.UtilizationRow)ds.Utilization.Rows[0];
		}
		utilizationRow.RESPLAN_UTILIZATION_TYPE = (int)resourcePlanAssnCntr.utilizationType;
		if (resourcePlanAssnCntr.utilizationType == ResourcePlanConst.UtilizationType.s_utilization_from_both)
		{
			utilizationRow.RESPLAN_UTILIZATION_DATE = resourcePlanAssnCntr.utilizationDate;
		}
		if (!CommonFunc.IsBadDate(resourcePlanAssnCntr.startDate) && ds.Utilization.Columns.Contains("RESPLAN_START_DATE"))
		{
			utilizationRow.RESPLAN_START_DATE = resourcePlanAssnCntr.startDate;
		}
		if (!CommonFunc.IsBadDate(resourcePlanAssnCntr.finishDate) && ds.Utilization.Columns.Contains("RESPLAN_FINISH_DATE"))
		{
			utilizationRow.RESPLAN_FINISH_DATE = resourcePlanAssnCntr.finishDate;
		}
		if (ds.Utilization.Rows.Count < 1)
		{
			ds.Utilization.Rows.Add(utilizationRow);
		}
		ResourcePlanTimephasedToDataRowWorkTranslatorDispatcher resourcePlanTimephasedToDataRowWorkTranslatorDispatcher = new ResourcePlanTimephasedToDataRowWorkTranslatorDispatcher(m_context, svrDoc, timephasedFTE);
		foreach (ResourcePlanDataSet.PlanResourcesRow item in planResources)
		{
			RscNode rscNode = SRADoc.LoadResource(svrDoc, item.RES_UID);
			if (rscNode != null)
			{
				AssnNode assnNode = resourcePlanAssnCntr.FindResourcePlanAssnNode(item.RES_UID);
				if (assnNode != null)
				{
					item.ASSN_UID = assnNode.guid;
					PopulateTimephasedDataRow(item, count, dates, resourcePlanAssnCntr, assnNode, resourcePlanTimephasedToDataRowWorkTranslatorDispatcher.GetWorkTranslator(item.RES_UID), bIsSRA: false);
				}
			}
		}
	}

	private static SRATimephasedData DataRowToTimephasedData(RscCntr rscCntr, RscNode rscNode, DataTable datesTable, DataRow resourcePlanRow, int timephasedColumnStartIndex, ITimephasedWorkUnitTranslator workTranslator)
	{
		int count = datesTable.Rows.Count;
		if (resourcePlanRow.ItemArray.Length - timephasedColumnStartIndex != count)
		{
			ULS.ShipAssertTag(926316901u, ULSCat.msoulscat_PS_ProjectOperations, false, "invalid dataset");
			return null;
		}
		TimephasedValue[] array = new TimephasedValue[count];
		int num = timephasedColumnStartIndex;
		for (int i = 0; i < count; i++)
		{
			DataRow dataRow = datesTable.Rows[i];
			DateTime dateTime = (DateTime)dataRow[0];
			DateTime dateTime2 = (DateTime)dataRow[1];
			array[i].dtStart = dateTime;
			array[i].dtFinish = dateTime2;
			float num2 = 0f;
			if (!resourcePlanRow.IsNull(num))
			{
				num2 = (float)resourcePlanRow[num];
			}
			num++;
			TimeSpan timeSpan = dateTime2.Date - dateTime.Date;
			if (dateTime2.TimeOfDay.Ticks > 0)
			{
				timeSpan = timeSpan.Add(TimeSpan.FromDays(1.0));
			}
			array[i].value = workTranslator.Translate(num2, dateTime, dateTime2);
		}
		return new SRATimephasedData(array);
	}

	internal void SaveResourcePlan(IPlatformContext context, DataTable customFieldsTable, ResourcePlanAssnCntr resPlanAssnCntr, int revisionRank, int revisionCounter)
	{
		ResourcePlanDal resourcePlan = m_storeDal.ResourcePlan;
		Guid guid = Guid.Empty;
		if (resPlanAssnCntr != null && resPlanAssnCntr.doc != null)
		{
			guid = resPlanAssnCntr.doc.docGuid;
		}
		ULS.SendTraceTag(959805285u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Save Resource Plan. ProjUid={0}", guid);
		BeginTransaction();
		try
		{
			IAssnData[] assnToSave = resPlanAssnCntr.GetAssnToSave();
			if (!(DataAccess is DalDataAccess))
			{
				throw new InvalidOperationException("This can only be called when the DataAccess is a DalDataAccess");
			}
			((DalDataAccess)DataAccess).UpdateResourcePlan(m_context, Guid.Empty, resPlanAssnCntr.doc.docGuid, (short)resPlanAssnCntr.utilizationType, resPlanAssnCntr.utilizationDate, resPlanAssnCntr.startDate, resPlanAssnCntr.finishDate, assnToSave, customFieldsTable, revisionCounter);
		}
		catch (Exception)
		{
			RollbackTransaction();
			ULS.SendTraceTag(959805286u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception Saving Resource Plan. ProjUid={0}", guid);
			throw;
		}
		CommitTransaction();
		resourcePlan.SetCurrentResourcePlanRevisionCounter(resPlanAssnCntr.doc.docGuid, revisionRank, revisionCounter);
	}
}
