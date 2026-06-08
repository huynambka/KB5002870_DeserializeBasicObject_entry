using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003674 RID: 13940
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class ParameterConstants
	{
		// Token: 0x0401A7CD RID: 108493
		public const string TypeReflectorTypeNamePropertyName = "TypeReflectorTypeName";

		// Token: 0x0401A7CE RID: 108494
		public const string LogParameterValuePropertyName = "LogParameterValues";

		// Token: 0x0401A7CF RID: 108495
		internal const string SpGetParameterById = "proc_ar_GetParameterById";

		// Token: 0x0401A7D0 RID: 108496
		internal const string SpCreateParameter = "proc_ar_CreateParameter";

		// Token: 0x0401A7D1 RID: 108497
		internal const string SpUpdateParameterById = "proc_ar_UpdateParameterById";

		// Token: 0x0401A7D2 RID: 108498
		internal const string SpDeleteParameterById = "proc_ar_DeleteParameterById";

		// Token: 0x0401A7D3 RID: 108499
		internal const string SpGetParametersByMethodId = "proc_ar_GetParametersForMethodWithCount";

		// Token: 0x0401A7D4 RID: 108500
		internal const string SpGetRootTypeDescriptorByParameterId = "proc_ar_GetRootTypeDescriptorForParameter";

		// Token: 0x0401A7D5 RID: 108501
		internal const string SpGetTypeDescriptorsByNameAndParameter = "proc_ar_GetTypeDescriptorsByNameAndParameter";

		// Token: 0x0401A7D6 RID: 108502
		internal const string SpIsParameterReferencedByMethodInstance = "proc_ar_IsParameterReferencedByMethodInstance";

		// Token: 0x0401A7D7 RID: 108503
		internal const string ColNameMethodId = "MethodId";

		// Token: 0x0401A7D8 RID: 108504
		internal const string ColNameOrdinalNumber = "OrdinalNumber";

		// Token: 0x0401A7D9 RID: 108505
		internal const string ColNameDirection = "Direction";

		// Token: 0x0401A7DA RID: 108506
		internal const string ColNameRootTypeDescriptorId = "RootTypeDescriptorId";

		// Token: 0x0401A7DB RID: 108507
		internal const string ParamNameMethodId = "@MethodId";

		// Token: 0x0401A7DC RID: 108508
		internal const string ParamNameOrdinalNumber = "@OrdinalNumber";

		// Token: 0x0401A7DD RID: 108509
		internal const string ParamNameDirection = "@Direction";

		// Token: 0x0401A7DE RID: 108510
		internal const int MultipleReturnParameters = -100;

		// Token: 0x0401A7DF RID: 108511
		internal const int DirectionIsInWhenUsedAsReturnParameter = -102;

		// Token: 0x0401A7E0 RID: 108512
		internal const int ReadonlyTypeDescriptorOnInParameter = -103;

		// Token: 0x0401A7E1 RID: 108513
		internal const int MaxParameterCount = 100000;

		// Token: 0x0401A7E2 RID: 108514
		internal const int MaxParametersPerMethod = 255;
	}
}
