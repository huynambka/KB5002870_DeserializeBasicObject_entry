using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x0200366C RID: 13932
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class LobSystemInstanceConstants
	{
		// Token: 0x0401A6C0 RID: 108224
		public const string NumberOfConnectionsPropertyName = "NumberOfConnections";

		// Token: 0x0401A6C1 RID: 108225
		public const string SsoProviderImplementationPropertyName = "SsoProviderImplementation";

		// Token: 0x0401A6C2 RID: 108226
		public const string SsoApplicationIdPropertyName = "SsoApplicationId";

		// Token: 0x0401A6C3 RID: 108227
		public const string SecondarySsoApplicationIdPropertyName = "SecondarySsoApplicationId";

		// Token: 0x0401A6C4 RID: 108228
		public const string WsdlFetchSsoProviderImplementationPropertyName = "WsdlFetchSsoProviderImplementation";

		// Token: 0x0401A6C5 RID: 108229
		public const string AttributeType = "Type";

		// Token: 0x0401A6C6 RID: 108230
		public const string AttributeTypeName = "TypeName";

		// Token: 0x0401A6C7 RID: 108231
		public const string Property = "Property";

		// Token: 0x0401A6C8 RID: 108232
		public const string ODataServiceUrlPropertyName = "ODataServiceUrl";

		// Token: 0x0401A6C9 RID: 108233
		public const string ODataServiceAuthenticationModePropertyName = "ODataServiceAuthenticationMode";

		// Token: 0x0401A6CA RID: 108234
		public const string ODataProxyConfigurationPropertyName = "ODataProxyServerConfiguration";

		// Token: 0x0401A6CB RID: 108235
		public const string ODataFormatPropertyName = "ODataFormat";

		// Token: 0x0401A6CC RID: 108236
		public const string ODataEndPointResourceIdPropertyName = "ODataEndPointResourceId";

		// Token: 0x0401A6CD RID: 108237
		public const string ODataConnectionSettingsIdPropertyName = "ODataConnectionSettingsId";

		// Token: 0x0401A6CE RID: 108238
		public const string ODataTestServerUrlPropertyName = "ODataTestServerUrl";

		// Token: 0x0401A6CF RID: 108239
		public const string ODataTestSsoApplicationIdPropertyName = "ODataTestSsoApplicationId";

		// Token: 0x0401A6D0 RID: 108240
		public const string WebServiceSsoApplicationIdPropertyName = "WebServiceSsoApplicationId";

		// Token: 0x0401A6D1 RID: 108241
		public const string WebServiceAuthenticationModePropertyName = "WebServiceAuthenticationMode";

		// Token: 0x0401A6D2 RID: 108242
		public const string WebServiceUrlOverridePropertyName = "WebServiceUrlOverride";

		// Token: 0x0401A6D3 RID: 108243
		public const string WebProxyConfigurationPropertyName = "WebProxyServerConfiguration";

		// Token: 0x0401A6D4 RID: 108244
		public const string WebServicePortProxyTypePropertyName = "WebServicePortProxyType";

		// Token: 0x0401A6D5 RID: 108245
		public const string WebServicePortProxyTimeoutPropertyName = "WebServiceProxyTimeout";

		// Token: 0x0401A6D6 RID: 108246
		public const string DatabaseAccessProviderPropertyName = "DatabaseAccessProvider";

		// Token: 0x0401A6D7 RID: 108247
		public const string SqlAuthenticationModePropertyName = "AuthenticationMode";

		// Token: 0x0401A6D8 RID: 108248
		public const string LobSystemPortTypePropertyName = "LobSystemPortType";

		// Token: 0x0401A6D9 RID: 108249
		public const string RdbCommandTypePropertyName = "RdbCommandType";

		// Token: 0x0401A6DA RID: 108250
		public const string WssAuthenticationModePropertyName = "AuthenticationMode";

		// Token: 0x0401A6DB RID: 108251
		public const string ConnectInSameFarmPropertyName = "ConnectInSameFarm";

		// Token: 0x0401A6DC RID: 108252
		public const string WssWebUrlPropertyName = "WebUrl";

		// Token: 0x0401A6DD RID: 108253
		public const string WcfEndpointAddressPropertyName = "WcfEndpointAddress";

		// Token: 0x0401A6DE RID: 108254
		public const string WcfEndpointAddressOverridePropertyName = "WcfEndpointAddressOverride";

		// Token: 0x0401A6DF RID: 108255
		public const string WcfAuthenticationModePropertyName = "WcfAuthenticationMode";

		// Token: 0x0401A6E0 RID: 108256
		public const string WcfImpersonationLevelPropertyName = "WcfImpersonationLevel";

		// Token: 0x0401A6E1 RID: 108257
		public const string HttpHeaderUserNamePropertyName = "HttpHeaderUserName";

		// Token: 0x0401A6E2 RID: 108258
		public const string HttpHeaderPasswordPropertyName = "HttpHeaderPassword";

		// Token: 0x0401A6E3 RID: 108259
		public const string HttpHeaderSetAcceptLanguage = "HttpHeaderSetAcceptLanguage";

		// Token: 0x0401A6E4 RID: 108260
		public const string SoapHeaderUserNameMemberNamePropertyName = "SoapHeaderUserNameMemberName";

		// Token: 0x0401A6E5 RID: 108261
		public const string SoapHeaderUserNameMemberFieldNamePropertyName = "SoapHeaderUserNameMemberFieldName";

		// Token: 0x0401A6E6 RID: 108262
		public const string SoapHeaderPasswordMemberNamePropertyName = "SoapHeaderPasswordMemberName";

		// Token: 0x0401A6E7 RID: 108263
		public const string SoapHeaderPasswordMemberFieldNamePropertyName = "SoapHeaderPasswordMemberFieldName";

		// Token: 0x0401A6E8 RID: 108264
		public const string SoapHeaderXmlUserNameTokenPropertyName = "SoapHeaderXmlUserNameToken";

		// Token: 0x0401A6E9 RID: 108265
		public const string SoapHeaderXmlPasswordTokenPropertyName = "SoapHeaderXmlPasswordToken";

		// Token: 0x0401A6EA RID: 108266
		public const string SoapHeaderXmlPropertyName = "SoapHeaderXml";

		// Token: 0x0401A6EB RID: 108267
		public const string SoapHeaderTypePropertyName = "SoapHeaderType";

		// Token: 0x0401A6EC RID: 108268
		public const string SoapHeaderLocalePropertyName = "SoapHeaderLocale";

		// Token: 0x0401A6ED RID: 108269
		public const string SoapHeaderLocaleFormatPropertyName = "SoapHeaderLocaleFormat";

		// Token: 0x0401A6EE RID: 108270
		public const string SoapHeaderLocaleKeywordPropertyName = "SoapHeaderLocaleToken";

		// Token: 0x0401A6EF RID: 108271
		public const string UseStsIdentityFederationPropertyName = "UseStsIdentityFederation";

		// Token: 0x0401A6F0 RID: 108272
		public const string AllowInsecureTokenExchangePropertyName = "AllowInsecureTokenExchange";

		// Token: 0x0401A6F1 RID: 108273
		public const string WcfPortProxyTypePropertyName = "WcfPortProxyType";

		// Token: 0x0401A6F2 RID: 108274
		internal const string SpGetSystemInstanceById = "proc_ar_GetSystemInstanceById";

		// Token: 0x0401A6F3 RID: 108275
		internal const string SpCreateSystemInstance = "proc_ar_CreateSystemInstance";

		// Token: 0x0401A6F4 RID: 108276
		internal const string SpUpdateSystemInstanceById = "proc_ar_UpdateSystemInstanceById";

		// Token: 0x0401A6F5 RID: 108277
		internal const string SpDeleteSystemInstanceById = "proc_ar_DeleteSystemInstanceById";

		// Token: 0x0401A6F6 RID: 108278
		internal const string SpGetAllSystemInstancesWithCount = "proc_ar_GetAllSystemInstancesWithCount";

		// Token: 0x0401A6F7 RID: 108279
		internal const string SpGetAllSystemInstancesLikeNameWithCount = "proc_ar_GetAllSystemInstancesLikeNameWithCount";

		// Token: 0x0401A6F8 RID: 108280
		internal const string SpGetSystemInstancesForSystemWithCount = "proc_ar_GetSystemInstancesForSystemWithCount";

		// Token: 0x0401A6F9 RID: 108281
		internal const string ColNameSystemId = "SystemId";

		// Token: 0x0401A6FA RID: 108282
		internal const string ParamNameSystemId = "@SystemId";

		// Token: 0x0401A6FB RID: 108283
		internal const string ParamNameSystemInstanceName = "@SystemInstanceName";

		// Token: 0x0401A6FC RID: 108284
		internal const string NotificationParserTypePropertyName = "NotificationParserType";

		// Token: 0x0401A6FD RID: 108285
		internal const string CustomNotificationParserPropertyName = "CustomNotificationParser";

		// Token: 0x0401A6FE RID: 108286
		internal const int MaxLobSystemInstanceCount = 1000;

		// Token: 0x0401A6FF RID: 108287
		internal const int MaxLobSystemInstancesPerLobSystem = 300;
	}
}
