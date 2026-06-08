using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class LobSystemConstants
{
	public enum LobSystemsInModelQuery : byte
	{
		AllLobSystemsInModel,
		OwnedLobSystemsInModel,
		SharedLobSystemsInModel
	}

	public const string SystemUtilityTypeNamePropertyName = "SystemUtilityTypeName";

	public const string SystemWildcardCharacterPropertyName = "WildcardCharacter";

	public const string SystemWildcardCharacterEscapeFormatPropertyName = "WildcardCharacterEscapeFormat";

	public const string TraceHeaderPropertyName = "TraceHeader";

	public const string ODataServiceMetadataUrlPropertyName = "ODataServiceMetadataUrl";

	public const string ODataServiceMetadataAuthenticationModePropertyName = "ODataServiceMetadataAuthenticationMode";

	public const string ODataProxyConfigurationPropertyName = "ODataProxyServerConfiguration";

	public const string ODataServicesVersionPropertyName = "ODataServicesVersion";

	public const string ODataExtensionProviderPropertyName = "ODataExtensionProvider";

	public const string ODataClientExtensionProviderPropertyName = "ODataClientExtensionProvider";

	public const string WsdlFetchUrlPropertyName = "WsdlFetchUrl";

	public const string WsdlFetchAuthenticationModePropertyName = "WsdlFetchAuthenticationMode";

	public const string WsdlFetchSsoProviderImplementationPropertyName = "WsdlFetchSsoProviderImplementation";

	public const string WsdlFetchSsoApplicationIdPropertyName = "WsdlFetchSsoApplicationId";

	public const string WebServiceProxyNamespacePropertyName = "WebServiceProxyNamespace";

	public const string WebServiceProxyProtocolPropertyName = "WebServiceProxyProtocol";

	public const string WebServiceProxyTypePropertyName = "WebServiceProxyType";

	internal const string SpGetSystemById = "proc_ar_GetSystemById";

	internal const string SpCreateSystem = "proc_ar_CreateSystem";

	internal const string SpUpdateSystemById = "proc_ar_UpdateSystemById";

	internal const string SpDeleteSystemById = "proc_ar_DeleteSystemById";

	internal const string SpGetEntitiesForSystemCount = "proc_ar_GetEntitiesForSystemCount";

	internal const string SpGetSystemByName = "proc_ar_GetSystemByName";

	internal const string SpGetSystemsLikeNameWithCount = "proc_ar_GetSystemsLikeNameWithCount";

	internal const string SpGetSystemsReferencedByEntitiesAssociatedWithModelId = "proc_ar_GetSystemsReferencedByEntitiesAssociatedWithModelId";

	internal const string SpGetSystemForParameterId = "proc_ar_GetSystemForParameterId";

	internal const string SpGetSystemForTypeDescriptorId = "proc_ar_GetSystemForTypeDescriptorId";

	public const string WcfProxyNamespacePropertyName = "WcfProxyNamespace";

	public const string WcfMetadataDocumentUrlPropertyName = "WcfMexDocumentUrl";

	public const string WcfMetadataDiscoveryModePropertyName = "WcfMexDiscoMode";

	public const string WcfSerializerPropertyName = "WcfSerializer";

	public const string WcfBindingProviderImplementationPropertyName = "WcfBindingProviderImplementation";

	public const string IgnoreCertificateErrorsPropertyName = "IgnoreCertificateErrors";

	public const string ReferenceKnownTypesPropertyName = "ReferenceKnownTypes";

	public const string WebProxyConfigurationPropertyName = "WebProxyServerConfiguration";

	internal const string GetSystemDataBySystemNameStoredProcName = "proc_ar_GetSystemDataBySystemId";

	internal const string SetSystemDataBySystemNameStoredProcName = "proc_ar_SetSystemDataBySystemId";

	internal const string ColNameSystemType = "SystemType";

	internal const string ColNameEntityId = "EntityId";

	internal const string ParamNameSystemType = "@SystemType";

	internal const string ParamNameSystemId = "@SystemId";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameMode = "@Mode";

	internal const string ParamNameMetadataObjectName = "@MetadataObjectName";

	internal const string ColNameName = "Name";

	internal const string ColNameLength = "Length";

	internal const string ColNameData = "Data";

	internal const int ColIndexData = 1;

	internal const string ParamNameAssemblyName = "@AssemblyName";

	internal const string ParamNameLength = "@Length";

	internal const string ParamNameData = "@Data";

	internal const string ParamNameResult = "@Result";

	internal const int MaxLobSystemCount = 1000;
}
