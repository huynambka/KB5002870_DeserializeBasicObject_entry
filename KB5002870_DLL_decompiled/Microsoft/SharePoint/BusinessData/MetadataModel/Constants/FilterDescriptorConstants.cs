using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class FilterDescriptorConstants
{
	internal const string SpGetFilterDescriptorById = "proc_ar_GetFilterDescriptorById";

	internal const string SpCreateFilterDescriptor = "proc_ar_CreateFilterDescriptor";

	internal const string SpUpdateFilterDescriptorById = "proc_ar_UpdateFilterDescriptorById";

	internal const string SpDeleteFilterDescriptorById = "proc_ar_DeleteFilterDescriptorById";

	internal const string SpGetFilterDescriptorsForMethodId = "proc_ar_GetFilterDescriptorsForMethodWithCount";

	internal const string ColNameFilterType = "FilterType";

	internal const string ColNameFilterField = "FilterField";

	internal const string ColNameMethodId = "MethodId";

	internal const string ParamNameFilterType = "@FilterType";

	internal const string ParamNameFilterField = "@FilterField";

	internal const string ParamNameMethodId = "@MethodId";

	internal const string UserCultureFormatPropertyName = "Format";

	public const string CaseSensitivePropertyName = "CaseSensitive";

	public const string IsDefaultPropertyName = "IsDefault";

	public const string UserProfilePropertyName = "UserProfilePropertyName";

	public const string UserProfileProviderPropertyName = "UserProfileProvider";

	public const string UserContextTypePropertyName = "UserContextType";

	internal const int OperationResultsInInvalidTimestampFilterConfiguration = -400;

	internal const int MaxFilterDescriptorCount = 25000;

	internal const int MaxFilterDescriptorsPerMethod = 200;
}
