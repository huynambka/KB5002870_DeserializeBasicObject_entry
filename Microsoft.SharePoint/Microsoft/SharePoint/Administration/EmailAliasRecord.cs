using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000885 RID: 2181
	internal struct EmailAliasRecord
	{
		// Token: 0x17001904 RID: 6404
		// (get) Token: 0x06005982 RID: 22914 RVA: 0x002B0ECB File Offset: 0x002AF0CB
		public bool IsValid
		{
			get
			{
				return this.siteId != Guid.Empty && this.webId != Guid.Empty && this.listId != Guid.Empty;
			}
		}

		// Token: 0x0400365C RID: 13916
		public string alias;

		// Token: 0x0400365D RID: 13917
		public Guid listId;

		// Token: 0x0400365E RID: 13918
		public Guid webId;

		// Token: 0x0400365F RID: 13919
		public Guid siteId;
	}
}
