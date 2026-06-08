using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002061 RID: 8289
	internal class SPIntervalSet
	{
		// Token: 0x0601461D RID: 83485 RVA: 0x007E260C File Offset: 0x007E080C
		internal SPIntervalSet()
		{
			this.m_lOffsets = new List<long>();
		}

		// Token: 0x0601461E RID: 83486 RVA: 0x007E2620 File Offset: 0x007E0820
		internal void AddInterval(SPInterval i)
		{
			if (i.IsEmpty)
			{
				return;
			}
			SPIntervalSet.SPIntervalSetSearchResult spintervalSetSearchResult = new SPIntervalSet.SPIntervalSetSearchResult(this.m_lOffsets, i.OffsetLeft);
			long num;
			int num2;
			if (spintervalSetSearchResult.IsOutsideInterval)
			{
				num = i.OffsetLeft;
				num2 = spintervalSetSearchResult.IndexOfFirstEndpointStrictlyGreater;
			}
			else
			{
				if (spintervalSetSearchResult.IsLeftEndpoint)
				{
					num2 = spintervalSetSearchResult.IndexOfFirstEndpointNotLessThan;
				}
				else
				{
					num2 = spintervalSetSearchResult.IndexOfLastEndpointStrictlyLess;
				}
				num = this.m_lOffsets[num2];
			}
			SPIntervalSet.SPIntervalSetSearchResult spintervalSetSearchResult2 = new SPIntervalSet.SPIntervalSetSearchResult(this.m_lOffsets, i.OffsetRight, num2, this.m_lOffsets.Count - num2);
			long num3;
			int num4;
			if (spintervalSetSearchResult2.IsOutsideInterval || spintervalSetSearchResult2.IsRightEndpoint)
			{
				num3 = i.OffsetRight;
				num4 = spintervalSetSearchResult2.IndexOfFirstEndpointStrictlyGreater;
			}
			else
			{
				int indexOfFirstEndpointStrictlyGreater = spintervalSetSearchResult2.IndexOfFirstEndpointStrictlyGreater;
				num3 = this.m_lOffsets[indexOfFirstEndpointStrictlyGreater];
				num4 = indexOfFirstEndpointStrictlyGreater + 1;
			}
			if (num4 == num2)
			{
				long[] array = new long[] { num, num3 };
				this.m_lOffsets.InsertRange(num2, array);
				return;
			}
			this.m_lOffsets[num2] = num;
			num2++;
			this.m_lOffsets[num2] = num3;
			num2++;
			this.m_lOffsets.RemoveRange(num2, num4 - num2);
		}

		// Token: 0x0601461F RID: 83487 RVA: 0x007E274C File Offset: 0x007E094C
		internal SPInterval FindFirstUnsetInterval(SPInterval i)
		{
			long num = i.OffsetLeft;
			long num2 = i.OffsetRight;
			SPIntervalSet.SPIntervalSetSearchResult spintervalSetSearchResult = new SPIntervalSet.SPIntervalSetSearchResult(this.m_lOffsets, num);
			int num3;
			if (spintervalSetSearchResult.IsLeftEndpoint || spintervalSetSearchResult.IsInsideInterval)
			{
				int indexOfFirstEndpointStrictlyGreater = spintervalSetSearchResult.IndexOfFirstEndpointStrictlyGreater;
				num = this.m_lOffsets[indexOfFirstEndpointStrictlyGreater];
				num3 = indexOfFirstEndpointStrictlyGreater + 1;
			}
			else
			{
				num3 = spintervalSetSearchResult.IndexOfFirstEndpointStrictlyGreater;
			}
			if (num3 < this.m_lOffsets.Count && num2 > this.m_lOffsets[num3])
			{
				num2 = this.m_lOffsets[num3];
			}
			else if (num2 < num)
			{
				num2 = num;
			}
			return SPInterval.FromEndpoints(num, num2);
		}

		// Token: 0x06014620 RID: 83488 RVA: 0x007E27E8 File Offset: 0x007E09E8
		internal SPIntervalSet Clone()
		{
			SPIntervalSet spintervalSet = new SPIntervalSet();
			spintervalSet.m_lOffsets.Clear();
			spintervalSet.m_lOffsets.AddRange(this.m_lOffsets);
			return spintervalSet;
		}

		// Token: 0x06014621 RID: 83489 RVA: 0x007E2818 File Offset: 0x007E0A18
		[Conditional("DEBUG")]
		internal void AssertWellFormed()
		{
			if (this.m_lOffsets.Count > 0)
			{
				long num = this.m_lOffsets[0];
				for (int i = 1; i < this.m_lOffsets.Count; i++)
				{
					long num2 = this.m_lOffsets[i];
				}
			}
		}

		// Token: 0x0400D545 RID: 54597
		private List<long> m_lOffsets;

		// Token: 0x02002062 RID: 8290
		private struct SPIntervalSetSearchResult
		{
			// Token: 0x06014622 RID: 83490 RVA: 0x007E2863 File Offset: 0x007E0A63
			internal SPIntervalSetSearchResult(List<long> list, long searchValue)
			{
				this = new SPIntervalSet.SPIntervalSetSearchResult(list, searchValue, 0, list.Count);
			}

			// Token: 0x06014623 RID: 83491 RVA: 0x007E2874 File Offset: 0x007E0A74
			internal SPIntervalSetSearchResult(List<long> list, long searchValue, int indexFirst, int indexLimit)
			{
				this.m_index = list.BinarySearch(indexFirst, indexLimit, searchValue, null);
			}

			// Token: 0x170061C2 RID: 25026
			// (get) Token: 0x06014624 RID: 83492 RVA: 0x007E2887 File Offset: 0x007E0A87
			internal bool IsEndpoint
			{
				get
				{
					return this.m_index >= 0;
				}
			}

			// Token: 0x170061C3 RID: 25027
			// (get) Token: 0x06014625 RID: 83493 RVA: 0x007E2895 File Offset: 0x007E0A95
			internal bool IsLeftEndpoint
			{
				get
				{
					return (this.m_index & 134217729) == 0;
				}
			}

			// Token: 0x170061C4 RID: 25028
			// (get) Token: 0x06014626 RID: 83494 RVA: 0x007E28A6 File Offset: 0x007E0AA6
			internal bool IsRightEndpoint
			{
				get
				{
					return (this.m_index & 134217729) == 1;
				}
			}

			// Token: 0x170061C5 RID: 25029
			// (get) Token: 0x06014627 RID: 83495 RVA: 0x007E28B7 File Offset: 0x007E0AB7
			internal bool IsInsideInterval
			{
				get
				{
					return (this.m_index & 134217729) == 134217728;
				}
			}

			// Token: 0x170061C6 RID: 25030
			// (get) Token: 0x06014628 RID: 83496 RVA: 0x007E28CC File Offset: 0x007E0ACC
			internal bool IsOutsideInterval
			{
				get
				{
					return (this.m_index & 134217729) == 134217729;
				}
			}

			// Token: 0x170061C7 RID: 25031
			// (get) Token: 0x06014629 RID: 83497 RVA: 0x007E28E1 File Offset: 0x007E0AE1
			internal int IndexOfFirstEndpointStrictlyGreater
			{
				get
				{
					if (this.IsEndpoint)
					{
						return this.m_index + 1;
					}
					return ~this.m_index;
				}
			}

			// Token: 0x170061C8 RID: 25032
			// (get) Token: 0x0601462A RID: 83498 RVA: 0x007E28FB File Offset: 0x007E0AFB
			internal int IndexOfLastEndpointStrictlyLess
			{
				get
				{
					if (this.IsEndpoint)
					{
						return this.m_index - 1;
					}
					return ~this.m_index - 1;
				}
			}

			// Token: 0x170061C9 RID: 25033
			// (get) Token: 0x0601462B RID: 83499 RVA: 0x007E2917 File Offset: 0x007E0B17
			internal int IndexOfFirstEndpointNotLessThan
			{
				get
				{
					if (this.IsEndpoint)
					{
						return this.m_index;
					}
					return ~this.m_index;
				}
			}

			// Token: 0x0400D546 RID: 54598
			private const int c_indexLeftEndpoint = 0;

			// Token: 0x0400D547 RID: 54599
			private const int c_indexRightEndpoint = 1;

			// Token: 0x0400D548 RID: 54600
			private const int c_indexInside = 134217728;

			// Token: 0x0400D549 RID: 54601
			private const int c_indexOutside = 134217729;

			// Token: 0x0400D54A RID: 54602
			private const int c_indexMask = 134217729;

			// Token: 0x0400D54B RID: 54603
			private int m_index;
		}
	}
}
