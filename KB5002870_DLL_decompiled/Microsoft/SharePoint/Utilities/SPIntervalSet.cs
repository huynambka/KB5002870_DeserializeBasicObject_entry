using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPIntervalSet
{
	private struct SPIntervalSetSearchResult
	{
		private const int c_indexLeftEndpoint = 0;

		private const int c_indexRightEndpoint = 1;

		private const int c_indexInside = 134217728;

		private const int c_indexOutside = 134217729;

		private const int c_indexMask = 134217729;

		private int m_index;

		internal bool IsEndpoint => m_index >= 0;

		internal bool IsLeftEndpoint => (m_index & 0x8000001) == 0;

		internal bool IsRightEndpoint => (m_index & 0x8000001) == 1;

		internal bool IsInsideInterval => (m_index & 0x8000001) == 134217728;

		internal bool IsOutsideInterval => (m_index & 0x8000001) == 134217729;

		internal int IndexOfFirstEndpointStrictlyGreater
		{
			get
			{
				if (IsEndpoint)
				{
					return m_index + 1;
				}
				return ~m_index;
			}
		}

		internal int IndexOfLastEndpointStrictlyLess
		{
			get
			{
				if (IsEndpoint)
				{
					return m_index - 1;
				}
				return ~m_index - 1;
			}
		}

		internal int IndexOfFirstEndpointNotLessThan
		{
			get
			{
				if (IsEndpoint)
				{
					return m_index;
				}
				return ~m_index;
			}
		}

		internal SPIntervalSetSearchResult(List<long> list, long searchValue)
			: this(list, searchValue, 0, list.Count)
		{
		}

		internal SPIntervalSetSearchResult(List<long> list, long searchValue, int indexFirst, int indexLimit)
		{
			m_index = list.BinarySearch(indexFirst, indexLimit, searchValue, null);
		}
	}

	private List<long> m_lOffsets;

	internal SPIntervalSet()
	{
		m_lOffsets = new List<long>();
	}

	internal void AddInterval(SPInterval i)
	{
		if (!i.IsEmpty)
		{
			SPIntervalSetSearchResult sPIntervalSetSearchResult = new SPIntervalSetSearchResult(m_lOffsets, i.OffsetLeft);
			long num;
			int num2;
			if (sPIntervalSetSearchResult.IsOutsideInterval)
			{
				num = i.OffsetLeft;
				num2 = sPIntervalSetSearchResult.IndexOfFirstEndpointStrictlyGreater;
			}
			else
			{
				num2 = ((!sPIntervalSetSearchResult.IsLeftEndpoint) ? sPIntervalSetSearchResult.IndexOfLastEndpointStrictlyLess : sPIntervalSetSearchResult.IndexOfFirstEndpointNotLessThan);
				num = m_lOffsets[num2];
			}
			SPIntervalSetSearchResult sPIntervalSetSearchResult2 = new SPIntervalSetSearchResult(m_lOffsets, i.OffsetRight, num2, m_lOffsets.Count - num2);
			long num3;
			int num4;
			if (sPIntervalSetSearchResult2.IsOutsideInterval || sPIntervalSetSearchResult2.IsRightEndpoint)
			{
				num3 = i.OffsetRight;
				num4 = sPIntervalSetSearchResult2.IndexOfFirstEndpointStrictlyGreater;
			}
			else
			{
				int indexOfFirstEndpointStrictlyGreater = sPIntervalSetSearchResult2.IndexOfFirstEndpointStrictlyGreater;
				num3 = m_lOffsets[indexOfFirstEndpointStrictlyGreater];
				num4 = indexOfFirstEndpointStrictlyGreater + 1;
			}
			if (num4 == num2)
			{
				long[] collection = new long[2] { num, num3 };
				m_lOffsets.InsertRange(num2, collection);
			}
			else
			{
				m_lOffsets[num2] = num;
				num2++;
				m_lOffsets[num2] = num3;
				num2++;
				m_lOffsets.RemoveRange(num2, num4 - num2);
			}
		}
	}

	internal SPInterval FindFirstUnsetInterval(SPInterval i)
	{
		long num = i.OffsetLeft;
		long num2 = i.OffsetRight;
		SPIntervalSetSearchResult sPIntervalSetSearchResult = new SPIntervalSetSearchResult(m_lOffsets, num);
		int num3 = 0;
		if (sPIntervalSetSearchResult.IsLeftEndpoint || sPIntervalSetSearchResult.IsInsideInterval)
		{
			int indexOfFirstEndpointStrictlyGreater = sPIntervalSetSearchResult.IndexOfFirstEndpointStrictlyGreater;
			num = m_lOffsets[indexOfFirstEndpointStrictlyGreater];
			num3 = indexOfFirstEndpointStrictlyGreater + 1;
		}
		else
		{
			num3 = sPIntervalSetSearchResult.IndexOfFirstEndpointStrictlyGreater;
		}
		if (num3 < m_lOffsets.Count && num2 > m_lOffsets[num3])
		{
			num2 = m_lOffsets[num3];
		}
		else if (num2 < num)
		{
			num2 = num;
		}
		return SPInterval.FromEndpoints(num, num2);
	}

	internal SPIntervalSet Clone()
	{
		SPIntervalSet sPIntervalSet = new SPIntervalSet();
		sPIntervalSet.m_lOffsets.Clear();
		sPIntervalSet.m_lOffsets.AddRange(m_lOffsets);
		return sPIntervalSet;
	}

	[Conditional("DEBUG")]
	internal void AssertWellFormed()
	{
		if (m_lOffsets.Count > 0)
		{
			_ = m_lOffsets[0];
			for (int i = 1; i < m_lOffsets.Count; i++)
			{
				_ = m_lOffsets[i];
			}
		}
	}
}
