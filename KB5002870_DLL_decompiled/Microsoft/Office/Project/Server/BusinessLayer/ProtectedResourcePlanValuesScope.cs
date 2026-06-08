using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProtectedResourcePlanValuesScope : IDisposable
{
	private IPlatformContext _context;

	private Guid _resourceUid;

	private SvrDataEditSRA _svrDataEdit;

	private ResourcePlanDal _resourcePlanDal;

	private Dictionary<Guid, List<AbsoluteContourSegmentInfo>> _projectUidToResourcePlanAbsoluteContour;

	private bool _disposed;

	public ProtectedResourcePlanValuesScope(IPlatformContext context, Guid resourceUid, DateTime startDate, DateTime endDate)
	{
		_context = context;
		_resourceUid = resourceUid;
		_svrDataEdit = new SvrDataEditSRA(context, DataStoreEnum.WorkingStore);
		_resourcePlanDal = new ResourcePlanDal(context.Dal, DataStoreEnum.WorkingStore);
		_projectUidToResourcePlanAbsoluteContour = LoadResourcePlanAbsoluteContours(startDate, endDate);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed && disposing)
		{
			SaveResourcePlanValues();
			_disposed = true;
		}
	}

	private Dictionary<Guid, List<AbsoluteContourSegmentInfo>> LoadResourcePlanAbsoluteContours(DateTime startDate, DateTime endDate)
	{
		Dictionary<Guid, List<AbsoluteContourSegmentInfo>> dictionary = new Dictionary<Guid, List<AbsoluteContourSegmentInfo>>();
		_context.Error.SendTraceTag(22103060u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Loading resource plan absolute contours for resource. Resource={0}; StartDate={1}; EndDate={2}.", _resourceUid, startDate.ToShortDateString(), endDate.ToShortDateString());
		foreach (Guid item in ReadResourcePlanProjectIds(startDate, endDate))
		{
			dictionary[item] = LoadResourcePlanAbsoluteContour(item);
		}
		return dictionary;
	}

	private IEnumerable<Guid> ReadResourcePlanProjectIds(DateTime startDate, DateTime endDate)
	{
		DataSet projectIdsDataSet = _resourcePlanDal.ReadResourcePlanProjectIdsByResource(_resourceUid, startDate, endDate);
		if (projectIdsDataSet == null || projectIdsDataSet.Tables.Count <= 0)
		{
			yield break;
		}
		DataTable projectIdsTable = projectIdsDataSet.Tables[0];
		if (projectIdsTable == null)
		{
			yield break;
		}
		foreach (DataRow row in projectIdsTable.Rows)
		{
			yield return (Guid)row[0];
		}
	}

	private List<AbsoluteContourSegmentInfo> LoadResourcePlanAbsoluteContour(Guid projectUid)
	{
		_context.Error.SendTraceTag(22103061u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Loading resource plan relative contour for resource. Resource={0}; Project={1}.", _resourceUid, projectUid);
		SvrDoc doc = new SvrDoc(projectUid, _svrDataEdit.DataAccess, _svrDataEdit.global);
		ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(doc, _svrDataEdit.global);
		AssnNode assnNode = resourcePlanAssnCntr.FindResourcePlanAssnNode(_resourceUid);
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CalendarShiftReader calendarShiftReader = GetCalendarShiftReader(resourcePlanAssnCntr, assnNode);
		_context.Error.SendTraceTag(22103062u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Converting relative contour to absolute contour. Resource={0}; Project={1}; Assignment={2}.", _resourceUid, projectUid, assnNode.guid);
		return AssignmentCalendarUpdateHelper.ConvertWorkContourToElapsed(remainingWorkContour, assnNode.dtStart, calendarShiftReader);
	}

	private void SaveResourcePlanValues()
	{
		_context.Error.SendTraceTag(22103063u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "Updating {0} resource plan contours for resource. Resource={1}", _projectUidToResourcePlanAbsoluteContour.Count, _resourceUid);
		foreach (KeyValuePair<Guid, List<AbsoluteContourSegmentInfo>> item in _projectUidToResourcePlanAbsoluteContour)
		{
			try
			{
				SaveResourcePlanContour(item.Key, item.Value);
			}
			catch (Exception exception)
			{
				_context.Error.SendExceptionTag(22103064u, ULSCat.msoulscat_PS_ProjectResource, exception, "UpdateNonWorkingTime: Error occurred while updating affected resource plan contour. Resource={0}; Project={1}.", _resourceUid, item.Key);
			}
		}
	}

	private void SaveResourcePlanContour(Guid projectUid, List<AbsoluteContourSegmentInfo> absoluteContour)
	{
		SvrDoc doc = new SvrDoc(projectUid, _svrDataEdit.DataAccess, _svrDataEdit.global);
		ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(doc, _svrDataEdit.global);
		resourcePlanAssnCntr.LoadResourcePlanHeader();
		AssnNode resPlanAssnNode = resourcePlanAssnCntr.LoadResourcePlanAssnNodeByRscGuid(_resourceUid);
		SetResourcePlanContour(resourcePlanAssnCntr, resPlanAssnNode, absoluteContour);
		_context.Error.SendTraceTag(22103065u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Saving updated resource plan. Resource={0}; Project={1}.", _resourceUid, projectUid);
		int revCount = -1;
		int revRank = -1;
		_resourcePlanDal.GetLatestRevisionCounter(projectUid, out revRank, out revCount);
		_svrDataEdit.SaveResourcePlan(_context, new ResourcePlanDataSet.PlanAssignmentCustomFieldsDataTable(), resourcePlanAssnCntr, revRank, revCount);
	}

	private void SetResourcePlanContour(ResourcePlanAssnCntr resPlanAssnCntr, AssnNode resPlanAssnNode, List<AbsoluteContourSegmentInfo> absoluteContour)
	{
		_context.Error.SendTraceTag(22103066u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Verbose, "Building resource plan relative contour from absolute contour. Resource={0}; Project={1}; Assignment={2}.", resPlanAssnNode.rscGuid, resPlanAssnNode.projGuid, resPlanAssnNode.guid);
		resPlanAssnNode.remainingExceptions = new ContourExceptions();
		CalendarShiftReader calendarShiftReader = GetCalendarShiftReader(resPlanAssnCntr, resPlanAssnNode);
		resPlanAssnNode.remainingWorkContour = AssignmentCalendarUpdateHelper.ConvertElapsedContourToActual(calendarShiftReader, resPlanAssnNode.remainingExceptions, absoluteContour, resPlanAssnNode.dtStart, resPlanAssnNode.dtStop);
		resPlanAssnNode.fNodeDirty = true;
	}

	private static CalendarShiftReader GetCalendarShiftReader(ResourcePlanAssnCntr resPlanAssnCntr, AssnNode resPlanAssnNode)
	{
		CalendarFunctionality calendarFunctionality = resPlanAssnCntr.GetCalendarFunctionality(resPlanAssnNode);
		return new CalendarShiftReader(calendarFunctionality, resPlanAssnNode.remainingExceptions);
	}
}
