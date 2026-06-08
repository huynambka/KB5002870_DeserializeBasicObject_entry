using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class TypeDescriptorConstants
{
	public const string ComplexFormattingPropertyName = "ComplexFormatting";

	public const string FormatStringPropertyName = "FormatString";

	public const string RendererDefinitionPropertyName = "RendererDefinition";

	public const string SuppressCrawlPropertyName = "SuppressCrawl";

	public const string SizePropertyName = "Size";

	public const string DecimalDigitsPropertyName = "Decimal Digits";

	internal const string SpGetTypeDescriptorById = "proc_ar_GetTypeDescriptorById";

	internal const string SpCreateTypeDescriptor = "proc_ar_CreateTypeDescriptor";

	internal const string SpUpdateTypeDescriptorById = "proc_ar_UpdateTypeDescriptorById";

	internal const string SpDeleteTypeDescriptorById = "proc_ar_DeleteTypeDescriptorById";

	internal const string SpGetChildTypeDescriptorsByTypeDescriptorId = "proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount";

	internal const string SpGetRootTypeDescriptorByParameterId = "proc_ar_GetRootTypeDescriptorForParameter";

	internal const string SpGetTypeDescriptorForDottedPath = "proc_ar_GetTypeDescriptorForDottedPath";

	internal const string SpGetTypeDescriptorsByNameAndParameter = "proc_ar_GetTypeDescriptorsByNameAndParameter";

	internal const string SpGetTypeDescriptorsForFilterDescriptorWithCount = "proc_ar_GetTypeDescriptorsForFilterDescriptorWithCount";

	internal const string SpSetDefaultValuesForTypeDescriptor = "proc_ar_SetDefaultValuesForTypeDescriptor";

	internal const string SpGetDefaultValuesForTypeDescriptor = "proc_ar_GetDefaultValuesForTypeDescriptor";

	internal const string SpDeleteDefaultValue = "proc_ar_DeleteDefaultValue";

	internal const string SpGetDefaultViewForMethodInstanceType = "proc_ar_GetViewByMethodInstanceType";

	internal const string SpGetViewByMethodInstanceName = "proc_ar_GetViewByMethodInstance";

	internal const string ColNameParameterId = "ParameterId";

	internal const string ColNameParentTypeDescriptorId = "ParentTypeDescriptorId";

	internal const string ColNameTypeName = "TypeName";

	internal const string ColNameLobName = "LobName";

	internal const string ColNameRules = "Rules";

	internal const string ColNameContainsRules = "ChildrenContainRules";

	internal const string ColNameContainsIdentifier = "ContainsIdentifier";

	internal const string ColNameIdentifierId = "IdentifierId";

	internal const string ColNameContainsFilterDescriptor = "ContainsFilterDescriptor";

	internal const string ColNameFilterDescriptorId = "FilterDescriptorId";

	internal const string ColNameAssociationId = "AssociationId";

	internal const string ColNameContainsReadOnly = "ContainsReadOnly";

	internal const string ColNameFlags = "Flags";

	internal const string ColNameMethodInstanceId = "MethodInstanceId";

	internal const string ColNameMethodInstanceName = "MethodInstanceName";

	internal const string ColNameValue = "Value";

	internal const string ColName_IdentifierName = "_IdentifierName";

	internal const string ColName_IdentifierEntityName = "_IdentifierEntityName";

	internal const string ColName_IdentifierEntityNamespace = "_IdentifierEntityNamespace";

	internal const string ColName_AssociationName = "_AssociationName";

	internal const string ColName_AssociationEntityName = "_AssociationEntityName";

	internal const string ColName_AssociationEntityNamespace = "_AssociationEntityNamespace";

	internal const string ParamNameParameterId = "@ParameterId";

	internal const string ParamNameParentTypeDescriptorId = "@ParentTypeDescriptorId";

	internal const string ParamNameParentTypeDescriptorOrParameterId = "@ParentTypeDescriptorOrParameterId";

	internal const string ParamNameDottedPath = "@DottedPath";

	internal const string ParamNameTypeName = "@TypeName";

	internal const string ParamNameLobName = "@LobName";

	internal const string ParamNameRules = "@Rules";

	internal const string ParamNameChildrenContainRules = "@ChildrenContainRules";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameMethodInstanceType = "@Type";

	internal const string ParamNameMethodInstanceName = "@MethodInstanceName";

	internal const string ParamNameContainsIdentifier = "@ContainsIdentifier";

	internal const string ParamNameIdentifierId = "@IdentifierId";

	internal const string ParamNameContainsFilterDescriptor = "@ContainsFilterDescriptor";

	internal const string ParamNameFilterDescriptorId = "@FilterDescriptorId";

	internal const string ParamNameAssociationId = "@AssociationId";

	internal const string ParamNameContainsReadOnly = "@ContainsReadOnly";

	internal const string ParamNameFlags = "@Flags";

	internal const string ParamNameMethodInstanceId = "@MethodInstanceId";

	internal const string ParamNameTypeDescriptorId = "@TypeDescriptorId";

	internal const string ParamNameValue = "@Value";

	internal const string ParamName_IdentifierName = "@_IdentifierName";

	internal const string ParamName_IdentifierEntityName = "@_IdentifierEntityName";

	internal const string ParamName_IdentifierEntityNamespace = "@_IdentifierEntityNamespace";

	internal const string ParamName_AssociationName = "@_AssociationName";

	internal const string ParamName_AssociationEntityName = "@_AssociationEntityName";

	internal const string ParamName_AssociationEntityNamespace = "@_AssociationEntityNamespace";

	internal const int CannotFindMethodInstance = -200;

	internal const int NoViewDefinedForStereotype = -201;

	internal const int NoDefaultViewDefinedForStereotype = -202;

	internal const int TypeDescriptorNestDepthExceeded = -300;

	internal const int MultipleRoots = -302;

	internal const int MismatchedFilterDescriptor = -303;

	internal const int MismatchedParentTypeDescriptor = -304;

	internal const int ParentChildBothIsCollection = -305;

	internal const int IsCollectionTDHasMoreThanOneChild = -306;

	internal const int IdentifierReferenceCouldNotBeBoundToActiveEntity = -307;

	internal const int AssociationReferenceCouldNotBeBoundToActiveEntity = -308;

	internal const int ReadonlyTypeDescriptorOnInParameter = -309;

	internal const int InvalidDefaultValue = -600;

	internal const string PrivateSerializationTagPrefixForDynamicTypes = "__pvtSerialD";

	internal const string PrivateSerializationTagPrefixForStaticTypes = "__pvtSerialS";

	internal const uint MaxTypeDescriptorNestingLevel = 20u;

	internal const int MaxTypeDescriptorCount = 500000;

	internal const int MaxDefaultValueCount = 15;

	internal const int MaxTypeDescriptorsPerTypeDescriptor = 300;

	internal const int MaxTypeDescriptorsPerFilterDescriptor = 20;
}
