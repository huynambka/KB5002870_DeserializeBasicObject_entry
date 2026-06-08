using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003667 RID: 13927
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class FilterDescriptorConstants
	{
		// Token: 0x0401A652 RID: 108114
		internal const string SpGetFilterDescriptorById = "proc_ar_GetFilterDescriptorById";

		// Token: 0x0401A653 RID: 108115
		internal const string SpCreateFilterDescriptor = "proc_ar_CreateFilterDescriptor";

		// Token: 0x0401A654 RID: 108116
		internal const string SpUpdateFilterDescriptorById = "proc_ar_UpdateFilterDescriptorById";

		// Token: 0x0401A655 RID: 108117
		internal const string SpDeleteFilterDescriptorById = "proc_ar_DeleteFilterDescriptorById";

		// Token: 0x0401A656 RID: 108118
		internal const string SpGetFilterDescriptorsForMethodId = "proc_ar_GetFilterDescriptorsForMethodWithCount";

		// Token: 0x0401A657 RID: 108119
		internal const string ColNameFilterType = "FilterType";

		// Token: 0x0401A658 RID: 108120
		internal const string ColNameFilterField = "FilterField";

		// Token: 0x0401A659 RID: 108121
		internal const string ColNameMethodId = "MethodId";

		// Token: 0x0401A65A RID: 108122
		internal const string ParamNameFilterType = "@FilterType";

		// Token: 0x0401A65B RID: 108123
		internal const string ParamNameFilterField = "@FilterField";

		// Token: 0x0401A65C RID: 108124
		internal const string ParamNameMethodId = "@MethodId";

		// Token: 0x0401A65D RID: 108125
		internal const string UserCultureFormatPropertyName = "Format";

		// Token: 0x0401A65E RID: 108126
		public const string CaseSensitivePropertyName = "CaseSensitive";

		// Token: 0x0401A65F RID: 108127
		public const string IsDefaultPropertyName = "IsDefault";

		// Token: 0x0401A660 RID: 108128
		public const string UserProfilePropertyName = "UserProfilePropertyName";

		// Token: 0x0401A661 RID: 108129
		public const string UserProfileProviderPropertyName = "UserProfileProvider";

		// Token: 0x0401A662 RID: 108130
		public const string UserContextTypePropertyName = "UserContextType";

		// Token: 0x0401A663 RID: 108131
		internal const int OperationResultsInInvalidTimestampFilterConfiguration = -400;

		// Token: 0x0401A664 RID: 108132
		internal const int MaxFilterDescriptorCount = 25000;

		// Token: 0x0401A665 RID: 108133
		internal const int MaxFilterDescriptorsPerMethod = 200;
	}
}
