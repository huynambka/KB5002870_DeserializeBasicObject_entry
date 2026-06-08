using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class IndividuallySecurableMetadataObjectConstants
{
	internal const string SpGetAccessControlEntriesForMetadataObject = "proc_ar_GetAccessControlEntriesForMetadataObject";

	internal const string SpSetAccessControlEntryForMetadataObject = "proc_ar_SetAccessControlEntryForMetadataObject";

	internal const string SpClearAccessControlEntriesForMetadataObject = "proc_ar_ClearAccessControlEntriesForMetadataObject";

	internal const string SpCopyAccessControlEntriesForMetadataObjectId = "proc_ar_CopyAccessControlEntriesForMetadataObjectId";

	internal const string SpCopyAccessControlEntriesForMetadataObjectIdAndSetting = "proc_ar_CopyAccessControlEntriesForMetadataObjectIdAndSetting";

	internal const string SpCopyAccessControlEntriesForSettings = "proc_ar_CopyAccessControlEntriesForSettings";

	internal const string ColNameUserOrGroup = "IdentityName";

	internal const string ColNameDisplayName = "DisplayName";

	internal const string ColNameRights = "Rights";

	internal const string ColNameRawSid = "RawSid";

	internal const string ParamNameIdentityName = "@IdentityName";

	internal const string ParamNameDisplayName = "@DisplayName";

	internal const string ParamNameRawSid = "@RawSid";

	internal const string ParamNameRights = "@Rights";

	internal const string ParamNameFallback = "@Fallback";

	internal const string ParamNameSourceMetadataObjectId = "@SourceMetadataObjectId";

	internal const string ParamNameDestinationMetadataObjectId = "@DestinationMetadataObjectId";

	internal const string ParamNameMetadataObjectId = "@MetadataObjectId";
}
