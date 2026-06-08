using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class HttpStreamByteRangeSet : IEnumerable<HttpStreamByteRange>, IEnumerable
{
	private List<HttpStreamByteRange> m_ranges;

	public int Count => m_ranges.Count;

	public HttpStreamByteRangeSet()
	{
		m_ranges = new List<HttpStreamByteRange>();
	}

	public bool ApplyStreamLength(long contentLength)
	{
		foreach (HttpStreamByteRange range in m_ranges)
		{
			if (!range.ApplyStreamLength(contentLength))
			{
				return false;
			}
		}
		return true;
	}

	public bool Parse(string rangeStr)
	{
		string[] array = rangeStr.Split('=');
		string.Compare("bytes", array[0].Trim(), ignoreCase: true);
		rangeStr = array[1];
		string[] array2 = rangeStr.Split(',');
		string[] array3 = array2;
		foreach (string text in array3)
		{
			string text2 = text.Trim();
			HttpStreamByteRange httpStreamByteRange = new HttpStreamByteRange();
			if (text2[0] == '-')
			{
				httpStreamByteRange.Min = long.MaxValue;
				if (!long.TryParse(text2.Substring(1), out var result))
				{
					ULS.SendTraceTag(18468954u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", text2.Substring(1), rangeStr);
					return false;
				}
				httpStreamByteRange.Max = result;
			}
			else if (text2[text2.Length - 1] == '-')
			{
				if (!long.TryParse(text2.Substring(0, text2.Length - 1), out var result2))
				{
					ULS.SendTraceTag(18468955u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", text2.Substring(0, text2.Length - 1), rangeStr);
					return false;
				}
				httpStreamByteRange.Min = result2;
				httpStreamByteRange.Max = long.MaxValue;
			}
			else
			{
				int num = text2.IndexOf('-');
				if (num == -1)
				{
					ULS.SendTraceTag(18468956u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : '-' is needed to separate byte values in range[{0}] from header [{1}]", text2, rangeStr);
					return false;
				}
				if (!long.TryParse(text2.Substring(0, num), out var result3))
				{
					ULS.SendTraceTag(18468957u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", text2.Substring(0, num), rangeStr);
					return false;
				}
				httpStreamByteRange.Min = result3;
				if (!long.TryParse(text2.Substring(num + 1), out var result4))
				{
					ULS.SendTraceTag(18468958u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "HttpStreamByteRangeSet::Parse : invalid byte value [{0}] in range header [{1}]", text2.Substring(num + 1), rangeStr);
					return false;
				}
				httpStreamByteRange.Max = result4;
			}
			m_ranges.Add(httpStreamByteRange);
		}
		return true;
	}

	public HttpStreamByteRange GetFirst()
	{
		return m_ranges[0];
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<HttpStreamByteRange> GetEnumerator()
	{
		return m_ranges.GetEnumerator();
	}

	public long Length()
	{
		long num = 0L;
		foreach (HttpStreamByteRange range in m_ranges)
		{
			num += range.Length();
		}
		return num;
	}
}
