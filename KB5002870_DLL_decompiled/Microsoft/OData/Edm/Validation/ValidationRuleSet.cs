using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Validation;

public sealed class ValidationRuleSet : IEnumerable<ValidationRule>, IEnumerable
{
	private readonly Dictionary<Type, List<ValidationRule>> rules;

	private static readonly ValidationRuleSet BaseRuleSet = new ValidationRuleSet(new ValidationRule[87]
	{
		ValidationRules.EntityTypeKeyPropertyMustBelongToEntity,
		ValidationRules.StructuredTypePropertiesDeclaringTypeMustBeCorrect,
		ValidationRules.NamedElementNameMustNotBeEmptyOrWhiteSpace,
		ValidationRules.NamedElementNameIsTooLong,
		ValidationRules.NamedElementNameIsNotAllowed,
		ValidationRules.SchemaElementNamespaceIsNotAllowed,
		ValidationRules.SchemaElementNamespaceIsTooLong,
		ValidationRules.SchemaElementNamespaceMustNotBeEmptyOrWhiteSpace,
		ValidationRules.SchemaElementSystemNamespaceEncountered,
		ValidationRules.EntityContainerDuplicateEntityContainerMemberName,
		ValidationRules.EntityTypeDuplicatePropertyNameSpecifiedInEntityKey,
		ValidationRules.EntityTypeInvalidKeyNullablePart,
		ValidationRules.EntityTypeEntityKeyMustBeScalar,
		ValidationRules.EntityTypeInvalidKeyKeyDefinedInBaseClass,
		ValidationRules.EntityTypeKeyMissingOnEntityType,
		ValidationRules.StructuredTypeInvalidMemberNameMatchesTypeName,
		ValidationRules.StructuredTypePropertyNameAlreadyDefined,
		ValidationRules.StructuralPropertyInvalidPropertyType,
		ValidationRules.OperationParameterNameAlreadyDefinedDuplicate,
		ValidationRules.OperationImportEntityTypeDoesNotMatchEntitySet,
		ValidationRules.OperationImportCannotImportBoundOperation,
		ValidationRules.StructuredTypeBaseTypeMustBeSameKindAsDerivedKind,
		ValidationRules.NavigationPropertyWithRecursiveContainmentTargetMustBeOptional,
		ValidationRules.NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne,
		ValidationRules.NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne,
		ValidationRules.EntitySetTypeMustBeCollectionOfEntityType,
		ValidationRules.NavigationSourceInaccessibleEntityType,
		ValidationRules.StructuredTypeInaccessibleBaseType,
		ValidationRules.EntityReferenceTypeInaccessibleEntityType,
		ValidationRules.TypeReferenceInaccessibleSchemaType,
		ValidationRules.NavigationSourceTypeHasNoKeys,
		ValidationRules.DecimalTypeReferenceScaleOutOfRange,
		ValidationRules.BinaryTypeReferenceBinaryMaxLengthNegative,
		ValidationRules.StringTypeReferenceStringMaxLengthNegative,
		ValidationRules.EnumMemberValueMustHaveSameTypeAsUnderlyingType,
		ValidationRules.EnumTypeEnumMemberNameAlreadyDefined,
		ValidationRules.BoundOperationMustHaveParameters,
		ValidationRules.OperationEntitySetPathMustBeValid,
		ValidationRules.OperationReturnTypeEntityTypeMustBeValid,
		ValidationRules.OperationImportEntitySetExpressionIsInvalid,
		ValidationRules.FunctionImportWithParameterShouldNotBeIncludedInServiceDocument,
		ValidationRules.BinaryTypeReferenceBinaryUnboundedNotValidForMaxLength,
		ValidationRules.StringTypeReferenceStringUnboundedNotValidForMaxLength,
		ValidationRules.ImmediateValueAnnotationElementAnnotationIsValid,
		ValidationRules.VocabularyAnnotationAssertCorrectExpressionType,
		ValidationRules.IfExpressionAssertCorrectTestType,
		ValidationRules.CollectionExpressionAllElementsCorrectType,
		ValidationRules.RecordExpressionPropertiesMatchType,
		ValidationRules.NavigationPropertyDependentPropertiesMustBelongToDependentEntity,
		ValidationRules.NavigationPropertyInvalidOperationMultipleEndsInAssociatedNavigationProperties,
		ValidationRules.NavigationPropertyEndWithManyMultiplicityCannotHaveOperationsSpecified,
		ValidationRules.NavigationPropertyPartnerPathShouldBeResolvable,
		ValidationRules.NavigationPropertyTypeMismatchRelationshipConstraint,
		ValidationRules.NavigationPropertyDuplicateDependentProperty,
		ValidationRules.NavigationPropertyPrincipalEndMultiplicity,
		ValidationRules.NavigationPropertyDependentEndMultiplicity,
		ValidationRules.NavigationPropertyCorrectType,
		ValidationRules.NavigationPropertyBindingPathMustBeResolvable,
		ValidationRules.ImmediateValueAnnotationElementAnnotationHasNameAndNamespace,
		ValidationRules.OpenComplexTypeCannotHaveClosedDerivedComplexType,
		ValidationRules.FunctionApplicationExpressionParametersMatchAppliedFunction,
		ValidationRules.VocabularyAnnotatableNoDuplicateAnnotations,
		ValidationRules.TemporalTypeReferencePrecisionOutOfRange,
		ValidationRules.DecimalTypeReferencePrecisionOutOfRange,
		ValidationRules.ModelDuplicateEntityContainerName,
		ValidationRules.ModelBoundFunctionOverloadsMustHaveSameReturnType,
		ValidationRules.UnBoundFunctionOverloadsMustHaveIdenticalReturnTypes,
		ValidationRules.TypeMustNotHaveKindOfNone,
		ValidationRules.PrimitiveTypeMustNotHaveKindOfNone,
		ValidationRules.PropertyMustNotHaveKindOfNone,
		ValidationRules.SchemaElementMustNotHaveKindOfNone,
		ValidationRules.EntityContainerElementMustNotHaveKindOfNone,
		ValidationRules.PrimitiveValueValidForType,
		ValidationRules.EntitySetCanOnlyBeContainedByASingleNavigationProperty,
		ValidationRules.NavigationMappingMustBeBidirectional,
		ValidationRules.SingletonTypeMustBeEntityType,
		ValidationRules.NavigationPropertyMappingsMustBeUnique,
		ValidationRules.PropertyValueBindingValueIsCorrectType,
		ValidationRules.EnumMustHaveIntegerUnderlyingType,
		ValidationRules.AnnotationInaccessibleTerm,
		ValidationRules.ElementDirectValueAnnotationFullNameMustBeUnique,
		ValidationRules.VocabularyAnnotationInaccessibleTarget,
		ValidationRules.NavigationPropertyEntityMustNotIndirectlyContainItself,
		ValidationRules.EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet,
		ValidationRules.NavigationPropertyMappingMustPointToValidTargetForProperty,
		ValidationRules.DirectValueAnnotationHasXmlSerializableName,
		ValidationRules.FunctionMustHaveReturnType
	});

	private static readonly ValidationRuleSet V4RuleSet = new ValidationRuleSet(BaseRuleSet, new ValidationRule[2]
	{
		ValidationRules.OperationUnsupportedReturnType,
		ValidationRules.ModelDuplicateSchemaElementName
	});

	public ValidationRuleSet(IEnumerable<ValidationRule> baseSet, IEnumerable<ValidationRule> newRules)
		: this(EdmUtil.CheckArgumentNull(baseSet, "baseSet").Concat(EdmUtil.CheckArgumentNull(newRules, "newRules")))
	{
	}

	public ValidationRuleSet(IEnumerable<ValidationRule> rules)
	{
		EdmUtil.CheckArgumentNull(rules, "rules");
		this.rules = new Dictionary<Type, List<ValidationRule>>();
		foreach (ValidationRule rule in rules)
		{
			AddRule(rule);
		}
	}

	public static ValidationRuleSet GetEdmModelRuleSet(Version version)
	{
		if (version == EdmConstants.EdmVersion4)
		{
			return V4RuleSet;
		}
		throw new InvalidOperationException(Strings.Serializer_UnknownEdmVersion);
	}

	public IEnumerator<ValidationRule> GetEnumerator()
	{
		foreach (List<ValidationRule> ruleList in rules.Values)
		{
			foreach (ValidationRule item in ruleList)
			{
				yield return item;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal IEnumerable<ValidationRule> GetRules(Type t)
	{
		if (!rules.TryGetValue(t, out var value))
		{
			return Enumerable.Empty<ValidationRule>();
		}
		return value;
	}

	private void AddRule(ValidationRule rule)
	{
		if (!rules.TryGetValue(rule.ValidatedType, out var value))
		{
			value = new List<ValidationRule>();
			rules[rule.ValidatedType] = value;
		}
		if (value.Contains(rule))
		{
			throw new InvalidOperationException(Strings.RuleSet_DuplicateRulesExistInRuleSet);
		}
		value.Add(rule);
	}
}
