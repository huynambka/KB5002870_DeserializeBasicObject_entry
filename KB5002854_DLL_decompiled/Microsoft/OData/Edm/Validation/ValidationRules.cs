using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Csdl.CsdlSemantics;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Validation;

public static class ValidationRules
{
	internal class EdmTypeReferenceComparer : IEqualityComparer<IEdmTypeReference>
	{
		public bool Equals(IEdmTypeReference x, IEdmTypeReference y)
		{
			return x.IsEquivalentTo(y);
		}

		public int GetHashCode(IEdmTypeReference obj)
		{
			return obj.FullName()?.GetHashCode() ?? 0;
		}
	}

	public static readonly ValidationRule<IEdmElement> ElementDirectValueAnnotationFullNameMustBeUnique = new ValidationRule<IEdmElement>(delegate(ValidationContext context, IEdmElement item)
	{
		HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
		foreach (IEdmDirectValueAnnotation directValueAnnotation in context.Model.DirectValueAnnotationsManager.GetDirectValueAnnotations(item))
		{
			if (!hashSetInternal.Add(directValueAnnotation.NamespaceUri + ":" + directValueAnnotation.Name))
			{
				context.AddError(directValueAnnotation.Location(), EdmErrorCode.DuplicateDirectValueAnnotationFullName, Strings.EdmModel_Validator_Semantic_ElementDirectValueAnnotationFullNameMustBeUnique(directValueAnnotation.NamespaceUri, directValueAnnotation.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmNamedElement> NamedElementNameMustNotBeEmptyOrWhiteSpace = new ValidationRule<IEdmNamedElement>(delegate(ValidationContext context, IEdmNamedElement item)
	{
		if (EdmUtil.IsNullOrWhiteSpaceInternal(item.Name) || item.Name.Length == 0)
		{
			context.AddError(item.Location(), EdmErrorCode.InvalidName, Strings.EdmModel_Validator_Syntactic_MissingName);
		}
	});

	public static readonly ValidationRule<IEdmNamedElement> NamedElementNameIsTooLong = new ValidationRule<IEdmNamedElement>(delegate(ValidationContext context, IEdmNamedElement item)
	{
		if (!EdmUtil.IsNullOrWhiteSpaceInternal(item.Name) && item.Name.Length > 480)
		{
			context.AddError(item.Location(), EdmErrorCode.NameTooLong, Strings.EdmModel_Validator_Syntactic_EdmModel_NameIsTooLong(item.Name));
		}
	});

	public static readonly ValidationRule<IEdmNamedElement> NamedElementNameIsNotAllowed = new ValidationRule<IEdmNamedElement>(delegate(ValidationContext context, IEdmNamedElement item)
	{
		if (!(item is IEdmDirectValueAnnotation) && !EdmUtil.IsNullOrWhiteSpaceInternal(item.Name) && item.Name.Length <= 480 && item.Name.Length > 0 && !EdmUtil.IsValidUndottedName(item.Name))
		{
			context.AddError(item.Location(), EdmErrorCode.InvalidName, Strings.EdmModel_Validator_Syntactic_EdmModel_NameIsNotAllowed(item.Name));
		}
	});

	public static readonly ValidationRule<IEdmSchemaElement> SchemaElementNamespaceMustNotBeEmptyOrWhiteSpace = new ValidationRule<IEdmSchemaElement>(delegate(ValidationContext context, IEdmSchemaElement item)
	{
		if (EdmUtil.IsNullOrWhiteSpaceInternal(item.Namespace) || item.Namespace.Length == 0)
		{
			context.AddError(item.Location(), EdmErrorCode.InvalidNamespaceName, Strings.EdmModel_Validator_Syntactic_MissingNamespaceName);
		}
	});

	public static readonly ValidationRule<IEdmSchemaElement> SchemaElementNamespaceIsTooLong = new ValidationRule<IEdmSchemaElement>(delegate(ValidationContext context, IEdmSchemaElement item)
	{
		if (item.Namespace.Length > 512)
		{
			context.AddError(item.Location(), EdmErrorCode.InvalidNamespaceName, Strings.EdmModel_Validator_Syntactic_EdmModel_NamespaceNameIsTooLong(item.Namespace));
		}
	});

	public static readonly ValidationRule<IEdmSchemaElement> SchemaElementNamespaceIsNotAllowed = new ValidationRule<IEdmSchemaElement>(delegate(ValidationContext context, IEdmSchemaElement item)
	{
		if (item.Namespace.Length <= 512 && item.Namespace.Length > 0 && !EdmUtil.IsNullOrWhiteSpaceInternal(item.Namespace) && !EdmUtil.IsValidDottedName(item.Namespace))
		{
			context.AddError(item.Location(), EdmErrorCode.InvalidNamespaceName, Strings.EdmModel_Validator_Syntactic_EdmModel_NamespaceNameIsNotAllowed(item.Namespace));
		}
	});

	public static readonly ValidationRule<IEdmSchemaElement> SchemaElementSystemNamespaceEncountered = new ValidationRule<IEdmSchemaElement>(delegate(ValidationContext context, IEdmSchemaElement element)
	{
		if (ValidationHelper.IsEdmSystemNamespace(element.Namespace))
		{
			context.AddError(element.Location(), EdmErrorCode.SystemNamespaceEncountered, Strings.EdmModel_Validator_Semantic_SystemNamespaceEncountered(element.Namespace));
		}
	});

	public static readonly ValidationRule<IEdmSchemaElement> SchemaElementMustNotHaveKindOfNone = new ValidationRule<IEdmSchemaElement>(delegate(ValidationContext context, IEdmSchemaElement element)
	{
		if (element.SchemaElementKind == EdmSchemaElementKind.None && !context.IsBad(element))
		{
			context.AddError(element.Location(), EdmErrorCode.SchemaElementMustNotHaveKindOfNone, Strings.EdmModel_Validator_Semantic_SchemaElementMustNotHaveKindOfNone(element.FullName()));
		}
	});

	public static readonly ValidationRule<IEdmEntityContainerElement> EntityContainerElementMustNotHaveKindOfNone = new ValidationRule<IEdmEntityContainerElement>(delegate(ValidationContext context, IEdmEntityContainerElement element)
	{
		if (element.ContainerElementKind == EdmContainerElementKind.None && !context.IsBad(element))
		{
			context.AddError(element.Location(), EdmErrorCode.EntityContainerElementMustNotHaveKindOfNone, Strings.EdmModel_Validator_Semantic_EntityContainerElementMustNotHaveKindOfNone(element.Container.FullName() + '/' + element.Name));
		}
	});

	public static readonly ValidationRule<IEdmEntityContainer> EntityContainerDuplicateEntityContainerMemberName = new ValidationRule<IEdmEntityContainer>(delegate(ValidationContext context, IEdmEntityContainer entityContainer)
	{
		HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
		HashSetInternal<string> hashSetInternal2 = new HashSetInternal<string>();
		HashSetInternal<string> hashSetInternal3 = new HashSetInternal<string>();
		foreach (IEdmEntityContainerElement element5 in entityContainer.Elements)
		{
			bool flag = false;
			if (element5 is IEdmOperationImport edmOperationImport)
			{
				if (!hashSetInternal3.Contains(edmOperationImport.Name))
				{
					hashSetInternal3.Add(edmOperationImport.Name);
				}
				string text = edmOperationImport.Name + "_" + edmOperationImport.Operation.GetHashCode();
				if (hashSetInternal2.Contains(text))
				{
					flag = true;
				}
				else
				{
					hashSetInternal2.Add(text);
				}
				if (hashSetInternal.Contains(edmOperationImport.Name))
				{
					flag = true;
				}
			}
			else
			{
				if (hashSetInternal.Contains(element5.Name))
				{
					flag = true;
				}
				else
				{
					hashSetInternal.Add(element5.Name);
				}
				if (hashSetInternal3.Contains(element5.Name))
				{
					flag = true;
				}
			}
			if (flag)
			{
				context.AddError(element5.Location(), EdmErrorCode.DuplicateEntityContainerMemberName, Strings.EdmModel_Validator_Semantic_DuplicateEntityContainerMemberName(element5.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationSource> NavigationSourceTypeHasNoKeys = new ValidationRule<IEdmNavigationSource>(delegate(ValidationContext context, IEdmNavigationSource navigationSource)
	{
		IEdmEntityType edmEntityType = navigationSource.EntityType();
		if (edmEntityType != null && (navigationSource.EntityType().Key() == null || !navigationSource.EntityType().Key().Any()) && !context.IsBad(navigationSource.EntityType()))
		{
			string errorMessage = Strings.EdmModel_Validator_Semantic_NavigationSourceTypeHasNoKeys(navigationSource.Name, navigationSource.EntityType().Name);
			context.AddError(navigationSource.Location(), EdmErrorCode.NavigationSourceTypeHasNoKeys, errorMessage);
		}
	});

	public static readonly ValidationRule<IEdmNavigationSource> NavigationSourceInaccessibleEntityType = new ValidationRule<IEdmNavigationSource>(delegate(ValidationContext context, IEdmNavigationSource navigationSource)
	{
		IEdmEntityType edmEntityType = navigationSource.EntityType();
		if (edmEntityType != null && !context.IsBad(edmEntityType))
		{
			CheckForUnreacheableTypeError(context, edmEntityType, navigationSource.Location());
		}
	});

	public static readonly ValidationRule<IEdmNavigationSource> NavigationPropertyMappingsMustBeUnique = new ValidationRule<IEdmNavigationSource>(delegate(ValidationContext context, IEdmNavigationSource navigationSource)
	{
		HashSetInternal<KeyValuePair<IEdmNavigationProperty, string>> hashSetInternal = new HashSetInternal<KeyValuePair<IEdmNavigationProperty, string>>();
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding in navigationSource.NavigationPropertyBindings)
		{
			if (!hashSetInternal.Add(new KeyValuePair<IEdmNavigationProperty, string>(navigationPropertyBinding.NavigationProperty, navigationPropertyBinding.Path.Path)))
			{
				context.AddError(navigationSource.Location(), EdmErrorCode.DuplicateNavigationPropertyMapping, Strings.EdmModel_Validator_Semantic_DuplicateNavigationPropertyMapping(navigationSource.Name, navigationPropertyBinding.NavigationProperty.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationSource> NavigationPropertyMappingMustPointToValidTargetForProperty = new ValidationRule<IEdmNavigationSource>(delegate(ValidationContext context, IEdmNavigationSource navigationSource)
	{
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding2 in navigationSource.NavigationPropertyBindings)
		{
			if (!navigationPropertyBinding2.NavigationProperty.IsBad() && !navigationPropertyBinding2.Target.IsBad())
			{
				if (!navigationPropertyBinding2.Target.EntityType().IsOrInheritsFrom(navigationPropertyBinding2.NavigationProperty.ToEntityType()) && !navigationPropertyBinding2.NavigationProperty.ToEntityType().IsOrInheritsFrom(navigationPropertyBinding2.Target.EntityType()) && !context.IsBad(navigationPropertyBinding2.Target))
				{
					context.AddError(navigationSource.Location(), EdmErrorCode.NavigationPropertyMappingMustPointToValidTargetForProperty, Strings.EdmModel_Validator_Semantic_NavigationPropertyMappingMustPointToValidTargetForProperty(navigationPropertyBinding2.NavigationProperty.Name, navigationPropertyBinding2.Target.Name));
				}
				if (navigationPropertyBinding2.Target is IEdmSingleton && navigationPropertyBinding2.NavigationProperty.Type.Definition.TypeKind == EdmTypeKind.Collection)
				{
					context.AddError(navigationSource.Location(), EdmErrorCode.NavigationPropertyOfCollectionTypeMustNotTargetToSingleton, Strings.EdmModel_Validator_Semantic_NavigationPropertyOfCollectionTypeMustNotTargetToSingleton(navigationPropertyBinding2.NavigationProperty.Name, navigationPropertyBinding2.Target.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationSource> NavigationPropertyBindingPathMustBeResolvable = new ValidationRule<IEdmNavigationSource>(delegate(ValidationContext context, IEdmNavigationSource navigationSource)
	{
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding3 in navigationSource.NavigationPropertyBindings)
		{
			if (!navigationPropertyBinding3.NavigationProperty.IsBad() && !navigationPropertyBinding3.Target.IsBad() && !TryResolveNavigationPropertyBindingPath(context.Model, navigationSource, navigationPropertyBinding3))
			{
				context.AddError(navigationSource.Location(), EdmErrorCode.UnresolvedNavigationPropertyBindingPath, string.Format(CultureInfo.CurrentCulture, "The binding path {0} for navigation property {1} under navigation source {2} is not valid.", new object[3]
				{
					navigationPropertyBinding3.Path.Path,
					navigationPropertyBinding3.NavigationProperty.Name,
					navigationSource.Name
				}));
			}
		}
	});

	public static readonly ValidationRule<IEdmEntitySet> EntitySetCanOnlyBeContainedByASingleNavigationProperty = new ValidationRule<IEdmEntitySet>(delegate(ValidationContext context, IEdmEntitySet set)
	{
		bool flag = false;
		foreach (IEdmNavigationSource item2 in set.Container.Elements.OfType<IEdmNavigationSource>())
		{
			foreach (IEdmNavigationPropertyBinding navigationPropertyBinding4 in item2.NavigationPropertyBindings)
			{
				IEdmNavigationProperty navigationProperty = navigationPropertyBinding4.NavigationProperty;
				if (navigationPropertyBinding4.Target == set && navigationProperty.ContainsTarget)
				{
					if (flag)
					{
						context.AddError(set.Location(), EdmErrorCode.EntitySetCanOnlyBeContainedByASingleNavigationProperty, Strings.EdmModel_Validator_Semantic_EntitySetCanOnlyBeContainedByASingleNavigationProperty(set.Container.FullName() + "." + set.Name));
					}
					flag = true;
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationSource> NavigationMappingMustBeBidirectional = new ValidationRule<IEdmNavigationSource>(delegate(ValidationContext context, IEdmNavigationSource navigationSource)
	{
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding5 in navigationSource.NavigationPropertyBindings)
		{
			IEdmNavigationProperty navigationProperty = navigationPropertyBinding5.NavigationProperty;
			if (navigationProperty.Partner != null && !navigationProperty.IsBad())
			{
				IEdmNavigationSource edmNavigationSource = navigationPropertyBinding5.Target.FindNavigationTarget(navigationProperty.Partner, new EdmPathExpression(navigationProperty.Partner.Name));
				if (edmNavigationSource != null && !(edmNavigationSource is IEdmUnknownEntitySet) && !(edmNavigationSource is IEdmContainedEntitySet) && edmNavigationSource != navigationSource && navigationProperty.Partner.DeclaringEntityType().FindProperty(navigationProperty.Partner.Name) == navigationProperty.Partner)
				{
					context.AddError(navigationSource.Location(), EdmErrorCode.NavigationMappingMustBeBidirectional, Strings.EdmModel_Validator_Semantic_NavigationMappingMustBeBidirectional(navigationSource.Name, navigationProperty.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmEntitySet> EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet = new ValidationRule<IEdmEntitySet>(delegate(ValidationContext context, IEdmEntitySet set)
	{
		foreach (IEdmNavigationPropertyBinding navigationPropertyBinding6 in set.NavigationPropertyBindings)
		{
			if (navigationPropertyBinding6.NavigationProperty.ContainsTarget && navigationPropertyBinding6.NavigationProperty.DeclaringType.IsOrInheritsFrom(navigationPropertyBinding6.NavigationProperty.ToEntityType()) && navigationPropertyBinding6.Target != set)
			{
				context.AddError(set.Location(), EdmErrorCode.EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet, Strings.EdmModel_Validator_Semantic_EntitySetRecursiveNavigationPropertyMappingsMustPointBackToSourceEntitySet(navigationPropertyBinding6.NavigationProperty, set.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmEntitySet> EntitySetTypeMustBeCollectionOfEntityType = new ValidationRule<IEdmEntitySet>(delegate(ValidationContext context, IEdmEntitySet entitySet)
	{
		bool flag = false;
		if (entitySet.Type is IEdmCollectionType edmCollectionType)
		{
			flag = edmCollectionType.ElementType != null && edmCollectionType.ElementType.Definition is IEdmEntityType;
		}
		if (!flag)
		{
			string errorMessage = Strings.EdmModel_Validator_Semantic_EntitySetTypeMustBeCollectionOfEntityType(entitySet.Type.FullTypeName(), entitySet.Name);
			context.AddError(entitySet.Location(), EdmErrorCode.EntitySetTypeMustBeCollectionOfEntityType, errorMessage);
		}
	});

	public static readonly ValidationRule<IEdmSingleton> SingletonTypeMustBeEntityType = new ValidationRule<IEdmSingleton>(delegate(ValidationContext context, IEdmSingleton singleton)
	{
		if (!(singleton.Type is IEdmEntityType))
		{
			string errorMessage = Strings.EdmModel_Validator_Semantic_SingletonTypeMustBeEntityType(singleton.Type.FullTypeName(), singleton.Name);
			context.AddError(singleton.Location(), EdmErrorCode.SingletonTypeMustBeEntityType, errorMessage);
		}
	});

	public static readonly ValidationRule<IEdmStructuredType> StructuredTypeInvalidMemberNameMatchesTypeName = new ValidationRule<IEdmStructuredType>(delegate(ValidationContext context, IEdmStructuredType structuredType)
	{
		if (structuredType is IEdmSchemaType edmSchemaType)
		{
			List<IEdmProperty> list = structuredType.Properties().ToList();
			if (list.Count > 0)
			{
				foreach (IEdmProperty item3 in list)
				{
					if (item3 != null && item3.Name.EqualsOrdinal(edmSchemaType.Name))
					{
						context.AddError(item3.Location(), EdmErrorCode.BadProperty, Strings.EdmModel_Validator_Semantic_InvalidMemberNameMatchesTypeName(item3.Name));
					}
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmStructuredType> StructuredTypePropertyNameAlreadyDefined = new ValidationRule<IEdmStructuredType>(delegate(ValidationContext context, IEdmStructuredType structuredType)
	{
		HashSetInternal<string> memberNameList = new HashSetInternal<string>();
		foreach (IEdmProperty item4 in structuredType.Properties())
		{
			if (item4 != null)
			{
				ValidationHelper.AddMemberNameToHashSet(item4, memberNameList, context, EdmErrorCode.AlreadyDefined, Strings.EdmModel_Validator_Semantic_PropertyNameAlreadyDefined(item4.Name), !structuredType.DeclaredProperties.Contains(item4));
			}
		}
	});

	public static readonly ValidationRule<IEdmStructuredType> StructuredTypeBaseTypeMustBeSameKindAsDerivedKind = new ValidationRule<IEdmStructuredType>(delegate(ValidationContext context, IEdmStructuredType structuredType)
	{
		if (structuredType is IEdmSchemaType && structuredType.BaseType != null && structuredType.BaseType.TypeKind != structuredType.TypeKind)
		{
			context.AddError(structuredType.Location(), (structuredType.TypeKind == EdmTypeKind.Entity) ? EdmErrorCode.EntityMustHaveEntityBaseType : EdmErrorCode.ComplexTypeMustHaveComplexBaseType, Strings.EdmModel_Validator_Semantic_BaseTypeMustHaveSameTypeKind);
		}
	});

	public static readonly ValidationRule<IEdmStructuredType> StructuredTypeInaccessibleBaseType = new ValidationRule<IEdmStructuredType>(delegate(ValidationContext context, IEdmStructuredType structuredType)
	{
		if (structuredType.BaseType is IEdmSchemaType edmSchemaType && !context.IsBad(edmSchemaType))
		{
			CheckForUnreacheableTypeError(context, edmSchemaType, structuredType.Location());
		}
	});

	public static readonly ValidationRule<IEdmStructuredType> StructuredTypePropertiesDeclaringTypeMustBeCorrect = new ValidationRule<IEdmStructuredType>(delegate(ValidationContext context, IEdmStructuredType structuredType)
	{
		foreach (IEdmProperty declaredProperty in structuredType.DeclaredProperties)
		{
			if (declaredProperty != null && !declaredProperty.DeclaringType.Equals(structuredType))
			{
				context.AddError(declaredProperty.Location(), EdmErrorCode.DeclaringTypeMustBeCorrect, Strings.EdmModel_Validator_Semantic_DeclaringTypeMustBeCorrect(declaredProperty.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmEnumType> EnumTypeEnumMemberNameAlreadyDefined = new ValidationRule<IEdmEnumType>(delegate(ValidationContext context, IEdmEnumType enumType)
	{
		HashSetInternal<string> memberNameList = new HashSetInternal<string>();
		foreach (IEdmEnumMember member in enumType.Members)
		{
			if (member != null)
			{
				ValidationHelper.AddMemberNameToHashSet(member, memberNameList, context, EdmErrorCode.AlreadyDefined, Strings.EdmModel_Validator_Semantic_EnumMemberNameAlreadyDefined(member.Name), suppressError: false);
			}
		}
	});

	public static readonly ValidationRule<IEdmEnumType> EnumMustHaveIntegerUnderlyingType = new ValidationRule<IEdmEnumType>(delegate(ValidationContext context, IEdmEnumType enumType)
	{
		if (!enumType.UnderlyingType.PrimitiveKind.IsIntegral() && !context.IsBad(enumType.UnderlyingType))
		{
			context.AddError(enumType.Location(), EdmErrorCode.EnumMustHaveIntegerUnderlyingType, Strings.EdmModel_Validator_Semantic_EnumMustHaveIntegralUnderlyingType(enumType.FullName()));
		}
	});

	public static readonly ValidationRule<IEdmEnumMember> EnumMemberValueMustHaveSameTypeAsUnderlyingType = new ValidationRule<IEdmEnumMember>(delegate(ValidationContext context, IEdmEnumMember enumMember)
	{
		if (!context.IsBad(enumMember.DeclaringType) && !context.IsBad(enumMember.DeclaringType.UnderlyingType))
		{
			IEdmPrimitiveValue expression = new EdmIntegerConstant(enumMember.Value.Value);
			if (!expression.TryCastPrimitiveAsType(enumMember.DeclaringType.UnderlyingType.GetPrimitiveTypeReference(isNullable: false), out var _))
			{
				context.AddError(enumMember.Location(), EdmErrorCode.EnumMemberValueOutOfRange, Strings.EdmModel_Validator_Semantic_EnumMemberValueOutOfRange(enumMember.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmEntityType> EntityTypeDuplicatePropertyNameSpecifiedInEntityKey = new ValidationRule<IEdmEntityType>(delegate(ValidationContext context, IEdmEntityType entityType)
	{
		if (entityType.DeclaredKey != null)
		{
			HashSetInternal<string> memberNameList = new HashSetInternal<string>();
			foreach (IEdmStructuralProperty item5 in entityType.DeclaredKey)
			{
				ValidationHelper.AddMemberNameToHashSet(item5, memberNameList, context, EdmErrorCode.DuplicatePropertySpecifiedInEntityKey, Strings.EdmModel_Validator_Semantic_DuplicatePropertyNameSpecifiedInEntityKey(entityType.Name, item5.Name), suppressError: false);
			}
		}
	});

	public static readonly ValidationRule<IEdmEntityType> EntityTypeInvalidKeyNullablePart = new ValidationRule<IEdmEntityType>(delegate(ValidationContext context, IEdmEntityType entityType)
	{
		if (entityType.Key() != null)
		{
			foreach (IEdmStructuralProperty item6 in entityType.Key())
			{
				if (item6.Type.IsPrimitive() && item6.Type.IsNullable)
				{
					context.AddError(item6.Location(), EdmErrorCode.InvalidKey, Strings.EdmModel_Validator_Semantic_InvalidKeyNullablePart(item6.Name, entityType.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmEntityType> EntityTypeEntityKeyMustBeScalar = new ValidationRule<IEdmEntityType>(delegate(ValidationContext context, IEdmEntityType entityType)
	{
		if (entityType.Key() != null)
		{
			foreach (IEdmStructuralProperty item7 in entityType.Key())
			{
				if (!item7.Type.IsPrimitive() && !item7.Type.IsEnum() && !context.IsBad(item7))
				{
					context.AddError(item7.Location(), EdmErrorCode.EntityKeyMustBeScalar, Strings.EdmModel_Validator_Semantic_EntityKeyMustBeScalar(item7.Name, entityType.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmEntityType> EntityTypeInvalidKeyKeyDefinedInBaseClass = new ValidationRule<IEdmEntityType>(delegate(ValidationContext context, IEdmEntityType entityType)
	{
		if (entityType.BaseType != null && entityType.DeclaredKey != null && entityType.BaseType.TypeKind == EdmTypeKind.Entity && entityType.BaseEntityType().DeclaredKey != null)
		{
			context.AddError(entityType.Location(), EdmErrorCode.InvalidKey, Strings.EdmModel_Validator_Semantic_InvalidKeyKeyDefinedInBaseClass(entityType.Name, entityType.BaseEntityType().Name));
		}
	});

	public static readonly ValidationRule<IEdmEntityType> EntityTypeKeyMissingOnEntityType = new ValidationRule<IEdmEntityType>(delegate(ValidationContext context, IEdmEntityType entityType)
	{
		IEnumerable<IEdmStructuralProperty> enumerable = entityType.Key();
		if ((enumerable == null || !enumerable.Any()) && entityType.BaseType == null && !entityType.IsAbstract)
		{
			context.AddError(entityType.Location(), EdmErrorCode.KeyMissingOnEntityType, Strings.EdmModel_Validator_Semantic_KeyMissingOnEntityType(entityType.Name));
		}
	});

	public static readonly ValidationRule<IEdmEntityType> EntityTypeKeyPropertyMustBelongToEntity = new ValidationRule<IEdmEntityType>(delegate(ValidationContext context, IEdmEntityType entityType)
	{
		if (entityType.DeclaredKey != null)
		{
			foreach (IEdmStructuralProperty item8 in entityType.DeclaredKey)
			{
				if (item8.DeclaringType != entityType && !context.IsBad(item8))
				{
					context.AddError(entityType.Location(), EdmErrorCode.KeyPropertyMustBelongToEntity, Strings.EdmModel_Validator_Semantic_KeyPropertyMustBelongToEntity(item8.Name, entityType.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmEntityReferenceType> EntityReferenceTypeInaccessibleEntityType = new ValidationRule<IEdmEntityReferenceType>(delegate(ValidationContext context, IEdmEntityReferenceType entityReferenceType)
	{
		if (!context.IsBad(entityReferenceType.EntityType))
		{
			CheckForUnreacheableTypeError(context, entityReferenceType.EntityType, entityReferenceType.Location());
		}
	});

	public static readonly ValidationRule<IEdmType> TypeMustNotHaveKindOfNone = new ValidationRule<IEdmType>(delegate(ValidationContext context, IEdmType type)
	{
		if (type.TypeKind == EdmTypeKind.None && !context.IsBad(type))
		{
			context.AddError(type.Location(), EdmErrorCode.TypeMustNotHaveKindOfNone, Strings.EdmModel_Validator_Semantic_TypeMustNotHaveKindOfNone);
		}
	});

	public static readonly ValidationRule<IEdmPrimitiveType> PrimitiveTypeMustNotHaveKindOfNone = new ValidationRule<IEdmPrimitiveType>(delegate(ValidationContext context, IEdmPrimitiveType type)
	{
		if (type.PrimitiveKind == EdmPrimitiveTypeKind.None && !context.IsBad(type))
		{
			context.AddError(type.Location(), EdmErrorCode.PrimitiveTypeMustNotHaveKindOfNone, Strings.EdmModel_Validator_Semantic_PrimitiveTypeMustNotHaveKindOfNone(type.FullName()));
		}
	});

	public static readonly ValidationRule<IEdmComplexType> OpenComplexTypeCannotHaveClosedDerivedComplexType = new ValidationRule<IEdmComplexType>(delegate(ValidationContext context, IEdmComplexType complexType)
	{
		if (complexType.BaseType != null && complexType.BaseType.IsOpen && !complexType.IsOpen)
		{
			context.AddError(complexType.Location(), EdmErrorCode.InvalidAbstractComplexType, Strings.EdmModel_Validator_Semantic_BaseTypeOfOpenTypeMustBeOpen(complexType.FullName()));
		}
	});

	public static readonly ValidationRule<IEdmStructuralProperty> StructuralPropertyInvalidPropertyType = new ValidationRule<IEdmStructuralProperty>(delegate(ValidationContext context, IEdmStructuralProperty property)
	{
		IEdmType edmType = ((!property.Type.IsCollection()) ? property.Type.Definition : property.Type.AsCollection().ElementType().Definition);
		if (edmType.TypeKind != EdmTypeKind.Primitive && edmType.TypeKind != EdmTypeKind.Enum && edmType.TypeKind != EdmTypeKind.Untyped && edmType.TypeKind != EdmTypeKind.Complex && !context.IsBad(edmType))
		{
			context.AddError(property.Location(), EdmErrorCode.InvalidPropertyType, Strings.EdmModel_Validator_Semantic_InvalidPropertyType(property.Type.TypeKind().ToString()));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyInvalidOperationMultipleEndsInAssociatedNavigationProperties = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty navigationProperty)
	{
		if (navigationProperty.OnDelete != EdmOnDeleteAction.None && navigationProperty.Partner != null && navigationProperty.Partner.OnDelete != EdmOnDeleteAction.None)
		{
			context.AddError(navigationProperty.Location(), EdmErrorCode.InvalidAction, Strings.EdmModel_Validator_Semantic_InvalidOperationMultipleEndsInAssociation);
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyCorrectType = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty property)
	{
		if (property.ToEntityType() == null)
		{
			context.AddError(property.Location(), EdmErrorCode.InvalidNavigationPropertyType, Strings.EdmModel_Validator_Semantic_InvalidNavigationPropertyType(property.Name));
		}
		else if (property.Partner != null && !(property.Partner is BadNavigationProperty) && !(property.Partner.DeclaringType is IEdmComplexType) && property.ToEntityType() != property.Partner.DeclaringEntityType())
		{
			context.AddError(property.Location(), EdmErrorCode.InvalidNavigationPropertyType, Strings.EdmModel_Validator_Semantic_InvalidNavigationPropertyType(property.Name));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyDuplicateDependentProperty = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty navigationProperty)
	{
		IEnumerable<IEdmStructuralProperty> enumerable = navigationProperty.DependentProperties();
		if (enumerable != null)
		{
			HashSetInternal<string> memberNameList = new HashSetInternal<string>();
			foreach (IEdmStructuralProperty item9 in navigationProperty.DependentProperties())
			{
				if (item9 != null)
				{
					ValidationHelper.AddMemberNameToHashSet(item9, memberNameList, context, EdmErrorCode.DuplicateDependentProperty, Strings.EdmModel_Validator_Semantic_DuplicateDependentProperty(item9.Name, navigationProperty.Name), suppressError: false);
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyPrincipalEndMultiplicity = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty navigationProperty)
	{
		IEnumerable<IEdmStructuralProperty> enumerable = navigationProperty.DependentProperties();
		if (enumerable != null)
		{
			if (ValidationHelper.AllPropertiesAreNullable(enumerable))
			{
				if (navigationProperty.TargetMultiplicity() != EdmMultiplicity.ZeroOrOne)
				{
					context.AddError(navigationProperty.Location(), EdmErrorCode.InvalidMultiplicityOfPrincipalEnd, Strings.EdmModel_Validator_Semantic_InvalidMultiplicityOfPrincipalEndDependentPropertiesAllNullable(navigationProperty.Name));
				}
			}
			else if (!ValidationHelper.HasNullableProperty(enumerable))
			{
				if (navigationProperty.TargetMultiplicity() != EdmMultiplicity.One)
				{
					context.AddError(navigationProperty.Location(), EdmErrorCode.InvalidMultiplicityOfPrincipalEnd, Strings.EdmModel_Validator_Semantic_InvalidMultiplicityOfPrincipalEndDependentPropertiesAllNonnullable(navigationProperty.Name));
				}
			}
			else if (navigationProperty.TargetMultiplicity() != EdmMultiplicity.One && navigationProperty.TargetMultiplicity() != EdmMultiplicity.ZeroOrOne)
			{
				context.AddError(navigationProperty.Location(), EdmErrorCode.InvalidMultiplicityOfPrincipalEnd, Strings.EdmModel_Validator_Semantic_NavigationPropertyPrincipalEndMultiplicityUpperBoundMustBeOne(navigationProperty.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyDependentEndMultiplicity = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty navigationProperty)
	{
		if (navigationProperty.Partner != null)
		{
			IEnumerable<IEdmStructuralProperty> enumerable = navigationProperty.DependentProperties();
			if (enumerable != null)
			{
				if (ValidationHelper.PropertySetsAreEquivalent(navigationProperty.DeclaringEntityType().Key(), enumerable))
				{
					if (navigationProperty.Type.IsCollection())
					{
						context.AddError(navigationProperty.Location(), EdmErrorCode.InvalidMultiplicityOfDependentEnd, Strings.EdmModel_Validator_Semantic_InvalidMultiplicityOfDependentEndMustBeZeroOneOrOne(navigationProperty.Name));
					}
				}
				else if (!navigationProperty.Partner.Type.IsCollection())
				{
					context.AddError(navigationProperty.Location(), EdmErrorCode.InvalidMultiplicityOfDependentEnd, Strings.EdmModel_Validator_Semantic_InvalidMultiplicityOfDependentEndMustBeMany(navigationProperty.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyDependentPropertiesMustBelongToDependentEntity = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty navigationProperty)
	{
		IEnumerable<IEdmStructuralProperty> enumerable = navigationProperty.DependentProperties();
		if (enumerable != null)
		{
			IEdmEntityType edmEntityType = navigationProperty.DeclaringEntityType();
			foreach (IEdmStructuralProperty item10 in enumerable)
			{
				if (!context.IsBad(item10) && !item10.IsBad())
				{
					IEdmProperty edmProperty = edmEntityType.FindProperty(item10.Name);
					if (edmProperty != item10)
					{
						context.AddError(navigationProperty.Location(), EdmErrorCode.DependentPropertiesMustBelongToDependentEntity, Strings.EdmModel_Validator_Semantic_DependentPropertiesMustBelongToDependentEntity(item10.Name, edmEntityType.Name));
					}
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyEndWithManyMultiplicityCannotHaveOperationsSpecified = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty end)
	{
		if (end.Partner != null && end.Partner.Type.IsCollection() && end.OnDelete != EdmOnDeleteAction.None)
		{
			string errorMessage = Strings.EdmModel_Validator_Semantic_EndWithManyMultiplicityCannotHaveOperationsSpecified(end.Name);
			context.AddError(end.Location(), EdmErrorCode.EndWithManyMultiplicityCannotHaveOperationsSpecified, errorMessage);
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyPartnerPathShouldBeResolvable = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty property)
	{
		IEdmPathExpression partnerPath = property.GetPartnerPath();
		if (partnerPath != null && property.Type.Definition.AsElementType() is IEdmEntityType && CsdlSemanticsNavigationProperty.ResolvePartnerPath((IEdmEntityType)property.Type.Definition.AsElementType(), partnerPath, context.Model) == null)
		{
			context.AddError(property.Location(), EdmErrorCode.UnresolvedNavigationPropertyPartnerPath, string.Format(CultureInfo.CurrentCulture, "Cannot resolve partner path for navigation property '{0}'.", new object[1] { property.Name }));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyWithRecursiveContainmentTargetMustBeOptional = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty property)
	{
		if (property.ContainsTarget && property.DeclaringType.IsOrInheritsFrom(property.ToEntityType()) && !property.Type.IsCollection() && !property.Type.IsNullable)
		{
			context.AddError(property.Location(), EdmErrorCode.NavigationPropertyWithRecursiveContainmentTargetMustBeOptional, Strings.EdmModel_Validator_Semantic_NavigationPropertyWithRecursiveContainmentTargetMustBeOptional(property.Name));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty property)
	{
		if (property.Partner != null && property.ContainsTarget && property.DeclaringType.IsOrInheritsFrom(property.ToEntityType()) && (property.Partner.Type.IsCollection() || !property.Partner.Type.IsNullable))
		{
			context.AddError(property.Location(), EdmErrorCode.NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne, Strings.EdmModel_Validator_Semantic_NavigationPropertyWithRecursiveContainmentSourceMustBeFromZeroOrOne(property.Name));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty property)
	{
		if (property.Partner != null && property.ContainsTarget && !property.DeclaringType.IsOrInheritsFrom(property.ToEntityType()) && (property.Partner.Type.IsCollection() || property.Partner.Type.IsNullable))
		{
			context.AddError(property.Location(), EdmErrorCode.NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne, Strings.EdmModel_Validator_Semantic_NavigationPropertyWithNonRecursiveContainmentSourceMustBeFromOne(property.Name));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyEntityMustNotIndirectlyContainItself = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty property)
	{
		if (property.ContainsTarget && !property.DeclaringType.IsOrInheritsFrom(property.ToEntityType()) && ValidationHelper.TypeIndirectlyContainsTarget(property.ToEntityType(), property.DeclaringEntityType(), new HashSetInternal<IEdmEntityType>(), context.Model))
		{
			context.AddError(property.Location(), EdmErrorCode.NavigationPropertyEntityMustNotIndirectlyContainItself, Strings.EdmModel_Validator_Semantic_NavigationPropertyEntityMustNotIndirectlyContainItself(property.Name));
		}
	});

	public static readonly ValidationRule<IEdmNavigationProperty> NavigationPropertyTypeMismatchRelationshipConstraint = new ValidationRule<IEdmNavigationProperty>(delegate(ValidationContext context, IEdmNavigationProperty navigationProperty)
	{
		IEnumerable<IEdmStructuralProperty> enumerable = navigationProperty.DependentProperties();
		if (enumerable != null)
		{
			int num = enumerable.Count();
			IEdmEntityType edmEntityType = navigationProperty.ToEntityType();
			IEnumerable<IEdmStructuralProperty> source = navigationProperty.PrincipalProperties();
			if (num == source.Count())
			{
				for (int i = 0; i < num; i++)
				{
					IEdmType definition = enumerable.ElementAtOrDefault(i).Type.Definition;
					IEdmType definition2 = source.ElementAtOrDefault(i).Type.Definition;
					if (!(definition is BadType) && !(definition2 is BadType) && !definition.IsEquivalentTo(definition2))
					{
						string errorMessage = Strings.EdmModel_Validator_Semantic_TypeMismatchRelationshipConstraint(navigationProperty.DependentProperties().ToList()[i].Name, navigationProperty.DeclaringEntityType().FullName(), source.ToList()[i].Name, edmEntityType.Name, "Fred");
						context.AddError(navigationProperty.Location(), EdmErrorCode.TypeMismatchRelationshipConstraint, errorMessage);
					}
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmProperty> PropertyMustNotHaveKindOfNone = new ValidationRule<IEdmProperty>(delegate(ValidationContext context, IEdmProperty property)
	{
		if (property.PropertyKind == EdmPropertyKind.None && !context.IsBad(property))
		{
			context.AddError(property.Location(), EdmErrorCode.PropertyMustNotHaveKindOfNone, Strings.EdmModel_Validator_Semantic_PropertyMustNotHaveKindOfNone(property.Name));
		}
	});

	public static readonly ValidationRule<IEdmOperationImport> OperationImportCannotImportBoundOperation = new ValidationRule<IEdmOperationImport>(delegate(ValidationContext context, IEdmOperationImport operationImport)
	{
		if (operationImport.Operation.IsBound)
		{
			context.AddError(operationImport.Location(), EdmErrorCode.OperationImportCannotImportBoundOperation, Strings.EdmModel_Validator_Semantic_OperationImportCannotImportBoundOperation(operationImport.Name, operationImport.Operation.Name));
		}
	});

	public static readonly ValidationRule<IEdmOperationImport> OperationImportEntitySetExpressionIsInvalid = new ValidationRule<IEdmOperationImport>(delegate(ValidationContext context, IEdmOperationImport operationImport)
	{
		if (operationImport.EntitySet != null)
		{
			IEdmEntitySetBase entitySet;
			if (operationImport.EntitySet.ExpressionKind != EdmExpressionKind.Path)
			{
				context.AddError(operationImport.Location(), EdmErrorCode.OperationImportEntitySetExpressionIsInvalid, Strings.EdmModel_Validator_Semantic_OperationImportEntitySetExpressionKindIsInvalid(operationImport.Name, operationImport.EntitySet.ExpressionKind));
			}
			else if (!operationImport.TryGetStaticEntitySet(context.Model, out entitySet))
			{
				context.AddError(operationImport.Location(), EdmErrorCode.OperationImportEntitySetExpressionIsInvalid, Strings.EdmModel_Validator_Semantic_OperationImportEntitySetExpressionIsInvalid(operationImport.Name));
			}
			else if (!context.IsBad(entitySet))
			{
				IEdmEntitySet edmEntitySet = operationImport.Container.FindEntitySetExtended(entitySet.Name);
				if (edmEntitySet == null)
				{
					context.AddError(operationImport.Location(), EdmErrorCode.OperationImportEntitySetExpressionIsInvalid, Strings.EdmModel_Validator_Semantic_OperationImportEntitySetExpressionIsInvalid(operationImport.Name));
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmOperationImport> OperationImportEntityTypeDoesNotMatchEntitySet = new ValidationRule<IEdmOperationImport>(delegate(ValidationContext context, IEdmOperationImport operationImport)
	{
		if (operationImport.EntitySet != null && operationImport.Operation.ReturnType != null)
		{
			IEdmTypeReference edmTypeReference = (operationImport.Operation.ReturnType.IsCollection() ? operationImport.Operation.ReturnType.AsCollection().ElementType() : operationImport.Operation.ReturnType);
			if (edmTypeReference.IsEntity())
			{
				IEdmEntityType edmEntityType = edmTypeReference.AsEntity().EntityDefinition();
				IEdmOperationParameter parameter;
				Dictionary<IEdmNavigationProperty, IEdmPathExpression> relativeNavigations;
				IEnumerable<EdmError> edmErrors;
				if (operationImport.TryGetStaticEntitySet(context.Model, out var entitySet))
				{
					IEdmEntityType edmEntityType2 = entitySet.EntityType();
					if (!edmEntityType.IsOrInheritsFrom(edmEntityType2) && !context.IsBad(edmEntityType) && !context.IsBad(entitySet) && !context.IsBad(edmEntityType2))
					{
						string errorMessage = Strings.EdmModel_Validator_Semantic_OperationImportEntityTypeDoesNotMatchEntitySet(operationImport.Name, edmEntityType.FullName(), entitySet.Name);
						context.AddError(operationImport.Location(), EdmErrorCode.OperationImportEntityTypeDoesNotMatchEntitySet, errorMessage);
					}
				}
				else if (operationImport.TryGetRelativeEntitySetPath(context.Model, out parameter, out relativeNavigations, out edmErrors))
				{
					List<IEdmNavigationProperty> list = relativeNavigations.Select((KeyValuePair<IEdmNavigationProperty, IEdmPathExpression> s) => s.Key).ToList();
					IEdmTypeReference edmTypeReference2 = ((list.Count == 0) ? parameter.Type : relativeNavigations.Last().Key.Type);
					IEdmTypeReference edmTypeReference3 = (edmTypeReference2.IsCollection() ? edmTypeReference2.AsCollection().ElementType() : edmTypeReference2);
					if (!edmEntityType.IsOrInheritsFrom(edmTypeReference3.Definition) && !context.IsBad(edmEntityType) && !context.IsBad(edmTypeReference3.Definition))
					{
						context.AddError(operationImport.Location(), EdmErrorCode.OperationImportEntityTypeDoesNotMatchEntitySet, Strings.EdmModel_Validator_Semantic_OperationImportEntityTypeDoesNotMatchEntitySet2(operationImport.Name, edmTypeReference.FullName()));
					}
				}
			}
			else if (!context.IsBad(edmTypeReference.Definition))
			{
				context.AddError(operationImport.Location(), EdmErrorCode.OperationImportSpecifiesEntitySetButDoesNotReturnEntityType, Strings.EdmModel_Validator_Semantic_OperationImportSpecifiesEntitySetButNotEntityType(operationImport.Name));
			}
		}
	});

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes")]
	public static readonly ValidationRule<IEdmFunctionImport> FunctionImportWithParameterShouldNotBeIncludedInServiceDocument = new ValidationRule<IEdmFunctionImport>(delegate(ValidationContext context, IEdmFunctionImport functionImport)
	{
		if (functionImport.IncludeInServiceDocument && functionImport.Function.Parameters.Any())
		{
			context.AddError(functionImport.Location(), EdmErrorCode.FunctionImportWithParameterShouldNotBeIncludedInServiceDocument, Strings.EdmModel_Validator_Semantic_FunctionImportWithParameterShouldNotBeIncludedInServiceDocument(functionImport.Name));
		}
	});

	public static readonly ValidationRule<IEdmFunction> FunctionMustHaveReturnType = new ValidationRule<IEdmFunction>(delegate(ValidationContext context, IEdmFunction function)
	{
		if (function.ReturnType == null)
		{
			context.AddError(function.Location(), EdmErrorCode.FunctionMustHaveReturnType, Strings.EdmModel_Validator_Semantic_FunctionMustHaveReturnType(function.Name));
		}
	});

	public static readonly ValidationRule<IEdmOperation> OperationUnsupportedReturnType = new ValidationRule<IEdmOperation>(delegate(ValidationContext context, IEdmOperation operation)
	{
		if (operation.ReturnType != null)
		{
			IEdmTypeReference edmTypeReference = (operation.ReturnType.IsCollection() ? operation.ReturnType.AsCollection().ElementType() : operation.ReturnType);
			if (!(edmTypeReference.Definition is IUnresolvedElement) && context.IsBad(edmTypeReference.Definition))
			{
				context.AddError(operation.Location(), EdmErrorCode.OperationImportUnsupportedReturnType, Strings.EdmModel_Validator_Semantic_OperationWithUnsupportedReturnType(operation.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmOperation> OperationParameterNameAlreadyDefinedDuplicate = new ValidationRule<IEdmOperation>(delegate(ValidationContext context, IEdmOperation operation)
	{
		HashSetInternal<string> memberNameList = new HashSetInternal<string>();
		if (operation.Parameters != null)
		{
			foreach (IEdmOperationParameter parameter2 in operation.Parameters)
			{
				ValidationHelper.AddMemberNameToHashSet(parameter2, memberNameList, context, EdmErrorCode.AlreadyDefined, Strings.EdmModel_Validator_Semantic_ParameterNameAlreadyDefinedDuplicate(parameter2.Name), suppressError: false);
			}
		}
	});

	public static readonly ValidationRule<IEdmOperation> BoundOperationMustHaveParameters = new ValidationRule<IEdmOperation>(delegate(ValidationContext context, IEdmOperation operation)
	{
		if (operation.IsBound && operation.Parameters.Count() == 0)
		{
			context.AddError(operation.Location(), EdmErrorCode.BoundOperationMustHaveParameters, Strings.EdmModel_Validator_Semantic_BoundOperationMustHaveParameters(operation.Name));
		}
	});

	public static readonly ValidationRule<IEdmOperation> OperationEntitySetPathMustBeValid = new ValidationRule<IEdmOperation>(delegate(ValidationContext context, IEdmOperation operation)
	{
		IEdmOperationParameter parameter = null;
		Dictionary<IEdmNavigationProperty, IEdmPathExpression> relativeNavigations = null;
		IEdmEntityType lastEntityType = null;
		IEnumerable<EdmError> errors = null;
		operation.TryGetRelativeEntitySetPath(context.Model, out parameter, out relativeNavigations, out lastEntityType, out errors);
		foreach (EdmError item11 in errors)
		{
			context.AddError(item11);
		}
	});

	public static readonly ValidationRule<IEdmOperation> OperationReturnTypeEntityTypeMustBeValid = new ValidationRule<IEdmOperation>(delegate(ValidationContext context, IEdmOperation operation)
	{
		IEdmOperationParameter parameter = null;
		Dictionary<IEdmNavigationProperty, IEdmPathExpression> relativeNavigations = null;
		IEdmEntityType lastEntityType = null;
		IEnumerable<EdmError> errors = null;
		if (operation.TryGetRelativeEntitySetPath(context.Model, out parameter, out relativeNavigations, out lastEntityType, out errors) && operation.ReturnType != null)
		{
			IEdmEntityType edmEntityType = operation.ReturnType.Definition as IEdmEntityType;
			IEdmCollectionType edmCollectionType = operation.ReturnType.Definition as IEdmCollectionType;
			if (edmEntityType == null && edmCollectionType != null)
			{
				edmEntityType = edmCollectionType.ElementType.Definition as IEdmEntityType;
			}
			bool flag = operation.ReturnType.IsEntity();
			if (edmCollectionType != null)
			{
				flag = edmCollectionType.ElementType.IsEntity();
			}
			if (!flag || context.IsBad(edmEntityType))
			{
				context.AddError(operation.Location(), EdmErrorCode.OperationWithEntitySetPathReturnTypeInvalid, Strings.EdmModel_Validator_Semantic_OperationWithEntitySetPathReturnTypeInvalid(operation.Name));
			}
			IEdmNavigationProperty edmNavigationProperty = null;
			if (relativeNavigations != null)
			{
				edmNavigationProperty = relativeNavigations.LastOrDefault().Key;
			}
			if (edmNavigationProperty != null && edmNavigationProperty.TargetMultiplicity() == EdmMultiplicity.Many && edmCollectionType == null)
			{
				context.AddError(operation.Location(), EdmErrorCode.OperationWithEntitySetPathResolvesToEntityTypeMismatchesCollectionEntityTypeReturnType, Strings.EdmModel_Validator_Semantic_OperationWithEntitySetPathResolvesToEntityTypeMismatchesCollectionEntityTypeReturnType(operation.Name));
			}
			if (edmNavigationProperty != null && edmNavigationProperty.TargetMultiplicity() != EdmMultiplicity.Many && edmCollectionType != null)
			{
				context.AddError(operation.Location(), EdmErrorCode.OperationWithEntitySetPathResolvesToCollectionEntityTypeMismatchesEntityTypeReturnType, Strings.EdmModel_Validator_Semantic_OperationWithEntitySetPathResolvesToCollectionEntityTypeMismatchesEntityTypeReturnType(operation.Name));
			}
			if (lastEntityType != null && edmEntityType != null && !edmEntityType.IsOrInheritsFrom(lastEntityType))
			{
				context.AddError(operation.Location(), EdmErrorCode.OperationWithEntitySetPathAndReturnTypeTypeNotAssignable, Strings.EdmModel_Validator_Semantic_OperationWithEntitySetPathAndReturnTypeTypeNotAssignable(operation.Name, edmEntityType.FullName(), lastEntityType.FullName()));
			}
		}
	});

	public static readonly ValidationRule<IEdmTypeReference> TypeReferenceInaccessibleSchemaType = new ValidationRule<IEdmTypeReference>(delegate(ValidationContext context, IEdmTypeReference typeReference)
	{
		if (typeReference.Definition is IEdmSchemaType edmSchemaType && !context.IsBad(edmSchemaType))
		{
			CheckForUnreacheableTypeError(context, edmSchemaType, typeReference.Location());
		}
	});

	public static readonly ValidationRule<IEdmDecimalTypeReference> DecimalTypeReferenceScaleOutOfRange = new ValidationRule<IEdmDecimalTypeReference>(delegate(ValidationContext context, IEdmDecimalTypeReference type)
	{
		if (type.Scale > type.Precision || type.Scale < 0)
		{
			context.AddError(type.Location(), EdmErrorCode.ScaleOutOfRange, Strings.EdmModel_Validator_Semantic_ScaleOutOfRange);
		}
	});

	public static readonly ValidationRule<IEdmDecimalTypeReference> DecimalTypeReferencePrecisionOutOfRange = new ValidationRule<IEdmDecimalTypeReference>(delegate(ValidationContext context, IEdmDecimalTypeReference type)
	{
		if (type.Precision > int.MaxValue || type.Precision < 0)
		{
			context.AddError(type.Location(), EdmErrorCode.PrecisionOutOfRange, Strings.EdmModel_Validator_Semantic_PrecisionOutOfRange);
		}
	});

	public static readonly ValidationRule<IEdmStringTypeReference> StringTypeReferenceStringMaxLengthNegative = new ValidationRule<IEdmStringTypeReference>(delegate(ValidationContext context, IEdmStringTypeReference type)
	{
		if (type.MaxLength < 0)
		{
			context.AddError(type.Location(), EdmErrorCode.MaxLengthOutOfRange, Strings.EdmModel_Validator_Semantic_StringMaxLengthOutOfRange);
		}
	});

	public static readonly ValidationRule<IEdmStringTypeReference> StringTypeReferenceStringUnboundedNotValidForMaxLength = new ValidationRule<IEdmStringTypeReference>(delegate(ValidationContext context, IEdmStringTypeReference type)
	{
		if (type.MaxLength.HasValue && type.IsUnbounded)
		{
			context.AddError(type.Location(), EdmErrorCode.IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull, Strings.EdmModel_Validator_Semantic_IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull);
		}
	});

	public static readonly ValidationRule<IEdmBinaryTypeReference> BinaryTypeReferenceBinaryMaxLengthNegative = new ValidationRule<IEdmBinaryTypeReference>(delegate(ValidationContext context, IEdmBinaryTypeReference type)
	{
		if (type.MaxLength < 0)
		{
			context.AddError(type.Location(), EdmErrorCode.MaxLengthOutOfRange, Strings.EdmModel_Validator_Semantic_MaxLengthOutOfRange);
		}
	});

	public static readonly ValidationRule<IEdmBinaryTypeReference> BinaryTypeReferenceBinaryUnboundedNotValidForMaxLength = new ValidationRule<IEdmBinaryTypeReference>(delegate(ValidationContext context, IEdmBinaryTypeReference type)
	{
		if (type.MaxLength.HasValue && type.IsUnbounded)
		{
			context.AddError(type.Location(), EdmErrorCode.IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull, Strings.EdmModel_Validator_Semantic_IsUnboundedCannotBeTrueWhileMaxLengthIsNotNull);
		}
	});

	public static readonly ValidationRule<IEdmTemporalTypeReference> TemporalTypeReferencePrecisionOutOfRange = new ValidationRule<IEdmTemporalTypeReference>(delegate(ValidationContext context, IEdmTemporalTypeReference type)
	{
		if (type.Precision > int.MaxValue || type.Precision < 0)
		{
			context.AddError(type.Location(), EdmErrorCode.PrecisionOutOfRange, Strings.EdmModel_Validator_Semantic_PrecisionOutOfRange);
		}
	});

	public static readonly ValidationRule<IEdmModel> ModelDuplicateSchemaElementName = new ValidationRule<IEdmModel>(delegate(ValidationContext context, IEdmModel model)
	{
		HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
		DuplicateOperationValidator duplicateOperationValidator = new DuplicateOperationValidator(context);
		HashSetInternal<string> hashSetInternal2 = new HashSetInternal<string>();
		foreach (IEdmSchemaElement schemaElement in model.SchemaElements)
		{
			bool flag = false;
			string text = schemaElement.FullName();
			if (schemaElement is IEdmOperation edmOperation)
			{
				if (!hashSetInternal2.Contains(edmOperation.FullName()))
				{
					hashSetInternal2.Add(edmOperation.FullName());
				}
				if (hashSetInternal.Contains(text))
				{
					flag = true;
				}
				duplicateOperationValidator.ValidateNotDuplicate(edmOperation, skipError: false);
				if (!flag)
				{
					flag = model.OperationOrNameExistsInReferencedModel(edmOperation, text);
				}
			}
			else
			{
				flag = !hashSetInternal.Add(text) || hashSetInternal2.Contains(text) || model.ItemExistsInReferencedModel(text, checkEntityContainer: true);
			}
			if (flag)
			{
				context.AddError(schemaElement.Location(), EdmErrorCode.AlreadyDefined, Strings.EdmModel_Validator_Semantic_SchemaElementNameAlreadyDefined(text));
			}
		}
	});

	public static readonly ValidationRule<IEdmModel> ModelDuplicateEntityContainerName = new ValidationRule<IEdmModel>(delegate(ValidationContext context, IEdmModel model)
	{
		HashSetInternal<string> memberNameList = new HashSetInternal<string>();
		IEdmEntityContainer entityContainer = model.EntityContainer;
		if (entityContainer != null)
		{
			ValidationHelper.AddMemberNameToHashSet(entityContainer, memberNameList, context, EdmErrorCode.DuplicateEntityContainerName, Strings.EdmModel_Validator_Semantic_DuplicateEntityContainerName(entityContainer.Name), suppressError: false);
		}
	});

	public static readonly ValidationRule<IEdmModel> ModelBoundFunctionOverloadsMustHaveSameReturnType = new ValidationRule<IEdmModel>(delegate(ValidationContext context, IEdmModel model)
	{
		foreach (IGrouping<string, IEdmFunction> item12 in from f2 in model.SchemaElements.OfType<IEdmFunction>()
			where f2.IsBound
			group f2 by f2.FullName())
		{
			Dictionary<IEdmTypeReference, IEdmTypeReference> dictionary = new Dictionary<IEdmTypeReference, IEdmTypeReference>(new EdmTypeReferenceComparer());
			foreach (IEdmFunction item13 in item12)
			{
				if (item13.Parameters.Any() && item13.ReturnType != null)
				{
					IEdmOperationParameter edmOperationParameter = item13.Parameters.First();
					if (!dictionary.ContainsKey(edmOperationParameter.Type))
					{
						dictionary.Add(edmOperationParameter.Type, item13.ReturnType);
					}
					else
					{
						IEdmTypeReference edmTypeReference = dictionary[edmOperationParameter.Type];
						if (!item13.ReturnType.IsEquivalentTo(edmTypeReference))
						{
							context.AddError(item13.Location(), EdmErrorCode.BoundFunctionOverloadsMustHaveSameReturnType, Strings.EdmModel_Validator_Semantic_BoundFunctionOverloadsMustHaveSameReturnType(item13.Name, edmTypeReference.FullName()));
						}
					}
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmModel> UnBoundFunctionOverloadsMustHaveIdenticalReturnTypes = new ValidationRule<IEdmModel>(delegate(ValidationContext context, IEdmModel model)
	{
		Dictionary<string, IEdmTypeReference> dictionary = new Dictionary<string, IEdmTypeReference>();
		foreach (IEdmFunction item14 in from f in model.SchemaElements.OfType<IEdmFunction>()
			where !f.IsBound
			select f)
		{
			if (!dictionary.ContainsKey(item14.Name))
			{
				dictionary.Add(item14.Name, item14.ReturnType);
			}
			else if (!item14.ReturnType.IsEquivalentTo(dictionary[item14.Name]))
			{
				context.AddError(item14.Location(), EdmErrorCode.UnboundFunctionOverloadHasIncorrectReturnType, Strings.EdmModel_Validator_Semantic_UnboundFunctionOverloadHasIncorrectReturnType(item14.Name));
			}
		}
	});

	public static readonly ValidationRule<IEdmDirectValueAnnotation> ImmediateValueAnnotationElementAnnotationIsValid = new ValidationRule<IEdmDirectValueAnnotation>(delegate(ValidationContext context, IEdmDirectValueAnnotation annotation)
	{
		if (annotation.Value is IEdmStringValue value && value.IsSerializedAsElement(context.Model) && (EdmUtil.IsNullOrWhiteSpaceInternal(annotation.NamespaceUri) || EdmUtil.IsNullOrWhiteSpaceInternal(annotation.Name)))
		{
			context.AddError(annotation.Location(), EdmErrorCode.InvalidElementAnnotation, Strings.EdmModel_Validator_Semantic_InvalidElementAnnotationMismatchedTerm);
		}
	});

	public static readonly ValidationRule<IEdmDirectValueAnnotation> ImmediateValueAnnotationElementAnnotationHasNameAndNamespace = new ValidationRule<IEdmDirectValueAnnotation>(delegate(ValidationContext context, IEdmDirectValueAnnotation annotation)
	{
		if (annotation.Value is IEdmStringValue value && value.IsSerializedAsElement(context.Model) && !ValidationHelper.ValidateValueCanBeWrittenAsXmlElementAnnotation(value, annotation.NamespaceUri, annotation.Name, out var error))
		{
			context.AddError(error);
		}
	});

	public static readonly ValidationRule<IEdmDirectValueAnnotation> DirectValueAnnotationHasXmlSerializableName = new ValidationRule<IEdmDirectValueAnnotation>(delegate(ValidationContext context, IEdmDirectValueAnnotation annotation)
	{
		string name = annotation.Name;
		if (!EdmUtil.IsNullOrWhiteSpaceInternal(name) && name.Length <= 480 && name.Length > 0)
		{
			try
			{
				XmlConvert.VerifyNCName(annotation.Name);
			}
			catch (XmlException)
			{
				EdmLocation errorLocation = ((!(annotation.Value is IEdmValue item)) ? null : item.Location());
				context.AddError(new EdmError(errorLocation, EdmErrorCode.InvalidName, Strings.EdmModel_Validator_Syntactic_EdmModel_NameIsNotAllowed(annotation.Name)));
			}
		}
	});

	public static readonly ValidationRule<IEdmVocabularyAnnotation> VocabularyAnnotationInaccessibleTarget = new ValidationRule<IEdmVocabularyAnnotation>(delegate(ValidationContext context, IEdmVocabularyAnnotation annotation)
	{
		IEdmVocabularyAnnotatable target = annotation.Target;
		bool flag = false;
		if (target is IEdmEntityContainer element)
		{
			flag = context.Model.FindEntityContainer(element.FullName()) != null;
		}
		else if (target is IEdmEntitySet { Container: var container } edmEntitySet)
		{
			if (container != null)
			{
				flag = container.FindEntitySetExtended(edmEntitySet.Name) != null;
			}
		}
		else if (target is IEdmSchemaType element2)
		{
			flag = context.Model.FindType(element2.FullName()) != null;
		}
		else if (target is IEdmTerm element3)
		{
			flag = context.Model.FindTerm(element3.FullName()) != null;
		}
		else if (target is IEdmOperation element4)
		{
			flag = context.Model.FindOperations(element4.FullName()).Any();
		}
		else if (target is IEdmOperationImport edmOperationImport)
		{
			flag = edmOperationImport.Container.FindOperationImportsExtended(edmOperationImport.Name).Any();
		}
		else if (target is IEdmProperty edmProperty)
		{
			string qualifiedName = EdmUtil.FullyQualifiedName(edmProperty.DeclaringType as IEdmSchemaType);
			if (context.Model.FindType(qualifiedName) is IEdmStructuredType edmStructuredType)
			{
				flag = edmStructuredType.FindProperty(edmProperty.Name) != null;
			}
		}
		else if (target is IEdmOperationParameter { DeclaringOperation: var declaringOperation } edmOperationParameter)
		{
			if (declaringOperation != null)
			{
				foreach (IEdmOperation item15 in context.Model.FindOperations(declaringOperation.FullName()))
				{
					if (item15.FindParameter(edmOperationParameter.Name) != null)
					{
						flag = true;
						break;
					}
				}
			}
			else if (edmOperationParameter.DeclaringOperation is IEdmOperationImport { Container: var container2 } edmOperationImport2)
			{
				foreach (IEdmOperationImport item16 in container2.FindOperationImportsExtended(edmOperationImport2.Name))
				{
					if (item16.Operation.FindParameter(edmOperationParameter.Name) != null)
					{
						flag = true;
						break;
					}
				}
			}
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			context.AddError(annotation.Location(), EdmErrorCode.BadUnresolvedTarget, Strings.EdmModel_Validator_Semantic_InaccessibleTarget(EdmUtil.FullyQualifiedName(target)));
		}
	});

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes")]
	public static readonly ValidationRule<IEdmVocabularyAnnotation> VocabularyAnnotationAssertCorrectExpressionType = new ValidationRule<IEdmVocabularyAnnotation>(delegate(ValidationContext context, IEdmVocabularyAnnotation annotation)
	{
		if (!annotation.Value.TryCast(annotation.Term.Type, out var discoveredErrors))
		{
			foreach (EdmError item17 in discoveredErrors)
			{
				if (item17.ErrorCode != EdmErrorCode.RecordExpressionMissingRequiredProperty)
				{
					context.AddError(item17);
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmVocabularyAnnotation> AnnotationInaccessibleTerm = new ValidationRule<IEdmVocabularyAnnotation>(delegate(ValidationContext context, IEdmVocabularyAnnotation annotation)
	{
		IEdmTerm term = annotation.Term;
		if (!(term is IUnresolvedElement) && context.Model.FindTerm(term.FullName()) == null)
		{
			context.AddError(annotation.Location(), EdmErrorCode.BadUnresolvedTerm, Strings.EdmModel_Validator_Semantic_InaccessibleTerm(annotation.Term.FullName()));
		}
	});

	public static readonly ValidationRule<IEdmPropertyValueBinding> PropertyValueBindingValueIsCorrectType = new ValidationRule<IEdmPropertyValueBinding>(delegate(ValidationContext context, IEdmPropertyValueBinding binding)
	{
		if (!binding.Value.TryCast(binding.BoundProperty.Type, out var discoveredErrors) && !context.IsBad(binding) && !context.IsBad(binding.BoundProperty))
		{
			foreach (EdmError item18 in discoveredErrors)
			{
				context.AddError(item18);
			}
		}
	});

	public static readonly ValidationRule<IEdmIfExpression> IfExpressionAssertCorrectTestType = new ValidationRule<IEdmIfExpression>(delegate(ValidationContext context, IEdmIfExpression expression)
	{
		if (!expression.TestExpression.TryCast(EdmCoreModel.Instance.GetBoolean(isNullable: false), out var discoveredErrors))
		{
			foreach (EdmError item19 in discoveredErrors)
			{
				context.AddError(item19);
			}
		}
	});

	public static readonly ValidationRule<IEdmCollectionExpression> CollectionExpressionAllElementsCorrectType = new ValidationRule<IEdmCollectionExpression>(delegate(ValidationContext context, IEdmCollectionExpression expression)
	{
		if (expression.DeclaredType != null && !context.IsBad(expression) && !context.IsBad(expression.DeclaredType))
		{
			expression.TryCastCollectionAsType(expression.DeclaredType, null, matchExactly: false, out var discoveredErrors);
			foreach (EdmError item20 in discoveredErrors)
			{
				context.AddError(item20);
			}
		}
	});

	public static readonly ValidationRule<IEdmRecordExpression> RecordExpressionPropertiesMatchType = new ValidationRule<IEdmRecordExpression>(delegate(ValidationContext context, IEdmRecordExpression expression)
	{
		if (expression.DeclaredType != null && !context.IsBad(expression) && !context.IsBad(expression.DeclaredType))
		{
			expression.TryCastRecordAsType(expression.DeclaredType, null, matchExactly: false, out var discoveredErrors);
			foreach (EdmError item21 in discoveredErrors)
			{
				context.AddError(item21);
			}
		}
	});

	public static readonly ValidationRule<IEdmApplyExpression> FunctionApplicationExpressionParametersMatchAppliedFunction = new ValidationRule<IEdmApplyExpression>(delegate(ValidationContext context, IEdmApplyExpression expression)
	{
		IEdmFunction appliedFunction = expression.AppliedFunction;
		if (appliedFunction != null && !context.IsBad(appliedFunction))
		{
			if (appliedFunction.Parameters.Count() != expression.Arguments.Count())
			{
				context.AddError(new EdmError(expression.Location(), EdmErrorCode.IncorrectNumberOfArguments, Strings.EdmModel_Validator_Semantic_IncorrectNumberOfArguments(expression.Arguments.Count(), appliedFunction.FullName(), appliedFunction.Parameters.Count())));
			}
			IEnumerator<IEdmExpression> enumerator = expression.Arguments.GetEnumerator();
			foreach (IEdmOperationParameter parameter3 in appliedFunction.Parameters)
			{
				enumerator.MoveNext();
				if (!enumerator.Current.TryCast(parameter3.Type, out var discoveredErrors))
				{
					foreach (EdmError item22 in discoveredErrors)
					{
						context.AddError(item22);
					}
				}
			}
		}
	});

	public static readonly ValidationRule<IEdmVocabularyAnnotatable> VocabularyAnnotatableNoDuplicateAnnotations = new ValidationRule<IEdmVocabularyAnnotatable>(delegate(ValidationContext context, IEdmVocabularyAnnotatable annotatable)
	{
		HashSetInternal<string> hashSetInternal = new HashSetInternal<string>();
		foreach (IEdmVocabularyAnnotation item23 in annotatable.VocabularyAnnotations(context.Model))
		{
			if (!hashSetInternal.Add(item23.Term.FullName() + ":" + item23.Qualifier))
			{
				context.AddError(new EdmError(item23.Location(), EdmErrorCode.DuplicateAnnotation, Strings.EdmModel_Validator_Semantic_DuplicateAnnotation(EdmUtil.FullyQualifiedName(annotatable), item23.Term.FullName(), item23.Qualifier)));
			}
		}
	});

	public static readonly ValidationRule<IEdmPrimitiveValue> PrimitiveValueValidForType = new ValidationRule<IEdmPrimitiveValue>(delegate(ValidationContext context, IEdmPrimitiveValue value)
	{
		if (value.Type != null && !context.IsBad(value) && !context.IsBad(value.Type))
		{
			value.TryCastPrimitiveAsType(value.Type, out var discoveredErrors);
			foreach (EdmError item24 in discoveredErrors)
			{
				context.AddError(item24);
			}
		}
	});

	private static void CheckForUnreacheableTypeError(ValidationContext context, IEdmSchemaType type, EdmLocation location)
	{
		IEdmType edmType = context.Model.FindType(type.FullName());
		if (edmType is AmbiguousTypeBinding)
		{
			context.AddError(location, EdmErrorCode.BadAmbiguousElementBinding, Strings.EdmModel_Validator_Semantic_AmbiguousType(type.FullName()));
		}
		else if (!edmType.IsEquivalentTo(type))
		{
			context.AddError(location, EdmErrorCode.BadUnresolvedType, Strings.EdmModel_Validator_Semantic_InaccessibleType(type.FullName()));
		}
	}

	private static bool TryResolveNavigationPropertyBindingPath(IEdmModel model, IEdmNavigationSource navigationSource, IEdmNavigationPropertyBinding binding)
	{
		string[] array = binding.Path.PathSegments.ToArray();
		IEdmStructuredType edmStructuredType = navigationSource.EntityType();
		for (int i = 0; i < array.Length - 1; i++)
		{
			string text = array[i];
			if (text.IndexOf('.') < 0)
			{
				IEdmProperty edmProperty = edmStructuredType.FindProperty(text);
				if (edmProperty == null)
				{
					return false;
				}
				if (edmProperty is IEdmNavigationProperty { ContainsTarget: false })
				{
					return false;
				}
				edmStructuredType = edmProperty.Type.Definition.AsElementType() as IEdmStructuredType;
				if (edmStructuredType == null)
				{
					return false;
				}
			}
			else
			{
				if (!(model.FindType(text) is IEdmStructuredType edmStructuredType2) || !edmStructuredType2.IsOrInheritsFrom(edmStructuredType))
				{
					return false;
				}
				edmStructuredType = edmStructuredType2;
			}
		}
		IEdmNavigationProperty edmNavigationProperty2 = edmStructuredType.FindProperty(array.Last()) as IEdmNavigationProperty;
		return edmNavigationProperty2 != null;
	}
}
