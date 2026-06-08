using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02003558 RID: 13656
	internal class ArrayRange
	{
		// Token: 0x0601FC8F RID: 130191 RVA: 0x00B02094 File Offset: 0x00B00294
		public ArrayRange(int startIndex, int endIndex)
		{
			this._start = startIndex;
			this._end = endIndex;
		}

		// Token: 0x1700A34D RID: 41805
		// (get) Token: 0x0601FC90 RID: 130192 RVA: 0x00B020AA File Offset: 0x00B002AA
		public int Start
		{
			get
			{
				return this._start;
			}
		}

		// Token: 0x1700A34E RID: 41806
		// (get) Token: 0x0601FC91 RID: 130193 RVA: 0x00B020B2 File Offset: 0x00B002B2
		public int End
		{
			get
			{
				return this._end;
			}
		}

		// Token: 0x0601FC92 RID: 130194 RVA: 0x00B020BA File Offset: 0x00B002BA
		public ArrayRange CreateRange(bool isLessThan, int newHealthScore, int oldHealthScore)
		{
			if (isLessThan)
			{
				return new ArrayRange(oldHealthScore + 1, newHealthScore);
			}
			return new ArrayRange(newHealthScore + 1, oldHealthScore);
		}

		// Token: 0x04019F62 RID: 106338
		private int _start;

		// Token: 0x04019F63 RID: 106339
		private int _end;
	}
}
