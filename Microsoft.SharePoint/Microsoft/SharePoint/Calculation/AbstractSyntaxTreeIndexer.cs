using System;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E0 RID: 9952
	internal class AbstractSyntaxTreeIndexer : IAbstractSyntaxTreeIndexer
	{
		// Token: 0x06017FA1 RID: 98209 RVA: 0x009114DD File Offset: 0x0090F6DD
		internal AbstractSyntaxTreeIndexer()
		{
			this.m_index = 1UL;
		}

		// Token: 0x06017FA2 RID: 98210 RVA: 0x009114F0 File Offset: 0x0090F6F0
		public ulong Next()
		{
			ulong index;
			this.m_index = (index = this.m_index) + 1UL;
			return index;
		}

		// Token: 0x0400F3C6 RID: 62406
		private ulong m_index;
	}
}
