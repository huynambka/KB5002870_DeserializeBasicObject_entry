using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

[Serializable]
internal class ServerLevelSRACntr : SRACntr
{
	internal ServerLevelSRACntr(SvrDoc doc, SvrDoc global)
		: base(doc, global)
	{
	}

	public bool AddAssnToSRA(AssnNode sraNodeDst, AssnNode assnNodeSrc)
	{
		sraNodeDst.remainingWorkContour = SRAHelperClass.AddElapsedContours(assnNodeSrc.remainingWorkContour, sraNodeDst.remainingWorkContour);
		sraNodeDst.actualWorkContourForSRA = SRAHelperClass.AddElapsedContours(assnNodeSrc.actualWorkContourForSRA, sraNodeDst.actualWorkContourForSRA);
		sraNodeDst.actualOvtWorkContourForSRA = SRAHelperClass.AddElapsedContours(assnNodeSrc.actualOvtWorkContourForSRA, sraNodeDst.actualOvtWorkContourForSRA);
		sraNodeDst.wrkRemaining += assnNodeSrc.wrkRemaining + assnNodeSrc.wrkActual;
		sraNodeDst.wrkTotal = sraNodeDst.wrkRemaining;
		if (sraNodeDst.actualWorkContourForSRA != null)
		{
			sraNodeDst.wrkActualForSRA = sraNodeDst.actualWorkContourForSRA.TotalValue;
		}
		if (sraNodeDst.actualOvtWorkContourForSRA != null)
		{
			sraNodeDst.wrkActualOvtForSRA = sraNodeDst.actualOvtWorkContourForSRA.TotalValue;
		}
		DateTime dateTime = (assnNodeSrc.HasStarted() ? assnNodeSrc.dtActualStart : assnNodeSrc.dtStart);
		if (CommonFunc.IsBadDate(sraNodeDst.dtStart) || sraNodeDst.dtStart > dateTime)
		{
			sraNodeDst.dtStart = dateTime;
		}
		if (CommonFunc.IsBadDate(sraNodeDst.dtFinish) || sraNodeDst.dtFinish < assnNodeSrc.dtFinish)
		{
			sraNodeDst.dtFinish = assnNodeSrc.dtFinish;
		}
		if (sraNodeDst.wrkTotal > 99999999999999.0 || (sraNodeDst.remainingWorkContour != null && sraNodeDst.remainingWorkContour.GetMaxUnitsLoad() > 600000000000.0))
		{
			ULS.SendTraceTag(959472229u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Message: Summary Resource Assignment hours exceeded the max limit. Resource {0}, Project {1}", sraNodeDst.rscGuid, sraNodeDst.projGuid);
			SetNodeDirty(sraNodeDst, fDirty: false);
			return false;
		}
		SetNodeDirty(sraNodeDst, fDirty: true);
		return true;
	}

	public override IAssnData LoadAssnData(ISvrDataAccess dataAccess, Guid docGuid, Guid assnGuid)
	{
		ULS.SendTraceTag(959472230u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Summary Resource Assignment Load. Uid={0}", assnGuid);
		try
		{
			IAssnData dataForSummaryResourceAssignment = dataAccess.GetDataForSummaryResourceAssignment(docGuid, assnGuid);
			dataForSummaryResourceAssignment.revisionCounter++;
			return dataForSummaryResourceAssignment;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959472232u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Server Level Summary Resource Assignment. projUid={0}, assnUid={1}", docGuid, assnGuid);
			throw;
		}
	}

	protected override CalendarFunctionality GetCalendarFunctionality(AssnNode assnNode, List<Guid> usedCalendars, bool fIgnoreFreeform)
	{
		return (CalendarFunctionality)(object)base.doc.GetCalCntr().ElapsedCalendarNode.calInfo;
	}

	protected override RelTime GetOffsetFromContourStartToAssnStart(AssnNode assnNode)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return new RelTime(assnNode.dtStart - SRAHelperClass.BaseSraDate);
	}

	public bool ComputeServerLevelSRA(SvrDoc[] docs, RscNode rscNode, AssnNode sraNode)
	{
		ClearSRANode(sraNode);
		if (docs == null || docs.Length == 0)
		{
			return false;
		}
		try
		{
			List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>();
			List<AbsoluteContourSegmentInfo> list2 = new List<AbsoluteContourSegmentInfo>();
			List<AbsoluteContourSegmentInfo> list3 = new List<AbsoluteContourSegmentInfo>();
			for (int i = 0; i < docs.Length; i++)
			{
				AssnCntr sRACntr = docs[i].GetSRACntr();
				for (int nextLoadedAssn = sRACntr.GetNextLoadedAssn(rscNode.guid, -1); nextLoadedAssn != -1; nextLoadedAssn = sRACntr.GetNextLoadedAssn(rscNode.guid, nextLoadedAssn))
				{
					AssnNode node = sRACntr.GetNode(nextLoadedAssn);
					list.AddRange(SRAHelperClass.ConvertElapsedContourToSegmentList(node.actualOvtWorkContourForSRA));
					list2.AddRange(SRAHelperClass.ConvertElapsedContourToSegmentList(node.actualWorkContourForSRA));
					list3.AddRange(SRAHelperClass.ConvertElapsedContourToSegmentList(node.remainingWorkContour));
				}
			}
			SRAHelperClass.ConstructSRAContour(out var contour, out var simpliedSegmentList, list);
			sraNode.actualOvtWorkContourForSRA = contour;
			SRAHelperClass.ConstructSRAContour(out contour, out simpliedSegmentList, list2);
			sraNode.actualWorkContourForSRA = contour;
			SRAHelperClass.ConstructSRAContour(out contour, out simpliedSegmentList, list3);
			sraNode.remainingWorkContour = contour;
			SetSRADateAndWorkFromContours(sraNode);
		}
		catch
		{
			ULS.SendTraceTag(103969u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception when recreating the Server Level Summary Resource Assignment. resUid", rscNode.guid);
			throw;
		}
		return true;
	}
}
