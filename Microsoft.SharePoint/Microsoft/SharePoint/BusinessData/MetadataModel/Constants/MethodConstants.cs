using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003671 RID: 13937
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class MethodConstants
	{
		// Token: 0x0401A775 RID: 108405
		public const string RdbCommandTypePropertyName = "RdbCommandType";

		// Token: 0x0401A776 RID: 108406
		public const string RdbCommandTextPropertyName = "RdbCommandText";

		// Token: 0x0401A777 RID: 108407
		internal const string SpGetMethodById = "proc_ar_GetMethodById";

		// Token: 0x0401A778 RID: 108408
		internal const string SpCreateMethod = "proc_ar_CreateMethod";

		// Token: 0x0401A779 RID: 108409
		internal const string SpUpdateMethodById = "proc_ar_UpdateMethodById";

		// Token: 0x0401A77A RID: 108410
		internal const string SpDeleteMethodById = "proc_ar_DeleteMethodById";

		// Token: 0x0401A77B RID: 108411
		internal const string SpGetMethodsForDataClassId = "proc_ar_GetMethodsForDataClassWithCount";

		// Token: 0x0401A77C RID: 108412
		internal const string SpIsMethodInstantiated = "proc_ar_IsMethodInstantiated";

		// Token: 0x0401A77D RID: 108413
		internal const string ColNameClassId = "ClassId";

		// Token: 0x0401A77E RID: 108414
		internal const string ColNameIsStatic = "IsStatic";

		// Token: 0x0401A77F RID: 108415
		internal const string ColNameLobName = "LobName";

		// Token: 0x0401A780 RID: 108416
		internal const string ParamNameClassId = "@ClassId";

		// Token: 0x0401A781 RID: 108417
		internal const string ParamNameIsStatic = "@IsStatic";

		// Token: 0x0401A782 RID: 108418
		internal const string ParamNameLobName = "@LobName";

		// Token: 0x0401A783 RID: 108419
		internal const int MaxMethodCount = 25000;

		// Token: 0x0401A784 RID: 108420
		internal const int MaxMethodsPerDataClass = 50;

		// Token: 0x0401A785 RID: 108421
		public const string HttpHeaderUserNamePropertyName = "HttpHeaderUserName";

		// Token: 0x0401A786 RID: 108422
		public const string HttpHeaderPasswordPropertyName = "HttpHeaderPassword";

		// Token: 0x0401A787 RID: 108423
		public const string SoapHeaderUserNamePropertyName = "SoapHeaderUserNameMemberName";

		// Token: 0x0401A788 RID: 108424
		public const string SoapHeaderPasswordPropertyName = "SoapHeaderPasswordMemberName";

		// Token: 0x0401A789 RID: 108425
		public const string SoapHeaderUserNameFieldPropertyName = "SoapHeaderUserNameMemberFieldName";

		// Token: 0x0401A78A RID: 108426
		public const string SoapHeaderPasswordFieldPropertyName = "SoapHeaderPasswordMemberFieldName";

		// Token: 0x0401A78B RID: 108427
		public const string ODataEntityUrlPropertyName = "ODataEntityUrl";

		// Token: 0x0401A78C RID: 108428
		public const string ODataHttpMethodPropertyName = "ODataHttpMethod";

		// Token: 0x0401A78D RID: 108429
		public const string ODataFormatPropertyName = "ODataFormat";

		// Token: 0x0401A78E RID: 108430
		public const string ODataPayloadKindPropertyName = "ODataPayloadKind";

		// Token: 0x0401A78F RID: 108431
		public const string ODataSetIFMatchHeader = "ODataSetIFMatchHeader";

		// Token: 0x0401A790 RID: 108432
		public const string ODataRequestHeaderPropertyName = "ODataRequestHeaderName";

		// Token: 0x0401A791 RID: 108433
		public const string ODataFilterUrlProperty = "ODataFilterUrl";

		// Token: 0x0401A792 RID: 108434
		public const string ODataEntityTypePropertyName = "ODataEntityType";

		// Token: 0x0401A793 RID: 108435
		public const string ODataNavigationPropertyName = "ODataNavigation";

		// Token: 0x0401A794 RID: 108436
		public const string ODataServiceOperation = "ODataServiceOperation";
	}
}
