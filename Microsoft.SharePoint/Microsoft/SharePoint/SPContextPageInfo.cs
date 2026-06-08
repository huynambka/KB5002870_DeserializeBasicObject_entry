using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200131B RID: 4891
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPContextPageInfo
	{
		// Token: 0x17003A52 RID: 14930
		// (get) Token: 0x0600C2EE RID: 49902 RVA: 0x004EDE40 File Offset: 0x004EC040
		// (set) Token: 0x0600C2EF RID: 49903 RVA: 0x004EDE48 File Offset: 0x004EC048
		public SPBasePermissions? BasePermissions { get; internal set; }

		// Token: 0x17003A53 RID: 14931
		// (get) Token: 0x0600C2F0 RID: 49904 RVA: 0x004EDE51 File Offset: 0x004EC051
		// (set) Token: 0x0600C2F1 RID: 49905 RVA: 0x004EDE59 File Offset: 0x004EC059
		public Guid ListId { get; internal set; }

		// Token: 0x17003A54 RID: 14932
		// (get) Token: 0x0600C2F2 RID: 49906 RVA: 0x004EDE62 File Offset: 0x004EC062
		// (set) Token: 0x0600C2F3 RID: 49907 RVA: 0x004EDE6A File Offset: 0x004EC06A
		public int ItemId
		{
			get
			{
				return this.m_itemId;
			}
			internal set
			{
				this.m_itemId = value;
			}
		}

		// Token: 0x17003A55 RID: 14933
		// (get) Token: 0x0600C2F4 RID: 49908 RVA: 0x004EDE73 File Offset: 0x004EC073
		// (set) Token: 0x0600C2F5 RID: 49909 RVA: 0x004EDE7B File Offset: 0x004EC07B
		internal Guid DocId
		{
			get
			{
				return this.m_docId;
			}
			set
			{
				this.m_docId = value;
			}
		}

		// Token: 0x17003A56 RID: 14934
		// (get) Token: 0x0600C2F6 RID: 49910 RVA: 0x004EDE84 File Offset: 0x004EC084
		// (set) Token: 0x0600C2F7 RID: 49911 RVA: 0x004EDE8C File Offset: 0x004EC08C
		public bool IsWebWelcomePage { get; internal set; }

		// Token: 0x17003A57 RID: 14935
		// (get) Token: 0x0600C2F8 RID: 49912 RVA: 0x004EDE95 File Offset: 0x004EC095
		// (set) Token: 0x0600C2F9 RID: 49913 RVA: 0x004EDE9D File Offset: 0x004EC09D
		public bool GhostedPage { get; internal set; }

		// Token: 0x17003A58 RID: 14936
		// (get) Token: 0x0600C2FA RID: 49914 RVA: 0x004EDEA6 File Offset: 0x004EC0A6
		// (set) Token: 0x0600C2FB RID: 49915 RVA: 0x004EDEAE File Offset: 0x004EC0AE
		internal long ListFlags { get; set; }

		// Token: 0x17003A59 RID: 14937
		// (get) Token: 0x0600C2FC RID: 49916 RVA: 0x004EDEB7 File Offset: 0x004EC0B7
		// (set) Token: 0x0600C2FD RID: 49917 RVA: 0x004EDEBF File Offset: 0x004EC0BF
		internal Guid DocScopeId { get; set; }

		// Token: 0x0400726D RID: 29293
		private int m_itemId;

		// Token: 0x0400726E RID: 29294
		private Guid m_docId = Guid.Empty;
	}
}
