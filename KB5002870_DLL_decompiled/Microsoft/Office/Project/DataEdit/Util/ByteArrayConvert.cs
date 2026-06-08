using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.DataEdit.Util;

internal sealed class ByteArrayConvert
{
	private const int actualCostImageSize = 20;

	private const ushort actualCostElementsOffset = 16;

	private const ushort actualCostExtraSize = 4;

	private ByteArrayConvert()
	{
	}

	public static SimpleDateTimeException[] GetActualExceptions(ByteArray bytes)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		if (bytes == null)
		{
			return null;
		}
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		bytes.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		if (uInt16FromOffset == 0)
		{
			return null;
		}
		int num = 8;
		bytes.GetUInt32FromOffset(num);
		List<SimpleDateTimeException> list = new List<SimpleDateTimeException>(uInt16FromOffset);
		num = uInt16FromOffset2;
		int num2 = 8;
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			AbsDateTime val = AbsDateTime.op_Implicit(GeneralConvert.DateTimeFromWinProjDate(bytes.GetUInt32FromOffset(num)));
			AbsDateTime val2 = AbsDateTime.op_Implicit(GeneralConvert.DateTimeFromWinProjDate(bytes.GetUInt32FromOffset(num + 4)));
			if (val > val2)
			{
				ULS.ShipAssertTag(959937123u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid actual exception");
				return null;
			}
			if (val < val2)
			{
				list.Add(new SimpleDateTimeException(AbsDateTime.op_Implicit(val), AbsDateTime.op_Implicit(val2)));
			}
			num += num2;
		}
		return list.ToArray();
	}

	public static CturWork GetBaselineWorkContour(ByteArray bytes)
	{
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		if (bytes == null)
		{
			return null;
		}
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		bytes.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		if (uInt16FromOffset <= 2)
		{
			return null;
		}
		CturWork cturWork = new CturWork();
		int num = uInt16FromOffset2;
		int num2 = 20;
		double num3 = 0.0;
		uint num4 = 0u;
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double num5 = bytes.GetDoubleFromOffset(num);
			double num6 = num5 - num3;
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(num + 16);
			uint num7 = uInt32FromOffset - num4;
			if (i == 0)
			{
				if (!(num6 <= 0.0))
				{
					ULS.ShipAssertTag(926316921u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected work in 1st baseline work segment");
					return null;
				}
				((Int64Contour)cturWork).startDate = WinConst.s_contour_start_date + CommonFunc.UInt32ToTimeSpan(uInt32FromOffset);
			}
			else
			{
				if (!(num6 >= 0.0) && i < uInt16FromOffset - 1)
				{
					ULS.ShipAssertTag(926316922u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected work in empty baseline work segment");
					return null;
				}
				if (i >= uInt16FromOffset - 1 && !(num6 <= 0.0))
				{
					ULS.ShipAssertTag(926317104u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected work in last work baseline segment");
					return null;
				}
				if (i < uInt16FromOffset - 1 && (num5 > 99999999999999.0 || num6 < 0.0))
				{
					num5 = num3;
					num6 = 0.0;
				}
				num3 = num5;
				if (i == uInt16FromOffset - 2)
				{
					((Int64Contour)cturWork).finishDate = WinConst.s_contour_start_date + CommonFunc.UInt32ToTimeSpan(uInt32FromOffset);
				}
				if (num6 > 0.0 || i < uInt16FromOffset - 1)
				{
					if (num7 == 0)
					{
						ULS.ShipAssertTag(926317105u, ULSCat.msoulscat_PS_ProjectOperations, false, "Node Consistency Error: Baseline work contour has a segment with invalid duration.");
						continue;
					}
					cturWork.AddSegment(new RelTime((int)num7), num6);
				}
			}
			num4 = uInt32FromOffset;
			num += num2;
		}
		return cturWork;
	}

	public static CturCost GetActualCostContour(ByteArray bytes)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (bytes == null)
		{
			return null;
		}
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		bytes.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		if (uInt16FromOffset <= 2)
		{
			return null;
		}
		CturCost cturCost = new CturCost();
		int num = uInt16FromOffset2;
		int num2 = 20;
		uint num3 = 0u;
		double num4 = 0.0;
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double doubleFromOffset = bytes.GetDoubleFromOffset(num + 8);
			double num5 = doubleFromOffset - num4;
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(num + 16);
			uint num6 = uInt32FromOffset - num3;
			if (i == 0)
			{
				ULS.ShipAssertTag(926317106u, ULSCat.msoulscat_PS_ProjectOperations, num5 <= 0.0, "Unexpected cost in 1st baseline cost segment");
				((Int64Contour)cturCost).startDate = WinConst.s_contour_start_date + CommonFunc.UInt32ToTimeSpan(uInt32FromOffset);
				doubleFromOffset = 0.0;
			}
			else
			{
				num4 = doubleFromOffset;
				ULS.ShipAssertTag(926317107u, ULSCat.msoulscat_PS_ProjectOperations, i < uInt16FromOffset - 1 || num5 <= 0.0, "Unexpected cost in last cost baseline segment");
				if (i == uInt16FromOffset - 2)
				{
					((Int64Contour)cturCost).finishDate = WinConst.s_contour_start_date + CommonFunc.UInt32ToTimeSpan(uInt32FromOffset);
				}
				if (num5 > 0.0 || i < uInt16FromOffset - 1)
				{
					ULS.ShipAssertTag(926317108u, ULSCat.msoulscat_PS_ProjectOperations, num6 != 0, "Unexpected duration in baseline cost segment");
					cturCost.AddSegment(new RelTime((int)num6), num5);
				}
			}
			num3 = uInt32FromOffset;
			num += num2;
		}
		return cturCost;
	}

	public static CturWork GetRemainingWorkContour(Guid assnGuid, ByteArray bytes)
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		if (bytes == null)
		{
			return null;
		}
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		bytes.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		int num = 8;
		bytes.GetDoubleFromOffset(num);
		double doubleFromOffset = bytes.GetDoubleFromOffset(num + 8);
		uint uInt32FromOffset = bytes.GetUInt32FromOffset(num + 16);
		ushort uInt16FromOffset3 = bytes.GetUInt16FromOffset(num + 20);
		bytes.GetUInt32FromOffset(num + 22);
		CturWork cturWork = new CturWork();
		if (Enum.IsDefined(typeof(ContourConst.ContourType), (int)uInt16FromOffset3))
		{
			cturWork.Type = (ContourConst.ContourType)uInt16FromOffset3;
		}
		if (uInt16FromOffset == 0)
		{
			if ((double)uInt32FromOffset == 0.0 || doubleFromOffset < 0.0)
			{
				return null;
			}
			cturWork.AddSegment(new RelTime((int)(uInt32FromOffset / 8)), doubleFromOffset);
			return cturWork;
		}
		num = uInt16FromOffset2;
		int num2 = 28;
		uint num3 = 0u;
		double num4 = 0.0;
		RelTime val = default(RelTime);
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double doubleFromOffset2 = bytes.GetDoubleFromOffset(num);
			bytes.GetDoubleFromOffset(num + 8);
			bytes.GetUInt32FromOffset(num + 20);
			uint uInt32FromOffset2 = bytes.GetUInt32FromOffset(num + 24);
			double num5 = doubleFromOffset2 - num4;
			uint num6 = uInt32FromOffset2 - num3;
			num3 = uInt32FromOffset2;
			num4 += num5;
			num += num2;
			if (num6 == 0)
			{
				ULS.SendTraceTag(863399735u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Node Consistency Error: Remaining work contour has a segment with invalid duration. assignmentUid = {0}.", assnGuid);
				continue;
			}
			((RelTime)(ref val))._002Ector((int)(num6 / 8));
			if (val > WinConst.s_max_duration || val == WinConst.s_bad_duration || num5 > 99999999999999.0 || num5 == -1E-06)
			{
				ULS.SendTraceTag(863399736u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading remaining work contour. assignmentUid = {0}.", assnGuid);
				return null;
			}
			cturWork.AddSegment(val, num5);
		}
		if (cturWork.TotalDuration > WinConst.s_max_duration || cturWork.TotalValue > 99999999999999.0)
		{
			ULS.SendTraceTag(863399737u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading remaining work contour. assignmentUid = {0}.", assnGuid);
			return null;
		}
		return cturWork;
	}

	public static ByteArray SetActualCostContour(CturCost contour)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (contour == null || ((Int64Contour)contour).SegmentCount == 0)
		{
			return null;
		}
		ushort num = (ushort)((Int64Contour)contour).SegmentCount;
		ByteArray val = new ByteArray(16 + 20 * (num + 2));
		int num2 = 0;
		val.SetUInt16FromOffset(num2, (ushort)(num + 2));
		val.SetUInt16FromOffset(num2 + 2, (ushort)4);
		val.SetUInt16FromOffset(num2 + 4, (ushort)16);
		num2 = 8;
		uint num3 = 0u;
		val.SetUInt32FromOffset(num2 + 16, num3);
		num2 = 16;
		uint num4 = 0u;
		ushort num5 = 1;
		val.SetUInt16FromOffset(num2, num5);
		num2 += 8;
		val.SetDoubleFromOffset(num2, -1E-06);
		num2 += 8;
		num4 = (uint)((((Int64Contour)contour).startDate - WinConst.s_contour_start_date).TotalSeconds / 6.0);
		val.SetUInt32FromOffset(num2, num4);
		num2 += 4;
		num5 = 0;
		for (int i = 0; i < num; i++)
		{
			val.SetUInt16FromOffset(num2, num5);
			num2 += 8;
			val.SetDoubleFromOffset(num2, ((Int64Contour)contour).Segment(i).CumulativeValue);
			num2 += 8;
			num4 += (uint)((Int64Contour)contour).Segment(i).Duration.Units;
			val.SetUInt32FromOffset(num2, num4);
			num2 += 4;
		}
		num5 = 1;
		val.SetUInt16FromOffset(num2, num5);
		num2 += 8;
		val.SetDoubleFromOffset(num2, ((Int64Contour)contour).Segment(num - 1).CumulativeValue);
		num2 += 8;
		num4 = (uint)((WinConst.s_max_day + 1) * 14400 - 10 + 1);
		val.SetUInt32FromOffset(num2, num4);
		return val;
	}

	public static CturWork GetActualWorkContour(Guid assnGuid, ByteArray bytes)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (bytes == null)
		{
			return null;
		}
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		bytes.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		if (uInt16FromOffset == 0)
		{
			return null;
		}
		int num = 8;
		bytes.GetDoubleFromOffset(num);
		bytes.GetDoubleFromOffset(num + 8);
		bytes.GetUInt32FromOffset(num + 16);
		CturWork cturWork = new CturWork();
		num = uInt16FromOffset2;
		int num2 = 20;
		uint num3 = 0u;
		double num4 = 0.0;
		RelTime val = default(RelTime);
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double doubleFromOffset = bytes.GetDoubleFromOffset(num);
			bytes.GetDoubleFromOffset(num + 8);
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(num + 16);
			double num5 = doubleFromOffset - num4;
			uint num6 = uInt32FromOffset - num3;
			num3 = uInt32FromOffset;
			num4 += num5;
			num += num2;
			if (num6 == 0)
			{
				ULS.SendTraceTag(863399778u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Actual work contour has a segment with invalid duration. assignmentUid = {0}.", assnGuid);
				continue;
			}
			((RelTime)(ref val))._002Ector((int)(num6 / 8));
			if (val > WinConst.s_max_duration || val == WinConst.s_bad_duration || num5 > 99999999999999.0 || num5 == -1E-06)
			{
				ULS.SendTraceTag(863399779u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading actual work contour. assignmentUid = {0}.", assnGuid);
				return null;
			}
			cturWork.AddSegment(val, num5);
		}
		if (cturWork.TotalDuration > WinConst.s_max_duration || cturWork.TotalValue > 99999999999999.0)
		{
			ULS.SendTraceTag(863399780u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading actual work contour. assignmentUid = {0}.", assnGuid);
			return null;
		}
		return cturWork;
	}

	public static ByteArray GetByteArrayFromContourData(ByteArray data, uint pid)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		uint num = 0u;
		uint num2 = 0u;
		ByteArray result = null;
		uint num3 = 6u;
		uint num4 = 0u;
		if (data == null || data.Data.Length < num4 + num3)
		{
			return null;
		}
		uint num5;
		for (num5 = num4; num5 + num3 <= data.Data.Length; num5 += num2 + num3)
		{
			num = data.GetUInt32FromOffset((int)num5) & 0xFFFF;
			num2 = data.GetUInt32FromOffset((int)(num5 + 2));
			if (pid == num)
			{
				break;
			}
		}
		if (pid == num && num5 + num3 + num2 <= data.Data.Length)
		{
			result = new ByteArray(data, (int)(num5 + num3), (int)num2);
		}
		return result;
	}

	public static void SetByteArrayInContourData(ref ByteArray data, ByteArray array, uint pid)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = ((data != null) ? ((uint)data.Data.Length) : 0u);
		uint num5 = ((array != null) ? ((uint)array.Data.Length) : 0u);
		if (num4 >= 6)
		{
			for (num = 0u; num + 6 <= data.Data.Length; num += num3 + 6)
			{
				num2 = data.GetUInt32FromOffset((int)num) & 0xFFFF;
				num3 = data.GetUInt32FromOffset((int)(num + 2));
				if (pid <= num2)
				{
					break;
				}
			}
		}
		uint num6 = ((pid != num2) ? num : Math.Min(num4, num + num3 + 6));
		uint num7 = ((num5 != 0) ? (num5 + 6) : 0u);
		ByteArray val = new ByteArray((int)(num4 - (num6 - num) + num7));
		if (data != null)
		{
			Array.Copy(data.Data, 0L, val.Data, 0L, num);
		}
		if (array != null)
		{
			val.SetUInt32FromOffset((int)num, pid);
			val.SetUInt32FromOffset((int)(num + 2), num5);
			Array.Copy(array.Data, 0L, val.Data, num + 6, num5);
		}
		if (data != null)
		{
			Array.Copy(data.Data, num6, val.Data, num + num7, num4 - num6);
		}
		data = val;
	}

	public static CturUnits GetAvailabilityContour(ByteArray bytes)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (bytes == null)
		{
			return null;
		}
		int num = 0;
		int num2 = 20;
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		bytes.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		if (uInt16FromOffset == 0)
		{
			return null;
		}
		CturUnits cturUnits = new CturUnits();
		num = uInt16FromOffset2;
		DateTime dateTime = WinConst.s_contour_start_date;
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double doubleFromOffset = bytes.GetDoubleFromOffset(num);
			byte byteFromOffset = bytes.GetByteFromOffset(num + 8);
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(num + 16);
			DateTime dateTime2 = WinConst.s_contour_start_date.Add(CommonFunc.UInt32ToTimeSpan(uInt32FromOffset));
			ULS.ShipAssertTag(926317110u, ULSCat.msoulscat_PS_ProjectOperations, dateTime2 >= dateTime, "Invalid dates in availability table");
			cturUnits.AddSegment(new RelTime(dateTime2 - dateTime), doubleFromOffset);
			UnitsSeg nthSegment = cturUnits.GetNthSegment(cturUnits.GetSegmentCount() - 1);
			nthSegment.Flags = (ContourSegmentFlags)byteFromOffset;
			dateTime = dateTime2;
			num += num2;
		}
		return cturUnits;
	}

	public static ByteArray ByteArray2CturUnits(CturUnits contour)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (contour == null || contour.SegmentCount == 0)
		{
			return null;
		}
		int num = 16;
		int num2 = num + contour.SegmentCount * 20;
		ByteArray val = new ByteArray(num2);
		val.SetUInt16FromOffset(0, (ushort)contour.SegmentCount);
		val.SetUInt16FromOffset(2, (ushort)4);
		val.SetUInt16FromOffset(4, (ushort)num);
		for (int i = 0; i < contour.SegmentCount; i++)
		{
			UnitsSeg nthSegment = contour.GetNthSegment(i);
			val.SetDoubleFromOffset(num, nthSegment.Value);
			val.SetByteFromOffset(num + 8, (byte)nthSegment.Flags);
			val.SetUInt32FromOffset(num + 16, (uint)nthSegment.SegEnd.Units);
			num += 20;
		}
		return val;
	}

	public static CturRate GetCostRateTable(ByteArray data, uint pid)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return null;
		}
		ByteArray byteArrayFromContourData = GetByteArrayFromContourData(data, pid);
		if (byteArrayFromContourData == null)
		{
			return null;
		}
		ushort uInt16FromOffset = byteArrayFromContourData.GetUInt16FromOffset(0);
		byteArrayFromContourData.GetUInt16FromOffset(2);
		ushort uInt16FromOffset2 = byteArrayFromContourData.GetUInt16FromOffset(4);
		if (uInt16FromOffset == 0)
		{
			return null;
		}
		CturRate cturRate = new CturRate();
		int num = uInt16FromOffset2;
		int num2 = 44;
		DateTime dateTime = WinConst.s_contour_start_date;
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double doubleFromOffset = byteArrayFromContourData.GetDoubleFromOffset(num);
			double doubleFromOffset2 = byteArrayFromContourData.GetDoubleFromOffset(num + 16);
			double doubleFromOffset3 = byteArrayFromContourData.GetDoubleFromOffset(num + 32);
			uint uInt32FromOffset = byteArrayFromContourData.GetUInt32FromOffset(num + 40);
			if (uInt16FromOffset == 1 && uInt32FromOffset == 0)
			{
				return null;
			}
			DateTime dateTime2 = WinConst.s_contour_start_date.Add(CommonFunc.UInt32ToTimeSpan(uInt32FromOffset));
			ULS.ShipAssertTag(926317111u, ULSCat.msoulscat_PS_ProjectOperations, dateTime2 >= dateTime, "Invalid dates in rate table");
			RateValue value = new RateValue(doubleFromOffset, doubleFromOffset2, doubleFromOffset3);
			cturRate.AddSegment(new RelTime(dateTime2 - dateTime), value);
			num += num2;
			dateTime = dateTime2;
		}
		return cturRate;
	}

	public static CturRate GetAssnCostRateTable(ByteArray bytes)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (bytes == null)
		{
			return null;
		}
		ushort uInt16FromOffset = bytes.GetUInt16FromOffset(0);
		ushort uInt16FromOffset2 = bytes.GetUInt16FromOffset(4);
		if (uInt16FromOffset == 0)
		{
			return null;
		}
		CturRate cturRate = new CturRate();
		int num = uInt16FromOffset2;
		int num2 = 44;
		DateTime dateTime = WinConst.s_min_availibility_date;
		for (int i = 0; i < uInt16FromOffset; i++)
		{
			double doubleFromOffset = bytes.GetDoubleFromOffset(num);
			double doubleFromOffset2 = bytes.GetDoubleFromOffset(num + 16);
			double doubleFromOffset3 = bytes.GetDoubleFromOffset(num + 32);
			uint uInt32FromOffset = bytes.GetUInt32FromOffset(num + 40);
			if (uInt16FromOffset == 1 && uInt32FromOffset == 0)
			{
				return null;
			}
			DateTime dateTime2 = WinConst.s_min_availibility_date.Add(CommonFunc.UInt32ToTimeSpan(uInt32FromOffset)).AddDays(-1.0);
			if (dateTime2 <= dateTime)
			{
				ULS.ShipAssertTag(1635397741u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid dates in assn cost rate table");
				return null;
			}
			RateValue value = new RateValue(doubleFromOffset, doubleFromOffset2, doubleFromOffset3);
			cturRate.AddSegment(new RelTime(dateTime2 - dateTime), value);
			num += num2;
			dateTime = dateTime2;
		}
		return cturRate;
	}

	public static void SetCostRateTable(ref ByteArray blob, CturRate contour, uint pid)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (contour.SegmentCount > 0)
		{
			ByteArray val = new ByteArray(44 * contour.SegmentCount + 16);
			val.SetUInt16FromOffset(0, (ushort)contour.SegmentCount);
			val.SetUInt16FromOffset(2, (ushort)4);
			val.SetUInt16FromOffset(4, (ushort)16);
			int num = 16;
			for (int i = 0; i < contour.SegmentCount; i++)
			{
				RateSeg rateSeg = contour.Segment(i);
				val.SetDoubleFromOffset(num, rateSeg.rateStd);
				val.SetUInt16FromOffset(num + 8, (ushort)2);
				val.SetDoubleFromOffset(num + 16, rateSeg.rateOvt);
				val.SetUInt16FromOffset(num + 24, (ushort)2);
				val.SetDoubleFromOffset(num + 32, rateSeg.costPerUse);
				val.SetUInt32FromOffset(num + 40, (uint)(rateSeg.Offset.Units + rateSeg.Duration.Units));
				num += 44;
			}
			SetByteArrayInContourData(ref blob, val, pid);
		}
		else
		{
			SetByteArrayInContourData(ref blob, null, pid);
		}
	}

	public static ByteArray SetActualWorkContour(CturWork contour)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (contour == null || ((Int64Contour)contour).SegmentCount == 0)
		{
			return null;
		}
		ushort num = (ushort)((Int64Contour)contour).SegmentCount;
		ByteArray val = new ByteArray(36 + 20 * num);
		int num2 = 0;
		val.SetUInt16FromOffset(num2, num);
		val.SetUInt16FromOffset(num2 + 2, (ushort)24);
		val.SetUInt16FromOffset(num2 + 4, (ushort)36);
		num2 = 8;
		val.SetDoubleFromOffset(num2, contour.MaxLoad / 16.0);
		val.SetDoubleFromOffset(num2 + 8, contour.TotalValue);
		val.SetUInt32FromOffset(num2 + 16, (uint)(contour.TotalDuration.Units * 8));
		num2 = 36;
		uint num3 = 0u;
		for (int i = 0; i < num; i++)
		{
			val.SetDoubleFromOffset(num2, ((Int64Contour)contour).Segment(i).CumulativeValue);
			val.SetDoubleFromOffset(num2 + 8, ((Int64Contour)contour).Segment(i).Load / 16.0);
			num3 += (uint)((Int64Contour)contour).Segment(i).Duration.Units;
			val.SetUInt32FromOffset(num2 + 16, num3 * 8);
			num2 += 20;
		}
		return val;
	}

	public static ByteArray SetRemainingWorkContour(CturWork contour)
	{
		return SetRemainingWorkContour(contour, (ContourType)(contour?.Type ?? ContourConst.ContourType.s_ctur_type_userdefined));
	}

	public static ByteArray SetRemainingWorkContour(CturWork contour, ContourType contourType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (contour == null || ((Int64Contour)contour).SegmentCount == 0)
		{
			return null;
		}
		int num = 28;
		ushort num2 = 44;
		ushort num3 = 32;
		ushort num4 = (ushort)((Int64Contour)contour).SegmentCount;
		ByteArray val = new ByteArray(num2 + num * num4);
		int num5 = 0;
		val.SetUInt16FromOffset(num5, num4);
		val.SetUInt16FromOffset(num5 + 2, num3);
		val.SetUInt16FromOffset(num5 + 4, num2);
		num5 = 8;
		val.SetDoubleFromOffset(num5, contour.MaxLoad);
		val.SetDoubleFromOffset(num5 + 8, contour.TotalValue);
		val.SetUInt32FromOffset(num5 + 16, (uint)(contour.TotalDuration.Units * 8));
		val.SetUInt16FromOffset(num5 + 20, Convert.ToUInt16(contourType, CultureInfo.InvariantCulture));
		val.SetUInt32FromOffset(num5 + 22, 0u);
		num5 = num2;
		uint num6 = 0u;
		for (int i = 0; i < num4; i++)
		{
			val.SetDoubleFromOffset(num5, ((Int64Contour)contour).Segment(i).CumulativeValue);
			val.SetDoubleFromOffset(num5 + 8, ((Int64Contour)contour).Segment(i).Load);
			val.SetUInt32FromOffset(num5 + 16, 0u);
			val.SetUInt32FromOffset(num5 + 20, 0u);
			num6 += (uint)((Int64Contour)contour).Segment(i).Duration.Units;
			val.SetUInt32FromOffset(num5 + 24, num6 * 8);
			num5 += num;
		}
		return val;
	}

	public static ByteArray SetActualExceptionsContour(ContourExceptions actualExceptions)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (actualExceptions == null || actualExceptions.NumExceptions == 0)
		{
			return null;
		}
		int num = 8;
		ushort num2 = 16;
		ushort num3 = 4;
		ushort num4 = (ushort)actualExceptions.NumExceptions;
		ByteArray val = new ByteArray(num2 + num * num4);
		int num5 = 0;
		val.SetUInt16FromOffset(num5, num4);
		val.SetUInt16FromOffset(num5 + 2, num3);
		val.SetUInt16FromOffset(num5 + 4, num2);
		num5 = 8;
		val.SetUInt32FromOffset(num5, 0u);
		num5 = num2;
		for (int i = 0; i < num4; i++)
		{
			uint num6 = GeneralConvert.WinProjDateFromDateTime(actualExceptions.ExceptionArray[i].dtStart);
			uint num7 = GeneralConvert.WinProjDateFromDateTime(actualExceptions.ExceptionArray[i].dtFinish);
			val.SetUInt32FromOffset(num5, num6);
			val.SetUInt32FromOffset(num5 + 4, num7);
			num5 += num;
		}
		return val;
	}

	public static uint GetDateFromDayType(DayType dayType)
	{
		uint num = dayType.DayVal + 1;
		return num << 16;
	}
}
