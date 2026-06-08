using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

internal interface IDynamicMetadataProvider
{
	IAccessControlList GetAccessControlList(AccessControlledMetadataObject accessControlledMetadataObject);

	NamedPropertyDictionary GetProperties(MetadataObject metadataObject);

	LocalizedNameDictionary GetLocalizedNames(MetadataObject metadataObject);

	NamedLobSystemInstanceDictionary GetLobSystemInstances(LobSystem lobSystem);

	LobSystem GetLobSystem(LobSystemInstance lobSystemInstance);

	NamespacedEntityDictionaryDictionary GetEntities(LobSystem lobSystem);

	NamespacedDataClassDictionaryDictionary GetDataClasses(LobSystem lobSystem);

	LobSystem GetLobSystem(DataClass dataClass);

	NamedActionDictionary GetActions(DataClass entity);

	NamedActionParameterDictionary GetActionParameters(Action action);

	IdentifierCollection GetIdentifiers(Entity entity);

	NamedMethodDictionary GetMethods(DataClass dataClass);

	NamedMethodInstanceDictionary GetMethodInstances(Method method);

	TypeDescriptor GetReturnTypeDescriptor(MethodInstance methodInstance);

	FilterDescriptorCollection GetFilterDescriptors(Method method);

	FilterDescriptorCollection GetSystemFilterDescriptors(Method method);

	FilterDescriptorCollection GetAllFilterDescriptors(Method method);

	TypeDescriptorCollection GetFilterDescriptorTypeDescriptors(FilterDescriptor filterDescriptor);

	ParameterCollection GetParameters(Method method);

	TypeDescriptorCollection GetChildTypeDescriptors(TypeDescriptor typeDescriptor);

	IDictionary<long, object> GetDefaultValues(TypeDescriptor typeDescriptor);
}
