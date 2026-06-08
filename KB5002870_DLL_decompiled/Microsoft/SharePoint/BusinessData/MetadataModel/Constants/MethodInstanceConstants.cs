using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MethodInstanceConstants
{
	public const string StreamAccessorMimeTypePropertyName = "MimeType";

	public const string BatchByDefaultPropertyName = "BatchByDefault";

	public const string BulkInputLimitPropertyName = "Bulk Input Limit";

	internal const string SpGetMethodInstanceById = "proc_ar_GetMethodInstanceById";

	internal const string SpCreateMethodInstance = "proc_ar_CreateMethodInstance";

	internal const string SpUpdateMethodInstanceById = "proc_ar_UpdateMethodInstanceById";

	internal const string SpDeleteMethodInstanceById = "proc_ar_DeleteMethodInstanceById";

	internal const string SpGetMethodInstancesForDataClassId = "proc_ar_GetMethodInstancesForDataClassWithCount";

	internal const string SpGetMethodInstancesByMethodId = "proc_ar_GetMethodInstancesForMethodWithCount";

	internal const string SpGetAssociationsForDataClassWithCount = "proc_ar_GetAssociationsForDataClassWithCount";

	internal const string SpGetAssociationsForMethodWithCount = "proc_ar_GetAssociationsForMethodWithCount";

	internal const string SpCheckPathInMethodInstances = "proc_ar_CheckPathInMethodInstances";

	internal const string ColNameMethodId = "MethodId";

	internal const string ColNameMethodInstanceType = "Type";

	internal const string ColNameReturnTypeDescriptorId = "ReturnTypeDescriptorId";

	internal const string ColNameIsDefault = "IsDefault";

	internal const string ParamNameDataClassId = "@ClassId";

	internal const string ParamNameMethodId = "@MethodId";

	internal const string ParamNameMethodInstanceType = "@Type";

	internal const string ParamNameReturnTypeDescriptorId = "@ReturnTypeDescriptorId";

	internal const string ParamNameIsDefault = "@IsDefault";

	internal const string ParamNameFoundMethodInstanceId = "@FoundMethodInstanceId";

	internal const string ParamNameDottedPath = "@DottedPath";

	internal const int MultipleFinders = -200;

	internal const int MultipleSpecificFinders = -201;

	internal const int MultipleIdEnumerators = -202;

	internal const int ReturnTypeDescriptorFromWrongMethod = -203;

	internal const int ReturnTypeDescriptorParameterDirectionIsIn = -204;

	internal const int MultipleAccessCheckers = -205;

	internal const int MissingReturnTypeDescriptor = -206;

	internal const int ReturnTypeDescriptorShouldBeCollection = -207;

	internal const int ReturnTypeDescriptorShouldNotBeCollection = -208;

	internal const int MultipleDeleters = -209;

	internal const int MultipleChangedIdEnumerators = -210;

	internal const int MultipleDeletedIdEnumerators = -211;

	internal const int ReturnTypeDescriptorParameterRootTypeDescriptorNotCollection = -212;

	internal const int StreamAccessorReturnTypeDescriptorNotOnlyChild = -213;

	internal const int StreamAccessorReturnTypeDescriptorNotChildless = -214;

	internal const int MethodDoesNotHaveExactlyOneTimestampFilter = -215;

	internal const int MultipleBulkIdEnumerators = -216;

	internal const int InputRequirementsAreNotMet = -217;

	internal const int MaxMethodInstanceCount = 25000;

	internal const int MaxMethodInstancesPerMethod = 15;
}
