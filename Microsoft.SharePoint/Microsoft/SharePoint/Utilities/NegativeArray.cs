using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200214D RID: 8525
	internal class NegativeArray
	{
		// Token: 0x17006414 RID: 25620
		// (get) Token: 0x06014DCB RID: 85451 RVA: 0x00809F5A File Offset: 0x0080815A
		public int MaxIndex
		{
			get
			{
				return this.positive.Length - 1;
			}
		}

		// Token: 0x17006415 RID: 25621
		public int this[int index]
		{
			get
			{
				if (index >= 0 && index <= this.MaxIndex)
				{
					return this.positive[index];
				}
				if (index >= -this.MaxIndex)
				{
					return this.negative[-index - 1];
				}
				throw new ArgumentOutOfRangeException();
			}
			set
			{
				if (index >= 0 && index <= this.MaxIndex)
				{
					this.positive[index] = value;
					return;
				}
				if (index >= -this.MaxIndex)
				{
					this.negative[-index - 1] = value;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06014DCE RID: 85454 RVA: 0x00809FCE File Offset: 0x008081CE
		public NegativeArray(int maxIndex)
		{
			this.positive = new int[maxIndex + 1];
			this.negative = new int[maxIndex];
		}

		// Token: 0x06014DCF RID: 85455 RVA: 0x00809FF0 File Offset: 0x008081F0
		public NegativeArray(int maxIndex, NegativeArray source)
		{
			this.positive = new int[maxIndex + 1];
			this.negative = new int[maxIndex];
			for (int i = -source.MaxIndex; i <= source.MaxIndex; i++)
			{
				this[i] = source[i];
			}
		}

		// Token: 0x0400D949 RID: 55625
		private int[] positive;

		// Token: 0x0400D94A RID: 55626
		private int[] negative;
	}
}
