using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003672 RID: 13938
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class MethodInstanceConstants
	{
		// Token: 0x0401A795 RID: 108437
		public const string StreamAccessorMimeTypePropertyName = "MimeType";

		// Token: 0x0401A796 RID: 108438
		public const string BatchByDefaultPropertyName = "BatchByDefault";

		// Token: 0x0401A797 RID: 108439
		public const string BulkInputLimitPropertyName = "Bulk Input Limit";

		// Token: 0x0401A798 RID: 108440
		internal const string SpGetMethodInstanceById = "proc_ar_GetMethodInstanceById";

		// Token: 0x0401A799 RID: 108441
		internal const string SpCreateMethodInstance = "proc_ar_CreateMethodInstance";

		// Token: 0x0401A79A RID: 108442
		internal const string SpUpdateMethodInstanceById = "proc_ar_UpdateMethodInstanceById";

		// Token: 0x0401A79B RID: 108443
		internal const string SpDeleteMethodInstanceById = "proc_ar_DeleteMethodInstanceById";

		// Token: 0x0401A79C RID: 108444
		internal const string SpGetMethodInstancesForDataClassId = "proc_ar_GetMethodInstancesForDataClassWithCount";

		// Token: 0x0401A79D RID: 108445
		internal const string SpGetMethodInstancesByMethodId = "proc_ar_GetMethodInstancesForMethodWithCount";

		// Token: 0x0401A79E RID: 108446
		internal const string SpGetAssociationsForDataClassWithCount = "proc_ar_GetAssociationsForDataClassWithCount";

		// Token: 0x0401A79F RID: 108447
		internal const string SpGetAssociationsForMethodWithCount = "proc_ar_GetAssociationsForMethodWithCount";

		// Token: 0x0401A7A0 RID: 108448
		internal const string SpCheckPathInMethodInstances = "proc_ar_CheckPathInMethodInstances";

		// Token: 0x0401A7A1 RID: 108449
		internal const string ColNameMethodId = "MethodId";

		// Token: 0x0401A7A2 RID: 108450
		internal const string ColNameMethodInstanceType = "Type";

		// Token: 0x0401A7A3 RID: 108451
		internal const string ColNameReturnTypeDescriptorId = "ReturnTypeDescriptorId";

		// Token: 0x0401A7A4 RID: 108452
		internal const string ColNameIsDefault = "IsDefault";

		// Token: 0x0401A7A5 RID: 108453
		internal const string ParamNameDataClassId = "@ClassId";

		// Token: 0x0401A7A6 RID: 108454
		internal const string ParamNameMethodId = "@MethodId";

		// Token: 0x0401A7A7 RID: 108455
		internal const string ParamNameMethodInstanceType = "@Type";

		// Token: 0x0401A7A8 RID: 108456
		internal const string ParamNameReturnTypeDescriptorId = "@ReturnTypeDescriptorId";

		// Token: 0x0401A7A9 RID: 108457
		internal const string ParamNameIsDefault = "@IsDefault";

		// Token: 0x0401A7AA RID: 108458
		internal const string ParamNameFoundMethodInstanceId = "@FoundMethodInstanceId";

		// Token: 0x0401A7AB RID: 108459
		internal const string ParamNameDottedPath = "@DottedPath";

		// Token: 0x0401A7AC RID: 108460
		internal const int MultipleFinders = -200;

		// Token: 0x0401A7AD RID: 108461
		internal const int MultipleSpecificFinders = -201;

		// Token: 0x0401A7AE RID: 108462
		internal const int MultipleIdEnumerators = -202;

		// Token: 0x0401A7AF RID: 108463
		internal const int ReturnTypeDescriptorFromWrongMethod = -203;

		// Token: 0x0401A7B0 RID: 108464
		internal const int ReturnTypeDescriptorParameterDirectionIsIn = -204;

		// Token: 0x0401A7B1 RID: 108465
		internal const int MultipleAccessCheckers = -205;

		// Token: 0x0401A7B2 RID: 108466
		internal const int MissingReturnTypeDescriptor = -206;

		// Token: 0x0401A7B3 RID: 108467
		internal const int ReturnTypeDescriptorShouldBeCollection = -207;

		// Token: 0x0401A7B4 RID: 108468
		internal const int ReturnTypeDescriptorShouldNotBeCollection = -208;

		// Token: 0x0401A7B5 RID: 108469
		internal const int MultipleDeleters = -209;

		// Token: 0x0401A7B6 RID: 108470
		internal const int MultipleChangedIdEnumerators = -210;

		// Token: 0x0401A7B7 RID: 108471
		internal const int MultipleDeletedIdEnumerators = -211;

		// Token: 0x0401A7B8 RID: 108472
		internal const int ReturnTypeDescriptorParameterRootTypeDescriptorNotCollection = -212;

		// Token: 0x0401A7B9 RID: 108473
		internal const int StreamAccessorReturnTypeDescriptorNotOnlyChild = -213;

		// Token: 0x0401A7BA RID: 108474
		internal const int StreamAccessorReturnTypeDescriptorNotChildless = -214;

		// Token: 0x0401A7BB RID: 108475
		internal const int MethodDoesNotHaveExactlyOneTimestampFilter = -215;

		// Token: 0x0401A7BC RID: 108476
		internal const int MultipleBulkIdEnumerators = -216;

		// Token: 0x0401A7BD RID: 108477
		internal const int InputRequirementsAreNotMet = -217;

		// Token: 0x0401A7BE RID: 108478
		internal const int MaxMethodInstanceCount = 25000;

		// Token: 0x0401A7BF RID: 108479
		internal const int MaxMethodInstancesPerMethod = 15;
	}
}
