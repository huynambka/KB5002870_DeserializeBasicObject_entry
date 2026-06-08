using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200080D RID: 2061
	public sealed class SiteIdAndUserIds
	{
		// Token: 0x060054BF RID: 21695 RVA: 0x0028F0DA File Offset: 0x0028D2DA
		public SiteIdAndUserIds(Guid siteId, Guid? rootWebId, IReadOnlyList<UserIdAndSid> users)
		{
			this.siteId = siteId;
			this.rootWebId = rootWebId;
			this.users = users;
		}

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x060054C0 RID: 21696 RVA: 0x0028F0F7 File Offset: 0x0028D2F7
		public Guid SiteId
		{
			get
			{
				return this.siteId;
			}
		}

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x060054C1 RID: 21697 RVA: 0x0028F0FF File Offset: 0x0028D2FF
		public Guid? RootWebId
		{
			get
			{
				return this.rootWebId;
			}
		}

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x060054C2 RID: 21698 RVA: 0x0028F107 File Offset: 0x0028D307
		public IReadOnlyList<UserIdAndSid> Users
		{
			get
			{
				return this.users;
			}
		}

		// Token: 0x04003417 RID: 13335
		private readonly Guid siteId;

		// Token: 0x04003418 RID: 13336
		private readonly Guid? rootWebId;

		// Token: 0x04003419 RID: 13337
		private readonly IReadOnlyList<UserIdAndSid> users;
	}
}
