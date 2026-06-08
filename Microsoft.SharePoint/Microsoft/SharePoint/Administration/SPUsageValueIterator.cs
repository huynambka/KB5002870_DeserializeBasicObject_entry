using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BEE RID: 3054
	internal class SPUsageValueIterator
	{
		// Token: 0x06008377 RID: 33655 RVA: 0x003AD2F9 File Offset: 0x003AB4F9
		public SPUsageValueIterator(object[] value)
		{
			this.m_Position = 0;
			this.m_Values = value;
		}

		// Token: 0x06008378 RID: 33656 RVA: 0x003AD30F File Offset: 0x003AB50F
		public void Skip(int count)
		{
			this.m_Position += count;
		}

		// Token: 0x06008379 RID: 33657 RVA: 0x003AD320 File Offset: 0x003AB520
		public T Next<T>()
		{
			return (T)((object)this.m_Values[this.m_Position++]);
		}

		// Token: 0x040049E2 RID: 18914
		private int m_Position;

		// Token: 0x040049E3 RID: 18915
		private object[] m_Values;
	}
}
