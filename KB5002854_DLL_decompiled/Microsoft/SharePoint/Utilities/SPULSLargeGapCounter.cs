using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPULSLargeGapCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	private string m_LargestGapStartTag;

	private string m_LargestGapEndTag;

	private long m_LargestGapTimeinMS;

	public string LargestGapStartTag
	{
		get
		{
			return m_LargestGapStartTag;
		}
		set
		{
			m_LargestGapStartTag = value;
		}
	}

	public string LargestGapEndTag
	{
		get
		{
			return m_LargestGapEndTag;
		}
		set
		{
			m_LargestGapEndTag = value;
		}
	}

	public long LargestGapTime
	{
		get
		{
			return m_LargestGapTimeinMS;
		}
		set
		{
			m_LargestGapTimeinMS = value;
		}
	}

	string ISPPerformanceMonitor.Name => "ULS Large Gap";

	string ISPPerformanceMonitor.Description => "ULS Large Gap Counters";

	object ISPPerformanceMonitor.Value => null;

	bool ISPPerformanceMonitor.ValueIsExcessive => false;

	void IDisposable.Dispose()
	{
	}

	string ISPPerformanceMonitor.RenderValueForWeb()
	{
		return "";
	}

	public void UpdateFromContext()
	{
		Tuple<uint, uint, long> longestGapFromContext = ULS.GetLongestGapFromContext();
		if (longestGapFromContext.Item1 != 0)
		{
			m_LargestGapStartTag = TaggingUtilities.GetTagFromiTag(longestGapFromContext.Item1);
		}
		if (longestGapFromContext.Item2 != 0)
		{
			m_LargestGapEndTag = TaggingUtilities.GetTagFromiTag(longestGapFromContext.Item2);
		}
		m_LargestGapTimeinMS = longestGapFromContext.Item3;
	}
}
