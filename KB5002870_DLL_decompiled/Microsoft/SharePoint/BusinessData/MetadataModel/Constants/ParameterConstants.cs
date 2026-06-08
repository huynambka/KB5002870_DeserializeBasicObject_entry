using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ParameterConstants
{
	public const string TypeReflectorTypeNamePropertyName = "TypeReflectorTypeName";

	public const string LogParameterValuePropertyName = "LogParameterValues";

	internal const string SpGetParameterById = "proc_ar_GetParameterById";

	internal const string SpCreateParameter = "proc_ar_CreateParameter";

	internal const string SpUpdateParameterById = "proc_ar_UpdateParameterById";

	internal const string SpDeleteParameterById = "proc_ar_DeleteParameterById";

	internal const string SpGetParametersByMethodId = "proc_ar_GetParametersForMethodWithCount";

	internal const string SpGetRootTypeDescriptorByParameterId = "proc_ar_GetRootTypeDescriptorForParameter";

	internal const string SpGetTypeDescriptorsByNameAndParameter = "proc_ar_GetTypeDescriptorsByNameAndParameter";

	internal const string SpIsParameterReferencedByMethodInstance = "proc_ar_IsParameterReferencedByMethodInstance";

	internal const string ColNameMethodId = "MethodId";

	internal const string ColNameOrdinalNumber = "OrdinalNumber";

	internal const string ColNameDirection = "Direction";

	internal const string ColNameRootTypeDescriptorId = "RootTypeDescriptorId";

	internal const string ParamNameMethodId = "@MethodId";

	internal const string ParamNameOrdinalNumber = "@OrdinalNumber";

	internal const string ParamNameDirection = "@Direction";

	internal const int MultipleReturnParameters = -100;

	internal const int DirectionIsInWhenUsedAsReturnParameter = -102;

	internal const int ReadonlyTypeDescriptorOnInParameter = -103;

	internal const int MaxParameterCount = 100000;

	internal const int MaxParametersPerMethod = 255;
}
