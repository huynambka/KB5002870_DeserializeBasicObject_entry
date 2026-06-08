using System;
using System.Collections;

namespace Microsoft.SharePoint
{
	// Token: 0x020014F2 RID: 5362
	internal class SPEntityInstanceEnumerator : IEnumerator
	{
		// Token: 0x0600D9B5 RID: 55733 RVA: 0x00554CB0 File Offset: 0x00552EB0
		internal SPEntityInstanceEnumerator(SPListItemCollection itemcoll)
		{
			this.m_itemcoll = itemcoll;
			this.m_index = -1;
		}

		// Token: 0x170042F8 RID: 17144
		// (get) Token: 0x0600D9B6 RID: 55734 RVA: 0x00554CC8 File Offset: 0x00552EC8
		object IEnumerator.Current
		{
			get
			{
				int num = this.m_itemcoll.EntityRowOrdering[this.m_index];
				object[] array = this.m_itemcoll.EntityTable[num];
				return new SPListItem(this.m_itemcoll, array, this.m_itemcoll.m_dictColumnsUsed, this.m_index);
			}
		}

		// Token: 0x0600D9B7 RID: 55735 RVA: 0x00554D1D File Offset: 0x00552F1D
		bool IEnumerator.MoveNext()
		{
			this.m_index++;
			return this.m_index < this.m_itemcoll.Count;
		}

		// Token: 0x0600D9B8 RID: 55736 RVA: 0x00554D43 File Offset: 0x00552F43
		void IEnumerator.Reset()
		{
			this.m_index = -1;
		}

		// Token: 0x040089FE RID: 35326
		private int m_index;

		// Token: 0x040089FF RID: 35327
		private SPListItemCollection m_itemcoll;
	}
}
