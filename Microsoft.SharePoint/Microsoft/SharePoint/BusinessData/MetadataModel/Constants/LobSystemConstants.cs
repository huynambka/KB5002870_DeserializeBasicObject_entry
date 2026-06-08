using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x0200366A RID: 13930
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class LobSystemConstants
	{
		// Token: 0x0401A687 RID: 108167
		public const string SystemUtilityTypeNamePropertyName = "SystemUtilityTypeName";

		// Token: 0x0401A688 RID: 108168
		public const string SystemWildcardCharacterPropertyName = "WildcardCharacter";

		// Token: 0x0401A689 RID: 108169
		public const string SystemWildcardCharacterEscapeFormatPropertyName = "WildcardCharacterEscapeFormat";

		// Token: 0x0401A68A RID: 108170
		public const string TraceHeaderPropertyName = "TraceHeader";

		// Token: 0x0401A68B RID: 108171
		public const string ODataServiceMetadataUrlPropertyName = "ODataServiceMetadataUrl";

		// Token: 0x0401A68C RID: 108172
		public const string ODataServiceMetadataAuthenticationModePropertyName = "ODataServiceMetadataAuthenticationMode";

		// Token: 0x0401A68D RID: 108173
		public const string ODataProxyConfigurationPropertyName = "ODataProxyServerConfiguration";

		// Token: 0x0401A68E RID: 108174
		public const string ODataServicesVersionPropertyName = "ODataServicesVersion";

		// Token: 0x0401A68F RID: 108175
		public const string ODataExtensionProviderPropertyName = "ODataExtensionProvider";

		// Token: 0x0401A690 RID: 108176
		public const string ODataClientExtensionProviderPropertyName = "ODataClientExtensionProvider";

		// Token: 0x0401A691 RID: 108177
		public const string WsdlFetchUrlPropertyName = "WsdlFetchUrl";

		// Token: 0x0401A692 RID: 108178
		public const string WsdlFetchAuthenticationModePropertyName = "WsdlFetchAuthenticationMode";

		// Token: 0x0401A693 RID: 108179
		public const string WsdlFetchSsoProviderImplementationPropertyName = "WsdlFetchSsoProviderImplementation";

		// Token: 0x0401A694 RID: 108180
		public const string WsdlFetchSsoApplicationIdPropertyName = "WsdlFetchSsoApplicationId";

		// Token: 0x0401A695 RID: 108181
		public const string WebServiceProxyNamespacePropertyName = "WebServiceProxyNamespace";

		// Token: 0x0401A696 RID: 108182
		public const string WebServiceProxyProtocolPropertyName = "WebServiceProxyProtocol";

		// Token: 0x0401A697 RID: 108183
		public const string WebServiceProxyTypePropertyName = "WebServiceProxyType";

		// Token: 0x0401A698 RID: 108184
		internal const string SpGetSystemById = "proc_ar_GetSystemById";

		// Token: 0x0401A699 RID: 108185
		internal const string SpCreateSystem = "proc_ar_CreateSystem";

		// Token: 0x0401A69A RID: 108186
		internal const string SpUpdateSystemById = "proc_ar_UpdateSystemById";

		// Token: 0x0401A69B RID: 108187
		internal const string SpDeleteSystemById = "proc_ar_DeleteSystemById";

		// Token: 0x0401A69C RID: 108188
		internal const string SpGetEntitiesForSystemCount = "proc_ar_GetEntitiesForSystemCount";

		// Token: 0x0401A69D RID: 108189
		internal const string SpGetSystemByName = "proc_ar_GetSystemByName";

		// Token: 0x0401A69E RID: 108190
		internal const string SpGetSystemsLikeNameWithCount = "proc_ar_GetSystemsLikeNameWithCount";

		// Token: 0x0401A69F RID: 108191
		internal const string SpGetSystemsReferencedByEntitiesAssociatedWithModelId = "proc_ar_GetSystemsReferencedByEntitiesAssociatedWithModelId";

		// Token: 0x0401A6A0 RID: 108192
		internal const string SpGetSystemForParameterId = "proc_ar_GetSystemForParameterId";

		// Token: 0x0401A6A1 RID: 108193
		internal const string SpGetSystemForTypeDescriptorId = "proc_ar_GetSystemForTypeDescriptorId";

		// Token: 0x0401A6A2 RID: 108194
		public const string WcfProxyNamespacePropertyName = "WcfProxyNamespace";

		// Token: 0x0401A6A3 RID: 108195
		public const string WcfMetadataDocumentUrlPropertyName = "WcfMexDocumentUrl";

		// Token: 0x0401A6A4 RID: 108196
		public const string WcfMetadataDiscoveryModePropertyName = "WcfMexDiscoMode";

		// Token: 0x0401A6A5 RID: 108197
		public const string WcfSerializerPropertyName = "WcfSerializer";

		// Token: 0x0401A6A6 RID: 108198
		public const string WcfBindingProviderImplementationPropertyName = "WcfBindingProviderImplementation";

		// Token: 0x0401A6A7 RID: 108199
		public const string IgnoreCertificateErrorsPropertyName = "IgnoreCertificateErrors";

		// Token: 0x0401A6A8 RID: 108200
		public const string ReferenceKnownTypesPropertyName = "ReferenceKnownTypes";

		// Token: 0x0401A6A9 RID: 108201
		public const string WebProxyConfigurationPropertyName = "WebProxyServerConfiguration";

		// Token: 0x0401A6AA RID: 108202
		internal const string GetSystemDataBySystemNameStoredProcName = "proc_ar_GetSystemDataBySystemId";

		// Token: 0x0401A6AB RID: 108203
		internal const string SetSystemDataBySystemNameStoredProcName = "proc_ar_SetSystemDataBySystemId";

		// Token: 0x0401A6AC RID: 108204
		internal const string ColNameSystemType = "SystemType";

		// Token: 0x0401A6AD RID: 108205
		internal const string ColNameEntityId = "EntityId";

		// Token: 0x0401A6AE RID: 108206
		internal const string ParamNameSystemType = "@SystemType";

		// Token: 0x0401A6AF RID: 108207
		internal const string ParamNameSystemId = "@SystemId";

		// Token: 0x0401A6B0 RID: 108208
		internal const string ParamNameEntityId = "@EntityId";

		// Token: 0x0401A6B1 RID: 108209
		internal const string ParamNameMode = "@Mode";

		// Token: 0x0401A6B2 RID: 108210
		internal const string ParamNameMetadataObjectName = "@MetadataObjectName";

		// Token: 0x0401A6B3 RID: 108211
		internal const string ColNameName = "Name";

		// Token: 0x0401A6B4 RID: 108212
		internal const string ColNameLength = "Length";

		// Token: 0x0401A6B5 RID: 108213
		internal const string ColNameData = "Data";

		// Token: 0x0401A6B6 RID: 108214
		internal const int ColIndexData = 1;

		// Token: 0x0401A6B7 RID: 108215
		internal const string ParamNameAssemblyName = "@AssemblyName";

		// Token: 0x0401A6B8 RID: 108216
		internal const string ParamNameLength = "@Length";

		// Token: 0x0401A6B9 RID: 108217
		internal const string ParamNameData = "@Data";

		// Token: 0x0401A6BA RID: 108218
		internal const string ParamNameResult = "@Result";

		// Token: 0x0401A6BB RID: 108219
		internal const int MaxLobSystemCount = 1000;

		// Token: 0x0200366B RID: 13931
		public enum LobSystemsInModelQuery : byte
		{
			// Token: 0x0401A6BD RID: 108221
			AllLobSystemsInModel,
			// Token: 0x0401A6BE RID: 108222
			OwnedLobSystemsInModel,
			// Token: 0x0401A6BF RID: 108223
			SharedLobSystemsInModel
		}
	}
}
