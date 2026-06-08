using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002060 RID: 8288
	internal class SPInterval
	{
		// Token: 0x06014613 RID: 83475 RVA: 0x007E2581 File Offset: 0x007E0781
		private SPInterval(long offsetLeft, long offsetRight)
		{
			this.m_offsetLeft = offsetLeft;
			this.m_offsetRight = offsetRight;
		}

		// Token: 0x06014614 RID: 83476 RVA: 0x007E2597 File Offset: 0x007E0797
		internal static SPInterval FromOffsetCount(long offset, long count)
		{
			return new SPInterval(offset, offset + count);
		}

		// Token: 0x06014615 RID: 83477 RVA: 0x007E25A2 File Offset: 0x007E07A2
		internal static SPInterval FromEndpoints(long offsetLeft, long offsetRight)
		{
			return new SPInterval(offsetLeft, offsetRight);
		}

		// Token: 0x06014616 RID: 83478 RVA: 0x007E25AB File Offset: 0x007E07AB
		internal static SPInterval EmptyAtPoint(long offset)
		{
			return SPInterval.FromEndpoints(offset, offset);
		}

		// Token: 0x170061BD RID: 25021
		// (get) Token: 0x06014617 RID: 83479 RVA: 0x007E25B4 File Offset: 0x007E07B4
		internal static SPInterval EmptyAtOrigin
		{
			get
			{
				return SPInterval.EmptyAtPoint(0L);
			}
		}

		// Token: 0x170061BE RID: 25022
		// (get) Token: 0x06014618 RID: 83480 RVA: 0x007E25BD File Offset: 0x007E07BD
		internal long OffsetLeft
		{
			get
			{
				return this.m_offsetLeft;
			}
		}

		// Token: 0x170061BF RID: 25023
		// (get) Token: 0x06014619 RID: 83481 RVA: 0x007E25C5 File Offset: 0x007E07C5
		internal long OffsetRight
		{
			get
			{
				return this.m_offsetRight;
			}
		}

		// Token: 0x170061C0 RID: 25024
		// (get) Token: 0x0601461A RID: 83482 RVA: 0x007E25CD File Offset: 0x007E07CD
		internal long Count
		{
			get
			{
				return this.m_offsetRight - this.m_offsetLeft;
			}
		}

		// Token: 0x170061C1 RID: 25025
		// (get) Token: 0x0601461B RID: 83483 RVA: 0x007E25DC File Offset: 0x007E07DC
		internal bool IsEmpty
		{
			get
			{
				return this.m_offsetLeft == this.m_offsetRight;
			}
		}

		// Token: 0x0601461C RID: 83484 RVA: 0x007E25EC File Offset: 0x007E07EC
		internal bool Intersects(SPInterval other)
		{
			return this.OffsetLeft < other.OffsetRight && other.OffsetLeft < this.OffsetRight;
		}

		// Token: 0x0400D543 RID: 54595
		private long m_offsetLeft;

		// Token: 0x0400D544 RID: 54596
		private long m_offsetRight;
	}
}
