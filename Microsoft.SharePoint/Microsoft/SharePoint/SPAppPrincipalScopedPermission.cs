using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200127A RID: 4730
	internal class SPAppPrincipalScopedPermission
	{
		// Token: 0x0600BB40 RID: 47936 RVA: 0x004BEF8F File Offset: 0x004BD18F
		internal SPAppPrincipalScopedPermission(Guid webId, Guid listId, SPAppPrincipalPermission permission)
		{
			if (permission == null)
			{
				throw new ArgumentNullException("permission");
			}
			this.WebId = webId;
			this.ListId = listId;
			this.Permission = permission;
		}

		// Token: 0x170037F3 RID: 14323
		// (get) Token: 0x0600BB41 RID: 47937 RVA: 0x004BEFBA File Offset: 0x004BD1BA
		// (set) Token: 0x0600BB42 RID: 47938 RVA: 0x004BEFC2 File Offset: 0x004BD1C2
		public Guid WebId { get; private set; }

		// Token: 0x170037F4 RID: 14324
		// (get) Token: 0x0600BB43 RID: 47939 RVA: 0x004BEFCB File Offset: 0x004BD1CB
		// (set) Token: 0x0600BB44 RID: 47940 RVA: 0x004BEFD3 File Offset: 0x004BD1D3
		public Guid ListId { get; private set; }

		// Token: 0x170037F5 RID: 14325
		// (get) Token: 0x0600BB45 RID: 47941 RVA: 0x004BEFDC File Offset: 0x004BD1DC
		// (set) Token: 0x0600BB46 RID: 47942 RVA: 0x004BEFE4 File Offset: 0x004BD1E4
		public SPAppPrincipalPermission Permission { get; private set; }
	}
}
