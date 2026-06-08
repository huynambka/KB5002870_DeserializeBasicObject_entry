using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008EE RID: 2286
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFollowableListCollection : IEnumerable<SPFollowableList>, IEnumerable
	{
		// Token: 0x06005E65 RID: 24165 RVA: 0x002D055F File Offset: 0x002CE75F
		internal SPFollowableListCollection(SPContentDatabase db)
		{
			this.m_db = db;
		}

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x06005E66 RID: 24166 RVA: 0x002D0589 File Offset: 0x002CE789
		// (set) Token: 0x06005E67 RID: 24167 RVA: 0x002D0591 File Offset: 0x002CE791
		public DateTime StartLastItemModifiedDate
		{
			get
			{
				return this.m_dtLastItemModifiedDateStart;
			}
			set
			{
				this.m_dtLastItemModifiedDateStart = value;
			}
		}

		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x06005E68 RID: 24168 RVA: 0x002D059A File Offset: 0x002CE79A
		// (set) Token: 0x06005E69 RID: 24169 RVA: 0x002D05A2 File Offset: 0x002CE7A2
		public Guid StartListId
		{
			get
			{
				return this.m_listIdStart;
			}
			set
			{
				this.m_listIdStart = value;
			}
		}

		// Token: 0x06005E6A RID: 24170 RVA: 0x002D05AB File Offset: 0x002CE7AB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPFollowableList> GetEnumerator()
		{
			return new SPFollowableListEnumerator(this.m_db, this.m_dtLastItemModifiedDateStart, this.m_listIdStart);
		}

		// Token: 0x06005E6B RID: 24171 RVA: 0x002D05C4 File Offset: 0x002CE7C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040038FE RID: 14590
		private SPContentDatabase m_db;

		// Token: 0x040038FF RID: 14591
		private DateTime m_dtLastItemModifiedDateStart = (DateTime)SqlDateTime.MaxValue;

		// Token: 0x04003900 RID: 14592
		private Guid m_listIdStart = Guid.Empty;
	}
}
