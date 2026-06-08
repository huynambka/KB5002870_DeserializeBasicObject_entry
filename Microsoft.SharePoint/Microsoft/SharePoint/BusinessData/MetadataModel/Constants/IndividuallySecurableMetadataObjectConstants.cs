using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003669 RID: 13929
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class IndividuallySecurableMetadataObjectConstants
	{
		// Token: 0x0401A675 RID: 108149
		internal const string SpGetAccessControlEntriesForMetadataObject = "proc_ar_GetAccessControlEntriesForMetadataObject";

		// Token: 0x0401A676 RID: 108150
		internal const string SpSetAccessControlEntryForMetadataObject = "proc_ar_SetAccessControlEntryForMetadataObject";

		// Token: 0x0401A677 RID: 108151
		internal const string SpClearAccessControlEntriesForMetadataObject = "proc_ar_ClearAccessControlEntriesForMetadataObject";

		// Token: 0x0401A678 RID: 108152
		internal const string SpCopyAccessControlEntriesForMetadataObjectId = "proc_ar_CopyAccessControlEntriesForMetadataObjectId";

		// Token: 0x0401A679 RID: 108153
		internal const string SpCopyAccessControlEntriesForMetadataObjectIdAndSetting = "proc_ar_CopyAccessControlEntriesForMetadataObjectIdAndSetting";

		// Token: 0x0401A67A RID: 108154
		internal const string SpCopyAccessControlEntriesForSettings = "proc_ar_CopyAccessControlEntriesForSettings";

		// Token: 0x0401A67B RID: 108155
		internal const string ColNameUserOrGroup = "IdentityName";

		// Token: 0x0401A67C RID: 108156
		internal const string ColNameDisplayName = "DisplayName";

		// Token: 0x0401A67D RID: 108157
		internal const string ColNameRights = "Rights";

		// Token: 0x0401A67E RID: 108158
		internal const string ColNameRawSid = "RawSid";

		// Token: 0x0401A67F RID: 108159
		internal const string ParamNameIdentityName = "@IdentityName";

		// Token: 0x0401A680 RID: 108160
		internal const string ParamNameDisplayName = "@DisplayName";

		// Token: 0x0401A681 RID: 108161
		internal const string ParamNameRawSid = "@RawSid";

		// Token: 0x0401A682 RID: 108162
		internal const string ParamNameRights = "@Rights";

		// Token: 0x0401A683 RID: 108163
		internal const string ParamNameFallback = "@Fallback";

		// Token: 0x0401A684 RID: 108164
		internal const string ParamNameSourceMetadataObjectId = "@SourceMetadataObjectId";

		// Token: 0x0401A685 RID: 108165
		internal const string ParamNameDestinationMetadataObjectId = "@DestinationMetadataObjectId";

		// Token: 0x0401A686 RID: 108166
		internal const string ParamNameMetadataObjectId = "@MetadataObjectId";
	}
}
