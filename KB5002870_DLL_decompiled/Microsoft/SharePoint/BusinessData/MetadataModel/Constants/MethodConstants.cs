using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MethodConstants
{
	public const string RdbCommandTypePropertyName = "RdbCommandType";

	public const string RdbCommandTextPropertyName = "RdbCommandText";

	internal const string SpGetMethodById = "proc_ar_GetMethodById";

	internal const string SpCreateMethod = "proc_ar_CreateMethod";

	internal const string SpUpdateMethodById = "proc_ar_UpdateMethodById";

	internal const string SpDeleteMethodById = "proc_ar_DeleteMethodById";

	internal const string SpGetMethodsForDataClassId = "proc_ar_GetMethodsForDataClassWithCount";

	internal const string SpIsMethodInstantiated = "proc_ar_IsMethodInstantiated";

	internal const string ColNameClassId = "ClassId";

	internal const string ColNameIsStatic = "IsStatic";

	internal const string ColNameLobName = "LobName";

	internal const string ParamNameClassId = "@ClassId";

	internal const string ParamNameIsStatic = "@IsStatic";

	internal const string ParamNameLobName = "@LobName";

	internal const int MaxMethodCount = 25000;

	internal const int MaxMethodsPerDataClass = 50;

	public const string HttpHeaderUserNamePropertyName = "HttpHeaderUserName";

	public const string HttpHeaderPasswordPropertyName = "HttpHeaderPassword";

	public const string SoapHeaderUserNamePropertyName = "SoapHeaderUserNameMemberName";

	public const string SoapHeaderPasswordPropertyName = "SoapHeaderPasswordMemberName";

	public const string SoapHeaderUserNameFieldPropertyName = "SoapHeaderUserNameMemberFieldName";

	public const string SoapHeaderPasswordFieldPropertyName = "SoapHeaderPasswordMemberFieldName";

	public const string ODataEntityUrlPropertyName = "ODataEntityUrl";

	public const string ODataHttpMethodPropertyName = "ODataHttpMethod";

	public const string ODataFormatPropertyName = "ODataFormat";

	public const string ODataPayloadKindPropertyName = "ODataPayloadKind";

	public const string ODataSetIFMatchHeader = "ODataSetIFMatchHeader";

	public const string ODataRequestHeaderPropertyName = "ODataRequestHeaderName";

	public const string ODataFilterUrlProperty = "ODataFilterUrl";

	public const string ODataEntityTypePropertyName = "ODataEntityType";

	public const string ODataNavigationPropertyName = "ODataNavigation";

	public const string ODataServiceOperation = "ODataServiceOperation";
}
