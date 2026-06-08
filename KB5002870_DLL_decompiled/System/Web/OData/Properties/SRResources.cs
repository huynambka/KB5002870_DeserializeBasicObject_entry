using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Web.OData.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class SRResources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("System.Web.OData.Properties.SRResources", typeof(SRResources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string ActionContextMustHaveDescriptor => ResourceManager.GetString("ActionContextMustHaveDescriptor", resourceCulture);

	internal static string ActionContextMustHaveRequest => ResourceManager.GetString("ActionContextMustHaveRequest", resourceCulture);

	internal static string ActionExecutedContextMustHaveActionContext => ResourceManager.GetString("ActionExecutedContextMustHaveActionContext", resourceCulture);

	internal static string ActionExecutedContextMustHaveRequest => ResourceManager.GetString("ActionExecutedContextMustHaveRequest", resourceCulture);

	internal static string ActionNotBoundToCollectionOfEntity => ResourceManager.GetString("ActionNotBoundToCollectionOfEntity", resourceCulture);

	internal static string ActionNotBoundToEntity => ResourceManager.GetString("ActionNotBoundToEntity", resourceCulture);

	internal static string AggregationMethodNotSupported => ResourceManager.GetString("AggregationMethodNotSupported", resourceCulture);

	internal static string AggregationNotSupportedForType => ResourceManager.GetString("AggregationNotSupportedForType", resourceCulture);

	internal static string ApplyToOnUntypedQueryOption => ResourceManager.GetString("ApplyToOnUntypedQueryOption", resourceCulture);

	internal static string ArgumentMustBeOfType => ResourceManager.GetString("ArgumentMustBeOfType", resourceCulture);

	internal static string BatchRequestInvalidMediaType => ResourceManager.GetString("BatchRequestInvalidMediaType", resourceCulture);

	internal static string BatchRequestMissingBoundary => ResourceManager.GetString("BatchRequestMissingBoundary", resourceCulture);

	internal static string BatchRequestMissingContent => ResourceManager.GetString("BatchRequestMissingContent", resourceCulture);

	internal static string BatchRequestMissingContentType => ResourceManager.GetString("BatchRequestMissingContentType", resourceCulture);

	internal static string BinaryOperatorNotSupported => ResourceManager.GetString("BinaryOperatorNotSupported", resourceCulture);

	internal static string CannotAddToNullCollection => ResourceManager.GetString("CannotAddToNullCollection", resourceCulture);

	internal static string CannotApplyETagOfT => ResourceManager.GetString("CannotApplyETagOfT", resourceCulture);

	internal static string CannotApplyODataQueryOptionsOfT => ResourceManager.GetString("CannotApplyODataQueryOptionsOfT", resourceCulture);

	internal static string CannotAutoCreateMultipleCandidates => ResourceManager.GetString("CannotAutoCreateMultipleCandidates", resourceCulture);

	internal static string CannotCastFilter => ResourceManager.GetString("CannotCastFilter", resourceCulture);

	internal static string CannotDefineKeysOnDerivedTypes => ResourceManager.GetString("CannotDefineKeysOnDerivedTypes", resourceCulture);

	internal static string CannotInferEdmType => ResourceManager.GetString("CannotInferEdmType", resourceCulture);

	internal static string CannotInstantiateAbstractResourceType => ResourceManager.GetString("CannotInstantiateAbstractResourceType", resourceCulture);

	internal static string CannotPatchNavigationProperties => ResourceManager.GetString("CannotPatchNavigationProperties", resourceCulture);

	internal static string CannotRecognizeNodeType => ResourceManager.GetString("CannotRecognizeNodeType", resourceCulture);

	internal static string CannotReconfigEntityTypeAsComplexType => ResourceManager.GetString("CannotReconfigEntityTypeAsComplexType", resourceCulture);

	internal static string CannotRedefineBaseTypeProperty => ResourceManager.GetString("CannotRedefineBaseTypeProperty", resourceCulture);

	internal static string CannotReEnableDependencyInjection => ResourceManager.GetString("CannotReEnableDependencyInjection", resourceCulture);

	internal static string CannotSerializerNull => ResourceManager.GetString("CannotSerializerNull", resourceCulture);

	internal static string CannotSetDynamicPropertyDictionary => ResourceManager.GetString("CannotSetDynamicPropertyDictionary", resourceCulture);

	internal static string CannotWriteType => ResourceManager.GetString("CannotWriteType", resourceCulture);

	internal static string ClrTypeNotInModel => ResourceManager.GetString("ClrTypeNotInModel", resourceCulture);

	internal static string CollectionParameterShouldHaveAddMethod => ResourceManager.GetString("CollectionParameterShouldHaveAddMethod", resourceCulture);

	internal static string CollectionPropertiesMustReturnIEnumerable => ResourceManager.GetString("CollectionPropertiesMustReturnIEnumerable", resourceCulture);

	internal static string CollectionShouldHaveAddMethod => ResourceManager.GetString("CollectionShouldHaveAddMethod", resourceCulture);

	internal static string CollectionShouldHaveClearMethod => ResourceManager.GetString("CollectionShouldHaveClearMethod", resourceCulture);

	internal static string ConvertToEnumFailed => ResourceManager.GetString("ConvertToEnumFailed", resourceCulture);

	internal static string CreateODataValueNotSupported => ResourceManager.GetString("CreateODataValueNotSupported", resourceCulture);

	internal static string DeltaEntityTypeNotAssignable => ResourceManager.GetString("DeltaEntityTypeNotAssignable", resourceCulture);

	internal static string DeltaTypeMismatch => ResourceManager.GetString("DeltaTypeMismatch", resourceCulture);

	internal static string DependentAndPrincipalTypeNotMatch => ResourceManager.GetString("DependentAndPrincipalTypeNotMatch", resourceCulture);

	internal static string DeserializerDoesNotSupportRead => ResourceManager.GetString("DeserializerDoesNotSupportRead", resourceCulture);

	internal static string DoesNotSupportReadInLine => ResourceManager.GetString("DoesNotSupportReadInLine", resourceCulture);

	internal static string DuplicateDynamicPropertyNameFound => ResourceManager.GetString("DuplicateDynamicPropertyNameFound", resourceCulture);

	internal static string DuplicateKeyInSegment => ResourceManager.GetString("DuplicateKeyInSegment", resourceCulture);

	internal static string DynamicPropertyCannotBeSerialized => ResourceManager.GetString("DynamicPropertyCannotBeSerialized", resourceCulture);

	internal static string DynamicPropertyNameAlreadyUsedAsDeclaredPropertyName => ResourceManager.GetString("DynamicPropertyNameAlreadyUsedAsDeclaredPropertyName", resourceCulture);

	internal static string DynamicResourceSetTypeNameIsRequired => ResourceManager.GetString("DynamicResourceSetTypeNameIsRequired", resourceCulture);

	internal static string EditLinkNullForLocationHeader => ResourceManager.GetString("EditLinkNullForLocationHeader", resourceCulture);

	internal static string EdmComplexObjectNullRef => ResourceManager.GetString("EdmComplexObjectNullRef", resourceCulture);

	internal static string EdmObjectNull => ResourceManager.GetString("EdmObjectNull", resourceCulture);

	internal static string EdmTypeCannotBeNull => ResourceManager.GetString("EdmTypeCannotBeNull", resourceCulture);

	internal static string EdmTypeNotSupported => ResourceManager.GetString("EdmTypeNotSupported", resourceCulture);

	internal static string ElementClrTypeNull => ResourceManager.GetString("ElementClrTypeNull", resourceCulture);

	internal static string EmptyKeyTemplate => ResourceManager.GetString("EmptyKeyTemplate", resourceCulture);

	internal static string EmptyParameterAlias => ResourceManager.GetString("EmptyParameterAlias", resourceCulture);

	internal static string EntityReferenceMustHasKeySegment => ResourceManager.GetString("EntityReferenceMustHasKeySegment", resourceCulture);

	internal static string EntitySetAlreadyConfiguredDifferentEntityType => ResourceManager.GetString("EntitySetAlreadyConfiguredDifferentEntityType", resourceCulture);

	internal static string EntitySetMissingDuringSerialization => ResourceManager.GetString("EntitySetMissingDuringSerialization", resourceCulture);

	internal static string EntitySetNameAlreadyConfiguredAsSingleton => ResourceManager.GetString("EntitySetNameAlreadyConfiguredAsSingleton", resourceCulture);

	internal static string EntitySetNotFoundForName => ResourceManager.GetString("EntitySetNotFoundForName", resourceCulture);

	internal static string EntityTypeDoesntHaveKeyDefined => ResourceManager.GetString("EntityTypeDoesntHaveKeyDefined", resourceCulture);

	internal static string EntityTypeMismatch => ResourceManager.GetString("EntityTypeMismatch", resourceCulture);

	internal static string EnumTypeDoesNotExist => ResourceManager.GetString("EnumTypeDoesNotExist", resourceCulture);

	internal static string EnumValueCannotBeLong => ResourceManager.GetString("EnumValueCannotBeLong", resourceCulture);

	internal static string EqualExpressionsMustHaveSameTypes => ResourceManager.GetString("EqualExpressionsMustHaveSameTypes", resourceCulture);

	internal static string ErrorTypeMustBeODataErrorOrHttpError => ResourceManager.GetString("ErrorTypeMustBeODataErrorOrHttpError", resourceCulture);

	internal static string ETagNotWellFormed => ResourceManager.GetString("ETagNotWellFormed", resourceCulture);

	internal static string FailedToBuildEdmModelBecauseReturnTypeIsNull => ResourceManager.GetString("FailedToBuildEdmModelBecauseReturnTypeIsNull", resourceCulture);

	internal static string FailedToRetrieveTypeToBuildEdmModel => ResourceManager.GetString("FailedToRetrieveTypeToBuildEdmModel", resourceCulture);

	internal static string FormatterReadIsNotSupportedForType => ResourceManager.GetString("FormatterReadIsNotSupportedForType", resourceCulture);

	internal static string FunctionNotBoundToCollectionOfEntity => ResourceManager.GetString("FunctionNotBoundToCollectionOfEntity", resourceCulture);

	internal static string FunctionNotBoundToEntity => ResourceManager.GetString("FunctionNotBoundToEntity", resourceCulture);

	internal static string FunctionNotSupportedOnEnum => ResourceManager.GetString("FunctionNotSupportedOnEnum", resourceCulture);

	internal static string FunctionParameterNotFound => ResourceManager.GetString("FunctionParameterNotFound", resourceCulture);

	internal static string GetEdmModelCalledMoreThanOnce => ResourceManager.GetString("GetEdmModelCalledMoreThanOnce", resourceCulture);

	internal static string GetOnlyCollectionCannotBeArray => ResourceManager.GetString("GetOnlyCollectionCannotBeArray", resourceCulture);

	internal static string HasActionLinkRequiresBindToCollectionOfEntity => ResourceManager.GetString("HasActionLinkRequiresBindToCollectionOfEntity", resourceCulture);

	internal static string HasActionLinkRequiresBindToEntity => ResourceManager.GetString("HasActionLinkRequiresBindToEntity", resourceCulture);

	internal static string HasFunctionLinkRequiresBindToCollectionOfEntity => ResourceManager.GetString("HasFunctionLinkRequiresBindToCollectionOfEntity", resourceCulture);

	internal static string HasFunctionLinkRequiresBindToEntity => ResourceManager.GetString("HasFunctionLinkRequiresBindToEntity", resourceCulture);

	internal static string IdLinkNullForEntityIdHeader => ResourceManager.GetString("IdLinkNullForEntityIdHeader", resourceCulture);

	internal static string InvalidAttributeRoutingTemplateSegment => ResourceManager.GetString("InvalidAttributeRoutingTemplateSegment", resourceCulture);

	internal static string InvalidBatchReaderState => ResourceManager.GetString("InvalidBatchReaderState", resourceCulture);

	internal static string InvalidBindingParameterType => ResourceManager.GetString("InvalidBindingParameterType", resourceCulture);

	internal static string InvalidDollarId => ResourceManager.GetString("InvalidDollarId", resourceCulture);

	internal static string InvalidEntitySetName => ResourceManager.GetString("InvalidEntitySetName", resourceCulture);

	internal static string InvalidETagHandler => ResourceManager.GetString("InvalidETagHandler", resourceCulture);

	internal static string InvalidExpansionDepthValue => ResourceManager.GetString("InvalidExpansionDepthValue", resourceCulture);

	internal static string InvalidODataPathTemplate => ResourceManager.GetString("InvalidODataPathTemplate", resourceCulture);

	internal static string InvalidODataRouteOnAction => ResourceManager.GetString("InvalidODataRouteOnAction", resourceCulture);

	internal static string InvalidODataUntypedValue => ResourceManager.GetString("InvalidODataUntypedValue", resourceCulture);

	internal static string InvalidPathSegment => ResourceManager.GetString("InvalidPathSegment", resourceCulture);

	internal static string InvalidPropertyInfoForDynamicPropertyAnnotation => ResourceManager.GetString("InvalidPropertyInfoForDynamicPropertyAnnotation", resourceCulture);

	internal static string InvalidPropertyMapper => ResourceManager.GetString("InvalidPropertyMapper", resourceCulture);

	internal static string InvalidPropertyMapping => ResourceManager.GetString("InvalidPropertyMapping", resourceCulture);

	internal static string InvalidSingleQuoteCountForNonStringLiteral => ResourceManager.GetString("InvalidSingleQuoteCountForNonStringLiteral", resourceCulture);

	internal static string InvalidSingletonName => ResourceManager.GetString("InvalidSingletonName", resourceCulture);

	internal static string InvalidTimeZoneInfo => ResourceManager.GetString("InvalidTimeZoneInfo", resourceCulture);

	internal static string KeyTemplateMustBeInCurlyBraces => ResourceManager.GetString("KeyTemplateMustBeInCurlyBraces", resourceCulture);

	internal static string KeyValueCannotBeNull => ResourceManager.GetString("KeyValueCannotBeNull", resourceCulture);

	internal static string LambdaExpressionMustHaveExactlyOneParameter => ResourceManager.GetString("LambdaExpressionMustHaveExactlyOneParameter", resourceCulture);

	internal static string LambdaExpressionMustHaveExactlyTwoParameters => ResourceManager.GetString("LambdaExpressionMustHaveExactlyTwoParameters", resourceCulture);

	internal static string LiteralHasABadFormat => ResourceManager.GetString("LiteralHasABadFormat", resourceCulture);

	internal static string ManyNavigationPropertiesCannotBeChanged => ResourceManager.GetString("ManyNavigationPropertiesCannotBeChanged", resourceCulture);

	internal static string ManyToManyNavigationPropertyMustReturnCollection => ResourceManager.GetString("ManyToManyNavigationPropertyMustReturnCollection", resourceCulture);

	internal static string MappingDoesNotContainResourceType => ResourceManager.GetString("MappingDoesNotContainResourceType", resourceCulture);

	internal static string MaxAnyAllExpressionLimitExceeded => ResourceManager.GetString("MaxAnyAllExpressionLimitExceeded", resourceCulture);

	internal static string MaxExpandDepthExceeded => ResourceManager.GetString("MaxExpandDepthExceeded", resourceCulture);

	internal static string MaxNodeLimitExceeded => ResourceManager.GetString("MaxNodeLimitExceeded", resourceCulture);

	internal static string MemberExpressionsMustBeBoundToLambdaParameter => ResourceManager.GetString("MemberExpressionsMustBeBoundToLambdaParameter", resourceCulture);

	internal static string MemberExpressionsMustBeProperties => ResourceManager.GetString("MemberExpressionsMustBeProperties", resourceCulture);

	internal static string ModelBinderUtil_ModelMetadataCannotBeNull => ResourceManager.GetString("ModelBinderUtil_ModelMetadataCannotBeNull", resourceCulture);

	internal static string ModelBinderUtil_ValueCannotBeEnum => ResourceManager.GetString("ModelBinderUtil_ValueCannotBeEnum", resourceCulture);

	internal static string ModelMissingFromReadContext => ResourceManager.GetString("ModelMissingFromReadContext", resourceCulture);

	internal static string MoreThanOneDynamicPropertyContainerFound => ResourceManager.GetString("MoreThanOneDynamicPropertyContainerFound", resourceCulture);

	internal static string MoreThanOneOperationFound => ResourceManager.GetString("MoreThanOneOperationFound", resourceCulture);

	internal static string MoreThanOneOverloadActionBoundToSameTypeFound => ResourceManager.GetString("MoreThanOneOverloadActionBoundToSameTypeFound", resourceCulture);

	internal static string MoreThanOneUnboundActionFound => ResourceManager.GetString("MoreThanOneUnboundActionFound", resourceCulture);

	internal static string MultipleAttributesFound => ResourceManager.GetString("MultipleAttributesFound", resourceCulture);

	internal static string MultipleMatchingClrTypesForEdmType => ResourceManager.GetString("MultipleMatchingClrTypesForEdmType", resourceCulture);

	internal static string MustBeCollectionProperty => ResourceManager.GetString("MustBeCollectionProperty", resourceCulture);

	internal static string MustBeComplexProperty => ResourceManager.GetString("MustBeComplexProperty", resourceCulture);

	internal static string MustBeDateTimeProperty => ResourceManager.GetString("MustBeDateTimeProperty", resourceCulture);

	internal static string MustBeEnumProperty => ResourceManager.GetString("MustBeEnumProperty", resourceCulture);

	internal static string MustBeNavigationProperty => ResourceManager.GetString("MustBeNavigationProperty", resourceCulture);

	internal static string MustBePrimitiveProperty => ResourceManager.GetString("MustBePrimitiveProperty", resourceCulture);

	internal static string MustBePrimitiveType => ResourceManager.GetString("MustBePrimitiveType", resourceCulture);

	internal static string MustBeTimeSpanProperty => ResourceManager.GetString("MustBeTimeSpanProperty", resourceCulture);

	internal static string MustHaveMatchingMultiplicity => ResourceManager.GetString("MustHaveMatchingMultiplicity", resourceCulture);

	internal static string NavigationPropertyBindingPathIsNotValid => ResourceManager.GetString("NavigationPropertyBindingPathIsNotValid", resourceCulture);

	internal static string NavigationPropertyBindingPathNotInHierarchy => ResourceManager.GetString("NavigationPropertyBindingPathNotInHierarchy", resourceCulture);

	internal static string NavigationPropertyBindingPathNotSupported => ResourceManager.GetString("NavigationPropertyBindingPathNotSupported", resourceCulture);

	internal static string NavigationPropertyNotInHierarchy => ResourceManager.GetString("NavigationPropertyNotInHierarchy", resourceCulture);

	internal static string NavigationSourceMissingDuringDeserialization => ResourceManager.GetString("NavigationSourceMissingDuringDeserialization", resourceCulture);

	internal static string NavigationSourceMissingDuringSerialization => ResourceManager.GetString("NavigationSourceMissingDuringSerialization", resourceCulture);

	internal static string NavigationSourceTypeHasNoKeys => ResourceManager.GetString("NavigationSourceTypeHasNoKeys", resourceCulture);

	internal static string NestedCollectionsNotSupported => ResourceManager.GetString("NestedCollectionsNotSupported", resourceCulture);

	internal static string NestedPropertyNotfound => ResourceManager.GetString("NestedPropertyNotfound", resourceCulture);

	internal static string NoKeyNameFoundInSegment => ResourceManager.GetString("NoKeyNameFoundInSegment", resourceCulture);

	internal static string NoMatchingIEdmTypeFound => ResourceManager.GetString("NoMatchingIEdmTypeFound", resourceCulture);

	internal static string NoMatchingResource => ResourceManager.GetString("NoMatchingResource", resourceCulture);

	internal static string NonNullUriRequiredForMediaTypeMapping => ResourceManager.GetString("NonNullUriRequiredForMediaTypeMapping", resourceCulture);

	internal static string NoNonODataHttpRouteRegistered => ResourceManager.GetString("NoNonODataHttpRouteRegistered", resourceCulture);

	internal static string NonSelectExpandOnSingleEntity => ResourceManager.GetString("NonSelectExpandOnSingleEntity", resourceCulture);

	internal static string NoRoutingHandlerToSelectAction => ResourceManager.GetString("NoRoutingHandlerToSelectAction", resourceCulture);

	internal static string NotAllowedArithmeticOperator => ResourceManager.GetString("NotAllowedArithmeticOperator", resourceCulture);

	internal static string NotAllowedFunction => ResourceManager.GetString("NotAllowedFunction", resourceCulture);

	internal static string NotAllowedLogicalOperator => ResourceManager.GetString("NotAllowedLogicalOperator", resourceCulture);

	internal static string NotAllowedOrderByProperty => ResourceManager.GetString("NotAllowedOrderByProperty", resourceCulture);

	internal static string NotAllowedQueryOption => ResourceManager.GetString("NotAllowedQueryOption", resourceCulture);

	internal static string NotCountableEntitySetUsedForCount => ResourceManager.GetString("NotCountableEntitySetUsedForCount", resourceCulture);

	internal static string NotCountablePropertyUsedForCount => ResourceManager.GetString("NotCountablePropertyUsedForCount", resourceCulture);

	internal static string NotExpandablePropertyUsedInExpand => ResourceManager.GetString("NotExpandablePropertyUsedInExpand", resourceCulture);

	internal static string NotFilterablePropertyUsedInFilter => ResourceManager.GetString("NotFilterablePropertyUsedInFilter", resourceCulture);

	internal static string NotNavigablePropertyUsedInNavigation => ResourceManager.GetString("NotNavigablePropertyUsedInNavigation", resourceCulture);

	internal static string NotSelectablePropertyUsedInSelect => ResourceManager.GetString("NotSelectablePropertyUsedInSelect", resourceCulture);

	internal static string NotSortablePropertyUsedInOrderBy => ResourceManager.GetString("NotSortablePropertyUsedInOrderBy", resourceCulture);

	internal static string NotSupportedTransformationKind => ResourceManager.GetString("NotSupportedTransformationKind", resourceCulture);

	internal static string NoValueLiteralFoundInSegment => ResourceManager.GetString("NoValueLiteralFoundInSegment", resourceCulture);

	internal static string NullContainer => ResourceManager.GetString("NullContainer", resourceCulture);

	internal static string NullContainerBuilder => ResourceManager.GetString("NullContainerBuilder", resourceCulture);

	internal static string NullElementInCollection => ResourceManager.GetString("NullElementInCollection", resourceCulture);

	internal static string NullETagHandler => ResourceManager.GetString("NullETagHandler", resourceCulture);

	internal static string NullOnNonNullableFunctionParameter => ResourceManager.GetString("NullOnNonNullableFunctionParameter", resourceCulture);

	internal static string Object_NotYetInitialized => ResourceManager.GetString("Object_NotYetInitialized", resourceCulture);

	internal static string ODataFunctionNotSupported => ResourceManager.GetString("ODataFunctionNotSupported", resourceCulture);

	internal static string ODataPathMissing => ResourceManager.GetString("ODataPathMissing", resourceCulture);

	internal static string ODataPathNotFound => ResourceManager.GetString("ODataPathNotFound", resourceCulture);

	internal static string OperationHasInvalidEntitySetPath => ResourceManager.GetString("OperationHasInvalidEntitySetPath", resourceCulture);

	internal static string OperationImportSegmentMustBeFunction => ResourceManager.GetString("OperationImportSegmentMustBeFunction", resourceCulture);

	internal static string OperationSegmentMustBeFunction => ResourceManager.GetString("OperationSegmentMustBeFunction", resourceCulture);

	internal static string OrderByClauseNotSupported => ResourceManager.GetString("OrderByClauseNotSupported", resourceCulture);

	internal static string OrderByDuplicateIt => ResourceManager.GetString("OrderByDuplicateIt", resourceCulture);

	internal static string OrderByDuplicateProperty => ResourceManager.GetString("OrderByDuplicateProperty", resourceCulture);

	internal static string OrderByNodeCountExceeded => ResourceManager.GetString("OrderByNodeCountExceeded", resourceCulture);

	internal static string ParameterAliasMustBeInCurlyBraces => ResourceManager.GetString("ParameterAliasMustBeInCurlyBraces", resourceCulture);

	internal static string ParameterTypeIsNotCollection => ResourceManager.GetString("ParameterTypeIsNotCollection", resourceCulture);

	internal static string PropertyAlreadyDefinedInDerivedType => ResourceManager.GetString("PropertyAlreadyDefinedInDerivedType", resourceCulture);

	internal static string PropertyDoesNotBelongToType => ResourceManager.GetString("PropertyDoesNotBelongToType", resourceCulture);

	internal static string PropertyIsNotCollection => ResourceManager.GetString("PropertyIsNotCollection", resourceCulture);

	internal static string PropertyMustBeDateTimeOffsetOrDate => ResourceManager.GetString("PropertyMustBeDateTimeOffsetOrDate", resourceCulture);

	internal static string PropertyMustBeEnum => ResourceManager.GetString("PropertyMustBeEnum", resourceCulture);

	internal static string PropertyMustBeString => ResourceManager.GetString("PropertyMustBeString", resourceCulture);

	internal static string PropertyMustBeStringLengthOne => ResourceManager.GetString("PropertyMustBeStringLengthOne", resourceCulture);

	internal static string PropertyMustBeStringMaxLengthOne => ResourceManager.GetString("PropertyMustBeStringMaxLengthOne", resourceCulture);

	internal static string PropertyMustBeTimeOfDay => ResourceManager.GetString("PropertyMustBeTimeOfDay", resourceCulture);

	internal static string PropertyMustHavePublicGetterAndSetter => ResourceManager.GetString("PropertyMustHavePublicGetterAndSetter", resourceCulture);

	internal static string PropertyNotFound => ResourceManager.GetString("PropertyNotFound", resourceCulture);

	internal static string QueryCannotBeEmpty => ResourceManager.GetString("QueryCannotBeEmpty", resourceCulture);

	internal static string QueryGetModelMustNotReturnNull => ResourceManager.GetString("QueryGetModelMustNotReturnNull", resourceCulture);

	internal static string QueryingRequiresObjectContent => ResourceManager.GetString("QueryingRequiresObjectContent", resourceCulture);

	internal static string QueryNodeBindingNotSupported => ResourceManager.GetString("QueryNodeBindingNotSupported", resourceCulture);

	internal static string QueryNodeValidationNotSupported => ResourceManager.GetString("QueryNodeValidationNotSupported", resourceCulture);

	internal static string QueryParameterNotSupported => ResourceManager.GetString("QueryParameterNotSupported", resourceCulture);

	internal static string ReadFromStreamAsyncMustHaveRequest => ResourceManager.GetString("ReadFromStreamAsyncMustHaveRequest", resourceCulture);

	internal static string RebindingNotSupported => ResourceManager.GetString("RebindingNotSupported", resourceCulture);

	internal static string RecursiveComplexTypesNotAllowed => ResourceManager.GetString("RecursiveComplexTypesNotAllowed", resourceCulture);

	internal static string ReferentialConstraintAlreadyConfigured => ResourceManager.GetString("ReferentialConstraintAlreadyConfigured", resourceCulture);

	internal static string ReferentialConstraintOnManyNavigationPropertyNotSupported => ResourceManager.GetString("ReferentialConstraintOnManyNavigationPropertyNotSupported", resourceCulture);

	internal static string ReferentialConstraintPropertyTypeNotValid => ResourceManager.GetString("ReferentialConstraintPropertyTypeNotValid", resourceCulture);

	internal static string RequestContainerAlreadyExists => ResourceManager.GetString("RequestContainerAlreadyExists", resourceCulture);

	internal static string RequestMustContainConfiguration => ResourceManager.GetString("RequestMustContainConfiguration", resourceCulture);

	internal static string RequestMustHaveModel => ResourceManager.GetString("RequestMustHaveModel", resourceCulture);

	internal static string RequestMustHaveODataRouteName => ResourceManager.GetString("RequestMustHaveODataRouteName", resourceCulture);

	internal static string RequestNotActionInvocation => ResourceManager.GetString("RequestNotActionInvocation", resourceCulture);

	internal static string RequestUriTooShortForODataPath => ResourceManager.GetString("RequestUriTooShortForODataPath", resourceCulture);

	internal static string ResourceTypeNotInModel => ResourceManager.GetString("ResourceTypeNotInModel", resourceCulture);

	internal static string ReturnEntityCollectionWithoutEntitySet => ResourceManager.GetString("ReturnEntityCollectionWithoutEntitySet", resourceCulture);

	internal static string ReturnEntityWithoutEntitySet => ResourceManager.GetString("ReturnEntityWithoutEntitySet", resourceCulture);

	internal static string RootElementNameMissing => ResourceManager.GetString("RootElementNameMissing", resourceCulture);

	internal static string RoutePrefixStartsWithSlash => ResourceManager.GetString("RoutePrefixStartsWithSlash", resourceCulture);

	internal static string SelectExpandEmptyOrNull => ResourceManager.GetString("SelectExpandEmptyOrNull", resourceCulture);

	internal static string SelectionTypeNotSupported => ResourceManager.GetString("SelectionTypeNotSupported", resourceCulture);

	internal static string SelectNonEntity => ResourceManager.GetString("SelectNonEntity", resourceCulture);

	internal static string SingleResultHasMoreThanOneEntity => ResourceManager.GetString("SingleResultHasMoreThanOneEntity", resourceCulture);

	internal static string SingletonAlreadyConfiguredDifferentEntityType => ResourceManager.GetString("SingletonAlreadyConfiguredDifferentEntityType", resourceCulture);

	internal static string SingletonNameAlreadyConfiguredAsEntitySet => ResourceManager.GetString("SingletonNameAlreadyConfiguredAsEntitySet", resourceCulture);

	internal static string SkipTopLimitExceeded => ResourceManager.GetString("SkipTopLimitExceeded", resourceCulture);

	internal static string TargetEntityTypeMissing => ResourceManager.GetString("TargetEntityTypeMissing", resourceCulture);

	internal static string TargetKindNotImplemented => ResourceManager.GetString("TargetKindNotImplemented", resourceCulture);

	internal static string TypeCannotBeComplexWasEntity => ResourceManager.GetString("TypeCannotBeComplexWasEntity", resourceCulture);

	internal static string TypeCannotBeDeserialized => ResourceManager.GetString("TypeCannotBeDeserialized", resourceCulture);

	internal static string TypeCannotBeEntityWasComplex => ResourceManager.GetString("TypeCannotBeEntityWasComplex", resourceCulture);

	internal static string TypeCannotBeEnum => ResourceManager.GetString("TypeCannotBeEnum", resourceCulture);

	internal static string TypeCannotBeSerialized => ResourceManager.GetString("TypeCannotBeSerialized", resourceCulture);

	internal static string TypeDoesNotInheritFromBaseType => ResourceManager.GetString("TypeDoesNotInheritFromBaseType", resourceCulture);

	internal static string TypeMustBeEntity => ResourceManager.GetString("TypeMustBeEntity", resourceCulture);

	internal static string TypeMustBeEnumOrNullableEnum => ResourceManager.GetString("TypeMustBeEnumOrNullableEnum", resourceCulture);

	internal static string TypeMustBeResourceSet => ResourceManager.GetString("TypeMustBeResourceSet", resourceCulture);

	internal static string TypeOfDynamicPropertyNotSupported => ResourceManager.GetString("TypeOfDynamicPropertyNotSupported", resourceCulture);

	internal static string UnableToDetermineBaseUrl => ResourceManager.GetString("UnableToDetermineBaseUrl", resourceCulture);

	internal static string UnableToDetermineMetadataUrl => ResourceManager.GetString("UnableToDetermineMetadataUrl", resourceCulture);

	internal static string UnaryNodeValidationNotSupported => ResourceManager.GetString("UnaryNodeValidationNotSupported", resourceCulture);

	internal static string UnexpectedElementType => ResourceManager.GetString("UnexpectedElementType", resourceCulture);

	internal static string UnresolvedPathSegmentInTemplate => ResourceManager.GetString("UnresolvedPathSegmentInTemplate", resourceCulture);

	internal static string UnsupportedEdmType => ResourceManager.GetString("UnsupportedEdmType", resourceCulture);

	internal static string UnsupportedEdmTypeKind => ResourceManager.GetString("UnsupportedEdmTypeKind", resourceCulture);

	internal static string UnsupportedExpressionNodeType => ResourceManager.GetString("UnsupportedExpressionNodeType", resourceCulture);

	internal static string UnsupportedExpressionNodeTypeWithName => ResourceManager.GetString("UnsupportedExpressionNodeTypeWithName", resourceCulture);

	internal static string UnsupportedSelectExpandPath => ResourceManager.GetString("UnsupportedSelectExpandPath", resourceCulture);

	internal static string UnterminatedStringLiteral => ResourceManager.GetString("UnterminatedStringLiteral", resourceCulture);

	internal static string UriFunctionClrBinderAlreadyBound => ResourceManager.GetString("UriFunctionClrBinderAlreadyBound", resourceCulture);

	internal static string UriQueryStringInvalid => ResourceManager.GetString("UriQueryStringInvalid", resourceCulture);

	internal static string UrlHelperNull => ResourceManager.GetString("UrlHelperNull", resourceCulture);

	internal static string ValueIsInvalid => ResourceManager.GetString("ValueIsInvalid", resourceCulture);

	internal static string WriteObjectInlineNotSupported => ResourceManager.GetString("WriteObjectInlineNotSupported", resourceCulture);

	internal static string WriteObjectNotSupported => ResourceManager.GetString("WriteObjectNotSupported", resourceCulture);

	internal static string WriteToStreamAsyncMustHaveRequest => ResourceManager.GetString("WriteToStreamAsyncMustHaveRequest", resourceCulture);

	internal SRResources()
	{
	}
}
