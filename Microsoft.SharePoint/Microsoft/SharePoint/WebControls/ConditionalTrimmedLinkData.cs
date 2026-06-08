using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002311 RID: 8977
	internal class ConditionalTrimmedLinkData : PermissionTrimmedLinkData
	{
		// Token: 0x0601608D RID: 90253 RVA: 0x0086C612 File Offset: 0x0086A812
		public ConditionalTrimmedLinkData(string id, string stringID, string url, int menuGroupId, int sequence, PermissionContext permissionContext, SPBasePermissions permissionsMask, ConditionalTrimmedLinkData.isEnabledDelegate isEnabled)
			: base(id, stringID, url, menuGroupId, sequence, permissionContext, permissionsMask)
		{
			this.isEnabled = isEnabled;
		}

		// Token: 0x0400E1FB RID: 57851
		public ConditionalTrimmedLinkData.isEnabledDelegate isEnabled;

		// Token: 0x02002312 RID: 8978
		// (Invoke) Token: 0x0601608F RID: 90255
		public delegate bool isEnabledDelegate(SPContext ctx);
	}
}
