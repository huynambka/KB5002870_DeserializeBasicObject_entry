using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026FA RID: 9978
	internal class SPArrayChunk<T> where T : new()
	{
		// Token: 0x06018075 RID: 98421 RVA: 0x0091738F File Offset: 0x0091558F
		public SPArrayChunk(T[] array, int length)
		{
			this.m_arr = array;
			this.m_length = length;
		}

		// Token: 0x17007407 RID: 29703
		// (get) Token: 0x06018076 RID: 98422 RVA: 0x009173A5 File Offset: 0x009155A5
		public T[] ArrayChunk
		{
			get
			{
				return this.m_arr;
			}
		}

		// Token: 0x17007408 RID: 29704
		// (get) Token: 0x06018077 RID: 98423 RVA: 0x009173AD File Offset: 0x009155AD
		public int Length
		{
			get
			{
				return this.m_length;
			}
		}

		// Token: 0x0400F4E9 RID: 62697
		private T[] m_arr;

		// Token: 0x0400F4EA RID: 62698
		private int m_length;
	}
}
