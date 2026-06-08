using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Validation;

internal class InterfaceValidator
{
	private abstract class VisitorBase
	{
		public abstract IEnumerable<EdmError> Visit(object item, List<object> followup, List<object> references);
	}

	private abstract class VisitorOfT<T> : VisitorBase
	{
		public override IEnumerable<EdmError> Visit(object item, List<object> followup, List<object> references)
		{
			return VisitT((T)item, followup, references);
		}

		protected abstract IEnumerable<EdmError> VisitT(T item, List<object> followup, List<object> references);
	}

	private sealed class VisitorOfIEdmCheckable : VisitorOfT<IEdmCheckable>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmCheckable checkable, List<object> followup, List<object> references)
		{
			List<EdmError> list = new List<EdmError>();
			List<EdmError> errors = null;
			ProcessEnumerable(checkable, checkable.Errors, "Errors", list, ref errors);
			return errors ?? list;
		}
	}

	private sealed class VisitorOfIEdmElement : VisitorOfT<IEdmElement>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmElement element, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmNamedElement : VisitorOfT<IEdmNamedElement>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmNamedElement element, List<object> followup, List<object> references)
		{
			if (element.Name == null)
			{
				return new EdmError[1] { CreatePropertyMustNotBeNullError(element, "Name") };
			}
			return null;
		}
	}

	private sealed class VisitorOfIEdmSchemaElement : VisitorOfT<IEdmSchemaElement>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmSchemaElement element, List<object> followup, List<object> references)
		{
			List<EdmError> errors = new List<EdmError>();
			switch (element.SchemaElementKind)
			{
			case EdmSchemaElementKind.TypeDefinition:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmSchemaType>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				break;
			case EdmSchemaElementKind.Action:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmOperation>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmAction>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				break;
			case EdmSchemaElementKind.Function:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmOperation>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmFunction>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				break;
			case EdmSchemaElementKind.Term:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmTerm>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				break;
			case EdmSchemaElementKind.EntityContainer:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmSchemaElement, EdmSchemaElementKind, IEdmEntityContainer>(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				break;
			default:
				CollectErrors(CreateEnumPropertyOutOfRangeError(element, element.SchemaElementKind, "SchemaElementKind"), ref errors);
				break;
			case EdmSchemaElementKind.None:
				break;
			}
			if (element.Namespace == null)
			{
				CollectErrors(CreatePropertyMustNotBeNullError(element, "Namespace"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmModel : VisitorOfT<IEdmModel>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmModel model, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(model, model.SchemaElements, "SchemaElements", followup, ref errors);
			ProcessEnumerable(model, model.VocabularyAnnotations, "VocabularyAnnotations", followup, ref errors);
			return errors;
		}
	}

	private sealed class VisitorOfIEdmEntityContainer : VisitorOfT<IEdmEntityContainer>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntityContainer container, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(container, container.Elements, "Elements", followup, ref errors);
			return errors;
		}
	}

	private sealed class VisitorOfIEdmEntityContainerElement : VisitorOfT<IEdmEntityContainerElement>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntityContainerElement element, List<object> followup, List<object> references)
		{
			EdmError edmError = null;
			switch (element.ContainerElementKind)
			{
			case EdmContainerElementKind.EntitySet:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmEntityContainerElement, EdmContainerElementKind, IEdmEntitySet>(element, element.ContainerElementKind, "ContainerElementKind");
				break;
			case EdmContainerElementKind.Singleton:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmEntityContainerElement, EdmContainerElementKind, IEdmSingleton>(element, element.ContainerElementKind, "ContainerElementKind");
				break;
			case EdmContainerElementKind.ActionImport:
			case EdmContainerElementKind.FunctionImport:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmEntityContainerElement, EdmContainerElementKind, IEdmOperationImport>(element, element.ContainerElementKind, "ContainerElementKind");
				break;
			default:
				edmError = CreateEnumPropertyOutOfRangeError(element, element.ContainerElementKind, "ContainerElementKind");
				break;
			case EdmContainerElementKind.None:
				break;
			}
			if (edmError == null)
			{
				return null;
			}
			return new EdmError[1] { edmError };
		}
	}

	private sealed class VisitorOfIEdmContainedEntitySet : VisitorOfT<IEdmContainedEntitySet>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmContainedEntitySet item, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (item.ParentNavigationSource == null)
			{
				CollectErrors(CreatePropertyMustNotBeNullError(item, "ParentNavigationSource"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmNavigationSource : VisitorOfT<IEdmNavigationSource>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmNavigationSource set, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			List<IEdmNavigationPropertyBinding> list = new List<IEdmNavigationPropertyBinding>();
			ProcessEnumerable(set, set.NavigationPropertyBindings, "NavigationPropertyBindings", list, ref errors);
			foreach (IEdmNavigationPropertyBinding item in list)
			{
				if (item.NavigationProperty != null)
				{
					references.Add(item.NavigationProperty);
				}
				else
				{
					CollectErrors(CreatePropertyMustNotBeNullError(item, "NavigationProperty"), ref errors);
				}
				if (item.Target != null)
				{
					references.Add(item.Target);
				}
				else
				{
					CollectErrors(CreatePropertyMustNotBeNullError(item, "Target"), ref errors);
				}
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmEntitySetBase : VisitorOfT<IEdmEntitySetBase>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntitySetBase set, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (set.Type != null)
			{
				references.Add(set.Type);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(set, "Type"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmSingleton : VisitorOfT<IEdmSingleton>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmSingleton singleton, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (singleton.Type != null)
			{
				references.Add(singleton.Type);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(singleton, "Type"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmTypeReference : VisitorOfT<IEdmTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmTypeReference type, List<object> followup, List<object> references)
		{
			if (type.Definition != null)
			{
				if (type.Definition is IEdmSchemaType)
				{
					references.Add(type.Definition);
				}
				else
				{
					followup.Add(type.Definition);
				}
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(type, "Definition") };
		}
	}

	private sealed class VisitorOfIEdmType : VisitorOfT<IEdmType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmType type, List<object> followup, List<object> references)
		{
			EdmError edmError = null;
			switch (type.TypeKind)
			{
			case EdmTypeKind.Primitive:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmPrimitiveType>(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.Entity:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmEntityType>(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.Complex:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmComplexType>(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.Collection:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmCollectionType>(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.EntityReference:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmEntityReferenceType>(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.Enum:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmEnumType>(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.TypeDefinition:
				edmError = CheckForInterfaceKindValueMismatchError<IEdmType, EdmTypeKind, IEdmTypeDefinition>(type, type.TypeKind, "TypeKind");
				break;
			default:
				edmError = CreateInterfaceKindValueUnexpectedError(type, type.TypeKind, "TypeKind");
				break;
			case EdmTypeKind.None:
				break;
			}
			if (edmError == null)
			{
				return null;
			}
			return new EdmError[1] { edmError };
		}
	}

	private sealed class VisitorOfIEdmPrimitiveType : VisitorOfT<IEdmPrimitiveType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmPrimitiveType type, List<object> followup, List<object> references)
		{
			if (!IsCheckableBad(type) && (type.PrimitiveKind < EdmPrimitiveTypeKind.None || type.PrimitiveKind > EdmPrimitiveTypeKind.GeometryMultiPoint))
			{
				return new EdmError[1] { CreateInterfaceKindValueUnexpectedError(type, type.PrimitiveKind, "PrimitiveKind") };
			}
			return null;
		}
	}

	private sealed class VisitorOfIEdmStructuredType : VisitorOfT<IEdmStructuredType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmStructuredType type, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(type, type.DeclaredProperties, "DeclaredProperties", followup, ref errors);
			if (type.BaseType != null)
			{
				HashSetInternal<IEdmStructuredType> hashSetInternal = new HashSetInternal<IEdmStructuredType>();
				hashSetInternal.Add(type);
				for (IEdmStructuredType edmStructuredType = (edmStructuredType = type.BaseType); edmStructuredType != null; edmStructuredType = edmStructuredType.BaseType)
				{
					if (hashSetInternal.Contains(edmStructuredType))
					{
						string p = ((type is IEdmSchemaType element) ? element.FullName() : typeof(Type).Name);
						CollectErrors(new EdmError(GetLocation(type), EdmErrorCode.InterfaceCriticalCycleInTypeHierarchy, Strings.EdmModel_Validator_Syntactic_InterfaceCriticalCycleInTypeHierarchy(p)), ref errors);
						break;
					}
				}
				references.Add(type.BaseType);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmEntityType : VisitorOfT<IEdmEntityType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntityType type, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (type.DeclaredKey != null)
			{
				ProcessEnumerable(type, type.DeclaredKey, "DeclaredKey", references, ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmEntityReferenceType : VisitorOfT<IEdmEntityReferenceType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntityReferenceType type, List<object> followup, List<object> references)
		{
			if (type.EntityType != null)
			{
				references.Add(type.EntityType);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(type, "EntityType") };
		}
	}

	private sealed class VisitorOfIEdmUntypedType : VisitorOfT<IEdmUntypedType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmUntypedType type, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmEnumType : VisitorOfT<IEdmEnumType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEnumType type, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(type, type.Members, "Members", followup, ref errors);
			if (type.UnderlyingType != null)
			{
				references.Add(type.UnderlyingType);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(type, "UnderlyingType"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmTypeDefinition : VisitorOfT<IEdmTypeDefinition>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmTypeDefinition type, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (type.UnderlyingType != null)
			{
				references.Add(type.UnderlyingType);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(type, "UnderlyingType"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmTerm : VisitorOfT<IEdmTerm>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmTerm term, List<object> followup, List<object> references)
		{
			if (term.Type != null)
			{
				followup.Add(term.Type);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(term, "Type") };
		}
	}

	private sealed class VisitorOfIEdmCollectionType : VisitorOfT<IEdmCollectionType>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmCollectionType type, List<object> followup, List<object> references)
		{
			if (type.ElementType != null)
			{
				followup.Add(type.ElementType);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(type, "ElementType") };
		}
	}

	private sealed class VisitorOfIEdmProperty : VisitorOfT<IEdmProperty>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmProperty property, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			switch (property.PropertyKind)
			{
			case EdmPropertyKind.Structural:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmProperty, EdmPropertyKind, IEdmStructuralProperty>(property, property.PropertyKind, "PropertyKind"), ref errors);
				break;
			case EdmPropertyKind.Navigation:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmProperty, EdmPropertyKind, IEdmNavigationProperty>(property, property.PropertyKind, "PropertyKind"), ref errors);
				break;
			default:
				CollectErrors(CreateInterfaceKindValueUnexpectedError(property, property.PropertyKind, "PropertyKind"), ref errors);
				break;
			case EdmPropertyKind.None:
				break;
			}
			if (property.Type != null)
			{
				followup.Add(property.Type);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(property, "Type"), ref errors);
			}
			if (property.DeclaringType != null)
			{
				references.Add(property.DeclaringType);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(property, "DeclaringType"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmStructuralProperty : VisitorOfT<IEdmStructuralProperty>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmStructuralProperty property, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmNavigationProperty : VisitorOfT<IEdmNavigationProperty>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmNavigationProperty property, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			followup.Add(property.Type);
			if (property.Partner != null)
			{
				followup.Add(property.Partner);
				if (!(property.Partner is BadNavigationProperty) && ((property.Partner.Partner != null && property.Partner.Partner != property) || (property.Partner == property && ValidationHelper.ComputeNavigationPropertyTarget(property) != property.DeclaringType)))
				{
					CollectErrors(new EdmError(GetLocation(property), EdmErrorCode.InterfaceCriticalNavigationPartnerInvalid, Strings.EdmModel_Validator_Syntactic_NavigationPartnerInvalid(property.Name)), ref errors);
				}
			}
			if (property.ReferentialConstraint != null)
			{
				followup.Add(property.ReferentialConstraint);
			}
			if (property.OnDelete < EdmOnDeleteAction.None || property.OnDelete > EdmOnDeleteAction.Cascade)
			{
				CollectErrors(CreateEnumPropertyOutOfRangeError(property, property.OnDelete, "OnDelete"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmReferentialConstraint : VisitorOfT<IEdmReferentialConstraint>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmReferentialConstraint member, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (member.PropertyPairs == null)
			{
				CollectErrors(CreatePropertyMustNotBeNullError(member, "PropertyPairs"), ref errors);
			}
			else
			{
				foreach (EdmReferentialConstraintPropertyPair propertyPair in member.PropertyPairs)
				{
					if (propertyPair == null)
					{
						CollectErrors(new EdmError(GetLocation(member), EdmErrorCode.InterfaceCriticalEnumerableMustNotHaveNullElements, Strings.EdmModel_Validator_Syntactic_EnumerableMustNotHaveNullElements(typeof(IEdmReferentialConstraint).Name, "PropertyPairs")), ref errors);
						break;
					}
					followup.Add(propertyPair.PrincipalProperty);
					followup.Add(propertyPair.DependentProperty);
				}
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmEnumMember : VisitorOfT<IEdmEnumMember>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEnumMember member, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (member.DeclaringType != null)
			{
				references.Add(member.DeclaringType);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(member, "DeclaringType"), ref errors);
			}
			if (member.Value != null)
			{
				followup.Add(member.Value);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(member, "Value"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmOperation : VisitorOfT<IEdmOperation>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmOperation operation, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(operation, operation.Parameters, "Parameters", followup, ref errors);
			if (operation.ReturnType != null)
			{
				followup.Add(operation.ReturnType);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmAction : VisitorOfT<IEdmAction>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmAction operation, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmFunction : VisitorOfT<IEdmFunction>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmFunction operation, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmOperationImport : VisitorOfT<IEdmOperationImport>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmOperationImport functionImport, List<object> followup, List<object> references)
		{
			if (functionImport.EntitySet != null)
			{
				followup.Add(functionImport.EntitySet);
			}
			followup.Add(functionImport.Operation);
			return null;
		}
	}

	private sealed class VisitorOfIEdmActionImport : VisitorOfT<IEdmActionImport>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmActionImport actionImport, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmFunctionImport : VisitorOfT<IEdmFunctionImport>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmFunctionImport functionImport, List<object> followup, List<object> references)
		{
			return null;
		}
	}

	private sealed class VisitorOfIEdmOperationParameter : VisitorOfT<IEdmOperationParameter>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmOperationParameter parameter, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (parameter.Type != null)
			{
				followup.Add(parameter.Type);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(parameter, "Type"), ref errors);
			}
			if (parameter.DeclaringOperation != null)
			{
				references.Add(parameter.DeclaringOperation);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(parameter, "DeclaringFunction"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmCollectionTypeReference : VisitorOfT<IEdmCollectionTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmCollectionTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.Collection)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmEntityReferenceTypeReference : VisitorOfT<IEdmEntityReferenceTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntityReferenceTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.EntityReference)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmStructuredTypeReference : VisitorOfT<IEdmStructuredTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmStructuredTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind.IsStructured())
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmEntityTypeReference : VisitorOfT<IEdmEntityTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEntityTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.Entity)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmComplexTypeReference : VisitorOfT<IEdmComplexTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmComplexTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.Complex)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmUntypedTypeReference : VisitorOfT<IEdmUntypedTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmUntypedTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.Untyped)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmEnumTypeReference : VisitorOfT<IEdmEnumTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEnumTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.Enum)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmTypeDefinitionReference : VisitorOfT<IEdmTypeDefinitionReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmTypeDefinitionReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.TypeDefinition)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmPrimitiveTypeReference : VisitorOfT<IEdmPrimitiveTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmPrimitiveTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (typeRef.Definition == null || typeRef.Definition.TypeKind == EdmTypeKind.Primitive)
			{
				return null;
			}
			return new EdmError[1] { CreateTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmBinaryTypeReference : VisitorOfT<IEdmBinaryTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmBinaryTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (!(typeRef.Definition is IEdmPrimitiveType { PrimitiveKind: not EdmPrimitiveTypeKind.Binary }))
			{
				return null;
			}
			return new EdmError[1] { CreatePrimitiveTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmDecimalTypeReference : VisitorOfT<IEdmDecimalTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmDecimalTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (!(typeRef.Definition is IEdmPrimitiveType { PrimitiveKind: not EdmPrimitiveTypeKind.Decimal }))
			{
				return null;
			}
			return new EdmError[1] { CreatePrimitiveTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmStringTypeReference : VisitorOfT<IEdmStringTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmStringTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (!(typeRef.Definition is IEdmPrimitiveType { PrimitiveKind: not EdmPrimitiveTypeKind.String }))
			{
				return null;
			}
			return new EdmError[1] { CreatePrimitiveTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmTemporalTypeReference : VisitorOfT<IEdmTemporalTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmTemporalTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (!(typeRef.Definition is IEdmPrimitiveType edmPrimitiveType) || edmPrimitiveType.PrimitiveKind.IsTemporal())
			{
				return null;
			}
			return new EdmError[1] { CreatePrimitiveTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmSpatialTypeReference : VisitorOfT<IEdmSpatialTypeReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmSpatialTypeReference typeRef, List<object> followup, List<object> references)
		{
			if (!(typeRef.Definition is IEdmPrimitiveType edmPrimitiveType) || edmPrimitiveType.PrimitiveKind.IsSpatial())
			{
				return null;
			}
			return new EdmError[1] { CreatePrimitiveTypeRefInterfaceTypeKindValueMismatchError(typeRef) };
		}
	}

	private sealed class VisitorOfIEdmReference : VisitorOfT<IEdmReference>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmReference edmReference, List<object> followup, List<object> references)
		{
			if (edmReference.Includes.Any() || !edmReference.IncludeAnnotations.Any())
			{
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(edmReference, "Includes/IncludeAnnotations") };
		}
	}

	private sealed class VisitorOfIEdmInclude : VisitorOfT<IEdmInclude>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmInclude edmInclude, List<object> followup, List<object> references)
		{
			if (!string.IsNullOrEmpty(edmInclude.Namespace))
			{
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(edmInclude, "Namespace") };
		}
	}

	private sealed class VisitorOfIEdmIncludeAnnotations : VisitorOfT<IEdmIncludeAnnotations>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmIncludeAnnotations edmIncludeAnnotations, List<object> followup, List<object> references)
		{
			if (!string.IsNullOrEmpty(edmIncludeAnnotations.TermNamespace))
			{
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(edmIncludeAnnotations, "TermNamespace") };
		}
	}

	private sealed class VisitorOfIEdmExpression : VisitorOfT<IEdmExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmExpression expression, List<object> followup, List<object> references)
		{
			EdmError edmError = null;
			if (!IsCheckableBad(expression))
			{
				switch (expression.ExpressionKind)
				{
				case EdmExpressionKind.IntegerConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmIntegerConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.StringConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmStringConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.BinaryConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmBinaryConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.BooleanConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmBooleanConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.DateConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmDateConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.DateTimeOffsetConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmDateTimeOffsetConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.DurationConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmDurationConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.DecimalConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmDecimalConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.FloatingConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmFloatingConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.GuidConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmGuidConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.TimeOfDayConstant:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmTimeOfDayConstantExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.Null:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmNullExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.Record:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmRecordExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.Collection:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmCollectionExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.Path:
				case EdmExpressionKind.PropertyPath:
				case EdmExpressionKind.NavigationPropertyPath:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmPathExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.EnumMember:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmEnumMemberExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.If:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmIfExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.Cast:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmCastExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.IsType:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmIsTypeExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.FunctionApplication:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmApplyExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.Labeled:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmLabeledExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				case EdmExpressionKind.LabeledExpressionReference:
					edmError = CheckForInterfaceKindValueMismatchError<IEdmExpression, EdmExpressionKind, IEdmLabeledExpressionReferenceExpression>(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				default:
					edmError = CreateInterfaceKindValueUnexpectedError(expression, expression.ExpressionKind, "ExpressionKind");
					break;
				}
			}
			if (edmError == null)
			{
				return null;
			}
			return new EdmError[1] { edmError };
		}
	}

	private sealed class VisitorOfIEdmRecordExpression : VisitorOfT<IEdmRecordExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmRecordExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(expression, expression.Properties, "Properties", followup, ref errors);
			if (expression.DeclaredType != null)
			{
				followup.Add(expression.DeclaredType);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmPropertyConstructor : VisitorOfT<IEdmPropertyConstructor>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmPropertyConstructor expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (expression.Name == null)
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "Name"), ref errors);
			}
			if (expression.Value != null)
			{
				followup.Add(expression.Value);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "Value"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmCollectionExpression : VisitorOfT<IEdmCollectionExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmCollectionExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(expression, expression.Elements, "Elements", followup, ref errors);
			if (expression.DeclaredType != null)
			{
				followup.Add(expression.DeclaredType);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmLabeledElement : VisitorOfT<IEdmLabeledExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmLabeledExpression expression, List<object> followup, List<object> references)
		{
			if (expression.Expression != null)
			{
				followup.Add(expression.Expression);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(expression, "Expression") };
		}
	}

	private sealed class VisitorOfIEdmPathExpression : VisitorOfT<IEdmPathExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmPathExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			List<string> targetList = new List<string>();
			ProcessEnumerable(expression, expression.PathSegments, "Path", targetList, ref errors);
			return errors;
		}
	}

	private sealed class VistorOfIEdmEnumMemberExpression : VisitorOfT<IEdmEnumMemberExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEnumMemberExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(expression, expression.EnumMembers, "EnumMembers", followup, ref errors);
			return errors;
		}
	}

	private sealed class VistorOfIEdmIfExpression : VisitorOfT<IEdmIfExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmIfExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (expression.TestExpression != null)
			{
				followup.Add(expression.TestExpression);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "TestExpression"), ref errors);
			}
			if (expression.TrueExpression != null)
			{
				followup.Add(expression.TrueExpression);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "TrueExpression"), ref errors);
			}
			if (expression.FalseExpression != null)
			{
				followup.Add(expression.FalseExpression);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "FalseExpression"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VistorOfIEdmCastExpression : VisitorOfT<IEdmCastExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmCastExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (expression.Operand != null)
			{
				followup.Add(expression.Operand);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "Operand"), ref errors);
			}
			if (expression.Type != null)
			{
				followup.Add(expression.Type);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "Type"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VistorOfIEdmIsTypeExpression : VisitorOfT<IEdmIsTypeExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmIsTypeExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (expression.Operand != null)
			{
				followup.Add(expression.Operand);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "Operand"), ref errors);
			}
			if (expression.Type != null)
			{
				followup.Add(expression.Type);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "Type"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VistorOfIEdmFunctionApplicationExpression : VisitorOfT<IEdmApplyExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmApplyExpression expression, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (expression.AppliedFunction != null)
			{
				followup.Add(expression.AppliedFunction);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(expression, "AppliedFunction"), ref errors);
			}
			ProcessEnumerable(expression, expression.Arguments, "Arguments", followup, ref errors);
			return errors;
		}
	}

	private sealed class VistorOfIEdmLabeledElementReferenceExpression : VisitorOfT<IEdmLabeledExpressionReferenceExpression>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmLabeledExpressionReferenceExpression expression, List<object> followup, List<object> references)
		{
			if (expression.ReferencedLabeledExpression != null)
			{
				references.Add(expression.ReferencedLabeledExpression);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(expression, "ReferencedLabeledExpression") };
		}
	}

	private sealed class VisitorOfIEdmValue : VisitorOfT<IEdmValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmValue value, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (value.Type != null)
			{
				followup.Add(value.Type);
			}
			switch (value.ValueKind)
			{
			case EdmValueKind.Binary:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmBinaryValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Boolean:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmBooleanValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Collection:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmCollectionValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.DateTimeOffset:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmDateTimeOffsetValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Decimal:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmDecimalValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Enum:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmEnumValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Floating:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmFloatingValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Guid:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmGuidValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Integer:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmIntegerValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Null:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmNullValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.String:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmStringValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Structured:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmStructuredValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Duration:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmDurationValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.Date:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmDateValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.TimeOfDay:
				CollectErrors(CheckForInterfaceKindValueMismatchError<IEdmValue, EdmValueKind, IEdmTimeOfDayValue>(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			default:
				CollectErrors(CreateInterfaceKindValueUnexpectedError(value, value.ValueKind, "ValueKind"), ref errors);
				break;
			case EdmValueKind.None:
				break;
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmDelayedValue : VisitorOfT<IEdmDelayedValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmDelayedValue value, List<object> followup, List<object> references)
		{
			if (value.Value != null)
			{
				followup.Add(value.Value);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(value, "Value") };
		}
	}

	private sealed class VisitorOfIEdmPropertyValue : VisitorOfT<IEdmPropertyValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmPropertyValue value, List<object> followup, List<object> references)
		{
			if (value.Name != null)
			{
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(value, "Name") };
		}
	}

	private sealed class VisitorOfIEdmEnumValue : VisitorOfT<IEdmEnumValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmEnumValue value, List<object> followup, List<object> references)
		{
			if (value.Value != null)
			{
				followup.Add(value.Value);
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(value, "Value") };
		}
	}

	private sealed class VisitorOfIEdmCollectionValue : VisitorOfT<IEdmCollectionValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmCollectionValue value, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(value, value.Elements, "Elements", followup, ref errors);
			return errors;
		}
	}

	private sealed class VisitorOfIEdmStructuredValue : VisitorOfT<IEdmStructuredValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmStructuredValue value, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			ProcessEnumerable(value, value.PropertyValues, "PropertyValues", followup, ref errors);
			return errors;
		}
	}

	private sealed class VisitorOfIEdmBinaryValue : VisitorOfT<IEdmBinaryValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmBinaryValue value, List<object> followup, List<object> references)
		{
			if (value.Value != null)
			{
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(value, "Value") };
		}
	}

	private sealed class VisitorOfIEdmStringValue : VisitorOfT<IEdmStringValue>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmStringValue value, List<object> followup, List<object> references)
		{
			if (value.Value != null)
			{
				return null;
			}
			return new EdmError[1] { CreatePropertyMustNotBeNullError(value, "Value") };
		}
	}

	private sealed class VisitorOfIEdmVocabularyAnnotation : VisitorOfT<IEdmVocabularyAnnotation>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmVocabularyAnnotation annotation, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (annotation.Term != null)
			{
				references.Add(annotation.Term);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(annotation, "Term"), ref errors);
			}
			if (annotation.Target != null)
			{
				references.Add(annotation.Target);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(annotation, "Target"), ref errors);
			}
			if (annotation.Value != null)
			{
				followup.Add(annotation.Value);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(annotation, "Value"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmPropertyValueBinding : VisitorOfT<IEdmPropertyValueBinding>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmPropertyValueBinding binding, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (binding.Value != null)
			{
				followup.Add(binding.Value);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(binding, "Value"), ref errors);
			}
			if (binding.BoundProperty != null)
			{
				references.Add(binding.BoundProperty);
			}
			else
			{
				CollectErrors(CreatePropertyMustNotBeNullError(binding, "BoundProperty"), ref errors);
			}
			return errors;
		}
	}

	private sealed class VisitorOfIEdmDirectValueAnnotation : VisitorOfT<IEdmDirectValueAnnotation>
	{
		protected override IEnumerable<EdmError> VisitT(IEdmDirectValueAnnotation annotation, List<object> followup, List<object> references)
		{
			List<EdmError> errors = null;
			if (annotation.NamespaceUri == null)
			{
				CollectErrors(CreatePropertyMustNotBeNullError(annotation, "NamespaceUri"), ref errors);
			}
			if (annotation.Value == null)
			{
				CollectErrors(CreatePropertyMustNotBeNullError(annotation, "Value"), ref errors);
			}
			return errors;
		}
	}

	private static readonly Dictionary<Type, VisitorBase> InterfaceVisitors = CreateInterfaceVisitorsMap();

	private static readonly Memoizer<Type, IEnumerable<VisitorBase>> ConcreteTypeInterfaceVisitors = new Memoizer<Type, IEnumerable<VisitorBase>>(ComputeInterfaceVisitorsForObject, null);

	private readonly HashSetInternal<object> visited = new HashSetInternal<object>();

	private readonly HashSetInternal<object> visitedBad = new HashSetInternal<object>();

	private readonly HashSetInternal<object> danglingReferences = new HashSetInternal<object>();

	private readonly HashSetInternal<object> skipVisitation;

	private readonly bool validateDirectValueAnnotations;

	private readonly IEdmModel model;

	private InterfaceValidator(HashSetInternal<object> skipVisitation, IEdmModel model, bool validateDirectValueAnnotations)
	{
		this.skipVisitation = skipVisitation;
		this.model = model;
		this.validateDirectValueAnnotations = validateDirectValueAnnotations;
	}

	public static IEnumerable<EdmError> ValidateModelStructureAndSemantics(IEdmModel model, ValidationRuleSet semanticRuleSet)
	{
		InterfaceValidator modelValidator = new InterfaceValidator(null, model, validateDirectValueAnnotations: true);
		List<EdmError> list = new List<EdmError>(modelValidator.ValidateStructure(model));
		InterfaceValidator referencesValidator = new InterfaceValidator(modelValidator.visited, model, validateDirectValueAnnotations: false);
		IEnumerable<object> enumerable = modelValidator.danglingReferences;
		while (enumerable.FirstOrDefault() != null)
		{
			foreach (object item in enumerable)
			{
				list.AddRange(referencesValidator.ValidateStructure(item));
			}
			enumerable = referencesValidator.danglingReferences.ToArray();
		}
		if (list.Any(ValidationHelper.IsInterfaceCritical))
		{
			return list;
		}
		ValidationContext validationContext = new ValidationContext(model, (object item) => modelValidator.visitedBad.Contains(item) || referencesValidator.visitedBad.Contains(item));
		Dictionary<Type, List<ValidationRule>> concreteTypeSemanticInterfaceVisitors = new Dictionary<Type, List<ValidationRule>>();
		foreach (object item2 in modelValidator.visited)
		{
			if (modelValidator.visitedBad.Contains(item2))
			{
				continue;
			}
			foreach (ValidationRule item3 in GetSemanticInterfaceVisitorsForObject(item2.GetType(), semanticRuleSet, concreteTypeSemanticInterfaceVisitors))
			{
				item3.Evaluate(validationContext, item2);
			}
		}
		list.AddRange(validationContext.Errors);
		return list;
	}

	public static IEnumerable<EdmError> GetStructuralErrors(IEdmElement item)
	{
		IEdmModel edmModel = item as IEdmModel;
		InterfaceValidator interfaceValidator = new InterfaceValidator(null, edmModel, edmModel != null);
		return interfaceValidator.ValidateStructure(item);
	}

	private static Dictionary<Type, VisitorBase> CreateInterfaceVisitorsMap()
	{
		Dictionary<Type, VisitorBase> dictionary = new Dictionary<Type, VisitorBase>();
		IEnumerable<Type> nonPublicNestedTypes = typeof(InterfaceValidator).GetNonPublicNestedTypes();
		foreach (Type item in nonPublicNestedTypes)
		{
			if (item.IsClass())
			{
				Type baseType = item.GetBaseType();
				if (baseType.IsGenericType() && (object)baseType.GetBaseType() == typeof(VisitorBase))
				{
					dictionary.Add(PlatformHelper.GetGenericArguments(baseType)[0], (VisitorBase)Activator.CreateInstance(item));
				}
			}
		}
		return dictionary;
	}

	private static IEnumerable<VisitorBase> ComputeInterfaceVisitorsForObject(Type objectType)
	{
		List<VisitorBase> list = new List<VisitorBase>();
		foreach (Type @interface in PlatformHelper.GetInterfaces(objectType))
		{
			if (InterfaceVisitors.TryGetValue(@interface, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private static EdmError CreatePropertyMustNotBeNullError<T>(T item, string propertyName)
	{
		return new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalPropertyValueMustNotBeNull, Strings.EdmModel_Validator_Syntactic_PropertyMustNotBeNull(typeof(T).Name, propertyName));
	}

	private static EdmError CreateEnumPropertyOutOfRangeError<T, E>(T item, E enumValue, string propertyName)
	{
		return new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalEnumPropertyValueOutOfRange, Strings.EdmModel_Validator_Syntactic_EnumPropertyValueOutOfRange(typeof(T).Name, propertyName, typeof(E).Name, enumValue));
	}

	private static EdmError CheckForInterfaceKindValueMismatchError<T, K, I>(T item, K kind, string propertyName)
	{
		if (item is I)
		{
			return null;
		}
		return new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalKindValueMismatch, Strings.EdmModel_Validator_Syntactic_InterfaceKindValueMismatch(kind, typeof(T).Name, propertyName, typeof(I).Name));
	}

	private static EdmError CreateInterfaceKindValueUnexpectedError<T, K>(T item, K kind, string propertyName)
	{
		return new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalKindValueUnexpected, Strings.EdmModel_Validator_Syntactic_InterfaceKindValueUnexpected(kind, typeof(T).Name, propertyName));
	}

	private static EdmError CreateTypeRefInterfaceTypeKindValueMismatchError<T>(T item) where T : IEdmTypeReference
	{
		return new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalKindValueMismatch, Strings.EdmModel_Validator_Syntactic_TypeRefInterfaceTypeKindValueMismatch(typeof(T).Name, item.Definition.TypeKind));
	}

	private static EdmError CreatePrimitiveTypeRefInterfaceTypeKindValueMismatchError<T>(T item) where T : IEdmPrimitiveTypeReference
	{
		return new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalKindValueMismatch, Strings.EdmModel_Validator_Syntactic_TypeRefInterfaceTypeKindValueMismatch(typeof(T).Name, ((IEdmPrimitiveType)item.Definition).PrimitiveKind));
	}

	private static void ProcessEnumerable<T, E>(T item, IEnumerable<E> enumerable, string propertyName, IList targetList, ref List<EdmError> errors)
	{
		if (enumerable == null)
		{
			CollectErrors(CreatePropertyMustNotBeNullError(item, propertyName), ref errors);
			return;
		}
		foreach (E item2 in enumerable)
		{
			if (item2 != null)
			{
				targetList.Add(item2);
				continue;
			}
			CollectErrors(new EdmError(GetLocation(item), EdmErrorCode.InterfaceCriticalEnumerableMustNotHaveNullElements, Strings.EdmModel_Validator_Syntactic_EnumerableMustNotHaveNullElements(typeof(T).Name, propertyName)), ref errors);
			break;
		}
	}

	private static void CollectErrors(EdmError newError, ref List<EdmError> errors)
	{
		if (newError != null)
		{
			if (errors == null)
			{
				errors = new List<EdmError>();
			}
			errors.Add(newError);
		}
	}

	private static bool IsCheckableBad(object element)
	{
		if (element is IEdmCheckable { Errors: not null } edmCheckable)
		{
			return edmCheckable.Errors.Count() > 0;
		}
		return false;
	}

	private static EdmLocation GetLocation(object item)
	{
		if (!(item is IEdmLocatable { Location: not null } edmLocatable))
		{
			return new ObjectLocation(item);
		}
		return edmLocatable.Location;
	}

	private static IEnumerable<ValidationRule> GetSemanticInterfaceVisitorsForObject(Type objectType, ValidationRuleSet ruleSet, Dictionary<Type, List<ValidationRule>> concreteTypeSemanticInterfaceVisitors)
	{
		if (!concreteTypeSemanticInterfaceVisitors.TryGetValue(objectType, out var value))
		{
			value = new List<ValidationRule>();
			foreach (Type @interface in PlatformHelper.GetInterfaces(objectType))
			{
				value.AddRange(ruleSet.GetRules(@interface));
			}
			concreteTypeSemanticInterfaceVisitors.Add(objectType, value);
		}
		return value;
	}

	private IEnumerable<EdmError> ValidateStructure(object item)
	{
		if (item is IEdmValidCoreModelElement || visited.Contains(item) || (skipVisitation != null && skipVisitation.Contains(item)))
		{
			return Enumerable.Empty<EdmError>();
		}
		visited.Add(item);
		if (danglingReferences.Contains(item))
		{
			danglingReferences.Remove(item);
		}
		List<EdmError> list = null;
		List<object> list2 = new List<object>();
		List<object> list3 = new List<object>();
		IEnumerable<VisitorBase> enumerable = ConcreteTypeInterfaceVisitors.Evaluate(item.GetType());
		foreach (VisitorBase item2 in enumerable)
		{
			IEnumerable<EdmError> enumerable2 = item2.Visit(item, list2, list3);
			if (enumerable2 == null)
			{
				continue;
			}
			foreach (EdmError item3 in enumerable2)
			{
				if (list == null)
				{
					list = new List<EdmError>();
				}
				list.Add(item3);
			}
		}
		if (list != null)
		{
			visitedBad.Add(item);
			return list;
		}
		List<EdmError> list4 = new List<EdmError>();
		if (validateDirectValueAnnotations && item is IEdmElement element)
		{
			foreach (IEdmDirectValueAnnotation item4 in model.DirectValueAnnotations(element))
			{
				list4.AddRange(ValidateStructure(item4));
			}
		}
		foreach (object item5 in list2)
		{
			list4.AddRange(ValidateStructure(item5));
		}
		foreach (object item6 in list3)
		{
			CollectReference(item6);
		}
		return list4;
	}

	private void CollectReference(object reference)
	{
		if (!(reference is IEdmValidCoreModelElement) && !visited.Contains(reference) && (skipVisitation == null || !skipVisitation.Contains(reference)))
		{
			danglingReferences.Add(reference);
		}
	}
}
