using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000250 RID: 592
	internal class SPActivityCount
	{
		// Token: 0x06001EAB RID: 7851 RVA: 0x001D15FD File Offset: 0x001CF7FD
		internal SPActivityCount(long rowNumber, long id, DateTime date, int count)
		{
			this.m_rowNumber = rowNumber;
			this.m_id = id;
			this.m_date = date;
			this.m_count = count;
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x001D1638 File Offset: 0x001CF838
		internal SPActivityCount(long rowNumber, long id, DateTime date, long activityType, int count)
		{
			this.m_rowNumber = rowNumber;
			this.m_id = id;
			this.m_date = date;
			this.m_activityType = activityType;
			this.m_count = count;
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x001D1686 File Offset: 0x001CF886
		internal SPActivityCount(DateTime date, int count)
		{
			this.m_date = date;
			this.m_count = count;
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x001D16B2 File Offset: 0x001CF8B2
		// (set) Token: 0x06001EAF RID: 7855 RVA: 0x001D16BA File Offset: 0x001CF8BA
		internal DateTime Date
		{
			get
			{
				return this.m_date;
			}
			set
			{
				this.m_date = value;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x001D16C3 File Offset: 0x001CF8C3
		// (set) Token: 0x06001EB1 RID: 7857 RVA: 0x001D16CB File Offset: 0x001CF8CB
		internal int Count
		{
			get
			{
				return this.m_count;
			}
			set
			{
				this.m_count = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x001D16D4 File Offset: 0x001CF8D4
		internal long Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x001D16DC File Offset: 0x001CF8DC
		internal long RowNumber
		{
			get
			{
				return this.m_rowNumber;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x001D16E4 File Offset: 0x001CF8E4
		internal long ActivityType
		{
			get
			{
				return this.m_activityType;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x001D16EC File Offset: 0x001CF8EC
		internal SPActivityToken Token
		{
			get
			{
				return new SPActivityToken(this.m_date, this.m_id);
			}
		}

		// Token: 0x0400152A RID: 5418
		private long m_id = SPActivityAccessor.InvalidActivityId;

		// Token: 0x0400152B RID: 5419
		private long m_rowNumber;

		// Token: 0x0400152C RID: 5420
		private DateTime m_date = SPActivityAccessor.InvalidActivityTime;

		// Token: 0x0400152D RID: 5421
		private long m_activityType;

		// Token: 0x0400152E RID: 5422
		private int m_count;
	}
}
