using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000922 RID: 2338
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPJobHistoryEntries : IEnumerable<SPJobHistory>, IEnumerable
	{
		// Token: 0x06006102 RID: 24834 RVA: 0x002DD91C File Offset: 0x002DBB1C
		internal SPJobHistoryEntries(SPPersistedObject parent)
			: this(parent, null)
		{
		}

		// Token: 0x06006103 RID: 24835 RVA: 0x002DD928 File Offset: 0x002DBB28
		internal SPJobHistoryEntries(SPPersistedObject parent, string dbName)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			this.m_farm = parent.Farm;
			this.m_scope = SPJobHistoryEnumerator.GetHistoryScope(parent);
			this.m_scopeId = parent.Id;
			this.m_DatabaseName = dbName;
		}

		// Token: 0x06006104 RID: 24836 RVA: 0x002DD97A File Offset: 0x002DBB7A
		IEnumerator<SPJobHistory> IEnumerable<SPJobHistory>.GetEnumerator()
		{
			return new SPJobHistoryEnumerator(this.m_farm, this.m_scope, this.m_scopeId, this.m_DatabaseName);
		}

		// Token: 0x06006105 RID: 24837 RVA: 0x002DD999 File Offset: 0x002DBB99
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SPJobHistoryEnumerator(this.m_farm, this.m_scope, this.m_scopeId, this.m_DatabaseName);
		}

		// Token: 0x04003A17 RID: 14871
		private SPFarm m_farm;

		// Token: 0x04003A18 RID: 14872
		private SPJobHistoryEnumerator.HistoryScope m_scope;

		// Token: 0x04003A19 RID: 14873
		private Guid m_scopeId;

		// Token: 0x04003A1A RID: 14874
		private string m_DatabaseName;
	}
}
