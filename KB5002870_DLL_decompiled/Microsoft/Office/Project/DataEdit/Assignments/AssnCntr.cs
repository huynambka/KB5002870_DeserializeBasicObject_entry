using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Assignments;

[Serializable]
internal class AssnCntr : ProjCntr
{
	private class AssignmentsPartition
	{
		private class AssignmentsDateRange
		{
			public DateTime dtStart;

			public DateTime dtFinish;

			public int byteOffset;

			public AssignmentsDateRange(DateTime dtStart, DateTime dtFinish, int byteOffset)
			{
				this.dtStart = dtStart;
				this.dtFinish = dtFinish;
				this.byteOffset = byteOffset;
			}
		}

		private AssnCntr assnCntr;

		private AssnNode[] taskAssns;

		private ArrayList assignmentsDateRanges = new ArrayList();

		private byte[] assignmentsUsedInEachRange;

		private bool includeSplits;

		private bool skipMaterialResource;

		private bool endAtStopDate;

		public DateTime StartBoundary
		{
			get
			{
				if (assignmentsDateRanges.Count != 0)
				{
					return ((AssignmentsDateRange)assignmentsDateRanges[0]).dtStart;
				}
				return WinConst.s_min_date;
			}
		}

		public DateTime FinishBoundary
		{
			get
			{
				if (assignmentsDateRanges.Count != 0)
				{
					return ((AssignmentsDateRange)assignmentsDateRanges[assignmentsDateRanges.Count - 1]).dtFinish;
				}
				return WinConst.s_max_date;
			}
		}

		public bool IncludeSplits
		{
			get
			{
				return includeSplits;
			}
			set
			{
				includeSplits = value;
			}
		}

		public bool SkipMaterialResource
		{
			get
			{
				return skipMaterialResource;
			}
			set
			{
				skipMaterialResource = value;
			}
		}

		public bool EndAtStopDate
		{
			get
			{
				return endAtStopDate;
			}
			set
			{
				endAtStopDate = value;
			}
		}

		public bool Completed => true;

		public AssignmentsPartition(AssnCntr assnCntr, AssnNode[] taskAssns)
		{
			this.assnCntr = assnCntr;
			this.taskAssns = taskAssns;
			Clear();
		}

		public void Clear()
		{
			assignmentsDateRanges.Clear();
			assignmentsUsedInEachRange = new byte[0];
		}

		public void AddContours(DateTime dtStartBoundary, DateTime dtFinishBoundary, out DateTime dtMinStart, out DateTime dtMaxFinish)
		{
			dtMinStart = WinConst.s_max_date;
			dtMaxFinish = WinConst.s_min_date;
			Clear();
			for (int i = 0; i < taskAssns.Length; i++)
			{
				AssnNode assnNode = taskAssns[i];
				if (!SkipMaterialResource || !IsMaterialOrCostResource(assnNode))
				{
					if (assnNode.dtFinish > dtMaxFinish)
					{
						dtMaxFinish = assnNode.dtFinish;
					}
					if (assnNode.dtStart < dtMinStart)
					{
						dtMinStart = assnNode.dtStart;
					}
					if (assnNode.wrkActual != 0.0 && dtFinishBoundary > assnNode.dtActualStart && (CommonFunc.IsBadDate(assnNode.dtActualFinish) || dtStartBoundary < assnNode.dtActualFinish))
					{
						CturWork actualWorkContour = assnNode.actualWorkContour;
						DateTime actualContourStartDate = GetActualContourStartDate(assnNode);
						AddContourSegments(i, dtStartBoundary, dtFinishBoundary, actualContourStartDate, actualWorkContour, assnNode.actualOvtWorkContour, isStopDateApplicable: true);
					}
					if (assnNode.wrkRemaining > 0.0)
					{
						CturWork remainingWorkContour = assnNode.remainingWorkContour;
						DateTime remainderStartDate = assnCntr.GetRemainderStartDate(assnNode);
						AddContourSegments(i, dtStartBoundary, dtFinishBoundary, remainderStartDate, remainingWorkContour, null, isStopDateApplicable: false);
					}
				}
			}
		}

		private void GetCountourDates(AssnNode assnNode, DateTime dtContourStart, RelTime durRStart, RelTime durRFinish, DateTime dtStop, DateTime dtStartBoundary, DateTime dtFinishBoundary, out DateTime dtRStart, out DateTime dtRFinish)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			dtRStart = assnCntr.GetDateEnd(assnNode, dtContourStart, durRStart);
			dtRFinish = assnCntr.GetDateEnd(assnNode, dtRStart, durRFinish - durRStart);
			if (dtRStart > dtStop)
			{
				dtRStart = dtStop;
			}
			if (dtRFinish > dtStop)
			{
				dtRFinish = dtStop;
			}
			dtRStart = ((dtRStart < dtStartBoundary) ? dtStartBoundary : dtRStart);
			dtRFinish = ((dtRFinish < dtFinishBoundary) ? dtRFinish : dtFinishBoundary);
		}

		private void AddContourSegments(int indexAssignment, DateTime dtStartBoundary, DateTime dtFinishBoundary, DateTime dtContourStart, CturWork workContour, CturWork ovtWorkContour, bool isStopDateApplicable)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			if (workContour == null || dtStartBoundary >= dtFinishBoundary)
			{
				return;
			}
			DateTime dtContourStart2 = dtContourStart;
			RelTime val = RelTime.Zero;
			bool flag = true;
			AssnNode assnNode = taskAssns[indexAssignment];
			DateTime dtStop = ((isStopDateApplicable && EndAtStopDate) ? assnNode.dtStop : WinConst.s_max_date);
			for (int i = 0; flag && i < ((Int64Contour)workContour).SegmentCount; i++)
			{
				Int64ContourSegment val2 = ((Int64Contour)workContour).Segment(i);
				RelTime val3 = val2.SegStart;
				RelTime val4 = val2.SegEnd;
				DateTime dtRStart;
				DateTime dtRFinish;
				if (val2.Value == 0)
				{
					bool flag2 = ovtWorkContour != null && ovtWorkContour.GetValueBetween(val3, val4, RelTime.op_Implicit(0)) > 0.0;
					if (flag2 && !IncludeSplits)
					{
						GetCountourDates(assnNode, dtContourStart2, val3 - val, val4 - val, dtStop, dtStartBoundary, dtFinishBoundary, out dtRStart, out dtRFinish);
						dtContourStart2 = dtRFinish;
						val = val4;
						AddContourSegments(indexAssignment, dtRStart, dtRFinish, dtContourStart, ovtWorkContour, null, isStopDateApplicable);
						continue;
					}
					if (!flag2)
					{
						continue;
					}
				}
				if (IncludeSplits)
				{
					flag = false;
					val3 = RelTime.Zero;
					val4 = workContour.TotalDuration;
				}
				GetCountourDates(assnNode, dtContourStart2, val3 - val, val4 - val, dtStop, dtStartBoundary, dtFinishBoundary, out dtRStart, out dtRFinish);
				dtContourStart2 = dtRFinish;
				val = val4;
				if (dtRFinish >= dtFinishBoundary)
				{
					flag = false;
				}
				if (!(dtRStart >= dtRFinish))
				{
					AddAssignmentDates(indexAssignment, dtRStart, dtRFinish);
				}
			}
		}

		private void AddAssignmentDates(int indexAssignment, DateTime dtStart, DateTime dtFinish)
		{
			ULS.ShipAssertTag(926316081u, ULSCat.msoulscat_PS_ProjectOperations, !CommonFunc.IsBadDate(dtStart) && !CommonFunc.IsBadDate(dtFinish));
			if (dtStart == dtFinish)
			{
				return;
			}
			if (assignmentsDateRanges.Count > 0 && dtStart > ((AssignmentsDateRange)assignmentsDateRanges[assignmentsDateRanges.Count - 1]).dtFinish)
			{
				InsertDates(assignmentsDateRanges.Count, dtStart, dtFinish, indexAssignment);
				return;
			}
			int i;
			for (i = 0; i < assignmentsDateRanges.Count; i++)
			{
				DateTime dtFinish2 = ((AssignmentsDateRange)assignmentsDateRanges[i]).dtFinish;
				if (dtStart < dtFinish2)
				{
					break;
				}
			}
			DateTime dateTime = dtStart;
			bool flag = false;
			while (!flag && i < assignmentsDateRanges.Count)
			{
				AssignmentsDateRange assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[i];
				DateTime dtStart2 = assignmentsDateRange.dtStart;
				DateTime dtFinish3 = assignmentsDateRange.dtFinish;
				if (dateTime < dtStart2)
				{
					DateTime dateTime2 = dtStart2;
					if (dtFinish <= dateTime2)
					{
						dateTime2 = dtFinish;
						flag = true;
						ULS.ShipAssertTag(926316082u, ULSCat.msoulscat_PS_ProjectOperations, dtFinish >= dateTime);
					}
					InsertDates(i, dateTime, dateTime2, indexAssignment);
					i++;
					if (flag || i >= assignmentsDateRanges.Count)
					{
						break;
					}
				}
				else if (dateTime > dtStart2)
				{
					assignmentsDateRange.dtFinish = dateTime;
					i++;
					InsertDates(i, dateTime, dtFinish3, indexAssignment);
					CopyAssignments(i - 1, i);
				}
				if (dtFinish < dtFinish3)
				{
					assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[i];
					assignmentsDateRange.dtFinish = dtFinish;
					InsertDates(i + 1, dtFinish, dtFinish3, 0);
					CopyAssignments(i, i + 1);
					flag = true;
				}
				else if (dtFinish == dtFinish3)
				{
					flag = true;
				}
				SetAssignment(i, indexAssignment);
				dateTime = dtFinish3;
				i++;
			}
			if (!flag)
			{
				int num = assignmentsDateRanges.Count - 1;
				DateTime dateTime3 = ((num == -1) ? dtStart : ((AssignmentsDateRange)assignmentsDateRanges[num]).dtFinish);
				ULS.ShipAssertTag(926316083u, ULSCat.msoulscat_PS_ProjectOperations, i >= assignmentsDateRanges.Count);
				ULS.ShipAssertTag(926316084u, ULSCat.msoulscat_PS_ProjectOperations, dtFinish > dateTime3);
				InsertDates(num + 1, dateTime3, dtFinish, indexAssignment);
			}
		}

		private void InsertDates(int indexRange, DateTime dtStart, DateTime dtFinish, int indexAssignment)
		{
			AssignmentsDateRange value = new AssignmentsDateRange(dtStart, dtFinish, assignmentsUsedInEachRange.Length);
			Array.Resize(ref assignmentsUsedInEachRange, assignmentsUsedInEachRange.Length + (taskAssns.Length + 7) / 8);
			assignmentsDateRanges.Insert(indexRange, value);
			SetAssignment(indexRange, indexAssignment);
		}

		private void SetAssignment(int indexRange, int indexAssignment)
		{
			AssignmentsDateRange assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[indexRange];
			assignmentsUsedInEachRange[assignmentsDateRange.byteOffset + indexAssignment / 8] |= (byte)(1 << indexAssignment % 8);
		}

		private void CopyAssignments(int indexRangeFrom, int indexRangeTo)
		{
			AssignmentsDateRange assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[indexRangeFrom];
			AssignmentsDateRange assignmentsDateRange2 = (AssignmentsDateRange)assignmentsDateRanges[indexRangeTo];
			Array.Copy(assignmentsUsedInEachRange, assignmentsDateRange.byteOffset, assignmentsUsedInEachRange, assignmentsDateRange2.byteOffset, (taskAssns.Length + 7) / 8);
		}

		public RelTime GetWorkSpan(TaskNode taskNode, DateTime dtFinish)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			RelTime val = RelTime.Zero;
			for (int i = 0; i < assignmentsDateRanges.Count; i++)
			{
				AssignmentsDateRange assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[i];
				DateTime dateTime = ((!CommonFunc.IsBadDate(dtFinish) && assignmentsDateRange.dtFinish > dtFinish) ? dtFinish : assignmentsDateRange.dtFinish);
				if (assignmentsDateRange.dtStart >= dateTime)
				{
					break;
				}
				val += assnCntr.GetWorkSpanFromAssns(taskNode, taskAssns, assignmentsDateRange.dtStart, dateTime, SkipMaterialResource, fUseWorkResourceAE: true);
			}
			return val;
		}

		public RelTime GetEndDate(TaskNode taskNode, RelTime durNeeded, out DateTime dtFinish)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			bool ranOutOfTime;
			return GetEndDate(taskNode, durNeeded, out dtFinish, out ranOutOfTime);
		}

		public RelTime GetEndDate(TaskNode taskNode, RelTime durNeeded, out DateTime dtFinish, out bool ranOutOfTime)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			ranOutOfTime = false;
			ULS.ShipAssertTag(926316085u, ULSCat.msoulscat_PS_ProjectOperations, !((RelTime)(ref durNeeded)).IsNegative);
			if (!((RelTime)(ref durNeeded)).IsPositive)
			{
				dtFinish = TaskCntr.GetStart(taskNode);
				return RelTime.Zero;
			}
			RelTime val = RelTime.Zero;
			RelTime val2 = RelTime.Zero;
			for (int i = 0; i < assignmentsDateRanges.Count; i++)
			{
				AssignmentsDateRange assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[i];
				val += assnCntr.GetWorkSpanFromAssns(taskNode, taskAssns, assignmentsDateRange.dtStart, assignmentsDateRange.dtFinish, SkipMaterialResource, fUseWorkResourceAE: true, assignmentsUsedInEachRange, assignmentsDateRange.byteOffset);
				if (val >= durNeeded)
				{
					ULS.ShipAssertTag(926316086u, ULSCat.msoulscat_PS_ProjectOperations, durNeeded >= val2);
					dtFinish = assnCntr.GetEndDateFromAssns(taskNode, assignmentsDateRange.dtStart, durNeeded - val2, taskAssns, SkipMaterialResource, out ranOutOfTime, assignmentsUsedInEachRange, assignmentsDateRange.byteOffset);
					ULS.ShipAssertTag(926316087u, ULSCat.msoulscat_PS_ProjectOperations, dtFinish.Date <= assignmentsDateRange.dtFinish.Date);
					return durNeeded;
				}
				val2 = val;
			}
			dtFinish = WinConst.s_bad_date;
			return val;
		}

		public RelTime GetStartDate(TaskNode taskNode, RelTime durNeeded, out DateTime dtStart)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			ULS.ShipAssertTag(926316088u, ULSCat.msoulscat_PS_ProjectOperations, !((RelTime)(ref durNeeded)).IsNegative);
			if (!((RelTime)(ref durNeeded)).IsPositive)
			{
				dtStart = TaskCntr.GetFinish(taskNode);
				return RelTime.Zero;
			}
			RelTime val = RelTime.Zero;
			RelTime val2 = RelTime.Zero;
			for (int num = assignmentsDateRanges.Count - 1; num >= 0; num--)
			{
				AssignmentsDateRange assignmentsDateRange = (AssignmentsDateRange)assignmentsDateRanges[num];
				val += assnCntr.GetWorkSpanFromAssns(taskNode, taskAssns, assignmentsDateRange.dtStart, assignmentsDateRange.dtFinish, SkipMaterialResource, fUseWorkResourceAE: true, assignmentsUsedInEachRange, assignmentsDateRange.byteOffset);
				if (val >= durNeeded)
				{
					ULS.ShipAssertTag(926316089u, ULSCat.msoulscat_PS_ProjectOperations, durNeeded >= val2);
					dtStart = assnCntr.GetStartDateFromAssns(taskNode, assignmentsDateRange.dtFinish, durNeeded - val2, taskAssns, SkipMaterialResource, assignmentsUsedInEachRange, assignmentsDateRange.byteOffset);
					ULS.ShipAssertTag(926316129u, ULSCat.msoulscat_PS_ProjectOperations, dtStart >= assignmentsDateRange.dtStart);
					return durNeeded;
				}
				val2 = val;
			}
			dtStart = WinConst.s_bad_date;
			return val;
		}
	}

	private bool m_internalIgnoreResourceCalendar;

	private bool m_loadingAssignment;

	public static uint[] ProtectedActualsProperties = new uint[6] { 251658271u, 251658267u, 251658256u, 251658250u, 251658251u, 251658266u };

	internal bool UseWorkTimeBetweenCache;

	private Guid WorkTimeBetweenCacheAssignmentId = Guid.Empty;

	internal Dictionary<WorkTimeBetweenCacheKey, RelTime> WorkTimeBetweenCache = new Dictionary<WorkTimeBetweenCacheKey, RelTime>(100);

	public bool AnyInternalIgnoreResourceCalendar => m_internalIgnoreResourceCalendar;

	public bool loadingAssignment
	{
		get
		{
			return m_loadingAssignment;
		}
		set
		{
			m_loadingAssignment = value;
		}
	}

	public AssnCntr(SvrDoc doc, SvrDoc global)
		: base(doc, global, AssnConst.s_rg_assnprops, 77, 251658240u)
	{
	}

	public void AdjustAnyInternalIgnoreResourceCalendar(bool ignoreResourceCalendar)
	{
		if (ignoreResourceCalendar)
		{
			m_internalIgnoreResourceCalendar = true;
		}
	}

	public virtual IAssnData LoadAssnData(ISvrDataAccess dataAccess, Guid docGuid, Guid assnGuid)
	{
		IAssnData assnData = null;
		ULS.SendTraceTag(946105699u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Assignment Load. Uid={0}", assnGuid);
		try
		{
			assnData = dataAccess.GetDataForAssignment(docGuid, assnGuid);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(946105700u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Assignment. Uid={0}", assnGuid);
			throw;
		}
		if (assnData == null)
		{
			ULS.SendTraceTag(946105701u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Failed to load the Assignment. Uid={0}", assnGuid);
		}
		else if (assnData.wrkActual < 0.0 || assnData.wrkActualForSRA < 0.0 || assnData.wrkActualOvt < 0.0 || assnData.wrkActualOvtForSRA < 0.0 || assnData.wrkRemaining < 0.0 || assnData.wrkTotal < 0.0)
		{
			ULS.SendTraceTag(19214414u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Node Consistency: Negative scalar values observed. [WrkActual={0}][WrkActualForSra={1}][WrkActualOvt={2}][WrkActualOvtForSra={3}][WrkRemaining={4}][WrkTotal={5}][AssignmentGuid={6}][ResourceGuid={7}][ProjectGuid={8}][Start={9}][Stop={10}][Finish={11}]", assnData.wrkActual, assnData.wrkActualForSRA, assnData.wrkActualOvt, assnData.wrkActualOvtForSRA, assnData.wrkRemaining, assnData.wrkTotal, assnData.assnGuid, assnData.rscGuid, assnData.projGuid, assnData.dtStart, assnData.dtStop, assnData.dtFinish);
		}
		return assnData;
	}

	public void EnsureBaselines(AssnNode node)
	{
		if (node.fIsBaselinesLoaded)
		{
			return;
		}
		node.fIsBaselinesLoaded = true;
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(946105702u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "doc.dataAccess is null");
			return;
		}
		ULS.SendTraceTag(946105703u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Assignment Baseline Load. Assignment Uid={0}", node.guid);
		IAssnData assnData = null;
		try
		{
			assnData = dataAccess.GetBaselinesForAssignment(base.doc.docGuid, node.guid);
			if (assnData == null)
			{
				ULS.SendTraceTag(946105704u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: GetBaseLinesForAssignment return null");
				return;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946105705u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Message: GetBaseLinesForAssignment threw an error ({0})", ex);
			throw;
		}
		node.SetAssnBaselines(assnData);
	}

	public AssnNode LoadNode(Guid guid)
	{
		ULS.ShipAssertTag(926315888u, ULSCat.msoulscat_PS_ProjectOperations, GetIndex(guid) == -1, "LoadNode called for existing node");
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(946105706u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: dataAccess is null");
			return null;
		}
		IAssnData assnData = LoadAssnData(dataAccess, base.doc.docGuid, guid);
		if (assnData == null)
		{
			ULS.SendTraceTag(946105707u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: data is null");
			return null;
		}
		AssnNode assnNode = new AssnNode(assnData.assnGuid);
		AddElement(-1, new AssnHelem(assnNode));
		assnNode.fnew = false;
		assnNode = SetAssnData(assnNode, assnData);
		assnNode.SetDirtyAll(fset: false);
		return assnNode;
	}

	public AssnNode SetAssnData(AssnNode node, IAssnData data)
	{
		ULS.SendTraceTag(946105708u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Assignment Save. Uid={0}", node.guid);
		node.SetAssnData(data);
		FixAssnRscData(node);
		FixAssnNode(node);
		return node;
	}

	public void FixAssnRscData(AssnNode node)
	{
		if (node.rscGuid.Equals(WinConst.s_bad_guid))
		{
			return;
		}
		RscNode rscNode = base.doc.GetRscCntr().FindRscNode(node.rscGuid);
		if (rscNode != null)
		{
			switch ((RscConst.RscType)rscNode.type)
			{
			case RscConst.RscType.s_rid_cost:
				node.fMaterial = false;
				node.fWork = false;
				node.fCost = true;
				break;
			case RscConst.RscType.s_rid_material:
				node.fMaterial = true;
				node.fWork = false;
				node.fCost = false;
				break;
			default:
				node.fMaterial = false;
				node.fWork = true;
				node.fCost = false;
				break;
			}
		}
		else
		{
			ULS.SendTraceTag(946105709u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Did not find res node for {0}", node.rscGuid);
		}
	}

	public void FixAssnNode(AssnNode assnNode)
	{
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		if (assnNode.wrkActual > 0.0)
		{
			assnNode.dtActualStart = assnNode.dtStart;
		}
		if (assnNode.wrkTotal == assnNode.wrkActual)
		{
			if (assnNode.wrkTotal == 0.0)
			{
				if (assnNode.pctWrkComplete == 100.0)
				{
					assnNode.dtActualStart = assnNode.dtStart;
					assnNode.dtActualFinish = assnNode.dtFinish;
				}
			}
			else
			{
				assnNode.dtActualFinish = assnNode.dtFinish;
			}
		}
		if (CommonFunc.IsBadDate(assnNode.dtStop) || CommonFunc.IsBadDate(assnNode.dtResume))
		{
			if (assnNode.wrkActual == 0.0)
			{
				assnNode.dtStop = assnNode.dtStart;
				assnNode.dtResume = assnNode.dtStart;
				if (assnNode.actualWorkContour == null)
				{
					CreateActContourFromActWork(assnNode);
				}
				if (assnNode.actualOvtWorkContour == null)
				{
					CreateActOvtContourFromActOvtWork(assnNode);
				}
				EnsureRemainingWorkContour(assnNode, fForLoad: true);
				return;
			}
		}
		else
		{
			DateTime dtResume = assnNode.dtResume;
			if (assnNode.actualWorkContour == null && assnNode.wrkActual != 0.0)
			{
				CreateActContourFromActWork(assnNode);
			}
			EnsureRemainingWorkContour(assnNode, fForLoad: true);
			if (!CommonFunc.IsBadDate(dtResume) && dtResume > assnNode.dtResume)
			{
				assnNode.dtResume = dtResume;
			}
			if (assnNode.wrkActual != 0.0 && assnNode.dtStop != assnNode.dtStart)
			{
				return;
			}
			if (assnNode.wrkActual == 0.0)
			{
				if (assnNode.actualWorkContour == null)
				{
					CreateActContourFromActWork(assnNode);
				}
				if (assnNode.actualOvtWorkContour == null)
				{
					CreateActOvtContourFromActOvtWork(assnNode);
				}
			}
			if (assnNode.wrkActual == 0.0)
			{
				if (CommonFunc.IsBadDate(assnNode.dtStop))
				{
					assnNode.dtStop = assnNode.dtStart;
				}
				if (CommonFunc.IsBadDate(assnNode.dtResume))
				{
					assnNode.dtResume = assnNode.dtStart;
				}
				if (assnNode.dtStop == assnNode.dtStart && assnNode.dtResume == assnNode.dtStart)
				{
					return;
				}
			}
		}
		if (assnNode.remainingWorkContour == null || (assnNode.remainingWorkContour != null && assnNode.remainingWorkContour.TotalValue == 0.0))
		{
			assnNode.dtStop = GetDateEnd(durSpan: (assnNode.actualWorkContour != null) ? assnNode.actualWorkContour.TotalDuration : CommonFunc.ComputeDuration(PeekRegularActualWork(assnNode), assnNode.units), projNode: assnNode, dtStart: assnNode.dtStart);
			assnNode.dtResume = GetNextStartDate(assnNode, assnNode.dtStop);
			CreateRemainingWorkContour(assnNode, fForLoad: true);
		}
		RecomputeUnits(assnNode);
		assnNode.dtResume = ((ProjCntr)this).GetDateStart(durSpan: (assnNode.remainingWorkContour != null) ? assnNode.remainingWorkContour.TotalDuration : CommonFunc.ComputeDuration(PeekRegularRemainingWork(assnNode), assnNode.units), projNode: (ProjNode)assnNode, dtEnd: assnNode.dtFinish, exceptionType: ContourConst.ExceptionType.s_exception_type_none);
		assnNode.dtResume = DateAlign(assnNode, assnNode.dtResume);
		if (assnNode.dtResume < assnNode.dtStart)
		{
			assnNode.dtResume = assnNode.dtStart;
		}
		assnNode.dtStop = GetDateEnd(durSpan: (assnNode.actualWorkContour != null) ? assnNode.actualWorkContour.TotalDuration : CommonFunc.ComputeDuration(PeekRegularActualWork(assnNode), assnNode.units), projNode: assnNode, dtStart: assnNode.dtStart);
		if (assnNode.dtStop > assnNode.dtFinish)
		{
			assnNode.dtStop = assnNode.dtFinish;
		}
		if (assnNode.wrkActual == 0.0)
		{
			if (assnNode.actualWorkContour == null)
			{
				CreateActContourFromActWork(assnNode);
			}
			if (assnNode.actualOvtWorkContour == null)
			{
				CreateActOvtContourFromActOvtWork(assnNode);
			}
		}
		EnsureRemainingWorkContour(assnNode, fForLoad: true);
	}

	public AssnNode FindAssnNode(Guid guid)
	{
		AssnNode assnNode = (AssnNode)FindProjNode(guid);
		if (assnNode == null)
		{
			if (loadingAssignment)
			{
				ULS.ShipAssertTag(959787636u, ULSCat.msoulscat_PS_ProjectOperations, condition: false);
				return null;
			}
			loadingAssignment = true;
			assnNode = LoadNode(guid);
			loadingAssignment = false;
			if (assnNode != null && base.doc.LoggingEnabled && (base.doc.LoadChangeLogOnLoad || base.doc.ApplyLogOnLoad))
			{
				ChangeLog changeLog = base.doc.dataAccess.GetChangeLog(base.doc.docGuid, 3, guid);
				if (changeLog != null)
				{
					if (base.doc.ApplyLogOnLoad)
					{
						if (base.doc.Apply(3, guid, changeLog).Result != 0)
						{
							ULS.SendTraceTag(946105710u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Could not find AssnNode for {0}", guid);
							return null;
						}
					}
					else
					{
						assnNode.ChangeLog = changeLog;
					}
				}
				else
				{
					ULS.SendTraceTag(946105711u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Did not find change log for {0}", guid);
				}
			}
		}
		return assnNode;
	}

	public AssnNode GetNode(int indx)
	{
		return (AssnNode)GetHelem(indx).node;
	}

	public static AssnNode InitAssn(Guid guid)
	{
		return new AssnNode(guid);
	}

	public static double PeekNonOvertimeActualWork(AssnNode assnNode)
	{
		return assnNode.wrkActual - assnNode.wrkActualOvt;
	}

	public static double PeekNonOvertimeRemainingWork(AssnNode assnNode)
	{
		return assnNode.wrkRemaining - assnNode.wrkRemainingOvt;
	}

	public static double PeekRegularWork(AssnNode assnNode)
	{
		assnNode.wrkRegular = PeekNonOvertimeActualWork(assnNode) + PeekNonOvertimeRemainingWork(assnNode);
		return assnNode.wrkRegular;
	}

	public static double PeekActualWork(AssnNode assnNode)
	{
		return assnNode.wrkActual;
	}

	public static double PeekRegularRemainingWork(AssnNode assnNode)
	{
		if (assnNode.wrkRemaining < assnNode.wrkRemainingOvt)
		{
			ULS.ShipAssertTag(1647407222u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected remaining over time work value");
			return 0.0;
		}
		return assnNode.wrkRemaining - assnNode.wrkRemainingOvt;
	}

	public static double PeekRemainingOvtWork(AssnNode assnNode)
	{
		return assnNode.wrkRemainingOvt;
	}

	public static double PeekRegularActualWork(AssnNode assnNode)
	{
		return assnNode.wrkActual - assnNode.wrkActualOvt;
	}

	public static double PeekOvtWork(AssnNode assnNode)
	{
		assnNode.wrkOvertime = assnNode.wrkRemainingOvt + assnNode.wrkActualOvt;
		return assnNode.wrkOvertime;
	}

	public static double PeekNonOvertimeActualCost(AssnNode assnNode)
	{
		return assnNode.costActual - assnNode.costActualOvt;
	}

	public static double PeekNonOvertimeRemainingCost(AssnNode assnNode)
	{
		return assnNode.costRemaining - assnNode.costRemainingOvt;
	}

	public static double PeekRegularCost(AssnNode assnNode)
	{
		assnNode.costRegular = PeekNonOvertimeActualCost(assnNode) + PeekNonOvertimeRemainingCost(assnNode);
		return assnNode.costRegular;
	}

	public static double PeekRegularRemainingCost(AssnNode assnNode)
	{
		return assnNode.costRemaining - assnNode.costRemainingOvt;
	}

	public static double PeekRegularActualCost(AssnNode assnNode)
	{
		return assnNode.costActual - assnNode.costActualOvt;
	}

	public static double PeekOvtCost(AssnNode assnNode)
	{
		assnNode.costOvertime = assnNode.costRemainingOvt + assnNode.costActualOvt;
		return assnNode.costOvertime;
	}

	public static bool HasStarted(AssnNode assnNode)
	{
		return assnNode.HasStarted();
	}

	public static bool HasFinished(AssnNode assnNode)
	{
		return assnNode.HasFinished();
	}

	public static void RefreshActualDatesFromScalarWork(AssnNode assnNode)
	{
		if (assnNode.wrkActual == 0.0 && assnNode.wrkRemaining != 0.0)
		{
			assnNode.dtActualFinish = WinConst.s_bad_date;
		}
		else if (assnNode.wrkActual != 0.0 && assnNode.wrkRemaining == 0.0)
		{
			assnNode.dtActualStart = assnNode.dtStart;
			assnNode.dtActualFinish = assnNode.dtFinish;
		}
		else if (assnNode.wrkActual != 0.0 && assnNode.wrkRemaining != 0.0)
		{
			assnNode.dtActualStart = assnNode.dtStart;
			assnNode.dtActualFinish = WinConst.s_bad_date;
		}
	}

	public static bool IsValidCost(AssnNode assnNode)
	{
		return assnNode.fCostIsValid;
	}

	public static bool IsStructuralMilestone(AssnNode assnNode)
	{
		if (0.0 == assnNode.wrkTotal)
		{
			return assnNode.dtStart == assnNode.dtFinish;
		}
		return false;
	}

	public static bool IsObserver(AssnNode assnNode)
	{
		return 0.0 == assnNode.units;
	}

	public void InvalidateCosts(AssnNode assnNode)
	{
		RscCntr rscCntr = base.doc.GetRscCntr();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
		assnNode.fCostIsValid = false;
		if (taskNode != null)
		{
			TaskCntr.InvalidateCosts(taskNode);
		}
		if (!IsUnAssigned(assnNode))
		{
			RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
			if (rscNode != null)
			{
				RscCntr.InvalidateCosts(rscNode);
			}
		}
	}

	public static RelTime PeekTotalDelay(AssnNode assnNode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return assnNode.durDelay + assnNode.levelingDelay;
	}

	public DateTime GetTaskStartDate(AssnNode assnNode)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			if (taskNode.dtActualStart == WinConst.s_bad_date)
			{
				return TaskCntr.GetStart(taskNode);
			}
			return taskNode.dtActualStart;
		}
		DateTime dateTime = assnNode.dtStart;
		if (assnNode.durDelay != WinConst.s_zero_duration && base.doc.IsScheduleFromStart())
		{
			dateTime = GetDateStart(assnNode, dateTime, PeekTotalDelay(assnNode));
		}
		return dateTime;
	}

	public DateTime GetTaskFinishDate(AssnNode assnNode)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			if (taskNode.dtActualFinish == WinConst.s_bad_date)
			{
				return TaskCntr.GetFinish(taskNode);
			}
			return taskNode.dtActualFinish;
		}
		DateTime dateTime = assnNode.dtFinish;
		if (assnNode.durDelay != WinConst.s_zero_duration && base.doc.IsScheduleFromStart())
		{
			dateTime = GetDateEnd(assnNode, dateTime, PeekTotalDelay(assnNode));
		}
		return dateTime;
	}

	public DateTime GetRNETDate(AssnNode assnNode)
	{
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		DateTime result = WinConst.s_bad_date;
		if (!HasStarted(assnNode) && taskNode != null)
		{
			TaskConst.ConstraintType consType = (TaskConst.ConstraintType)taskNode.consType;
			if ((consType == TaskConst.ConstraintType.s_tid_snet || consType == TaskConst.ConstraintType.s_tid_mso || consType == TaskConst.ConstraintType.s_tid_snlt) && taskNode.dtConstraint > assnNode.dtStop)
			{
				result = taskNode.dtConstraint;
			}
		}
		return result;
	}

	public bool CanRollupAssn(AssnNode assnNode)
	{
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		bool result = false;
		if (taskNode != null)
		{
			result = TaskCntr.CanRollupAssn(taskNode);
		}
		return result;
	}

	public bool IsFixedWork(AssnNode assnNode)
	{
		bool result = false;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			result = TaskCntr.IsFixedWork(taskNode) || (IsMaterialResource(assnNode) && IsFixedMaterialUnits(assnNode));
		}
		return result;
	}

	public bool IsFixedDuration(AssnNode assnNode)
	{
		bool flag = false;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			flag = TaskCntr.IsFixedDuration(taskNode) || TaskCntr.IsSummary(taskNode);
		}
		if (!flag && IsMaterialResource(assnNode) && IsFixedMaterialUnits(assnNode))
		{
			flag = true;
		}
		return flag;
	}

	public bool IsPureFixedDuration(AssnNode assnNode)
	{
		bool result = false;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			result = TaskCntr.IsFixedDuration(taskNode) || TaskCntr.IsSummary(taskNode);
		}
		return result;
	}

	public static bool IsFixedMaterialUnits(AssnNode assnNode)
	{
		bool result = false;
		if (assnNode.fMaterial && assnNode.rateScale == 0)
		{
			result = true;
		}
		return result;
	}

	public static bool IsMaterialResource(AssnNode assnNode)
	{
		return assnNode.fMaterial;
	}

	public static bool IsWorkResource(AssnNode assnNode)
	{
		return assnNode.fWork;
	}

	public static bool IsCostResource(AssnNode assnNode)
	{
		return assnNode.fCost;
	}

	public static bool IsMaterialOrCostResource(AssnNode assnNode)
	{
		if (!assnNode.fMaterial)
		{
			return assnNode.fCost;
		}
		return true;
	}

	public bool IsAnchoredDuration(AssnNode assnNode)
	{
		bool result = false;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			result = taskCntr.IsAnchoredDuration(taskNode);
		}
		return result;
	}

	public bool HasTaskCalendar(AssnNode assnNode)
	{
		return base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid)?.HasTaskCalendar ?? false;
	}

	public bool IgnoreResourceCalendar(AssnNode assnNode)
	{
		return base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid)?.IgnoreResourceCalendar ?? false;
	}

	public static bool SysIgnoreResourceCalendar(AssnNode assnNode)
	{
		return assnNode.SysIgnoreResourceCalendar;
	}

	public virtual bool IsSRA(AssnNode assnNode)
	{
		return false;
	}

	public virtual bool IsResPlan(AssnNode assnNode)
	{
		return false;
	}

	public bool IsElapsed(AssnNode assnNode)
	{
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return false;
		}
		return TaskCntr.IsElapsed(taskNode);
	}

	public static bool HasDynamicContour(AssnNode assnNode)
	{
		bool flag = false;
		if (((Int64Contour)assnNode.remainingWorkContour).SegmentCount > 1 || assnNode.wrkActual != 0.0)
		{
			return false;
		}
		return true;
	}

	public static bool IsUnAssigned(AssnNode assnNode)
	{
		if (assnNode.rscGuid == WinConst.s_unassigned_guid || assnNode.rscGuid == Guid.Empty)
		{
			return true;
		}
		return false;
	}

	public DateTime GetStartDateFromAssns(TaskNode taskNode, DateTime dtEnd, RelTime durNeeded, AssnNode[] taskAssns, bool fSkipMaterialRsc, byte[] taskAssnsUsed = null, int taskAssnsUsedOffset = 0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (((RelTime)(ref durNeeded)).IsZero || CommonFunc.IsBadDate(dtEnd))
		{
			ULS.ShipAssertTag(926315889u, ULSCat.msoulscat_PS_ProjectOperations, ((RelTime)(ref durNeeded)).IsZero);
			return dtEnd;
		}
		RelTime val = durNeeded;
		DayType val2 = new DayType(dtEnd);
		RelTime val3 = default(RelTime);
		((RelTime)(ref val3))._002Ector(dtEnd.TimeOfDay);
		uint num = val2.DayVal;
		while (true)
		{
			ULS.ShipAssertTag(926315890u, ULSCat.msoulscat_PS_ProjectOperations, ((RelTime)(ref val)).IsPositive);
			DayType val4 = new DayType(num);
			DayInfo mergedDayInfo = GetMergedDayInfo(taskNode, val4, taskAssns, fSkipMaterialRsc, fSkipIntersectionIfActualExceptions: true, taskAssnsUsed, taskAssnsUsedOffset, fUseWorkResourceAE: true);
			RelTime val5 = ((val4.DayVal == val2.DayVal) ? mergedDayInfo.GetWorkTime(val3, false) : RelTime.Zero);
			RelTime val6 = RelTime.FromMinutes((int)mergedDayInfo.TotalWork) - val5;
			if (val6 >= val)
			{
				RelTime timeEnd = mergedDayInfo.GetTimeEnd(val + val5, false);
				return val4.DaysToDate() + ((RelTime)(ref timeEnd)).ToTimeSpan();
			}
			val -= val6;
			if (num == DayType.MinValue.DayVal)
			{
				break;
			}
			num--;
		}
		ULS.ShipAssertTag(926315891u, ULSCat.msoulscat_PS_ProjectOperations, num < DayType.MinValue.DayVal);
		return WinConst.s_min_date;
	}

	public DateTime GetEndDateFromAssns(TaskNode taskNode, DateTime dtStart, RelTime durNeeded, AssnNode[] taskAssns, bool fSkipMaterialRsc, out bool ranOutOfTime, byte[] taskAssnsUsed = null, int taskAssnsUsedOffset = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		ranOutOfTime = false;
		if (((RelTime)(ref durNeeded)).IsZero || CommonFunc.IsBadDate(dtStart))
		{
			ULS.ShipAssertTag(926315892u, ULSCat.msoulscat_PS_ProjectOperations, ((RelTime)(ref durNeeded)).IsZero);
			return dtStart;
		}
		RelTime val = durNeeded;
		DayType val2 = new DayType(dtStart);
		RelTime val3 = default(RelTime);
		((RelTime)(ref val3))._002Ector(dtStart.TimeOfDay);
		uint num;
		for (num = val2.DayVal; num <= DayType.MaxValue.DayVal; num++)
		{
			ULS.ShipAssertTag(926315893u, ULSCat.msoulscat_PS_ProjectOperations, ((RelTime)(ref val)).IsPositive);
			DayType val4 = new DayType(num);
			DayInfo mergedDayInfo = GetMergedDayInfo(taskNode, val4, taskAssns, fSkipMaterialRsc, fSkipIntersectionIfActualExceptions: true, taskAssnsUsed, taskAssnsUsedOffset, fUseWorkResourceAE: true);
			RelTime val5 = ((val4.DayVal == val2.DayVal) ? mergedDayInfo.GetWorkTime(val3, true) : RelTime.Zero);
			RelTime val6 = RelTime.FromMinutes((int)mergedDayInfo.TotalWork) - val5;
			if (val6 >= val)
			{
				RelTime timeEnd = mergedDayInfo.GetTimeEnd(val + val5, true);
				return val4.DaysToDate() + ((RelTime)(ref timeEnd)).ToTimeSpan();
			}
			val -= val6;
		}
		ULS.ShipAssertTag(926315894u, ULSCat.msoulscat_PS_ProjectOperations, num > DayType.MaxValue.DayVal);
		ranOutOfTime = true;
		return WinConst.s_max_availibility_date;
	}

	private CalendarFunctionality GetResourceCalendar(AssnNode assnNode)
	{
		if (IsWorkResource(assnNode))
		{
			return (CalendarFunctionality)(object)GetCalCntr().FindCalNode(base.doc.GetRscCntr().FindRscNode(assnNode.rscGuid).calGuid).calInfo;
		}
		return base.doc.GetTaskCntr().GetCalendar(base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid));
	}

	public DateTime GetWorkSpanStartDate(TaskNode taskNode, AssnNode[] taskAssns, RelTime duration, bool fSkipMaterialRsc, bool fIncludeSplits, bool fGoBeforeSpan = false)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime = TaskCntr.GetFinish(taskNode);
		if (((RelTime)(ref duration)).IsZero)
		{
			return dateTime;
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode);
		if (freeFormCalendar == null)
		{
			return WinConst.s_bad_date;
		}
		if (taskAssns.Length == 0)
		{
			return freeFormCalendar.GetDateStart(dateTime, duration);
		}
		AssignmentsPartition assignmentsPartition = new AssignmentsPartition(this, taskAssns);
		assignmentsPartition.SkipMaterialResource = fSkipMaterialRsc;
		assignmentsPartition.IncludeSplits = fIncludeSplits;
		DateTime dtMinStart;
		do
		{
			assignmentsPartition.AddContours(WinConst.s_min_date, dateTime, out dtMinStart, out var _);
			DateTime dtStart;
			RelTime startDate = assignmentsPartition.GetStartDate(taskNode, duration, out dtStart);
			if (startDate >= duration)
			{
				return dtStart;
			}
			duration -= startDate;
			ULS.ShipAssertTag(926315895u, ULSCat.msoulscat_PS_ProjectOperations, assignmentsPartition.StartBoundary <= dateTime);
			dateTime = assignmentsPartition.StartBoundary.AddMinutes(-1.0);
		}
		while (!(dateTime < dtMinStart) && !(dateTime <= WinConst.s_min_date));
		if (!fGoBeforeSpan)
		{
			return dtMinStart;
		}
		return freeFormCalendar.GetDateStart(dtMinStart, duration);
	}

	public DateTime GetWorkSpanFinishDate(TaskNode taskNode, AssnNode[] taskAssns, RelTime duration, bool fIncludeSplit = false, bool fGoAfterSpan = true, bool fIgnoreFFFinish = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime = TaskCntr.GetStart(taskNode);
		if (((RelTime)(ref duration)).IsZero)
		{
			return dateTime;
		}
		RelTime val = duration;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		CalendarFunctionality val2 = (fIgnoreFFFinish ? taskCntr.GetFreeFormCalendar(taskNode, dateTime, WinConst.s_bad_date) : taskCntr.GetFreeFormCalendar(taskNode));
		if (val2 == null)
		{
			return WinConst.s_bad_date;
		}
		if (taskAssns.Length == 0)
		{
			return val2.GetDateEnd(dateTime, duration);
		}
		bool skipMaterialResource = !taskCntr.HasRealAssn(taskAssns) || taskCntr.HasRealWorkAssn(taskAssns);
		AssignmentsPartition assignmentsPartition = new AssignmentsPartition(this, taskAssns);
		assignmentsPartition.SkipMaterialResource = skipMaterialResource;
		assignmentsPartition.IncludeSplits = fIncludeSplit;
		DateTime dtMaxFinish;
		do
		{
			assignmentsPartition.AddContours(dateTime, WinConst.s_max_date, out var _, out dtMaxFinish);
			DateTime dtFinish;
			RelTime endDate = assignmentsPartition.GetEndDate(taskNode, val, out dtFinish);
			if (endDate >= val)
			{
				return dtFinish;
			}
			val -= endDate;
			ULS.ShipAssertTag(926315896u, ULSCat.msoulscat_PS_ProjectOperations, dateTime <= assignmentsPartition.FinishBoundary);
			dateTime = assignmentsPartition.FinishBoundary.AddMinutes(1.0);
		}
		while (!(dateTime > dtMaxFinish) && !(dateTime >= WinConst.s_max_date));
		if (!fGoAfterSpan)
		{
			return dtMaxFinish;
		}
		return val2.GetDateEnd(dtMaxFinish, val);
	}

	internal RelTime ComputeWorkSpanFromAssns(TaskNode taskNode, DateTime dtStart, DateTime dtEnd, AssnNode[] taskAssns)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (taskAssns == null)
		{
			taskAssns = GetTaskAssignments(taskNode);
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskAssns.Length == 0)
		{
			CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode);
			if (freeFormCalendar == null)
			{
				return WinConst.s_zero_duration;
			}
			return freeFormCalendar.WorkTimeBetween(dtStart, dtEnd);
		}
		bool fSkipMaterialRsc = !taskCntr.HasRealAssn(taskAssns) || taskCntr.HasRealWorkAssn(taskAssns);
		return ComputeWorkSpanFromAssns(taskNode, dtStart, dtEnd, taskAssns, fSkipMaterialRsc, 1.0);
	}

	private RelTime ComputeWorkSpanFromAssns(TaskNode taskNode, DateTime dtStart, DateTime dtEnd, AssnNode[] taskAssns, bool fSkipMaterialRsc, double dblScale)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (taskAssns.Length == 0)
		{
			return RelTime.Zero;
		}
		base.doc.GetTaskCntr();
		DateTime dateTime = dtStart;
		RelTime val = RelTime.Zero;
		AssignmentsPartition assignmentsPartition = new AssignmentsPartition(this, taskAssns);
		assignmentsPartition.SkipMaterialResource = fSkipMaterialRsc;
		assignmentsPartition.EndAtStopDate = true;
		while (true)
		{
			assignmentsPartition.AddContours(dateTime, WinConst.s_max_date, out var _, out var _);
			val += new RelTime((int)(dblScale * (double)assignmentsPartition.GetWorkSpan(taskNode, dtEnd).Units));
			if (assignmentsPartition.Completed)
			{
				break;
			}
			ULS.ShipAssertTag(926315897u, ULSCat.msoulscat_PS_ProjectOperations, dateTime <= assignmentsPartition.FinishBoundary);
			dateTime = assignmentsPartition.FinishBoundary;
		}
		return val;
	}

	internal RelTime GetSplitDuration(TaskNode taskNode, DateTime dtStart, DateTime dtEnd, AssnNode[] taskAssns)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskAssns == null)
		{
			taskAssns = GetTaskAssignments(taskNode);
		}
		if (taskAssns == null || taskAssns.Length == 0)
		{
			return WinConst.s_zero_duration;
		}
		bool flag = !taskCntr.HasRealAssn(taskAssns) || taskCntr.HasRealWorkAssn(taskAssns);
		DateTime dateTime = WinConst.s_max_date;
		DateTime dateTime2 = WinConst.s_min_date;
		int num = taskAssns.Length;
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = taskAssns[i];
			if (IsWorkResource(assnNode) || (!flag && IsMaterialResource(assnNode)))
			{
				RelTime durDelay = assnNode.durDelay;
				DateTime dateTime3 = (((RelTime)(ref durDelay)).IsZero ? assnNode.dtStart : GetDateStart(assnNode, assnNode.dtStart, assnNode.durDelay));
				if (dateTime > dateTime3)
				{
					dateTime = dateTime3;
				}
				if (dateTime2 < assnNode.dtFinish)
				{
					dateTime2 = assnNode.dtFinish;
				}
			}
		}
		DateTime dateTime4 = ((dateTime > dtStart) ? dateTime : dtStart);
		DateTime dateTime5 = ((dateTime2 < dtEnd) ? dateTime2 : dtEnd);
		if (dateTime4 >= dateTime5)
		{
			return WinConst.s_zero_duration;
		}
		DateTime dateTime6 = dateTime4;
		RelTime val = RelTime.Zero;
		AssignmentsPartition assignmentsPartition = new AssignmentsPartition(this, taskAssns);
		assignmentsPartition.SkipMaterialResource = flag;
		assignmentsPartition.EndAtStopDate = false;
		DateTime dateTime7;
		do
		{
			assignmentsPartition.AddContours(dateTime6, WinConst.s_max_date, out var _, out var _);
			dateTime7 = ((assignmentsPartition.FinishBoundary > dateTime5) ? dateTime5 : assignmentsPartition.FinishBoundary);
			if (assignmentsPartition.StartBoundary < dateTime7)
			{
				RelTime workSpan = assignmentsPartition.GetWorkSpan(taskNode, dateTime7);
				RelTime workSpanFromAssns = GetWorkSpanFromAssns(taskNode, taskAssns, dateTime6, dateTime7, flag, fUseWorkResourceAE: false);
				if (workSpanFromAssns > workSpan)
				{
					val += workSpanFromAssns - workSpan;
				}
			}
			if (assignmentsPartition.Completed)
			{
				break;
			}
			dateTime6 = assignmentsPartition.FinishBoundary;
		}
		while (!(dateTime6 >= dateTime5) && !(dateTime7 >= dateTime5));
		return val;
	}

	private RelTime GetSplitDuration(TaskNode taskNode, DateTime dtStart, DateTime dtEnd, AssnNode[] taskAssns, AssnNode assn)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (taskAssns == null)
		{
			taskAssns = GetTaskAssignments(taskNode);
		}
		if (taskAssns == null || taskAssns.Length == 0)
		{
			return WinConst.s_zero_duration;
		}
		if (taskAssns.Length == 1 && taskAssns[0].guid.Equals(assn.guid))
		{
			return WinConst.s_zero_duration;
		}
		return GetSplitDuration(taskNode, dtStart, dtEnd, taskAssns);
	}

	internal void SetWorkSpanFromAssnsCache(AssnNode assnNode, TimeSpan interval)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (assnNode.workSpanFromAssnsCache != null)
		{
			return;
		}
		TaskNode taskNodeOut;
		AssnNode[] assnsForMaterialRscStrategy = GetAssnsForMaterialRscStrategy(assnNode, out taskNodeOut);
		if (taskNodeOut == null || assnsForMaterialRscStrategy == null)
		{
			return;
		}
		DateTime dtStart = assnNode.dtStart;
		DateTime dtFinish = assnNode.dtFinish;
		if (dtStart >= dtFinish)
		{
			return;
		}
		DateTime dateTime = assnNode.dtStop;
		if (dateTime == dtStart || dateTime == dtFinish)
		{
			dateTime = WinConst.s_bad_date;
		}
		DateTime dateTime2 = assnNode.dtResume;
		if (dateTime2 == dtStart || dateTime2 == dtFinish)
		{
			dateTime2 = WinConst.s_bad_date;
		}
		int workStop = 0;
		int workResume = 0;
		int num = (int)interval.TotalMinutes;
		if (num <= 0)
		{
			return;
		}
		DateTime intervalStart = CommonFunc.GetIntervalStart(dtStart, num);
		DateTime intervalStart2 = CommonFunc.GetIntervalStart(dtFinish, num);
		int num2 = (int)(intervalStart2 - intervalStart).TotalMinutes / num + 1;
		int[] array = new int[num2];
		int num3 = 0;
		intervalStart2 = intervalStart + interval;
		intervalStart = dtStart;
		int num4 = 0;
		while (intervalStart < dtFinish && num3 < num2)
		{
			if (intervalStart2 > dtFinish)
			{
				intervalStart2 = dtFinish;
			}
			if (intervalStart <= dateTime && dateTime < intervalStart2)
			{
				workStop = GetWorkSpanFromAssns(taskNodeOut, assnsForMaterialRscStrategy, dateTime, intervalStart2, fSkipMaterialRsc: true, fUseWorkResourceAE: true).Units;
			}
			if (intervalStart <= dateTime2 && dateTime2 < intervalStart2)
			{
				workResume = GetWorkSpanFromAssns(taskNodeOut, assnsForMaterialRscStrategy, intervalStart, dateTime2, fSkipMaterialRsc: true, fUseWorkResourceAE: true).Units;
			}
			num4 += GetWorkSpanFromAssns(taskNodeOut, assnsForMaterialRscStrategy, intervalStart, intervalStart2, fSkipMaterialRsc: true, fUseWorkResourceAE: true).Units;
			array[num3++] = num4;
			intervalStart = intervalStart2;
			intervalStart2 += interval;
		}
		assnNode.workSpanFromAssnsCache = new WorkSpanFromAssnsCache(dtStart, dtFinish, dateTime, dateTime2, interval, workStop, workResume, array);
	}

	internal void ClearWorkSpanFromAssnsCache(AssnNode assn)
	{
		assn.workSpanFromAssnsCache = null;
	}

	internal bool GetWorkSpanFromAssnsCache(AssnNode assn, DateTime dtStart, DateTime dtFinish, out RelTime workTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		workTime = RelTime.Zero;
		WorkSpanFromAssnsCache workSpanFromAssnsCache = assn.workSpanFromAssnsCache;
		if (workSpanFromAssnsCache == null)
		{
			return false;
		}
		if (dtStart >= dtFinish)
		{
			return true;
		}
		DateTime dateTime = CommonFunc.GetIntervalStart(dtStart, workSpanFromAssnsCache.nIntervalLengthMinutes);
		int num = (int)(dateTime - workSpanFromAssnsCache.dtStartCache).TotalMinutes / workSpanFromAssnsCache.nIntervalLengthMinutes;
		if (dtStart == workSpanFromAssnsCache.dtStart || dtStart == workSpanFromAssnsCache.dtResume)
		{
			dateTime = dtStart;
		}
		if (dateTime != dtStart)
		{
			return false;
		}
		DateTime dateTime2 = CommonFunc.GetIntervalStart(dtFinish, workSpanFromAssnsCache.nIntervalLengthMinutes);
		int num2 = (int)(dateTime2 - workSpanFromAssnsCache.dtStartCache).TotalMinutes / workSpanFromAssnsCache.nIntervalLengthMinutes;
		if (dtFinish == workSpanFromAssnsCache.dtFinish || dtFinish == workSpanFromAssnsCache.dtStop)
		{
			dateTime2 = dtFinish;
		}
		else if (num2 > 0)
		{
			num2--;
		}
		if (dateTime2 != dtFinish)
		{
			return false;
		}
		if (num2 >= workSpanFromAssnsCache.workTime.Length)
		{
			return false;
		}
		int num3 = ((num > 0) ? (workSpanFromAssnsCache.workTime[num2] - workSpanFromAssnsCache.workTime[num - 1]) : workSpanFromAssnsCache.workTime[num2]);
		if (dtFinish == workSpanFromAssnsCache.dtStop)
		{
			num3 -= workSpanFromAssnsCache.workStop;
		}
		if (dtStart == workSpanFromAssnsCache.dtResume)
		{
			num3 -= workSpanFromAssnsCache.workResume;
		}
		workTime = new RelTime(num3);
		return true;
	}

	private RelTime GetWorkSpanFromAssns(TaskNode taskNode, AssnNode[] taskAssns, DateTime dtStart, DateTime dtFinish, bool fSkipMaterialRsc, bool fUseWorkResourceAE, byte[] taskAssnsUsed = null, int taskAssnsUsedOffset = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(926316130u, ULSCat.msoulscat_PS_ProjectOperations, !CommonFunc.IsBadDate(dtStart) && !CommonFunc.IsBadDate(dtFinish));
		if (dtFinish <= dtStart)
		{
			return RelTime.Zero;
		}
		DayType val = new DayType(dtStart);
		RelTime val2 = default(RelTime);
		((RelTime)(ref val2))._002Ector(dtStart.TimeOfDay);
		DayType val3 = new DayType(dtFinish);
		RelTime val4 = default(RelTime);
		((RelTime)(ref val4))._002Ector(dtFinish.TimeOfDay);
		RelTime val5 = RelTime.Zero;
		uint num = val.DayVal;
		DayInfo val6 = null;
		ULS.ShipAssertTag(926316131u, ULSCat.msoulscat_PS_ProjectOperations, num <= val3.DayVal);
		for (; num <= val3.DayVal; num++)
		{
			DayType currentDay = new DayType(num);
			val6 = GetMergedDayInfo(taskNode, currentDay, taskAssns, fSkipMaterialRsc, fSkipIntersectionIfActualExceptions: true, taskAssnsUsed, taskAssnsUsedOffset, fUseWorkResourceAE);
			val5 = ((num == val.DayVal) ? val6.GetWorkTime(val2, false) : (val5 + RelTime.FromMinutes((int)val6.TotalWork)));
		}
		return val5 - val6.GetWorkTime(val4, false);
	}

	private static bool IsAssignmentUsed(byte[] taskAssnsUsed, int taskAssnsUsedOffset, int indexAssignment)
	{
		if (taskAssnsUsed != null)
		{
			return (taskAssnsUsed[taskAssnsUsedOffset + indexAssignment / 8] & (1 << indexAssignment % 8)) != 0;
		}
		return true;
	}

	private DayInfo GetMergedDayInfo(TaskNode taskNode, DayType currentDay, AssnNode[] taskAssns, bool fSkipMaterialRsc, bool fSkipIntersectionIfActualExceptions, byte[] taskAssnsUsed, int taskAssnsUsedOffset, bool fUseWorkResourceAE)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DayInfo val = new DayInfo();
		CalendarFunctionality calendar = base.doc.GetTaskCntr().GetCalendar(taskNode);
		if (calendar == null)
		{
			return val;
		}
		if ((taskNode.HasTaskCalendar && taskNode.IgnoreResourceCalendar) || !base.doc.GetTaskCntr().HasRealAssn(taskAssns) || TaskCntr.IsElapsed(taskNode))
		{
			val = val.MergeWith(calendar.GetDayInfo(currentDay));
			for (int i = 0; i < taskAssns.Length; i++)
			{
				if (IsAssignmentUsed(taskAssnsUsed, taskAssnsUsedOffset, i) && (fUseWorkResourceAE || !IsWorkResource(taskAssns[i])))
				{
					DayInfo dayInfoForActualExceptionDay = GetCalCntr().GetDayInfoForActualExceptionDay(taskAssns[i], currentDay.DaysToDate(), fAssumeDefaultDayForAExcept: false);
					val = val.MergeWith(dayInfoForActualExceptionDay);
				}
			}
		}
		else
		{
			bool flag = false;
			bool flag2 = false;
			for (int j = 0; j < taskAssns.Length; j++)
			{
				if (!IsAssignmentUsed(taskAssnsUsed, taskAssnsUsedOffset, j))
				{
					continue;
				}
				DayInfo val2 = null;
				if (fUseWorkResourceAE || !IsWorkResource(taskAssns[j]))
				{
					val2 = GetCalCntr().GetDayInfoForActualExceptionDay(taskAssns[j], currentDay.DaysToDate(), fAssumeDefaultDayForAExcept: false);
					val = val.MergeWith(val2);
				}
				if (fSkipIntersectionIfActualExceptions && val2 != null && val2.TotalWork > 0)
				{
					flag = true;
				}
				bool flag3 = AnyInternalIgnoreResourceCalendar && taskAssns[j].SysIgnoreResourceCalendar;
				if (fSkipMaterialRsc && !IsWorkResource(taskAssns[j]))
				{
					continue;
				}
				DayInfo val3 = null;
				if (flag3 && !flag2)
				{
					flag2 = true;
					val3 = calendar.GetDayInfo(currentDay);
				}
				else
				{
					CalendarFunctionality val4 = GetResourceCalendar(taskAssns[j]);
					if (taskNode.fFreeform)
					{
						val4 = TimeMap.GetTimeMap(val4, taskAssns[j].dtStart, taskAssns[j].dtFinish);
					}
					val3 = val4.GetDayInfo(currentDay);
				}
				if (val3 != null)
				{
					val = val.MergeWith(val3);
				}
			}
			if (taskNode.HasTaskCalendar && !flag)
			{
				val = val.IntersectWith(calendar.GetDayInfo(currentDay));
			}
		}
		return val;
	}

	private AssnNode[] GetAssnsForMaterialRscStrategy(AssnNode assnNode, out TaskNode taskNodeOut)
	{
		taskNodeOut = null;
		if (loadingAssignment)
		{
			return null;
		}
		if (!IsMaterialResource(assnNode))
		{
			return null;
		}
		ULS.ShipAssertTag(926316132u, ULSCat.msoulscat_PS_ProjectOperations, assnNode != null);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return null;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return null;
		}
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		if (!ShouldUseMaterialResourceStrategy(assnNode, taskAssignments))
		{
			return null;
		}
		List<AssnNode> list = new List<AssnNode>(taskAssignments.Length);
		foreach (AssnNode assnNode2 in taskAssignments)
		{
			if (IsWorkResource(assnNode2))
			{
				list.Add(assnNode2);
			}
		}
		if (assnNode.actualExceptions != null)
		{
			AssnNode assnNode3 = list[0].Clone();
			assnNode3.actualExceptions = assnNode.actualExceptions.Clone();
			list.Add(assnNode3);
		}
		taskNodeOut = taskNode;
		return list.ToArray();
	}

	internal override DateTime GetDateEnd(ProjNode projNode, DateTime dtStart, RelTime durSpan, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		AssnNode assnNode = (AssnNode)projNode;
		bool ranOutOfTime;
		return GetDateEnd(assnNode, dtStart, durSpan, out ranOutOfTime);
	}

	internal DateTime GetDateEnd(AssnNode assnNode, DateTime dtStart, RelTime durSpan, out bool ranOutOfTime)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		ranOutOfTime = false;
		if (((RelTime)(ref durSpan)).IsZero || CommonFunc.IsBadDate(dtStart))
		{
			ULS.ShipAssertTag(926316134u, ULSCat.msoulscat_PS_ProjectOperations, ((RelTime)(ref durSpan)).IsZero);
			return dtStart;
		}
		TaskNode taskNodeOut = null;
		AssnNode[] assnsForMaterialRscStrategy = GetAssnsForMaterialRscStrategy(assnNode, out taskNodeOut);
		if (assnsForMaterialRscStrategy != null)
		{
			ULS.ShipAssertTag(926316135u, ULSCat.msoulscat_PS_ProjectOperations, taskNodeOut != null);
			return GetEndDateFromAssns(taskNodeOut, dtStart, durSpan, assnsForMaterialRscStrategy, fSkipMaterialRsc: false, out ranOutOfTime);
		}
		CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
		if (calendarFunctionality == null)
		{
			return dtStart + ((RelTime)(ref durSpan)).ToTimeSpan();
		}
		ContourExceptions exceptions = assnNode.exceptions;
		if (exceptions == null)
		{
			DateTime dateEnd = calendarFunctionality.GetDateEnd(dtStart, durSpan, ref ranOutOfTime);
			if (!(dateEnd == WinConst.s_max_date))
			{
				return dateEnd;
			}
			return GetPrevFinishDate(assnNode, WinConst.s_max_availibility_date);
		}
		return GetDateEnd(assnNode, dtStart, durSpan, calendarFunctionality, exceptions, ref ranOutOfTime);
	}

	internal override DateTime GetDateStart(ProjNode projNode, DateTime dtFinish, RelTime durSpan, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		AssnNode assnNode = (AssnNode)projNode;
		if (((RelTime)(ref durSpan)).IsZero || CommonFunc.IsBadDate(dtFinish))
		{
			ULS.ShipAssertTag(926316136u, ULSCat.msoulscat_PS_ProjectOperations, ((RelTime)(ref durSpan)).IsZero);
			return dtFinish;
		}
		TaskNode taskNodeOut = null;
		AssnNode[] assnsForMaterialRscStrategy = GetAssnsForMaterialRscStrategy(assnNode, out taskNodeOut);
		if (assnsForMaterialRscStrategy != null)
		{
			ULS.ShipAssertTag(926316137u, ULSCat.msoulscat_PS_ProjectOperations, taskNodeOut != null);
			return GetStartDateFromAssns(taskNodeOut, dtFinish, durSpan, assnsForMaterialRscStrategy, fSkipMaterialRsc: false);
		}
		CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
		if (calendarFunctionality == null)
		{
			return dtFinish - ((RelTime)(ref durSpan)).ToTimeSpan();
		}
		ContourExceptions exceptions = assnNode.exceptions;
		if (exceptions == null)
		{
			return calendarFunctionality.GetDateStart(dtFinish, durSpan);
		}
		return GetDateStart(assnNode, dtFinish, durSpan, calendarFunctionality, exceptions);
	}

	internal List<Guid> GetUsedCalendarList(Guid assnUid)
	{
		AssnNode assnNode = FindAssnNode(assnUid);
		if (assnNode == null)
		{
			return null;
		}
		List<Guid> list = new List<Guid>();
		GetCalendarFunctionality(assnNode, list, fIgnoreFreeform: true);
		return list;
	}

	internal CalendarFunctionality GetCalendarFunctionality(AssnNode assnNode)
	{
		if (assnNode.calCache != null)
		{
			return assnNode.calCache;
		}
		return GetCalendarFunctionality(assnNode, null, fIgnoreFreeform: false);
	}

	private CalendarFunctionality GetCalendarFunctionality(AssnNode assnNode, bool fIgnoreFreeform)
	{
		return GetCalendarFunctionality(assnNode, null, fIgnoreFreeform);
	}

	protected virtual CalendarFunctionality GetCalendarFunctionality(AssnNode assnNode, List<Guid> usedCalendars, bool fIgnoreFreeform)
	{
		CalCntr calCntr = GetCalCntr();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		RscCntr rscCntr = base.doc.GetRscCntr();
		RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
		TaskNode taskNode = null;
		if (assnNode.taskGuid != WinConst.s_bad_guid)
		{
			taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		}
		if (rscNode != null && rscNode.type == 2)
		{
			if (taskNode != null)
			{
				CalNode calNode = taskCntr.FindCalNode(taskNode);
				if (calNode != null)
				{
					usedCalendars?.Add(calNode.guid);
				}
				return taskCntr.GetCalendar(taskNode);
			}
			usedCalendars?.Add(base.doc.GetProjectCalGuid());
			return (CalendarFunctionality)(object)base.doc.GetProjectCal().calInfo;
		}
		if (!fIgnoreFreeform && IsFreeform(assnNode))
		{
			return GetFreeFormCalendar(assnNode);
		}
		if (IsUnAssigned(assnNode))
		{
			if (TaskCntr.IsElapsed(taskNode))
			{
				CalNode calNode2 = calCntr.FindCalNode(taskCntr.GetCalGuid(taskNode));
				if (calNode2 != null)
				{
					usedCalendars?.Add(calNode2.guid);
					return (CalendarFunctionality)(object)calNode2.calInfo;
				}
			}
			if (taskNode != null && taskCntr != null && calCntr != null && HasTaskCalendar(assnNode))
			{
				CalNode calNode3 = calCntr.FindCalNode(taskCntr.GetCalGuid(taskNode));
				if (calNode3 != null)
				{
					usedCalendars?.Add(calNode3.guid);
					return (CalendarFunctionality)(object)calNode3.calInfo;
				}
			}
			Guid projectCalGuid = base.doc.GetProjectCalGuid();
			if (projectCalGuid.Equals(WinConst.s_bad_guid))
			{
				return null;
			}
			return (CalendarFunctionality)(object)calCntr.FindCalNode(projectCalGuid)?.calInfo;
		}
		if (taskNode != null && taskCntr != null && calCntr.doc.ShouldUseTaskCalendars && (TaskCntr.IsElapsed(taskNode) || (HasTaskCalendar(assnNode) && (IgnoreResourceCalendar(assnNode) || assnNode.SysIgnoreResourceCalendar)) || !IsWorkResource(assnNode)))
		{
			CalNode calNode4 = calCntr.FindCalNode(taskCntr.GetCalGuid(taskNode));
			if (calNode4 != null)
			{
				usedCalendars?.Add(calNode4.guid);
				return (CalendarFunctionality)(object)calNode4.calInfo;
			}
		}
		Guid guid = WinConst.s_bad_guid;
		if (taskNode != null)
		{
			guid = taskNode.calGuid;
		}
		Guid guid2 = WinConst.s_bad_guid;
		if (rscNode != null)
		{
			guid2 = rscNode.calGuid;
		}
		CalNode calNode5 = null;
		if (!guid2.Equals(WinConst.s_bad_guid))
		{
			calNode5 = calCntr.FindCalNode(guid2);
		}
		if (calNode5 == null)
		{
			return null;
		}
		usedCalendars?.Add(calNode5.guid);
		if (!calCntr.doc.ShouldUseTaskCalendars || guid.Equals(WinConst.s_bad_guid))
		{
			return (CalendarFunctionality)(object)calNode5.calInfo;
		}
		CalNode calNode6 = calCntr.FindCalNode(guid);
		if (calNode6 == null)
		{
			ULS.SendTraceTag(1647407223u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Task Calendar does not exist. TaskUID=%s, AssnUid = %s.", taskNode.guid, assnNode.guid);
			return (CalendarFunctionality)(object)calNode5.calInfo;
		}
		usedCalendars?.Add(calNode6.guid);
		return (CalendarFunctionality)(object)new AssignmentIntersectedCalendars((CalendarFunctionality)(object)calNode6.calInfo, (CalendarFunctionality)(object)calNode5.calInfo, this, assnNode);
	}

	protected virtual CalCntr GetCalCntr()
	{
		return base.doc.GetCalCntr();
	}

	private CalendarFunctionality GetNaturalAssnTimeMap(AssnNode assnNode)
	{
		CalCntr calCntr = GetCalCntr();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		RscCntr rscCntr = base.doc.GetRscCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		CalNode calNode = null;
		CalNode calNode2 = null;
		if (taskNode != null && taskNode.HasTaskCalendar)
		{
			if (IgnoreResourceCalendar(assnNode) || assnNode.SysIgnoreResourceCalendar)
			{
				calNode = calCntr.FindCalNode(taskCntr.GetCalGuid(taskNode));
				if (calNode != null)
				{
					return (CalendarFunctionality)(object)calNode.calInfo;
				}
			}
			else
			{
				RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
				if (rscNode != null && !rscNode.calGuid.Equals(WinConst.s_bad_guid))
				{
					calNode2 = calCntr.FindCalNode(rscNode.calGuid);
				}
				calNode = calCntr.FindCalNode(taskCntr.GetCalGuid(taskNode));
				if (calNode != null && calNode2 != null)
				{
					return (CalendarFunctionality)(object)new AssignmentIntersectedCalendars((CalendarFunctionality)(object)calNode.calInfo, (CalendarFunctionality)(object)calNode2.calInfo, this, assnNode);
				}
			}
		}
		else
		{
			RscNode rscNode2 = rscCntr.FindRscNode(assnNode.rscGuid);
			if (rscNode2 != null && !rscNode2.calGuid.Equals(WinConst.s_bad_guid))
			{
				calNode2 = calCntr.FindCalNode(rscNode2.calGuid);
			}
			if (calNode2 != null)
			{
				return (CalendarFunctionality)(object)calNode2.calInfo;
			}
		}
		return null;
	}

	internal override DateTime GetNextStartDate(ProjNode projNode, DateTime dtStart, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		AssnNode assnNode = (AssnNode)projNode;
		DateTime s_bad_date = WinConst.s_bad_date;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNodeOut = null;
		AssnNode[] assnsForMaterialRscStrategy = GetAssnsForMaterialRscStrategy(assnNode, out taskNodeOut);
		if (assnsForMaterialRscStrategy != null)
		{
			return taskCntr.AssnDateAlign(taskNodeOut, assnsForMaterialRscStrategy, dtStart, fAlignNext: true);
		}
		CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
		if (calendarFunctionality == null)
		{
			return dtStart;
		}
		s_bad_date = calendarFunctionality.GetNextStartDate(dtStart);
		ContourExceptions actualExceptions = assnNode.actualExceptions;
		if (actualExceptions != null)
		{
			ContourExceptions.AdjustNextStartDateBasedOnExceptions(dtStart, ref s_bad_date, actualExceptions);
		}
		actualExceptions = assnNode.remainingExceptions;
		if (actualExceptions != null)
		{
			ContourExceptions.AdjustNextStartDateBasedOnExceptions(dtStart, ref s_bad_date, actualExceptions);
		}
		return s_bad_date;
	}

	internal override DateTime GetPrevFinishDate(ProjNode projNode, DateTime dtFinish, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		AssnNode assnNode = (AssnNode)projNode;
		DateTime s_bad_date = WinConst.s_bad_date;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNodeOut = null;
		AssnNode[] assnsForMaterialRscStrategy = GetAssnsForMaterialRscStrategy(assnNode, out taskNodeOut);
		if (assnsForMaterialRscStrategy != null)
		{
			return taskCntr.AssnDateAlign(taskNodeOut, assnsForMaterialRscStrategy, dtFinish, fAlignNext: false);
		}
		CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
		if (calendarFunctionality == null)
		{
			return dtFinish;
		}
		s_bad_date = calendarFunctionality.GetPrevFinishDate(dtFinish);
		for (int i = 0; i < 2; i++)
		{
			ContourExceptions contourExceptions = ((i == 0) ? assnNode.actualExceptions : assnNode.remainingExceptions);
			if (contourExceptions != null)
			{
				ContourExceptions.AdjustPreviousFinishDateBasedOnExceptions(dtFinish, ref s_bad_date, contourExceptions);
			}
		}
		return s_bad_date;
	}

	public DateTime DateAlign(AssnNode assnNode, DateTime dt)
	{
		return DateAlign(assnNode, dt, base.doc.IsScheduleFromStart());
	}

	public DateTime DateAlign(AssnNode assnNode, DateTime dt, bool fForward)
	{
		if (!fForward)
		{
			return GetPrevFinishDate(assnNode, dt);
		}
		return GetNextStartDate(assnNode, dt);
	}

	public AssnNode GetAssnNode(Guid guid)
	{
		AssnNode result = null;
		int index = GetIndex(guid);
		if (index != -1)
		{
			result = GetNode(index);
		}
		return result;
	}

	public bool ShouldUseMaterialResourceStrategy(AssnNode assnNode, AssnNode[] taskAssns)
	{
		if (IsSRA(assnNode) || IsResPlan(assnNode))
		{
			return false;
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (IsMaterialResource(assnNode) && taskCntr.HasRealWorkAssn(taskAssns))
		{
			if ((HasTaskCalendar(assnNode) && (IgnoreResourceCalendar(assnNode) || SysIgnoreResourceCalendar(assnNode))) || TaskCntr.IsElapsed(taskNode))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool CreateActualExceptionIfRequired(AssnNode assnNode, DateTime dtStart, DateTime dtEnd, bool fOnlyExc, bool fPreferDefaultDay)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (IsMaterialOrCostResource(assnNode))
		{
			if (assnNode.actualExceptions != null)
			{
				ContourExceptions actualExceptions = assnNode.actualExceptions;
				int num = actualExceptions.FindExceptionIndexAtOrAfter(dtStart);
				if (num != -1 && actualExceptions.ExceptionArray[num].dtStart.Date == dtStart.Date)
				{
					return false;
				}
			}
			if (WorkTimeBetweenEx(assnNode, dtStart, dtEnd, fUseWorkRscAEForMaterialStrategy: false) == RelTime.Zero)
			{
				flag = true;
			}
		}
		else if (ActualWorkTimeBetween(assnNode, dtStart, dtEnd, fRestrict: false) == RelTime.Zero)
		{
			flag = true;
		}
		if (!flag)
		{
			return false;
		}
		if (fPreferDefaultDay && dtEnd == dtStart.AddDays(1.0) && dtStart.TimeOfDay == TimeSpan.Zero)
		{
			DayInfo assignmentDefaultDay = GetAssignmentDefaultDay(assnNode);
			DateTime date = dtStart.Date;
			for (int i = 0; i < assignmentDefaultDay.ShiftCount; i++)
			{
				short shiftStart = assignmentDefaultDay.GetShift(i).ShiftStart;
				short shiftEnd = assignmentDefaultDay.GetShift(i).ShiftEnd;
				bool flag2 = shiftEnd == WinConst.s_mins_per_day;
				ULS.ShipAssertTag(926316139u, ULSCat.msoulscat_PS_ProjectOperations, shiftStart < shiftEnd, "we expect non-zero shifts here");
				if (!flag2)
				{
					CreateActualException(assnNode, date.AddMinutes(shiftStart), date.AddMinutes(shiftEnd), fOnlyExc);
				}
				else
				{
					CreateActualException(assnNode, date.AddMinutes(shiftStart), date.AddDays(1.0), fOnlyExc);
				}
			}
		}
		else
		{
			CreateActualException(assnNode, dtStart, dtEnd, fOnlyExc);
		}
		return true;
	}

	private DayInfo GetAssignmentDefaultDay(AssnNode assnNode)
	{
		if (IsFreeform(assnNode))
		{
			DayInfo defaultDay = GetFreeFormCalendar(assnNode).GetDefaultDay();
			if (defaultDay != null)
			{
				return defaultDay;
			}
		}
		return ((CalendarFunctionality)GetCalCntr().StandardCalendar.calInfo).GetDefaultDay();
	}

	public int CreateActualException(AssnNode assnNode, DateTime dtStart, DateTime dtEnd, bool fOnlyExc)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (assnNode.actualExceptions == null)
		{
			assnNode.actualExceptions = new ContourExceptions();
		}
		assnNode.actualExceptions.AddException(dtStart, dtEnd);
		assnNode.SetDirty(31, fset: true);
		if (fOnlyExc)
		{
			return num;
		}
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		if ((assnNode.dtStart <= dtStart && dtStart < assnNode.dtStop) || (assnNode.dtStart < dtEnd && dtEnd <= assnNode.dtStop))
		{
			DateTime dateTime = CommonFunc.Max(dtStart, assnNode.dtStart);
			DateTime dateTime2 = CommonFunc.Min(dtEnd, assnNode.dtStop);
			if (dateTime2 > dateTime && (actualWorkContour != null || actualOvtWorkContour != null))
			{
				RelTime val = ((!(dateTime <= assnNode.dtStart)) ? ActualWorkTimeBetween(assnNode, assnNode.dtStart, dateTime, fRestrict: false) : RelTime.Zero);
				RelTime timeEnd = val + new RelTime(dateTime2 - dateTime);
				actualWorkContour?.InsertValue(val, timeEnd, 0.0, (ContourSegmentFlags)0);
				actualOvtWorkContour?.InsertValue(val, timeEnd, 0.0, (ContourSegmentFlags)0);
			}
		}
		else if (dtEnd <= assnNode.dtStart)
		{
			DateTime dtStart2 = assnNode.dtStart;
			RelTime timeEnd2 = new RelTime(dtEnd - dtStart) + WorkTimeBetweenEx(assnNode, dtEnd, assnNode.dtStart, fUseWorkRscAEForMaterialStrategy: false);
			if (HasStarted(assnNode))
			{
				assnNode.dtStart = dtStart;
				assnNode.dtActualStart = dtStart;
				if (assnNode.wrkActualOvt != 0.0)
				{
					actualOvtWorkContour?.InsertValue(RelTime.Zero, timeEnd2, 0.0, (ContourSegmentFlags)0);
				}
				actualWorkContour?.InsertValue(RelTime.Zero, timeEnd2, 0.0, (ContourSegmentFlags)0);
			}
			else
			{
				assnNode.dtStop = assnNode.dtStart;
				assnNode.dtResume = assnNode.dtStart;
				assnNode.dtActualStart = dtStart;
				assnNode.dtStart = dtStart;
				if (actualWorkContour == null)
				{
					num = CreateActContourFromActWork(assnNode);
					if (num != 0)
					{
						return num;
					}
					actualWorkContour = assnNode.actualWorkContour;
				}
				actualWorkContour?.InsertValue(RelTime.Zero, timeEnd2, 0.0, (ContourSegmentFlags)0);
				SetActualStartDate(assnNode, dtStart);
			}
			TaskCntr taskCntr = base.doc.GetTaskCntr();
			TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
			if (assnNode.dtStart < dtStart2 && TaskCntr.GetStart(taskNode) > assnNode.dtStart && !IsFreeform(assnNode))
			{
				num = taskCntr.SetStart(taskNode, assnNode.dtStart);
			}
		}
		return num;
	}

	public int ClearActualExceptions(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		int result = 0;
		if (assnNode.actualExceptions != null)
		{
			if (IsMaterialResource(assnNode))
			{
				RemoveExceptionsBetween(assnNode, dtStart, dtEnd);
			}
			else if (assnNode.taskGuid != Guid.Empty)
			{
				TaskCntr taskCntr = base.doc.GetTaskCntr();
				TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
				AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
				if (!taskCntr.HasRealMaterialAssn(taskAssignments))
				{
					RemoveExceptionsBetween(assnNode, dtStart, dtEnd);
				}
			}
		}
		return result;
	}

	private void RemoveExceptionsBetween(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		assnNode.actualExceptions.RemoveExceptionsBetween(dtStart, dtEnd);
		assnNode.SetDirty(31, fset: true);
	}

	public RelTime CalendarWorkTimeBetween(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (dtStart >= dtEnd)
		{
			return WinConst.s_zero_duration;
		}
		CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
		if (calendarFunctionality == null)
		{
			return WinConst.s_zero_duration;
		}
		return calendarFunctionality.WorkTimeBetween(dtStart, dtEnd);
	}

	internal override RelTime WorkTimeBetween(ProjNode projNode, DateTime dtStart, DateTime dtEnd, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		AssnNode assnNode = (AssnNode)projNode;
		WorkTimeBetweenCacheKey key = null;
		RelTime value;
		if (UseWorkTimeBetweenCache)
		{
			key = new WorkTimeBetweenCacheKey(dtStart, dtEnd);
			if (!assnNode.guid.Equals(WorkTimeBetweenCacheAssignmentId))
			{
				WorkTimeBetweenCache.Clear();
				WorkTimeBetweenCacheAssignmentId = assnNode.guid;
			}
			else if (WorkTimeBetweenCache.TryGetValue(key, out value))
			{
				return value;
			}
		}
		if (!IsFreeform(assnNode))
		{
			value = ((!GetWorkSpanFromAssnsCache(assnNode, dtStart, dtEnd, out var workTime)) ? WorkTimeBetweenEx(assnNode, dtStart, dtEnd, fUseWorkRscAEForMaterialStrategy: true) : workTime);
		}
		else
		{
			CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
			value = ((calendarFunctionality != null) ? calendarFunctionality.WorkTimeBetween(dtStart, dtEnd) : WinConst.s_zero_duration);
		}
		if (UseWorkTimeBetweenCache)
		{
			WorkTimeBetweenCache[key] = value;
		}
		return value;
	}

	public RelTime WorkTimeBetweenEx(AssnNode assnNode, DateTime dtStart, DateTime dtEnd, bool fUseWorkRscAEForMaterialStrategy)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		TaskNode taskNodeOut;
		AssnNode[] assnsForMaterialRscStrategy = GetAssnsForMaterialRscStrategy(assnNode, out taskNodeOut);
		if (assnsForMaterialRscStrategy != null)
		{
			ULS.ShipAssertTag(926316140u, ULSCat.msoulscat_PS_ProjectOperations, taskNodeOut != null);
			return GetWorkSpanFromAssns(taskNodeOut, assnsForMaterialRscStrategy, dtStart, dtEnd, fSkipMaterialRsc: true, fUseWorkRscAEForMaterialStrategy);
		}
		RelTime val = RelTime.op_Implicit(0);
		RelTime val2 = CalendarWorkTimeBetween(assnNode, dtStart, dtEnd);
		RelTime val3 = ContourExceptions.ExceptionWorkTimeBetween(assnNode.remainingExceptions, dtStart, dtEnd);
		if (val2 == RelTime.op_Implicit(0))
		{
			val = val3;
		}
		else if (val3 == RelTime.op_Implicit(0))
		{
			val = val2;
		}
		else
		{
			val = val2 + val3;
			ContourExceptions remainingExceptions = assnNode.remainingExceptions;
			ULS.ShipAssertTag(926316141u, ULSCat.msoulscat_PS_ProjectOperations, remainingExceptions != null, "Remaining Exceptions can't be NULL if ExceptionWorkTime between just returned a value");
			CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
			if (calendarFunctionality != null)
			{
				RelTime val4 = ContourExceptions.CalendarTimeInExceptionTime(dtStart, dtEnd, calendarFunctionality, remainingExceptions);
				val -= val4;
			}
		}
		return val;
	}

	public RelTime ActualWorkTimeBetween(AssnNode assnNode, DateTime dtStart, DateTime dtFinish, bool fRestrict)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = null;
		if (fRestrict)
		{
			if (!assnNode.HasStarted())
			{
				return WinConst.s_zero_duration;
			}
			if (dtStart < assnNode.dtActualStart)
			{
				dtStart = assnNode.dtActualStart;
			}
			if (dtFinish > assnNode.dtStop)
			{
				dtFinish = assnNode.dtStop;
			}
		}
		if (dtStart >= dtFinish)
		{
			return WinConst.s_zero_duration;
		}
		if (IsMaterialResource(assnNode))
		{
			taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
			if (taskNode == null)
			{
				return WorkTimeBetween(assnNode, dtStart, dtFinish);
			}
			AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
			if (taskAssignments == null || taskCntr.HasRealWorkAssn(taskAssignments))
			{
				return WorkTimeBetween(assnNode, dtStart, dtFinish);
			}
		}
		int num = RelTime.op_Implicit(WorkTimeBetween(assnNode, dtStart, dtFinish));
		int num2 = RelTime.op_Implicit(ContourExceptions.ExceptionWorkTimeBetween(assnNode.actualExceptions, dtStart, dtFinish));
		if (num == 0)
		{
			return RelTime.op_Implicit(num2);
		}
		if (num2 == 0)
		{
			return RelTime.op_Implicit(num);
		}
		num += num2;
		int i = assnNode.actualExceptions.FindExceptionIndexAtOrAfter(dtStart);
		if (i == -1)
		{
			return RelTime.op_Implicit(num);
		}
		for (; i < assnNode.actualExceptions.NumExceptions; i++)
		{
			SimpleDateTimeException ex = assnNode.actualExceptions.ExceptionArray[i];
			if (ex.dtStart >= dtFinish)
			{
				break;
			}
			DateTime dtStart2 = ((ex.dtStart < dtStart) ? dtStart : ex.dtStart);
			DateTime dtEnd = ((ex.dtFinish > dtFinish) ? dtFinish : ex.dtFinish);
			num = RelTime.op_Implicit(RelTime.op_Implicit(num) - WorkTimeBetween(assnNode, dtStart2, dtEnd));
		}
		return RelTime.op_Implicit(num);
	}

	public RelTime RemainingWorkTimeBetween(AssnNode assnNode, DateTime dtStart, DateTime dtFinish, bool fRestrict)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime = (assnNode.HasStarted() ? assnNode.dtResume : assnNode.dtStart);
		DateTime dtFinish2 = assnNode.dtFinish;
		if (fRestrict && dtStart < dateTime)
		{
			dtStart = dateTime;
		}
		if (fRestrict && dtFinish > dtFinish2)
		{
			dtFinish = dtFinish2;
		}
		return WorkTimeBetween(assnNode, dtStart, dtFinish);
	}

	public RelTime GetDurFromActualStart(AssnNode assnNode, DateTime dt)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		RelTime result = WinConst.s_zero_duration;
		DateTime actualContourStartDate = GetActualContourStartDate(assnNode);
		if (dt > actualContourStartDate)
		{
			result = ActualWorkTimeBetween(assnNode, actualContourStartDate, dt, fRestrict: false);
		}
		return result;
	}

	public RelTime GetDurFromRemainingStart(AssnNode assnNode, DateTime dt)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		RelTime result = WinConst.s_zero_duration;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		if (dt > remainderStartDate)
		{
			result = WorkTimeBetween(assnNode, remainderStartDate, dt);
		}
		return result;
	}

	public static RelTime GetSpan(AssnNode assnNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = WinConst.s_zero_duration;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		if (remainingWorkContour != null)
		{
			val = remainingWorkContour.TotalDuration;
		}
		if (actualWorkContour != null)
		{
			val += actualWorkContour.TotalDuration;
		}
		if (actualOvtWorkContour != null)
		{
			val += actualOvtWorkContour.TotalDuration;
		}
		return val;
	}

	public int SetContourActualStartDate(AssnNode assnNode, TaskCntr taskCntr, TaskNode taskNode, DateTime dtStart)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (CommonFunc.IsBadDate(dtStart))
		{
			return 134217736;
		}
		dtStart = GetNextStartDate(assnNode, dtStart);
		if (HasStarted(assnNode))
		{
			if (dtStart < assnNode.dtActualStart)
			{
				RelTime val = WorkTimeBetween(assnNode, dtStart, assnNode.dtActualStart);
				assnNode.actualWorkContour?.InsertValue(RelTime.op_Implicit(0), val, 0.0, (ContourSegmentFlags)0);
				if (assnNode.wrkActualOvt != 0.0)
				{
					CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
					actualOvtWorkContour.InsertValue(RelTime.op_Implicit(0), val, 0.0, (ContourSegmentFlags)0);
				}
				assnNode.dtActualStart = dtStart;
				assnNode.dtStart = dtStart;
				RelTime levelingDelay = assnNode.levelingDelay;
				RelTime durDelay = assnNode.durDelay;
				if (val != WinConst.s_zero_duration && levelingDelay != WinConst.s_zero_duration)
				{
					if (levelingDelay > val)
					{
						assnNode.levelingDelay = levelingDelay - val;
						val = WinConst.s_zero_duration;
					}
					else
					{
						val -= levelingDelay;
						assnNode.levelingDelay = WinConst.s_zero_duration;
					}
				}
				if (val != WinConst.s_zero_duration && durDelay != WinConst.s_zero_duration)
				{
					if (durDelay > val)
					{
						assnNode.durDelay -= val;
						val = WinConst.s_zero_duration;
					}
					else
					{
						val -= durDelay;
						assnNode.durDelay = WinConst.s_zero_duration;
					}
				}
			}
			else if (dtStart > assnNode.dtActualStart)
			{
				result = 134234120;
			}
		}
		else
		{
			assnNode.dtActualStart = dtStart;
			assnNode.dtStart = dtStart;
			assnNode.dtStop = dtStart;
			assnNode.dtResume = dtStart;
		}
		DateTime dateStart;
		if (taskNode.fFreeform)
		{
			CalendarFunctionality calendar = taskCntr.GetCalendar(taskNode);
			dateStart = calendar.GetDateStart(dtStart, assnNode.durDelay);
		}
		else
		{
			dateStart = GetDateStart(assnNode, dtStart, assnNode.durDelay);
		}
		if (CommonFunc.IsBadDate(taskNode.dtActualStart) || taskNode.dtActualStart > dateStart)
		{
			taskCntr.SetActualStartFromAssn(taskNode, assnNode, dateStart, fUseAssnDelay: false);
		}
		return result;
	}

	private int RescheduleRemainingWorkAfter(AssnNode assnNode, DateTime dtAfter)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!HasStarted(assnNode))
		{
			return 134234112;
		}
		if (HasFinished(assnNode) || assnNode.wrkRemaining == 0.0)
		{
			return result;
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork cturWork = new CturWork();
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		dtAfter = GetNextStartDate(assnNode, dtAfter);
		RelTime val = ((!(remainderStartDate < dtAfter)) ? WinConst.s_zero_duration : RemainingWorkTimeBetween(assnNode, remainderStartDate, dtAfter, fRestrict: false));
		if (val == WinConst.s_zero_duration)
		{
			return result;
		}
		cturWork.CutSpanToContour(remainingWorkContour, WinConst.s_zero_duration, val, fZeroOK: false);
		assnNode.dtResume = dtAfter;
		double totalValue = remainingWorkContour.TotalValue;
		if ((IsPureFixedDuration(assnNode) || IsFreeform(assnNode)) && totalValue != 0.0)
		{
			if (remainingWorkContour.TotalDuration != WinConst.s_zero_duration)
			{
				remainingWorkContour.ScaleLoadVSNewWork(totalValue + cturWork.TotalValue);
			}
			else
			{
				remainingWorkContour.SetContourLoadByValue(remainingWorkContour.Type, assnNode.units, totalValue + cturWork.TotalValue, fFixedMaterialUnits: false);
			}
		}
		else if (!IsMaterialResource(assnNode))
		{
			IncreaseRemainingWork(assnNode, cturWork.TotalValue);
		}
		else
		{
			remainingWorkContour.PasteContour(cturWork, remainingWorkContour.TotalDuration);
		}
		RecomputeAssnFromRemainingContour(assnNode);
		if (actualWorkContour == null)
		{
			return 134234112;
		}
		RelTime val2 = WorkTimeBetween(assnNode, assnNode.dtStop, dtAfter);
		RelTime totalDuration = actualWorkContour.TotalDuration;
		actualWorkContour.SetValueBetween(totalDuration, totalDuration + val2, 0.0);
		if (assnNode.wrkActualOvt != 0.0)
		{
			CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
			if (actualOvtWorkContour == null)
			{
				return 134234112;
			}
			totalDuration = actualOvtWorkContour.TotalDuration;
			actualOvtWorkContour.SetValueBetween(totalDuration, totalDuration + val2, 0.0);
		}
		DateTime dateEnd = GetDateEnd(assnNode, assnNode.dtStart, actualWorkContour.TotalDuration);
		DateTime nextStartDate = GetNextStartDate(assnNode, dateEnd);
		DateTime dateEnd2 = GetDateEnd(assnNode, nextStartDate, remainingWorkContour.TotalDuration);
		assnNode.dtStop = dateEnd;
		assnNode.dtResume = nextStartDate;
		assnNode.dtFinish = dateEnd2;
		return result;
	}

	private int AssnPushesTaskEarlier(AssnNode assnNode, TaskCntr taskCntr, TaskNode taskNode, DateTime dtNewStart)
	{
		int result = 0;
		taskCntr.ForceNewStart(taskNode, dtNewStart);
		return result;
	}

	private int AssnPushesTaskLater(AssnNode assnNode, TaskCntr taskCntr, TaskNode taskNode, DateTime dtNewFinish)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		bool flag = base.doc.IsScheduleFromStart();
		DateTime finish = TaskCntr.GetFinish(taskNode);
		if (flag)
		{
			taskCntr.ForceNewFinish(taskNode, assnNode, dtNewFinish, fExt: true);
		}
		else
		{
			AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
			int num = 0;
			int num2 = 0;
			if (taskAssignments != null)
			{
				num = taskAssignments.Length;
			}
			taskCntr.ForceNewFinish(taskNode, assnNode, dtNewFinish, fExt: true);
			assnNode.durDelay += WorkTimeBetween(assnNode, dtNewFinish, finish);
			RecomputeAssnFromDelay(assnNode);
			for (num2 = 0; num2 < num; num2++)
			{
				AssnNode assnNode2 = taskAssignments[num2];
				if (!HasStarted(assnNode2))
				{
					assnNode2.dtFinish = dtNewFinish;
					RecomputeAssnFromFinishDate(assnNode2);
				}
			}
		}
		return result;
	}

	public int AdjustWorkForMaxUnits(AssnNode assnNode)
	{
		int num = 0;
		num = RecomputeUnits(assnNode);
		if (assnNode.units >= 600000000000.0)
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			if (remainingWorkContour != null)
			{
				assnNode.wrkRemaining = remainingWorkContour.TotalValue + assnNode.wrkRemainingOvt;
				assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
				num = RecomputeUnits(assnNode);
			}
		}
		return num;
	}

	private static int CreateActContourFromActWork(AssnNode assnNode)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork cturWork = new CturWork();
		RelTime val = WinConst.s_zero_duration;
		if (cturWork == null)
		{
			return 134217735;
		}
		if (HasStarted(assnNode))
		{
			DateTime dtStop = assnNode.dtStop;
			if (CommonFunc.IsBadDate(dtStop))
			{
				dtStop = assnNode.dtFinish;
			}
			val = CommonFunc.ComputeDuration(assnNode.wrkActual, assnNode.units);
		}
		if (val > RelTime.op_Implicit(0) && val < WinConst.s_max_duration)
		{
			cturWork.SetValueBetween(RelTime.op_Implicit(0), val, PeekRegularActualWork(assnNode));
		}
		assnNode.actualWorkContour = cturWork;
		return result;
	}

	private static int CreateActOvtContourFromActOvtWork(AssnNode assnNode)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork cturWork = new CturWork();
		RelTime val = WinConst.s_zero_duration;
		if (cturWork == null)
		{
			return 134217735;
		}
		if (HasStarted(assnNode) && assnNode.wrkActualOvt > 0.0)
		{
			DateTime dtStop = assnNode.dtStop;
			if (CommonFunc.IsBadDate(dtStop))
			{
				dtStop = assnNode.dtFinish;
			}
			val = CommonFunc.ComputeDuration(assnNode.wrkActualOvt, assnNode.units);
		}
		if (val > RelTime.op_Implicit(0))
		{
			cturWork.SetValueBetween(RelTime.op_Implicit(0), val, assnNode.wrkActualOvt);
		}
		assnNode.actualOvtWorkContour = cturWork;
		return result;
	}

	private int RemainingWorkSpansTaskDur(AssnNode assnNode, double wrk, TaskNode taskNode)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		double num = assnNode.units;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		DateTime s_bad_date = WinConst.s_bad_date;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		base.doc.GetTaskCntr();
		if (remainingWorkContour == null || (remainingWorkContour != null && remainingWorkContour.TotalValue == 0.0))
		{
			CreateRemainingWorkContour(assnNode, fForLoad: false);
			remainingWorkContour = assnNode.remainingWorkContour;
		}
		if (num == 0.0)
		{
			num = 10000.0;
		}
		s_bad_date = ((!TaskCntr.IsInProgressTask(taskNode) || CommonFunc.IsBadDate(taskNode.dtResume)) ? TaskCntr.GetStart(taskNode) : taskNode.dtResume);
		if (s_bad_date > TaskCntr.GetFinish(taskNode) || s_bad_date < TaskCntr.GetStart(taskNode))
		{
			throw new ArgumentException("assert - resume_computation error");
		}
		s_zero_duration = WorkTimeBetween(assnNode, s_bad_date, TaskCntr.GetFinish(taskNode));
		if (s_zero_duration > RelTime.op_Implicit(0))
		{
			remainingWorkContour.SetContourValueBySpan(remainingWorkContour.Type, wrk, s_zero_duration);
			RecomputeAssnFromRemainingContour(assnNode);
			RecomputeUnits(assnNode);
		}
		else
		{
			if (IsFixedMaterialUnits(assnNode))
			{
				s_zero_duration = RelTime.FromMinutes(base.doc.minsPerDay);
				remainingWorkContour.SetContourValueBySpan(remainingWorkContour.Type, wrk, s_zero_duration);
			}
			else
			{
				remainingWorkContour.SetContourLoadByValue(remainingWorkContour.Type, num, wrk, fFixedMaterialUnits: false);
				RecomputeUnits(assnNode);
			}
			RecomputeAssnFromRemainingContour(assnNode);
		}
		if (assnNode.wrkRemaining > 0.0)
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		RecomputeStopDate(assnNode);
		return result;
	}

	protected int NormalizeContour(AssnNode assnNode)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CturWork cturWork = assnNode.actualWorkContour;
		CturWork cturWork2 = assnNode.actualOvtWorkContour;
		bool flag = base.doc.IsScheduleFromStart();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (IsFreeform(assnNode))
		{
			return result;
		}
		if (assnNode.wrkRemaining == 0.0 && PeekRegularActualWork(assnNode) > 0.0 && assnNode.wrkActualOvt == 0.0)
		{
			cturWork.TrimTrailingZero();
		}
		if (cturWork != null && cturWork2 != null)
		{
			RelTime totalDuration = cturWork.TotalDuration;
			RelTime totalDuration2 = cturWork2.TotalDuration;
			if (totalDuration < totalDuration2)
			{
				cturWork.InsertValue(totalDuration, totalDuration2, 0.0, (ContourSegmentFlags)0);
				RecomputeAssnFromActualContour(assnNode);
			}
			else if (totalDuration > totalDuration2)
			{
				if (cturWork.TotalValue == 0.0 && cturWork2.TotalValue > 0.0)
				{
					cturWork = new CturWork();
					cturWork.InsertValue(RelTime.op_Implicit(0), totalDuration2, 0.0, (ContourSegmentFlags)0);
					assnNode.actualWorkContour = cturWork;
					RecomputeAssnFromActualContour(assnNode);
				}
				else
				{
					cturWork2.InsertValue(totalDuration2, totalDuration, 0.0, (ContourSegmentFlags)0);
					RecomputeAssnFromActualOvtContour(assnNode);
				}
			}
		}
		if (assnNode.wrkActualOvt == 0.0 && cturWork2 != null)
		{
			cturWork2 = (assnNode.actualOvtWorkContour = null);
			RecomputeAssnFromActualOvtContour(assnNode);
		}
		if (assnNode.wrkActual == 0.0)
		{
			if (cturWork != null)
			{
				cturWork = (assnNode.actualWorkContour = null);
			}
			RecomputeAssnFromActualContour(assnNode);
			if (!CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
			}
			if (assnNode.durDelay != WinConst.s_zero_duration && taskNode != null)
			{
				if (TaskCntr.GetStart(taskNode) < assnNode.dtStart)
				{
					assnNode.durDelay = WorkTimeBetween(assnNode, TaskCntr.GetStart(taskNode), assnNode.dtStart);
				}
				else
				{
					assnNode.durDelay = WinConst.s_zero_duration;
					RecomputeAssnFromDelay(assnNode);
				}
			}
		}
		LimitActualExceptions(assnNode);
		if (remainingWorkContour != null)
		{
			if (flag)
			{
				if (remainingWorkContour.TrimTrailingZero() != WinConst.s_zero_duration)
				{
					RecomputeAssnFromRemainingContour(assnNode);
				}
				if (!HasStarted(assnNode))
				{
					RelTime val = remainingWorkContour.TrimInitialZero();
					if (val != WinConst.s_zero_duration)
					{
						RecomputeAssnFromRemainingContour(assnNode);
						assnNode.durDelay = val;
						RecomputeAssnFromDelay(assnNode);
					}
				}
			}
			else if (cturWork != null)
			{
				if (!HasStarted(assnNode) && cturWork.TrimInitialZero() != WinConst.s_zero_duration)
				{
					RecomputeAssnFromRemainingContour(assnNode);
				}
				RelTime zero = RelTime.Zero;
				if (cturWork2 == null || cturWork2.TotalDuration == WinConst.s_zero_duration)
				{
					cturWork.TrimTrailingZero();
				}
				if (zero != WinConst.s_zero_duration)
				{
					RecomputeAssnFromRemainingContour(assnNode);
				}
			}
		}
		remainingWorkContour?.Compact();
		cturWork?.Compact();
		cturWork2?.Compact();
		return result;
	}

	public RelTime GetActualDuration(AssnNode assnNode, bool fIncludingSplits = true)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime = assnNode.dtActualFinish;
		if (CommonFunc.IsBadDate(dateTime))
		{
			dateTime = assnNode.dtStop;
		}
		if (CommonFunc.IsBadDate(dateTime))
		{
			return RelTime.Zero;
		}
		if (fIncludingSplits)
		{
			return ActualWorkTimeBetween(assnNode, assnNode.dtActualStart, dateTime, fRestrict: true);
		}
		RelTime timeEnd = ActualWorkTimeBetween(assnNode, assnNode.dtActualStart, dateTime, fRestrict: true);
		CturWork actualWorkContour = assnNode.actualWorkContour;
		return actualWorkContour.GetNonZeroValueDurBetween(RelTime.op_Implicit(0), timeEnd);
	}

	public RelTime GetRemainingDuration(AssnNode assnNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		RelTime s_zero_duration = WinConst.s_zero_duration;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		DateTime dateTime = assnNode.dtResume;
		if (CommonFunc.IsBadDate(dateTime))
		{
			dateTime = assnNode.dtStart;
		}
		if (!Int64ContourEx.IsNullOrEmpty(remainingWorkContour))
		{
			s_zero_duration = RemainingWorkTimeBetween(assnNode, dateTime, assnNode.dtFinish, fRestrict: true);
			return remainingWorkContour.GetNonZeroValueDurBetween(WinConst.s_zero_duration, s_zero_duration);
		}
		return RemainingWorkTimeBetween(assnNode, dateTime, assnNode.dtFinish, fRestrict: true);
	}

	public double GetRemainingOvtWorkRate(AssnNode assnNode)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		RelTime val = RelTime.op_Implicit(0);
		if (assnNode.wrkRemainingOvt == 0.0)
		{
			return 0.0;
		}
		return CommonFunc.ComputeUnits(duration: remainingWorkContour?.GetNonZeroValueDur() ?? WorkTimeBetween(assnNode, GetRemainderStartDate(assnNode), assnNode.dtFinish), wrk: assnNode.wrkRemainingOvt, relativeDuration: true);
	}

	public static DateTime GetActualContourStartDate(AssnNode assnNode)
	{
		return assnNode.dtActualStart;
	}

	public DateTime ComputeActualWorkEnd(AssnNode assnNode, double wrk)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		DateTime s_bad_date = WinConst.s_bad_date;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		RelTime s_zero_duration2 = WinConst.s_zero_duration;
		if (wrk == 0.0)
		{
			return assnNode.dtStart;
		}
		if (assnNode.wrkActual == wrk)
		{
			return assnNode.dtStop;
		}
		if (assnNode.wrkActual < wrk)
		{
			throw new ArgumentException("assert - wrkActual must be <= wrk");
		}
		if (assnNode.wrkActualOvt == 0.0)
		{
			if (actualWorkContour == null)
			{
				throw new ArgumentException("assert - hawdtb must be non-null");
			}
			s_zero_duration = actualWorkContour.GetDurEndAtValue(RelTime.op_Implicit(0), wrk);
			return GetDateEnd(assnNode, assnNode.dtStart, s_zero_duration);
		}
		if (actualWorkContour == null || actualOvtWorkContour == null)
		{
			throw new ArgumentException("assert - must be non-null");
		}
		RelTime val = WinConst.s_zero_duration;
		RelTime totalDuration = actualWorkContour.TotalDuration;
		RelTime totalDuration2 = actualOvtWorkContour.TotalDuration;
		s_zero_duration = ((!(totalDuration > totalDuration2)) ? totalDuration2 : totalDuration);
		while (!(s_zero_duration - val < RelTime.op_Implicit(2)))
		{
			RelTime val2 = (val + s_zero_duration) / 2;
			double valueBetween = actualWorkContour.GetValueBetween(RelTime.op_Implicit(0), val2, s_zero_duration2);
			valueBetween += actualOvtWorkContour.GetValueBetween(RelTime.op_Implicit(0), val2, s_zero_duration2);
			if (valueBetween >= wrk)
			{
				s_zero_duration = val2;
			}
			else
			{
				val = val2;
			}
		}
		if (s_zero_duration == RelTime.op_Implicit(0) && wrk > 0.0)
		{
			throw new ArgumentException("assert - big time error");
		}
		return GetDateEnd(assnNode, assnNode.dtStart, s_zero_duration);
	}

	public DateTime ComputeRemainingWorkEnd(AssnNode assnNode, double wrk)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		DateTime s_bad_date = WinConst.s_bad_date;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		if (CommonFunc.IsBadWork(wrk) || wrk == 0.0)
		{
			return remainderStartDate;
		}
		if (assnNode.wrkRemaining == wrk)
		{
			return assnNode.dtFinish;
		}
		if (assnNode.wrkRemaining < wrk || PeekRegularRemainingWork(assnNode) == 0.0)
		{
			return WinConst.s_bad_date;
		}
		RelTime durEndAtValue;
		if (assnNode.wrkRemainingOvt == 0.0)
		{
			if (remainingWorkContour != null)
			{
				if (remainingWorkContour.TotalValue < wrk)
				{
					throw new ArgumentException("assert - not enough work in the contour");
				}
				durEndAtValue = remainingWorkContour.GetDurEndAtValue(RelTime.op_Implicit(0), wrk);
				return GetDateEnd(assnNode, remainderStartDate, durEndAtValue);
			}
			throw new ArgumentException("assert - null remaining contour");
		}
		double remainingOvtWorkRate = GetRemainingOvtWorkRate(assnNode);
		RelTime val = RelTime.op_Implicit(0);
		durEndAtValue = remainingWorkContour.TotalDuration;
		while (!(durEndAtValue - val < RelTime.op_Implicit(2)))
		{
			RelTime val2 = (val + durEndAtValue) / 2;
			double valueBetween = remainingWorkContour.GetValueBetween(RelTime.op_Implicit(0), val2, WinConst.s_zero_duration);
			RelTime nonZeroValueDurBetween = remainingWorkContour.GetNonZeroValueDurBetween(RelTime.op_Implicit(0), val2);
			double num = CommonFunc.ComputeWork(nonZeroValueDurBetween, remainingOvtWorkRate);
			valueBetween += num;
			if (valueBetween >= wrk)
			{
				durEndAtValue = val2;
			}
			else
			{
				val = val2;
			}
		}
		return GetDateEnd(assnNode, remainderStartDate, durEndAtValue);
	}

	private DateTime GetActualStopDateFromAssn(TaskNode taskNode, AssnNode[] taskAssns, bool fSkipMaterialRsc, ref double dblScale)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (fSkipMaterialRsc)
		{
			dblScale = 1.0;
			if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
			{
				return TaskCntr.GetFinish(taskNode);
			}
			if (TaskCntr.CanRollupAssn(taskNode) && taskAssns.Length > 1)
			{
				return taskCntr.GetWorkDate(taskNode, taskNode.wrkActual, taskAssns, !fSkipMaterialRsc);
			}
		}
		else
		{
			dblScale = 0.0;
			if (TaskCntr.CanRollupAssn(taskNode))
			{
				RelTime val = RelTime.Zero;
				RelTime val2 = RelTime.Zero;
				foreach (AssnNode assnNode in taskAssns)
				{
					ULS.ShipAssertTag(926316142u, ULSCat.msoulscat_PS_ProjectOperations, IsMaterialOrCostResource(assnNode));
					if (assnNode.actualWorkContour != null)
					{
						RelTime timeEnd = ActualWorkTimeBetween(assnNode, WinConst.s_min_date, WinConst.s_max_date, fRestrict: true);
						val += assnNode.actualWorkContour.GetNonZeroValueDurBetween(RelTime.Zero, timeEnd);
					}
					if (assnNode.remainingWorkContour != null)
					{
						RelTime timeEnd2 = RemainingWorkTimeBetween(assnNode, WinConst.s_min_date, WinConst.s_max_date, fRestrict: true);
						val2 += assnNode.remainingWorkContour.GetNonZeroValueDurBetween(RelTime.Zero, timeEnd2);
					}
				}
				val2 += val;
				if (!((RelTime)(ref val2)).IsZero)
				{
					dblScale = (double)val.Units / (double)val2.Units;
				}
				return WinConst.s_bad_date;
			}
		}
		if (HasStarted(taskAssns[0]))
		{
			return taskAssns[0].dtStop;
		}
		if (TaskCntr.IsFixedDuration(taskNode))
		{
			return taskNode.dtActualStart;
		}
		return taskAssns[0].dtStart;
	}

	private DateTime GetActualWorkDate(TaskNode taskNode, AssnNode[] taskAssns, bool fSkipMaterialRsc, ref double dblScale)
	{
		base.doc.GetTaskCntr();
		if (taskAssns.Length == 0)
		{
			if (!CommonFunc.IsBadDate(taskNode.dtResume))
			{
				return taskNode.dtResume;
			}
			return TaskCntr.GetFinish(taskNode);
		}
		if (TaskCntr.IsFixedDuration(taskNode) && !CommonFunc.IsBadDate(taskNode.dtActualFinish))
		{
			return taskNode.dtActualFinish;
		}
		return GetActualStopDateFromAssn(taskNode, taskAssns, fSkipMaterialRsc, ref dblScale);
	}

	public RelTime ComputeActualSpanOfAssns(TaskNode taskNode, AssnNode[] taskAssns)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		double dblScale = 1.0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		bool fSkipMaterialRsc = !taskCntr.HasRealAssn(taskAssns) || taskCntr.HasRealWorkAssn(taskAssns);
		DateTime actualWorkDate = GetActualWorkDate(taskNode, taskAssns, fSkipMaterialRsc, ref dblScale);
		DateTime dtStart = ((TaskCntr.IsFixedDuration(taskNode) && !CommonFunc.IsBadDate(taskNode.dtActualFinish)) ? taskNode.dtActualStart : TaskCntr.GetStart(taskNode));
		return ComputeWorkSpanFromAssns(taskNode, dtStart, actualWorkDate, taskAssns, fSkipMaterialRsc, dblScale);
	}

	public RelTime ComputeRemainingSpanOfAssns(TaskNode taskNode, AssnNode[] taskAssns)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		RelTime result = WinConst.s_zero_duration;
		double dblScale = 1.0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		bool flag = !taskCntr.HasRealAssn(taskAssns) || taskCntr.HasRealWorkAssn(taskAssns);
		DateTime actualWorkDate = GetActualWorkDate(taskNode, taskAssns, flag, ref dblScale);
		if (actualWorkDate < TaskCntr.GetFinish(taskNode))
		{
			if (taskAssns.Length == 1)
			{
				result = ComputeRemainingWorkSpan(taskAssns[0]);
			}
			else
			{
				double dblScale2 = 1.0;
				if (!flag)
				{
					dblScale2 = 1.0 - dblScale;
				}
				result = ComputeWorkSpanFromAssns(taskNode, actualWorkDate, TaskCntr.GetFinish(taskNode), taskAssns, flag, dblScale2);
			}
		}
		return result;
	}

	public static RelTime ComputeRemainingWorkSpan(AssnNode assnNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		RelTime result = WinConst.s_zero_duration;
		if (assnNode.remainingWorkContour == null)
		{
			if (assnNode.wrkActual != 0.0 && assnNode.units != 0.0)
			{
				result = CommonFunc.ComputeDuration(assnNode.wrkRemaining, assnNode.units);
			}
		}
		else
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			result = remainingWorkContour.GetNonZeroValueDur();
		}
		return result;
	}

	public DateTime GetRemainderStartDate(AssnNode assnNode)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime;
		if (assnNode.HasStarted())
		{
			dateTime = assnNode.dtResume;
			if (CommonFunc.IsBadDate(assnNode.dtResume))
			{
				CturWork actualWorkContour = assnNode.actualWorkContour;
				if (assnNode.actualWorkContour == null)
				{
					CreateActContourFromActWork(assnNode);
				}
				dateTime = GetDateEnd(assnNode, GetActualContourStartDate(assnNode), actualWorkContour?.TotalDuration ?? RelTime.Zero);
			}
			if (dateTime > assnNode.dtFinish)
			{
				dateTime = assnNode.dtFinish;
			}
		}
		else
		{
			dateTime = assnNode.dtStart;
		}
		return dateTime;
	}

	internal int RecomputeSpan(AssnNode assnNode)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (assnNode.remainingWorkContour == null)
		{
			assnNode.remainingWorkContour = new CturWork();
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		RelTime s_zero_duration2 = WinConst.s_zero_duration;
		bool flag = false;
		if (assnNode.wrkTotal == 0.0 && assnNode.units == 0.0)
		{
			return result;
		}
		while (true)
		{
			if (HasFinished(assnNode) && assnNode.wrkRemaining == 0.0 && (flag || !IsMaterialResource(assnNode) || !IsFixedMaterialUnits(assnNode)))
			{
				if (actualWorkContour == null)
				{
					return 134234115;
				}
				s_zero_duration2 = ActualWorkTimeBetween(assnNode, GetActualContourStartDate(assnNode), assnNode.dtActualFinish, fRestrict: false);
				if (s_zero_duration2 == actualWorkContour.TotalDuration)
				{
					return result;
				}
				double num = PeekRegularActualWork(assnNode);
				if (s_zero_duration2 < actualWorkContour.TotalDuration)
				{
					actualWorkContour.TruncateContour(s_zero_duration2);
					num = actualWorkContour.TotalValue;
					assnNode.wrkActual = num + assnNode.wrkActualOvt;
					assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
					if (s_zero_duration2 == WinConst.s_zero_duration)
					{
						assnNode.wrkActual = 0.0;
						assnNode.wrkActualOvt = 0.0;
					}
					if (actualOvtWorkContour != null && s_zero_duration2 < actualOvtWorkContour.TotalDuration)
					{
						actualOvtWorkContour.TruncateContour(s_zero_duration2);
						double num2 = (assnNode.wrkActualOvt = actualOvtWorkContour.TotalValue);
						assnNode.wrkActual = actualWorkContour.TotalValue + num2;
						assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
					}
				}
				else if (num == 0.0)
				{
					double value = (((assnNode.wrkTotal != 0.0 || !IsFixedWork(assnNode)) && assnNode.wrkActualOvt == 0.0) ? CommonFunc.ComputeWork(s_zero_duration2, assnNode.units) : 0.0);
					actualWorkContour.ClearContour();
					num = actualWorkContour.InsertValue(RelTime.op_Implicit(0), s_zero_duration2, value, (ContourSegmentFlags)0);
					assnNode.wrkActual = num + assnNode.wrkActualOvt;
					assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
				}
				else if (IsFixedWork(assnNode))
				{
					actualWorkContour.SetLastDuration(s_zero_duration2);
				}
				else
				{
					num = actualWorkContour.ExtendLastLoadByDuration(s_zero_duration2 - actualWorkContour.TotalDuration);
					assnNode.wrkActual = num + assnNode.wrkActualOvt;
					assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
				}
				RecomputeStopDate(assnNode);
				return result;
			}
			if (!HasStarted(assnNode))
			{
				break;
			}
			RelTime val = WorkTimeBetween(assnNode, assnNode.dtStop, assnNode.dtFinish);
			if (!(assnNode.dtFinish <= assnNode.dtStop) && !(val == WinConst.s_zero_duration))
			{
				break;
			}
			if (assnNode.dtStop == assnNode.dtFinish && PeekRegularRemainingWork(assnNode) == 0.0 && assnNode.wrkRemainingOvt > 0.0)
			{
				XferRemainingOvtWorkToActualOvtWork(assnNode, assnNode.wrkRemainingOvt);
			}
			assnNode.dtActualFinish = assnNode.dtFinish;
			RecomputeStopDate(assnNode);
			assnNode.wrkRemaining = 0.0;
			assnNode.wrkRemainingOvt = 0.0;
			assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
			remainingWorkContour.ClearContour();
			flag = true;
		}
		if (assnNode.dtFinish < GetRemainderStartDate(assnNode))
		{
			remainingWorkContour.ClearContour();
			assnNode.wrkRemaining = 0.0;
			assnNode.wrkRemainingOvt = 0.0;
			assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
			return result;
		}
		s_zero_duration2 = ((!(assnNode.dtStart < assnNode.dtFinish)) ? WinConst.s_zero_duration : WorkTimeBetween(assnNode, GetRemainderStartDate(assnNode), assnNode.dtFinish));
		if (s_zero_duration2 == WinConst.s_zero_duration)
		{
			remainingWorkContour.ClearContour();
			assnNode.wrkRemaining = 0.0;
			assnNode.wrkRemainingOvt = 0.0;
			assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
			return result;
		}
		s_zero_duration = remainingWorkContour.TotalDuration;
		if (s_zero_duration == WinConst.s_zero_duration && s_zero_duration2 > s_zero_duration && IsMaterialResource(assnNode) && IsFixedMaterialUnits(assnNode))
		{
			assnNode.units = 10000.0;
			double num3 = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assnNode.units);
			remainingWorkContour.SetContourValueBySpan(ContourConst.ContourType.s_ctur_type_flat, num3, s_zero_duration2);
			assnNode.wrkRemaining = num3 + assnNode.wrkRemainingOvt;
			assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
			assnNode.dtActualFinish = WinConst.s_bad_date;
			assnNode.remainingWorkContour = remainingWorkContour;
			return result;
		}
		if (s_zero_duration2 > s_zero_duration)
		{
			if ((CanRollupAssn(assnNode) && (IsFixedWork(assnNode) || (IsAnchoredDuration(assnNode) && PeekRegularRemainingWork(assnNode) != 0.0))) || (CanRollupAssn(assnNode) && IsUnAssigned(assnNode)))
			{
				if (HasDynamicContour(assnNode))
				{
					double totalValue2 = remainingWorkContour.TotalValue;
					remainingWorkContour.SetContourValueBySpan(remainingWorkContour.Type, totalValue2, s_zero_duration2);
				}
				else if (remainingWorkContour.TotalDuration == WinConst.s_zero_duration)
				{
					double units = assnNode.units;
					double num4 = remainingWorkContour.SetContourSpanByLoad(remainingWorkContour.Type, s_zero_duration2, units);
					assnNode.wrkRemaining = num4 + assnNode.wrkRemainingOvt;
					assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
				}
				else
				{
					remainingWorkContour.ScaleLoadVSNewDur(s_zero_duration2, forceScale: false);
				}
				RecomputeUnits(assnNode);
			}
			else
			{
				double num4;
				if (HasDynamicContour(assnNode))
				{
					double num5 = assnNode.units;
					if (num5 == 0.0)
					{
						num5 = ((!IsUnAssigned(assnNode)) ? remainingWorkContour.GetMaxUnitsLoad() : 10000.0);
					}
					num4 = remainingWorkContour.SetContourSpanByLoad(remainingWorkContour.Type, s_zero_duration2, num5);
				}
				else if (remainingWorkContour.TotalDuration == WinConst.s_zero_duration && actualWorkContour.TotalDuration != WinConst.s_zero_duration)
				{
					if (IsMaterialResource(assnNode) && IsFixedMaterialUnits(assnNode))
					{
						assnNode.units = 10000.0;
						num4 = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assnNode.units);
						remainingWorkContour.SetContourValueBySpan(ContourConst.ContourType.s_ctur_type_flat, num4, s_zero_duration2);
					}
					else
					{
						double num6 = assnNode.units;
						if (num6 == 0.0)
						{
							num6 = actualWorkContour.GetLastUnitsLoad();
						}
						if (num6 == 0.0 && assnNode.wrkActual != 0.0)
						{
							num6 = 10000.0;
						}
						num4 = CommonFunc.ComputeWork(s_zero_duration2, num6);
						remainingWorkContour.SetValueBetween(WinConst.s_zero_duration, s_zero_duration2, num4);
					}
				}
				else
				{
					num4 = remainingWorkContour.ExtendBySpanAndUnits(s_zero_duration2 - s_zero_duration, assnNode.units);
				}
				assnNode.wrkRemaining = num4 + assnNode.wrkRemainingOvt;
				assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
			}
		}
		else if (CanRollupAssn(assnNode) && (IsFixedWork(assnNode) || IsAnchoredDuration(assnNode)))
		{
			double totalValue3 = remainingWorkContour.TotalValue;
			if (HasDynamicContour(assnNode))
			{
				remainingWorkContour.SetContourValueBySpan(remainingWorkContour.Type, totalValue3, s_zero_duration2);
			}
			else
			{
				remainingWorkContour.TruncateContour(s_zero_duration2);
				remainingWorkContour.ScaleLoadVSNewWork(totalValue3);
			}
			RecomputeUnits(assnNode);
		}
		else
		{
			double num4;
			if (HasDynamicContour(assnNode))
			{
				double num7 = remainingWorkContour.GetMaxUnitsLoad();
				if (num7 == 0.0)
				{
					num7 = assnNode.units;
				}
				num4 = remainingWorkContour.SetContourSpanByLoad(remainingWorkContour.Type, s_zero_duration2, num7);
			}
			else
			{
				remainingWorkContour.TruncateContour(s_zero_duration2);
				num4 = remainingWorkContour.TotalValue;
			}
			assnNode.wrkRemaining = num4 + assnNode.wrkRemainingOvt;
			assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
		}
		return result;
	}

	public int RecomputeActualDelay(AssnNode assnNode, TaskNode taskNode)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		bool flag = base.doc.IsScheduleFromStart();
		CturWork actualWorkContour = assnNode.actualWorkContour;
		if (actualWorkContour == null)
		{
			return 134234112;
		}
		if (!flag)
		{
			return result;
		}
		RelTime durDelay = WinConst.s_zero_duration;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		if (assnNode.dtActualStart > TaskCntr.GetStart(taskNode))
		{
			durDelay = ((!taskNode.fFreeform) ? WorkTimeBetween(assnNode, TaskCntr.GetStart(taskNode), assnNode.dtActualStart) : freeFormCalendar.WorkTimeBetween(TaskCntr.GetStart(taskNode), assnNode.dtActualStart));
		}
		ChangeDelay(assnNode, durDelay);
		return result;
	}

	public int RecomputeDelay(AssnNode assnNode, TaskNode taskNode)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		bool flag = base.doc.IsScheduleFromStart();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		if (HasStarted(assnNode))
		{
			RecomputeActualDelay(assnNode, taskNode);
			return result;
		}
		RelTime s_zero_duration = WinConst.s_zero_duration;
		s_zero_duration = (flag ? ((!(TaskCntr.GetStart(taskNode) < assnNode.dtStart)) ? WinConst.s_zero_duration : ((!taskNode.fFreeform) ? WorkTimeBetween(assnNode, TaskCntr.GetStart(taskNode), assnNode.dtStart) : freeFormCalendar.WorkTimeBetween(TaskCntr.GetStart(taskNode), assnNode.dtStart))) : ((!(TaskCntr.GetFinish(taskNode) < assnNode.dtFinish)) ? WinConst.s_zero_duration : ((!taskNode.fFreeform) ? WorkTimeBetween(assnNode, TaskCntr.GetFinish(taskNode), assnNode.dtFinish) : freeFormCalendar.WorkTimeBetween(TaskCntr.GetFinish(taskNode), assnNode.dtFinish))));
		ChangeDelay(assnNode, s_zero_duration);
		return result;
	}

	public static int ChangeDelay(AssnNode assnNode, RelTime durDelay)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		RelTime levelingDelay = assnNode.levelingDelay;
		if (durDelay > levelingDelay)
		{
			assnNode.durDelay = durDelay - levelingDelay;
		}
		else
		{
			assnNode.durDelay = WinConst.s_zero_duration;
			assnNode.levelingDelay = durDelay;
		}
		return result;
	}

	public int RecomputeFinishDate(AssnNode assnNode)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		if (remainingWorkContour == null || (remainingWorkContour != null && remainingWorkContour.TotalValue == 0.0))
		{
			CreateRemainingWorkContour(assnNode, fForLoad: false);
			remainingWorkContour = assnNode.remainingWorkContour;
		}
		RelTime totalDuration = remainingWorkContour.TotalDuration;
		if (totalDuration != WinConst.s_zero_duration)
		{
			assnNode.dtFinish = GetDateEnd(assnNode, GetRemainderStartDate(assnNode), totalDuration);
		}
		else
		{
			assnNode.dtFinish = assnNode.dtStop;
		}
		return result;
	}

	public int RecomputeStopDate(AssnNode assnNode)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		base.doc.IsScheduleFromStart();
		RelTime val = WinConst.s_zero_duration;
		if (HasFinished(assnNode))
		{
			assnNode.dtStop = assnNode.dtFinish;
			assnNode.dtResume = assnNode.dtFinish;
			return result;
		}
		if (!CommonFunc.IsBadDate(assnNode.dtStop) && !CommonFunc.IsBadDate(assnNode.dtResume))
		{
			val = WorkTimeBetween(assnNode, assnNode.dtStop, assnNode.dtResume);
		}
		if (HasStarted(assnNode))
		{
			CturWork actualWorkContour = assnNode.actualWorkContour;
			if (actualWorkContour != null)
			{
				assnNode.dtStop = GetDateEnd(assnNode, GetActualContourStartDate(assnNode), actualWorkContour.TotalDuration);
			}
		}
		else if (!CommonFunc.IsBadDate(assnNode.dtActualStart))
		{
			assnNode.dtStop = assnNode.dtActualStart;
		}
		else
		{
			assnNode.dtStop = assnNode.dtStart;
		}
		if (assnNode.remainingWorkContour != null && assnNode.remainingWorkContour.TotalDuration == RelTime.op_Implicit(0))
		{
			assnNode.dtResume = assnNode.dtStop;
		}
		else
		{
			assnNode.dtResume = GetNextStartDate(assnNode, assnNode.dtStop);
		}
		if (val != WinConst.s_zero_duration)
		{
			assnNode.dtResume = GetDateEnd(assnNode, assnNode.dtResume, val);
			assnNode.dtResume = DateAlign(assnNode, assnNode.dtResume);
		}
		return result;
	}

	public static int RecomputePctWorkComplete(AssnNode assnNode)
	{
		int result = 0;
		if (IsCostResource(assnNode))
		{
			assnNode.pctWrkComplete = 0.0;
		}
		else
		{
			if (assnNode.wrkActual == assnNode.wrkTotal && assnNode.wrkTotal != 0.0)
			{
				assnNode.pctWrkComplete = 100.0;
			}
			else if (assnNode.wrkActual == 0.0)
			{
				if (CommonFunc.IsBadDate(assnNode.dtActualFinish))
				{
					assnNode.pctWrkComplete = 0.0;
				}
				else
				{
					assnNode.pctWrkComplete = 100.0;
				}
			}
			else if (assnNode.wrkTotal != 0.0)
			{
				assnNode.pctWrkComplete = assnNode.wrkActual * 100.0 / assnNode.wrkTotal;
			}
			else
			{
				assnNode.pctWrkComplete = 0.0;
			}
			double num = assnNode.pctWrkComplete + 0.5;
			int num2 = (int)num;
			assnNode.pctWrkComplete = num2;
		}
		return result;
	}

	public int ClearActuals(AssnNode assnNode)
	{
		int result = 0;
		assnNode.wrkActual = 0.0;
		RecomputeAssnFromActualWork(assnNode);
		assnNode.dtActualStart = WinConst.s_bad_date;
		assnNode.dtActualFinish = WinConst.s_bad_date;
		assnNode.actualExceptions = null;
		NormalizeContour(assnNode);
		return result;
	}

	public int RecomputeUnits(AssnNode assnNode)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (assnNode.fMaterial && IsFixedMaterialUnits(assnNode))
		{
			RelTime duration = default(RelTime);
			((RelTime)(ref duration))._002Ector(Microsoft.Office.Project.Library.Constants.UnitsPerHour);
			assnNode.units = CommonFunc.ComputeUnits(assnNode.wrkTotal, duration, relativeDuration: true);
		}
		else
		{
			if (assnNode.units >= 0.0 && assnNode.units != 9999.0)
			{
				return result;
			}
			if (assnNode.remainingWorkContour == null)
			{
				CreateRemainingWorkContour(assnNode, fForLoad: false);
			}
			if (assnNode.actualWorkContour == null && assnNode.wrkActual != 0.0)
			{
				CreateActContourFromActWork(assnNode);
			}
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			CturWork actualWorkContour = assnNode.actualWorkContour;
			double maxLoad = remainingWorkContour.MaxLoad;
			double num = 0.0;
			if (actualWorkContour != null)
			{
				num = actualWorkContour.MaxLoad;
			}
			if (num != 0.0 || maxLoad != 0.0)
			{
				if (num > maxLoad)
				{
					assnNode.units = CommonFunc.ComputeUnitsFromLoad(num);
				}
				else
				{
					assnNode.units = CommonFunc.ComputeUnitsFromLoad(maxLoad);
				}
			}
			else
			{
				assnNode.units = 10000.0;
			}
		}
		return result;
	}

	public int RecomputeAssn(AssnNode assnNode, uint assnProperty)
	{
		int result = 0;
		bool flag = IsMaterialResource(assnNode);
		bool flag2 = IsFreeform(assnNode);
		InvalidateCosts(assnNode);
		double num = 0.0;
		switch (assnProperty)
		{
		case 12u:
		case 14u:
		case 15u:
		case 16u:
			result = ((!flag2) ? RecomputeAssnFromStartDate(assnNode) : FreeformAssnStartChanged(assnNode));
			break;
		case 13u:
			result = ((!flag2) ? RecomputeAssnFromFinishDate(assnNode) : FreeformAssnFinishChanged(assnNode));
			break;
		case 17u:
			ULS.ShipAssertTag(926316143u, ULSCat.msoulscat_PS_ProjectOperations, false, "Not yet implemented");
			break;
		case 35u:
			ULS.ShipAssertTag(926316144u, ULSCat.msoulscat_PS_ProjectOperations, false, "Not yet implemented");
			break;
		case 8u:
			if (flag)
			{
				num = assnNode.wrkRemaining;
			}
			result = ((!flag2) ? RecomputeAssnFromRemainingWork(assnNode) : FreeformAssnRemainingWorkChanged(assnNode));
			break;
		case 10u:
			if (flag)
			{
				num = assnNode.wrkActual;
			}
			result = ((!flag2) ? RecomputeAssnFromActualWork(assnNode) : FreeformAssnActualWorkChanged(assnNode));
			break;
		case 6u:
			if (flag)
			{
				num = assnNode.wrkTotal;
			}
			result = ((!flag2) ? RecomputeAssnFromTotalWork(assnNode) : FreeformAssnTotalWorkChanged(assnNode));
			break;
		case 9u:
			result = RecomputeAssnFromRemainingOvtWork(assnNode, assnNode.wrkRemainingOvt);
			break;
		case 11u:
			result = RecomputeAssnFromActualOvtWork(assnNode, assnNode.wrkActualOvt);
			break;
		case 18u:
		case 44u:
			result = ((!flag2) ? RecomputeAssnFromTaskDates(assnNode) : FreeformAssnDelayChanged(assnNode));
			break;
		case 25u:
			result = RecomputeAssnFromRemainingContour(assnNode);
			break;
		case 26u:
			result = RecomputeAssnFromActualContour(assnNode);
			break;
		case 27u:
			result = RecomputeAssnFromActualOvtContour(assnNode);
			break;
		default:
			ULS.ShipAssertTag(926316145u, ULSCat.msoulscat_PS_ProjectOperations, false, "RecomputeAssn: needs implementation.");
			break;
		}
		if (flag)
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			CturWork actualWorkContour = assnNode.actualWorkContour;
			switch (assnProperty)
			{
			case 8u:
				assnNode.wrkRemaining = num;
				remainingWorkContour?.ScaleLoadVSNewWork(assnNode.wrkRemaining);
				if (actualWorkContour != null)
				{
					assnNode.wrkActual = assnNode.wrkTotal - assnNode.wrkRemaining;
					actualWorkContour.ScaleLoadVSNewWork(assnNode.wrkActual);
				}
				break;
			case 10u:
				assnNode.wrkActual = num;
				actualWorkContour?.ScaleLoadVSNewWork(assnNode.wrkActual);
				if (remainingWorkContour != null)
				{
					assnNode.wrkRemaining = assnNode.wrkTotal - assnNode.wrkActual;
					remainingWorkContour.ScaleLoadVSNewWork(assnNode.wrkRemaining);
				}
				break;
			case 6u:
				assnNode.wrkTotal = num;
				assnNode.wrkRemaining = num - assnNode.wrkActual;
				remainingWorkContour?.ScaleLoadVSNewWork(assnNode.wrkRemaining);
				break;
			}
		}
		return result;
	}

	public int RecomputeAssnFromRemainingOvtWork(AssnNode assnNode, double wrkOldRemOvt)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		ULS.ShipAssertTag(7468384u, ULSCat.msoulscat_PS_ProjectOperations, assnNode.wrkRemaining >= wrkOldRemOvt, "How did we have Remaining Work to be less than the Remaining Overtime Work");
		double wrkRemainingOvt = assnNode.wrkRemainingOvt;
		if (assnNode.fMaterial || wrkRemainingOvt == wrkOldRemOvt)
		{
			return result;
		}
		assnNode.wrkRemainingOvt = wrkOldRemOvt;
		if (wrkRemainingOvt < wrkOldRemOvt)
		{
			IncreaseRemainingWork(assnNode, wrkOldRemOvt - wrkRemainingOvt);
		}
		else if (wrkRemainingOvt - wrkOldRemOvt > PeekRegularRemainingWork(assnNode))
		{
			ReduceRemainingWork(assnNode, PeekRegularRemainingWork(assnNode), fTS: false, fFixed: false);
		}
		else if (IsFixedDuration(assnNode) || IsAnchoredDuration(assnNode))
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			double num = wrkRemainingOvt - wrkOldRemOvt;
			if (remainingWorkContour == null || (remainingWorkContour != null && remainingWorkContour.TotalValue == 0.0))
			{
				CreateRemainingWorkContour(assnNode, fForLoad: false);
				remainingWorkContour = assnNode.remainingWorkContour;
			}
			if (HasDynamicContour(assnNode))
			{
				double totalValue = remainingWorkContour.TotalValue;
				remainingWorkContour.SetContourLoadByValue(remainingWorkContour.Type, assnNode.units, totalValue - num, fFixedMaterialUnits: false);
			}
			else
			{
				remainingWorkContour.TruncateValue(num);
			}
			RecomputeAssnFromRemainingContour(assnNode);
		}
		else
		{
			ReduceRemainingWork(assnNode, wrkRemainingOvt - wrkOldRemOvt, fTS: false, fFixed: false);
		}
		assnNode.wrkRemainingOvt = wrkRemainingOvt;
		assnNode.wrkOvertime = assnNode.wrkRemainingOvt + assnNode.wrkActualOvt;
		assnNode.wrkTotal = PeekRegularWork(assnNode) + PeekOvtWork(assnNode);
		assnNode.wrkRemaining = assnNode.wrkTotal - assnNode.wrkActual;
		if (!IsCostResource(assnNode) && HasStarted(assnNode) && !HasFinished(assnNode) && assnNode.wrkRemaining == assnNode.wrkRemainingOvt)
		{
			RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	public int RecomputeAssnFromActualWork(AssnNode assnNode)
	{
		int result = 0;
		double wrkTotal = assnNode.wrkTotal;
		double wrkActual = assnNode.wrkActual;
		double num = (assnNode.wrkActual = wrkTotal - assnNode.wrkRemaining);
		if (wrkActual == num)
		{
			return result;
		}
		if (wrkActual > wrkTotal)
		{
			assnNode.wrkTotal = wrkActual;
			RecomputeAssnFromTotalWork(assnNode);
		}
		if (wrkActual < num)
		{
			XferActualWorkToRemainingWork(assnNode, num - wrkActual);
			if (wrkActual == 0.0 && wrkTotal != 0.0)
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
		}
		else
		{
			assnNode.dtActualStart = assnNode.dtStart;
			XferRemainingWorkToActualWork(assnNode, wrkActual - num);
		}
		return result;
	}

	public int RecomputeAssnFromActualOvtWork(AssnNode assnNode, double wrkOldActOvt)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (assnNode.fMaterial)
		{
			return result;
		}
		double wrkActualOvt = assnNode.wrkActualOvt;
		double num = wrkActualOvt - wrkOldActOvt;
		assnNode.wrkActualOvt = wrkOldActOvt;
		if (num < 0.0)
		{
			RelTime durDelay = assnNode.durDelay;
			XferActualOvtWorkToRemainingOvtWork(assnNode, wrkOldActOvt - wrkActualOvt);
			if (assnNode.wrkActual == 0.0 && assnNode.wrkTotal != 0.0)
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
			assnNode.durDelay = durDelay;
			RecomputeAssnFromTaskDates(assnNode);
		}
		else if (num > assnNode.wrkRemainingOvt)
		{
			if (num <= assnNode.wrkRemaining)
			{
				XferRemainingWorkToActualOvtWork(assnNode, num);
			}
			else
			{
				num -= assnNode.wrkRemaining;
				if (num <= PeekNonOvertimeActualWork(assnNode))
				{
					XferRemainingWorkToActualOvtWork(assnNode, assnNode.wrkRemaining);
					XferRegularActualWorkToActualOvtWork(assnNode, num);
				}
				else
				{
					num -= PeekRegularActualWork(assnNode);
					IncreaseRemainingWork(assnNode, num);
					XferRemainingWorkToActualOvtWork(assnNode, assnNode.wrkRemaining);
					XferRegularActualWorkToActualOvtWork(assnNode, PeekNonOvertimeActualWork(assnNode));
				}
			}
		}
		else
		{
			XferRemainingOvtWorkToActualOvtWork(assnNode, num);
		}
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		if (taskNode != null && taskNode.dtActualStart == WinConst.s_bad_date && assnNode.wrkActual != 0.0)
		{
			taskCntr.SetActualStartFromAssn(taskNode, assnNode, assnNode.dtStart);
		}
		NormalizeContour(assnNode);
		InvalidateCosts(assnNode);
		return result;
	}

	public int RecomputeAssnFromTotalWork(AssnNode assnNode)
	{
		int result = 0;
		double wrkTotal = assnNode.wrkTotal;
		double wrkTotal2 = assnNode.wrkRemaining + assnNode.wrkActual;
		if (assnNode.fMaterial)
		{
			RecomputeUnits(assnNode);
		}
		if (wrkTotal <= assnNode.wrkActual)
		{
			assnNode.wrkTotal = wrkTotal2;
			ReduceRemainingWork(assnNode, assnNode.wrkRemaining, fTS: false, fFixed: false);
			ReduceActualWork(assnNode, assnNode.wrkActual - wrkTotal);
			assnNode.dtActualStart = assnNode.dtStart;
			assnNode.dtActualFinish = assnNode.dtFinish;
		}
		else
		{
			double wrkRemaining = assnNode.wrkRemaining;
			double num = wrkTotal - assnNode.wrkActual;
			if (num < wrkRemaining)
			{
				result = ReduceRemainingWork(assnNode, wrkRemaining - num, fTS: false, fFixed: false);
			}
			else
			{
				result = IncreaseRemainingWork(assnNode, num - wrkRemaining);
				if (assnNode.HasFinished())
				{
					assnNode.dtActualFinish = WinConst.s_bad_date;
				}
			}
		}
		return result;
	}

	public int RecomputeAssnFromRemainingWork(AssnNode assnNode)
	{
		int result = 0;
		double wrkRemaining = assnNode.wrkRemaining;
		double num = assnNode.wrkTotal - assnNode.wrkRemaining;
		if (assnNode.wrkRemaining == num)
		{
			return result;
		}
		assnNode.wrkRemaining = num;
		if (wrkRemaining < num)
		{
			return ReduceRemainingWork(assnNode, num - wrkRemaining, fTS: false, fFixed: false);
		}
		return IncreaseRemainingWork(assnNode, wrkRemaining - num);
	}

	public int RecomputeAssnFromStartDate(AssnNode assn)
	{
		if (IsFreeform(assn))
		{
			DateTime dtFinish = assn.dtFinish;
			RecomputeAssnFromStartDateInternal(assn);
			if (assn.dtFinish > dtFinish && assn.calCache == null)
			{
				int num = 0;
				try
				{
					assn.calCache = GetFreeFormCalendar(assn, assn.dtStart, WinConst.s_bad_date, fForceNatural: false, fForceFreeform: false, forcePivotDates: false);
					return RecomputeAssnFromStartDateInternal(assn);
				}
				finally
				{
					assn.calCache = null;
				}
			}
			return 0;
		}
		return RecomputeAssnFromStartDateInternal(assn);
	}

	public int RecomputeAssnFromStartDateInternal(AssnNode assn)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		SetNodeDirty(assn, fDirty: true);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr?.FindTaskNode(assn.taskGuid);
		CturWork actualWorkContour = assn.actualWorkContour;
		CturWork actualOvtWorkContour = assn.actualOvtWorkContour;
		CturWork remainingWorkContour = assn.remainingWorkContour;
		RelTime durSpan = actualWorkContour?.TotalDuration ?? WinConst.s_zero_duration;
		RelTime durSpan2 = actualOvtWorkContour?.TotalDuration ?? WinConst.s_zero_duration;
		RelTime val = WinConst.s_zero_duration;
		bool ranOutOfTime = false;
		if (!CommonFunc.IsBadDate(assn.dtStop) && !CommonFunc.IsBadDate(assn.dtResume) && assn.dtStop < assn.dtResume)
		{
			val = WorkTimeBetween(assn, assn.dtStop, assn.dtResume);
		}
		if (!HasStarted(assn))
		{
			assn.dtStop = assn.dtStart;
			assn.dtResume = assn.dtStart;
			if (remainingWorkContour != null)
			{
				assn.dtFinish = GetDateEnd(assn, assn.dtStart, remainingWorkContour.TotalDuration, out ranOutOfTime);
			}
			else if (assn.wrkTotal == 0.0)
			{
				assn.dtFinish = assn.dtStart;
			}
		}
		else if (HasFinished(assn))
		{
			if (actualWorkContour != null)
			{
				assn.dtActualFinish = GetDateEnd(assn, assn.dtStart, actualWorkContour.TotalDuration, out ranOutOfTime);
			}
			else if (assn.wrkActual == 0.0)
			{
				assn.dtActualFinish = assn.dtActualStart;
			}
			assn.dtStop = assn.dtActualFinish;
			assn.dtResume = assn.dtActualFinish;
			assn.dtFinish = assn.dtActualFinish;
		}
		else
		{
			if (actualWorkContour != null)
			{
				assn.dtStop = GetDateEnd(assn, assn.dtStart, durSpan, out ranOutOfTime);
			}
			else
			{
				assn.dtStop = assn.dtActualStart;
			}
			if (assn.wrkActualOvt != 0.0)
			{
				DateTime dateTime = ((actualOvtWorkContour == null) ? GetDateEnd(assn, assn.dtStart, WinConst.s_zero_duration) : (ranOutOfTime ? WinConst.s_max_availibility_date : GetDateEnd(assn, assn.dtStart, durSpan2, out ranOutOfTime)));
				if (dateTime > assn.dtStop)
				{
					assn.dtStop = dateTime;
				}
			}
			if (remainingWorkContour == null)
			{
				CreateRemainingWorkContour(assn, fForLoad: false);
				remainingWorkContour = assn.remainingWorkContour;
			}
			RelTime totalDuration = remainingWorkContour.TotalDuration;
			if (WinConst.s_zero_duration == totalDuration)
			{
				assn.dtResume = assn.dtStop;
				assn.dtFinish = assn.dtResume;
				if (taskNode != null && taskNode.consType == 3 && !CommonFunc.IsBadDate(taskNode.dtConstraint) && assn.wrkRemainingOvt != 0.0 && assn.dtFinish < taskNode.dtConstraint)
				{
					assn.dtFinish = taskNode.dtConstraint;
					assn.dtResume = assn.dtFinish;
				}
				else
				{
					if ((taskNode == null || taskNode.consType != 3 || !(assn.dtStop == taskNode.dtConstraint)) && GetPrevFinishDate(assn, assn.dtFinish) > assn.dtFinish && assn.wrkRemainingOvt == 0.0)
					{
						assn.dtStop = GetNextStartDate(assn, assn.dtStop);
					}
					assn.dtResume = assn.dtStop;
					assn.dtFinish = assn.dtStop;
				}
			}
			else
			{
				DateTime nextStartDate = GetNextStartDate(assn, assn.dtStop);
				DateTime rNETDate = GetRNETDate(assn);
				if (CommonFunc.IsBadDate(rNETDate))
				{
					assn.dtResume = nextStartDate;
				}
				else if (nextStartDate >= rNETDate)
				{
					assn.dtResume = nextStartDate;
				}
				else
				{
					assn.dtResume = rNETDate;
					val = WinConst.s_zero_duration;
				}
				if (val != WinConst.s_zero_duration)
				{
					nextStartDate = (ranOutOfTime ? WinConst.s_max_availibility_date : GetDateEnd(assn, assn.dtStop, val, out ranOutOfTime));
					nextStartDate = DateAlign(assn, nextStartDate, base.doc.IsScheduleFromStart());
					if (!CommonFunc.IsBadDate(rNETDate) && rNETDate < nextStartDate)
					{
						nextStartDate = rNETDate;
					}
					if (nextStartDate > assn.dtResume)
					{
						assn.dtResume = nextStartDate;
					}
				}
				assn.dtFinish = (ranOutOfTime ? WinConst.s_max_availibility_date : GetDateEnd(assn, assn.dtResume, totalDuration, out ranOutOfTime));
			}
		}
		if (ranOutOfTime)
		{
			RecomputeSpan(assn);
		}
		if (taskNode != null)
		{
			if (HasFinished(assn) && TaskCntr.IsCompleted(taskNode) && taskNode.dtActualFinish < assn.dtActualFinish)
			{
				taskCntr.SetActualFinish(taskNode, assn.dtActualFinish);
				if (taskNode.fFreeform)
				{
					taskCntr.PokeFreeformDate(taskNode, fStart: false, assn.dtActualFinish);
				}
				else
				{
					taskCntr.SetFinish(taskNode, assn.dtActualFinish);
				}
			}
			if (HasStarted(assn) && !taskNode.fFreeform && base.doc.IsScheduleFromStart())
			{
				RelTime val2 = ActualWorkTimeBetween(assn, GetTaskStartDate(assn), assn.dtStart, fRestrict: false);
				if (val2 != PeekTotalDelay(assn))
				{
					assn.durDelay = val2;
					assn.levelingDelay = WinConst.s_zero_duration;
				}
			}
		}
		RecomputePctWorkComplete(assn);
		return result;
	}

	public int RecomputeAssnFromFinishDate(AssnNode assnNode)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		DateTime dateTime = WinConst.s_bad_date;
		if (!HasStarted(assnNode))
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			if (remainingWorkContour == null || (remainingWorkContour != null && remainingWorkContour.TotalValue == 0.0))
			{
				CreateRemainingWorkContour(assnNode, fForLoad: false);
				remainingWorkContour = assnNode.remainingWorkContour;
			}
			dateTime = (assnNode.dtStart = GetDateStart(assnNode, assnNode.dtFinish, remainingWorkContour.TotalDuration));
		}
		else if (HasFinished(assnNode))
		{
			CturWork actualWorkContour = assnNode.actualWorkContour;
			CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
			if (actualWorkContour != null)
			{
				dateTime = GetDateStart(assnNode, assnNode.dtFinish, actualWorkContour.TotalDuration);
			}
			if (actualOvtWorkContour != null)
			{
				DateTime dateStart2 = GetDateStart(assnNode, assnNode.dtFinish, actualOvtWorkContour.TotalDuration);
				if (CommonFunc.IsBadDate(dateTime) || dateTime > dateStart2)
				{
					dateTime = dateStart2;
				}
			}
		}
		else
		{
			dateTime = assnNode.dtActualStart;
		}
		if (CommonFunc.IsBadDate(dateTime))
		{
			dateTime = assnNode.dtFinish;
		}
		assnNode.dtStart = dateTime;
		if (dateTime <= WinConst.s_min_date)
		{
			RecomputeSpan(assnNode);
		}
		RecomputeAssnFromStartDate(assnNode);
		return result;
	}

	public int RecomputeAssnFromTaskStartDate(AssnNode assnNode, bool fIgnoreDelay = false)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr?.FindTaskNode(assnNode.taskGuid);
		DateTime dateTime = GetTaskStartDate(assnNode);
		if (!fIgnoreDelay && base.doc.IsScheduleFromStart())
		{
			if (IsFreeform(assnNode))
			{
				if (taskNode == null)
				{
					return 134217734;
				}
				CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
				if (freeFormCalendar == null)
				{
					return 134217743;
				}
				dateTime = freeFormCalendar.GetDateEnd(dateTime, assnNode.durDelay + assnNode.levelingDelay);
			}
			else
			{
				CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
				if (calendarFunctionality == null)
				{
					return 134217743;
				}
				dateTime = calendarFunctionality.GetDateEnd(dateTime, assnNode.durDelay + assnNode.levelingDelay);
			}
		}
		if (!taskNode.fMilestone && !IsStructuralMilestone(assnNode))
		{
			CalendarFunctionality calendarFunctionality2 = GetCalendarFunctionality(assnNode);
			if (calendarFunctionality2 == null)
			{
				return 134217743;
			}
			dateTime = calendarFunctionality2.GetNextStartDate(dateTime);
		}
		assnNode.dtStart = dateTime;
		RecomputeAssnFromStartDate(assnNode);
		return result;
	}

	public int RecomputeAssnFromRemainingContour(AssnNode assnNode)
	{
		int num = 0;
		if (assnNode.remainingWorkContour == null)
		{
			assnNode.remainingWorkContour = new CturWork();
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		assnNode.wrkRemaining = remainingWorkContour.TotalValue + assnNode.wrkRemainingOvt;
		assnNode.wrkRegular = PeekRegularRemainingWork(assnNode) + PeekRegularActualWork(assnNode);
		assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
		if (!assnNode.HasStarted() && assnNode.wrkActual != 0.0)
		{
			assnNode.dtActualStart = assnNode.dtStart;
		}
		if (assnNode.HasFinished())
		{
			if (assnNode.wrkRemaining != 0.0)
			{
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
		}
		else if (assnNode.wrkActual != 0.0 && assnNode.wrkRemaining == 0.0)
		{
			assnNode.dtActualFinish = assnNode.dtFinish;
		}
		num = ((base.doc.IsScheduleFromStart() || assnNode.HasStarted()) ? RecomputeAssnFromStartDate(assnNode) : RecomputeAssnFromFinishDate(assnNode));
		RecomputeUnits(assnNode);
		return num;
	}

	public int RecomputeAssnFromActualContour(AssnNode assnNode)
	{
		int result = 0;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		if (actualWorkContour == null)
		{
			assnNode.wrkActual = 0.0;
			assnNode.wrkActualOvt = 0.0;
			assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
			assnNode.dtActualStart = WinConst.s_bad_date;
			assnNode.dtActualFinish = WinConst.s_bad_date;
		}
		else
		{
			double totalValue = actualWorkContour.TotalValue;
			assnNode.wrkActual = assnNode.wrkActualOvt + totalValue;
			assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
			if (!HasStarted(assnNode) && assnNode.wrkActual != 0.0)
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (HasFinished(assnNode) && assnNode.wrkActual != 0.0)
			{
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
			if (assnNode.wrkActual == 0.0)
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
			}
		}
		RecomputeAssnFromStartDate(assnNode);
		if (!HasFinished(assnNode) && assnNode.wrkActual != 0.0 && assnNode.wrkRemaining == 0.0)
		{
			assnNode.dtActualFinish = assnNode.dtFinish;
		}
		RecomputeUnits(assnNode);
		return result;
	}

	public int RecomputeAssnFromActualOvtContour(AssnNode assnNode)
	{
		int result = 0;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		if (actualOvtWorkContour == null)
		{
			assnNode.wrkActualOvt = 0.0;
			assnNode.wrkOvertime = assnNode.wrkActualOvt + assnNode.wrkRemainingOvt;
			assnNode.wrkTotal = PeekRegularWork(assnNode) + PeekOvtWork(assnNode);
		}
		else
		{
			double num = assnNode.wrkActual - assnNode.wrkActualOvt;
			assnNode.wrkActualOvt = actualOvtWorkContour.TotalValue;
			assnNode.wrkActual = num + assnNode.wrkActualOvt;
			assnNode.wrkOvertime = assnNode.wrkActualOvt + assnNode.wrkRemainingOvt;
			assnNode.wrkRegular = num + PeekRegularRemainingWork(assnNode);
			assnNode.wrkTotal = PeekRegularWork(assnNode) + PeekOvtWork(assnNode);
			if (!HasStarted(assnNode) && assnNode.wrkActual != 0.0)
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (HasFinished(assnNode) && assnNode.wrkRemaining != 0.0)
			{
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
			if (assnNode.wrkActual == 0.0)
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
			}
		}
		RecomputeAssnFromStartDate(assnNode);
		if (!HasFinished(assnNode) && assnNode.wrkActual != 0.0 && assnNode.wrkRemaining == 0.0)
		{
			assnNode.dtActualFinish = assnNode.dtFinish;
		}
		RecomputeUnits(assnNode);
		return result;
	}

	public int RecomputeAssnFromDelay(AssnNode assnNode)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		DateTime dateEnd;
		if (assnNode.durDelay != WinConst.s_zero_duration)
		{
			dateEnd = GetDateEnd(assnNode, assnNode.dtStart, assnNode.durDelay);
			dateEnd = GetNextStartDate(assnNode, dateEnd);
		}
		else
		{
			dateEnd = assnNode.dtStart;
		}
		assnNode.dtStart = dateEnd;
		if (HasStarted(assnNode))
		{
			assnNode.dtActualStart = assnNode.dtStart;
		}
		return RecomputeAssnFromStartDate(assnNode);
	}

	public int RecomputeAssnFromUnits(AssnNode assnNode, TaskNode taskNode)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		double units = assnNode.units;
		if (assnNode.units > 600000000000.0)
		{
			assnNode.units = 600000000000.0;
		}
		if (IsFixedDuration(assnNode) || (IsMaterialResource(assnNode) && !taskNode.fFixedWork))
		{
			if (assnNode.units != 0.0)
			{
				if (remainingWorkContour.TotalValue == 0.0)
				{
					remainingWorkContour.SetContourSpanByLoad(remainingWorkContour.Type, taskNode.durRemaining, assnNode.units);
				}
				else
				{
					remainingWorkContour.ScaleWorkVSNewLoad(assnNode.units);
				}
			}
			else
			{
				remainingWorkContour = new CturWork();
				assnNode.remainingWorkContour = remainingWorkContour;
			}
			RecomputeAssnFromRemainingContour(assnNode);
		}
		else if (assnNode.units != 0.0)
		{
			double num = CommonFunc.ComputeUnitsFromLoad(remainingWorkContour.MaxLoad);
			double num2 = num / units;
			RelTime totalDuration = remainingWorkContour.TotalDuration;
			int units2 = totalDuration.Units;
			double num3 = (double)units2 * num2;
			units2 = (int)num3;
			((RelTime)(ref totalDuration))._002Ector(units2);
			if (totalDuration > WinConst.s_max_duration)
			{
				num2 = WorkTimeBetween(assnNode, GetRemainderStartDate(assnNode), WinConst.s_max_date).Units / totalDuration.Units;
				double unitsNew = num * num2;
				remainingWorkContour.ScaleWorkVSNewLoad(unitsNew);
			}
			remainingWorkContour.ScaleDurVSNewLoad(units);
		}
		else
		{
			assnNode.wrkRemaining = assnNode.wrkRemainingOvt;
			remainingWorkContour = new CturWork();
			assnNode.remainingWorkContour = remainingWorkContour;
			assnNode.wrkTotal = assnNode.wrkRemaining + assnNode.wrkActual;
			RecomputeAssnFromRemainingContour(assnNode);
		}
		RecomputeAssnFromStartDate(assnNode);
		return result;
	}

	public int RecomputeAssnFromStopDate(AssnNode assnNode, TaskNode taskNode, DateTime dtOldStop)
	{
		int result = 0;
		DateTime dtStop = assnNode.dtStop;
		assnNode.dtStop = dtOldStop;
		if (dtStop == dtOldStop)
		{
			return result;
		}
		if (dtStop < assnNode.dtStart)
		{
			XferActualSpanToRemainingSpan(assnNode, dtStop);
			assnNode.dtStop = assnNode.dtStart;
		}
		else if (!HasStarted(assnNode))
		{
			XferRemainingSpanToActualSpan(assnNode, dtStop);
		}
		else if (dtStop < assnNode.dtStop)
		{
			XferActualSpanToRemainingSpan(assnNode, dtStop);
		}
		else
		{
			XferRemainingSpanToActualSpan(assnNode, dtStop);
		}
		RecomputeAssnFromStartDate(assnNode);
		if (IsFreeform(assnNode))
		{
			ConvertFreeformExceptionsToActualExceptions(assnNode);
		}
		return result;
	}

	public int RecomputeAssnFromResumeDate(AssnNode assnNode, TaskNode taskNode, DateTime dtOldResume)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!HasStarted(assnNode))
		{
			return RecomputeAssnFromStartDate(assnNode);
		}
		if (HasFinished(assnNode))
		{
			return result;
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		if (remainingWorkContour != null)
		{
			RelTime totalDuration = remainingWorkContour.TotalDuration;
			if (totalDuration != WinConst.s_zero_duration)
			{
				assnNode.dtFinish = GetDateEnd(assnNode, assnNode.dtResume, totalDuration);
			}
			else
			{
				assnNode.dtFinish = assnNode.dtResume;
			}
		}
		else
		{
			ULS.ShipAssertTag(1651534392u, ULSCat.msoulscat_PS_ProjectOperations, false, "RecomputeAssnFromStartDate: needs null contour implementation.");
		}
		return result;
	}

	public int LimitActualExceptions(AssnNode assnNode)
	{
		int result = 0;
		if (assnNode.wrkActual == 0.0)
		{
			assnNode.actualExceptions = null;
		}
		else
		{
			ContourExceptions actualExceptions = assnNode.actualExceptions;
			DateTime dtStop = assnNode.dtStop;
			int num = -1;
			if (actualExceptions != null)
			{
				num = actualExceptions.FindExceptionIndexAtOrAfter(dtStop);
			}
			if (num != -1 && num < actualExceptions.NumExceptions)
			{
				DateTime dtStart = actualExceptions.ExceptionArray[num].dtStart;
				RemoveExceptionsBetween(assnNode, actualExceptions.ExceptionArray[num].dtStart, WinConst.s_max_date);
				if (dtStart < dtStop)
				{
					actualExceptions.AddException(dtStart, dtStop);
				}
			}
		}
		return result;
	}

	public int ReduceRemainingWork(AssnNode assnNode, double wrk, bool fTS, bool fFixed)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		if (assnNode.HasFinished())
		{
			return result;
		}
		if (assnNode.wrkRemaining == 0.0 || remainingWorkContour == null)
		{
			return result;
		}
		if (wrk >= PeekRegularRemainingWork(assnNode))
		{
			ContourConst.ContourType type = remainingWorkContour.Type;
			remainingWorkContour.ClearContour();
			remainingWorkContour.Type = type;
			if (wrk >= assnNode.wrkRemaining)
			{
				RecomputeAssnFromRemainingContour(assnNode);
				assnNode.wrkRemainingOvt = 0.0;
				assnNode.wrkRemaining = 0.0;
				assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
				if (assnNode.wrkActual > 0.0)
				{
					assnNode.dtActualFinish = assnNode.dtFinish;
				}
			}
			else
			{
				double num = assnNode.wrkRemaining - wrk;
				RecomputeAssnFromRemainingContour(assnNode);
				assnNode.wrkRemainingOvt = num;
				assnNode.wrkRemaining = num;
				assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
			}
		}
		else
		{
			ContourConst.ContourType type2 = remainingWorkContour.Type;
			if (IsFixedDuration(assnNode) || IsFreeform(assnNode) || IsAnchoredDuration(assnNode) || (IsUnAssigned(assnNode) && CanRollupAssn(assnNode)))
			{
				if ((!fTS && (IsFixedDuration(assnNode) || IsFreeform(assnNode))) || (fTS && fFixed && (IsPureFixedDuration(assnNode) || IsFreeform(assnNode))) || (IsAnchoredDuration(assnNode) && !fTS) || (IsUnAssigned(assnNode) && CanRollupAssn(assnNode)))
				{
					RelTime totalDuration = remainingWorkContour.TotalDuration;
					double totalValue = remainingWorkContour.TotalValue;
					if (totalDuration > RelTime.op_Implicit(0))
					{
						remainingWorkContour.ScaleLoadVSNewWork(totalValue - wrk);
					}
					else
					{
						remainingWorkContour.SetContourLoadByValue(type2, assnNode.units, totalValue - wrk, fFixedMaterialUnits: false);
					}
				}
				else if (fTS)
				{
					remainingWorkContour.TruncateValue(wrk);
				}
			}
			else if (HasDynamicContour(assnNode))
			{
				remainingWorkContour.SetContourLoadByValue(remainingWorkContour.Type, assnNode.units, remainingWorkContour.TotalValue - wrk, fFixedMaterialUnits: false);
			}
			else
			{
				remainingWorkContour.TruncateValue(wrk);
			}
			RecomputeAssnFromRemainingContour(assnNode);
		}
		RecomputeStopDate(assnNode);
		return result;
	}

	public int ReduceRemainingOvtWork(AssnNode assnNode, double wrk, bool fTS, bool fFixed)
	{
		int result = 0;
		double wrkRemainingOvt = assnNode.wrkRemainingOvt;
		if (wrk <= wrkRemainingOvt)
		{
			assnNode.wrkRemainingOvt = wrkRemainingOvt - wrk;
			assnNode.wrkRemaining -= wrk;
			assnNode.wrkTotal -= wrk;
		}
		else
		{
			assnNode.wrkRemainingOvt = 0.0;
			assnNode.wrkRemaining -= wrkRemainingOvt;
			assnNode.wrkTotal -= wrkRemainingOvt;
			double num = wrk - wrkRemainingOvt;
			if (num <= assnNode.wrkRemaining)
			{
				ReduceRemainingWork(assnNode, num, fTS: false, fFixed);
			}
			else
			{
				ReduceRemainingWork(assnNode, assnNode.wrkRemaining, fTS: false, fFixed);
			}
		}
		return result;
	}

	public int ReduceActualOvtWork(AssnNode assnNode, double wrk)
	{
		int result = 0;
		if (wrk == 0.0)
		{
			return result;
		}
		if (!HasStarted(assnNode) && assnNode.wrkActualOvt == 0.0)
		{
			return result;
		}
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		if (actualOvtWorkContour == null)
		{
			return result;
		}
		if (wrk >= assnNode.wrkActualOvt)
		{
			actualOvtWorkContour.ClearContour();
		}
		else if (IsFixedDuration(assnNode) || IsAnchoredDuration(assnNode))
		{
			double valueNew = assnNode.wrkActualOvt - wrk;
			if (assnNode.wrkActualOvt != actualOvtWorkContour.TotalValue)
			{
				throw new ArgumentException("assert--- some consistency error");
			}
			actualOvtWorkContour.ScaleLoadVSNewWork(valueNew);
		}
		else
		{
			actualOvtWorkContour.TruncateValue(wrk);
		}
		RecomputeAssnFromActualOvtContour(assnNode);
		NormalizeContour(assnNode);
		return result;
	}

	public int ReduceActualWork(AssnNode assnNode, double wrk)
	{
		int result = 0;
		if (wrk == 0.0)
		{
			return result;
		}
		if (!HasStarted(assnNode) || assnNode.wrkActual == 0.0)
		{
			return result;
		}
		if (wrk > PeekRegularActualWork(assnNode))
		{
			double num = wrk - PeekRegularActualWork(assnNode);
			CturWork actualWorkContour = assnNode.actualWorkContour;
			actualWorkContour.ClearContour();
			RecomputeAssnFromActualContour(assnNode);
			if (num >= assnNode.wrkActual)
			{
				CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
				actualOvtWorkContour.ClearContour();
				return RecomputeAssnFromActualOvtContour(assnNode);
			}
			double num2 = assnNode.wrkActual - num;
			result = RecomputeAssnFromActualContour(assnNode);
			return ReduceActualOvtWork(assnNode, assnNode.wrkActualOvt - num2);
		}
		CturWork actualWorkContour2 = assnNode.actualWorkContour;
		if (IsFixedDuration(assnNode) || IsAnchoredDuration(assnNode))
		{
			double valueNew = actualWorkContour2.TotalValue - wrk;
			actualWorkContour2.ScaleLoadVSNewWork(valueNew);
		}
		else
		{
			actualWorkContour2.TruncateValue(wrk);
		}
		return RecomputeAssnFromActualContour(assnNode);
	}

	public int IncreaseRemainingWork(AssnNode assnNode, double wrk)
	{
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork cturWork = assnNode.remainingWorkContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		double num = assnNode.units;
		if (wrk == 0.0)
		{
			return result;
		}
		if (taskNode == null)
		{
			throw new ArgumentException("assert - bigtime error");
		}
		if (cturWork == null)
		{
			cturWork = (assnNode.remainingWorkContour = new CturWork());
		}
		if (num == 0.0)
		{
			num = 10000.0;
		}
		if (HasFinished(assnNode) || cturWork.TotalValue == 0.0)
		{
			if (IsFixedMaterialUnits(assnNode) && !taskNode.fMilestone && assnNode.actualWorkContour != null)
			{
				num = CommonFunc.ComputeUnitsFromLoad(assnNode.actualWorkContour.MaxLoad);
			}
			if ((IsFixedDuration(assnNode) || IsFreeform(assnNode) || IsAnchoredDuration(assnNode)) && assnNode.wrkActual == 0.0)
			{
				DateTime s_bad_date = WinConst.s_bad_date;
				s_bad_date = ((!TaskCntr.IsInProgressTask(taskNode) || CommonFunc.IsBadDate(taskNode.dtResume)) ? TaskCntr.GetStart(taskNode) : taskNode.dtResume);
				RelTime val = WorkTimeBetween(assnNode, s_bad_date, TaskCntr.GetFinish(taskNode));
				if (val > RelTime.op_Implicit(0))
				{
					cturWork.SetContourValueBySpan(cturWork.Type, wrk, val);
					if (CommonFunc.IsBadDate(s_bad_date))
					{
						throw new ArgumentException("assert - bigtime error");
					}
					if (base.doc.IsScheduleFromStart())
					{
						assnNode.durDelay = WorkTimeBetween(assnNode, TaskCntr.GetStart(taskNode), s_bad_date);
					}
				}
				else
				{
					CturWork actualWorkContour = assnNode.actualWorkContour;
					if (assnNode.fMaterial && IsFixedMaterialUnits(assnNode))
					{
						if (HasFinished(assnNode) && actualWorkContour != null && actualWorkContour.TotalDuration != RelTime.op_Implicit(0) && actualWorkContour.TotalValue != 0.0)
						{
							num = CommonFunc.ComputeUnitsFromLoad(actualWorkContour.MaxLoad);
							cturWork.SetContourLoadByValue(cturWork.Type, num, wrk, fFixedMaterialUnits: false);
						}
						else
						{
							val = RelTime.FromMinutes(base.doc.GetMinsPerDay());
							cturWork.SetContourValueBySpan(ContourConst.ContourType.s_ctur_type_flat, wrk, val);
						}
					}
					else
					{
						cturWork.SetContourLoadByValue(cturWork.Type, num, wrk, fFixedMaterialUnits: false);
					}
				}
			}
			else if (IsFixedDuration(assnNode) || IsFreeform(assnNode))
			{
				DateTime s_bad_date2 = WinConst.s_bad_date;
				s_bad_date2 = ((!TaskCntr.IsInProgressTask(taskNode) || CommonFunc.IsBadDate(taskNode.dtResume)) ? TaskCntr.GetStart(taskNode) : taskNode.dtResume);
				if (s_bad_date2 > TaskCntr.GetFinish(taskNode) || s_bad_date2 < TaskCntr.GetStart(taskNode))
				{
					throw new ArgumentException("assert - resume_computation error");
				}
				RelTime val2 = WorkTimeBetween(assnNode, s_bad_date2, TaskCntr.GetFinish(taskNode));
				if (val2 > RelTime.op_Implicit(0) && cturWork.TotalValue > 0.0)
				{
					cturWork.SetContourValueBySpan(cturWork.Type, wrk, val2);
				}
				else
				{
					cturWork.SetContourLoadByValue(cturWork.Type, num, wrk, fFixedMaterialUnits: false);
				}
			}
			else
			{
				cturWork.SetContourLoadByValue(cturWork.Type, num, wrk, fFixedMaterialUnits: false);
			}
		}
		else if (IsAnchoredDuration(assnNode) || (IsUnAssigned(assnNode) && CanRollupAssn(assnNode)))
		{
			RelTime totalDuration = cturWork.TotalDuration;
			if (!(totalDuration > RelTime.op_Implicit(0)))
			{
				RemainingWorkSpansTaskDur(assnNode, cturWork.TotalValue + wrk, taskNode);
				return result;
			}
			cturWork.ScaleLoadVSNewWork(cturWork.TotalValue + wrk);
			AdjustWorkForMaxUnits(assnNode);
		}
		else if (IsFixedDuration(assnNode) || IsFreeform(assnNode))
		{
			RelTime totalDuration2 = cturWork.TotalDuration;
			if ((!(totalDuration2 > RelTime.op_Implicit(0)) || HasDynamicContour(assnNode)) && !TaskCntr.IsSummary(taskNode))
			{
				RemainingWorkSpansTaskDur(assnNode, cturWork.TotalValue + wrk, taskNode);
				return result;
			}
			cturWork.ScaleLoadVSNewWork(cturWork.TotalValue + wrk);
			AdjustWorkForMaxUnits(assnNode);
		}
		else
		{
			double num2 = cturWork.TotalValue + wrk;
			RelTime contourEndTime = cturWork.ContourEndTime;
			RelTime val3 = cturWork.ExtendByWorkAndUnits(wrk, assnNode.units);
			if (val3 >= WinConst.s_max_duration && cturWork.TotalValue < num2)
			{
				cturWork.RemoveValuesBetween(contourEndTime, val3);
				return 134234113;
			}
		}
		RecomputeUnits(assnNode);
		RecomputeAssnFromRemainingContour(assnNode);
		if (assnNode.wrkRemaining > 0.0)
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		RecomputeStopDate(assnNode);
		return result;
	}

	public int IncreaseRemainingOvtWork(AssnNode assnNode, double wrk)
	{
		int result = 0;
		if (wrk != 0.0)
		{
			assnNode.wrkRemainingOvt += wrk;
			assnNode.wrkRemaining += wrk;
			assnNode.wrkTotal += wrk;
			assnNode.dtActualFinish = WinConst.s_bad_date;
			result = RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	public int RemainingWorkChanged(AssnNode assnNode)
	{
		int num = 0;
		double wrkRemaining = assnNode.wrkRemaining;
		RecomputeTotalWork(assnNode);
		if (wrkRemaining != WinConst.s_zero_work)
		{
			if (HasFinished(assnNode))
			{
				assnNode.dtActualFinish = WinConst.s_bad_date;
			}
			TaskCntr taskCntr = base.doc.GetTaskCntr();
			TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
			if (TaskCntr.IsCompleted(taskNode))
			{
				taskNode.dtActualFinish = WinConst.s_bad_date;
			}
		}
		num = Int64ContourEx.RemainingWorkChanged(assnNode, this);
		RecomputeAssnFromRemainingContour(assnNode);
		return num;
	}

	public int CreateDurGapIfRequired(AssnNode assnNode)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (!IsFreeform(assnNode))
		{
			return 0;
		}
		CturWork actualWorkContour = assnNode.actualWorkContour;
		DateTime s_bad_date = WinConst.s_bad_date;
		if (actualWorkContour != null)
		{
			RelTime val = actualWorkContour.TrimTrailingZero();
			if (val != WinConst.s_zero_duration)
			{
				s_bad_date = GetDateStart(assnNode, assnNode.dtStop, val);
				s_bad_date = GetPrevFinishDate(assnNode, s_bad_date);
				assnNode.dtStop = s_bad_date;
			}
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		DateTime s_bad_date2 = WinConst.s_bad_date;
		if (remainingWorkContour != null)
		{
			RelTime val2 = actualWorkContour.TrimInitialZero();
			if (val2 != WinConst.s_zero_duration)
			{
				s_bad_date2 = GetDateEnd(assnNode, assnNode.dtResume, val2);
				s_bad_date2 = GetNextStartDate(assnNode, s_bad_date2);
				assnNode.dtResume = s_bad_date2;
			}
		}
		return result;
	}

	public int ConvertDurGapIntoSplit(AssnNode assnNode)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (CommonFunc.IsBadDate(assnNode.dtStop) || CommonFunc.IsBadDate(assnNode.dtResume))
		{
			return 134217757;
		}
		if (assnNode.dtStop > assnNode.dtResume)
		{
			return 134234118;
		}
		bool fRollup = TaskCntr.CanRollupAssn(taskNode);
		taskCntr.SetRollupAssn(taskNode, fRollup: true);
		double periodWork = GetPeriodWork(assnNode, assnNode.dtStop, assnNode.dtResume);
		taskCntr.SetRollupAssn(taskNode, fRollup);
		if (periodWork != WinConst.s_zero_work)
		{
			return result;
		}
		RelTime s_zero_duration = WinConst.s_zero_duration;
		s_zero_duration = WorkTimeBetween(assnNode, assnNode.dtStop, assnNode.dtResume);
		if (WinConst.s_zero_duration == s_zero_duration)
		{
			return 0;
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CturWork cturWork = new CturWork();
		if (cturWork == null)
		{
			return 134217735;
		}
		cturWork.CreateSimpleContour(0.0, s_zero_duration);
		remainingWorkContour.InsertContour(cturWork, RelTime.op_Implicit(0), fZeroOK: true);
		DateTime s_bad_date = WinConst.s_bad_date;
		s_bad_date = GetNextStartDate(assnNode, assnNode.dtStop);
		assnNode.dtResume = s_bad_date;
		return result;
	}

	public int XferActualSpanToRemainingSpan(AssnNode assnNode, DateTime dtStop)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		DateTime dateTime = assnNode.dtActualStart;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		if (taskNode == null)
		{
			return 134217743;
		}
		assnNode.calCache = GetCalendarFunctionality(assnNode);
		try
		{
			if (actualWorkContour == null && assnNode.wrkActual > 0.0)
			{
				CreateActContourFromActWork(assnNode);
				CreateActOvtContourFromActOvtWork(assnNode);
				actualWorkContour = assnNode.actualWorkContour;
				actualOvtWorkContour = assnNode.actualOvtWorkContour;
			}
			if (TaskCntr.IsValidResume(taskNode) && taskCntr.NumAssns(taskNode) == 1)
			{
				TaskCntr.SetTaskResumeValid(taskNode, fValid: false);
			}
			if (CommonFunc.IsBadDate(dateTime))
			{
				dateTime = assnNode.dtStart;
			}
			if (dtStop < assnNode.dtStart)
			{
				dtStop = dateTime;
			}
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			if (remainingWorkContour == null || (remainingWorkContour != null && remainingWorkContour.TotalValue == 0.0))
			{
				CreateRemainingWorkContour(assnNode, fForLoad: false);
				remainingWorkContour = assnNode.remainingWorkContour;
			}
			s_zero_duration = ActualWorkTimeBetween(assnNode, dateTime, dtStop, fRestrict: false);
			ConvertDurGapIntoSplit(assnNode);
			CturWork cturWork = new CturWork();
			cturWork.CutSpanToContour(actualWorkContour, s_zero_duration, actualWorkContour.TotalDuration, IsFixedDuration(assnNode));
			RecomputeAssnFromActualContour(assnNode);
			if (actualOvtWorkContour != null)
			{
				RelTime totalDuration = actualOvtWorkContour.TotalDuration;
				if (s_zero_duration < totalDuration)
				{
					double valueBetween = actualOvtWorkContour.GetValueBetween(s_zero_duration, totalDuration, WinConst.s_zero_duration);
					actualOvtWorkContour.RemoveValuesBetween(s_zero_duration, totalDuration);
					if (valueBetween != 0.0)
					{
						assnNode.wrkRemaining += valueBetween;
						assnNode.wrkRemainingOvt += valueBetween;
					}
					RecomputeAssnFromActualOvtContour(assnNode);
				}
			}
			if (assnNode.actualWorkContour.TotalDuration == WinConst.s_zero_duration)
			{
				cturWork.TrimTrailingZero();
				assnNode.dtResume = WinConst.s_bad_date;
			}
			if (assnNode.dtResume < assnNode.dtStop)
			{
				assnNode.dtResume = WinConst.s_bad_date;
			}
			remainingWorkContour.InsertContour(cturWork, RelTime.op_Implicit(0), IsFixedDuration(assnNode));
			remainingWorkContour.TrimTrailingZero();
			if (assnNode.actualExceptions != null)
			{
				LimitActualExceptions(assnNode);
			}
			RecomputeAssnFromRemainingContour(assnNode);
			if (actualWorkContour.TotalValue == 0.0 && actualOvtWorkContour != null && actualOvtWorkContour.TotalValue == 0.0)
			{
				RelTime val = remainingWorkContour.TrimInitialZero();
				if (val != WinConst.s_zero_duration)
				{
					assnNode.durDelay += val;
					result = RecomputeAssnFromDelay(assnNode);
				}
			}
			else
			{
				RelTime durSpan = remainingWorkContour.TrimInitialZero();
				assnNode.dtResume = GetDateEnd(assnNode, assnNode.dtStop, durSpan);
				assnNode.dtResume = DateAlign(assnNode, assnNode.dtResume);
				RelTime totalDuration2 = remainingWorkContour.TotalDuration;
				GetDateEnd(assnNode, assnNode.dtResume, totalDuration2);
			}
		}
		finally
		{
			assnNode.calCache = null;
		}
		return result;
	}

	public int XferRemainingSpanToActualSpan(AssnNode assnNode, DateTime dtStop)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (dtStop <= GetRemainderStartDate(assnNode))
		{
			return result;
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		RelTime val = WinConst.s_zero_duration;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		RelTime s_zero_duration2 = WinConst.s_zero_duration;
		CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
		if (calendarFunctionality == null)
		{
			return 134217743;
		}
		assnNode.calCache = calendarFunctionality;
		try
		{
			ConvertDurGapIntoSplit(assnNode);
			double periodRemainingOvtWork = GetPeriodRemainingOvtWork(assnNode, GetRemainderStartDate(assnNode), dtStop);
			if (HasStarted(assnNode))
			{
				DateTime dateTime = ((actualWorkContour == null) ? assnNode.dtStop : GetDateEnd(assnNode, GetActualContourStartDate(assnNode), actualWorkContour.TotalDuration));
				if (dateTime <= GetRemainderStartDate(assnNode))
				{
					val = ((assnNode.fMaterial || HasTaskCalendar(assnNode)) ? WorkTimeBetween(assnNode, dateTime, GetRemainderStartDate(assnNode)) : calendarFunctionality.WorkTimeBetween(dateTime, GetRemainderStartDate(assnNode)));
				}
			}
			else
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (remainingWorkContour != null)
			{
				s_zero_duration = ((assnNode.fMaterial || HasTaskCalendar(assnNode)) ? WorkTimeBetween(assnNode, GetRemainderStartDate(assnNode), dtStop) : calendarFunctionality.WorkTimeBetween(GetRemainderStartDate(assnNode), dtStop));
				CturWork cturWork = new CturWork();
				if (s_zero_duration >= remainingWorkContour.TotalDuration)
				{
					cturWork.CopyFrom(remainingWorkContour);
					remainingWorkContour.ClearContour();
				}
				else if (actualWorkContour != null && actualWorkContour.TotalValue != 0.0)
				{
					cturWork.CutSpanToContour(remainingWorkContour, WinConst.s_zero_duration, s_zero_duration, fZeroOK: true);
				}
				else
				{
					cturWork.CutSpanToContour(remainingWorkContour, WinConst.s_zero_duration, s_zero_duration, fZeroOK: false);
				}
				RecomputeAssnFromRemainingContour(assnNode);
				CturWork cturWork2 = cturWork;
				if (actualWorkContour != null)
				{
					s_zero_duration2 = actualWorkContour.TotalDuration;
					if (val != WinConst.s_zero_duration)
					{
						actualWorkContour.SetValueBetween(s_zero_duration2, s_zero_duration2 + val, 0.0);
						s_zero_duration2 = actualWorkContour.TotalDuration;
						assnNode.dtStop = GetDateEnd(assnNode, assnNode.dtStart, s_zero_duration2);
						assnNode.dtResume = GetNextStartDate(assnNode, assnNode.dtStop);
					}
					actualWorkContour.PasteContour(cturWork2, s_zero_duration2);
				}
				else if (cturWork2 != null)
				{
					actualWorkContour = new CturWork();
					actualWorkContour.CopyFrom(cturWork2);
					assnNode.actualWorkContour = actualWorkContour;
				}
				RecomputeAssnFromActualContour(assnNode);
				if (periodRemainingOvtWork != 0.0)
				{
					if (cturWork2.TotalValue == 0.0)
					{
						cturWork2.SetValueBetween(RelTime.op_Implicit(0), cturWork2.TotalDuration, periodRemainingOvtWork);
					}
					else
					{
						cturWork2.ScaleLoadVSNewWork(periodRemainingOvtWork);
					}
					CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
					if (actualOvtWorkContour == null)
					{
						CreateActOvtContourFromActOvtWork(assnNode);
						actualOvtWorkContour = assnNode.actualOvtWorkContour;
					}
					s_zero_duration2 = actualOvtWorkContour.TotalDuration;
					assnNode.wrkRemainingOvt -= periodRemainingOvtWork;
					assnNode.wrkRemaining -= periodRemainingOvtWork;
					assnNode.wrkTotal -= periodRemainingOvtWork;
					actualOvtWorkContour.PasteContour(cturWork2, s_zero_duration2);
					assnNode.actualOvtWorkContour = actualOvtWorkContour;
					RecomputeAssnFromActualOvtContour(assnNode);
				}
			}
			else
			{
				result = 134234112;
			}
		}
		finally
		{
			assnNode.calCache = null;
		}
		return result;
	}

	public int XferRemainingWorkToActualWork(AssnNode assnNode, double wrk)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		DateTime dateTime = ComputeRemainingWorkEnd(assnNode, wrk);
		if (!CommonFunc.IsBadDate(dateTime) && (PeekRegularRemainingWork(assnNode) != 0.0 || dateTime > GetRemainderStartDate(assnNode)))
		{
			XferRemainingSpanToActualSpan(assnNode, dateTime);
		}
		else if (PeekRegularRemainingWork(assnNode) == 0.0)
		{
			double num = wrk;
			CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
			double units = 600000000000.0;
			if (assnNode.wrkRemainingOvt < wrk)
			{
				num = assnNode.wrkRemainingOvt;
			}
			if (num == 0.0)
			{
				return result;
			}
			assnNode.wrkRemainingOvt -= num;
			assnNode.wrkRemaining -= num;
			if (assnNode.actualOvtWorkContour == null)
			{
				assnNode.actualOvtWorkContour = new CturWork();
				actualOvtWorkContour = assnNode.actualOvtWorkContour;
			}
			assnNode.actualOvtWorkContour.TrimTrailingZero();
			DateTime remainderStartDate = GetRemainderStartDate(assnNode);
			RelTime val = ActualWorkTimeBetween(assnNode, assnNode.dtStart, remainderStartDate, fRestrict: false);
			RelTime totalDuration = actualOvtWorkContour.TotalDuration;
			RelTime val2 = CommonFunc.ComputeDuration(num, units);
			if (val2.Units < 10)
			{
				val2.Units = 10;
			}
			if (val - totalDuration < val2)
			{
				if (totalDuration > val2)
				{
					int num2 = RelTime.op_Implicit(totalDuration - val2);
					double value = num + actualOvtWorkContour.GetValueBetween(RelTime.op_Implicit(num2), totalDuration, WinConst.s_zero_duration);
					actualOvtWorkContour.SetValueBetween(RelTime.op_Implicit(num2), totalDuration, value);
				}
				else
				{
					actualOvtWorkContour.SetValueBetween(WinConst.s_zero_duration, val2, num + actualOvtWorkContour.TotalValue);
				}
			}
			else
			{
				actualOvtWorkContour.SetValueBetween(totalDuration, val, num);
			}
			RecomputeAssnFromActualOvtContour(assnNode);
			NormalizeContour(assnNode);
		}
		else
		{
			XferRemainingSpanToActualSpan(assnNode, assnNode.dtFinish);
		}
		if (IsFreeform(assnNode))
		{
			ConvertFreeformExceptionsToActualExceptions(assnNode);
		}
		return result;
	}

	public int XferActualWorkToRemainingWork(AssnNode assnNode, double wrk)
	{
		int num = 0;
		DateTime dtStop = ComputeActualWorkEnd(assnNode, assnNode.wrkActual - wrk);
		assnNode.wrkActual -= wrk;
		num = XferActualSpanToRemainingSpan(assnNode, dtStop);
		RecomputeAssnFromActualContour(assnNode);
		RecomputeAssnFromRemainingContour(assnNode);
		return RecomputeAssnFromStartDate(assnNode);
	}

	public int XferRemainingWorkToActualOvtWork(AssnNode assnNode, double wrk)
	{
		int result = 0;
		double num = wrk;
		if (num == 0.0)
		{
			return result;
		}
		if (num > assnNode.wrkRemaining)
		{
			num = assnNode.wrkRemaining;
		}
		if (!HasStarted(assnNode))
		{
			assnNode.dtActualStart = assnNode.dtStart;
		}
		if (num > assnNode.wrkRemainingOvt)
		{
			double wrkRemainingOvt = assnNode.wrkRemainingOvt;
			assnNode.wrkRemainingOvt = num;
			RecomputeAssnFromRemainingOvtWork(assnNode, wrkRemainingOvt);
		}
		XferRemainingOvtWorkToActualOvtWork(assnNode, num);
		return result;
	}

	public int XferRemainingOvtWorkToActualOvtWork(AssnNode assnNode, double wrk)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
		if (wrk == 0.0)
		{
			return result;
		}
		if (actualOvtWorkContour == null)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
			actualOvtWorkContour = assnNode.actualOvtWorkContour;
		}
		if (actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
			actualWorkContour = assnNode.actualWorkContour;
		}
		if (actualOvtWorkContour != null)
		{
			actualOvtWorkContour.TrimTrailingZero();
			RelTime totalDuration = actualOvtWorkContour.TotalDuration;
			double units = 600000000000.0;
			RelTime val = CommonFunc.ComputeDuration(wrk, units);
			RelTime val2 = WinConst.s_zero_duration;
			TimeSpan timeSpan = new TimeSpan(600000000L);
			if (TaskCntr.IsFixedDuration(taskNode) && assnNode.wrkRemaining == wrk)
			{
				AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
				if (taskAssignments != null && taskAssignments.Length == 1)
				{
					DateTime dateTime = taskNode.dtResume;
					if (CommonFunc.IsBadDate(dateTime) || dateTime > TaskCntr.GetFinish(taskNode))
					{
						dateTime = TaskCntr.GetStart(taskNode);
					}
					val = WorkTimeBetween(assnNode, dateTime, TaskCntr.GetFinish(taskNode));
					if (val != WinConst.s_zero_duration)
					{
						units = CommonFunc.ComputeUnits(wrk, val, relativeDuration: false);
					}
				}
			}
			if (((RelTime)(ref val)).ToTimeSpan() < timeSpan)
			{
				((RelTime)(ref val))._002Ector(timeSpan);
			}
			if (actualWorkContour.TotalDuration > totalDuration)
			{
				val2 = actualWorkContour.TotalDuration - totalDuration;
			}
			if (val < val2)
			{
				val = val2;
			}
			actualOvtWorkContour.SetValueBetween(totalDuration, totalDuration + val, wrk);
			assnNode.wrkRemainingOvt -= wrk;
			assnNode.wrkRemaining -= wrk;
			assnNode.wrkTotal -= wrk;
			result = RecomputeAssnFromActualOvtContour(assnNode);
			NormalizeContour(assnNode);
			assnNode.dtActualStart = assnNode.dtStart;
		}
		return result;
	}

	public void XferRemainingOvtWorkToRegWork(AssnNode assnNode, double wrkXfer)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (wrkXfer > assnNode.wrkRemainingOvt)
		{
			wrkXfer = assnNode.wrkRemainingOvt;
		}
		if (assnNode.remainingWorkContour == null)
		{
			CreateRemainingWorkContour(assnNode, fForLoad: false);
		}
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		if (remainingWorkContour.TotalValue == 0.0)
		{
			double num = assnNode.units;
			if (num == 0.0)
			{
				num = 10000.0;
			}
			ContourConst.ContourType type = remainingWorkContour.Type;
			if (assnNode.wrkActual != 0.0)
			{
				type = ContourConst.ContourType.s_ctur_type_flat;
			}
			remainingWorkContour.SetContourLoadByValue(type, num, wrkXfer, fFixedMaterialUnits: false);
		}
		else
		{
			double num2 = remainingWorkContour.TotalValue + wrkXfer;
			if (IsFixedDuration(assnNode) || IsAnchoredDuration(assnNode))
			{
				remainingWorkContour.ScaleLoadVSNewWork(num2);
			}
			else
			{
				remainingWorkContour.ScaleDurVSNewWork(num2);
			}
		}
		assnNode.wrkRemainingOvt -= wrkXfer;
		assnNode.wrkOvertime -= wrkXfer;
		RecomputeAssnFromRemainingContour(assnNode);
	}

	public void XferActualOvtWorkToActualWork(AssnNode assnNode, double wrkXfer)
	{
		if (wrkXfer > assnNode.wrkActualOvt)
		{
			wrkXfer = assnNode.wrkActualOvt;
		}
		if (assnNode.actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
		}
		if (assnNode.actualOvtWorkContour == null)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
		}
		assnNode.actualOvtWorkContour.XferWork(assnNode.actualWorkContour, wrkXfer);
		RecomputeAssnFromActualContour(assnNode);
		RecomputeAssnFromActualOvtContour(assnNode);
	}

	public int XferRegularActualWorkToActualOvtWork(AssnNode assnNode, double wrk)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		double num = wrk;
		double totalValue = actualWorkContour.TotalValue;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		if (num == 0.0)
		{
			return result;
		}
		if (actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
			actualWorkContour = assnNode.actualWorkContour;
		}
		if (actualOvtWorkContour == null)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
			actualOvtWorkContour = assnNode.actualOvtWorkContour;
		}
		if (actualWorkContour == null || actualOvtWorkContour == null)
		{
			result = 134217735;
			throw new ArgumentException("assert- when does this happen");
		}
		if (num > totalValue)
		{
			num = totalValue;
		}
		s_zero_duration = ((num != totalValue) ? actualWorkContour.GetDurEndAtValue(RelTime.op_Implicit(0), num) : actualWorkContour.TotalDuration);
		CturWork cturWork = new CturWork();
		cturWork.CutSpanToContour(actualWorkContour, WinConst.s_zero_duration, s_zero_duration, fZeroOK: false);
		actualWorkContour.InsertValue(RelTime.op_Implicit(0), s_zero_duration, 0.0, (ContourSegmentFlags)0);
		actualOvtWorkContour.SuperposeContour(WinConst.s_zero_duration, cturWork, WinConst.s_zero_duration, cturWork.TotalDuration, fZeroOK: false);
		RecomputeAssnFromActualContour(assnNode);
		RecomputeAssnFromActualOvtContour(assnNode);
		return result;
	}

	public int XferActualOvtWorkToRemainingOvtWork(AssnNode assnNode, double wrk)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		double num = wrk;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		if (num > assnNode.wrkActualOvt)
		{
			num = assnNode.wrkActualOvt;
		}
		if (num == 0.0)
		{
			return result;
		}
		if (actualOvtWorkContour == null)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
			actualOvtWorkContour = assnNode.actualOvtWorkContour;
		}
		if (!CommonFunc.IsSameWork(assnNode.wrkActualOvt, actualOvtWorkContour.TotalValue))
		{
			throw new ArgumentException("assert- sched error");
		}
		RelTime totalDuration = actualOvtWorkContour.TotalDuration;
		double num2 = actualOvtWorkContour.TotalValue - num;
		RelTime val;
		if (num2 <= 0.0)
		{
			val = WinConst.s_zero_duration;
		}
		else
		{
			val = actualOvtWorkContour.ComputeWorkStart(totalDuration, num);
			if (val == WinConst.s_bad_duration)
			{
				val = WinConst.s_zero_duration;
			}
		}
		actualOvtWorkContour.RemoveValuesBetween(val, totalDuration);
		actualOvtWorkContour.SetLastValue(num2);
		assnNode.dtResume = WinConst.s_bad_date;
		RecomputeAssnFromActualOvtContour(assnNode);
		if (assnNode.wrkActual == 0.0)
		{
			assnNode.dtActualStart = WinConst.s_bad_date;
		}
		assnNode.wrkRemainingOvt += num;
		assnNode.wrkRemaining += num;
		assnNode.wrkTotal += num;
		if (assnNode.wrkTotal != assnNode.wrkRemaining + assnNode.wrkActual)
		{
			throw new ArgumentException("assert- big-sched-error");
		}
		NormalizeContour(assnNode);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
			if (!taskCntr.HasActualAssns(GetTaskAssignments(taskNode)))
			{
				taskNode.dtActualStart = WinConst.s_bad_date;
			}
			return 134217734;
		}
		return result;
	}

	public int RecomputeAssnFromTaskDates(AssnNode assnNode)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr != null)
		{
			result = taskCntr.RecomputeAssnFromTaskDates(assnNode);
		}
		return result;
	}

	public int RecomputeTaskDates(AssnNode assnNode, bool fAssignmentsChanging = false)
	{
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr != null)
		{
			TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
			AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
			num = taskCntr.RecomputeTaskWork(assnNode.taskGuid, fAssignmentsChanging);
			if (num == 0)
			{
				num = taskCntr.RecomputeTaskDates(taskNode, taskAssignments);
			}
			if (num == 0)
			{
				num = taskCntr.ComputePctComplete(taskNode);
			}
		}
		return num;
	}

	public AssnNode CreateAssignment(Guid guid, Guid taskGuid, Guid rscGuid, Guid docGuid)
	{
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		AssnNode assnNode = new AssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		RscCntr rscCntr = base.doc.GetRscCntr();
		GetCalCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(taskGuid);
		Guid[] allAssnForTask = base.doc.dataAccess.GetAllAssnForTask(base.doc.docGuid, taskNode.guid);
		RscNode rscNode = null;
		bool flag = false;
		bool flag2 = false;
		Guid guid2 = Guid.Empty;
		if (allAssnForTask != null && 0 < allAssnForTask.Length)
		{
			Guid guid3 = Guid.Empty;
			for (int i = 0; i < allAssnForTask.Length; i++)
			{
				if (!allAssnForTask[i].Equals(guid))
				{
					guid3 = allAssnForTask[i];
					break;
				}
			}
			if (!guid3.Equals(Guid.Empty))
			{
				AssnNode assnNode2 = base.doc.GetAssnCntr().FindAssnNode(guid3);
				if (assnNode2 != null)
				{
					guid2 = assnNode2.mgrGuid;
				}
			}
		}
		if (allAssnForTask == null)
		{
			int num = NumHelems();
			for (int j = 0; j < num; j++)
			{
				AssnNode node = GetNode(j);
				if (node != null && node.taskGuid == taskGuid && node.guid != guid)
				{
					flag2 = true;
					break;
				}
			}
		}
		else if (allAssnForTask.Length > 0)
		{
			flag2 = true;
		}
		if (rscGuid == Guid.Empty || rscGuid == WinConst.s_unassigned_guid)
		{
			rscNode = null;
			assnNode.rscGuid = WinConst.s_unassigned_guid;
			if (CommonFunc.IsZeroWork(taskNode.wrkRemaining) || !taskNode.EffortDriven)
			{
				taskNode.wrkTotal = 0.0;
				taskNode.wrkActual = 0.0;
				taskNode.wrkActualOvt = 0.0;
				taskNode.wrkOvertime = 0.0;
				taskNode.wrkRegular = 0.0;
				taskNode.wrkRemaining = 0.0;
				taskNode.wrkRemainingOvt = 0.0;
				taskNode.fAssnRollup = false;
			}
		}
		else
		{
			if (allAssnForTask != null && allAssnForTask.Length == 1)
			{
				AssnNode assnNode3 = base.doc.GetAssnCntr().FindAssnNode(allAssnForTask[0]);
				if (assnNode3 != null && assnNode3.guid == guid)
				{
					assnNode = assnNode3;
				}
			}
			rscNode = rscCntr.FindRscNode(rscGuid);
			if (rscNode == null)
			{
				return null;
			}
		}
		assnNode.taskGuid = taskGuid;
		assnNode.rscGuid = rscGuid;
		if (rscNode != null && rscNode.isEnt)
		{
			assnNode.ownerGuid = rscNode.defaultOwnerGuid;
		}
		else
		{
			assnNode.ownerGuid = Guid.Empty;
		}
		assnNode.projGuid = docGuid;
		assnNode.name = taskNode.name;
		assnNode.fNewAssn = true;
		assnNode.taskManagementFlags = 0;
		assnNode.fMaterial = rscCntr.IsMaterialResource(rscGuid);
		if (assnNode.fMaterial)
		{
			assnNode.fWork = false;
			assnNode.rateScale = 0;
		}
		IProjData projData = base.doc.GetProjData();
		assnNode.TrackingMode = projData.trackingMode;
		if (Guid.Empty.Equals(guid2))
		{
			guid2 = taskNode.mgrGuid;
		}
		if (Guid.Empty.Equals(guid2))
		{
			if (Guid.Empty.Equals(assnNode.mgrGuid) && !Guid.Empty.Equals(projData.managerGuid))
			{
				assnNode.mgrGuid = projData.managerGuid;
			}
		}
		else
		{
			assnNode.mgrGuid = guid2;
		}
		SetNodeDirty(assnNode, fDirty: true);
		if (FindProjNode(assnNode.guid) != null)
		{
			SetProjNode(assnNode.guid, assnNode);
		}
		else
		{
			AddElement(-1, new AssnHelem(assnNode));
		}
		if (taskNode.fFreeform)
		{
			assnNode.units = 9999.0;
			taskNode.WithAssns(GetTaskAssignmentsAfterCreate(taskNode, assnNode), delegate
			{
				FreeformAssignmentConnected(assnNode);
			});
			return assnNode;
		}
		assnNode.dtStart = GetNextStartDate(assnNode, TaskCntr.GetStart(taskNode));
		assnNode.dtFinish = GetPrevFinishDate(assnNode, TaskCntr.GetFinish(taskNode));
		assnNode.dtStop = assnNode.dtStart;
		assnNode.dtResume = assnNode.dtStart;
		bool flag3 = rscCntr.IsBudgetResource(rscGuid);
		assnNode.units = 10000.0;
		if (!IsUnAssigned(assnNode) && IsWorkResource(assnNode))
		{
			assnNode.units = RscCntr.GetDefaultUnits(rscCntr.GetRscNode(assnNode.rscGuid), assnNode.dtStart);
		}
		if (!flag3 && !flag2 && (allAssnForTask == null || (allAssnForTask != null && allAssnForTask.Length == 0)))
		{
			if (assnNode.fMaterial)
			{
				assnNode.wrkTotal = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assnNode.units);
			}
			else
			{
				assnNode.wrkTotal = CommonFunc.ComputeWork(TaskCntr.GetDuration(taskNode), assnNode.units);
			}
			assnNode.wrkRemainingOvt = 0.0;
			assnNode.wrkActual = 0.0;
			assnNode.wrkRemaining = assnNode.wrkTotal;
			assnNode.wrkActualOvt = 0.0;
			assnNode.wrkOvertime = 0.0;
			assnNode.wrkRegular = 0.0;
			assnNode.dtActualStart = WinConst.s_bad_date;
			assnNode.dtActualFinish = WinConst.s_bad_date;
			taskNode.actualWorkContour = null;
			if (assnNode.rscGuid == WinConst.s_unassigned_guid)
			{
				if (CommonFunc.IsZeroWork(taskNode.wrkRemaining) || !taskNode.EffortDriven)
				{
					taskNode.wrkTotal = 0.0;
					taskNode.wrkActual = 0.0;
					taskNode.wrkActualOvt = 0.0;
					taskNode.wrkOvertime = 0.0;
					taskNode.wrkRegular = 0.0;
					taskNode.wrkRemaining = 0.0;
					taskNode.wrkRemainingOvt = 0.0;
					taskNode.fAssnRollup = false;
				}
			}
			else
			{
				taskNode.fAssnRollup = true;
			}
			flag = true;
		}
		else if (!flag3)
		{
			if (taskNode != null && TaskCntr.GetStart(taskNode) < TaskCntr.GetFinish(taskNode))
			{
				TaskCntr.SetDuration(taskNode, WorkTimeBetween(assnNode, assnNode.dtStart, assnNode.dtFinish));
				taskNode.durRemaining = TaskCntr.GetDuration(taskNode);
			}
			if (assnNode.fMaterial)
			{
				assnNode.wrkTotal = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assnNode.units);
			}
			else
			{
				assnNode.wrkTotal = CommonFunc.ComputeWork(TaskCntr.GetDuration(taskNode), assnNode.units);
			}
			assnNode.wrkRemaining = assnNode.wrkTotal;
			assnNode.wrkActual = 0.0;
			assnNode.dtActualStart = WinConst.s_bad_date;
			assnNode.dtActualFinish = WinConst.s_bad_date;
		}
		else
		{
			ULS.ShipAssertTag(926316146u, ULSCat.msoulscat_PS_ProjectOperations, flag3);
			assnNode.wrkTotal = 0.0;
			assnNode.wrkRemaining = 0.0;
			assnNode.wrkActual = 0.0;
			assnNode.dtActualStart = WinConst.s_bad_date;
			assnNode.dtActualFinish = WinConst.s_bad_date;
		}
		if (assnNode.wrkRemaining != 0.0)
		{
			CreateRemainingWorkContour(assnNode, fForLoad: false);
			assnNode.remainingWorkContour.Type = ContourConst.ContourType.s_ctur_type_flat;
		}
		if (assnNode.wrkActual != 0.0)
		{
			CreateActContourFromActWork(assnNode);
		}
		if (assnNode.wrkActualOvt != 0.0)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
		}
		if (!IsUnAssigned(assnNode))
		{
			taskNode.fAssnRollup = true;
		}
		if (!IsUnAssigned(assnNode) && !flag && (CommonFunc.IsZeroWork(taskNode.wrkRemaining) || !taskNode.EffortDriven))
		{
			taskNode.wrkActual += assnNode.wrkActual;
			taskNode.wrkActualOvt += assnNode.wrkActualOvt;
			taskNode.wrkRemaining += assnNode.wrkRemaining;
			taskNode.wrkRemainingOvt += assnNode.wrkRemainingOvt;
			taskNode.wrkTotal += assnNode.wrkTotal;
		}
		taskNode.dtActualFinish = WinConst.s_bad_date;
		if (allAssnForTask != null && allAssnForTask.Length > 0)
		{
			taskNode.WithAssns(GetTaskAssignmentsAfterCreate(taskNode, assnNode), delegate
			{
				RecomputeTaskDates(assnNode, fAssignmentsChanging: true);
			});
		}
		else if (!IsCostResource(assnNode))
		{
			taskNode.dtStop = WinConst.s_bad_date;
			taskNode.dtResume = WinConst.s_bad_date;
		}
		return assnNode;
	}

	private IEnumerable<AssnNode> GetTaskAssignmentsAfterCreate(TaskNode taskNode, AssnNode newestAssn)
	{
		return (from a in GetTaskAssignments(taskNode)
			where a.rscGuid != WinConst.s_unassigned_guid && a.rscGuid != newestAssn.rscGuid
			select a).Concat(new AssnNode[1] { newestAssn });
	}

	public Guid[] DelegateAssignment(Guid guid, DateTime dtFrom, Guid[] rgRsc, Guid[] newRgAssn, int[] rgDist)
	{
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		Guid[] array = null;
		int num = 0;
		AssnNode assnNode = FindAssnNode(guid);
		IRscData dataForResource = base.doc.GetDataForResource(assnNode.rscGuid);
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		CturWork cturWork = new CturWork();
		if (assnNode == null)
		{
			return new Guid[0];
		}
		if (assnNode.fRemovedByRes || assnNode.fIsDeleted || assnNode.fIsDelegated)
		{
			return new Guid[0];
		}
		num = ValidateDelegateResources(assnNode, dataForResource, rgRsc, rgDist);
		if (assnNode.wrkRemaining == 0.0 || assnNode.dtFinish < dtFrom)
		{
			return new Guid[0];
		}
		if (!CommonFunc.IsBadDate(assnNode.dtStop) && assnNode.dtStop > dtFrom)
		{
			dtFrom = assnNode.dtStop;
		}
		else if (assnNode.wrkActual == 0.0 && assnNode.dtStart > dtFrom)
		{
			dtFrom = assnNode.dtStart;
		}
		num2 = GetPeriodRemainingWork(assnNode, dtFrom, assnNode.dtFinish);
		if (num2 == 0.0)
		{
			return new Guid[0];
		}
		RelTime s_zero_duration = WinConst.s_zero_duration;
		if (assnNode.dtResume < dtFrom)
		{
			CturWork cturWork2 = new CturWork();
			cturWork2.CopyFrom(assnNode.remainingWorkContour);
			s_zero_duration = WorkTimeBetween(assnNode, assnNode.dtResume, dtFrom);
			cturWork.CutSpanToContour(cturWork2, s_zero_duration, cturWork2.TotalDuration, fZeroOK: true);
		}
		else
		{
			cturWork.CopyFrom(assnNode.remainingWorkContour);
		}
		num3 = assnNode.wrkTotal - num2;
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		if (!taskNode.fFreeform)
		{
			SetAssnSchedWork(guid, num3);
		}
		if (num3 == 0.0)
		{
			SetRemovedByRes(guid, fRemove: true);
		}
		if (rgRsc != null)
		{
			array = new Guid[num];
		}
		else
		{
			Guid[] array2 = new Guid[0];
			array = array2;
			num = 0;
		}
		Guid[] allAssnForTask = base.doc.dataAccess.GetAllAssnForTask(assnNode.projGuid, taskNode.publishedGuid);
		List<AssnNode> list = new List<AssnNode>();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode2 = null;
			Guid guid2 = rgRsc[i];
			Guid guid3 = newRgAssn[i];
			bool flag = false;
			AssnCntr assnCntr = base.doc.GetAssnCntr();
			if (allAssnForTask != null)
			{
				Guid[] array3 = allAssnForTask;
				foreach (Guid guid4 in array3)
				{
					assnNode2 = assnCntr.FindAssnNode(guid4);
					list.Add(assnNode2);
					if (assnNode2 != null && assnNode2.rscGuid.Equals(guid2))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				assnNode2 = CreateAssignment(guid3, assnNode.taskGuid, guid2, assnNode.projGuid);
				list.Add(assnNode2);
				if (assnNode2 == null)
				{
					continue;
				}
				if (!assnNode.fWork || dataForResource.type >= 20)
				{
					assnNode2.ownerGuid = assnNode.ownerGuid;
				}
				assnNode2.mgrGuid = assnNode.mgrGuid;
				SetAssnTrackingMode(assnNode2.guid, assnNode.TrackingMode);
				assnNode2.fIsDelegated = true;
			}
			ref Guid reference = ref array[i];
			reference = assnNode2.guid;
			num4 = ((rgDist != null) ? (num2 * (double)rgDist[i] / 100.0) : (num2 / (double)num));
			if (!flag)
			{
				SetAssnStartDate(assnNode2.guid, dtFrom);
				SetAssnSchedWork(assnNode2.guid, num4);
				if (cturWork != null && cturWork.TotalDuration != WinConst.s_zero_duration)
				{
					CturWork cturWork3 = new CturWork();
					cturWork3.CopyFrom(cturWork);
					cturWork3.ScaleLoadVSNewWork(num4);
					if (cturWork3.TotalValue == assnNode2.wrkRemaining)
					{
						assnNode2.remainingWorkContour = cturWork3;
						RecomputeAssnFromRemainingContour(assnNode2);
					}
				}
			}
			else
			{
				SetAssnSchedWork(assnNode2.guid, num4 + assnNode2.wrkTotal);
			}
		}
		if (taskNode.fFreeform)
		{
			DateTime newFinish = GetPrevFinishDate(assnNode, dtFrom);
			if (newFinish < assnNode.dtStart)
			{
				newFinish = assnNode.dtStart;
			}
			taskNode.WithAssns(list, delegate
			{
				SetAssnFinishDate(assnNode.guid, newFinish);
			});
		}
		return array;
	}

	private int ValidateDelegateResources(AssnNode assnNode, IRscData rscNode, Guid[] rgRsc, int[] rgDist)
	{
		if (rgRsc == null)
		{
			return 0;
		}
		Guid rscGuid = assnNode.rscGuid;
		if (rgRsc != null && rgRsc.Length == 1 && rscGuid == rgRsc[0])
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < rgRsc.Length; i++)
		{
			if (!(rgRsc[i] != rscGuid))
			{
				continue;
			}
			IRscData dataForResource = base.doc.GetDataForResource(rgRsc[i]);
			if (dataForResource != null && dataForResource.type == rscNode.type)
			{
				ref Guid reference = ref rgRsc[num];
				reference = rgRsc[i];
				if (rgDist != null)
				{
					rgDist[num] = rgDist[i];
					num2 += rgDist[i];
				}
				num++;
			}
		}
		if (num > 0 && rgDist != null && num != rgRsc.Length)
		{
			if (num2 <= 0)
			{
				for (int j = 0; j < num; j++)
				{
					rgDist[j] = (int)(100.0 / (double)num);
				}
			}
			double num3 = 100.0 / (double)num2;
			for (int k = 0; k < num; k++)
			{
				rgDist[k] = (int)(num3 * (double)rgDist[k]);
			}
		}
		return num;
	}

	public int CreateRemainingWorkContour(AssnNode assnNode, bool fForLoad)
	{
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork cturWork = new CturWork();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = null;
		double num = PeekRegularRemainingWork(assnNode);
		if (num < 0.0)
		{
			ULS.SendTraceTag(1651862841u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Remaining Work found -ve. AssnUid = %s, Work=%d", assnNode.guid, num);
			num = 0.0;
		}
		if (num == 0.0)
		{
			assnNode.remainingWorkContour = cturWork;
			return result;
		}
		if (assnNode.wrkActual != 0.0)
		{
			if (CommonFunc.IsBadDate(assnNode.dtResume) || assnNode.wrkActual != 0.0 || !(assnNode.dtResume < assnNode.dtFinish))
			{
				if (assnNode.dtResume > assnNode.dtFinish)
				{
					assnNode.dtResume = assnNode.dtFinish;
				}
				assnNode.dtStop = GetDateEnd(durSpan: (assnNode.actualWorkContour == null) ? ((PeekRegularActualWork(assnNode) != 0.0) ? CommonFunc.ComputeDuration(PeekRegularActualWork(assnNode), assnNode.units) : ((assnNode.actualOvtWorkContour != null) ? assnNode.actualOvtWorkContour.TotalDuration : CommonFunc.ComputeDuration(assnNode.wrkActualOvt, assnNode.units))) : ((PeekRegularActualWork(assnNode) != 0.0) ? assnNode.actualWorkContour.TotalDuration : ((assnNode.actualOvtWorkContour != null) ? assnNode.actualOvtWorkContour.TotalDuration : CommonFunc.ComputeDuration(assnNode.wrkActualOvt, assnNode.units))), projNode: assnNode, dtStart: assnNode.dtStart);
				_ = assnNode.taskGuid;
				if (assnNode.taskGuid != Guid.Empty && taskCntr != null)
				{
					taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
				}
				if (taskNode != null && taskNode.consType == 3)
				{
					RelTime durSpan = CommonFunc.ComputeDuration(assnNode.wrkRemaining, assnNode.units);
					DateTime dateStart = GetDateStart(assnNode, assnNode.dtFinish, durSpan);
					if (dateStart > assnNode.dtStop)
					{
						assnNode.dtResume = dateStart;
					}
					else
					{
						assnNode.dtResume = GetNextStartDate(assnNode, assnNode.dtStop);
					}
				}
				else if (!fForLoad || CommonFunc.IsBadDate(assnNode.dtResume) || !(assnNode.dtResume > assnNode.dtStop) || !(assnNode.dtResume <= assnNode.dtFinish))
				{
					DateTime nextStartDate = GetNextStartDate(assnNode, assnNode.dtStop);
					assnNode.dtResume = ((nextStartDate > assnNode.dtFinish) ? assnNode.dtStop : nextStartDate);
				}
			}
		}
		else
		{
			assnNode.dtResume = assnNode.dtStart;
			assnNode.dtStop = assnNode.dtStart;
		}
		RelTime timeEnd = default(RelTime);
		if (!(assnNode.dtResume > assnNode.dtFinish))
		{
			timeEnd = ((!assnNode.fMaterial) ? CommonFunc.ComputeDuration(num, assnNode.units) : WorkTimeBetween(assnNode, assnNode.dtResume, assnNode.dtFinish));
		}
		else
		{
			((RelTime)(ref timeEnd))._002Ector(0);
		}
		cturWork.Type = ContourConst.ContourType.s_ctur_type_flat;
		cturWork.SetValueBetween(RelTime.op_Implicit(0), timeEnd, num);
		assnNode.remainingWorkContour = cturWork;
		return result;
	}

	public int SetAssnSchedWork(Guid guid, double wrk)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.wrkTotal == wrk)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		assnNode.wrkTotal = wrk;
		if (taskNode.fFreeform)
		{
			return FreeformAssnTotalWorkChanged(assnNode);
		}
		if (assnNode.wrkTotal <= assnNode.wrkActual)
		{
			ReduceRemainingWork(assnNode, assnNode.wrkRemaining, fTS: false, fFixed: false);
			ReduceActualWork(assnNode, assnNode.wrkActual - wrk);
		}
		else
		{
			double wrkRemaining = assnNode.wrkRemaining;
			double num = wrk - assnNode.wrkActual;
			if (num < wrkRemaining)
			{
				result = ReduceRemainingWork(assnNode, wrkRemaining - num, fTS: false, fFixed: false);
			}
			else
			{
				result = IncreaseRemainingWork(assnNode, num - wrkRemaining);
				if (num != 0.0)
				{
					taskNode.dtActualFinish = WinConst.s_bad_date;
				}
			}
		}
		InvalidateCosts(assnNode);
		return result;
	}

	internal bool IsFreeform(AssnNode assn)
	{
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return false;
		}
		return taskCntr.FindTaskNode(assn.taskGuid)?.fFreeform ?? false;
	}

	private int FreeformAssnTotalWorkChanged(AssnNode assn)
	{
		if (IsMaterialResource(assn) && IsFixedMaterialUnits(assn))
		{
			RecomputeUnits(assn);
		}
		assn.wrkRegular = assn.wrkTotal;
		if (assn.wrkTotal >= assn.wrkActual)
		{
			assn.wrkRemaining = assn.wrkTotal - assn.wrkActual;
		}
		else
		{
			assn.wrkRemaining = 0.0;
			assn.wrkActual = assn.wrkTotal;
		}
		return FreeformAssnWorkChanged(assn);
	}

	internal void RecomputeScalarWorkFromContours(AssnNode assn)
	{
		double num = ((assn.actualWorkContour != null) ? assn.actualWorkContour.TotalValue : WinConst.s_zero_work);
		double num2 = ((assn.remainingWorkContour != null) ? assn.remainingWorkContour.TotalValue : WinConst.s_zero_work);
		assn.wrkActual = num;
		assn.wrkRemaining = num2;
		assn.wrkTotal = num + num2;
		assn.wrkRegular = num + num2;
	}

	internal void RecomputeTotalWork(AssnNode assn)
	{
		assn.wrkRegular = assn.wrkRemaining - assn.wrkRemainingOvt + assn.wrkActual - assn.wrkActualOvt;
		assn.wrkTotal = assn.wrkRegular + assn.wrkOvertime;
		RecomputeUnits(assn);
	}

	internal int FreeformAssnRemainingWorkChanged(AssnNode assn)
	{
		RecomputeTotalWork(assn);
		return FreeformAssnWorkChanged(assn);
	}

	internal int FreeformRecomputeContours(AssnNode assn)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		SetNodeDirty(assn, fDirty: true);
		InvalidateCosts(assn);
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(assn);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (assn.actualWorkContour == null)
		{
			assn.actualWorkContour = new CturWork();
		}
		if (assn.remainingWorkContour == null)
		{
			assn.remainingWorkContour = new CturWork();
		}
		bool fSFS = base.doc.IsScheduleFromStart();
		double totalValue = assn.actualWorkContour.TotalValue;
		double totalValue2 = assn.remainingWorkContour.TotalValue;
		double wrkOldTotal = totalValue + totalValue2;
		RelTime totalDuration = assn.actualWorkContour.TotalDuration;
		RelTime totalDuration2 = assn.remainingWorkContour.TotalDuration;
		RelTime val = totalDuration + totalDuration2;
		double wrkActual = assn.wrkActual;
		double wrkRemaining = assn.wrkRemaining;
		RelTime val2 = ActualWorkTimeBetween(assn, assn.dtStart, assn.dtStop, fRestrict: false) + RemainingWorkTimeBetween(assn, assn.dtResume, assn.dtFinish, fRestrict: false);
		FreeformRecomputeContoursInfo info = new FreeformRecomputeContoursInfo(totalValue, totalValue2, wrkOldTotal, wrkActual, wrkRemaining, totalDuration, totalDuration2, val, val2);
		bool fAssnFinishExtended = false;
		if (val2 == WinConst.s_zero_duration)
		{
			FreeformRecomputeContoursForMilestoneSpan(assn);
		}
		else if (val2 < val)
		{
			FreeformRecomputeContoursForDecreasedSpan(assn, taskNode, info);
		}
		else if (val2 > val)
		{
			FreeformRecomputeContoursForIncreasedSpan(assn, taskNode, info);
		}
		else
		{
			FreeformRecomputeContoursForConstantSpan(assn, taskNode, info, fSFS, out fAssnFinishExtended);
		}
		ConvertFreeformExceptionsToActualExceptions(assn);
		RecomputeScalarWorkFromContours(assn);
		RefreshActualDatesFromScalarWork(assn);
		RecomputeAssnFromStartDate(assn);
		RecomputeUnits(assn);
		if (fAssnFinishExtended && TaskCntr.GetFinish(taskNode) < assn.dtFinish)
		{
			SnapTaskBoundariesToAssignments(taskNode);
			CalendarFunctionality freeFormCalendar2 = taskCntr.GetFreeFormCalendar(taskNode);
			if (freeFormCalendar2 == null)
			{
				return 134217743;
			}
			RelTime val3 = freeFormCalendar.WorkTimeBetween(TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
			if (!TaskCntr.IsSummary(taskNode))
			{
				val3 -= GetSplitDuration(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode), null, assn);
			}
			TaskCntr.SetDuration(taskNode, val3);
		}
		return result;
	}

	private static void FreeformRecomputeContoursForMilestoneSpan(AssnNode assn)
	{
		ClearRemainingContour(assn);
		ClearActualContour(assn);
		assn.dtStop = assn.dtStart;
		assn.dtResume = assn.dtStop;
	}

	private void FreeformRecomputeContoursForDecreasedSpan(AssnNode assn, TaskNode taskNode, FreeformRecomputeContoursInfo info)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (!CommonFunc.IsZeroWork(info.WrkRemaining))
		{
			if (IsCostResource(assn) && TaskCntr.CanRollupAssn(taskNode))
			{
				assn.remainingWorkContour.TruncateContour(info.DurTotal);
				assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkOldTotal);
				return;
			}
			if (info.DurOldActual == WinConst.s_zero_duration)
			{
				assn.remainingWorkContour.TruncateContour(info.DurTotal);
			}
			else if (info.DurOldRemaining == WinConst.s_zero_duration)
			{
				assn.actualWorkContour.TruncateContour(info.DurTotal);
			}
			else if (info.DurTotal <= info.DurOldActual)
			{
				assn.remainingWorkContour.TruncateContour(WinConst.s_zero_duration);
				assn.actualWorkContour.TruncateContour(info.DurTotal);
			}
			else
			{
				assn.remainingWorkContour.TruncateContour(info.DurTotal - info.DurOldActual);
			}
			if (IsUnAssigned(assn) && TaskCntr.CanRollupAssn(taskNode))
			{
				assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkRemaining);
			}
		}
		else
		{
			if (WinConst.s_zero_duration == info.DurOldActual)
			{
				assn.remainingWorkContour.TruncateContour(info.DurTotal);
			}
			else if (WinConst.s_zero_duration == info.DurOldRemaining)
			{
				assn.actualWorkContour.TruncateContour(info.DurTotal);
			}
			else if (info.DurTotal <= info.DurOldActual)
			{
				assn.remainingWorkContour.TruncateContour(WinConst.s_zero_duration);
				assn.actualWorkContour.TruncateContour(info.DurTotal);
			}
			else
			{
				assn.remainingWorkContour.TruncateContour(info.DurTotal - info.DurOldActual);
			}
			RecomputeScalarWorkFromContours(assn);
			XferRemainingWorkToActualWork(assn, assn.remainingWorkContour.TotalValue);
		}
	}

	private void FreeformRecomputeContoursForIncreasedSpan(AssnNode assn, TaskNode taskNode, FreeformRecomputeContoursInfo info)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!CommonFunc.IsZeroWork(info.WrkRemaining))
		{
			if (WinConst.s_zero_duration == info.DurOldRemaining && IsMaterialResource(assn) && IsFixedMaterialUnits(assn) && !base.doc.GetRscCntr().IsBudgetResource(assn.rscGuid))
			{
				double value = CommonFunc.ComputeWork(RelTime.op_Implicit(600), 10000.0);
				assn.remainingWorkContour.SetContourValueBySpan(ContourConst.ContourType.s_ctur_type_flat, value, info.DurTotal - info.DurOldTotal);
			}
			else if (IsUnAssigned(assn) && TaskCntr.CanRollupAssn(taskNode))
			{
				assn.remainingWorkContour.ScaleLoadVSNewDur(info.DurTotal - info.DurOldActual, forceScale: false);
			}
			else
			{
				assn.remainingWorkContour.ExtendBySpanAndUnits(info.DurTotal - info.DurOldTotal, assn.units);
			}
		}
		else
		{
			assn.remainingWorkContour.ExtendBySpanAndUnits(info.DurTotal - info.DurOldTotal, assn.units);
			RecomputeScalarWorkFromContours(assn);
			XferRemainingWorkToActualWork(assn, assn.remainingWorkContour.TotalValue);
		}
	}

	private void FreeformRecomputeContoursForConstantSpan(AssnNode assn, TaskNode taskNode, FreeformRecomputeContoursInfo info, bool fSFS, out bool fAssnFinishExtended)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		fAssnFinishExtended = false;
		if (info.WrkActual > info.WrkOldActual)
		{
			if (info.WrkOldRemaining >= info.WrkActual - info.WrkOldActual)
			{
				RecomputeScalarWorkFromContours(assn);
				XferRemainingWorkToActualWork(assn, info.WrkActual - info.WrkOldActual);
			}
			else if (info.WrkOldRemaining > 0.0)
			{
				assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkActual - info.WrkOldActual);
				RecomputeScalarWorkFromContours(assn);
				XferRemainingWorkToActualWork(assn, info.WrkActual - info.WrkOldActual);
			}
			else
			{
				assn.actualWorkContour.ScaleLoadVSNewWork(info.WrkActual);
			}
		}
		else if (info.WrkActual < info.WrkOldActual)
		{
			if (IsMaterialOrCostResource(assn) && !base.doc.GetRscCntr().IsBudgetResource(assn.rscGuid))
			{
				double num = info.WrkOldActual - info.WrkActual;
				if (!CommonFunc.IsZeroWork(info.WrkRemaining))
				{
					if (info.WrkRemaining < info.WrkOldRemaining)
					{
						double num2 = info.WrkOldRemaining - info.WrkRemaining;
						assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkOldRemaining - num2);
					}
					else
					{
						double num3 = info.WrkRemaining - info.WrkOldRemaining;
						assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkOldRemaining + num3);
					}
				}
				else
				{
					assn.remainingWorkContour.ScaleLoadVSNewWork(0.0);
				}
				assn.actualWorkContour.ScaleLoadVSNewWork(info.WrkOldActual - num);
			}
			else
			{
				RecomputeScalarWorkFromContours(assn);
				XferActualWorkToRemainingWork(assn, info.WrkOldActual - info.WrkActual);
				if (info.WrkRemaining <= 0.0)
				{
					assn.remainingWorkContour.TruncateContour(WinConst.s_zero_duration);
				}
			}
		}
		else if (info.WrkRemaining > info.WrkOldRemaining)
		{
			bool flag = (fSFS && !taskNode.fFreeformFinishStringNull && !taskNode.fFreeformDurationStringNull) || (!fSFS && !taskNode.fFreeformStartStringNull && !taskNode.fFreeformDurationStringNull);
			if ((!IsUnAssigned(assn) && flag) || info.WrkOldRemaining == 0.0)
			{
				assn.remainingWorkContour.ExtendByWorkAndUnits(info.WrkRemaining - info.WrkOldRemaining, assn.units);
				assn.dtActualFinish = WinConst.s_bad_date;
				fAssnFinishExtended = true;
			}
			else
			{
				assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkRemaining);
			}
		}
		else if (info.WrkRemaining < info.WrkOldRemaining)
		{
			bool flag2 = (fSFS && !taskNode.fFreeformFinishStringNull && !taskNode.fFreeformDurationStringNull) || (!fSFS && !taskNode.fFreeformStartStringNull && !taskNode.fFreeformDurationStringNull);
			if (!IsUnAssigned(assn) && flag2)
			{
				assn.remainingWorkContour.TruncateValue(info.WrkOldRemaining - info.WrkRemaining);
			}
			else
			{
				assn.remainingWorkContour.ScaleLoadVSNewWork(info.WrkRemaining);
			}
		}
	}

	internal static void ClearRemainingContour(AssnNode assn)
	{
		if (assn.remainingWorkContour != null)
		{
			assn.remainingWorkContour.ClearContour();
		}
		else
		{
			assn.remainingWorkContour = new CturWork();
		}
	}

	internal static void ClearActualContour(AssnNode assn)
	{
		if (assn.actualWorkContour != null)
		{
			assn.actualWorkContour.ClearContour();
		}
		else
		{
			assn.actualWorkContour = new CturWork();
		}
	}

	internal int FreeformSetContoursForNewAssn(AssnNode assn, bool fIsFirstRealAssnOnTsk)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(assn);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		RelTime val = freeFormCalendar.WorkTimeBetween(assn.dtStart, assn.dtFinish);
		DateTime dtStart = ((!TaskCntr.IsInProgressTask(taskNode) || CommonFunc.IsBadDate(taskNode.dtResume) || fIsFirstRealAssnOnTsk) ? TaskCntr.GetStart(taskNode) : taskNode.dtResume);
		RelTime val2 = (TaskCntr.IsSummary(taskNode) ? WinConst.s_zero_duration : GetSplitDuration(taskNode, dtStart, assn.dtFinish, null, assn));
		if (val > val2)
		{
			val -= val2;
		}
		RelTime val3 = WinConst.s_zero_duration;
		RelTime val4 = WinConst.s_zero_duration;
		if (assn.wrkTotal != 0.0)
		{
			val3 = (RelTime)((assn.wrkActual > 0.0) ? new RelTime((int)(assn.wrkActual / assn.wrkTotal * (double)val.Units)) : WinConst.s_zero_duration);
			val4 = val - val3;
		}
		else if (assn.actualWorkContour != null && assn.remainingWorkContour != null)
		{
			RelTime val5 = assn.actualWorkContour.TotalDuration;
			if (!TaskCntr.IsSummary(taskNode) && val5 > WinConst.s_zero_duration)
			{
				val5 -= GetSplitDuration(taskNode, assn.dtStart, assn.dtStop, null, assn);
			}
			RelTime val6 = assn.remainingWorkContour.TotalDuration;
			if (!TaskCntr.IsSummary(taskNode) && val6 > WinConst.s_zero_duration)
			{
				val6 -= GetSplitDuration(taskNode, assn.dtStop, assn.dtFinish, null, assn);
			}
			RelTime val7 = val5 + val6;
			val3 = (RelTime)((val7 > WinConst.s_zero_duration) ? new RelTime((int)((double)val5.Units / (double)val7.Units * (double)val.Units)) : WinConst.s_zero_duration);
			val4 = val - val3;
		}
		ClearActualContour(assn);
		if (val3 > WinConst.s_zero_duration)
		{
			assn.actualWorkContour.SetValueBetween(WinConst.s_zero_duration, val3, assn.wrkActual);
		}
		ClearRemainingContour(assn);
		if (val4 > WinConst.s_zero_duration)
		{
			if (!IsCostResource(assn))
			{
				assn.remainingWorkContour.SetValueBetween(WinConst.s_zero_duration, val4, assn.wrkRemaining);
			}
			else
			{
				assn.units = assn.remainingWorkContour.SetContourValueBySpan(ContourConst.ContourType.s_ctur_type_flat, assn.wrkRemaining, val4);
			}
		}
		RecomputeAssnFromStartDate(assn);
		base.doc.GetRscCntr().RollupAssnWork(assn.rscGuid);
		return result;
	}

	private void ResetAssnUnitsIfZero(AssnNode assn)
	{
		if (assn.units == 0.0)
		{
			assn.units = RscCntr.GetDefaultUnits(base.doc.GetRscCntr().GetRscNode(assn.rscGuid), assn.dtStart);
		}
	}

	internal int FreeformAssnWorkChanged(AssnNode assn)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = base.doc.IsScheduleFromStart();
		SetNodeDirty(assn, fDirty: true);
		if (assn.wrkTotal > 0.0 && assn.dtStart == assn.dtFinish)
		{
			RscCntr rscCntr = base.doc.GetRscCntr();
			RscNode rscNode = rscCntr.GetRscNode(assn.rscGuid);
			if (rscNode == null)
			{
				return 134217734;
			}
			ResetAssnUnitsIfZero(assn);
			RelTime durSpan = CommonFunc.ComputeDuration(assn.wrkTotal, assn.units);
			DateTime dateTime = GetNextStartDate(assn, assn.dtStart);
			DateTime dateTime2 = GetPrevFinishDate(assn, assn.dtFinish);
			if (IsMaterialResource(assn) && IsFixedMaterialUnits(assn))
			{
				durSpan = RelTime.op_Implicit(base.doc.minsPerDay * 10);
			}
			if (flag && dateTime != assn.dtStart)
			{
				assn.dtStart = dateTime;
			}
			else if (!flag && dateTime2 != assn.dtFinish)
			{
				assn.dtFinish = dateTime2;
			}
			if (!flag)
			{
				dateTime = (assn.dtStart = GetDateStart(assn, assn.dtFinish, durSpan));
			}
			else
			{
				dateTime2 = (assn.dtFinish = GetDateEnd(assn, dateTime, durSpan));
			}
			bool fIsActualFinishChanged = false;
			if (assn.wrkActual > 0.0)
			{
				ULS.ShipAssertTag(1819948086u, ULSCat.msoulscat_PS_ProjectOperations, assn.dtStop == dateTime, "Stop date must be the same as the Start");
				ULS.ShipAssertTag(1819948087u, ULSCat.msoulscat_PS_ProjectOperations, assn.dtResume == dateTime, "Resume date must be the same as the Start");
				DateTime dtStart = (assn.dtActualStart = dateTime);
				assn.dtStart = dtStart;
				assn.dtActualFinish = dateTime2;
				fIsActualFinishChanged = true;
			}
			else
			{
				assn.dtStop = dateTime;
				assn.dtResume = dateTime;
			}
			if (flag)
			{
				num = FreeformAssnFinishChanged(assn, fIsActualFinishChanged, fStartProperlySet: true);
			}
			else
			{
				num = FreeformAssnStartChanged(assn);
			}
		}
		else if (assn.wrkTotal == 0.0 && assn.dtStart != assn.dtFinish)
		{
			bool flag2 = HasStarted(assn);
			assn.remainingWorkContour = new CturWork();
			assn.actualWorkContour = new CturWork();
			if (flag || flag2)
			{
				assn.dtFinish = assn.dtStart;
				num = FreeformAssnFinishChanged(assn);
			}
			else
			{
				assn.dtStart = assn.dtFinish;
				num = FreeformAssnStartChanged(assn);
			}
		}
		else
		{
			num = FreeformRecomputeContours(assn);
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		bool fSummaryOK = TaskCntr.IsSummary(taskNode) && taskCntr.HasRealAssn(taskAssignments);
		taskCntr.RollupAssnWork(taskNode, fSummaryOK);
		return taskCntr.FreeformRefreshTaskDates(taskNode, taskAssignments);
	}

	private int FreeformAssnStartChanged(AssnNode assn, DateTime? dtOldStart = null)
	{
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (base.doc.IsScheduleFromStart() || HasStarted(assn))
		{
			if (dtOldStart.HasValue)
			{
				DateTime dtStart = assn.dtStart;
				FixContourForNewStart(assn, dtOldStart.Value, dtStart);
				assn.dtActualStart = dtStart;
			}
			RecomputeAssnFromStartDate(assn);
		}
		else if (assn.dtStart > assn.dtFinish)
		{
			assn.dtFinish = assn.dtStart;
			assn.dtStop = assn.dtStart;
			assn.dtResume = assn.dtStart;
			assn.wrkTotal = WinConst.s_zero_work;
			assn.wrkActual = WinConst.s_zero_work;
			assn.wrkRemaining = WinConst.s_zero_work;
			assn.wrkRegular = WinConst.s_zero_work;
			FreeformRecomputeContours(assn);
		}
		num = AdjustDelayDueToTaskStartChange(taskNode, assn, TaskCntr.GetStart(taskNode));
		if (num != 0)
		{
			return num;
		}
		num = SnapTaskBoundariesToAssignments(taskNode);
		bool fSummaryOK = TaskCntr.IsSummary(taskNode) && taskCntr.HasRealAssn(GetTaskAssignments(taskNode));
		taskCntr.RollupAssnWork(taskNode, fSummaryOK);
		return num;
	}

	internal int FreeformAssnFinishChanged(AssnNode assn, bool fIsActualFinishChanged = false, bool fStartProperlySet = false)
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		bool flag = CommonFunc.IsBadDate(assn.dtActualStart);
		bool flag2 = false;
		if (flag && !fStartProperlySet)
		{
			RecomputeAssnFromFinishDate(assn);
		}
		else if (assn.dtFinish < assn.dtStart)
		{
			flag2 = true;
			assn.dtStart = assn.dtFinish;
			assn.dtStop = assn.dtFinish;
			assn.dtResume = assn.dtFinish;
		}
		else if (assn.dtFinish < assn.dtStop)
		{
			assn.dtStop = assn.dtFinish;
			assn.dtResume = assn.dtFinish;
		}
		else if (assn.dtFinish < assn.dtResume)
		{
			assn.dtResume = assn.dtStop;
		}
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(assn);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		DateTime dateTime = ((!fIsActualFinishChanged && !flag2) ? assn.dtStop : assn.dtStart);
		if (assn.dtStart == assn.dtFinish)
		{
			assn.wrkTotal = 0.0;
			assn.wrkActual = 0.0;
			assn.wrkRemaining = 0.0;
			assn.wrkRegular = 0.0;
		}
		else
		{
			RelTime val;
			if (dateTime < assn.dtFinish)
			{
				val = ActualWorkTimeBetween(assn, dateTime, assn.dtFinish, fRestrict: false);
				DateTime dtStart = CommonFunc.Max(TaskCntr.GetStart(taskNode), dateTime);
				DateTime dtEnd = CommonFunc.Min(TaskCntr.GetFinish(taskNode), assn.dtFinish);
				if (!TaskCntr.IsSummary(taskNode))
				{
					val -= GetSplitDuration(taskNode, dtStart, dtEnd, null);
				}
			}
			else
			{
				val = WinConst.s_zero_duration;
			}
			if (assn.units < 0.0 || assn.units == 9999.0)
			{
				assn.units = RscCntr.GetDefaultUnits(base.doc.GetRscCntr().GetRscNode(assn.rscGuid), assn.dtStart);
			}
			double num2 = ((IsMaterialResource(assn) && IsFixedMaterialUnits(assn) && !base.doc.GetRscCntr().IsBudgetResource(assn.rscGuid)) ? CommonFunc.ComputeWork(RelTime.op_Implicit(600), assn.units) : ((!IsUnAssigned(assn) || !TaskCntr.CanRollupAssn(taskNode) || CommonFunc.IsZeroWork(assn.wrkRemaining)) ? CommonFunc.ComputeWork(val, assn.units) : ((!fIsActualFinishChanged && !flag2) ? assn.wrkRemaining : (assn.wrkActual + assn.wrkRemaining))));
			if (fIsActualFinishChanged)
			{
				assn.wrkActual = num2;
				assn.wrkTotal = assn.wrkActual;
				assn.wrkRegular = assn.wrkTotal;
				assn.wrkRemaining = 0.0;
			}
			else
			{
				assn.wrkRemaining = num2;
				assn.wrkTotal = assn.wrkRemaining + assn.wrkActual;
				assn.wrkRegular = assn.wrkTotal;
			}
		}
		num = FreeformRecomputeContours(assn);
		if (num != 0)
		{
			return num;
		}
		num = AdjustDelayDueToTaskFinishChange(taskNode, assn, TaskCntr.GetFinish(taskNode));
		if (num != 0)
		{
			return num;
		}
		num = SnapTaskBoundariesToAssignments(taskNode);
		if (num != 0)
		{
			return num;
		}
		bool fSummaryOK = TaskCntr.IsSummary(taskNode) && taskCntr.HasRealAssn(GetTaskAssignments(taskNode));
		taskCntr.RollupAssnWork(taskNode, fSummaryOK);
		return num;
	}

	public int FreeformAssignmentConnected(Guid guid)
	{
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		return FreeformAssignmentConnected(assnNode);
	}

	private int FreeformAssignmentConnected(AssnNode assn)
	{
		int result = 0;
		TaskNode taskNode = base.doc.GetTaskCntr()?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!taskNode.fFreeform)
		{
			return result;
		}
		SetNodeDirty(taskNode, fDirty: true);
		bool fIsFirstRealAssnOnTsk = FreeformIsFirstRealAssignmentOnTask(assn);
		result = FreeformInitializeConnectedAssignment(assn);
		if (result != 0)
		{
			return result;
		}
		result = FreeformInitAssnDuration(assn, fIsFirstRealAssnOnTsk);
		if (result != 0)
		{
			return result;
		}
		result = FreeformInitAssnWork(assn, fIsFirstRealAssnOnTsk);
		if (result != 0)
		{
			return result;
		}
		result = FreeformAssnWorkChanged(assn);
		if (result != 0)
		{
			return result;
		}
		result = CreateDurGapIfRequired(assn);
		if (result != 0)
		{
			return result;
		}
		return SnapTaskBoundariesToAssignments(taskNode);
	}

	private static void FreeformSetAssnWork(AssnNode assn, SaveWork stWorkInfo)
	{
		assn.wrkTotal = stWorkInfo.wrkTotal;
		assn.wrkRegular = stWorkInfo.wrkRegular;
		assn.wrkActual = stWorkInfo.wrkActual;
		assn.wrkRemaining = stWorkInfo.wrkRemaining;
	}

	private int FreeformComputeNormalWork(AssnNode assn, out double wrkTotal, bool fIsFirstRealAssnOnTsk)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		wrkTotal = 0.0;
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(assn);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		RelTime val = freeFormCalendar.WorkTimeBetween(assn.dtStart, assn.dtFinish);
		TaskNode taskNode = base.doc.GetTaskCntr()?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		DateTime dtStart = ((!TaskCntr.IsInProgressTask(taskNode) || CommonFunc.IsBadDate(taskNode.dtResume) || fIsFirstRealAssnOnTsk) ? TaskCntr.GetStart(taskNode) : taskNode.dtResume);
		RelTime val2 = (TaskCntr.IsSummary(taskNode) ? WinConst.s_zero_duration : GetSplitDuration(taskNode, dtStart, TaskCntr.GetFinish(taskNode), null, assn));
		if (val > val2)
		{
			val -= val2;
		}
		if (fIsFirstRealAssnOnTsk && taskNode.wrkTotal != 0.0)
		{
			wrkTotal = taskNode.wrkTotal;
		}
		else
		{
			wrkTotal = CommonFunc.ComputeWork(val, assn.units);
		}
		return result;
	}

	private int FreeformInitAssnWorkRscWork(AssnNode assn, bool fIsFirstRealAssnOnTsk, SaveWork stWorkInfo)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskNode taskNode = base.doc.GetTaskCntr()?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		double wrkTotal = 0.0;
		double num = 0.0;
		if (assn.units < 0.0 || assn.units == 9999.0)
		{
			assn.units = RscCntr.GetDefaultUnits(base.doc.GetRscCntr().GetRscNode(assn.rscGuid), assn.dtStart);
		}
		FreeformComputeNormalWork(assn, out wrkTotal, fIsFirstRealAssnOnTsk);
		if (fIsFirstRealAssnOnTsk)
		{
			RelTime durFreeform = taskNode.durFreeform;
			if (WinConst.s_zero_duration != durFreeform)
			{
				double num2 = (double)taskNode.durActual.Units / (double)durFreeform.Units;
				num = wrkTotal * num2;
			}
			else
			{
				wrkTotal = (num = 0.0);
			}
		}
		double wrkTotal2 = (stWorkInfo.wrkRegular = wrkTotal);
		stWorkInfo.wrkTotal = wrkTotal2;
		stWorkInfo.wrkActual = num;
		stWorkInfo.wrkRemaining = wrkTotal - num;
		return result;
	}

	private int FreeformInitAssnMaterialRscWork(AssnNode assn, bool fIsFirstRealAssnOnTsk, SaveWork stWorkInfo)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskNode taskNode = base.doc.GetTaskCntr()?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		bool flag = IsFixedMaterialUnits(assn);
		if (assn.units < 0.0 || assn.units == 9999.0)
		{
			assn.units = 10000.0;
			assn.rateScale = 0;
		}
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(assn);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		RelTime val = freeFormCalendar.WorkTimeBetween(assn.dtStart, assn.dtFinish);
		double wrkTotal = 0.0;
		double num = 0.0;
		if (IsFixedMaterialUnits(assn))
		{
			wrkTotal = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assn.units);
		}
		else
		{
			FreeformComputeNormalWork(assn, out wrkTotal, fIsFirstRealAssnOnTsk);
		}
		if (WinConst.s_zero_duration == val)
		{
			wrkTotal = 0.0;
		}
		if (fIsFirstRealAssnOnTsk)
		{
			RelTime durActual = taskNode.durActual;
			num = ((!flag) ? CommonFunc.ComputeWork(durActual, assn.units) : ((val == WinConst.s_zero_duration) ? 0.0 : ((double)durActual.Units * wrkTotal / (double)val.Units)));
		}
		double wrkTotal2 = (stWorkInfo.wrkRegular = wrkTotal);
		stWorkInfo.wrkTotal = wrkTotal2;
		stWorkInfo.wrkActual = num;
		stWorkInfo.wrkRemaining = wrkTotal - num;
		return result;
	}

	private int FreeformInitAssnWork(AssnNode assn, bool fIsFirstRealAssnOnTsk)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		SaveWork saveWork = new SaveWork();
		bool flag = base.doc.GetRscCntr().IsBudgetResource(assn.rscGuid);
		if (!flag && IsWorkResource(assn))
		{
			FreeformInitAssnWorkRscWork(assn, fIsFirstRealAssnOnTsk, saveWork);
			if (!IsUnAssigned(assn))
			{
				taskNode.fAssnRollup = true;
			}
		}
		else if (!flag && IsMaterialResource(assn))
		{
			FreeformInitAssnMaterialRscWork(assn, fIsFirstRealAssnOnTsk, saveWork);
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		else
		{
			if (assn.units < 0.0 || assn.units == 9999.0)
			{
				assn.units = RscCntr.GetDefaultUnits(base.doc.GetRscCntr().GetRscNode(assn.rscGuid), assn.dtStart);
			}
			double wrkTotal = (saveWork.wrkRegular = 0.0);
			saveWork.wrkTotal = wrkTotal;
			saveWork.wrkActual = 0.0;
			saveWork.wrkRemaining = 0.0;
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		FreeformSetAssnWork(assn, saveWork);
		FreeformSetContoursForNewAssn(assn, fIsFirstRealAssnOnTsk);
		bool fSummaryOK = TaskCntr.IsSummary(taskNode) && taskCntr.HasRealAssn(GetTaskAssignments(taskNode));
		taskCntr.RollupAssnWork(taskNode, fSummaryOK);
		return result;
	}

	private int FreeformInitAssnDuration(AssnNode assn, bool fIsFirstRealAssnOnTsk)
	{
		int num = 0;
		TaskNode taskNode = base.doc.GetTaskCntr()?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		DateTime s_bad_date = WinConst.s_bad_date;
		DateTime s_bad_date2 = WinConst.s_bad_date;
		DateTime dtActualStart = WinConst.s_bad_date;
		DateTime dtActualFinish = WinConst.s_bad_date;
		DateTime s_bad_date3 = WinConst.s_bad_date;
		DateTime s_bad_date4 = WinConst.s_bad_date;
		bool flag = assn.rscGuid != WinConst.s_unassigned_guid && !fIsFirstRealAssnOnTsk;
		s_bad_date = TaskCntr.GetStart(taskNode);
		s_bad_date2 = TaskCntr.GetFinish(taskNode);
		s_bad_date3 = TaskCntr.GetStart(taskNode);
		s_bad_date4 = TaskCntr.GetStart(taskNode);
		assn.dtStart = s_bad_date;
		assn.dtFinish = s_bad_date2;
		assn.dtStop = s_bad_date3;
		assn.dtResume = s_bad_date4;
		if (TaskCntr.IsBlankPlaceHolder(taskNode))
		{
			CalendarFunctionality naturalAssnTimeMap = GetNaturalAssnTimeMap(assn);
			if (naturalAssnTimeMap == null)
			{
				return 134217743;
			}
			s_bad_date2 = naturalAssnTimeMap.GetPrevFinishDate(s_bad_date2);
			s_bad_date = naturalAssnTimeMap.GetNextStartDate(s_bad_date);
			if (s_bad_date > s_bad_date2)
			{
				s_bad_date2 = TaskCntr.GetFinish(taskNode);
				s_bad_date = TaskCntr.GetStart(taskNode);
			}
		}
		else
		{
			CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assn);
			if (calendarFunctionality == null)
			{
				return 134217743;
			}
			s_bad_date2 = calendarFunctionality.GetPrevFinishDate(s_bad_date2);
			s_bad_date = calendarFunctionality.GetNextStartDate(s_bad_date);
			if (s_bad_date > s_bad_date2)
			{
				s_bad_date2 = TaskCntr.GetFinish(taskNode);
				s_bad_date = TaskCntr.GetStart(taskNode);
			}
		}
		s_bad_date3 = (s_bad_date4 = s_bad_date);
		if (assn.units == 0.0)
		{
			s_bad_date2 = s_bad_date;
			if (TaskCntr.IsInProgressTask(taskNode))
			{
				dtActualStart = s_bad_date;
			}
			if (TaskCntr.IsCompleted(taskNode))
			{
				dtActualFinish = s_bad_date;
			}
		}
		else if (TaskCntr.IsCompleted(taskNode))
		{
			if (flag)
			{
				if (IsMaterialResource(assn) && IsFixedMaterialUnits(assn))
				{
					s_bad_date = TaskCntr.GetStart(taskNode);
				}
				else
				{
					s_bad_date = TaskCntr.GetFinish(taskNode);
					dtActualFinish = (dtActualStart = s_bad_date);
				}
				s_bad_date3 = (s_bad_date4 = s_bad_date);
			}
			else
			{
				s_bad_date = (dtActualStart = TaskCntr.GetStart(taskNode));
				s_bad_date2 = (dtActualFinish = (s_bad_date3 = (s_bad_date4 = TaskCntr.GetFinish(taskNode))));
			}
		}
		else if (TaskCntr.IsInProgressTask(taskNode))
		{
			if (flag)
			{
				if (IsCostResource(assn))
				{
					s_bad_date = TaskCntr.GetStart(taskNode);
				}
				else
				{
					DateTime dateTime = taskNode.dtResume;
					if (CommonFunc.IsBadDate(dateTime))
					{
						dateTime = TaskCntr.GetStart(taskNode);
					}
					s_bad_date = dateTime;
				}
				s_bad_date3 = (s_bad_date4 = s_bad_date);
			}
			else
			{
				dtActualStart = taskNode.dtActualStart;
				s_bad_date3 = taskNode.dtStop;
				s_bad_date4 = taskNode.dtResume;
			}
		}
		assn.dtStart = s_bad_date;
		assn.dtFinish = s_bad_date2;
		assn.dtStop = s_bad_date3;
		assn.dtResume = s_bad_date4;
		assn.dtActualStart = dtActualStart;
		assn.dtActualFinish = dtActualFinish;
		return FreeformInitDelay(assn, fIsFirstRealAssnOnTsk);
	}

	private int FreeformInitDelay(AssnNode assn, bool fIsFirstRealAssnOnTsk)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		RelTime durDelay = WinConst.s_zero_duration;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		if (base.doc.IsScheduleFromStart())
		{
			DateTime start = TaskCntr.GetStart(taskNode);
			DateTime dtStart = assn.dtStart;
			if (start <= dtStart)
			{
				durDelay = freeFormCalendar.WorkTimeBetween(start, dtStart);
			}
			else
			{
				result = 134234112;
			}
		}
		else
		{
			DateTime finish = TaskCntr.GetFinish(taskNode);
			DateTime dtFinish = assn.dtFinish;
			if (dtFinish <= finish)
			{
				durDelay = freeFormCalendar.WorkTimeBetween(dtFinish, finish);
			}
			else
			{
				result = 134234112;
			}
		}
		assn.durDelay = durDelay;
		return result;
	}

	private int FreeformInitializeConnectedAssignment(AssnNode assn)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (assn == null)
		{
			return 134217743;
		}
		assn.dtStart = WinConst.s_bad_date;
		assn.dtFinish = WinConst.s_bad_date;
		assn.dtStop = WinConst.s_bad_date;
		assn.dtResume = WinConst.s_bad_date;
		assn.durDelay = WinConst.s_zero_duration;
		assn.levelingDelay = WinConst.s_zero_duration;
		assn.wrkActual = WinConst.s_zero_work;
		assn.wrkRemaining = WinConst.s_zero_work;
		assn.wrkRegular = WinConst.s_zero_work;
		assn.wrkTotal = WinConst.s_zero_work;
		assn.wrkActualForSRA = WinConst.s_zero_work;
		assn.wrkActualOvtForSRA = WinConst.s_zero_work;
		assn.wrkOvertime = WinConst.s_zero_work;
		assn.wrkActualOvt = WinConst.s_zero_work;
		assn.wrkRemainingOvt = WinConst.s_zero_work;
		assn.costActual = WinConst.s_zero_cost;
		assn.costActualOvt = WinConst.s_zero_cost;
		assn.costOvertime = WinConst.s_zero_cost;
		assn.costRegular = WinConst.s_zero_cost;
		assn.costRemaining = WinConst.s_zero_cost;
		assn.costRemainingOvt = WinConst.s_zero_cost;
		assn.costTotal = WinConst.s_zero_cost;
		assn.actualWorkContour = null;
		assn.remainingWorkContour = null;
		assn.actualOvtWorkContour = null;
		assn.actualExceptions = null;
		assn.actualOvtWorkContourForSRA = null;
		assn.actualWorkContourForSRA = null;
		assn.hCostBudget = null;
		assn.hWorkBudget = null;
		return result;
	}

	private bool FreeformIsFirstRealAssignmentOnTask(AssnNode assn)
	{
		if (assn == null)
		{
			throw new ArgumentException("assert -- bad assignment");
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr?.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			throw new ArgumentException("assert -- assignment without a task ");
		}
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		int num = taskAssignments.Length;
		bool result = num == 0 && !IsUnAssigned(assn);
		if (num == 1)
		{
			result = taskAssignments[0].guid.Equals(assn.guid) || !taskCntr.HasRealAssn(taskAssignments);
		}
		taskAssignments = null;
		return result;
	}

	private int FreeformAssignmentDisconnected(AssnNode assn)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		bool fSummaryOK = TaskCntr.IsSummary(taskNode) && taskCntr.HasRealAssn(GetTaskAssignments(taskNode));
		taskCntr.RollupAssnWork(taskNode, fSummaryOK);
		return result;
	}

	private int FreeformRecomputeAssnFromTaskStartDate(AssnNode assn, bool fIgnoreDelay)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		DateTime dateTime = TaskCntr.GetStart(taskNode);
		bool flag = base.doc.IsScheduleFromStart();
		if (!fIgnoreDelay && flag)
		{
			RelTime val = assn.durDelay + assn.levelingDelay;
			dateTime = freeFormCalendar.GetDateEnd(dateTime, val);
		}
		if (!taskNode.fMilestone && !IsStructuralMilestone(assn))
		{
			dateTime = freeFormCalendar.GetNextStartDate(dateTime);
		}
		assn.dtStart = dateTime;
		RecomputeAssnFromStartDate(assn);
		return FreeformRecomputeContours(assn);
	}

	private int FreeformRecomputeAssnFromTaskFinishDate(AssnNode assn)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		DateTime dateTime = TaskCntr.GetFinish(taskNode);
		if (!base.doc.IsScheduleFromStart())
		{
			RelTime val = assn.durDelay + assn.levelingDelay;
			dateTime = freeFormCalendar.GetDateStart(dateTime, val);
		}
		if (!taskNode.fMilestone && !IsStructuralMilestone(assn))
		{
			dateTime = freeFormCalendar.GetPrevFinishDate(dateTime);
		}
		assn.dtFinish = dateTime;
		RecomputeAssnFromFinishDate(assn);
		return FreeformRecomputeContours(assn);
	}

	private int FreeformAssnDelayChanged(AssnNode assn)
	{
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assn.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		SetNodeDirty(taskNode, fDirty: true);
		if (base.doc.IsScheduleFromStart() || HasStarted(assn))
		{
			FreeformRecomputeAssnFromTaskStartDate(assn, fIgnoreDelay: false);
		}
		else
		{
			FreeformRecomputeAssnFromTaskFinishDate(assn);
		}
		TaskCntr.EnsureTaskDatesAreEntered(taskNode);
		return SnapTaskBoundariesToAssignments(taskNode);
	}

	private int AdjustDelayDueToTaskFinishChange(TaskNode taskNode, AssnNode assn, DateTime dtNewTaskFinish)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (HasFinished(assn))
		{
			return result;
		}
		if (!base.doc.IsScheduleFromStart())
		{
			TaskCntr taskCntr = base.doc.GetTaskCntr();
			CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
			if (freeFormCalendar == null)
			{
				return 134217743;
			}
			RelTime durRequiredDelay = freeFormCalendar.WorkTimeBetween(assn.dtFinish, dtNewTaskFinish);
			EnsureDelay(assn, durRequiredDelay);
		}
		return result;
	}

	internal int AdjustDelayDueToTaskFinishChange(TaskNode taskNode, DateTime dtNewTaskFinish)
	{
		int num = 0;
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		int num2 = taskAssignments.Length;
		for (int i = 0; i < num2; i++)
		{
			if (!IsCostResource(taskAssignments[i]))
			{
				num = AdjustDelayDueToTaskFinishChange(taskNode, taskAssignments[i], dtNewTaskFinish);
				if (num != 0)
				{
					return num;
				}
			}
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		taskCntr.PokeFreeformDate(taskNode, fStart: false, dtNewTaskFinish);
		return num;
	}

	private int AdjustDelayDueToTaskStartChange(TaskNode taskNode, AssnNode assn, DateTime dtNewTaskStart)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		if (HasStarted(assn) && !IsStructuralMilestone(assn))
		{
			return result;
		}
		if (!base.doc.IsScheduleFromStart())
		{
			return result;
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode, TaskCntr.GetStart(taskNode), TaskCntr.GetFinish(taskNode));
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		RelTime durRequiredDelay = RelTime.Zero;
		if (dtNewTaskStart < assn.dtStart)
		{
			durRequiredDelay = freeFormCalendar.WorkTimeBetween(dtNewTaskStart, assn.dtStart);
		}
		EnsureDelay(assn, durRequiredDelay);
		return result;
	}

	internal int AdjustDelayDueToTaskStartChange(TaskNode taskNode, DateTime dtNewTaskStart)
	{
		int num = 0;
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		int num2 = taskAssignments.Length;
		for (int i = 0; i < num2; i++)
		{
			if (!IsCostResource(taskAssignments[i]))
			{
				num = AdjustDelayDueToTaskStartChange(taskNode, taskAssignments[i], dtNewTaskStart);
				if (num != 0)
				{
					return num;
				}
			}
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		taskCntr.PokeFreeformDate(taskNode, fStart: true, dtNewTaskStart);
		return num;
	}

	public int SnapTaskBoundariesToAssignments(TaskNode taskNode)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		if (!TaskCntr.HasAssn(taskAssignments))
		{
			return result;
		}
		taskCntr.FindTaskExtents(taskNode, out var dtTaskStart, out var dtTaskFinish);
		if (TaskCntr.IsSummary(taskNode) && TaskCntr.HasOnlyObserverAssn(taskAssignments))
		{
			dtTaskStart = ((dtTaskStart < TaskCntr.GetStart(taskNode)) ? dtTaskStart : TaskCntr.GetStart(taskNode));
			dtTaskFinish = ((dtTaskFinish > TaskCntr.GetFinish(taskNode)) ? dtTaskFinish : TaskCntr.GetFinish(taskNode));
		}
		result = AdjustAssnsOnTaskDatesChanged(taskNode, dtTaskStart, dtTaskFinish);
		if (result != 0)
		{
			return result;
		}
		taskNode.dtActualStart = (taskCntr.HasActualAssns(taskAssignments) ? TaskCntr.GetStart(taskNode) : WinConst.s_bad_date);
		if (taskNode.dtActualStart != WinConst.s_bad_date)
		{
			taskNode.dtActualFinish = (TaskCntr.AllAssnsComplete(taskAssignments) ? TaskCntr.GetFinish(taskNode) : WinConst.s_bad_date);
		}
		else
		{
			taskNode.dtActualFinish = WinConst.s_bad_date;
		}
		return result;
	}

	private int AdjustAssnsOnTaskDatesChanged(TaskNode taskNode, DateTime dtNewTaskStart, DateTime dtNewTaskFinish)
	{
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (dtNewTaskStart != taskNode.dtFreeformStart)
		{
			num = AdjustDelayDueToTaskStartChange(taskNode, dtNewTaskStart);
			if (num != 0)
			{
				return num;
			}
			taskCntr.PokeFreeformDate(taskNode, fStart: true, dtNewTaskStart);
		}
		if (dtNewTaskFinish != taskNode.dtFreeformFinish)
		{
			num = AdjustDelayDueToTaskFinishChange(taskNode, dtNewTaskFinish);
			if (num != 0)
			{
				return num;
			}
			taskCntr.PokeFreeformDate(taskNode, fStart: false, dtNewTaskFinish);
		}
		return num;
	}

	public int SetAssnActualOvtWork(Guid guid, double wrk)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsFreeform(assnNode))
		{
			return 134217741;
		}
		if (!IsWorkResource(assnNode))
		{
			if (IsCostResource(assnNode))
			{
				result = 134217741;
			}
			return result;
		}
		double wrkActualOvt = assnNode.wrkActualOvt;
		if (wrkActualOvt == wrk)
		{
			return result;
		}
		assnNode.wrkActualOvt = wrk;
		return RecomputeAssnFromActualOvtWork(assnNode, wrkActualOvt);
	}

	public int SetAssnRemainingWork(Guid guid, double wrk)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		if (assnNode.wrkRemaining == wrk)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		if (IsFreeform(assnNode))
		{
			assnNode.wrkRemaining = wrk;
			return FreeformAssnRemainingWorkChanged(assnNode);
		}
		RelTime val = CommonFunc.ComputeDuration(wrk, assnNode.units);
		RelTime val2 = WorkTimeBetween(assnNode, CommonFunc.IsBadDate(assnNode.dtResume) ? assnNode.dtStart : assnNode.dtResume, WinConst.s_max_date);
		if (val2 < val)
		{
			return 134234113;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (assnNode.remainingWorkContour == null)
		{
			CreateRemainingWorkContour(assnNode, fForLoad: false);
		}
		result = ((!(wrk < assnNode.wrkRemaining)) ? IncreaseRemainingWork(assnNode, wrk - assnNode.wrkRemaining) : ReduceRemainingWork(assnNode, assnNode.wrkRemaining - wrk, fTS: false, fFixed: false));
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetAssnRemainingOvtWork(Guid guid, double wrk)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsFreeform(assnNode) || !IsWorkResource(assnNode))
		{
			return 134217741;
		}
		if (assnNode.wrkRemainingOvt == wrk)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (wrk < assnNode.wrkRemainingOvt)
		{
			double wrk2 = assnNode.wrkRemainingOvt - wrk;
			result = ReduceRemainingOvtWork(assnNode, wrk2, fTS: true, fFixed: false);
			if (result == 0)
			{
				result = IncreaseRemainingWork(assnNode, wrk2);
			}
		}
		else
		{
			if (wrk > assnNode.wrkRemaining)
			{
				IncreaseRemainingWork(assnNode, wrk - assnNode.wrkRemaining);
			}
			ULS.ShipAssertTag(926316148u, ULSCat.msoulscat_PS_ProjectOperations, assnNode.wrkRemaining >= wrk, "big time error");
			ReduceRemainingWork(assnNode, wrk - assnNode.wrkRemainingOvt, fTS: true, fFixed: false);
			result = IncreaseRemainingOvtWork(assnNode, wrk - assnNode.wrkRemainingOvt);
		}
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetAssnActualWork(Guid guid, double wrk)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.fCost)
		{
			return 134217741;
		}
		if (assnNode.wrkActual == wrk)
		{
			return result;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			assnNode.wrkActual = wrk;
			return FreeformAssnActualWorkChanged(assnNode);
		}
		if (wrk > assnNode.wrkTotal)
		{
			double wrkTotal = assnNode.wrkTotal;
			assnNode.wrkTotal = wrk;
			result = RecomputeAssnFromTotalWork(assnNode);
			if (result != 0)
			{
				assnNode.wrkTotal = wrkTotal;
				return result;
			}
		}
		if (assnNode.actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
		}
		if (wrk <= assnNode.wrkActualOvt)
		{
			result = SetAssnActualOvtWork(guid, wrk);
			if (CommonFunc.IsSameWork(assnNode.wrkActual, wrk))
			{
				return result;
			}
		}
		if (wrk == 0.0 && assnNode.durDelay > WinConst.s_zero_duration)
		{
			assnNode.durDelay = WinConst.s_zero_duration;
		}
		double wrkActual = assnNode.wrkActual;
		double wrkTotal2 = assnNode.wrkTotal;
		assnNode.wrkActual = wrk;
		if (wrk < wrkActual)
		{
			assnNode.wrkActual = wrkActual;
			result = XferActualWorkToRemainingWork(assnNode, wrkActual - wrk);
			if (wrk == 0.0 && wrkTotal2 != 0.0)
			{
				assnNode.dtActualStart = WinConst.s_bad_date;
				assnNode.dtActualFinish = WinConst.s_bad_date;
				DateTime dtStart = assnNode.dtStart;
				LimitActualExceptions(assnNode);
				assnNode.dtStart = GetNextStartDate(assnNode, assnNode.dtStart);
				if (dtStart != assnNode.dtStart)
				{
					RecomputeAssnFromStartDate(assnNode);
				}
			}
		}
		else
		{
			assnNode.dtActualStart = assnNode.dtStart;
			result = XferRemainingWorkToActualWork(assnNode, wrk - wrkActual);
		}
		if (IsMaterialResource(assnNode))
		{
			if (assnNode.actualWorkContour != null && assnNode.wrkActual != wrk)
			{
				assnNode.actualWorkContour.SetTotalValue(wrk);
				assnNode.wrkActual = assnNode.actualWorkContour.TotalValue;
			}
			double num = assnNode.wrkTotal - assnNode.wrkActual;
			if (assnNode.remainingWorkContour != null && assnNode.wrkRemaining != num)
			{
				assnNode.remainingWorkContour.SetTotalValue(num);
				assnNode.wrkRemaining = assnNode.remainingWorkContour.TotalValue;
			}
			assnNode.wrkTotal = assnNode.wrkActual + assnNode.wrkRemaining;
		}
		SetNodeDirty(assnNode, fDirty: true);
		LimitActualExceptions(assnNode);
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		if (!assnNode.fMaterial && taskAssignments != null && taskAssignments.Length > 0)
		{
			int num2 = taskAssignments.Length;
			for (int i = 0; i < num2; i++)
			{
				AssnNode assnNode2 = taskAssignments[i];
				if (assnNode2.fMaterial && assnNode2.durDelay != WinConst.s_zero_duration)
				{
					assnNode2.durDelay = WorkTimeBetween(assnNode2, TaskCntr.GetStart(taskNode), assnNode2.dtStart);
				}
			}
		}
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetAssnOvtWork(Guid guid, double wrk)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsFreeform(assnNode) || !IsWorkResource(assnNode))
		{
			return 134217741;
		}
		if (PeekOvtWork(assnNode) == wrk)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		assnNode.SetDirty(7, fset: true);
		double num = PeekOvtWork(assnNode);
		_ = assnNode.wrkActual;
		double wrkRemainingOvt = assnNode.wrkRemainingOvt;
		double wrkActualOvt = assnNode.wrkActualOvt;
		if (wrk <= assnNode.wrkActualOvt)
		{
			assnNode.wrkActualOvt = wrk;
			RecomputeAssnFromActualOvtWork(assnNode, wrkActualOvt);
			wrkRemainingOvt = assnNode.wrkRemainingOvt;
			assnNode.wrkRemainingOvt = 0.0;
			RecomputeAssnFromRemainingOvtWork(assnNode, wrkRemainingOvt);
		}
		else if (wrk < num)
		{
			assnNode.wrkRemainingOvt = wrk - assnNode.wrkActualOvt;
			RecomputeAssnFromRemainingOvtWork(assnNode, wrkRemainingOvt);
		}
		else
		{
			double num2 = wrk - num;
			double num3 = assnNode.wrkRemaining + assnNode.wrkActualOvt - num;
			double num4 = assnNode.wrkActual + assnNode.wrkRemainingOvt - num;
			if (num2 <= num3)
			{
				assnNode.wrkRemainingOvt += num2;
				RecomputeAssnFromRemainingOvtWork(assnNode, wrkRemainingOvt);
			}
			else
			{
				if (num3 > 0.0)
				{
					assnNode.wrkRemainingOvt += num3;
					RecomputeAssnFromRemainingOvtWork(assnNode, wrkRemainingOvt);
					num2 -= num3;
				}
				if (num2 > 0.0)
				{
					if (num4 > 0.0)
					{
						if (num4 >= num2)
						{
							assnNode.wrkActualOvt += num2;
							RecomputeAssnFromActualOvtWork(assnNode, wrkActualOvt);
							num2 = 0.0;
						}
						else
						{
							assnNode.wrkActualOvt = assnNode.wrkActual;
							RecomputeAssnFromActualOvtWork(assnNode, wrkActualOvt);
							num2 -= num4;
						}
					}
					if (num2 > 0.0)
					{
						wrkRemainingOvt = assnNode.wrkRemainingOvt;
						assnNode.wrkRemainingOvt += num2;
						RecomputeAssnFromRemainingOvtWork(assnNode, wrkRemainingOvt);
					}
				}
			}
		}
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetAssnRegularWork(Guid guid, double wrk)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		if (PeekRegularWork(assnNode) == wrk)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		assnNode.SetDirty(42, fset: true);
		PeekRegularWork(assnNode);
		double wrkTotal = wrk + PeekOvtWork(assnNode);
		assnNode.wrkTotal = wrkTotal;
		return RecomputeAssnFromTotalWork(assnNode);
	}

	public int SetAssnStartDate(Guid guid, DateTime dtStart)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		DateTime s_bad_date = WinConst.s_bad_date;
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (TaskCntr.IsSummary(taskNode))
		{
			return 134217741;
		}
		if (!CommonFunc.IsBadDate(dtStart) && !taskNode.fFreeform)
		{
			dtStart = GetNextStartDate(assnNode, dtStart);
		}
		if (assnNode.dtStart == dtStart)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		s_bad_date = assnNode.dtStart;
		assnNode.dtStart = dtStart;
		if (taskNode.fFreeform)
		{
			TaskCntr.EnsureTaskDatesAreEntered(taskNode);
			return FreeformAssnStartChanged(assnNode, s_bad_date);
		}
		bool flag = base.doc.IsScheduleFromStart();
		DateTime dateTime = dtStart;
		DateTime dtFinish = assnNode.dtFinish;
		DateTime dateTime2 = TaskCntr.GetStart(taskNode);
		bool flag2 = false;
		if (HasStarted(assnNode))
		{
			assnNode.dtActualStart = assnNode.dtStart;
		}
		if (assnNode.dtStart > s_bad_date && assnNode.dtStart < assnNode.dtResume && WorkTimeBetween(assnNode, assnNode.dtStop, assnNode.dtResume) != WinConst.s_zero_duration)
		{
			if (assnNode.actualWorkContour != null)
			{
				assnNode.dtStop = GetDateEnd(assnNode, assnNode.dtStart, assnNode.actualWorkContour.TotalDuration);
			}
			else
			{
				assnNode.dtStop = assnNode.dtStart;
			}
		}
		FixContourForNewStart(assnNode, s_bad_date, dateTime);
		if (dateTime < dateTime2 && flag)
		{
			AssnPushesTaskEarlier(assnNode, taskCntr, taskNode, dateTime);
			dateTime2 = dateTime;
			taskNode.dtConstraint = dateTime;
			if (flag)
			{
				taskNode.consType = 4;
			}
			else
			{
				taskNode.consType = 5;
			}
		}
		if (flag)
		{
			RelTime val = WorkTimeBetween(assnNode, dateTime2, dateTime);
			RelTime levelingDelay = assnNode.levelingDelay;
			assnNode.dtStart = dateTime;
			if (HasStarted(assnNode))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (val > levelingDelay)
			{
				assnNode.durDelay = val - levelingDelay;
			}
			else
			{
				assnNode.durDelay = WinConst.s_zero_duration;
				assnNode.levelingDelay = val;
			}
		}
		else if (dateTime < dtFinish)
		{
			flag2 = true;
		}
		if (flag2)
		{
			RecomputeSpan(assnNode);
		}
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dateEnd = GetDateEnd(assnNode, dateTime, GetSpan(assnNode));
		if (!flag)
		{
			RelTime val2 = WorkTimeBetween(assnNode, dateEnd, finish);
			RelTime levelingDelay2 = assnNode.levelingDelay;
			assnNode.dtStart = dateTime;
			if (HasStarted(assnNode))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (val2 > levelingDelay2)
			{
				assnNode.durDelay = val2 - levelingDelay2;
			}
			else
			{
				assnNode.durDelay = WinConst.s_zero_duration;
				assnNode.levelingDelay = val2;
			}
		}
		RecomputeAssnFromStartDate(assnNode);
		if (assnNode.actualExceptions != null)
		{
			LimitActualExceptions(assnNode);
			RecomputeAssnFromStartDate(assnNode);
		}
		return result;
	}

	private void FixContourForNewStart(AssnNode assnNode, DateTime dtOldStart, DateTime dtNewStart)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (dtNewStart < dtOldStart && assnNode.HasStarted())
		{
			if (assnNode.actualWorkContour == null)
			{
				CreateActContourFromActWork(assnNode);
			}
			RelTime timeEnd = WorkTimeBetween(assnNode, dtNewStart, dtOldStart);
			assnNode.actualWorkContour.InsertValue(RelTime.op_Implicit(0), timeEnd, 0.0, (ContourSegmentFlags)0);
		}
	}

	public int SetAssnFinishDate(Guid guid, DateTime dtFinish)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		bool flag = base.doc.IsScheduleFromStart();
		short num = 0;
		DateTime dtConstraint = WinConst.s_bad_date;
		bool flag2 = false;
		double num2 = 0.0;
		RelTime val = default(RelTime);
		((RelTime)(ref val))._002Ector(dtFinish.TimeOfDay);
		bool flag3 = false;
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.dtFinish == dtFinish)
		{
			return result;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (TaskCntr.IsSummary(taskNode))
		{
			return 134217741;
		}
		SetNodeDirty(assnNode, fDirty: true);
		if (taskNode.fFreeform)
		{
			assnNode.dtFinish = dtFinish;
			TaskCntr.EnsureTaskDatesAreEntered(taskNode);
			return FreeformAssnFinishChanged(assnNode, fIsActualFinishChanged: false, base.doc.IsScheduleFromStart());
		}
		if (val == WinConst.s_zero_duration && !TaskCntr.IsElapsed(taskNode))
		{
			dtFinish = dtFinish.AddDays(1.0);
		}
		if (!CommonFunc.IsBadDate(dtFinish))
		{
			dtFinish = GetPrevFinishDate(assnNode, dtFinish);
		}
		if (dtFinish < TaskCntr.GetFinish(taskNode))
		{
			flag3 = true;
		}
		if (!TaskCntr.IsSummary(taskNode))
		{
			num = taskNode.consType;
			dtConstraint = taskNode.dtConstraint;
			if (flag)
			{
				taskNode.consType = 0;
			}
			else
			{
				taskNode.consType = 1;
			}
		}
		if (!flag3 && num == 3)
		{
			num = (short)((!flag) ? 7 : 6);
		}
		if (assnNode.TrackingMode == 2)
		{
			flag2 = true;
			num2 = assnNode.pctWrkComplete;
		}
		result = FinishDateChanged(assnNode, taskNode, taskCntr, dtFinish);
		InvalidateCosts(assnNode);
		if (!TaskCntr.IsSummary(taskNode))
		{
			if (!flag)
			{
				if (num != 1)
				{
					taskNode.consType = num;
				}
			}
			else if (flag3 && assnNode.dtStart < TaskCntr.GetStart(taskNode))
			{
				taskNode.consType = 4;
				taskNode.dtConstraint = assnNode.dtStart;
			}
			else if (taskNode.consType != num)
			{
				taskNode.consType = num;
				taskNode.dtConstraint = dtConstraint;
			}
		}
		if (flag2)
		{
			RecomputePctWorkComplete(assnNode);
			if (assnNode.pctWrkComplete != num2)
			{
				result = SetAssnPctWorkComplete(assnNode.guid, num2);
			}
		}
		return result;
	}

	public int FinishDateChanged(AssnNode assnNode, TaskNode taskNode, TaskCntr taskCntr, DateTime dtFinish)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		bool flag = base.doc.IsScheduleFromStart();
		DateTime dtStart = assnNode.dtStart;
		DateTime dateTime = TaskCntr.GetFinish(taskNode);
		DateTime s_bad_date = WinConst.s_bad_date;
		DateTime start = TaskCntr.GetStart(taskNode);
		bool flag2 = false;
		if (dtFinish > dateTime)
		{
			AssnPushesTaskLater(assnNode, taskCntr, taskNode, dtFinish);
			dateTime = dtFinish;
		}
		if (flag)
		{
			if (dtFinish > dtStart)
			{
				flag2 = true;
				if (dtStart < assnNode.dtStart)
				{
					assnNode.dtStart = dtStart;
					RecomputeAssnFromStartDate(assnNode);
				}
			}
		}
		else
		{
			bool flag3 = false;
			if (HasStarted(assnNode) || !CommonFunc.IsBadDate(taskNode.dtActualStart))
			{
				if (dtFinish > assnNode.dtStart)
				{
					flag2 = true;
					flag3 = true;
				}
				else if (!HasStarted(assnNode))
				{
					flag3 = true;
				}
			}
			else
			{
				flag3 = false;
			}
			if (flag3)
			{
				RelTime val = WorkTimeBetween(assnNode, dtFinish, dateTime);
				RelTime levelingDelay = assnNode.levelingDelay;
				assnNode.dtStart = TaskCntr.GetStart(taskNode);
				if (HasStarted(assnNode))
				{
					assnNode.dtActualStart = assnNode.dtStart;
				}
				if (val > levelingDelay)
				{
					assnNode.durDelay = val - levelingDelay;
				}
				else
				{
					assnNode.durDelay = WinConst.s_zero_duration;
					assnNode.levelingDelay = val;
				}
				RecomputeAssnFromDelay(assnNode);
			}
		}
		if (flag2)
		{
			assnNode.dtFinish = dtFinish;
			assnNode.dtActualFinish = WinConst.s_bad_date;
			RecomputeSpan(assnNode);
		}
		if (!HasStarted(assnNode))
		{
			start = TaskCntr.GetStart(taskNode);
			s_bad_date = GetDateStart(assnNode, dtFinish, GetSpan(assnNode));
			if (s_bad_date < start)
			{
				assnNode.dtStart = s_bad_date;
				AssnPushesTaskEarlier(assnNode, taskCntr, taskNode, s_bad_date);
				start = s_bad_date;
			}
			if (flag && s_bad_date > start)
			{
				RelTime val2 = WorkTimeBetween(assnNode, start, s_bad_date);
				RelTime levelingDelay2 = assnNode.levelingDelay;
				assnNode.dtStart = TaskCntr.GetStart(taskNode);
				if (HasStarted(assnNode))
				{
					assnNode.dtActualStart = assnNode.dtStart;
				}
				if (val2 > levelingDelay2)
				{
					assnNode.durDelay = val2 - levelingDelay2;
				}
				else
				{
					assnNode.durDelay = WinConst.s_zero_duration;
					assnNode.levelingDelay = val2;
				}
				RecomputeAssnFromDelay(assnNode);
			}
		}
		NormalizeContour(assnNode);
		RecomputeAssnFromFinishDate(assnNode);
		return result;
	}

	public int SetAssnStopDate(Guid guid, DateTime dtStop)
	{
		return 134217736;
	}

	public int SetAssnResumeDate(Guid guid, DateTime dtResume)
	{
		return 134217736;
	}

	public int SetAssnActStartDate(Guid guid, DateTime dtActStart)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		if (assnNode.dtActualStart == dtActStart)
		{
			return result;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (TaskCntr.IsSummary(taskNode) || assnNode.fCost)
		{
			return 134217741;
		}
		SetNodeDirty(assnNode, fDirty: true);
		return SetActualStartDate(assnNode, dtActStart);
	}

	private int SetActualStartDate(AssnNode assnNode, DateTime dtActStart)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (CommonFunc.IsBadDate(dtActStart))
		{
			XferActualWorkToRemainingWork(assnNode, assnNode.wrkActual);
			ClearActuals(assnNode);
			return result;
		}
		CturWork actualWorkContour = assnNode.actualWorkContour;
		if (actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
			actualWorkContour = assnNode.actualWorkContour;
		}
		if (CommonFunc.IsBadDate(taskNode.dtActualStart))
		{
			taskCntr.SetActualStartFromAssn(taskNode, assnNode, dtActStart);
		}
		else if (taskNode.dtActualStart > dtActStart)
		{
			taskCntr.SetActualStartFromAssn(taskNode, assnNode, dtActStart);
		}
		PokeActualStartDate(assnNode, dtActStart);
		if (base.doc.fSchedFromStart)
		{
			CalendarFunctionality calendarFunctionality = GetCalendarFunctionality(assnNode);
			assnNode.durDelay = calendarFunctionality.WorkTimeBetween(GetTaskStartDate(assnNode), assnNode.dtStart);
			assnNode.levelingDelay = WinConst.s_zero_duration;
		}
		if (IsFreeform(assnNode))
		{
			TaskCntr.EnsureTaskDatesAreEntered(taskNode);
			return FreeformAssnStartChanged(assnNode);
		}
		RecomputeAssnFromStartDate(assnNode);
		bool flag = HasFinished(assnNode);
		RecomputeStopDate(assnNode);
		RecomputeFinishDate(assnNode);
		InvalidateCosts(assnNode);
		if (flag)
		{
			assnNode.dtActualFinish = assnNode.dtFinish;
		}
		return result;
	}

	private void PokeActualStartDate(AssnNode assnNode, DateTime dtActStart)
	{
		assnNode.dtActualStart = dtActStart;
		if (!CommonFunc.IsBadDate(dtActStart))
		{
			assnNode.dtStart = dtActStart;
		}
	}

	public int SetAssnActFinishDate(Guid guid, DateTime dtActFinish)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode == null)
		{
			return 134217734;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (!CommonFunc.IsBadDate(dtActFinish) && !taskNode.fFreeform)
		{
			dtActFinish = GetPrevFinishDate(assnNode, dtActFinish);
		}
		if (assnNode.dtActualFinish == dtActFinish)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		if (HasFinished(assnNode) && CommonFunc.IsBadDate(dtActFinish))
		{
			return 134234119;
		}
		assnNode.dtFinish = dtActFinish;
		if (IsFreeform(assnNode))
		{
			assnNode.dtActualFinish = dtActFinish;
			TaskCntr.EnsureTaskDatesAreEntered(taskNode);
			bool flag = base.doc.IsScheduleFromStart();
			if (flag && assnNode.dtStart > assnNode.dtFinish)
			{
				flag = false;
			}
			result = FreeformAssnFinishChanged(assnNode, fIsActualFinishChanged: true, flag);
			if (assnNode.wrkRemaining > 0.0)
			{
				result = XferRemainingWorkToActualWork(assnNode, assnNode.wrkRemaining);
			}
			if (taskNode.dtActualStart == WinConst.s_bad_date)
			{
				taskCntr.SetActualStartFromAssn(taskNode, assnNode, assnNode.dtStart);
			}
			return result;
		}
		if (assnNode.wrkActual == assnNode.wrkTotal || (assnNode.wrkActual == PeekRegularWork(assnNode) && dtActFinish == assnNode.dtResume))
		{
			assnNode.dtActualFinish = dtActFinish;
			if (assnNode.wrkActual == PeekRegularWork(assnNode) && dtActFinish == assnNode.dtResume)
			{
				XferRemainingOvtWorkToActualOvtWork(assnNode, assnNode.wrkRemainingOvt);
			}
			if (CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			if (assnNode.dtActualStart > dtActFinish)
			{
				assnNode.dtActualStart = assnNode.dtFinish;
				assnNode.dtStart = assnNode.dtFinish;
			}
			RecomputeSpan(assnNode);
			if (taskNode.dtActualStart > assnNode.dtActualStart)
			{
				taskCntr.SetActualStartFromAssn(taskNode, assnNode, assnNode.dtActualStart);
			}
			assnNode.dtResume = assnNode.dtActualFinish;
			return result;
		}
		InvalidateCosts(assnNode);
		FinishDateChanged(assnNode, taskNode, taskCntr, dtActFinish);
		return SetAssnPctWorkComplete(guid, 100.0);
	}

	public int SetAssnName(Guid guid, string name, bool rollupToTask = true)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (rollupToTask)
		{
			taskCntr.SetTaskName(assnNode.taskGuid, name);
		}
		else
		{
			if (name != null && name.Length > 255)
			{
				return 134217739;
			}
			if (assnNode.name == name)
			{
				return result;
			}
			SetNodeDirty(assnNode, fDirty: true);
			assnNode.name = name;
		}
		return result;
	}

	public int SetAssnUnits(Guid guid, double units)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		if (assnNode.units == units)
		{
			return result;
		}
		assnNode.units = units;
		if (IsMaterialResource(assnNode) && IsFixedMaterialUnits(assnNode) && units > 0.0)
		{
			double num = 0.0;
			SetNodeDirty(assnNode, fDirty: true);
			num = CommonFunc.ComputeWork(RelTime.op_Implicit(600), units);
			if (assnNode.pctWrkComplete == 100.0)
			{
				return SetAssnActualWork(guid, num);
			}
			return SetAssnSchedWork(guid, num);
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			InvalidateCosts(assnNode);
			return FreeformAssnUnitsChanged(assnNode);
		}
		result = RecomputeAssnFromUnits(assnNode, taskNode);
		InvalidateCosts(assnNode);
		return taskCntr.RollupAssnWork(taskNode, fSummaryOK: false);
	}

	public int SetAssnTrackingMode(Guid guid, int mode)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.TrackingMode == mode)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.TrackingMode = mode;
		return result;
	}

	public int SetAssnStatus(Guid guid, Guid assnStatus)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.AssnStatus == assnStatus)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.AssnStatus = assnStatus;
		return result;
	}

	public int SetAssnSubmitNote(Guid guid, string note)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		if (note != null && note.Length > 4095)
		{
			return 134217739;
		}
		if (assnNode.submitNote == note)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.submitNote = note;
		return result;
	}

	public int SetAssnPctWorkComplete(Guid guid, double pct)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (!CommonFunc.EnsureValidPctComplete(ref pct))
		{
			return 134217739;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		if (assnNode.pctWrkComplete == pct)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (IsStructuralMilestone(assnNode))
		{
			assnNode.dtActualStart = ((pct > 0.0) ? assnNode.dtStart : WinConst.s_bad_date);
			assnNode.dtActualFinish = ((pct >= 100.0) ? assnNode.dtFinish : WinConst.s_bad_date);
			assnNode.dtStop = assnNode.dtStart;
			assnNode.dtResume = assnNode.dtStart;
			AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
			taskCntr.RecomputeTaskDates(taskNode, taskAssignments);
			if (taskNode.fFreeform)
			{
				taskCntr.FreeformRefreshTaskDates(taskNode, taskAssignments);
			}
			return result;
		}
		if (CommonFunc.IsZeroWork(assnNode.wrkTotal) && CommonFunc.IsZeroWork(assnNode.wrkActual))
		{
			return result;
		}
		double wrk = ((pct >= 100.0) ? assnNode.wrkTotal : ((pct != 0.0) ? (pct * assnNode.wrkTotal / 100.0) : WinConst.s_zero_work));
		taskCntr.SetNodeDirty(taskNode, fDirty: true);
		result = SetAssnActualWork(guid, wrk);
		if (IsWorkResource(assnNode))
		{
			taskCntr.RollupAssnWork(taskNode, fSummaryOK: false);
		}
		else
		{
			taskCntr.InvalidateADurRollupWork(taskNode);
		}
		return result;
	}

	public int SetAssnDelay(Guid guid, RelTime durDelay)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		bool flag = base.doc.IsScheduleFromStart();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (IsCostResource(assnNode))
		{
			return 134217741;
		}
		if (assnNode.durDelay == durDelay)
		{
			return result;
		}
		if ((flag && ((RelTime)(ref durDelay)).IsNegative) || (!flag && ((RelTime)(ref durDelay)).IsPositive))
		{
			return 134217739;
		}
		if (assnNode.fCost)
		{
			return 134217741;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (taskNode.fFreeform)
		{
			assnNode.durDelay = durDelay;
			return FreeformAssnDelayChanged(assnNode);
		}
		if (taskNode.consType == 3)
		{
			DateTime dateStart = GetDateStart(assnNode, assnNode.dtStart, durDelay);
			DateTime start = TaskCntr.GetStart(taskNode);
			taskCntr.SetStart(taskNode, dateStart);
			result = taskCntr.TaskStartDateChanged(taskNode, start);
		}
		assnNode.dtStart = TaskCntr.GetStart(taskNode);
		assnNode.durDelay = durDelay;
		result = RecomputeAssnFromDelay(assnNode);
		LimitActualExceptions(assnNode);
		InvalidateCosts(assnNode);
		return result;
	}

	private int ClearACostCurve(AssnNode assnNode)
	{
		int result = 0;
		CturCost actualCostContour = assnNode.actualCostContour;
		if (actualCostContour != null)
		{
			assnNode.actualCostContour = null;
			InvalidateCosts(assnNode);
		}
		return result;
	}

	private static DateTime PeekACostPenEndDate(AssnNode assnNode, CturCost hcostActual)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		DateTime dtStart;
		if (hcostActual == null)
		{
			dtStart = assnNode.dtStart;
		}
		int segmentCount = hcostActual.GetSegmentCount();
		if (segmentCount > 1)
		{
			int j = segmentCount - 2;
			Int64ContourSegment nthSegment = hcostActual.GetNthSegment(j);
			RelTime segEndDuration = Int64ContourEx.GetSegEndDuration(nthSegment);
			dtStart = default(DateTime);
			dtStart.Add(((RelTime)(ref segEndDuration)).ToTimeSpan());
		}
		else
		{
			dtStart = assnNode.dtStart;
		}
		return dtStart;
	}

	private int IncreaseActualCostToStatus(AssnNode assnNode, double cost)
	{
		int result = 0;
		DateTime dateTime = base.doc.GetStatusIfNotCurrentDate();
		CturCost actualCostContour = assnNode.actualCostContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
		if (dateTime != base.doc.GetProjStart())
		{
			dateTime = GetPrevFinishDate(assnNode, dateTime);
		}
		if (actualCostContour == null)
		{
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
			((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
		}
		DateTime finishDate = ((Int64Contour)actualCostContour).finishDate;
		if (finishDate > dateTime)
		{
			if (assnNode.dtStart > dateTime)
			{
				RelTime val = default(RelTime);
				((RelTime)(ref val))._002Ector(10);
				assnNode.actualCostContour = new CturCost();
				actualCostContour = assnNode.actualCostContour;
				((Int64Contour)actualCostContour).startDate = dateTime;
				((Int64Contour)actualCostContour).finishDate = dateTime;
				DateTime dtEnd = dateTime.Add(((RelTime)(ref val)).ToTimeSpan());
				result = SetPeriodActualCost(assnNode, taskNode, dateTime, dtEnd, cost, fRollup: true);
			}
			else
			{
				assnNode.actualCostContour = new CturCost();
				actualCostContour = assnNode.actualCostContour;
				((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
				((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
			}
		}
		else if (finishDate == dateTime)
		{
			DateTime dateTime2 = finishDate;
			DateTime dateTime3 = PeekACostPenEndDate(assnNode, actualCostContour);
			if (dateTime3 == dateTime2)
			{
				RelTime val2 = default(RelTime);
				((RelTime)(ref val2))._002Ector(10);
				dateTime2 = dateTime2.Add(((RelTime)(ref val2)).ToTimeSpan());
			}
			double cost2 = cost - assnNode.costActual + GetPeriodActualCost(assnNode, dateTime3, dateTime2);
			result = SetPeriodActualCost(assnNode, taskNode, dateTime3, dateTime2, cost2, fRollup: true);
		}
		else
		{
			double cost3 = cost - assnNode.costActual;
			result = SetPeriodActualCost(assnNode, taskNode, finishDate, dateTime, cost3, fRollup: true);
		}
		return result;
	}

	private int ReduceActualCostToStatus(AssnNode assnNode, double cost)
	{
		int num = 0;
		DateTime dateTime = base.doc.GetStatusIfNotCurrentDate();
		CturCost actualCostContour = assnNode.actualCostContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
		if (dateTime != base.doc.GetProjStart())
		{
			dateTime = GetPrevFinishDate(assnNode, dateTime);
		}
		if (assnNode.dtStart >= dateTime)
		{
			RelTime val = default(RelTime);
			((RelTime)(ref val))._002Ector(10);
			DateTime dtEnd = dateTime.Add(((RelTime)(ref val)).ToTimeSpan());
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = dateTime;
			((Int64Contour)actualCostContour).finishDate = dateTime;
			return SetPeriodActualCost(assnNode, taskNode, dateTime, dtEnd, cost, fRollup: true);
		}
		assnNode.actualCostContour = new CturCost();
		actualCostContour = assnNode.actualCostContour;
		((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
		((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
		return SetPeriodActualCost(assnNode, taskNode, assnNode.dtStart, dateTime, cost, fRollup: true);
	}

	private int IncreaseActualCostToProgress(AssnNode assnNode, double cost)
	{
		int num = 0;
		CturCost actualCostContour = assnNode.actualCostContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
		if (actualCostContour == null)
		{
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
			((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
		}
		DateTime finishDate = ((Int64Contour)actualCostContour).finishDate;
		if (!HasStarted(assnNode))
		{
			RelTime val = default(RelTime);
			((RelTime)(ref val))._002Ector(10);
			DateTime dtEnd = assnNode.dtStart.Add(((RelTime)(ref val)).ToTimeSpan());
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
			((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
			return SetPeriodActualCost(assnNode, taskNode, assnNode.dtStart, dtEnd, cost, fRollup: true);
		}
		if (finishDate > assnNode.dtStop)
		{
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
			((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
			return SetPeriodActualCost(assnNode, taskNode, assnNode.dtStart, assnNode.dtStop, cost, fRollup: true);
		}
		if (finishDate == assnNode.dtStop)
		{
			DateTime dateTime = finishDate;
			DateTime dateTime2 = PeekACostPenEndDate(assnNode, actualCostContour);
			if (dateTime2 == dateTime)
			{
				RelTime val2 = default(RelTime);
				((RelTime)(ref val2))._002Ector(10);
				dateTime = dateTime.Add(((RelTime)(ref val2)).ToTimeSpan());
			}
			double cost2 = cost - assnNode.costActual + GetPeriodActualCost(assnNode, dateTime2, dateTime);
			return SetPeriodActualCost(assnNode, taskNode, dateTime2, dateTime, cost2, fRollup: true);
		}
		_ = assnNode.costActual;
		return SetPeriodActualCost(assnNode, taskNode, finishDate, assnNode.dtStop, cost, fRollup: true);
	}

	private int ReduceActualCostToProgress(AssnNode assnNode, double cost)
	{
		int num = 0;
		CturCost actualCostContour = assnNode.actualCostContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.GetTaskNode(assnNode.taskGuid);
		if (!HasStarted(assnNode))
		{
			RelTime val = default(RelTime);
			((RelTime)(ref val))._002Ector(10);
			DateTime dtEnd = assnNode.dtStart.Add(((RelTime)(ref val)).ToTimeSpan());
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
			((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
			return SetPeriodActualCost(assnNode, taskNode, assnNode.dtStart, dtEnd, cost, fRollup: true);
		}
		assnNode.actualCostContour = new CturCost();
		actualCostContour = assnNode.actualCostContour;
		((Int64Contour)actualCostContour).startDate = assnNode.dtStart;
		((Int64Contour)actualCostContour).finishDate = assnNode.dtStart;
		return SetPeriodActualCost(assnNode, taskNode, assnNode.dtStart, assnNode.dtStop, cost, fRollup: true);
	}

	private int SetActualCostToStatus(AssnNode assnNode, double cost)
	{
		int result = 0;
		if (cost == assnNode.costActual)
		{
			return result;
		}
		if (cost > assnNode.costActual)
		{
			IncreaseActualCostToStatus(assnNode, cost);
		}
		else
		{
			ReduceActualCostToStatus(assnNode, cost);
		}
		return result;
	}

	private int SetActualCostToProgress(AssnNode assnNode, double cost)
	{
		int result = 0;
		if (cost == assnNode.costActual)
		{
			return result;
		}
		if (cost > assnNode.costActual)
		{
			return IncreaseActualCostToProgress(assnNode, cost);
		}
		return ReduceActualCostToProgress(assnNode, cost);
	}

	private RateSeg GetAssnSimpleRate(AssnNode assnNode)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		RscCntr rscCntr = base.doc.GetRscCntr();
		RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
		if (rscNode == null)
		{
			return null;
		}
		if (rscNode.type == 2)
		{
			double rateStd = 0.0;
			if (!assnNode.fEmptyCostTable)
			{
				rateStd = 10000.0;
			}
			RateValue value = new RateValue(rateStd, 0.0, 0.0);
			return new RateSeg(RelTime.op_Implicit(0), RelTime.op_Implicit(0), value);
		}
		return RscCntr.GetResourceSimpleRate(rscNode);
	}

	public int ComputeCosts(AssnNode assnNode)
	{
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c96: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		RscCntr rscCntr = base.doc.GetRscCntr();
		base.doc.GetTaskCntr();
		RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		bool flag = true;
		RateSeg rateSeg = null;
		CturRate cturRate = null;
		CturCost actualCostContour = assnNode.actualCostContour;
		bool fWork = assnNode.fWork;
		bool flag2 = true;
		bool flag3 = base.doc.IsEditableActualCosts();
		bool flag4 = IsMaterialResource(assnNode);
		if (rscNode == null)
		{
			result = 134217737;
			goto IL_0e8b;
		}
		if (IsCostResource(assnNode) && assnNode.costTotal != 0.0)
		{
			assnNode.fCostIsValid = true;
			return result;
		}
		flag = !rscNode.HasRateTable(assnNode.rateTable);
		rateSeg = GetAssnSimpleRate(assnNode);
		num8 = rateSeg.rateStd;
		num9 = rateSeg.rateOvt;
		num10 = (flag4 ? rateSeg.costPerUse : (rateSeg.costPerUse * assnNode.units / 10000.0));
		if (!flag)
		{
			cturRate = rscCntr.GetRateTableForAssn(rscNode, assnNode);
			if (cturRate != null)
			{
				RateSeg rateSeg2 = cturRate.FindSegByDate(assnNode.dtStart);
				num10 = (flag4 ? rateSeg2.costPerUse : (rateSeg2.costPerUse * assnNode.units / 10000.0));
			}
		}
		if (actualCostContour != null && actualCostContour.TotalDuration != RelTime.op_Implicit(0) && actualCostContour.TotalValue != 0.0)
		{
			flag2 = false;
		}
		if (assnNode.fCostIsEdited)
		{
			num = assnNode.costTotal;
			num10 = 0.0;
			if (flag3)
			{
				num6 = actualCostContour?.TotalValue ?? assnNode.costActual;
			}
			else if (HasFinished(assnNode))
			{
				num6 = actualCostContour?.TotalValue ?? num;
			}
			else
			{
				num6 = actualCostContour?.TotalValue ?? assnNode.costActual;
				if (num6 != 0.0 && num6 > num)
				{
					num = num6;
				}
			}
			num7 = num - num6;
		}
		else if (flag3 || (HasFinished(assnNode) && !flag2))
		{
			if (actualCostContour != null)
			{
				num6 = actualCostContour.TotalValue;
			}
			else if (flag3)
			{
				num6 = assnNode.costActual;
			}
		}
		else if (HasStarted(assnNode))
		{
			if (!flag)
			{
				CturWork actualWorkContour = assnNode.actualWorkContour;
				DateTime dateTime = GetActualContourStartDate(assnNode);
				DateTime dateTime2 = assnNode.dtStop;
				RelTime val = WinConst.s_zero_duration;
				if (CommonFunc.IsBadDate(dateTime2))
				{
					dateTime2 = assnNode.dtFinish;
				}
				if (cturRate == null)
				{
					result = 134234121;
				}
				else
				{
					if (actualWorkContour != null)
					{
						int num11 = 0;
						RateSeg rateSeg3 = cturRate.FindSegByDate(dateTime);
						Int64ContourSegment nthSegment = actualWorkContour.GetNthSegment(num11);
						int num12 = cturRate.FindOrdinalByDate(dateTime);
						DateTime endDate = CturRate.GetEndDate(rateSeg3);
						int segmentCount = actualWorkContour.GetSegmentCount();
						while (segmentCount > 0)
						{
							DateTime dateTime3 = endDate;
							double num13 = 0.0;
							RelTime s_zero_duration = WinConst.s_zero_duration;
							RelTime segEndDuration = Int64ContourEx.GetSegEndDuration(nthSegment);
							dateTime3 = ((!(dateTime2 < endDate)) ? endDate : dateTime2);
							s_zero_duration = ActualWorkTimeBetween(assnNode, dateTime, dateTime3, fRestrict: false);
							if (val <= segEndDuration && s_zero_duration + val > segEndDuration)
							{
								s_zero_duration = segEndDuration - val;
								dateTime3 = GetDateEnd(assnNode, dateTime, s_zero_duration);
							}
							num13 = actualWorkContour.GetValueBetween(val, val + s_zero_duration, WinConst.s_zero_duration);
							num6 += CommonFunc.WorkToCost(num13, rateSeg3.rateStd, fWork);
							dateTime = dateTime3;
							if (dateTime == dateTime2)
							{
								break;
							}
							if (dateTime == endDate)
							{
								if (num12 == cturRate.GetSegmentCount() - 1)
								{
									break;
								}
								num12++;
								rateSeg3 = cturRate.GetSegmentByOrdinal(num12);
								endDate = CturRate.GetEndDate(rateSeg3);
							}
							val += s_zero_duration;
							if (val == Int64ContourEx.GetSegEndDuration(nthSegment))
							{
								if (num11 == segmentCount - 1)
								{
									break;
								}
								num11++;
								nthSegment = actualWorkContour.GetNthSegment(num11);
							}
						}
					}
					else if (assnNode.wrkActual != 0.0)
					{
						dateTime = assnNode.dtStart;
						dateTime2 = assnNode.dtStop;
						if (CommonFunc.IsBadDate(dateTime2))
						{
							dateTime2 = assnNode.dtFinish;
						}
						val = ActualWorkTimeBetween(assnNode, dateTime, dateTime2, fRestrict: false);
						double wrk = PeekRegularActualWork(assnNode);
						double units = CommonFunc.ComputeUnits(wrk, val, relativeDuration: true);
						RateSeg rateSeg4 = cturRate.FindSegByDate(dateTime);
						int num14 = cturRate.FindOrdinalByDate(dateTime);
						while (dateTime < dateTime2)
						{
							DateTime dateTime4 = CturRate.GetEndDate(rateSeg4);
							double num15 = 0.0;
							RelTime s_zero_duration2 = WinConst.s_zero_duration;
							if (dateTime2 < dateTime4)
							{
								dateTime4 = dateTime2;
							}
							s_zero_duration2 = ActualWorkTimeBetween(assnNode, dateTime, dateTime4, fRestrict: false);
							num15 = CommonFunc.ComputeWork(s_zero_duration2, units);
							num6 += CommonFunc.WorkToCost(num15, rateSeg4.rateStd, fWork);
							if (dateTime == dateTime2 || num14 == cturRate.GetSegmentCount() - 1)
							{
								break;
							}
							num14++;
							rateSeg4 = cturRate.GetSegmentByOrdinal(num14);
							dateTime4 = CturRate.GetEndDate(rateSeg4);
						}
					}
					CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
					if (CommonFunc.IsBadDate(dateTime2))
					{
						dateTime2 = assnNode.dtFinish;
					}
					if (cturRate != null)
					{
						if (actualOvtWorkContour != null)
						{
							dateTime = assnNode.dtStart;
							dateTime2 = assnNode.dtStop;
							int num16 = 0;
							RateSeg rateSeg5 = cturRate.FindSegByDate(dateTime);
							Int64ContourSegment nthSegment2 = actualOvtWorkContour.GetNthSegment(num16);
							int num17 = cturRate.FindOrdinalByDate(dateTime);
							DateTime endDate2 = CturRate.GetEndDate(rateSeg5);
							int segmentCount2 = actualOvtWorkContour.GetSegmentCount();
							val = WinConst.s_zero_duration;
							while (segmentCount2 > 0)
							{
								DateTime dateTime5 = endDate2;
								double num18 = 0.0;
								RelTime s_zero_duration3 = WinConst.s_zero_duration;
								RelTime segEndDuration2 = Int64ContourEx.GetSegEndDuration(nthSegment2);
								dateTime5 = ((!(dateTime2 < endDate2)) ? endDate2 : dateTime2);
								s_zero_duration3 = ActualWorkTimeBetween(assnNode, dateTime, dateTime5, fRestrict: false);
								if (val <= segEndDuration2 && s_zero_duration3 + val > segEndDuration2)
								{
									s_zero_duration3 = segEndDuration2 - val;
									dateTime5 = GetDateEnd(assnNode, dateTime, s_zero_duration3);
								}
								num18 = actualOvtWorkContour.GetValueBetween(val, val + s_zero_duration3, WinConst.s_zero_duration);
								num4 += CommonFunc.WorkToCost(num18, rateSeg5.rateOvt, fWork);
								dateTime = dateTime5;
								if (dateTime == dateTime2)
								{
									break;
								}
								if (dateTime == endDate2)
								{
									if (num17 == cturRate.GetSegmentCount() - 1)
									{
										break;
									}
									num17++;
									rateSeg5 = cturRate.GetSegmentByOrdinal(num17);
									endDate2 = CturRate.GetEndDate(rateSeg5);
								}
								val += s_zero_duration3;
								if (val == Int64ContourEx.GetSegEndDuration(nthSegment2))
								{
									if (num16 == segmentCount2 - 1)
									{
										break;
									}
									num16++;
									nthSegment2 = actualOvtWorkContour.GetNthSegment(num16);
								}
							}
						}
						else if (assnNode.wrkActualOvt != 0.0)
						{
							dateTime = assnNode.dtStart;
							dateTime2 = assnNode.dtStop;
							if (CommonFunc.IsBadDate(dateTime2))
							{
								dateTime2 = assnNode.dtFinish;
							}
							val = ActualWorkTimeBetween(assnNode, dateTime, dateTime2, fRestrict: false);
							double wrkActualOvt = assnNode.wrkActualOvt;
							double units2 = CommonFunc.ComputeUnits(wrkActualOvt, val, relativeDuration: true);
							RateSeg rateSeg6 = cturRate.FindSegByDate(dateTime);
							int num19 = cturRate.FindOrdinalByDate(dateTime);
							while (dateTime < dateTime2)
							{
								DateTime dateTime6 = CturRate.GetEndDate(rateSeg6);
								double num20 = 0.0;
								RelTime s_zero_duration4 = WinConst.s_zero_duration;
								if (dateTime2 < dateTime6)
								{
									dateTime6 = dateTime2;
								}
								s_zero_duration4 = ActualWorkTimeBetween(assnNode, dateTime, dateTime6, fRestrict: false);
								num20 = CommonFunc.ComputeWork(s_zero_duration4, units2);
								num4 += CommonFunc.WorkToCost(num20, rateSeg6.rateOvt, fWork);
								dateTime = dateTime6;
								if (dateTime == dateTime2 || num19 == cturRate.GetSegmentCount() - 1)
								{
									break;
								}
								num19++;
								rateSeg6 = cturRate.GetSegmentByOrdinal(num19);
								dateTime6 = CturRate.GetEndDate(rateSeg6);
							}
						}
						goto IL_085e;
					}
					result = 134234121;
				}
				goto IL_0e8b;
			}
			double wrk2 = PeekRegularActualWork(assnNode);
			if (assnNode.wrkActualOvt != 0.0)
			{
				num6 = CommonFunc.WorkToCost(wrk2, num8, fWork);
				num4 = CommonFunc.WorkToCost(assnNode.wrkActualOvt, num9, fWork);
			}
			else
			{
				num6 = CommonFunc.WorkToCost(wrk2, num8, fWork);
			}
		}
		goto IL_085e;
		IL_085e:
		if (!HasFinished(assnNode) && !assnNode.fCostIsEdited)
		{
			if (flag)
			{
				if (assnNode.wrkRemainingOvt != 0.0)
				{
					double wrk3 = PeekRegularRemainingWork(assnNode);
					num7 = CommonFunc.WorkToCost(wrk3, num8, fWork);
					num5 = CommonFunc.WorkToCost(assnNode.wrkRemainingOvt, num9, fWork);
				}
				else
				{
					double wrk4 = PeekRegularRemainingWork(assnNode);
					num7 = CommonFunc.WorkToCost(wrk4, num8, fWork);
					num5 = 0.0;
				}
			}
			else if (assnNode.wrkRemaining != 0.0)
			{
				CturWork remainingWorkContour = assnNode.remainingWorkContour;
				DateTime dateTime7 = GetRemainderStartDate(assnNode);
				DateTime dtFinish = assnNode.dtFinish;
				RelTime val2 = WinConst.s_zero_duration;
				if (cturRate == null)
				{
					result = 134234121;
					goto IL_0e8b;
				}
				if (remainingWorkContour != null)
				{
					int num21 = 0;
					RateSeg rateSeg7 = cturRate.FindSegByDate(dateTime7);
					Int64ContourSegment nthSegment3 = remainingWorkContour.GetNthSegment(num21);
					int num22 = cturRate.FindOrdinalByDate(dateTime7);
					DateTime endDate3 = CturRate.GetEndDate(rateSeg7);
					int segmentCount3 = remainingWorkContour.GetSegmentCount();
					num10 = (flag4 ? rateSeg7.costPerUse : (rateSeg7.costPerUse * assnNode.units / 10000.0));
					while (segmentCount3 > 0)
					{
						DateTime dateTime8 = endDate3;
						double num23 = 0.0;
						RelTime s_zero_duration5 = WinConst.s_zero_duration;
						RelTime segEndDuration3 = Int64ContourEx.GetSegEndDuration(nthSegment3);
						dateTime8 = ((!(dtFinish < endDate3)) ? endDate3 : dtFinish);
						s_zero_duration5 = RemainingWorkTimeBetween(assnNode, dateTime7, dateTime8, fRestrict: true);
						if (val2 <= segEndDuration3 && s_zero_duration5 + val2 > segEndDuration3)
						{
							s_zero_duration5 = segEndDuration3 - val2;
							dateTime8 = GetDateEnd(assnNode, dateTime7, s_zero_duration5);
						}
						num23 = remainingWorkContour.GetValueBetween(val2, val2 + s_zero_duration5, WinConst.s_zero_duration);
						num7 += CommonFunc.WorkToCost(num23, rateSeg7.rateStd, fWork);
						dateTime7 = dateTime8;
						if (dateTime7 == dtFinish)
						{
							break;
						}
						if (dateTime7 == endDate3)
						{
							if (num22 == cturRate.GetSegmentCount() - 1)
							{
								break;
							}
							num22++;
							rateSeg7 = cturRate.GetSegmentByOrdinal(num22);
							endDate3 = CturRate.GetEndDate(rateSeg7);
						}
						val2 += s_zero_duration5;
						if (val2 == Int64ContourEx.GetSegEndDuration(nthSegment3))
						{
							if (num21 == segmentCount3 - 1)
							{
								break;
							}
							num21++;
							nthSegment3 = remainingWorkContour.GetNthSegment(num21);
						}
					}
				}
				else if (assnNode.wrkRemaining != 0.0)
				{
					dateTime7 = GetRemainderStartDate(assnNode);
					dtFinish = assnNode.dtFinish;
					val2 = RemainingWorkTimeBetween(assnNode, dateTime7, dtFinish, fRestrict: true);
					double wrk5 = PeekRegularRemainingWork(assnNode);
					double units3 = CommonFunc.ComputeUnits(wrk5, val2, relativeDuration: true);
					RateSeg rateSeg8 = cturRate.FindSegByDate(dateTime7);
					int num24 = cturRate.FindOrdinalByDate(dateTime7);
					while (dateTime7 < dtFinish)
					{
						DateTime dateTime9 = CturRate.GetEndDate(rateSeg8);
						double num25 = 0.0;
						RelTime s_zero_duration6 = WinConst.s_zero_duration;
						if (dtFinish < dateTime9)
						{
							dateTime9 = dtFinish;
						}
						s_zero_duration6 = RemainingWorkTimeBetween(assnNode, dateTime7, dateTime9, fRestrict: true);
						num25 = CommonFunc.ComputeWork(s_zero_duration6, units3);
						num7 += CommonFunc.WorkToCost(num25, rateSeg8.rateStd, fWork);
						if (dateTime7 == dtFinish || num24 == cturRate.GetSegmentCount() - 1)
						{
							break;
						}
						num24++;
						rateSeg8 = cturRate.GetSegmentByOrdinal(num24);
						dateTime9 = CturRate.GetEndDate(rateSeg8);
					}
				}
				if (assnNode.wrkRemainingOvt != 0.0 && remainingWorkContour != null)
				{
					RelTime nonZeroValueDur = remainingWorkContour.GetNonZeroValueDur();
					dateTime7 = GetRemainderStartDate(assnNode);
					dtFinish = assnNode.dtFinish;
					RateSeg rateSeg9 = cturRate.FindSegByDate(dateTime7);
					int num26 = cturRate.FindOrdinalByDate(dateTime7);
					val2 = WinConst.s_zero_duration;
					while (dateTime7 < dtFinish)
					{
						DateTime dateTime10 = CturRate.GetEndDate(rateSeg9);
						double num27 = 0.0;
						RelTime s_zero_duration7 = WinConst.s_zero_duration;
						RelTime s_zero_duration8 = WinConst.s_zero_duration;
						if (dtFinish < dateTime10)
						{
							dateTime10 = dtFinish;
						}
						s_zero_duration7 = RemainingWorkTimeBetween(assnNode, dateTime7, dateTime10, fRestrict: true);
						s_zero_duration8 = remainingWorkContour.GetNonZeroValueDurBetween(val2, val2 + s_zero_duration7);
						num27 = assnNode.wrkRemainingOvt * (double)RelTime.op_Implicit(s_zero_duration8) / (double)RelTime.op_Implicit(nonZeroValueDur);
						num5 += CommonFunc.WorkToCost(num27, rateSeg9.rateOvt, fWork);
						dateTime7 = dtFinish;
						val2 += s_zero_duration7;
						if (dateTime7 == dtFinish || num26 == cturRate.GetSegmentCount() - 1)
						{
							break;
						}
						num26++;
						rateSeg9 = cturRate.GetSegmentByOrdinal(num26);
						dateTime10 = CturRate.GetEndDate(rateSeg9);
					}
				}
			}
		}
		num3 = num7 + num5;
		num2 = num6 + num4;
		num = num2 + num3 + num10;
		if (flag3 || (HasFinished(assnNode) && !flag2))
		{
			switch ((RscConst.AccrualType)rscNode.accrual)
			{
			case RscConst.AccrualType.s_rid_beginning:
				if (HasStarted(assnNode))
				{
					num3 = 0.0;
					num5 = 0.0;
					num = num2;
					num10 = 0.0;
				}
				else
				{
					num3 += num10;
				}
				break;
			case RscConst.AccrualType.s_rid_end:
				if (HasFinished(assnNode))
				{
					num3 = 0.0;
					num5 = 0.0;
					num = num2;
					num10 = 0.0;
				}
				else
				{
					num3 += num10;
				}
				break;
			case RscConst.AccrualType.s_rid_prorated:
				if (!HasStarted(assnNode))
				{
					num3 += num10;
					break;
				}
				num -= num10;
				num10 = 0.0;
				break;
			}
		}
		else
		{
			switch ((RscConst.AccrualType)rscNode.accrual)
			{
			case RscConst.AccrualType.s_rid_beginning:
				if (HasStarted(assnNode))
				{
					num2 = num;
					num4 += num5;
					num3 = 0.0;
					num3 = 0.0;
				}
				else
				{
					num3 = num;
					num5 += num4;
					num2 = 0.0;
					num4 = 0.0;
				}
				break;
			case RscConst.AccrualType.s_rid_end:
				if (HasFinished(assnNode))
				{
					num2 = num;
					num4 += num5;
					num3 = 0.0;
					num5 = 0.0;
				}
				else
				{
					num3 = num;
					num5 += num4;
					num2 = 0.0;
					num4 = 0.0;
				}
				break;
			case RscConst.AccrualType.s_rid_prorated:
				if (HasStarted(assnNode))
				{
					num2 += num10;
				}
				else
				{
					num3 += num10;
				}
				break;
			}
		}
		goto IL_0ebf;
		IL_0ebf:
		assnNode.costRemaining = CommonFunc.GetValidCost(num3);
		assnNode.costRemainingOvt = CommonFunc.GetValidCost(num5);
		assnNode.costActual = CommonFunc.GetValidCost(num2);
		assnNode.costActualOvt = CommonFunc.GetValidCost(num4);
		assnNode.costTotal = CommonFunc.GetValidCost(num);
		assnNode.fCostIsValid = true;
		return result;
		IL_0e8b:
		num3 = 0.0;
		num5 = 0.0;
		num2 = 0.0;
		num4 = 0.0;
		num = 0.0;
		goto IL_0ebf;
	}

	public int SetAssnSchedCost(Guid guid, double cost)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.costTotal == cost)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (IsCostResource(assnNode))
		{
			RelTime duration = TaskCntr.GetDuration(taskNode);
			assnNode.costTotal = cost;
			if (cost == 0.0)
			{
				if (assnNode.units == 0.0)
				{
					assnNode.units = 10000.0;
				}
				assnNode.wrkTotal = CommonFunc.ComputeWork(duration, assnNode.units);
			}
			else
			{
				assnNode.wrkTotal = cost * 60.0 * 10.0 / 100.0;
			}
			assnNode.units = CommonFunc.ComputeUnits(assnNode.wrkTotal, duration, relativeDuration: false);
			RecomputeAssn(assnNode, 6u);
		}
		else
		{
			if (base.doc.IsEditableActualCosts() && assnNode.units != 0.0 && assnNode.wrkTotal != 0.0)
			{
				return 134234122;
			}
			if (!HasFinished(assnNode) && assnNode.units != 0.0 && assnNode.wrkTotal != 0.0)
			{
				return 134234122;
			}
			assnNode.costTotal = cost;
		}
		assnNode.fCostIsEdited = true;
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetAssnOvtCost(Guid guid, double ovtCost)
	{
		int num = 0;
		return 134217736;
	}

	public int SetAssnRemainingCost(Guid guid, double remainingCost)
	{
		int num = 0;
		return 134217736;
	}

	public int SetAssnRemainingOvtCost(Guid guid, double remainningOvtCost)
	{
		int num = 0;
		return 134217736;
	}

	public int SetAssnActualCost(Guid guid, double cost)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.costActual == cost)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		CturCost actualCostContour = assnNode.actualCostContour;
		if (!base.doc.IsEditableActualCosts() && (!HasFinished(assnNode) || actualCostContour == null))
		{
			if (!HasFinished(assnNode) && assnNode.units != 0.0 && assnNode.wrkTotal != 0.0)
			{
				return 134234123;
			}
			if (HasFinished(assnNode))
			{
				return SetAssnSchedCost(guid, cost);
			}
			double num = assnNode.costTotal;
			if (num <= cost)
			{
				num = cost;
			}
			result = SetAssnSchedCost(guid, num);
		}
		if (cost != 0.0)
		{
			result = ((!base.doc.ActualCostsSpreadsToStatus()) ? SetActualCostToProgress(assnNode, cost) : SetActualCostToStatus(assnNode, cost));
		}
		else
		{
			ClearACostCurve(assnNode);
			assnNode.actualCostContour = new CturCost();
			((Int64Contour)assnNode.actualCostContour).startDate = assnNode.dtStart;
			((Int64Contour)assnNode.actualCostContour).finishDate = assnNode.dtStart;
		}
		assnNode.costTotal -= assnNode.costActual - cost;
		assnNode.costActual = cost;
		assnNode.fCostIsEdited = true;
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetAssnActualOvtCost(Guid guid, double actualOvtCost)
	{
		int num = 0;
		return 134217736;
	}

	public int SetTaskGuid(Guid guid, Guid taskGuid)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.taskGuid = taskGuid;
		return result;
	}

	public int SetAssnRscGuid(Guid guid, Guid rscGuid)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.rscGuid = rscGuid;
		RscNode rscNode = base.doc.GetRscCntr()?.GetRscNode(assnNode.rscGuid);
		if (rscNode != null && rscNode.isEnt)
		{
			if (rscNode.defaultOwnerGuid != WinConst.s_bad_guid)
			{
				assnNode.ownerGuid = rscNode.defaultOwnerGuid;
			}
		}
		else
		{
			assnNode.ownerGuid = Guid.Empty;
		}
		return result;
	}

	public int SetAssnOwnerGuid(Guid guid, Guid owner)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		RscNode rscNode = base.doc.GetRscCntr()?.GetRscNode(assnNode.rscGuid);
		if (rscNode != null && rscNode.isEnt)
		{
			assnNode.ownerGuid = owner;
		}
		else
		{
			assnNode.ownerGuid = Guid.Empty;
		}
		return result;
	}

	public int SetProjGuid(Guid guid, Guid projGuid)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.projGuid = projGuid;
		return result;
	}

	public int SetRemovedByRes(Guid guid, bool fRemove)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.fRemovedByRes = fRemove;
		return result;
	}

	public int SetUpdateNeeded(Guid guid, bool fUpdateNeeded)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.fUpdateNeeded = fUpdateNeeded;
		return result;
	}

	public int SetAssnIsConfirmed(Guid guid, bool fIsConfirmed)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.fIsConfirmed = fIsConfirmed;
		return result;
	}

	public int SetAssnIsNew(Guid guid, bool fIsNew)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null)
		{
			return 134217755;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.fIsNew = fIsNew;
		return result;
	}

	public int SetPeriodAssnSchedWork(Guid guid, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		return 0;
	}

	public int SetPeriodAssnOvtWork(Guid guid, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		return 0;
	}

	public int SetPeriodAssnRemainingWork(Guid guid, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		double periodRemainingWork = GetPeriodRemainingWork(assnNode, dtStart, dtEnd);
		if (periodRemainingWork == wrk)
		{
			return result;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		return SetPeriodRemainingWork(assnNode, taskNode, dtStart, dtEnd, wrk, fRollup);
	}

	public int SetPeriodAssnRemainingOvtWork(Guid guid, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		return 0;
	}

	public int SetPeriodAssnActualWork(Guid guid, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		int result = 0;
		AssnNode assnNode = FindAssnNode(guid);
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (assnNode.actualWorkContour == null && assnNode.wrkActual != 0.0)
		{
			return 134234115;
		}
		double periodActualWork = GetPeriodActualWork(assnNode, dtStart, dtEnd);
		if (periodActualWork == wrk)
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode == null)
		{
			return 134217734;
		}
		if (dtStart < assnNode.dtStart && assnNode.dtStart < dtEnd)
		{
			dtStart = assnNode.dtStart;
		}
		double periodWork = GetPeriodWork(assnNode, dtStart, dtEnd);
		if (dtStart < assnNode.dtFinish && assnNode.dtFinish < dtEnd && periodWork <= wrk)
		{
			dtEnd = assnNode.dtFinish;
		}
		try
		{
			assnNode.calCache = GetFreeFormCalendar(assnNode, WinConst.s_bad_date, WinConst.s_bad_date, fForceNatural: false, fForceFreeform: false, forcePivotDates: false);
			return SetPeriodActualWork(assnNode, taskNode, dtStart, dtEnd, wrk, fRollup);
		}
		finally
		{
			assnNode.calCache = null;
		}
	}

	public int SetPeriodAssnActualOvtWork(Guid guid, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		int result = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		double periodActualOvtWork = GetPeriodActualOvtWork(assnNode, dtStart, dtEnd);
		double periodOvtWork = GetPeriodOvtWork(assnNode, dtStart, dtEnd);
		if (CommonFunc.IsSameWork(periodActualOvtWork, wrk) && CommonFunc.IsSameWork(periodActualOvtWork, periodOvtWork))
		{
			return result;
		}
		SetNodeDirty(assnNode, fDirty: true);
		if (!taskCntr.HasGuid(assnNode.taskGuid) && taskCntr.LoadGuid(assnNode.taskGuid) != 0)
		{
			return 134217729;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		return SetPeriodActualOvtWork(assnNode, taskNode, dtStart, dtEnd, wrk, fRollup);
	}

	public int SetPeriodAssnStartDate(Guid guid, DateTime dtStart, DateTime dtEnd, DateTime dt, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnFinishDate(Guid guid, DateTime dtStart, DateTime dtEnd, DateTime dt, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnStopDate(Guid guid, DateTime dtStart, DateTime dtEnd, DateTime dtStop, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnResumeDate(Guid guid, DateTime dtStart, DateTime dtEnd, DateTime dtResume, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnActStartDate(Guid guid, DateTime dtStart, DateTime dtEnd, DateTime dtActStart, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnActFinishDate(Guid guid, DateTime dtStart, DateTime dtEnd, DateTime dtActFinish, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnDelay(Guid guid, DateTime dtStart, DateTime dtEnd, RelTime durDelay, bool fRollup)
	{
		return 134217736;
	}

	public int SetPeriodAssnSchedCost(Guid guid, DateTime dtStart, DateTime dtEnd, double schedCost, bool fRollup)
	{
		int num = 0;
		return 134217736;
	}

	public int SetPeriodAssnOvtCost(Guid guid, DateTime dtStart, DateTime dtEnd, double ovtCost, bool fRollup)
	{
		int num = 0;
		return 134217736;
	}

	public int SetPeriodAssnRemainingCost(Guid guid, DateTime dtStart, DateTime dtEnd, double remainingCost, bool fRollup)
	{
		int num = 0;
		return 134217736;
	}

	public int SetPeriodAssnRemainingOvtCost(Guid guid, DateTime dtStart, DateTime dtEnd, double remainningOvtCost, bool fRollup)
	{
		int num = 0;
		return 134217736;
	}

	public int SetPeriodAssnActualCost(Guid guid, DateTime dtStart, DateTime dtEnd, double cost, bool fRollup)
	{
		int num = 0;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		AssnNode assnNode = FindAssnNode(guid);
		if (taskCntr == null)
		{
			return 134217734;
		}
		if (assnNode == null)
		{
			return 134217755;
		}
		if (!taskCntr.HasGuid(assnNode.taskGuid))
		{
			num = taskCntr.LoadGuid(assnNode.taskGuid);
			if (num != 0)
			{
				return 134217729;
			}
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		double periodActualCost = GetPeriodActualCost(assnNode, dtStart, dtEnd);
		if (periodActualCost == cost)
		{
			return num;
		}
		SetNodeDirty(assnNode, fDirty: true);
		return SetPeriodActualCost(assnNode, taskNode, dtStart, dtEnd, cost, fRollup);
	}

	public int SetPeriodAssnActualOvtCost(Guid guid, DateTime dtStart, DateTime dtEnd, double actualOvtCost, bool fRollup)
	{
		int num = 0;
		return 134217736;
	}

	public int SetPeriodActualCost(AssnNode assnNode, TaskNode taskNode, DateTime dtStart, DateTime dtEnd, double cost, bool fRollup)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturCost actualCostContour = assnNode.actualCostContour;
		if (WorkTimeBetween(assnNode, dtStart, dtEnd) != WinConst.s_zero_duration)
		{
			dtStart = GetNextStartDate(assnNode, dtStart);
			dtEnd = GetPrevFinishDate(assnNode, dtEnd);
		}
		if (actualCostContour == null)
		{
			assnNode.actualCostContour = new CturCost();
			actualCostContour = assnNode.actualCostContour;
			((Int64Contour)actualCostContour).startDate = dtStart;
			((Int64Contour)actualCostContour).finishDate = dtStart;
		}
		else if (((Int64Contour)actualCostContour).startDate > dtStart)
		{
			actualCostContour.InsertValue(RelTime.op_Implicit(0), new RelTime(((Int64Contour)actualCostContour).startDate - dtStart), 0.0, (ContourSegmentFlags)0);
			((Int64Contour)actualCostContour).startDate = dtStart;
		}
		RelTime timeStart = default(RelTime);
		((RelTime)(ref timeStart))._002Ector(dtStart - ((Int64Contour)actualCostContour).startDate);
		RelTime timeEnd = default(RelTime);
		((RelTime)(ref timeEnd))._002Ector(dtEnd - ((Int64Contour)actualCostContour).startDate);
		actualCostContour.SetValueBetween(timeStart, timeEnd, cost);
		InvalidateCosts(assnNode);
		return result;
	}

	public int SetPeriodActualWork(AssnNode assnNode, TaskNode taskNode, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		double num = wrk;
		double num2 = GetPeriodActualWork(assnNode, dtStart, dtEnd);
		double num3 = GetPeriodActualOvtWork(assnNode, dtStart, dtEnd);
		double periodRegularWork = GetPeriodRegularWork(assnNode, dtStart, dtEnd);
		double periodRemainingOvtWork = GetPeriodRemainingOvtWork(assnNode, dtStart, dtEnd);
		double num4 = num2 - num3;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		bool flag = base.doc.IsScheduleFromStart();
		bool flag2 = false;
		GetCalCntr();
		CturWork actualWorkContour = assnNode.actualWorkContour;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		RelTime s_zero_duration2 = WinConst.s_zero_duration;
		RelTime s_zero_duration3 = WinConst.s_zero_duration;
		if (num2 == wrk)
		{
			return result;
		}
		if (assnNode.fCost)
		{
			return 134217741;
		}
		bool flag3 = false;
		if (wrk == 0.0 && (dtStart > assnNode.dtFinish || dtEnd <= assnNode.dtStart))
		{
			return result;
		}
		if (taskNode != null && taskNode.fFreeform)
		{
			taskNode.freeformStartString = null;
		}
		if (taskNode != null && taskNode.fSummary)
		{
			if (dtStart >= TaskCntr.GetFinish(taskNode) || dtEnd <= TaskCntr.GetStart(taskNode))
			{
				return 134217741;
			}
			if (dtStart < TaskCntr.GetStart(taskNode))
			{
				dtStart = TaskCntr.GetStart(taskNode);
			}
			if (dtEnd > TaskCntr.GetFinish(taskNode))
			{
				dtEnd = TaskCntr.GetFinish(taskNode);
			}
		}
		if (wrk != 0.0 && actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
			actualWorkContour = assnNode.actualWorkContour;
		}
		if (periodRemainingOvtWork > 0.0 && wrk > periodRegularWork + num3)
		{
			double num5 = wrk - (periodRegularWork + num3);
			if (num5 > periodRemainingOvtWork)
			{
				num5 = periodRemainingOvtWork;
			}
			num3 += num5;
			num2 += num5;
			periodRemainingOvtWork -= num5;
			result = SetPeriodActualOvtWork(assnNode, taskNode, dtStart, dtEnd, num3, fRollup: false);
		}
		if (wrk < num2)
		{
			if (num3 > 0.0)
			{
				if (wrk <= num4)
				{
					result = SetPeriodActualOvtWork(assnNode, taskNode, dtStart, dtEnd, 0.0, fRollup: false);
					num2 -= num3;
					num3 = 0.0;
				}
				else
				{
					result = SetPeriodActualOvtWork(assnNode, taskNode, dtStart, dtEnd, wrk - num4, fRollup: false);
					num3 = wrk - num4;
					num2 = num4 + num3;
					wrk -= num3;
				}
			}
		}
		else
		{
			wrk -= num3;
		}
		DateTime dateTime = dtStart;
		if (CreateActualExceptionIfRequired(assnNode, dtStart, dtEnd, fOnlyExc: false, fPreferDefaultDay: true))
		{
			if (TaskCntr.GetStart(taskNode) < assnNode.dtStart)
			{
				flag3 = true;
			}
		}
		else if (WorkTimeBetween(assnNode, dtStart, dtEnd) == WinConst.s_zero_duration && num == 0.0)
		{
			flag2 = true;
			if (IsFreeform(assnNode) && dtStart.Date == assnNode.dtStart.Date)
			{
				dateTime = dtStart.Date.AddDays(1.0);
				if (dateTime >= dtEnd)
				{
					flag2 = false;
				}
			}
		}
		dtStart = GetNextStartDate(assnNode, dtStart);
		dtEnd = GetPrevFinishDate(assnNode, dtEnd);
		if (assnNode.dtStop < assnNode.dtStart)
		{
			assnNode.dtStop = assnNode.dtStart;
		}
		DateTime dateTime2 = dtStart;
		DateTime dateTime3 = dtEnd;
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dtStart2 = assnNode.dtStart;
		DateTime dtFinish = assnNode.dtFinish;
		if (flag)
		{
			if (dtStart < dtStart2 && dtStart2 < dtEnd)
			{
				dtStart = dtStart2;
			}
			if (dtStart < finish && finish < dtEnd && assnNode.wrkRemaining <= wrk)
			{
				dtEnd = finish;
			}
		}
		else
		{
			if (dtStart < start && start < dtEnd && assnNode.wrkRemaining <= wrk)
			{
				dtStart = start;
			}
			if (dtStart < dtFinish && dtFinish < dtEnd && assnNode.wrkRemaining <= wrk)
			{
				dtEnd = dtFinish;
			}
		}
		bool flag4 = false;
		DateTime dateTime4 = assnNode.dtActualStart;
		DateTime dateTime5 = WinConst.s_bad_date;
		DateTime dateTime6 = WinConst.s_bad_date;
		RelTime val = WinConst.s_zero_duration;
		double num6 = 0.0;
		if (CommonFunc.IsBadDate(dateTime4))
		{
			if (assnNode.dtStart < dtStart || (PeekTotalDelay(assnNode) != WinConst.s_zero_duration && flag))
			{
				flag4 = true;
				dateTime5 = taskNode.dtActualStart;
				dateTime6 = start;
				val = PeekTotalDelay(assnNode);
			}
			if (!TaskCntr.IsSummary(taskNode))
			{
				assnNode.dtStart = dtStart;
				RecomputeAssnFromStartDate(assnNode);
			}
			SetContourActualStartDate(assnNode, taskCntr, taskNode, assnNode.dtStart);
			dtStart2 = assnNode.dtStart;
			dtFinish = assnNode.dtFinish;
			dateTime4 = assnNode.dtActualStart;
			start = TaskCntr.GetStart(taskNode);
			finish = TaskCntr.GetFinish(taskNode);
		}
		else
		{
			num6 = assnNode.wrkActual;
		}
		DateTime dtResume = assnNode.dtResume;
		if (assnNode.wrkRemaining != 0.0)
		{
			if (dtEnd > dtResume)
			{
				result = RescheduleRemainingWorkAfter(assnNode, dateTime3);
			}
			if (CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			double periodRegularWork2 = GetPeriodRegularWork(assnNode, dtStart, dtEnd);
			if (wrk > periodRegularWork2)
			{
				bool fFixed = ((assnNode.dtFinish <= dtFinish) ? true : false);
				result = ReduceRemainingWork(assnNode, wrk - periodRegularWork2, fTS: true, fFixed);
			}
			else if (wrk < periodRegularWork2)
			{
				result = IncreaseRemainingWork(assnNode, periodRegularWork2 - wrk);
			}
			dtStart2 = assnNode.dtStart;
			dtFinish = assnNode.dtFinish;
			dateTime4 = assnNode.dtStart;
			if (CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
		}
		else if (dtStart == dtEnd)
		{
			if (dtStart != dateTime4)
			{
				return 134234116;
			}
			if (wrk == 0.0)
			{
				return result;
			}
			double num7 = assnNode.units;
			if (num7 == 0.0)
			{
				num7 = 10000.0;
			}
			s_zero_duration3 = CommonFunc.ComputeDuration(wrk, num7);
			s_zero_duration2 = WinConst.s_zero_duration;
			if (flag || (!flag && HasStarted(assnNode)))
			{
				dtEnd = dateTime3;
				s_zero_duration2 = WorkTimeBetween(assnNode, dtStart, dtEnd);
				if (s_zero_duration2 > s_zero_duration3)
				{
					s_zero_duration2 = s_zero_duration3;
					dtEnd = GetDateEnd(assnNode, dtStart, s_zero_duration2);
				}
			}
			else
			{
				dtStart = dateTime2;
				s_zero_duration2 = WorkTimeBetween(assnNode, dtStart, dtEnd);
				if (s_zero_duration2 > s_zero_duration3)
				{
					s_zero_duration2 = s_zero_duration3;
					dtStart = GetDateStart(assnNode, dtEnd, s_zero_duration2);
				}
			}
		}
		if (dtStart < dateTime4)
		{
			assnNode.levelingDelay = WinConst.s_zero_duration;
			SetContourActualStartDate(assnNode, taskCntr, taskNode, dtStart);
			val = PeekTotalDelay(assnNode);
			dateTime4 = assnNode.dtActualStart;
			if (dateTime4 < start)
			{
				RecomputeTaskDates(assnNode);
			}
			if (assnNode.wrkActual == 0.0)
			{
				flag3 = true;
			}
		}
		else if (dtEnd > dtFinish && wrk == 0.0)
		{
			flag3 = true;
		}
		s_zero_duration = ActualWorkTimeBetween(assnNode, dateTime4, dtStart, fRestrict: false);
		s_zero_duration2 = ActualWorkTimeBetween(assnNode, dateTime4, dtEnd, fRestrict: false);
		actualWorkContour.SetValueBetween(s_zero_duration, s_zero_duration2, wrk);
		if (flag2)
		{
			RelTime timeStart = ActualWorkTimeBetween(assnNode, dateTime4, dateTime, fRestrict: false);
			actualWorkContour.RemoveValuesBetween(timeStart, s_zero_duration2);
			actualOvtWorkContour?.RemoveValuesBetween(timeStart, s_zero_duration2);
			ClearActualExceptions(assnNode, dateTime, dateTime3);
		}
		else if (flag4)
		{
			if (s_zero_duration >= val)
			{
				RelTime val2 = actualWorkContour.TrimInitialZero();
				if (val2 > s_zero_duration)
				{
					actualWorkContour.InsertValue(WinConst.s_zero_duration, val2 - s_zero_duration, 0.0, (ContourSegmentFlags)0);
				}
				assnNode.dtActualStart = dtStart;
				assnNode.dtStart = dtStart;
				if (flag)
				{
					assnNode.durDelay += s_zero_duration - val;
				}
				assnNode.levelingDelay = WinConst.s_zero_duration;
			}
			if (CommonFunc.IsBadDate(dateTime5) || taskNode.dtActualStart < dateTime5)
			{
				if (CommonFunc.IsBadDate(dateTime5))
				{
					if (TaskCntr.IsSummary(taskNode))
					{
						RelTime durDelay = WorkTimeBetween(assnNode, dateTime6, dtStart);
						assnNode.durDelay = durDelay;
						assnNode.dtStart = dtStart;
					}
					else
					{
						DateTime dateTime7;
						if (taskNode.fFreeform)
						{
							CalendarFunctionality calendar = taskCntr.GetCalendar(taskNode);
							dateTime7 = calendar.GetDateStart(dtStart, val);
						}
						else
						{
							dateTime7 = GetDateStart(assnNode, dtStart, val);
						}
						if (dateTime6 > dateTime7)
						{
							dateTime7 = dateTime6;
						}
						if (!CommonFunc.IsBadDate(assnNode.dtActualStart) && dateTime7 > assnNode.dtActualStart)
						{
							dateTime7 = assnNode.dtActualStart;
						}
						taskNode.dtActualStart = dateTime7;
						taskNode.dtStart = dateTime7;
					}
				}
				else
				{
					taskNode.dtActualStart = dateTime5;
					taskNode.dtStart = dateTime5;
				}
				AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
				taskCntr.ChangingTaskStart(taskNode, taskAssignments);
				if (TaskCntr.HasRealCostAssn(taskAssignments) && !TaskCntr.HasOnlyCostAssn(taskAssignments))
				{
					int num8 = ((taskAssignments != null) ? taskAssignments.Length : 0);
					for (int i = 0; i < num8; i++)
					{
						AssnNode assnNode2 = taskAssignments[i];
						if (IsCostResource(assnNode2) && assnNode2.dtStart < taskNode.dtActualStart)
						{
							AssnPushesTaskEarlier(assnNode2, taskCntr, taskNode, assnNode2.dtStart);
						}
					}
				}
			}
		}
		if (flag3)
		{
			if (assnNode.wrkActual != 0.0 || actualWorkContour.TotalValue != 0.0)
			{
				actualWorkContour.TrimTrailingZero();
			}
			if (assnNode.wrkActualOvt != 0.0)
			{
				actualOvtWorkContour.TrimTrailingZero();
			}
		}
		DateTime dateEnd = GetDateEnd(assnNode, assnNode.dtStart, actualWorkContour.TotalDuration);
		if (dateEnd > assnNode.dtStop && dateEnd <= assnNode.dtResume && WorkTimeBetween(assnNode, assnNode.dtStop, assnNode.dtResume) != WinConst.s_zero_duration)
		{
			assnNode.dtStop = dateEnd;
		}
		RecomputeAssnFromActualContour(assnNode);
		NormalizeContour(assnNode);
		if (!TaskCntr.IsSummary(taskNode))
		{
			RecomputeTaskDates(assnNode);
		}
		if (HasStarted(assnNode) && num6 != 0.0 && assnNode.wrkActual == 0.0 && assnNode.wrkTotal != 0.0)
		{
			assnNode.dtActualStart = WinConst.s_bad_date;
			if (actualWorkContour != null)
			{
				actualWorkContour = null;
				assnNode.actualWorkContour = actualWorkContour;
			}
		}
		if (fRollup)
		{
			taskCntr.RollupAssnWork(taskNode, fSummaryOK: false);
			taskCntr.RecomputeAssnDelay(taskNode);
		}
		InvalidateCosts(assnNode);
		if (taskNode != null && taskNode.fFreeform)
		{
			if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
			{
				taskNode.freeformFinishString = null;
			}
			bool fFreeformStartStringNull = taskNode.fFreeformStartStringNull;
			bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
			bool fFreeformDurationStringNull = taskNode.fFreeformDurationStringNull;
			if ((fFreeformStartStringNull && fFreeformFinishStringNull) || (fFreeformStartStringNull && fFreeformDurationStringNull) || (fFreeformFinishStringNull && fFreeformDurationStringNull))
			{
				TaskCntr.EnsureTaskDatesAreEntered(taskNode);
			}
			SnapTaskBoundariesToAssignments(taskNode);
		}
		return result;
	}

	public int SetPeriodActualOvtWork(AssnNode assnNode, TaskNode taskNode, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		bool flag = base.doc.IsScheduleFromStart();
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		if (wrk == 0.0 && dtStart >= assnNode.dtFinish && dtEnd <= assnNode.dtStart)
		{
			return num;
		}
		if (assnNode.fCost)
		{
			return 134217741;
		}
		bool flag2 = false;
		if (taskNode.fSummary)
		{
			if (dtStart >= TaskCntr.GetFinish(taskNode) || dtEnd <= TaskCntr.GetStart(taskNode))
			{
				return 134217741;
			}
			if (dtStart < TaskCntr.GetStart(taskNode))
			{
				dtStart = TaskCntr.GetStart(taskNode);
			}
			if (dtEnd > TaskCntr.GetFinish(taskNode))
			{
				dtEnd = TaskCntr.GetFinish(taskNode);
			}
		}
		if (CreateActualExceptionIfRequired(assnNode, dtStart, dtEnd, fOnlyExc: false, fPreferDefaultDay: true))
		{
			if (num != 0)
			{
				return num;
			}
			if (TaskCntr.GetStart(taskNode) < assnNode.dtStart)
			{
				flag2 = true;
			}
		}
		dtStart = GetNextStartDate(assnNode, dtStart);
		dtEnd = GetPrevFinishDate(assnNode, dtEnd);
		if (assnNode.dtStop < assnNode.dtStart)
		{
			assnNode.dtStop = assnNode.dtStart;
		}
		DateTime dateTime = dtStart;
		DateTime dateTime2 = dtEnd;
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dtStart2 = assnNode.dtStart;
		DateTime dtFinish = assnNode.dtFinish;
		DateTime dateTime3 = assnNode.dtActualStart;
		bool flag3 = false;
		DateTime dateTime4 = WinConst.s_bad_date;
		DateTime dateTime5 = WinConst.s_bad_date;
		RelTime durSpan = WinConst.s_zero_duration;
		double num2 = 0.0;
		RelTime s_zero_duration = WinConst.s_zero_duration;
		RelTime s_zero_duration2 = WinConst.s_zero_duration;
		RelTime s_zero_duration3 = WinConst.s_zero_duration;
		if (flag)
		{
			if (dtStart < dtStart2 && dtStart2 < dtEnd)
			{
				dtStart = dtStart2;
			}
			if (dtStart < finish && finish < dtEnd && assnNode.wrkRemaining <= wrk)
			{
				dtEnd = finish;
			}
		}
		else
		{
			if (dtStart < start && start < dtEnd && assnNode.wrkRemaining <= wrk)
			{
				dtStart = start;
			}
			if (dtStart < dtFinish && dtFinish < dtEnd && assnNode.wrkRemaining <= wrk)
			{
				dtEnd = dtFinish;
			}
		}
		if (actualOvtWorkContour == null)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
			actualOvtWorkContour = assnNode.actualOvtWorkContour;
		}
		if (CommonFunc.IsBadDate(dateTime3))
		{
			if (assnNode.dtStart < dtStart)
			{
				flag3 = true;
				dateTime5 = taskNode.dtActualStart;
				dateTime4 = start;
				durSpan = PeekTotalDelay(assnNode);
			}
			SetContourActualStartDate(assnNode, taskCntr, taskNode, assnNode.dtStart);
			dtStart2 = assnNode.dtStart;
			dtFinish = assnNode.dtFinish;
			dateTime3 = assnNode.dtActualStart;
			start = TaskCntr.GetStart(taskNode);
			finish = TaskCntr.GetFinish(taskNode);
		}
		else
		{
			num2 = assnNode.wrkActual;
		}
		DateTime dtResume = assnNode.dtResume;
		if (assnNode.wrkRemaining != 0.0)
		{
			if (dtEnd > dtResume && PeekRegularRemainingWork(assnNode) != 0.0)
			{
				EnsureActualWorkContour(assnNode);
				RescheduleRemainingWorkAfter(assnNode, dateTime2);
			}
			if (CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
			double periodActualOvtWork = GetPeriodActualOvtWork(assnNode, dtStart, dtEnd);
			if (wrk > periodActualOvtWork)
			{
				bool fFixed = true;
				ReduceRemainingOvtWork(assnNode, wrk - periodActualOvtWork, fTS: true, fFixed);
			}
			else if (wrk < periodActualOvtWork)
			{
				IncreaseRemainingOvtWork(assnNode, periodActualOvtWork - wrk);
			}
			dtStart2 = assnNode.dtStart;
			dtFinish = assnNode.dtFinish;
			dateTime3 = assnNode.dtStart;
			if (CommonFunc.IsBadDate(assnNode.dtActualStart))
			{
				assnNode.dtActualStart = assnNode.dtStart;
			}
		}
		else if (dtStart == dtEnd)
		{
			if (dtStart != dateTime3)
			{
				return 134234116;
			}
			if (wrk == 0.0)
			{
				return num;
			}
			double num3 = assnNode.units;
			if (num3 == 0.0)
			{
				num3 = 10000.0;
			}
			s_zero_duration3 = CommonFunc.ComputeDuration(wrk, num3);
			s_zero_duration2 = WinConst.s_zero_duration;
			if (flag || (!flag && HasStarted(assnNode)))
			{
				dtEnd = dateTime2;
				s_zero_duration2 = WorkTimeBetween(assnNode, dtStart, dtEnd);
				if (s_zero_duration2 > s_zero_duration3)
				{
					s_zero_duration2 = s_zero_duration3;
					dtEnd = GetDateEnd(assnNode, dtStart, s_zero_duration2);
				}
			}
			else
			{
				dtStart = dateTime;
				s_zero_duration2 = WorkTimeBetween(assnNode, dtStart, dtEnd);
				if (s_zero_duration2 > s_zero_duration3)
				{
					s_zero_duration2 = s_zero_duration3;
					dtStart = GetDateStart(assnNode, dtEnd, s_zero_duration2);
				}
			}
		}
		if (dtStart < dateTime3)
		{
			assnNode.levelingDelay = WinConst.s_zero_duration;
			SetContourActualStartDate(assnNode, taskCntr, taskNode, dtStart);
			dateTime3 = assnNode.dtActualStart;
			if (dateTime3 < start)
			{
				RecomputeTaskDates(assnNode);
			}
			if (assnNode.wrkActual == 0.0)
			{
				flag2 = true;
			}
		}
		else if (dtEnd >= dtFinish && wrk == 0.0)
		{
			flag2 = true;
		}
		s_zero_duration = ActualWorkTimeBetween(assnNode, dateTime3, dtStart, fRestrict: false);
		s_zero_duration2 = ActualWorkTimeBetween(assnNode, dateTime3, dtEnd, fRestrict: false);
		actualOvtWorkContour.SetValueBetween(s_zero_duration, s_zero_duration2, wrk);
		if (flag3)
		{
			CturWork actualWorkContour = assnNode.actualWorkContour;
			actualOvtWorkContour.RemoveValuesBetween(RelTime.op_Implicit(0), s_zero_duration);
			actualWorkContour?.RemoveValuesBetween(RelTime.op_Implicit(0), s_zero_duration);
			assnNode.dtActualStart = dtStart;
			assnNode.dtStart = dtStart;
			if (flag)
			{
				assnNode.durDelay += s_zero_duration;
			}
			if (CommonFunc.IsBadDate(dateTime5) || taskNode.dtActualStart < dateTime5)
			{
				DateTime start2 = TaskCntr.GetStart(taskNode);
				if (CommonFunc.IsBadDate(dateTime5))
				{
					if (TaskCntr.IsSummary(taskNode))
					{
						RelTime durDelay = WorkTimeBetween(assnNode, dateTime4, dtStart);
						assnNode.dtStart = dtStart;
						assnNode.durDelay = durDelay;
					}
					else
					{
						DateTime dateTime6 = GetDateStart(assnNode, dtStart, durSpan);
						if (dateTime4 > dateTime6)
						{
							dateTime6 = dateTime4;
						}
						taskNode.dtActualStart = dateTime6;
						taskCntr.SetStart(taskNode, dateTime6);
					}
				}
				else
				{
					taskNode.dtActualStart = dateTime5;
					taskCntr.SetStart(taskNode, dateTime5);
				}
				if (!TaskCntr.IsSummary(taskNode))
				{
					taskCntr.TaskStartDateChanged(taskNode, start2);
				}
			}
		}
		if (flag2)
		{
			CturWork actualWorkContour2 = assnNode.actualWorkContour;
			actualOvtWorkContour.TrimTrailingZero();
			actualWorkContour2?.TrimTrailingZero();
		}
		DateTime dateEnd = GetDateEnd(assnNode, assnNode.dtStart, actualOvtWorkContour.TotalDuration);
		if (dateEnd > assnNode.dtStop && dateEnd <= assnNode.dtResume && WorkTimeBetween(assnNode, assnNode.dtStop, assnNode.dtResume) != WinConst.s_zero_duration)
		{
			assnNode.dtStop = dateEnd;
		}
		RecomputeAssnFromActualOvtContour(assnNode);
		NormalizeContour(assnNode);
		assnNode.durDelay = WinConst.s_zero_duration;
		if (!TaskCntr.IsSummary(taskNode))
		{
			taskCntr.RecomputeAssnDates(taskNode);
			RecomputeTaskDates(assnNode);
		}
		if (HasStarted(assnNode) && num2 != 0.0 && assnNode.wrkActual == 0.0 && assnNode.wrkTotal != 0.0)
		{
			assnNode.dtActualStart = WinConst.s_bad_date;
			CturWork actualWorkContour3 = assnNode.actualWorkContour;
			if (actualWorkContour3 != null)
			{
				actualWorkContour3 = null;
				assnNode.actualWorkContour = actualWorkContour3;
			}
		}
		if (fRollup)
		{
			taskCntr.RollupAssnWork(taskNode, fSummaryOK: false);
			taskCntr.RecomputeAssnDelay(taskNode);
		}
		InvalidateCosts(assnNode);
		return num;
	}

	public int SetPeriodRemainingWork(AssnNode assnNode, TaskNode taskNode, DateTime dtStart, DateTime dtEnd, double wrk, bool fRollup)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = base.doc.IsScheduleFromStart();
		double periodRemainingWork = GetPeriodRemainingWork(assnNode, dtStart, dtEnd);
		double num2 = wrk;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		DateTime taskStartDate = GetTaskStartDate(assnNode);
		DateTime taskFinishDate = GetTaskFinishDate(assnNode);
		IsUnAssigned(assnNode);
		if (num2 == periodRemainingWork)
		{
			return num;
		}
		if (wrk == 0.0 && (dtStart > assnNode.dtFinish || dtEnd < assnNode.dtStart))
		{
			return num;
		}
		if (taskNode != null && taskNode.fFreeform)
		{
			taskNode.freeformStartString = null;
		}
		if (remainingWorkContour == null)
		{
			CreateRemainingWorkContour(assnNode, fForLoad: false);
			remainingWorkContour = assnNode.remainingWorkContour;
		}
		dtStart = GetNextStartDate(assnNode, dtStart);
		dtEnd = GetPrevFinishDate(assnNode, dtEnd);
		DateTime dateTime = dtStart;
		DateTime dateTime2 = dtEnd;
		DateTime dtStart2 = assnNode.dtStart;
		DateTime dateTime3 = GetRemainderStartDate(assnNode);
		DateTime dateTime4 = assnNode.dtFinish;
		if (flag)
		{
			if (dtStart < dateTime3 && dateTime3 < dtEnd)
			{
				dtStart = dateTime3;
			}
			if (dtStart < taskFinishDate && taskFinishDate < dtEnd)
			{
				dtEnd = taskFinishDate;
			}
		}
		else
		{
			if (dtStart < taskStartDate && taskStartDate < dtEnd)
			{
				dtStart = taskStartDate;
			}
			if (dtStart < dateTime4 && dateTime4 < dtEnd)
			{
				dtEnd = dateTime4;
			}
		}
		RelTime val;
		RelTime val2;
		if (dtStart >= dateTime3)
		{
			val = WorkTimeBetween(assnNode, dateTime3, dtStart);
			val2 = WorkTimeBetween(assnNode, dateTime3, dtEnd);
		}
		else
		{
			val = WinConst.s_zero_duration;
			val2 = RemainingWorkTimeBetween(assnNode, dtStart, dtEnd, fRestrict: false);
		}
		if (val == val2)
		{
			if (dtStart != dtEnd || dtStart != dateTime3)
			{
				return 134234112;
			}
			if (wrk == 0.0)
			{
				return num;
			}
			double num3 = assnNode.units;
			if (num3 == 0.0)
			{
				num3 = 10000.0;
			}
			RelTime val3 = CommonFunc.ComputeDuration(wrk, num3);
			if (flag || (!flag && HasStarted(assnNode)))
			{
				dtEnd = dateTime2;
				val2 = WorkTimeBetween(assnNode, dtEnd, dtEnd);
				if (val2 > val3 || val == val2)
				{
					val2 = val3;
					dtEnd = GetDateEnd(assnNode, dtStart, val2);
				}
			}
			else
			{
				dtStart = dateTime;
				val2 = WorkTimeBetween(assnNode, dtStart, dtEnd);
				if (val2 > val3 || val == val2)
				{
					val2 = val3;
					dtStart = GetDateStart(assnNode, dtEnd, val);
				}
			}
		}
		if (wrk != 0.0 && assnNode.wrkRemainingOvt != 0.0)
		{
			RelTime val4 = val2 - val;
			RelTime remainingDuration = GetRemainingDuration(assnNode);
			if (dtStart >= dateTime3)
			{
				remainingDuration -= remainingWorkContour.GetNonZeroValueDurBetween(val, val2);
				remainingDuration += val4;
			}
			else
			{
				remainingDuration += val4;
			}
			if (remainingDuration > WinConst.s_zero_duration)
			{
				double units = CommonFunc.ComputeUnits(assnNode.wrkRemainingOvt, remainingDuration, relativeDuration: true);
				double num4 = CommonFunc.ComputeWork(val4, units);
				if (num4 >= wrk)
				{
					return 134234117;
				}
				wrk -= num4;
			}
		}
		if (HasFinished(assnNode) && dtStart < dateTime4)
		{
			return 134234118;
		}
		if (HasStarted(assnNode) && dtStart < dateTime3)
		{
			return 134234118;
		}
		if (taskNode != null && dtStart < taskStartDate)
		{
			num = taskCntr.CheckNewTaskStart(taskNode, dtStart);
			if (num != 0)
			{
				return num;
			}
		}
		if (taskNode != null && dtStart > taskFinishDate)
		{
			num = taskCntr.CheckNewTaskFinish(taskNode, dtEnd);
			if (num != 0)
			{
				return num;
			}
		}
		if (dateTime3 == dateTime4)
		{
			if (flag || (!flag && HasStarted(assnNode)))
			{
				dateTime4 = (assnNode.dtFinish = dtEnd);
			}
			else
			{
				dtStart2 = dtStart;
				dateTime3 = dtStart;
				assnNode.dtStart = dtStart2;
			}
		}
		if (taskNode != null && dtStart < taskStartDate)
		{
			num = AssnPushesTaskEarlier(assnNode, taskCntr, taskNode, dtStart);
			if (num != 0)
			{
				return num;
			}
			taskStartDate = TaskCntr.GetStart(taskNode);
			dtStart2 = assnNode.dtStart;
			dateTime3 = GetRemainderStartDate(assnNode);
		}
		if (taskNode != null && dtStart > taskFinishDate)
		{
			num = AssnPushesTaskLater(assnNode, taskCntr, taskNode, dtEnd);
			if (num != 0)
			{
				return num;
			}
			taskFinishDate = TaskCntr.GetFinish(taskNode);
			dateTime4 = assnNode.dtFinish;
		}
		if ((dtStart < dateTime3 && flag) || (dtEnd > dateTime4 && !flag))
		{
			RelTime s_zero_duration = WinConst.s_zero_duration;
			if (flag)
			{
				s_zero_duration = WorkTimeBetween(assnNode, dtStart, dateTime3);
				remainingWorkContour.InsertValue(WinConst.s_zero_duration, s_zero_duration, 0.0, (ContourSegmentFlags)0);
			}
			else
			{
				s_zero_duration = WorkTimeBetween(assnNode, dateTime4, dtEnd);
			}
			RelTime durDelay = assnNode.durDelay;
			RelTime levelingDelay = assnNode.levelingDelay;
			if (s_zero_duration != WinConst.s_zero_duration && durDelay != WinConst.s_zero_duration)
			{
				if (durDelay >= s_zero_duration)
				{
					assnNode.durDelay = durDelay - s_zero_duration;
					s_zero_duration = WinConst.s_zero_duration;
				}
				else
				{
					s_zero_duration -= durDelay;
					assnNode.durDelay = WinConst.s_zero_duration;
				}
			}
			if (s_zero_duration != WinConst.s_zero_duration && levelingDelay != WinConst.s_zero_duration)
			{
				if (levelingDelay >= s_zero_duration)
				{
					assnNode.levelingDelay = levelingDelay - s_zero_duration;
					s_zero_duration = WinConst.s_zero_duration;
				}
				else
				{
					s_zero_duration -= levelingDelay;
					assnNode.levelingDelay = WinConst.s_zero_duration;
				}
			}
			if (flag)
			{
				assnNode.dtStart = dtStart;
				dtStart2 = dtStart;
				dateTime3 = dtStart;
			}
			else
			{
				assnNode.dtFinish = dtEnd;
				dateTime4 = dtEnd;
			}
		}
		if (dtStart < dateTime3 && !flag)
		{
			RelTime timeEnd = WorkTimeBetween(assnNode, dtStart, dateTime3);
			remainingWorkContour.InsertValue(WinConst.s_zero_duration, timeEnd, 0.0, (ContourSegmentFlags)0);
			RecomputeAssnFromRemainingContour(assnNode);
			dateTime3 = GetRemainderStartDate(assnNode);
		}
		remainingWorkContour.SetValueBetween(val, val2, wrk);
		RecomputeAssnFromRemainingContour(assnNode);
		NormalizeContour(assnNode);
		if (fRollup && taskNode != null)
		{
			taskCntr.RollupAssnWork(taskNode, fSummaryOK: false);
			if (flag)
			{
				RecomputeDelay(assnNode, taskNode);
			}
		}
		InvalidateCosts(assnNode);
		if (taskNode != null && taskNode.fFreeform)
		{
			if (!CommonFunc.IsBadDate(taskNode.dtActualFinish))
			{
				taskNode.freeformFinishString = null;
			}
			bool fFreeformStartStringNull = taskNode.fFreeformStartStringNull;
			bool fFreeformFinishStringNull = taskNode.fFreeformFinishStringNull;
			bool fFreeformDurationStringNull = taskNode.fFreeformDurationStringNull;
			if ((fFreeformStartStringNull && fFreeformFinishStringNull) || (fFreeformStartStringNull && fFreeformDurationStringNull) || (fFreeformFinishStringNull && fFreeformDurationStringNull))
			{
				TaskCntr.EnsureTaskDatesAreEntered(taskNode);
			}
			SnapTaskBoundariesToAssignments(taskNode);
		}
		return num;
	}

	public double GetPeriodWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		if (!assnNode.fCost)
		{
			return GetPeriodRemainingWork(assnNode, dtStart, dtEnd) + GetPeriodActualWork(assnNode, dtStart, dtEnd);
		}
		return 0.0;
	}

	public double GetPeriodRegularWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		if (!assnNode.fCost)
		{
			return GetPeriodRegularRemainingWork(assnNode, dtStart, dtEnd) + GetPeriodRegularActualWork(assnNode, dtStart, dtEnd);
		}
		return 0.0;
	}

	public double GetPeriodOvtWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		if (!assnNode.fCost)
		{
			return GetPeriodRemainingOvtWork(assnNode, dtStart, dtEnd) + GetPeriodActualOvtWork(assnNode, dtStart, dtEnd);
		}
		return 0.0;
	}

	public double GetPeriodRemainingOvtWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (dtStart >= dtEnd || !CanRollupAssn(assnNode) || assnNode.fCost)
		{
			return num;
		}
		bool flag = base.doc.IsScheduleFromStart();
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dtStart2 = assnNode.dtStart;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		DateTime dtFinish = assnNode.dtFinish;
		if (CommonFunc.IsZeroWork(assnNode.wrkRemainingOvt) || (HasStarted(assnNode) && remainderStartDate > dtEnd))
		{
			return num;
		}
		if (flag)
		{
			if (start > dtEnd)
			{
				return num;
			}
			if (dtStart > dtFinish)
			{
				return num;
			}
		}
		else
		{
			if (dtStart2 > dtEnd)
			{
				return num;
			}
			if (dtStart > finish)
			{
				return num;
			}
		}
		if (dtStart <= remainderStartDate && dtEnd >= dtFinish)
		{
			num = assnNode.wrkRemainingOvt;
		}
		else
		{
			RelTime val = RemainingWorkTimeBetween(assnNode, remainderStartDate, dtStart, fRestrict: true);
			RelTime val2 = RemainingWorkTimeBetween(assnNode, remainderStartDate, dtEnd, fRestrict: true);
			if (val != val2)
			{
				double remainingOvtWorkRate = GetRemainingOvtWorkRate(assnNode);
				if (remainingOvtWorkRate != 0.0)
				{
					double periodRemainingWork = GetPeriodRemainingWork(assnNode, dtStart, dtEnd);
					if (periodRemainingWork != 0.0)
					{
						num = CommonFunc.ComputeWork(val2 - val, remainingOvtWorkRate);
					}
				}
			}
			else
			{
				if (flag && !HasStarted(assnNode) && dtEnd < dtStart2)
				{
					num = 0.0;
				}
				else if (!flag && dtStart > dtFinish)
				{
					num = 0.0;
				}
				if (remainderStartDate == dtFinish && !CommonFunc.IsZeroWork(assnNode.wrkRemainingOvt))
				{
					num += assnNode.wrkRemainingOvt;
				}
			}
		}
		return num;
	}

	public double GetPeriodRegularActualWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (dtStart >= dtEnd || !CanRollupAssn(assnNode))
		{
			return num;
		}
		DateTime dtStart2 = assnNode.dtStart;
		DateTime dtStop = assnNode.dtStop;
		if (!HasStarted(assnNode) || dtStart2 > dtEnd || dtStart > dtStop)
		{
			return num;
		}
		DateTime dtActualStart = assnNode.dtActualStart;
		RelTime val = ActualWorkTimeBetween(assnNode, dtActualStart, dtStart, fRestrict: true);
		RelTime val2 = ActualWorkTimeBetween(assnNode, dtActualStart, dtEnd, fRestrict: true);
		if (val != val2)
		{
			CturWork actualWorkContour = assnNode.actualWorkContour;
			if (actualWorkContour == null)
			{
				throw new ArgumentException("no actual work contour");
			}
			num += actualWorkContour.GetValueBetween(val, val2, WinConst.s_zero_duration);
		}
		return num;
	}

	public double GetPeriodActualWork(AssnNode assnNode, DateTime dtStart, DateTime dtFinish)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (!assnNode.HasStarted() || dtStart >= dtFinish || dtStart > assnNode.dtFinish || dtFinish < assnNode.dtActualStart || !CanRollupAssn(assnNode) || assnNode.fCost)
		{
			return num;
		}
		if (assnNode.actualWorkContour == null && assnNode.wrkActual != 0.0)
		{
			throw new ArgumentException("no actual work contour");
		}
		if (assnNode.wrkActual == 0.0)
		{
			return num;
		}
		RelTime val = default(RelTime);
		RelTime val2 = default(RelTime);
		if (IsSRA(assnNode))
		{
			((RelTime)(ref val))._002Ector(dtStart - SRAHelperClass.BaseSraDate);
			((RelTime)(ref val2))._002Ector(dtFinish - SRAHelperClass.BaseSraDate);
		}
		else
		{
			val = ActualWorkTimeBetween(assnNode, assnNode.dtActualStart, dtStart, fRestrict: true);
			val2 = ActualWorkTimeBetween(assnNode, assnNode.dtActualStart, dtFinish, fRestrict: true);
		}
		if (val < val2)
		{
			num = assnNode.actualWorkContour.GetValueBetween(val, val2, WinConst.s_zero_duration);
		}
		return num + GetPeriodActualOvtWork(assnNode, dtStart, dtFinish);
	}

	public double GetPeriodRegularRemainingWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (dtStart >= dtEnd || !CanRollupAssn(assnNode))
		{
			return num;
		}
		bool flag = base.doc.IsScheduleFromStart();
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dtStart2 = assnNode.dtStart;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		DateTime dtFinish = assnNode.dtFinish;
		if (HasFinished(assnNode) || (HasStarted(assnNode) && remainderStartDate > dtEnd))
		{
			return num;
		}
		if (flag)
		{
			if (start > dtEnd)
			{
				return num;
			}
			if (dtStart > dtFinish)
			{
				return num;
			}
		}
		else
		{
			if (dtStart2 > dtEnd)
			{
				return num;
			}
			if (dtStart > finish)
			{
				return num;
			}
		}
		RelTime val = ((remainderStartDate < dtStart) ? RemainingWorkTimeBetween(assnNode, remainderStartDate, dtStart, fRestrict: true) : RelTime.Zero);
		RelTime val2 = RemainingWorkTimeBetween(assnNode, remainderStartDate, dtEnd, fRestrict: true);
		if (val != val2)
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			if (remainingWorkContour != null)
			{
				num += remainingWorkContour.GetValueBetween(val, val2, WinConst.s_zero_duration);
			}
			else
			{
				RelTime remainingDuration = GetRemainingDuration(assnNode);
				if (remainingDuration > RelTime.op_Implicit(0))
				{
					double num2 = PeekRegularRemainingWork(assnNode);
					RelTime val3 = RemainingWorkTimeBetween(assnNode, dtStart, dtEnd, fRestrict: true);
					num += num2 * (double)RelTime.op_Implicit(val3) / (double)RelTime.op_Implicit(remainingDuration);
				}
			}
		}
		else if (flag && !HasStarted(assnNode) && dtEnd < dtStart2)
		{
			num = 0.0;
		}
		else if (!flag && dtStart > dtFinish)
		{
			num = 0.0;
		}
		return num;
	}

	public double GetPeriodRemainingWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (dtStart >= dtEnd || assnNode.fCost)
		{
			return num;
		}
		bool flag = base.doc.IsScheduleFromStart();
		DateTime dateTime = dtStart;
		DateTime dateTime2 = dtEnd;
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		if (taskNode != null)
		{
			if (!TaskCntr.CanRollupAssn(taskNode))
			{
				return num;
			}
			dateTime = TaskCntr.GetStart(taskNode);
			dateTime2 = TaskCntr.GetFinish(taskNode);
		}
		DateTime dtStart2 = assnNode.dtStart;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		DateTime dtFinish = assnNode.dtFinish;
		if (taskNode != null && TaskCntr.IsSummary(taskNode) && assnNode.dtFinish > assnNode.dtActualFinish && !CommonFunc.IsBadDate(assnNode.dtActualFinish))
		{
			double num2 = 0.0;
			assnNode.dtActualFinish = WinConst.s_bad_date;
			if (assnNode.remainingWorkContour != null)
			{
				num2 = RelTime.op_Implicit(assnNode.remainingWorkContour.TotalDuration);
			}
			if (num2 == 0.0 && assnNode.wrkRemaining > assnNode.wrkRemainingOvt)
			{
				CreateRemainingWorkContour(assnNode, fForLoad: false);
			}
		}
		if (HasFinished(assnNode) || (HasStarted(assnNode) && remainderStartDate > dtEnd))
		{
			return num;
		}
		if (flag)
		{
			if (dateTime > dtEnd)
			{
				return num;
			}
			if (dtStart > dtFinish)
			{
				return num;
			}
		}
		else
		{
			if (dtStart2 > dtEnd)
			{
				return num;
			}
			if (dtStart > dateTime2)
			{
				return num;
			}
		}
		RelTime val = default(RelTime);
		RelTime val2 = default(RelTime);
		if (IsSRA(assnNode))
		{
			((RelTime)(ref val))._002Ector(dtStart - SRAHelperClass.BaseSraDate);
			((RelTime)(ref val2))._002Ector(dtEnd - SRAHelperClass.BaseSraDate);
		}
		else
		{
			val = ((remainderStartDate < dtStart) ? RemainingWorkTimeBetween(assnNode, remainderStartDate, dtStart, fRestrict: true) : RelTime.Zero);
			val2 = RemainingWorkTimeBetween(assnNode, remainderStartDate, dtEnd, fRestrict: true);
		}
		if (val != val2)
		{
			CturWork remainingWorkContour = assnNode.remainingWorkContour;
			if (remainingWorkContour != null && remainingWorkContour.TotalValue != 0.0)
			{
				num += remainingWorkContour.GetValueBetween(val, val2, WinConst.s_zero_duration);
			}
			else
			{
				RelTime remainingDuration = GetRemainingDuration(assnNode);
				if (remainingDuration > RelTime.op_Implicit(0))
				{
					double num3 = PeekRegularRemainingWork(assnNode);
					RelTime val3 = RemainingWorkTimeBetween(assnNode, dtStart, dtEnd, fRestrict: true);
					num += num3 * (double)RelTime.op_Implicit(val3) / (double)RelTime.op_Implicit(remainingDuration);
				}
			}
			double remainingOvtWorkRate = GetRemainingOvtWorkRate(assnNode);
			if (remainingOvtWorkRate != 0.0 && num != 0.0)
			{
				double num4 = CommonFunc.ComputeWork(val2 - val, remainingOvtWorkRate);
				num += num4;
			}
		}
		else
		{
			if (flag && !HasStarted(assnNode) && dtEnd < dtStart2)
			{
				num = 0.0;
			}
			else if (!flag && dtStart > dtFinish)
			{
				num = 0.0;
			}
			if (remainderStartDate == dtFinish && dtEnd >= dtStart2 && !CommonFunc.IsZeroWork(assnNode.wrkRemainingOvt))
			{
				num += assnNode.wrkRemainingOvt;
			}
		}
		return num;
	}

	public double GetPeriodActualOvtWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (dtStart >= dtEnd || !assnNode.HasStarted() || assnNode.dtStart >= dtEnd || dtStart >= assnNode.dtFinish || assnNode.actualOvtWorkContour == null || !CanRollupAssn(assnNode) || assnNode.fCost)
		{
			return 0.0;
		}
		RelTime val = ActualWorkTimeBetween(assnNode, assnNode.dtActualStart, dtStart, fRestrict: true);
		RelTime val2 = ActualWorkTimeBetween(assnNode, assnNode.dtActualStart, dtEnd, fRestrict: true);
		if (val >= val2)
		{
			return 0.0;
		}
		CturWork actualOvtWorkContour = assnNode.actualOvtWorkContour;
		if (actualOvtWorkContour == null)
		{
			return 0.0;
		}
		return assnNode.actualOvtWorkContour.GetValueBetween(val, val2, WinConst.s_zero_duration);
	}

	private double GetPeriodCostProrated(AssnNode assnNode, DateTime dtStart, DateTime dtEnd, bool fActualContour, bool fRegularCost, CturRate rateTbl, short accrual)
	{
		double num = 0.0;
		double num2 = 0.0;
		if (!(dtStart > dtEnd))
		{
			if (fActualContour)
			{
				if (HasStarted(assnNode) && !(dtStart > assnNode.dtStop) && !(dtEnd < assnNode.dtActualStart))
				{
					goto IL_0081;
				}
			}
			else if (!HasFinished(assnNode) && !(dtStart > assnNode.dtFinish) && !(dtEnd < GetRemainderStartDate(assnNode)))
			{
				goto IL_0081;
			}
		}
		goto IL_02f0;
		IL_0081:
		double num3 = 0.0;
		if (rateTbl == null || rateTbl.GetSegmentCount() == 0)
		{
			if (assnNode.rateTable == 0)
			{
				RateSeg assnSimpleRate = GetAssnSimpleRate(assnNode);
				num2 = assnSimpleRate.costPerUse;
				num3 = ((!fActualContour) ? (fRegularCost ? GetPeriodRegularRemainingWork(assnNode, dtStart, dtEnd) : GetPeriodRemainingOvtWork(assnNode, dtStart, dtEnd)) : (fRegularCost ? GetPeriodRegularActualWork(assnNode, dtStart, dtEnd) : GetPeriodActualOvtWork(assnNode, dtStart, dtEnd)));
				num += CommonFunc.WorkToCost(num3, fRegularCost ? assnSimpleRate.rateStd : assnSimpleRate.rateOvt, assnNode.fWork);
			}
		}
		else
		{
			int num4 = rateTbl.FindOrdinalByDate(dtStart);
			RateSeg segmentByOrdinal = rateTbl.GetSegmentByOrdinal(num4);
			num3 = ((!fActualContour) ? (fRegularCost ? assnNode.wrkRemaining : assnNode.wrkRemainingOvt) : (fRegularCost ? assnNode.wrkActual : assnNode.wrkActualOvt));
			if (num3 == 0.0)
			{
				goto IL_02f0;
			}
			int num5 = rateTbl.GetSegmentCount() - 1;
			while (true)
			{
				DateTime dateTime = CturRate.GetEndDate(segmentByOrdinal);
				if (dateTime > dtEnd)
				{
					dateTime = dtEnd;
				}
				num3 = ((!fActualContour) ? (fRegularCost ? GetPeriodRegularRemainingWork(assnNode, dtStart, dateTime) : GetPeriodRemainingOvtWork(assnNode, dtStart, dateTime)) : (fRegularCost ? GetPeriodRegularActualWork(assnNode, dtStart, dateTime) : GetPeriodActualOvtWork(assnNode, dtStart, dateTime)));
				num += CommonFunc.WorkToCost(num3, fRegularCost ? segmentByOrdinal.rateStd : segmentByOrdinal.rateOvt, assnNode.fWork);
				if (dtEnd <= dateTime || num4 == num5)
				{
					break;
				}
				num4++;
				segmentByOrdinal = rateTbl.GetSegmentByOrdinal(num4);
				dtStart = dateTime;
				dateTime = CturRate.GetEndDate(segmentByOrdinal);
			}
		}
		if (fRegularCost)
		{
			bool flag = true;
			switch (accrual)
			{
			case 1:
			case 3:
				if (dtStart > assnNode.dtStart || (fActualContour && !HasStarted(assnNode)) || (!fActualContour && HasStarted(assnNode)))
				{
					flag = false;
				}
				break;
			case 2:
				if (dtEnd < assnNode.dtFinish || (fActualContour && !HasFinished(assnNode)) || (!fActualContour && HasFinished(assnNode)))
				{
					flag = false;
				}
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				if (rateTbl != null && rateTbl.GetSegmentCount() > 0)
				{
					int indx = rateTbl.FindOrdinalByDate(assnNode.dtStart);
					RateSeg segmentByOrdinal2 = rateTbl.GetSegmentByOrdinal(indx);
					num2 = segmentByOrdinal2.costPerUse;
				}
				if (num2 != 0.0)
				{
					num += (IsMaterialResource(assnNode) ? num2 : (num2 * assnNode.units / 10000.0));
				}
			}
		}
		goto IL_02f0;
		IL_02f0:
		return num;
	}

	public double GetPeriodActualCost(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		CturCost actualCostContour = assnNode.actualCostContour;
		if (!(dtStart >= dtEnd))
		{
			if (base.doc.IsEditableActualCosts() && !IsCostResource(assnNode) && actualCostContour != null)
			{
				if (!(((Int64Contour)actualCostContour).startDate >= dtEnd) && !(dtStart >= ((Int64Contour)actualCostContour).finishDate))
				{
					return GetCostBetween(actualCostContour, GetCalendarFunctionality(assnNode), dtStart, dtEnd);
				}
			}
			else if (assnNode.HasStarted() && !(dtStart > assnNode.dtFinish) && !(dtEnd < assnNode.dtActualStart) && !(dtStart > assnNode.dtStop))
			{
				RscCntr rscCntr = base.doc.GetRscCntr();
				RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
				if (rscNode != null)
				{
					switch (rscNode.accrual)
					{
					case 1:
						if (!(dtStart > assnNode.dtActualStart))
						{
							num += assnNode.costActual;
						}
						break;
					case 2:
						if (HasFinished(assnNode) && !(dtStart >= assnNode.dtActualFinish) && !(dtEnd < assnNode.dtActualFinish))
						{
							num += assnNode.costActual;
						}
						break;
					default:
					{
						bool flag = ActualWorkTimeBetween(assnNode, assnNode.dtStart, assnNode.dtFinish, fRestrict: false) == RelTime.Zero;
						if (!(dtStart > dtEnd) && !(dtEnd <= assnNode.dtActualStart))
						{
							if (IsCostResource(assnNode) && flag && dtStart <= assnNode.dtStart && assnNode.dtStart < dtEnd)
							{
								return assnNode.costActual;
							}
							if (dtStart < assnNode.dtActualStart)
							{
								dtStart = assnNode.dtActualStart;
							}
							if (dtEnd > assnNode.dtStop)
							{
								dtEnd = assnNode.dtStop;
							}
							CturRate rateTableForAssn = rscCntr.GetRateTableForAssn(rscNode, assnNode);
							num += GetPeriodCostProrated(assnNode, dtStart, dtEnd, fActualContour: true, fRegularCost: true, rateTableForAssn, rscNode.accrual);
							num += GetPeriodCostProrated(assnNode, dtStart, dtEnd, fActualContour: true, fRegularCost: false, rateTableForAssn, rscNode.accrual);
						}
						break;
					}
					}
				}
			}
		}
		return num;
	}

	public double GetPeriodActualOvtCost(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		double num = 0.0;
		if (assnNode.HasStarted() && !(dtStart >= dtEnd) && !(dtStart > assnNode.dtFinish) && !(dtEnd < assnNode.dtActualStart) && !(dtStart > assnNode.dtStop))
		{
			RscCntr rscCntr = base.doc.GetRscCntr();
			RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
			if (rscNode != null)
			{
				switch (rscNode.accrual)
				{
				case 1:
					if (!(dtStart > assnNode.dtActualStart))
					{
						num += assnNode.costActualOvt;
					}
					break;
				case 2:
					if (HasFinished(assnNode) && !(dtStart >= assnNode.dtActualFinish) && !(dtEnd < assnNode.dtActualFinish))
					{
						num += assnNode.costActualOvt;
					}
					break;
				default:
					if (!(dtStart > dtEnd) || !(dtEnd <= assnNode.dtActualStart))
					{
						if (dtStart < assnNode.dtActualStart)
						{
							dtStart = assnNode.dtActualStart;
						}
						if (dtEnd > assnNode.dtStop)
						{
							dtEnd = assnNode.dtStop;
						}
						CturRate rateTableForAssn = rscCntr.GetRateTableForAssn(rscNode, assnNode);
						num += GetPeriodCostProrated(assnNode, dtStart, dtEnd, fActualContour: true, fRegularCost: false, rateTableForAssn, rscNode.accrual);
					}
					break;
				}
			}
		}
		return num;
	}

	public double GetPeriodCost(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		return GetPeriodRemainingCost(assnNode, dtStart, dtEnd) + GetPeriodActualCost(assnNode, dtStart, dtEnd);
	}

	public double GetPeriodRemainingCost(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (dtStart >= dtEnd)
		{
			return num;
		}
		bool flag = base.doc.IsScheduleFromStart();
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dtStart2 = assnNode.dtStart;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		DateTime dtFinish = assnNode.dtFinish;
		if (!IsCostResource(assnNode) && (HasFinished(assnNode) || (HasStarted(assnNode) && remainderStartDate > dtEnd)))
		{
			return num;
		}
		if (flag)
		{
			if (start > dtEnd)
			{
				return num;
			}
			if (dtStart > dtFinish)
			{
				return num;
			}
		}
		else
		{
			if (dtStart2 > dtEnd)
			{
				return num;
			}
			if (dtStart > finish)
			{
				return num;
			}
		}
		RscCntr rscCntr = base.doc.GetRscCntr();
		RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
		if (rscNode != null)
		{
			switch (rscNode.accrual)
			{
			case 1:
				if (!HasStarted(assnNode) && !(dtStart > assnNode.dtStart))
				{
					num = assnNode.costRemaining;
				}
				break;
			case 2:
				if ((!(dtStart >= assnNode.dtFinish) || !(assnNode.dtFinish > assnNode.dtStart)) && !(dtEnd < assnNode.dtFinish))
				{
					num = assnNode.costRemaining;
				}
				break;
			default:
			{
				bool flag2 = ActualWorkTimeBetween(assnNode, assnNode.dtStart, assnNode.dtFinish, fRestrict: false) == RelTime.Zero;
				if (!(dtStart > dtEnd) && !(dtEnd <= assnNode.dtActualStart))
				{
					if (IsCostResource(assnNode) && flag2 && dtStart <= assnNode.dtStart && assnNode.dtStart < dtEnd)
					{
						return assnNode.costRemaining;
					}
					CturRate rateTableForAssn = rscCntr.GetRateTableForAssn(rscNode, assnNode);
					num += GetPeriodCostProrated(assnNode, dtStart, dtEnd, fActualContour: false, fRegularCost: true, rateTableForAssn, rscNode.accrual);
					num += GetPeriodCostProrated(assnNode, dtStart, dtEnd, fActualContour: false, fRegularCost: false, rateTableForAssn, rscNode.accrual);
				}
				break;
			}
			}
		}
		return num;
	}

	public double GetPeriodRemainingOvtCost(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		double num = 0.0;
		if (dtStart >= dtEnd || !CanRollupAssn(assnNode))
		{
			return num;
		}
		bool flag = base.doc.IsScheduleFromStart();
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		DateTime dtStart2 = assnNode.dtStart;
		DateTime remainderStartDate = GetRemainderStartDate(assnNode);
		DateTime dtFinish = assnNode.dtFinish;
		if (HasFinished(assnNode) || (HasStarted(assnNode) && remainderStartDate > dtEnd))
		{
			return num;
		}
		if (flag)
		{
			if (start > dtEnd)
			{
				return num;
			}
			if (dtStart > dtFinish)
			{
				return num;
			}
		}
		else
		{
			if (dtStart2 > dtEnd)
			{
				return num;
			}
			if (dtStart > finish)
			{
				return num;
			}
		}
		RscCntr rscCntr = base.doc.GetRscCntr();
		RscNode rscNode = rscCntr.GetRscNode(assnNode.rscGuid);
		if (rscNode != null)
		{
			switch (rscNode.accrual)
			{
			case 1:
				if (!HasStarted(assnNode) && !(dtStart > assnNode.dtStart))
				{
					num = assnNode.costRemainingOvt;
				}
				break;
			case 2:
				if ((!(dtStart >= assnNode.dtFinish) || !(assnNode.dtFinish > assnNode.dtStart)) && !(dtEnd < assnNode.dtFinish))
				{
					num = assnNode.costRemainingOvt;
				}
				break;
			default:
			{
				CturRate rateTableForAssn = rscCntr.GetRateTableForAssn(rscNode, assnNode);
				num += GetPeriodCostProrated(assnNode, dtStart, dtEnd, fActualContour: false, fRegularCost: false, rateTableForAssn, rscNode.accrual);
				break;
			}
			}
		}
		return num;
	}

	public double GetPeriodOvtCost(AssnNode assnNode, DateTime dtStart, DateTime dtEnd)
	{
		return GetPeriodRemainingOvtCost(assnNode, dtStart, dtEnd) + GetPeriodActualOvtCost(assnNode, dtStart, dtEnd);
	}

	private double GetCostBetween(CturCost hCostContour, CalendarFunctionality assnCal, DateTime dtStart, DateTime dtEnd)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (CommonFunc.IsBadDate(dtStart) || CommonFunc.IsBadDate(dtEnd) || dtStart > dtEnd)
		{
			return 0.0;
		}
		RelTime val = ((dtStart > ((Int64Contour)hCostContour).startDate) ? new RelTime(dtStart - ((Int64Contour)hCostContour).startDate) : new RelTime(0));
		RelTime segEnd = default(RelTime);
		((RelTime)(ref segEnd))._002Ector(dtEnd - ((Int64Contour)hCostContour).startDate);
		int num = hCostContour.FindSegment(val);
		if (num == ((Int64Contour)hCostContour).SegmentCount)
		{
			num--;
		}
		Int64ContourSegment val2 = ((Int64Contour)hCostContour).Segment(num);
		double num2 = ((val == RelTime.Zero) ? 0.0 : ((num <= 0 || !(val == val2.SegStart)) ? GetSegmentPartialCost(hCostContour, num, assnCal, val) : ((Int64Contour)hCostContour).Segment(num - 1).CumulativeValue));
		int num3 = hCostContour.FindSegment(segEnd);
		if (num3 == ((Int64Contour)hCostContour).SegmentCount)
		{
			num3--;
		}
		Int64ContourSegment val3 = ((Int64Contour)hCostContour).Segment(num3);
		if (segEnd > val3.SegEnd)
		{
			segEnd = val3.SegEnd;
		}
		double segmentPartialCost = GetSegmentPartialCost(hCostContour, num3, assnCal, segEnd);
		return segmentPartialCost - num2;
	}

	private double GetSegmentPartialCost(CturCost hCostContour, int segmentIndex, CalendarFunctionality assnCal, RelTime durStart)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		Int64ContourSegment val = ((Int64Contour)hCostContour).Segment(segmentIndex);
		double num = val.CumulativeValue;
		if (val.Value == 0)
		{
			return num;
		}
		double num2 = 0.0;
		if (segmentIndex != 0)
		{
			num2 = ((Int64Contour)hCostContour).Segment(segmentIndex - 1).CumulativeValue;
			num -= num2;
		}
		DateTime startDate = ((Int64Contour)hCostContour).startDate;
		RelTime segStart = val.SegStart;
		DateTime dateTime = startDate + ((RelTime)(ref segStart)).ToTimeSpan();
		RelTime val2 = assnCal.WorkTimeBetween(dateTime, ((Int64Contour)hCostContour).startDate + ((RelTime)(ref durStart)).ToTimeSpan());
		DateTime startDate2 = ((Int64Contour)hCostContour).startDate;
		RelTime segEnd = val.SegEnd;
		RelTime val3 = assnCal.WorkTimeBetween(dateTime, startDate2 + ((RelTime)(ref segEnd)).ToTimeSpan());
		if (val3 == RelTime.Zero)
		{
			val2 = durStart - val.SegStart;
			val3 = val.Duration;
			if (val3 == RelTime.Zero)
			{
				return val.CumulativeValue;
			}
		}
		num = num * (double)RelTime.op_Implicit(val2) / (double)RelTime.op_Implicit(val3);
		return num + num2;
	}

	public double GetPeriodBaselineWork(AssnNode assnNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(assnNode);
		Baseline baseline = assnNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.workContour == null || dtStart >= ((Int64Contour)baseline.workContour).finishDate || dtFinish <= ((Int64Contour)baseline.workContour).startDate || assnNode.fCost)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.workContour, dtStart, dtFinish, fRound: false);
	}

	public CturWork GetEffectiveBudgetWorkContour(AssnNode assnNode)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(926316152u, ULSCat.msoulscat_PS_ProjectOperations, assnNode != null);
		if (assnNode.hWorkBudget != null)
		{
			return assnNode.hWorkBudget;
		}
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		CturWork cturWork = new CturWork();
		((Int64Contour)cturWork).startDate = start;
		ULS.ShipAssertTag(926316153u, ULSCat.msoulscat_PS_ProjectOperations, start <= finish);
		if (finish == start)
		{
			finish.AddTicks(1L);
		}
		((Int64Contour)cturWork).finishDate = finish;
		cturWork.AddSegment(new RelTime(finish - start), assnNode.budgetWork);
		return cturWork;
	}

	public CturCost GetEffectiveBudgetCostContour(AssnNode assnNode)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(926316154u, ULSCat.msoulscat_PS_ProjectOperations, assnNode != null);
		if (assnNode.hCostBudget != null)
		{
			return assnNode.hCostBudget;
		}
		TaskNode taskNode = base.doc.GetTaskCntr().FindTaskNode(assnNode.taskGuid);
		DateTime start = TaskCntr.GetStart(taskNode);
		DateTime finish = TaskCntr.GetFinish(taskNode);
		CturCost cturCost = new CturCost();
		((Int64Contour)cturCost).startDate = start;
		((Int64Contour)cturCost).finishDate = start;
		ULS.ShipAssertTag(926316336u, ULSCat.msoulscat_PS_ProjectOperations, start <= finish);
		if (finish == start)
		{
			finish.AddTicks(1L);
		}
		cturCost.AddSegment(new RelTime(finish - start), assnNode.budgetCost);
		((Int64Contour)cturCost).finishDate = finish;
		return cturCost;
	}

	public double GetPeriodBudgetCost(AssnNode assnNode, DateTime dtStart, DateTime dtFinish)
	{
		CturCost effectiveBudgetCostContour = GetEffectiveBudgetCostContour(assnNode);
		if (dtStart >= ((Int64Contour)effectiveBudgetCostContour).finishDate || dtFinish <= ((Int64Contour)effectiveBudgetCostContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, GetCalendarFunctionality(assnNode), effectiveBudgetCostContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBudgetWork(AssnNode assnNode, DateTime dtStart, DateTime dtFinish)
	{
		CturWork effectiveBudgetWorkContour = GetEffectiveBudgetWorkContour(assnNode);
		if (dtStart >= ((Int64Contour)effectiveBudgetWorkContour).finishDate || dtFinish <= ((Int64Contour)effectiveBudgetWorkContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, GetCalendarFunctionality(assnNode), effectiveBudgetWorkContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBaselineCost(AssnNode assnNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(assnNode);
		Baseline baseline = assnNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.costContour == null || dtStart >= ((Int64Contour)baseline.costContour).finishDate || dtFinish <= ((Int64Contour)baseline.costContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.costContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBaselineBudgetWork(AssnNode assnNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(assnNode);
		Baseline baseline = assnNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.budgetWorkContour == null || dtStart >= ((Int64Contour)baseline.budgetWorkContour).finishDate || dtFinish <= ((Int64Contour)baseline.budgetWorkContour).startDate || assnNode.fCost)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.budgetWorkContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBaselineBudgetCost(AssnNode assnNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(assnNode);
		Baseline baseline = assnNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.budgetCostContour == null || dtStart >= ((Int64Contour)baseline.budgetCostContour).finishDate || dtFinish <= ((Int64Contour)baseline.budgetCostContour).startDate || !assnNode.fCost)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.budgetCostContour, dtStart, dtFinish, fRound: false);
	}

	public object GetAssnName(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.name;
		}
		return result;
	}

	public object GetAssnSchedWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null && !IsCostResource(assnNode))
		{
			result = assnNode.wrkTotal;
		}
		return result;
	}

	public object GetAssnOvtWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.wrkActualOvt + assnNode.wrkRemainingOvt;
		}
		return result;
	}

	public object GetAssnPctWrkComplete(Guid guid)
	{
		object result = null;
		AssnNode assnNode = GetAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.pctWrkComplete;
		}
		return result;
	}

	public object GetAssnRemainingWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.wrkRemaining;
		}
		return result;
	}

	public object GetAssnRemainingOvtWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.wrkRemainingOvt;
		}
		return result;
	}

	public object GetAssnActualWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.wrkActual;
		}
		return result;
	}

	public object GetAssnActualOvtWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.wrkActualOvt;
		}
		return result;
	}

	public object GetAssnStartDate(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.dtStart;
		}
		return result;
	}

	public object GetAssnFinishDate(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.dtFinish;
		}
		return result;
	}

	public object GetAssnStopDate(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.dtStop;
		}
		return result;
	}

	public object GetAssnResumeDate(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.dtResume;
		}
		return result;
	}

	public object GetAssnActStartDate(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.dtActualStart;
		}
		return result;
	}

	public object GetAssnActFinishDate(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.dtActualFinish;
		}
		return result;
	}

	public object GetAssnDelay(Guid guid)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.durDelay;
		}
		return result;
	}

	public object GetAssnSchedCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			if (!IsValidCost(assnNode))
			{
				ComputeCosts(assnNode);
			}
			result = assnNode.costTotal;
		}
		return result;
	}

	public object GetAssnOvtCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			if (!IsValidCost(assnNode))
			{
				ComputeCosts(assnNode);
			}
			result = assnNode.costActualOvt + assnNode.costRemainingOvt;
		}
		return result;
	}

	public object GetAssnRemainingCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			if (!IsValidCost(assnNode))
			{
				ComputeCosts(assnNode);
			}
			result = assnNode.costRemaining;
		}
		return result;
	}

	public object GetAssnRemainingOvtCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			if (!IsValidCost(assnNode))
			{
				ComputeCosts(assnNode);
			}
			result = assnNode.costRemainingOvt;
		}
		return result;
	}

	public object GetAssnActualCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			if (!IsValidCost(assnNode))
			{
				ComputeCosts(assnNode);
			}
			result = assnNode.costActual;
		}
		return result;
	}

	public object GetAssnActualOvtCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			if (!IsValidCost(assnNode))
			{
				ComputeCosts(assnNode);
			}
			result = assnNode.costActualOvt;
		}
		return result;
	}

	public object GetTaskGuid(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.taskGuid;
		}
		return result;
	}

	public object GetProjGuid(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.projGuid;
		}
		return result;
	}

	public object GetPeriodAssnSchedWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null && !IsCostResource(assnNode))
		{
			result = GetPeriodWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnOvtWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodOvtWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnRemainingWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodRemainingWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnRemainingOvtWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodRemainingOvtWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnActualWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodActualWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnActualOvtWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodActualOvtWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnStartDate(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnFinishDate(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnStopDate(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnResumeDate(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnActStartDate(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnActFinishDate(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnDelay(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		return null;
	}

	public object GetPeriodAssnSchedCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnOvtCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodOvtCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnRemainingCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodRemainingCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnRemainingOvtCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodRemainingOvtCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnActualCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodActualCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnActualOvtCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodActualOvtCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnBudgetWork(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodBudgetWork(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public object GetPeriodAssnBudgetCost(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = GetPeriodBudgetCost(assnNode, dtStart, dtEnd);
		}
		return result;
	}

	public int GetNextLoadedAssn(Guid rscGuid, int assnIndex)
	{
		assnIndex = ((assnIndex != -1) ? (assnIndex + 1) : 0);
		for (int i = assnIndex; i < NumHelems(); i++)
		{
			if (GetGuid(i) != Guid.Empty && GetNode(i).rscGuid == rscGuid)
			{
				return i;
			}
		}
		ULS.SendTraceTag(946105713u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Bad assnIndex {0} passed for {1}", assnIndex, rscGuid);
		return -1;
	}

	public AssnNode GetUnAssignedNodeForTask(TaskNode taskNode)
	{
		AssnNode[] taskAssignments = GetTaskAssignments(taskNode);
		AssnNode result = null;
		if (taskAssignments != null && taskAssignments.Length == 1)
		{
			result = taskAssignments[0];
		}
		return result;
	}

	public AssnNode[] GetTaskAssignments(TaskNode taskNode)
	{
		if (taskNode.taskAssns != null)
		{
			return taskNode.taskAssns.ToArray();
		}
		if (base.doc.dataAccess == null)
		{
			ULS.SendTraceTag(946105714u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "doc.dataAccess is null");
			ArrayList arrayList = new ArrayList();
			int num = NumHelems();
			for (int i = 0; i < num; i++)
			{
				AssnNode node = GetNode(i);
				if (node.taskGuid == taskNode.guid)
				{
					arrayList.Add(node);
				}
			}
			return (AssnNode[])arrayList.ToArray(typeof(AssnNode));
		}
		Guid[] allAssnForTask = base.doc.dataAccess.GetAllAssnForTask(base.doc.docGuid, taskNode.guid);
		if (allAssnForTask == null)
		{
			return new AssnNode[0];
		}
		int num2 = allAssnForTask.Length;
		if (num2 <= 0)
		{
			return new AssnNode[0];
		}
		List<AssnNode> list = new List<AssnNode>(num2);
		for (int j = 0; j < num2; j++)
		{
			AssnNode assnNode = FindAssnNode(allAssnForTask[j]);
			if (assnNode.taskGuid == taskNode.guid)
			{
				list.Add(assnNode);
			}
		}
		return list.ToArray();
	}

	public AssnNode[] GetRscAssignments(RscNode rscNode)
	{
		if (base.doc.dataAccess == null)
		{
			ULS.SendTraceTag(946105715u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "doc.dataAccess is null");
			return new AssnNode[0];
		}
		Guid[] allAssnForRsc = base.doc.dataAccess.GetAllAssnForRsc(base.doc.docGuid, rscNode.guid);
		if (allAssnForRsc == null)
		{
			return new AssnNode[0];
		}
		int num = allAssnForRsc.Length;
		if (num <= 0)
		{
			return new AssnNode[0];
		}
		List<AssnNode> list = new List<AssnNode>();
		for (int i = 0; i < num; i++)
		{
			AssnNode assnNode = FindAssnNode(allAssnForRsc[i]);
			if (assnNode != null)
			{
				list.Add(assnNode);
			}
		}
		return list.ToArray();
	}

	public double[] GetTimePhasedValuesByDay(uint assnPropID, AssnNode assnNode, DateTime timeStart, int numDays)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		if (numDays <= 0 || assnNode == null)
		{
			throw new ArgumentException();
		}
		Int64ContourEx int64ContourEx = null;
		DateTime dateTime = new DateTime(timeStart.Year, timeStart.Month, timeStart.Day);
		RelTime val = GetOffsetFromContourStartToAssnStart(assnNode);
		DateTime dateTime2 = DateTime.MinValue;
		switch (assnPropID)
		{
		case 25u:
			EnsureRemainingWorkContour(assnNode, fForLoad: false);
			int64ContourEx = assnNode.remainingWorkContour;
			dateTime2 = GetRemainderStartDate(assnNode);
			if (dateTime > dateTime2)
			{
				val += RemainingWorkTimeBetween(assnNode, dateTime2, dateTime, fRestrict: true);
			}
			break;
		case 26u:
			EnsureActualWorkContour(assnNode);
			int64ContourEx = assnNode.actualWorkContour;
			dateTime2 = GetActualContourStartDate(assnNode);
			if (dateTime > dateTime2)
			{
				val += ActualWorkTimeBetween(assnNode, dateTime2, dateTime, fRestrict: true);
			}
			break;
		case 11u:
			EnsureActualOvtWorkContour(assnNode);
			int64ContourEx = assnNode.actualOvtWorkContour;
			dateTime2 = GetActualContourStartDate(assnNode);
			if (dateTime > dateTime2)
			{
				val += ActualWorkTimeBetween(assnNode, dateTime2, dateTime, fRestrict: true);
			}
			break;
		}
		if (int64ContourEx == null)
		{
			throw new ArgumentException();
		}
		double[] array = new double[numDays];
		for (long num = 0L; num < numDays; num++)
		{
			DateTime dateTime3 = dateTime.AddDays(1.0);
			if (dateTime3 <= dateTime2)
			{
				array[num] = 0.0;
			}
			else
			{
				RelTime val2 = val;
				switch (assnPropID)
				{
				case 25u:
					val2 += RemainingWorkTimeBetween(assnNode, dateTime, dateTime3, fRestrict: true);
					break;
				case 11u:
				case 26u:
					val2 += ActualWorkTimeBetween(assnNode, dateTime, dateTime3, fRestrict: true);
					break;
				}
				if (val2 < val)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (val2 == val)
				{
					array[num] = 0.0;
				}
				else
				{
					array[num] = int64ContourEx.GetValueBetween(val, val2, RelTime.op_Implicit(0));
					val = val2;
				}
			}
			dateTime = dateTime3;
		}
		return array;
	}

	protected virtual RelTime GetOffsetFromContourStartToAssnStart(AssnNode assnNode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return RelTime.Zero;
	}

	public static void EnsureActualOvtWorkContour(AssnNode assnNode)
	{
		if (assnNode.actualOvtWorkContour == null)
		{
			CreateActOvtContourFromActOvtWork(assnNode);
		}
	}

	public static void EnsureActualWorkContour(AssnNode assnNode)
	{
		if (assnNode.actualWorkContour == null)
		{
			CreateActContourFromActWork(assnNode);
		}
	}

	public void EnsureRemainingWorkContour(AssnNode assnNode, bool fForLoad)
	{
		if (assnNode.remainingWorkContour == null || (assnNode.remainingWorkContour != null && assnNode.remainingWorkContour.TotalValue == 0.0 && assnNode.wrkRemaining != assnNode.wrkRemainingOvt))
		{
			CreateRemainingWorkContour(assnNode, fForLoad);
		}
	}

	public static CturWork GetActualPlusActualOvtWorkContour(AssnNode assnNode)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CturWork cturWork = new CturWork();
		if (HasStarted(assnNode))
		{
			EnsureActualWorkContour(assnNode);
			cturWork.CopyFrom(assnNode.actualWorkContour);
			if (assnNode.actualOvtWorkContour != null)
			{
				cturWork.SuperposeContour(RelTime.op_Implicit(0), assnNode.actualOvtWorkContour, RelTime.op_Implicit(0), assnNode.actualOvtWorkContour.TotalDuration, fZeroOK: false);
			}
		}
		return cturWork;
	}

	public object GetBudgetWork(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.budgetWork;
		}
		return result;
	}

	public object GetBudgetCost(Guid guid)
	{
		object result = null;
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnNode.budgetCost;
		}
		return result;
	}

	public int UserSetBudgetWork(Guid guid, double work)
	{
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null || !base.doc.GetRscCntr().IsBudgetWorkOrMaterialResource(assnNode.rscGuid))
		{
			return 134217755;
		}
		int result = SetBudgetWork(assnNode, work);
		assnNode.hWorkBudget = null;
		return result;
	}

	public int UserSetBudgetCost(Guid guid, double cost)
	{
		AssnNode assnNode = FindAssnNode(guid);
		if (assnNode == null || !base.doc.GetRscCntr().IsBudgetCostResource(assnNode.rscGuid))
		{
			return 134217755;
		}
		int result = SetBudgetCost(assnNode, cost);
		assnNode.hCostBudget = null;
		return result;
	}

	public int SetBudgetWork(AssnNode assnNode, double work)
	{
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		RscCntr rscCntr = base.doc.GetRscCntr();
		if (assnNode == null || taskCntr == null || rscCntr == null)
		{
			return 134217734;
		}
		if (assnNode.budgetWork == work)
		{
			return 0;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
		if (taskNode == null || rscNode == null)
		{
			return 134217734;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.budgetWork = work;
		taskCntr.RollupBudgetWorkFromAssignments(taskNode);
		rscCntr.RollupBudgetWorkFromAssignments(rscNode);
		return 0;
	}

	public int SetBudgetCost(AssnNode assnNode, double cost)
	{
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		RscCntr rscCntr = base.doc.GetRscCntr();
		if (assnNode == null || taskCntr == null || rscCntr == null)
		{
			return 134217734;
		}
		if (assnNode.budgetCost == cost)
		{
			return 0;
		}
		TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
		RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
		if (taskNode == null || rscNode == null)
		{
			return 134217734;
		}
		SetNodeDirty(assnNode, fDirty: true);
		assnNode.budgetCost = cost;
		taskCntr.RollupBudgetCostFromAssignments(taskNode);
		rscCntr.RollupBudgetCostFromAssignments(rscNode);
		return 0;
	}

	public CalendarFunctionality GetFreeFormCalendar(AssnNode assn)
	{
		return GetFreeFormCalendar(assn, WinConst.s_bad_date, WinConst.s_bad_date);
	}

	public CalendarFunctionality GetFreeFormCalendar(AssnNode assn, DateTime dtStart, DateTime dtFinish, bool fForceNatural = false, bool fForceFreeform = false, bool forcePivotDates = true)
	{
		CalendarFunctionality val = GetCalendarFunctionality(assn, fIgnoreFreeform: true);
		if (IsFreeform(assn) || fForceFreeform)
		{
			if (dtStart == WinConst.s_bad_date && forcePivotDates)
			{
				dtStart = assn.dtStart;
			}
			if (dtFinish == WinConst.s_bad_date && forcePivotDates)
			{
				dtFinish = assn.dtFinish;
			}
			val = TimeMap.GetTimeMap(val, dtStart, dtFinish);
		}
		return val;
	}

	public static void EnsureDelay(AssnNode assn, RelTime durRequiredDelay)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = assn.durDelay + assn.levelingDelay;
		if (durRequiredDelay > val)
		{
			assn.durDelay += durRequiredDelay - val;
		}
		else if (durRequiredDelay < val)
		{
			RelTime val2 = val - durRequiredDelay;
			RelTime durDelay = assn.durDelay;
			if (val2 <= durDelay)
			{
				assn.durDelay = durDelay - val2;
				return;
			}
			val2 -= durDelay;
			assn.durDelay = WinConst.s_zero_duration;
			assn.levelingDelay -= val2;
		}
	}

	public int SetFreeform(TaskNode taskNode, AssnNode assn)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (assn.wrkRemainingOvt > 0.0)
		{
			XferRemainingOvtWorkToRegWork(assn, assn.wrkRemainingOvt);
		}
		if (assn.wrkActualOvt > 0.0)
		{
			XferActualOvtWorkToActualWork(assn, assn.wrkActualOvt);
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		CalendarFunctionality freeFormCalendar = taskCntr.GetFreeFormCalendar(taskNode);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		bool flag = base.doc.IsScheduleFromStart();
		bool flag2 = assn.HasStarted();
		RelTime val = assn.durDelay + assn.levelingDelay;
		if (flag || flag2)
		{
			if (!flag)
			{
				val = WinConst.s_zero_duration;
			}
			DateTime dateEnd = freeFormCalendar.GetDateEnd(taskNode.dtFreeformStart, val);
			dateEnd = freeFormCalendar.GetNextStartDate(dateEnd);
			assn.dtStart = dateEnd;
			RecomputeAssnFromStartDate(assn);
		}
		else
		{
			DateTime dateStart = freeFormCalendar.GetDateStart(taskNode.dtFreeformFinish, val);
			dateStart = freeFormCalendar.GetPrevFinishDate(dateStart);
			assn.dtFinish = dateStart;
			RecomputeAssnFromFinishDate(assn);
		}
		SnapTaskBoundariesToAssignments(taskNode);
		FreeformRecomputeContours(assn);
		base.doc.GetRscCntr().RollupAssnWork(assn.rscGuid);
		return 0;
	}

	public int ClearFreeform(TaskNode taskNode, AssnNode assn)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (assn.HasStarted())
		{
			ConvertFreeformExceptionsToActualExceptions(assn);
			RelTime val = WinConst.s_zero_duration;
			DateTime dateTime = GetNextStartDate(assn, (assn.dtStart >= taskNode.dtActualStart) ? assn.dtStart : taskNode.dtActualStart);
			DateTime dateTime2 = WinConst.s_bad_date;
			if (HasFinished(assn))
			{
				val = ((assn.actualWorkContour != null) ? assn.actualWorkContour.TotalDuration : WinConst.s_zero_duration);
				dateTime2 = GetDateEnd(assn, dateTime, val);
			}
			if (WinConst.s_zero_duration == val)
			{
				dateTime = ((assn.dtStart >= taskNode.dtActualStart) ? assn.dtStart : taskNode.dtActualStart);
				dateTime2 = dateTime;
			}
			if (dateTime != WinConst.s_bad_date)
			{
				DateTime dtStart = (assn.dtActualStart = dateTime);
				assn.dtStart = dtStart;
			}
			if (dateTime2 != WinConst.s_bad_date)
			{
				assn.dtActualFinish = dateTime2;
			}
			RecomputeAssnFromActualContour(assn);
		}
		base.doc.GetRscCntr().RollupAssnWork(assn.rscGuid);
		return 0;
	}

	private List<SimpleDateTimeException> ExtractActualWorkShiftsFromFreeformDayInfos(AssnNode assn, DateTime day, DayInfo dayInfo)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		List<SimpleDateTimeException> list = new List<SimpleDateTimeException>();
		for (int i = 0; i < dayInfo.ShiftCount; i++)
		{
			DateTime dateTime = day.Date + TimeSpan.FromMinutes(dayInfo.GetShift(i).ShiftStart);
			DateTime dateTime2 = day.Date + TimeSpan.FromMinutes(dayInfo.GetShift(i).ShiftEnd);
			if (GetPeriodActualWork(assn, dateTime, dateTime2) == 0.0)
			{
				continue;
			}
			if (dateTime2 < assn.dtStop)
			{
				list.Add(new SimpleDateTimeException(dateTime, dateTime2));
				continue;
			}
			if (dateTime < assn.dtStop)
			{
				list.Add(new SimpleDateTimeException(dateTime, assn.dtStop));
			}
			break;
		}
		return list;
	}

	internal int ConvertFreeformExceptionsToActualExceptions(AssnNode assn)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		CalendarFunctionality freeFormCalendar = GetFreeFormCalendar(assn, assn.dtStart, assn.dtFinish, fForceNatural: false, fForceFreeform: true);
		if (freeFormCalendar == null)
		{
			return 134217743;
		}
		if (((object)freeFormCalendar).GetType() == typeof(TimeMap))
		{
			TimeMap val = (TimeMap)freeFormCalendar;
			DayInfo startDayInfo = val.StartDayInfo;
			List<SimpleDateTimeException> list = new List<SimpleDateTimeException>();
			if (startDayInfo != null)
			{
				list = ExtractActualWorkShiftsFromFreeformDayInfos(assn, assn.dtStart, startDayInfo);
			}
			DayInfo finishDayInfo = val.FinishDayInfo;
			List<SimpleDateTimeException> list2 = new List<SimpleDateTimeException>();
			if (finishDayInfo != null)
			{
				list2 = ExtractActualWorkShiftsFromFreeformDayInfos(assn, assn.dtFinish, finishDayInfo);
			}
			if (list.Count > 0)
			{
				foreach (SimpleDateTimeException item in list)
				{
					CreateActualException(assn, item.dtStart, item.dtFinish, fOnlyExc: true);
				}
			}
			if (list2.Count > 0)
			{
				foreach (SimpleDateTimeException item2 in list2)
				{
					CreateActualException(assn, item2.dtStart, item2.dtFinish, fOnlyExc: true);
				}
			}
			LimitActualExceptions(assn);
			return 0;
		}
		return 0;
	}

	internal int FreeformAssnActualWorkChanged(AssnNode assn)
	{
		if (assn.wrkActual == 0.0)
		{
			assn.dtActualStart = WinConst.s_bad_date;
			assn.dtActualFinish = WinConst.s_bad_date;
		}
		if (assn.wrkActual >= assn.wrkTotal)
		{
			assn.wrkTotal = assn.wrkActual;
			assn.wrkRegular = assn.wrkTotal;
			assn.wrkRemaining = 0.0;
		}
		else
		{
			assn.wrkRemaining = assn.wrkTotal - assn.wrkActual;
		}
		return FreeformAssnWorkChanged(assn);
	}

	private int FreeformAssnUnitsChanged(AssnNode assn)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (IsMaterialResource(assn) && IsFixedMaterialUnits(assn))
		{
			assn.wrkTotal = CommonFunc.ComputeWork(RelTime.op_Implicit(600), assn.units);
			if (assn.wrkTotal == 0.0 && HasStarted(assn))
			{
				assn.dtActualStart = WinConst.s_bad_date;
				assn.dtActualFinish = WinConst.s_bad_date;
				assn.wrkActual = 0.0;
			}
			if (HasFinished(assn) && HasStarted(assn))
			{
				assn.wrkActual = assn.wrkTotal;
				return FreeformAssnActualWorkChanged(assn);
			}
			return FreeformAssnTotalWorkChanged(assn);
		}
		if (assn.remainingWorkContour == null)
		{
			assn.remainingWorkContour = new CturWork();
		}
		assn.wrkRemaining = assn.remainingWorkContour.ScaleWorkVSNewLoad(assn.units);
		return FreeformAssnRemainingWorkChanged(assn);
	}
}
