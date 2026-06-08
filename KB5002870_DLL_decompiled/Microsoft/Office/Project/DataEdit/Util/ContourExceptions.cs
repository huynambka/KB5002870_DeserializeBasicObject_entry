using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Util;

[Serializable]
internal class ContourExceptions : ICloneable
{
	private SimpleDateTimeException[] rgExceptions;

	public SimpleDateTimeException[] ExceptionArray
	{
		get
		{
			return rgExceptions;
		}
		set
		{
			rgExceptions = value;
		}
	}

	public int NumExceptions
	{
		get
		{
			if (rgExceptions != null)
			{
				return rgExceptions.Length;
			}
			return 0;
		}
	}

	public ContourExceptions()
	{
	}

	public ContourExceptions(SimpleDateTimeException[] calExcept)
	{
		rgExceptions = calExcept;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public ContourExceptions Clone()
	{
		ContourExceptions contourExceptions = new ContourExceptions();
		contourExceptions.CopyFrom(this);
		return contourExceptions;
	}

	public void CopyFrom(ContourExceptions exceptSrc)
	{
		rgExceptions = (SimpleDateTimeException[])(object)new SimpleDateTimeException[exceptSrc.NumExceptions];
		for (int i = 0; i < exceptSrc.NumExceptions; i++)
		{
			rgExceptions[i] = exceptSrc.rgExceptions[i].Clone();
		}
	}

	public void ClearExcepions()
	{
		rgExceptions = (SimpleDateTimeException[])(object)new SimpleDateTimeException[0];
	}

	public void RemoveSegments(int start, int end)
	{
		int num = end - start + 1;
		if (num > NumExceptions)
		{
			throw new ArgumentOutOfRangeException();
		}
		SimpleDateTimeException[] newArray = (SimpleDateTimeException[])(object)new SimpleDateTimeException[NumExceptions - num];
		ContourArrayHelper.RemoveElements(rgExceptions, newArray, start, end);
		rgExceptions = newArray;
	}

	public void InsertSegment(SimpleDateTimeException calException, int index)
	{
		SimpleDateTimeException[] array = (SimpleDateTimeException[])(object)new SimpleDateTimeException[NumExceptions + 1];
		ContourArrayHelper.InsertEmptyElement(rgExceptions, index, array);
		array[index] = calException;
		rgExceptions = array;
	}

	public void AddException(DateTime addStart, DateTime addFinish)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		int num = FindExceptionAtOrBefore(addFinish);
		if (num < 0)
		{
			SimpleDateTimeException calException = new SimpleDateTimeException(addStart, addFinish);
			InsertSegment(calException, 0);
			return;
		}
		if (addStart > rgExceptions[num].dtFinish)
		{
			SimpleDateTimeException calException2 = new SimpleDateTimeException(addStart, addFinish);
			InsertSegment(calException2, num + 1);
			return;
		}
		int num2 = FindExceptionIndexAtOrAfter(addStart);
		SimpleDateTimeException ex = rgExceptions[num];
		if (addStart < ex.dtStart)
		{
			ex.dtStart = addStart;
		}
		if (addFinish > ex.dtFinish)
		{
			ex.dtFinish = addFinish;
		}
		if (num2 != -1 && num2 < num)
		{
			RemoveSegments(num2, num - 1);
		}
	}

	public void RemoveExceptionsBetween(DateTime removeStart, DateTime removeFinish)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		int num = FindExceptionAtOrBefore(removeFinish);
		if (num == -1)
		{
			return;
		}
		int num2 = FindExceptionIndexAtOrAfter(removeStart);
		if (num2 == -1)
		{
			return;
		}
		if (num2 == num && rgExceptions[num2].dtStart < removeStart && rgExceptions[num2].dtFinish > removeFinish)
		{
			SimpleDateTimeException calException = new SimpleDateTimeException(removeFinish, rgExceptions[num2].dtFinish);
			rgExceptions[num].dtFinish = removeStart;
			InsertSegment(calException, num2 + 1);
			return;
		}
		if (rgExceptions[num2].dtStart < removeStart && rgExceptions[num2].dtFinish >= removeStart)
		{
			rgExceptions[num2].dtFinish = removeStart;
			num2++;
		}
		if (rgExceptions[num].dtFinish > removeFinish && rgExceptions[num].dtStart <= removeFinish)
		{
			rgExceptions[num].dtStart = removeFinish;
			num--;
		}
		if (num2 <= num)
		{
			RemoveSegments(num2, num);
		}
	}

	internal List<SimpleDateTimeException> FindExceptionsBetween(DateTime start, DateTime finish)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		List<SimpleDateTimeException> list = new List<SimpleDateTimeException>();
		int num = FindExceptionAtOrBefore(finish);
		if (num == -1)
		{
			return list;
		}
		int num2 = FindExceptionIndexAtOrAfter(start);
		if (num2 == -1)
		{
			return list;
		}
		if (num2 == num && rgExceptions[num2].dtStart < start && rgExceptions[num2].dtFinish > finish)
		{
			SimpleDateTimeException item = new SimpleDateTimeException(start, finish);
			list.Add(item);
		}
		else
		{
			SimpleDateTimeException ex = null;
			SimpleDateTimeException ex2 = null;
			List<SimpleDateTimeException> list2 = new List<SimpleDateTimeException>();
			if (rgExceptions[num2].dtStart < start && rgExceptions[num2].dtFinish >= start)
			{
				ex = new SimpleDateTimeException(start, rgExceptions[num2].dtFinish);
				num2++;
			}
			if (rgExceptions[num].dtFinish > finish && rgExceptions[num].dtStart <= finish)
			{
				ex2 = new SimpleDateTimeException(rgExceptions[num].dtStart, finish);
				num--;
			}
			if (num2 <= num)
			{
				for (int i = num2; i <= num; i++)
				{
					SimpleDateTimeException item2 = new SimpleDateTimeException(rgExceptions[i].dtStart, rgExceptions[i].dtFinish);
					list2.Add(item2);
				}
			}
			if (ex != null)
			{
				list.Add(ex);
			}
			if (list2.Count > 0)
			{
				list.AddRange(list2);
			}
			if (ex2 != null)
			{
				list.Add(ex2);
			}
		}
		return list;
	}

	public SimpleDateTimeException FindExceptionAtOrAfter(DateTime dt)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		int num = FindExceptionIndexAtOrAfter(dt);
		if (num == -1 || num >= NumExceptions)
		{
			return null;
		}
		SimpleDateTimeException ex = ExceptionArray[num];
		if (!(dt >= ex.dtStart))
		{
			return new SimpleDateTimeException(ex.dtStart, ex.dtFinish);
		}
		return new SimpleDateTimeException(dt, ex.dtFinish);
	}

	public int FindExceptionIndexAtOrAfter(DateTime dt)
	{
		int num = FindExceptionAtOrBefore(dt);
		if (num == -1)
		{
			num = 0;
		}
		else if (dt >= ExceptionArray[num].dtFinish)
		{
			num++;
		}
		if (num >= NumExceptions)
		{
			num = -1;
		}
		return num;
	}

	public int FindExceptionAt(DateTime dt)
	{
		int num = FindExceptionIndexAtOrAfter(dt);
		if (num != -1 && dt < ExceptionArray[num].dtStart)
		{
			num = -1;
		}
		return num;
	}

	public int FindExceptionAtOrBefore(DateTime dt)
	{
		int num = 0;
		int num2 = NumExceptions - 1;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			if (dt < rgExceptions[num3].dtStart)
			{
				num2 = num3 - 1;
				continue;
			}
			if (dt == rgExceptions[num3].dtStart)
			{
				return num3;
			}
			if (num3 == NumExceptions - 1 || dt < rgExceptions[num3 + 1].dtStart)
			{
				return num3;
			}
			num = num3 + 1;
		}
		return -1;
	}

	internal static RelTime ExceptionWorkTimeBetween(ContourExceptions exceptions, DateTime dtStart, DateTime dtFinish)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = WinConst.s_zero_duration;
		SimpleDateTimeException[] array = null;
		if (exceptions != null)
		{
			array = exceptions.ExceptionArray;
		}
		if (array != null)
		{
			int length = array.GetLength(0);
			TimeSpan timeSpan = new TimeSpan(0L);
			int i = Array.BinarySearch(array, dtStart, null);
			if (i < 0)
			{
				i = ~i;
				if (i > 0)
				{
					i--;
				}
			}
			for (; i < length && array[i].dtStart <= dtFinish; i++)
			{
				if (array[i].dtFinish >= dtStart)
				{
					DateTime dtStart2 = array[i].dtStart;
					DateTime dtFinish2 = array[i].dtFinish;
					dtStart2 = ((dtStart > dtStart2) ? dtStart : dtStart2);
					dtFinish2 = ((dtFinish < dtFinish2) ? dtFinish : dtFinish2);
					timeSpan += dtFinish2 - dtStart2;
				}
			}
			val += new RelTime(timeSpan);
			if (val < RelTime.Zero)
			{
				val = RelTime.Zero;
			}
		}
		return val;
	}

	internal static RelTime CalendarTimeInExceptionTime(DateTime dtStart, DateTime dtFinish, CalendarFunctionality calendar, ContourExceptions exceptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = RelTime.Zero;
		int num = exceptions.FindExceptionIndexAtOrAfter(dtStart);
		for (int i = num; i < exceptions.NumExceptions; i++)
		{
			DateTime dateTime = exceptions.ExceptionArray[i].dtStart;
			DateTime dateTime2 = exceptions.ExceptionArray[i].dtFinish;
			if (dateTime >= dtFinish)
			{
				break;
			}
			if (dateTime2 > dtFinish)
			{
				dateTime2 = dtFinish;
			}
			if (dateTime < dtStart)
			{
				dateTime = dtStart;
			}
			if (!(dateTime >= dateTime2))
			{
				val += calendar.WorkTimeBetween(dateTime, dateTime2);
			}
		}
		return val;
	}

	internal static void AdjustNextStartDateBasedOnExceptions(DateTime dtStart, ref DateTime dtNextStartDate, ContourExceptions exceptions)
	{
		SimpleDateTimeException ex = exceptions.FindExceptionAtOrAfter(dtStart);
		if (ex == null)
		{
			return;
		}
		DateTime dtStart2 = ex.dtStart;
		DateTime dtFinish = ex.dtFinish;
		if (dtStart2 < dtNextStartDate)
		{
			if (dtStart2 < dtStart && dtFinish > dtStart)
			{
				dtNextStartDate = dtStart;
			}
			else
			{
				dtNextStartDate = dtStart2;
			}
		}
	}

	internal static void AdjustPreviousFinishDateBasedOnExceptions(DateTime dtFinish, ref DateTime dtPreviousFinishDate, ContourExceptions exceptions)
	{
		int num = exceptions.FindExceptionAtOrBefore(dtFinish);
		if (num != -1)
		{
			DateTime dtStart = exceptions.ExceptionArray[num].dtStart;
			DateTime dtFinish2 = exceptions.ExceptionArray[num].dtFinish;
			if (dtStart <= dtFinish && dtFinish2 > dtPreviousFinishDate)
			{
				dtPreviousFinishDate = ((dtFinish < dtFinish2) ? dtFinish : dtFinish2);
			}
		}
	}
}
