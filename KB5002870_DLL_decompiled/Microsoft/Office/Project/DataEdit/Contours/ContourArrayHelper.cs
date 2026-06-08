using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Contours;

internal class ContourArrayHelper
{
	private ContourArrayHelper()
	{
	}

	public static void InsertEmptyElement(Array originalArray, int index, Array newArray)
	{
		int num = originalArray?.Length ?? 0;
		if (index < 0 || index > num)
		{
			throw new ArgumentOutOfRangeException("segment index out of range.");
		}
		if (num > 0)
		{
			if (index > 0)
			{
				Array.Copy(originalArray, 0, newArray, 0, index);
			}
			if (index < originalArray.Length)
			{
				Array.Copy(originalArray, index, newArray, index + 1, originalArray.Length - index);
			}
		}
	}

	public static void RemoveElements(Array originalArray, Array newArray, int start, int end)
	{
		if (start < 0 || originalArray == null || end >= originalArray.Length || start > end)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (newArray.Length > 0)
		{
			if (start > 0)
			{
				Array.Copy(originalArray, 0, newArray, 0, start);
			}
			if (end < originalArray.Length - 1)
			{
				Array.Copy(originalArray, end + 1, newArray, start, originalArray.Length - 1 - end);
			}
		}
	}

	public static int FindSegmentAfter(ContourInterface contour, RelTime time)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = contour.SegmentCount;
		while (num2 - num > 11)
		{
			int num3 = (num2 + num) / 2;
			if (time < contour.SegmentInterface(num3 - 1).SegStart)
			{
				num2 = num3;
			}
			else
			{
				num = num3;
			}
		}
		for (int i = num; i < num2; i++)
		{
			if (time < contour.SegmentInterface(i).SegStart)
			{
				return i;
			}
		}
		return -1;
	}

	public static int FindSegment(ContourInterface contour, RelTime time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int num = FindSegmentAfter(contour, time);
		switch (num)
		{
		case -1:
		{
			int segmentCount = contour.SegmentCount;
			if (segmentCount > 0)
			{
				ContourSegmentInterface val = contour.SegmentInterface(segmentCount - 1);
				RelTime segEnd = val.SegEnd;
				if (time < segEnd || (time == segEnd && val.SegEnd - val.SegStart == RelTime.op_Implicit(0)))
				{
					num = segmentCount - 1;
				}
			}
			if (num == -1)
			{
				num = segmentCount;
			}
			break;
		}
		default:
			num--;
			break;
		case 0:
			break;
		}
		return num;
	}
}
