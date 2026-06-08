using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002310 RID: 8976
	internal class PermissionTrimmedLinkData : LinkData
	{
		// Token: 0x17006921 RID: 26913
		// (get) Token: 0x06016088 RID: 90248 RVA: 0x0086C5CC File Offset: 0x0086A7CC
		// (set) Token: 0x06016089 RID: 90249 RVA: 0x0086C5D4 File Offset: 0x0086A7D4
		public PermissionContext PermissionContext { get; private set; }

		// Token: 0x17006922 RID: 26914
		// (get) Token: 0x0601608A RID: 90250 RVA: 0x0086C5DD File Offset: 0x0086A7DD
		// (set) Token: 0x0601608B RID: 90251 RVA: 0x0086C5E5 File Offset: 0x0086A7E5
		public SPBasePermissions PermissionMask { get; private set; }

		// Token: 0x0601608C RID: 90252 RVA: 0x0086C5EE File Offset: 0x0086A7EE
		public PermissionTrimmedLinkData(string id, string stringId, string url, int menuGroupId, int sequence, PermissionContext permissionContext, SPBasePermissions permissionsMask)
			: base(id, "wss", stringId, url, menuGroupId, sequence)
		{
			this.PermissionContext = permissionContext;
			this.PermissionMask = permissionsMask;
		}
	}
}
