using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Resources;

[Serializable]
internal class RscCntr : ProjCntr
{
	public RscCntr(SvrDoc doc, SvrDoc global)
		: base(doc, global, RscConst.s_rg_rscprops, 59, 201326592u)
	{
	}

	public static double PeekNonOvertimeActualWork(RscNode rscNode)
	{
		return rscNode.wrkActual - rscNode.wrkActualOvt;
	}

	public static double PeekNonOvertimeRemainingWork(RscNode rscNode)
	{
		return rscNode.wrkRemaining - rscNode.wrkRemainingOvt;
	}

	public static double PeekRegularWork(RscNode rscNode)
	{
		rscNode.wrkRegular = PeekNonOvertimeActualWork(rscNode) + PeekNonOvertimeRemainingWork(rscNode);
		return rscNode.wrkRegular;
	}

	public static double PeekRegularRemainingWork(RscNode rscNode)
	{
		return rscNode.wrkRemaining - rscNode.wrkRemainingOvt;
	}

	public static double PeekRegularActualWork(RscNode rscNode)
	{
		return rscNode.wrkActual - rscNode.wrkActualOvt;
	}

	public static double PeekOvtWork(RscNode rscNode)
	{
		rscNode.wrkOvertime = rscNode.wrkRemainingOvt + rscNode.wrkActualOvt;
		return rscNode.wrkOvertime;
	}

	public static double PeekNonOvertimeActualCost(RscNode rscNode)
	{
		return rscNode.costActual - rscNode.costActualOvt;
	}

	public static double PeekNonOvertimeRemainingCost(RscNode rscNode)
	{
		return rscNode.costRemaining - rscNode.costRemainingOvt;
	}

	public static double PeekRegularCost(RscNode rscNode)
	{
		rscNode.costRegular = PeekNonOvertimeActualCost(rscNode) + PeekNonOvertimeRemainingCost(rscNode);
		return rscNode.costRegular;
	}

	public static double PeekRegularRemainingCost(RscNode rscNode)
	{
		return rscNode.costRemaining - rscNode.costRemainingOvt;
	}

	public static double PeekRegularActualCost(RscNode rscNode)
	{
		return rscNode.costActual - rscNode.costActualOvt;
	}

	public static double PeekOvtCost(RscNode rscNode)
	{
		rscNode.costOvertime = rscNode.costRemainingOvt + rscNode.costActualOvt;
		return rscNode.costOvertime;
	}

	public RscNode LoadNode(Guid guid)
	{
		ULS.ShipAssertTag(926316661u, ULSCat.msoulscat_PS_ProjectOperations, GetIndex(guid) == -1, "LoadNode called for existing node");
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(946105905u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "dataAccess is null", guid);
			return null;
		}
		IRscData rscData = null;
		ULS.SendTraceTag(946105906u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Resource Load. Uid={0}", guid);
		rscData = dataAccess.GetDataForEnterpriseResource(guid);
		bool isEnt = rscData != null;
		if (rscData == null || base.doc.useProjectResources)
		{
			rscData = dataAccess.GetDataForResource(base.doc.docGuid, guid);
		}
		if (rscData == null)
		{
			ULS.SendTraceTag(946105907u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Failed to load the Resource. Uid={0}", guid);
			return null;
		}
		rscData.isEnt = isEnt;
		RscNode rscNode = new RscNode(rscData);
		AddElement(-1, new RscHelem(rscNode));
		rscNode.fnew = false;
		FixRscNode(rscNode);
		return rscNode;
	}

	private void FixRscNode(RscNode node)
	{
		if (node != null)
		{
			if (node.calGuid == Guid.Empty)
			{
				node.calGuid = base.doc.GetCalCntr().StandardCalendar.guid;
			}
			if (node.guid.Equals(WinConst.s_unassigned_guid))
			{
				node.unitsAvailable = 10000.0;
			}
		}
	}

	public RscNode FindRscNode(Guid guid)
	{
		RscNode rscNode = (RscNode)FindProjNode(guid);
		if (rscNode == null)
		{
			rscNode = LoadNode(guid);
		}
		return rscNode;
	}

	public RscNode GetNode(int indx)
	{
		return (RscNode)GetHelem(indx).node;
	}

	public int FindRscNode(string rscName)
	{
		for (int i = 0; i < NumHelems(); i++)
		{
			RscNode rscNode = (RscNode)GetHelem(i).node;
			if (string.Compare(rscName, rscNode.name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public void EnsureBaselines(RscNode node)
	{
		if (node.fIsBaselinesLoaded)
		{
			return;
		}
		node.fIsBaselinesLoaded = true;
		IRscData rscData = null;
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(946105908u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "dataAccess is null");
			return;
		}
		ULS.SendTraceTag(946105909u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Resource Baseline Load. Resource Uid={0}", node.guid);
		rscData = dataAccess.GetBaselinesForResource(base.doc.docGuid, node.guid);
		if (rscData == null)
		{
			ULS.SendTraceTag(946105910u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: GetBaselinesForResource returned null for {0}, {1}", base.doc.docGuid, node.guid);
		}
		else
		{
			node.SetResourceBaselines(rscData);
		}
	}

	public static RscNode InitRsc(Guid guid)
	{
		return new RscNode(guid);
	}

	public Guid GetRscCalGuid(Guid guid)
	{
		RscNode rscNode = FindRscNode(guid);
		if (rscNode != null)
		{
			guid = rscNode.calGuid;
		}
		return guid;
	}

	public static bool IsValidCost(RscNode rscNode)
	{
		return rscNode.fCostIsValid;
	}

	public static void InvalidateCosts(RscNode rscNode)
	{
		rscNode.fCostIsValid = false;
	}

	public RscNode GetRscNode(Guid guid)
	{
		RscNode result = null;
		int index = GetIndex(guid);
		if (index != -1)
		{
			result = GetNode(index);
		}
		return result;
	}

	public CturRate GetRateTableForAssn(RscNode rscNode, AssnNode assnNode)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		CturRate result = null;
		if (rscNode.type == 2 && assnNode.rateCost != null)
		{
			AssnCntr assnCntr = base.doc.GetAssnCntr();
			double num = 10000.0;
			result = new CturRate();
			DateTime dateTime = WinConst.s_contour_start_date;
			int segmentCount = assnNode.rateCost.SegmentCount;
			for (int i = 0; i < segmentCount; i++)
			{
				RateSeg rateSeg = assnNode.rateCost.Segment(i);
				DateTime dateTime2 = ((i == segmentCount - 1) ? WinConst.s_contour_end_date : assnCntr.GetDateEnd(assnNode, assnNode.dtStart, rateSeg.SegEnd));
				result.AddSegment(new RelTime(dateTime2 - dateTime), new RateValue(rateSeg.rateStd * num, rateSeg.rateOvt * num, rateSeg.costPerUse * num));
				dateTime = dateTime2;
			}
			return result;
		}
		if (rscNode.HasRateTable(assnNode.rateTable))
		{
			switch (assnNode.rateTable)
			{
			case 0:
				result = rscNode.rateTableA;
				break;
			case 1:
				result = rscNode.rateTableB;
				break;
			case 2:
				result = rscNode.rateTableC;
				break;
			case 3:
				result = rscNode.rateTableD;
				break;
			case 4:
				result = rscNode.rateTableE;
				break;
			default:
				ULS.ShipAssertTag(926316662u, ULSCat.msoulscat_PS_ProjectOperations, false, "No valid rate table specified");
				result = rscNode.rateTableA;
				break;
			}
		}
		return result;
	}

	public static RateSeg GetResourceSimpleRate(RscNode rscNode)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RateValue value = new RateValue(rscNode.rateStd, rscNode.rateOvt, rscNode.costPerUse);
		return new RateSeg(RelTime.op_Implicit(0), RelTime.op_Implicit(0), value);
	}

	public int SetRscType(Guid guid, RscConst.RscType type)
	{
		int result = 0;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null)
		{
			return 134217754;
		}
		if ((int)rscNode.type == (int)type)
		{
			return result;
		}
		rscNode.type = (short)type;
		if (type == RscConst.RscType.s_rid_cost)
		{
			rscNode.rateStd = 1.0;
			rscNode.rateOvt = 0.0;
			rscNode.costPerUse = 0.0;
			rscNode.unitsAvailable = 10000.0;
			rscNode.hunits = null;
			rscNode.rateTableA = null;
			rscNode.rateTableB = null;
			rscNode.rateTableC = null;
			rscNode.rateTableD = null;
			rscNode.rateTableE = null;
		}
		return result;
	}

	public int SetRscStdRate(Guid guid, double cost)
	{
		int result = 0;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null)
		{
			return 134217754;
		}
		if (rscNode.rateStd == cost)
		{
			return result;
		}
		if (rscNode.type == 2)
		{
			return 134217741;
		}
		if (rscNode.rateTableA != null)
		{
			return 134217741;
		}
		rscNode.rateStd = cost;
		SetNodeDirty(rscNode, fDirty: true);
		InvalidateCosts(rscNode);
		return result;
	}

	public int SetRscOvtRate(Guid guid, double cost)
	{
		int result = 0;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null)
		{
			return 134217754;
		}
		if (rscNode.rateOvt == cost)
		{
			return result;
		}
		if (rscNode.type == 2)
		{
			return 134217741;
		}
		if (rscNode.rateTableA != null)
		{
			return 134217741;
		}
		rscNode.rateOvt = cost;
		SetNodeDirty(rscNode, fDirty: true);
		InvalidateCosts(rscNode);
		return result;
	}

	public int SetRscCostPerUse(Guid guid, double cost)
	{
		int result = 0;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null)
		{
			return 134217754;
		}
		if (rscNode.costPerUse == cost)
		{
			return result;
		}
		if (rscNode.type == 2)
		{
			return 134217741;
		}
		if (rscNode.rateTableA != null)
		{
			return 134217741;
		}
		rscNode.costPerUse = cost;
		SetNodeDirty(rscNode, fDirty: true);
		InvalidateCosts(rscNode);
		return result;
	}

	public static int SetRscCalGuid(Guid guid, Guid calGuid)
	{
		throw new NotImplementedException();
	}

	public int ComputeCosts(RscNode rscNode)
	{
		int num = 0;
		AssnNode[] array = null;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		array = assnCntr.GetRscAssignments(rscNode);
		int num2 = ((array != null) ? array.Length : 0);
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		for (int i = 0; i < num2; i++)
		{
			AssnNode assnNode = array[i];
			if (!assnNode.fCostIsValid)
			{
				int num8 = assnCntr.ComputeCosts(assnNode);
				if (num == 0)
				{
					num = num8;
				}
			}
			num4 += assnNode.costActual;
			num7 += assnNode.costActualOvt;
			num5 += assnNode.costRemaining;
			num6 += assnNode.costRemainingOvt;
			num3 += assnNode.costTotal;
		}
		rscNode.costActual = CommonFunc.GetValidCost(num4);
		rscNode.costActualOvt = CommonFunc.GetValidCost(num7);
		rscNode.costRemaining = CommonFunc.GetValidCost(num5);
		rscNode.costRemainingOvt = CommonFunc.GetValidCost(num6);
		rscNode.costTotal = CommonFunc.GetValidCost(num3);
		rscNode.fCostIsValid = true;
		return num;
	}

	public int RollupAssnWork(Guid guid)
	{
		int result = 0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null)
		{
			return 134217734;
		}
		AssnNode[] rscAssignments = assnCntr.GetRscAssignments(rscNode);
		int num6 = rscAssignments.Length;
		for (int i = 0; i < num6; i++)
		{
			AssnNode assnNode = rscAssignments[i];
			if (AssnCntr.IsWorkResource(assnNode))
			{
				num2 += assnNode.wrkActual;
				num5 += assnNode.wrkActualOvt;
				num3 += assnNode.wrkRemaining;
				num4 += assnNode.wrkRemainingOvt;
				num += assnNode.wrkTotal;
			}
		}
		rscNode.wrkActual = num2;
		rscNode.wrkActualOvt = num5;
		rscNode.wrkRemaining = num3;
		rscNode.wrkRemainingOvt = num4;
		rscNode.wrkTotal = num;
		return result;
	}

	public double GetPeriodWork(RscNode rscNode, DateTime dtStart, DateTime dtEnd)
	{
		double num = 0.0;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int nextLoadedAssn = assnCntr.GetNextLoadedAssn(rscNode.guid, -1); nextLoadedAssn != -1; nextLoadedAssn = assnCntr.GetNextLoadedAssn(rscNode.guid, nextLoadedAssn))
		{
			AssnNode node = assnCntr.GetNode(nextLoadedAssn);
			num += assnCntr.GetPeriodWork(node, dtStart, dtEnd);
		}
		return num;
	}

	public double GetPeriodWorkCapacity(RscNode rscNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		CalCntr calCntr = base.doc.GetCalCntr();
		double num = 0.0;
		if (rscNode.dtStart != DateTime.MinValue && rscNode.dtStart != DateTime.MaxValue && rscNode.dtStart > dtStart)
		{
			dtStart = rscNode.dtStart;
		}
		if (rscNode.dtFinish != DateTime.MinValue && rscNode.dtFinish != DateTime.MaxValue && rscNode.dtFinish < dtEnd)
		{
			dtEnd = rscNode.dtFinish;
		}
		if (dtStart < dtEnd)
		{
			RelTime val = calCntr.WorkTimeBetween(rscNode.calGuid, dtStart, dtEnd);
			if (val > WinConst.s_zero_duration)
			{
				if (rscNode.hunits == null || rscNode.hunits.SegmentCount == 0)
				{
					num = CommonFunc.ComputeWork(val, rscNode.unitsAvailable);
				}
				else
				{
					RelTime time = default(RelTime);
					((RelTime)(ref time))._002Ector(dtStart.Subtract(WinConst.s_contour_start_date));
					int num2 = rscNode.hunits.FindSegment(time);
					for (int i = num2; i < rscNode.hunits.SegmentCount; i++)
					{
						UnitsSeg unitsSeg = rscNode.hunits.Segment(i);
						RelTime segStart = unitsSeg.SegStart;
						DateTime dateTime = WinConst.s_contour_start_date.Add(((RelTime)(ref segStart)).ToTimeSpan());
						RelTime segEnd = unitsSeg.SegEnd;
						DateTime dateTime2 = WinConst.s_contour_start_date.Add(((RelTime)(ref segEnd)).ToTimeSpan());
						if (dateTime >= dtEnd)
						{
							break;
						}
						if (dtStart > dateTime)
						{
							dateTime = dtStart;
						}
						if (dtEnd < dateTime2)
						{
							dateTime2 = dtEnd;
						}
						val = calCntr.WorkTimeBetween(rscNode.calGuid, dateTime, dateTime2);
						num += CommonFunc.ComputeWork(val, unitsSeg.Value);
					}
				}
			}
		}
		return num;
	}

	internal static double GetDefaultUnits(RscNode rscNode, DateTime dt)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		double num = -1.0;
		if (rscNode != null)
		{
			if (rscNode.hunits == null || rscNode.hunits.SegmentCount == 0 || dt == WinConst.s_bad_date)
			{
				num = rscNode.unitsAvailable;
			}
			else
			{
				RelTime time = default(RelTime);
				((RelTime)(ref time))._002Ector(dt.Subtract(WinConst.s_contour_start_date));
				int num2 = rscNode.hunits.FindSegment(time);
				if (num2 < rscNode.hunits.SegmentCount)
				{
					num = rscNode.hunits.Segment(num2).Value;
				}
			}
		}
		if (num <= 0.0 || num == 9999.0 || num > 10000.0)
		{
			num = 10000.0;
		}
		return num;
	}

	public double GetAvailableHours(RscNode rscNode, DateTime dtStart, DateTime dtEnd)
	{
		RscConst.RscType type = (RscConst.RscType)rscNode.type;
		if (type == RscConst.RscType.s_rid_cost || rscNode.isBudget)
		{
			return 0.0;
		}
		double periodWork = GetPeriodWork(rscNode, dtStart, dtEnd);
		double periodWorkCapacity = GetPeriodWorkCapacity(rscNode, dtStart, dtEnd);
		double num = ((!(periodWorkCapacity <= periodWork)) ? (periodWorkCapacity - periodWork) : WinConst.s_zero_work);
		return num / 60000.0;
	}

	public double GetPeriodBaselineWork(RscNode resNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(resNode);
		Baseline baseline = resNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.workContour == null || dtStart >= ((Int64Contour)baseline.workContour).finishDate || dtFinish <= ((Int64Contour)baseline.workContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.workContour, dtStart, dtFinish, fRound: false);
	}

	public double GetPeriodBaselineCost(RscNode resNode, short baselineNum, DateTime dtStart, DateTime dtFinish)
	{
		EnsureBaselines(resNode);
		Baseline baseline = resNode.GetBaseline(baselineNum);
		if (baseline == null || baseline.costContour == null || dtStart >= ((Int64Contour)baseline.costContour).finishDate || dtFinish <= ((Int64Contour)baseline.costContour).startDate)
		{
			return 0.0;
		}
		return CommonFunc.GetPeriodBaselineValue(base.doc, base.doc.GetCalCntr().GetCalendarFunctionality(base.doc.GetBaselineCalGuid()), baseline.costContour, dtStart, dtFinish, fRound: false);
	}

	public void CalendarChanged(BasicCalendar calendar)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (assnCntr == null || !assnCntr.AnyInternalIgnoreResourceCalendar)
		{
			return;
		}
		CalCntr calCntr = base.doc.GetCalCntr();
		if (calCntr == null)
		{
			return;
		}
		Guid guid = calCntr.GetGuid(calendar);
		bool fIsResCal = calCntr.FindCalNode(guid).fIsResCal;
		ULS.ShipAssertTag(926316663u, ULSCat.msoulscat_PS_ProjectOperations, fIsResCal || Guid.Empty.Equals(calendar.BaseCalendarGuid) || (calCntr.DefaultCalendar != null && object.ReferenceEquals(calCntr.DefaultCalendar.calInfo, calendar)));
		for (int i = 0; i < NumHelems(); i++)
		{
			RscNode rscNode = (RscNode)GetHelem(i).node;
			bool flag;
			if (fIsResCal)
			{
				flag = rscNode.calGuid.Equals(guid);
			}
			else
			{
				CalNode calNode = calCntr.FindCalNode(rscNode.calGuid);
				flag = calNode.baseCalGuid.Equals(guid);
			}
			if (flag)
			{
				AssnNode[] rscAssignments = assnCntr.GetRscAssignments(rscNode);
				AssnNode[] array = rscAssignments;
				foreach (AssnNode assnNode in array)
				{
					assnNode.SetInternalIgnoreResourceCalendar(assnCntr, ignoreResourceCalendar: false);
				}
				if (fIsResCal)
				{
					break;
				}
			}
		}
	}

	public CalNode GetBaseCalendar(RscNode rscNode)
	{
		CalCntr calCntr = base.doc.GetCalCntr();
		CalNode calNode = calCntr.FindCalNode(rscNode.calGuid);
		if (calNode == null)
		{
			ULS.ShipAssertTag(926316664u, ULSCat.msoulscat_PS_ProjectOperations, false, "the resource does not have a calendar");
			return null;
		}
		CalNode calNode2 = calCntr.FindCalNode(calNode.baseCalGuid);
		if (calNode2 == null)
		{
			ULS.ShipAssertTag(926316665u, ULSCat.msoulscat_PS_ProjectOperations, false, "the resource does not have a calendar");
			return null;
		}
		return calNode2;
	}

	public bool IsBudgetResource(Guid guid)
	{
		return FindRscNode(guid)?.isBudget ?? false;
	}

	public bool IsBudgetWorkOrMaterialResource(Guid guid)
	{
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null || !IsBudgetResource(guid))
		{
			return false;
		}
		RscConst.RscType type = (RscConst.RscType)rscNode.type;
		if (type != RscConst.RscType.s_rid_work)
		{
			return type == RscConst.RscType.s_rid_material;
		}
		return true;
	}

	public bool IsBudgetCostResource(Guid guid)
	{
		RscNode rscNode = FindRscNode(guid);
		if (rscNode == null || !IsBudgetResource(guid))
		{
			return false;
		}
		RscConst.RscType type = (RscConst.RscType)rscNode.type;
		return type == RscConst.RscType.s_rid_cost;
	}

	public object GetBudgetWork(Guid guid)
	{
		object result = null;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode != null)
		{
			result = rscNode.budgetWork;
		}
		return result;
	}

	public object GetBudgetCost(Guid guid)
	{
		object result = null;
		RscNode rscNode = FindRscNode(guid);
		if (rscNode != null)
		{
			result = rscNode.budgetCost;
		}
		return result;
	}

	public int SetBudgetWork(RscNode rscNode, double work)
	{
		if (rscNode == null)
		{
			return 134217734;
		}
		if (rscNode.budgetWork == work)
		{
			return 0;
		}
		SetNodeDirty(rscNode, fDirty: true);
		rscNode.budgetWork = work;
		return 0;
	}

	public int SetBudgetCost(RscNode rscNode, double cost)
	{
		if (rscNode == null)
		{
			return 134217734;
		}
		if (rscNode.budgetCost == cost)
		{
			return 0;
		}
		SetNodeDirty(rscNode, fDirty: true);
		rscNode.budgetCost = cost;
		return 0;
	}

	public int RollupBudgetWorkFromAssignments(RscNode rscNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (rscNode == null || assnCntr == null)
		{
			return 134217734;
		}
		AssnNode[] rscAssignments = assnCntr.GetRscAssignments(rscNode);
		double num = 0.0;
		for (uint num2 = 0u; num2 < rscAssignments.Length; num2++)
		{
			AssnNode assnNode = rscAssignments[num2];
			if (assnNode != null)
			{
				num += assnNode.budgetWork;
			}
		}
		SetBudgetWork(rscNode, num);
		return 0;
	}

	public int RollupBudgetCostFromAssignments(RscNode rscNode)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		if (rscNode == null || assnCntr == null)
		{
			return 134217734;
		}
		AssnNode[] rscAssignments = assnCntr.GetRscAssignments(rscNode);
		double num = 0.0;
		for (uint num2 = 0u; num2 < rscAssignments.Length; num2++)
		{
			AssnNode assnNode = rscAssignments[num2];
			if (assnNode != null)
			{
				num += assnNode.budgetCost;
			}
		}
		SetBudgetCost(rscNode, num);
		return 0;
	}

	public bool IsMaterialResource(Guid guid)
	{
		RscNode rscNode = FindRscNode(guid);
		bool result = false;
		if (rscNode != null)
		{
			RscConst.RscType type = (RscConst.RscType)rscNode.type;
			if (type == RscConst.RscType.s_rid_material && !IsBudgetResource(guid))
			{
				result = true;
			}
		}
		return result;
	}
}
