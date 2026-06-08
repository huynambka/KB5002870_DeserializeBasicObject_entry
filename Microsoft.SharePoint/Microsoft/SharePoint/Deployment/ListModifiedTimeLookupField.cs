using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001770 RID: 6000
	internal sealed class ListModifiedTimeLookupField : ListLookupField
	{
		// Token: 0x0600F8AC RID: 63660 RVA: 0x0061161F File Offset: 0x0060F81F
		internal ListModifiedTimeLookupField(Guid webId, Guid listId, DateTime? lastModified, DateTime? lastUserModified)
			: base(webId, listId, Guid.Empty, null, null)
		{
			this.LastTimeModified = lastModified;
			this.m_lastTimeUserModified = lastUserModified;
		}

		// Token: 0x17004CD6 RID: 19670
		// (get) Token: 0x0600F8AD RID: 63661 RVA: 0x0061163F File Offset: 0x0060F83F
		// (set) Token: 0x0600F8AE RID: 63662 RVA: 0x00611647 File Offset: 0x0060F847
		internal DateTime? LastTimeModified
		{
			get
			{
				return this.m_lastTimeModified;
			}
			set
			{
				this.m_lastTimeModified = value;
			}
		}

		// Token: 0x17004CD7 RID: 19671
		// (get) Token: 0x0600F8AF RID: 63663 RVA: 0x00611650 File Offset: 0x0060F850
		internal DateTime? LastTimeUserModified
		{
			get
			{
				return this.m_lastTimeUserModified;
			}
		}

		// Token: 0x04009A4F RID: 39503
		private DateTime? m_lastTimeModified;

		// Token: 0x04009A50 RID: 39504
		private DateTime? m_lastTimeUserModified;
	}
}
