using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPScaleOutDataRange
{
	public byte[] RangeStart { get; private set; }

	public byte[] RangeEnd { get; private set; }

	public byte[] LowerSubRangePoint { get; private set; }

	public SPScaleOutDatabaseSubRangeMode LowerSubRangeMode { get; private set; }

	public byte[] UpperSubRangePoint { get; private set; }

	public SPScaleOutDatabaseSubRangeMode UpperSubRangeMode { get; private set; }

	internal SPScaleOutDataRange(byte[] rangeStart, byte[] rangeEnd, byte[] lowerSubRangePoint, SPScaleOutDatabaseSubRangeMode lowerSubRangeMode, byte[] upperSubRangePoint, SPScaleOutDatabaseSubRangeMode upperSubRangeMode)
	{
		RangeStart = rangeStart;
		RangeEnd = rangeEnd;
		LowerSubRangePoint = lowerSubRangePoint;
		LowerSubRangeMode = lowerSubRangeMode;
		UpperSubRangePoint = upperSubRangePoint;
		UpperSubRangeMode = upperSubRangeMode;
	}

	internal void TrimStaleSubRanges()
	{
		if (LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing)
		{
			RangeStart = LowerSubRangePoint;
			LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			LowerSubRangePoint = null;
		}
		if (UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing)
		{
			RangeEnd = UpperSubRangePoint;
			UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			UpperSubRangePoint = null;
		}
	}

	internal SPScaleOutDataRange TrimInnerSubRange(byte[] innerSubRangeStart, byte[] innerSubRangeEnd)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if ((SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeStart, RangeStart) < 0 && SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeStart, RangeEnd) >= 0) || (SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeEnd, RangeStart) < 0 && SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeEnd, RangeEnd) >= 0))
		{
			throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"));
		}
		SPScaleOutDataRange sPScaleOutDataRange = Clone();
		TrimSubRange(innerSubRangeStart, upper: true);
		sPScaleOutDataRange.TrimSubRange(innerSubRangeEnd, upper: false);
		return sPScaleOutDataRange;
	}

	internal void TrimSubRange(byte[] subRangePoint, bool upper)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing || UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing)
		{
			throw new SPException(StringResourceManager.GetString("ScaleOutDatabaseMappingsInconsistency"));
		}
		if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, RangeStart) < 0)
		{
			if (upper)
			{
				RangeEnd = RangeStart;
				LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				LowerSubRangePoint = null;
				UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				UpperSubRangePoint = null;
			}
		}
		else if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, RangeEnd) >= 0)
		{
			if (!upper)
			{
				RangeStart = RangeEnd;
				LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				LowerSubRangePoint = null;
				UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				UpperSubRangePoint = null;
			}
		}
		else if (upper)
		{
			if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, UpperSubRangePoint) <= 0)
			{
				UpperSubRangePoint = null;
				UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			}
			if (LowerSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite && SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, LowerSubRangePoint) < 0)
			{
				LowerSubRangePoint = null;
				UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			}
			RangeEnd = subRangePoint;
		}
		else
		{
			if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, LowerSubRangePoint) >= 0)
			{
				LowerSubRangePoint = null;
				LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			}
			if (UpperSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite && SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, UpperSubRangePoint) > 0)
			{
				UpperSubRangePoint = null;
				UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
			}
			RangeStart = subRangePoint;
		}
	}

	internal string ToLogString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Range Start: {0}, Range End: {1}, Lower Sub-Range Mode: {2}, Lower Sub-Range Point {3}, Upper Sub-Range Mode: {4}, Upper Sub-Range Point: {5}", GetRangePointString(RangeStart), GetRangePointString(RangeEnd), LowerSubRangeMode.ToString(), GetRangePointString(LowerSubRangePoint), UpperSubRangeMode.ToString(), GetRangePointString(UpperSubRangePoint));
	}

	private SPScaleOutDataRange Clone()
	{
		return new SPScaleOutDataRange(RangeStart, RangeEnd, LowerSubRangePoint, LowerSubRangeMode, UpperSubRangePoint, UpperSubRangeMode);
	}

	private static string GetRangePointString(byte[] rangePoint)
	{
		if (rangePoint != null)
		{
			return BitConverter.ToString(rangePoint);
		}
		return "NULL";
	}
}
