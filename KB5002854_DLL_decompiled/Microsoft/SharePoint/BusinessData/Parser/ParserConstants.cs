using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ParserConstants
{
	internal sealed class Model
	{
		internal const string ElementModel = "Model";

		internal const string AttributeName = "Name";

		internal const string XmlSchemaInstanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";

		internal const string BdcMetadataSchemaLocation = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog BDCMetadata.xsd";

		internal const string BdcMetadataResourceSchemaLocation = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources BDCMetadataResource.xsd";
	}

	internal sealed class MetadataObject
	{
		internal const string AttributeName = "Name";

		internal const string AttributeDisplayName = "DefaultDisplayName";

		internal const string AttributeIsCached = "IsCached";

		internal const string ElementPropertyCollection = "Properties";

		internal const string ElementProperty = "Property";

		internal const string AttributePropertyName = "Name";

		internal const string AttributePropertyType = "Type";

		internal const string AttributePropertySettingId = "Slice";

		internal const string ElementLocalizedNameCollection = "LocalizedDisplayNames";

		internal const string ElementLocalizedName = "LocalizedDisplayName";

		internal const string AttributeLocalizedNameLcid = "LCID";

		internal const string AttributeLocalizedNameSlice = "Slice";
	}

	internal sealed class AccessControlledMetadataObject
	{
		internal const string ElementAccessControlList = "AccessControlList";

		internal const string ElementAccessControlEntry = "AccessControlEntry";

		internal const string AttributePrincipal = "Principal";

		internal const string ElementRight = "Right";

		internal const string AttributeBdcRight = "BdcRight";

		internal const string AttributeSlice = "Slice";
	}

	internal sealed class LobSystem
	{
		internal const string ElementLobSystem = "LobSystem";

		internal const string ElementLobSystemCollection = "LobSystems";

		internal const string ElementProxy = "Proxy";

		internal const string AttributeType = "Type";

		internal const string AttributeSystemUtility = "SystemUtility";

		internal const string AttributeConnectionManager = "ConnectionManager";

		internal const string AttributeEntityInstance = "EntityInstance";

		internal const string AttributeVersion = "Version";
	}

	internal sealed class LobSystemInstance
	{
		internal const string ElementLobSystemInstance = "LobSystemInstance";

		internal const string ElementLobSystemInstanceCollection = "LobSystemInstances";
	}

	internal sealed class Entity
	{
		internal const string ElementEntityCollection = "Entities";

		internal const string ElementEntity = "Entity";

		internal const string AttributeEstimatedInstanceCount = "EstimatedInstanceCount";

		internal const string AttributeNamespace = "Namespace";

		internal const string AttributeVersion = "Version";

		internal const string AttributeDefaultOperationMode = "DefaultOperationMode";
	}

	internal sealed class Association
	{
		internal const string ElementAssociationCollection = "Associations";

		internal const string ElementAssociation = "Association";

		internal const string ElementSourceEntity = "SourceEntity";

		internal const string ElementDestinationEntity = "DestinationEntity";

		internal const string AttributeEntityName = "Name";

		internal const string AttributeEntityNamespace = "Namespace";
	}

	internal sealed class AssociationGroup
	{
		internal const string ElementAssociationGroupCollection = "AssociationGroups";

		internal const string ElementAssociationGroup = "AssociationGroup";

		internal const string ElementAssociationReference = "AssociationReference";

		internal const string AttributeEntityName = "EntityName";

		internal const string AttributeEntityNamespace = "EntityNamespace";

		internal const string AttributeAssociationName = "AssociationName";

		internal const string AttributeReverse = "Reverse";
	}

	internal sealed class Identifier
	{
		internal const string ElementIdentifierCollection = "Identifiers";

		internal const string ElementIdentifier = "Identifier";

		internal const string AttributeTypeName = "TypeName";
	}

	internal sealed class Method
	{
		internal const string ElementMethodCollection = "Methods";

		internal const string ElementMethod = "Method";

		internal const string AttributeLobName = "LobName";

		internal const string AttributeIsStatic = "IsStatic";
	}

	internal sealed class Action
	{
		internal const string ElementActionCollection = "Actions";

		internal const string ElementAction = "Action";

		internal const string AttributePosition = "Position";

		internal const string AttributeIsOpenedInNewWindow = "IsOpenedInNewWindow";

		internal const string AttributeUrl = "Url";

		internal const string AttributeImageUrl = "ImageUrl";
	}

	internal sealed class FilterDescriptor
	{
		internal const string ElementFilterDescriptorCollection = "FilterDescriptors";

		internal const string ElementFilterDescriptor = "FilterDescriptor";

		internal const string AttributeTypeName = "Type";

		internal const string FilterField = "FilterField";
	}

	internal sealed class Parameter
	{
		internal const string ElementParameterCollection = "Parameters";

		internal const string ElementParameter = "Parameter";

		internal const string AttributeDirection = "Direction";

		internal const string AttributeTypeReflector = "TypeReflectorTypeName";
	}

	internal sealed class MethodInstance
	{
		internal const string ElementMethodInstanceCollection = "MethodInstances";

		internal const string ElementMethodInstance = "MethodInstance";

		internal const string AttributeType = "Type";

		internal const string AttributeDefault = "Default";

		internal const string AttributeReturnParameterName = "ReturnParameterName";

		internal const string AttributeReturnTypeDescriptorName = "ReturnTypeDescriptorName";

		internal const string AttributeReturnTypeDescriptorPath = "ReturnTypeDescriptorPath";
	}

	internal sealed class ActionParameter
	{
		internal const string ElementActionParameter = "ActionParameter";

		internal const string ElementActionParameterCollection = "ActionParameters";

		internal const string AttributeIndex = "Index";
	}

	internal sealed class TypeDescriptor
	{
		internal const string ElementTypeDescriptor = "TypeDescriptor";

		internal const string ElementTypeDescriptorCollection = "TypeDescriptors";

		internal const string AttributeTypeName = "TypeName";

		internal const string AttributeIsCollection = "IsCollection";

		internal const string AttributeIdentifierEntityNamespace = "IdentifierEntityNamespace";

		internal const string AttributeIdentifierEntityName = "IdentifierEntityName";

		internal const string AttributeIdentifierName = "IdentifierName";

		internal const string AttributeForeignIdentifierAssociationName = "ForeignIdentifierAssociationName";

		internal const string AttributeForeignIdentifierAssociationEntityName = "ForeignIdentifierAssociationEntityName";

		internal const string AttributeForeignIdentifierAssociationEntityNamespace = "ForeignIdentifierAssociationEntityNamespace";

		internal const string AttributeAssociatedFilter = "AssociatedFilter";

		internal const string AttributeAccessorName = "LobName";

		internal const string AttributeReadOnly = "ReadOnly";

		internal const string AttributeCreate = "CreatorField";

		internal const string AttributeUpdate = "UpdaterField";

		internal const string AttributePreUpdate = "PreUpdaterField";

		internal const string AttributeSignificant = "Significant";

		internal const string AttributeIsSortInput = "IsSortInput";

		internal const string ElementDefaultValuesCollection = "DefaultValues";

		internal const string ElementDefaultValue = "DefaultValue";

		internal const string AttributeMethodInstanceName = "MethodInstanceName";

		internal const string AttributeDefaultValueType = "Type";

		internal const string ElementInterpretation = "Interpretation";
	}
}
