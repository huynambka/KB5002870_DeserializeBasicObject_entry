using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016EF RID: 5871
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPUserStorage
	{
		// Token: 0x0600EF45 RID: 61253 RVA: 0x005DDE56 File Offset: 0x005DC056
		internal SPUserStorage(long length, string userName, int userId)
		{
			this.m_length = length;
			this.m_userName = userName;
			this.m_userId = userId;
		}

		// Token: 0x1700492D RID: 18733
		// (get) Token: 0x0600EF46 RID: 61254 RVA: 0x005DDE73 File Offset: 0x005DC073
		public long Length
		{
			get
			{
				return this.m_length;
			}
		}

		// Token: 0x1700492E RID: 18734
		// (get) Token: 0x0600EF47 RID: 61255 RVA: 0x005DDE7B File Offset: 0x005DC07B
		public string UserName
		{
			get
			{
				return this.m_userName;
			}
		}

		// Token: 0x1700492F RID: 18735
		// (get) Token: 0x0600EF48 RID: 61256 RVA: 0x005DDE83 File Offset: 0x005DC083
		public int UserId
		{
			get
			{
				return this.m_userId;
			}
		}

		// Token: 0x040095D0 RID: 38352
		private long m_length;

		// Token: 0x040095D1 RID: 38353
		private string m_userName;

		// Token: 0x040095D2 RID: 38354
		private int m_userId;
	}
}
