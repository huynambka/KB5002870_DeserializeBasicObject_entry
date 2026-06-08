using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026FB RID: 9979
	internal class SPChunked2DObjectArray : SPChunkedArray<object>
	{
		// Token: 0x06018078 RID: 98424 RVA: 0x009173B5 File Offset: 0x009155B5
		public SPChunked2DObjectArray(int nDim0, int nDim1)
			: base(nDim0 * nDim1)
		{
			this.m_nDim0 = nDim0;
			this.m_nDim1 = nDim1;
		}

		// Token: 0x17007409 RID: 29705
		public object this[int index0, int index1]
		{
			get
			{
				if (index0 >= this.m_nDim0)
				{
					throw new ArgumentOutOfRangeException("index0");
				}
				return base[index1 * this.m_nDim0 + index0];
			}
			set
			{
				if (index0 >= this.m_nDim0)
				{
					throw new ArgumentOutOfRangeException("index0");
				}
				base[index1 * this.m_nDim0 + index0] = value;
			}
		}

		// Token: 0x1700740A RID: 29706
		// (get) Token: 0x0601807B RID: 98427 RVA: 0x0091741B File Offset: 0x0091561B
		public int Dimension0Length
		{
			get
			{
				return this.m_nDim0;
			}
		}

		// Token: 0x1700740B RID: 29707
		// (get) Token: 0x0601807C RID: 98428 RVA: 0x00917423 File Offset: 0x00915623
		public int Dimension1Length
		{
			get
			{
				return this.m_nDim1;
			}
		}

		// Token: 0x0601807D RID: 98429 RVA: 0x0091742C File Offset: 0x0091562C
		public override void Resize(int newDimension1Length)
		{
			if (newDimension1Length < 0)
			{
				throw new ArgumentOutOfRangeException("newDimension1Length");
			}
			if (newDimension1Length < this.m_nDim1)
			{
				this.m_nDim1 = newDimension1Length;
				base.Resize(newDimension1Length * this.m_nDim0);
				return;
			}
			if (newDimension1Length == this.m_nDim1 || newDimension1Length * this.m_nDim0 <= base.Length)
			{
				this.m_nDim1 = newDimension1Length;
				return;
			}
			int num = SPChunkedArray<object>.GetNumberOfChunks(newDimension1Length * this.m_nDim0) * SPChunkedArray<object>.ChunkSize;
			this.m_nDim1 = newDimension1Length;
			base.Resize(num);
		}

		// Token: 0x0400F4EB RID: 62699
		private int m_nDim0;

		// Token: 0x0400F4EC RID: 62700
		private int m_nDim1;
	}
}
