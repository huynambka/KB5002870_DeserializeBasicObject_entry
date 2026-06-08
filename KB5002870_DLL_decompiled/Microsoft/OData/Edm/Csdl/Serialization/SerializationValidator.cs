using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Serialization;

internal static class SerializationValidator
{
	private static readonly ValidationRule<IEdmTypeReference> TypeReferenceTargetMustHaveValidName = new ValidationRule<IEdmTypeReference>(delegate(ValidationContext context, IEdmTypeReference typeReference)
	{
		if (typeReference.Definition is IEdmSchemaType element && !EdmUtil.IsQualifiedName(element.FullName()))
		{
			context.AddError(typeReference.Location(), EdmErrorCode.ReferencedTypeMustHaveValidName, Strings.Serializer_ReferencedTypeMustHaveValidName(element.FullName()));
		}
	});

	private static readonly ValidationRule<IEdmEntityReferenceType> EntityReferenceTargetMustHaveValidName = new ValidationRule<IEdmEntityReferenceType>(delegate(ValidationContext context, IEdmEntityReferenceType entityReference)
	{
		if (!EdmUtil.IsQualifiedName(entityReference.EntityType.FullName()))
		{
			context.AddError(entityReference.Location(), EdmErrorCode.ReferencedTypeMustHaveValidName, Strings.Serializer_ReferencedTypeMustHaveValidName(entityReference.EntityType.FullName()));
		}
	});

	private static readonly ValidationRule<IEdmEntitySet> EntitySetTypeMustHaveValidName = new ValidationRule<IEdmEntitySet>(delegate(ValidationContext context, IEdmEntitySet set)
	{
		if (!EdmUtil.IsQualifiedName(set.EntityType().FullName()))
		{
			context.AddError(set.Location(), EdmErrorCode.ReferencedTypeMustHaveValidName, Strings.Serializer_ReferencedTypeMustHaveValidName(set.EntityType().FullName()));
		}
	});

	private static readonly ValidationRule<IEdmStructuredType> StructuredTypeBaseTypeMustHaveValidName = new ValidationRule<IEdmStructuredType>(delegate(ValidationContext context, IEdmStructuredType type)
	{
		if (type.BaseType is IEdmSchemaType element && !EdmUtil.IsQualifiedName(element.FullName()))
		{
			context.AddError(type.Location(), EdmErrorCode.ReferencedTypeMustHaveValidName, Strings.Serializer_ReferencedTypeMustHaveValidName(element.FullName()));
		}
	});

	private static readonly ValidationRule<IEdmVocabularyAnnotation> VocabularyAnnotationOutOfLineMustHaveValidTargetName = new ValidationRule<IEdmVocabularyAnnotation>(delegate(ValidationContext context, IEdmVocabularyAnnotation annotation)
	{
		EdmVocabularyAnnotationSerializationLocation? serializationLocation = annotation.GetSerializationLocation(context.Model);
		if (serializationLocation == EdmVocabularyAnnotationSerializationLocation.OutOfLine && serializationLocation.HasValue && !EdmUtil.IsQualifiedName(annotation.TargetString()))
		{
			context.AddError(annotation.Location(), EdmErrorCode.InvalidName, Strings.Serializer_OutOfLineAnnotationTargetMustHaveValidName(EdmUtil.FullyQualifiedName(annotation.Target)));
		}
	});

	private static readonly ValidationRule<IEdmVocabularyAnnotation> VocabularyAnnotationMustHaveValidTermName = new ValidationRule<IEdmVocabularyAnnotation>(delegate(ValidationContext context, IEdmVocabularyAnnotation annotation)
	{
		if (!EdmUtil.IsQualifiedName(annotation.Term.FullName()))
		{
			context.AddError(annotation.Location(), EdmErrorCode.InvalidName, Strings.Serializer_OutOfLineAnnotationTargetMustHaveValidName(annotation.Term.FullName()));
		}
	});

	private static ValidationRuleSet serializationRuleSet = new ValidationRuleSet(new ValidationRule[14]
	{
		TypeReferenceTargetMustHaveValidName,
		EntityReferenceTargetMustHaveValidName,
		EntitySetTypeMustHaveValidName,
		StructuredTypeBaseTypeMustHaveValidName,
		VocabularyAnnotationOutOfLineMustHaveValidTargetName,
		VocabularyAnnotationMustHaveValidTermName,
		ValidationRules.OperationImportEntitySetExpressionIsInvalid,
		ValidationRules.TypeMustNotHaveKindOfNone,
		ValidationRules.PrimitiveTypeMustNotHaveKindOfNone,
		ValidationRules.PropertyMustNotHaveKindOfNone,
		ValidationRules.SchemaElementMustNotHaveKindOfNone,
		ValidationRules.EntityContainerElementMustNotHaveKindOfNone,
		ValidationRules.EnumMustHaveIntegerUnderlyingType,
		ValidationRules.EnumMemberValueMustHaveSameTypeAsUnderlyingType
	});

	public static IEnumerable<EdmError> GetSerializationErrors(this IEdmModel root)
	{
		root.Validate(serializationRuleSet, out var errors);
		return errors.Where(SignificantToSerialization);
	}

	internal static bool SignificantToSerialization(EdmError error)
	{
		if (ValidationHelper.IsInterfaceCritical(error))
		{
			return true;
		}
		switch (error.ErrorCode)
		{
		case EdmErrorCode.InvalidName:
		case EdmErrorCode.NameTooLong:
		case EdmErrorCode.OperationImportEntitySetExpressionIsInvalid:
		case EdmErrorCode.SystemNamespaceEncountered:
		case EdmErrorCode.InvalidNamespaceName:
		case EdmErrorCode.OperationImportParameterIncorrectType:
		case EdmErrorCode.EnumMemberValueOutOfRange:
		case EdmErrorCode.ReferencedTypeMustHaveValidName:
		case EdmErrorCode.InvalidOperationImportParameterMode:
		case EdmErrorCode.TypeMustNotHaveKindOfNone:
		case EdmErrorCode.PrimitiveTypeMustNotHaveKindOfNone:
		case EdmErrorCode.PropertyMustNotHaveKindOfNone:
		case EdmErrorCode.SchemaElementMustNotHaveKindOfNone:
		case EdmErrorCode.EntityContainerElementMustNotHaveKindOfNone:
		case EdmErrorCode.BinaryValueCannotHaveEmptyValue:
		case EdmErrorCode.EnumMustHaveIntegerUnderlyingType:
			return true;
		default:
			return false;
		}
	}
}
