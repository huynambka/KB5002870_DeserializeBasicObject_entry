using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036C9 RID: 14025
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class ParserConstants
	{
		// Token: 0x020036CA RID: 14026
		internal sealed class Model
		{
			// Token: 0x0401A8D9 RID: 108761
			internal const string ElementModel = "Model";

			// Token: 0x0401A8DA RID: 108762
			internal const string AttributeName = "Name";

			// Token: 0x0401A8DB RID: 108763
			internal const string XmlSchemaInstanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";

			// Token: 0x0401A8DC RID: 108764
			internal const string BdcMetadataSchemaLocation = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog BDCMetadata.xsd";

			// Token: 0x0401A8DD RID: 108765
			internal const string BdcMetadataResourceSchemaLocation = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources BDCMetadataResource.xsd";
		}

		// Token: 0x020036CB RID: 14027
		internal sealed class MetadataObject
		{
			// Token: 0x0401A8DE RID: 108766
			internal const string AttributeName = "Name";

			// Token: 0x0401A8DF RID: 108767
			internal const string AttributeDisplayName = "DefaultDisplayName";

			// Token: 0x0401A8E0 RID: 108768
			internal const string AttributeIsCached = "IsCached";

			// Token: 0x0401A8E1 RID: 108769
			internal const string ElementPropertyCollection = "Properties";

			// Token: 0x0401A8E2 RID: 108770
			internal const string ElementProperty = "Property";

			// Token: 0x0401A8E3 RID: 108771
			internal const string AttributePropertyName = "Name";

			// Token: 0x0401A8E4 RID: 108772
			internal const string AttributePropertyType = "Type";

			// Token: 0x0401A8E5 RID: 108773
			internal const string AttributePropertySettingId = "Slice";

			// Token: 0x0401A8E6 RID: 108774
			internal const string ElementLocalizedNameCollection = "LocalizedDisplayNames";

			// Token: 0x0401A8E7 RID: 108775
			internal const string ElementLocalizedName = "LocalizedDisplayName";

			// Token: 0x0401A8E8 RID: 108776
			internal const string AttributeLocalizedNameLcid = "LCID";

			// Token: 0x0401A8E9 RID: 108777
			internal const string AttributeLocalizedNameSlice = "Slice";
		}

		// Token: 0x020036CC RID: 14028
		internal sealed class AccessControlledMetadataObject
		{
			// Token: 0x0401A8EA RID: 108778
			internal const string ElementAccessControlList = "AccessControlList";

			// Token: 0x0401A8EB RID: 108779
			internal const string ElementAccessControlEntry = "AccessControlEntry";

			// Token: 0x0401A8EC RID: 108780
			internal const string AttributePrincipal = "Principal";

			// Token: 0x0401A8ED RID: 108781
			internal const string ElementRight = "Right";

			// Token: 0x0401A8EE RID: 108782
			internal const string AttributeBdcRight = "BdcRight";

			// Token: 0x0401A8EF RID: 108783
			internal const string AttributeSlice = "Slice";
		}

		// Token: 0x020036CD RID: 14029
		internal sealed class LobSystem
		{
			// Token: 0x0401A8F0 RID: 108784
			internal const string ElementLobSystem = "LobSystem";

			// Token: 0x0401A8F1 RID: 108785
			internal const string ElementLobSystemCollection = "LobSystems";

			// Token: 0x0401A8F2 RID: 108786
			internal const string ElementProxy = "Proxy";

			// Token: 0x0401A8F3 RID: 108787
			internal const string AttributeType = "Type";

			// Token: 0x0401A8F4 RID: 108788
			internal const string AttributeSystemUtility = "SystemUtility";

			// Token: 0x0401A8F5 RID: 108789
			internal const string AttributeConnectionManager = "ConnectionManager";

			// Token: 0x0401A8F6 RID: 108790
			internal const string AttributeEntityInstance = "EntityInstance";

			// Token: 0x0401A8F7 RID: 108791
			internal const string AttributeVersion = "Version";
		}

		// Token: 0x020036CE RID: 14030
		internal sealed class LobSystemInstance
		{
			// Token: 0x0401A8F8 RID: 108792
			internal const string ElementLobSystemInstance = "LobSystemInstance";

			// Token: 0x0401A8F9 RID: 108793
			internal const string ElementLobSystemInstanceCollection = "LobSystemInstances";
		}

		// Token: 0x020036CF RID: 14031
		internal sealed class Entity
		{
			// Token: 0x0401A8FA RID: 108794
			internal const string ElementEntityCollection = "Entities";

			// Token: 0x0401A8FB RID: 108795
			internal const string ElementEntity = "Entity";

			// Token: 0x0401A8FC RID: 108796
			internal const string AttributeEstimatedInstanceCount = "EstimatedInstanceCount";

			// Token: 0x0401A8FD RID: 108797
			internal const string AttributeNamespace = "Namespace";

			// Token: 0x0401A8FE RID: 108798
			internal const string AttributeVersion = "Version";

			// Token: 0x0401A8FF RID: 108799
			internal const string AttributeDefaultOperationMode = "DefaultOperationMode";
		}

		// Token: 0x020036D0 RID: 14032
		internal sealed class Association
		{
			// Token: 0x0401A900 RID: 108800
			internal const string ElementAssociationCollection = "Associations";

			// Token: 0x0401A901 RID: 108801
			internal const string ElementAssociation = "Association";

			// Token: 0x0401A902 RID: 108802
			internal const string ElementSourceEntity = "SourceEntity";

			// Token: 0x0401A903 RID: 108803
			internal const string ElementDestinationEntity = "DestinationEntity";

			// Token: 0x0401A904 RID: 108804
			internal const string AttributeEntityName = "Name";

			// Token: 0x0401A905 RID: 108805
			internal const string AttributeEntityNamespace = "Namespace";
		}

		// Token: 0x020036D1 RID: 14033
		internal sealed class AssociationGroup
		{
			// Token: 0x0401A906 RID: 108806
			internal const string ElementAssociationGroupCollection = "AssociationGroups";

			// Token: 0x0401A907 RID: 108807
			internal const string ElementAssociationGroup = "AssociationGroup";

			// Token: 0x0401A908 RID: 108808
			internal const string ElementAssociationReference = "AssociationReference";

			// Token: 0x0401A909 RID: 108809
			internal const string AttributeEntityName = "EntityName";

			// Token: 0x0401A90A RID: 108810
			internal const string AttributeEntityNamespace = "EntityNamespace";

			// Token: 0x0401A90B RID: 108811
			internal const string AttributeAssociationName = "AssociationName";

			// Token: 0x0401A90C RID: 108812
			internal const string AttributeReverse = "Reverse";
		}

		// Token: 0x020036D2 RID: 14034
		internal sealed class Identifier
		{
			// Token: 0x0401A90D RID: 108813
			internal const string ElementIdentifierCollection = "Identifiers";

			// Token: 0x0401A90E RID: 108814
			internal const string ElementIdentifier = "Identifier";

			// Token: 0x0401A90F RID: 108815
			internal const string AttributeTypeName = "TypeName";
		}

		// Token: 0x020036D3 RID: 14035
		internal sealed class Method
		{
			// Token: 0x0401A910 RID: 108816
			internal const string ElementMethodCollection = "Methods";

			// Token: 0x0401A911 RID: 108817
			internal const string ElementMethod = "Method";

			// Token: 0x0401A912 RID: 108818
			internal const string AttributeLobName = "LobName";

			// Token: 0x0401A913 RID: 108819
			internal const string AttributeIsStatic = "IsStatic";
		}

		// Token: 0x020036D4 RID: 14036
		internal sealed class Action
		{
			// Token: 0x0401A914 RID: 108820
			internal const string ElementActionCollection = "Actions";

			// Token: 0x0401A915 RID: 108821
			internal const string ElementAction = "Action";

			// Token: 0x0401A916 RID: 108822
			internal const string AttributePosition = "Position";

			// Token: 0x0401A917 RID: 108823
			internal const string AttributeIsOpenedInNewWindow = "IsOpenedInNewWindow";

			// Token: 0x0401A918 RID: 108824
			internal const string AttributeUrl = "Url";

			// Token: 0x0401A919 RID: 108825
			internal const string AttributeImageUrl = "ImageUrl";
		}

		// Token: 0x020036D5 RID: 14037
		internal sealed class FilterDescriptor
		{
			// Token: 0x0401A91A RID: 108826
			internal const string ElementFilterDescriptorCollection = "FilterDescriptors";

			// Token: 0x0401A91B RID: 108827
			internal const string ElementFilterDescriptor = "FilterDescriptor";

			// Token: 0x0401A91C RID: 108828
			internal const string AttributeTypeName = "Type";

			// Token: 0x0401A91D RID: 108829
			internal const string FilterField = "FilterField";
		}

		// Token: 0x020036D6 RID: 14038
		internal sealed class Parameter
		{
			// Token: 0x0401A91E RID: 108830
			internal const string ElementParameterCollection = "Parameters";

			// Token: 0x0401A91F RID: 108831
			internal const string ElementParameter = "Parameter";

			// Token: 0x0401A920 RID: 108832
			internal const string AttributeDirection = "Direction";

			// Token: 0x0401A921 RID: 108833
			internal const string AttributeTypeReflector = "TypeReflectorTypeName";
		}

		// Token: 0x020036D7 RID: 14039
		internal sealed class MethodInstance
		{
			// Token: 0x0401A922 RID: 108834
			internal const string ElementMethodInstanceCollection = "MethodInstances";

			// Token: 0x0401A923 RID: 108835
			internal const string ElementMethodInstance = "MethodInstance";

			// Token: 0x0401A924 RID: 108836
			internal const string AttributeType = "Type";

			// Token: 0x0401A925 RID: 108837
			internal const string AttributeDefault = "Default";

			// Token: 0x0401A926 RID: 108838
			internal const string AttributeReturnParameterName = "ReturnParameterName";

			// Token: 0x0401A927 RID: 108839
			internal const string AttributeReturnTypeDescriptorName = "ReturnTypeDescriptorName";

			// Token: 0x0401A928 RID: 108840
			internal const string AttributeReturnTypeDescriptorPath = "ReturnTypeDescriptorPath";
		}

		// Token: 0x020036D8 RID: 14040
		internal sealed class ActionParameter
		{
			// Token: 0x0401A929 RID: 108841
			internal const string ElementActionParameter = "ActionParameter";

			// Token: 0x0401A92A RID: 108842
			internal const string ElementActionParameterCollection = "ActionParameters";

			// Token: 0x0401A92B RID: 108843
			internal const string AttributeIndex = "Index";
		}

		// Token: 0x020036D9 RID: 14041
		internal sealed class TypeDescriptor
		{
			// Token: 0x0401A92C RID: 108844
			internal const string ElementTypeDescriptor = "TypeDescriptor";

			// Token: 0x0401A92D RID: 108845
			internal const string ElementTypeDescriptorCollection = "TypeDescriptors";

			// Token: 0x0401A92E RID: 108846
			internal const string AttributeTypeName = "TypeName";

			// Token: 0x0401A92F RID: 108847
			internal const string AttributeIsCollection = "IsCollection";

			// Token: 0x0401A930 RID: 108848
			internal const string AttributeIdentifierEntityNamespace = "IdentifierEntityNamespace";

			// Token: 0x0401A931 RID: 108849
			internal const string AttributeIdentifierEntityName = "IdentifierEntityName";

			// Token: 0x0401A932 RID: 108850
			internal const string AttributeIdentifierName = "IdentifierName";

			// Token: 0x0401A933 RID: 108851
			internal const string AttributeForeignIdentifierAssociationName = "ForeignIdentifierAssociationName";

			// Token: 0x0401A934 RID: 108852
			internal const string AttributeForeignIdentifierAssociationEntityName = "ForeignIdentifierAssociationEntityName";

			// Token: 0x0401A935 RID: 108853
			internal const string AttributeForeignIdentifierAssociationEntityNamespace = "ForeignIdentifierAssociationEntityNamespace";

			// Token: 0x0401A936 RID: 108854
			internal const string AttributeAssociatedFilter = "AssociatedFilter";

			// Token: 0x0401A937 RID: 108855
			internal const string AttributeAccessorName = "LobName";

			// Token: 0x0401A938 RID: 108856
			internal const string AttributeReadOnly = "ReadOnly";

			// Token: 0x0401A939 RID: 108857
			internal const string AttributeCreate = "CreatorField";

			// Token: 0x0401A93A RID: 108858
			internal const string AttributeUpdate = "UpdaterField";

			// Token: 0x0401A93B RID: 108859
			internal const string AttributePreUpdate = "PreUpdaterField";

			// Token: 0x0401A93C RID: 108860
			internal const string AttributeSignificant = "Significant";

			// Token: 0x0401A93D RID: 108861
			internal const string AttributeIsSortInput = "IsSortInput";

			// Token: 0x0401A93E RID: 108862
			internal const string ElementDefaultValuesCollection = "DefaultValues";

			// Token: 0x0401A93F RID: 108863
			internal const string ElementDefaultValue = "DefaultValue";

			// Token: 0x0401A940 RID: 108864
			internal const string AttributeMethodInstanceName = "MethodInstanceName";

			// Token: 0x0401A941 RID: 108865
			internal const string AttributeDefaultValueType = "Type";

			// Token: 0x0401A942 RID: 108866
			internal const string ElementInterpretation = "Interpretation";
		}
	}
}
