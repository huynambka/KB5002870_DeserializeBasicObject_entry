using System;
using System.Collections;
using System.Data;

namespace Microsoft.Office.Project.Server.Library;

public class StatusFreq
{
	private SrFrequency[] freqList;

	private StatusFreq()
	{
	}

	public StatusFreq(DataRow[] dr)
	{
		StatusFreqConstructor(dr);
	}

	public StatusFreq(DataTable dt)
	{
		StatusFreqConstructor(dt?.Select());
	}

	private void StatusFreqConstructor(DataRow[] dr)
	{
		if (dr == null || dr.Length == 0)
		{
			throw new ArgumentException("Empty rowset");
		}
		freqList = new SrFrequency[dr.Length];
		for (int i = 0; i < dr.Length; i++)
		{
			freqList[i] = SrFrequency.NewFrequency(dr[i]);
		}
	}

	public SrPeriod GetPeriodForDate(DateTime date)
	{
		SrFrequency frequencyForDate = GetFrequencyForDate(date);
		return frequencyForDate.GetPeriodForDate(date);
	}

	public ArrayList GetAllPeriods()
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		int num2 = 0;
		SrPeriod srPeriod = freqList[0].FirstPeriod;
		while (num2 < 12)
		{
			arrayList.Add(srPeriod);
			if (srPeriod.Start > DateTime.Today)
			{
				num2++;
			}
			if (num < freqList.Length - 1 && srPeriod.End.AddDays(1.0) >= freqList[num + 1].StartDate)
			{
				num++;
				srPeriod = freqList[num].FirstPeriod;
			}
			else
			{
				srPeriod = freqList[num].GetNextPeriod(srPeriod);
			}
		}
		return arrayList;
	}

	public ArrayList GetPeriodsForDateSpan(DateTime start, DateTime end)
	{
		ArrayList arrayList = new ArrayList();
		int num = GetFrequencyIndexForDate(start);
		SrPeriod srPeriod = freqList[num].FirstPeriod;
		while (srPeriod.Start <= end)
		{
			if (srPeriod.End >= start)
			{
				arrayList.Add(srPeriod);
			}
			if (num < freqList.Length - 1 && srPeriod.End.AddDays(1.0) >= freqList[num + 1].StartDate)
			{
				num++;
			}
			srPeriod = freqList[num].GetNextPeriod(srPeriod);
		}
		return arrayList;
	}

	public SrPeriod GetNextPeriod(SrPeriod period)
	{
		SrFrequency frequencyForDate = GetFrequencyForDate(period.End.AddDays(1.0));
		return frequencyForDate.GetNextPeriod(period);
	}

	private SrFrequency GetFrequencyForDate(DateTime date)
	{
		return freqList[GetFrequencyIndexForDate(date)];
	}

	private int GetFrequencyIndexForDate(DateTime date)
	{
		int num = freqList.Length - 1;
		while (num >= 0 && !(freqList[num].StartDate <= date))
		{
			num--;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}
}
