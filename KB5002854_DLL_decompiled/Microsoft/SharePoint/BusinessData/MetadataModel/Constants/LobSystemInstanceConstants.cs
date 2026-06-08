using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class LobSystemInstanceConstants
{
	public const string NumberOfConnectionsPropertyName = "NumberOfConnections";

	public const string SsoProviderImplementationPropertyName = "SsoProviderImplementation";

	public const string SsoApplicationIdPropertyName = "SsoApplicationId";

	public const string SecondarySsoApplicationIdPropertyName = "SecondarySsoApplicationId";

	public const string WsdlFetchSsoProviderImplementationPropertyName = "WsdlFetchSsoProviderImplementation";

	public const string AttributeType = "Type";

	public const string AttributeTypeName = "TypeName";

	public const string Property = "Property";

	public const string ODataServiceUrlPropertyName = "ODataServiceUrl";

	public const string ODataServiceAuthenticationModePropertyName = "ODataServiceAuthenticationMode";

	public const string ODataProxyConfigurationPropertyName = "ODataProxyServerConfiguration";

	public const string ODataFormatPropertyName = "ODataFormat";

	public const string ODataEndPointResourceIdPropertyName = "ODataEndPointResourceId";

	public const string ODataConnectionSettingsIdPropertyName = "ODataConnectionSettingsId";

	public const string ODataTestServerUrlPropertyName = "ODataTestServerUrl";

	public const string ODataTestSsoApplicationIdPropertyName = "ODataTestSsoApplicationId";

	public const string WebServiceSsoApplicationIdPropertyName = "WebServiceSsoApplicationId";

	public const string WebServiceAuthenticationModePropertyName = "WebServiceAuthenticationMode";

	public const string WebServiceUrlOverridePropertyName = "WebServiceUrlOverride";

	public const string WebProxyConfigurationPropertyName = "WebProxyServerConfiguration";

	public const string WebServicePortProxyTypePropertyName = "WebServicePortProxyType";

	public const string WebServicePortProxyTimeoutPropertyName = "WebServiceProxyTimeout";

	public const string DatabaseAccessProviderPropertyName = "DatabaseAccessProvider";

	public const string SqlAuthenticationModePropertyName = "AuthenticationMode";

	public const string LobSystemPortTypePropertyName = "LobSystemPortType";

	public const string RdbCommandTypePropertyName = "RdbCommandType";

	public const string WssAuthenticationModePropertyName = "AuthenticationMode";

	public const string ConnectInSameFarmPropertyName = "ConnectInSameFarm";

	public const string WssWebUrlPropertyName = "WebUrl";

	public const string WcfEndpointAddressPropertyName = "WcfEndpointAddress";

	public const string WcfEndpointAddressOverridePropertyName = "WcfEndpointAddressOverride";

	public const string WcfAuthenticationModePropertyName = "WcfAuthenticationMode";

	public const string WcfImpersonationLevelPropertyName = "WcfImpersonationLevel";

	public const string HttpHeaderUserNamePropertyName = "HttpHeaderUserName";

	public const string HttpHeaderPasswordPropertyName = "HttpHeaderPassword";

	public const string HttpHeaderSetAcceptLanguage = "HttpHeaderSetAcceptLanguage";

	public const string SoapHeaderUserNameMemberNamePropertyName = "SoapHeaderUserNameMemberName";

	public const string SoapHeaderUserNameMemberFieldNamePropertyName = "SoapHeaderUserNameMemberFieldName";

	public const string SoapHeaderPasswordMemberNamePropertyName = "SoapHeaderPasswordMemberName";

	public const string SoapHeaderPasswordMemberFieldNamePropertyName = "SoapHeaderPasswordMemberFieldName";

	public const string SoapHeaderXmlUserNameTokenPropertyName = "SoapHeaderXmlUserNameToken";

	public const string SoapHeaderXmlPasswordTokenPropertyName = "SoapHeaderXmlPasswordToken";

	public const string SoapHeaderXmlPropertyName = "SoapHeaderXml";

	public const string SoapHeaderTypePropertyName = "SoapHeaderType";

	public const string SoapHeaderLocalePropertyName = "SoapHeaderLocale";

	public const string SoapHeaderLocaleFormatPropertyName = "SoapHeaderLocaleFormat";

	public const string SoapHeaderLocaleKeywordPropertyName = "SoapHeaderLocaleToken";

	public const string UseStsIdentityFederationPropertyName = "UseStsIdentityFederation";

	public const string AllowInsecureTokenExchangePropertyName = "AllowInsecureTokenExchange";

	public const string WcfPortProxyTypePropertyName = "WcfPortProxyType";

	internal const string SpGetSystemInstanceById = "proc_ar_GetSystemInstanceById";

	internal const string SpCreateSystemInstance = "proc_ar_CreateSystemInstance";

	internal const string SpUpdateSystemInstanceById = "proc_ar_UpdateSystemInstanceById";

	internal const string SpDeleteSystemInstanceById = "proc_ar_DeleteSystemInstanceById";

	internal const string SpGetAllSystemInstancesWithCount = "proc_ar_GetAllSystemInstancesWithCount";

	internal const string SpGetAllSystemInstancesLikeNameWithCount = "proc_ar_GetAllSystemInstancesLikeNameWithCount";

	internal const string SpGetSystemInstancesForSystemWithCount = "proc_ar_GetSystemInstancesForSystemWithCount";

	internal const string ColNameSystemId = "SystemId";

	internal const string ParamNameSystemId = "@SystemId";

	internal const string ParamNameSystemInstanceName = "@SystemInstanceName";

	internal const string NotificationParserTypePropertyName = "NotificationParserType";

	internal const string CustomNotificationParserPropertyName = "CustomNotificationParser";

	internal const int MaxLobSystemInstanceCount = 1000;

	internal const int MaxLobSystemInstancesPerLobSystem = 300;
}
