using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Validation;

internal static class ValidationHelper
{
	internal static bool IsEdmSystemNamespace(string namespaceName)
	{
		if (!(namespaceName == "Transient"))
		{
			return namespaceName == "Edm";
		}
		return true;
	}

	internal static bool AddMemberNameToHashSet(IEdmNamedElement item, HashSetInternal<string> memberNameList, ValidationContext context, EdmErrorCode errorCode, string errorString, bool suppressError)
	{
		string thingToAdd = ((item is IEdmSchemaElement element) ? element.FullName() : item.Name);
		if (!memberNameList.Add(thingToAdd))
		{
			if (!suppressError)
			{
				context.AddError(item.Location(), errorCode, errorString);
			}
			return false;
		}
		return true;
	}

	internal static bool AllPropertiesAreNullable(IEnumerable<IEdmStructuralProperty> properties)
	{
		return properties.Where((IEdmStructuralProperty p) => !p.Type.IsNullable).Count() == 0;
	}

	internal static bool HasNullableProperty(IEnumerable<IEdmStructuralProperty> properties)
	{
		return properties.Where((IEdmStructuralProperty p) => p.Type.IsNullable).Count() > 0;
	}

	internal static bool PropertySetIsSubset(IEnumerable<IEdmStructuralProperty> set, IEnumerable<IEdmStructuralProperty> subset)
	{
		return subset.Except(set).Count() <= 0;
	}

	internal static bool PropertySetsAreEquivalent(IEnumerable<IEdmStructuralProperty> set1, IEnumerable<IEdmStructuralProperty> set2)
	{
		if (set1.Count() != set2.Count())
		{
			return false;
		}
		IEnumerator<IEdmStructuralProperty> enumerator = set2.GetEnumerator();
		foreach (IEdmStructuralProperty item in set1)
		{
			enumerator.MoveNext();
			if (item != enumerator.Current)
			{
				return false;
			}
		}
		return true;
	}

	internal static bool ValidateValueCanBeWrittenAsXmlElementAnnotation(IEdmValue value, string annotationNamespace, string annotationName, out EdmError error)
	{
		if (!(value is IEdmStringValue { Value: var value2 }))
		{
			error = new EdmError(value.Location(), EdmErrorCode.InvalidElementAnnotation, Strings.EdmModel_Validator_Semantic_InvalidElementAnnotationNotIEdmStringValue);
			return false;
		}
		XmlReader xmlReader = XmlReader.Create(new StringReader(value2));
		try
		{
			if (xmlReader.NodeType != XmlNodeType.Element)
			{
				while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.Element)
				{
				}
			}
			if (xmlReader.EOF)
			{
				error = new EdmError(value.Location(), EdmErrorCode.InvalidElementAnnotation, Strings.EdmModel_Validator_Semantic_InvalidElementAnnotationValueInvalidXml);
				return false;
			}
			string namespaceURI = xmlReader.NamespaceURI;
			string localName = xmlReader.LocalName;
			if (EdmUtil.IsNullOrWhiteSpaceInternal(namespaceURI) || EdmUtil.IsNullOrWhiteSpaceInternal(localName))
			{
				error = new EdmError(value.Location(), EdmErrorCode.InvalidElementAnnotation, Strings.EdmModel_Validator_Semantic_InvalidElementAnnotationNullNamespaceOrName);
				return false;
			}
			if ((annotationNamespace != null && !(namespaceURI == annotationNamespace)) || (annotationName != null && !(localName == annotationName)))
			{
				error = new EdmError(value.Location(), EdmErrorCode.InvalidElementAnnotation, Strings.EdmModel_Validator_Semantic_InvalidElementAnnotationMismatchedTerm);
				return false;
			}
			while (xmlReader.Read())
			{
			}
			error = null;
			return true;
		}
		catch (XmlException)
		{
			error = new EdmError(value.Location(), EdmErrorCode.InvalidElementAnnotation, Strings.EdmModel_Validator_Semantic_InvalidElementAnnotationValueInvalidXml);
			return false;
		}
	}

	internal static bool IsInterfaceCritical(EdmError error)
	{
		if (error.ErrorCode >= EdmErrorCode.InterfaceCriticalPropertyValueMustNotBeNull)
		{
			return error.ErrorCode <= EdmErrorCode.InterfaceCriticalCycleInTypeHierarchy;
		}
		return false;
	}

	internal static bool ItemExistsInReferencedModel(this IEdmModel model, string fullName, bool checkEntityContainer)
	{
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			if (referencedModel.FindDeclaredType(fullName) != null || referencedModel.FindDeclaredTerm(fullName) != null || (checkEntityContainer && referencedModel.ExistsContainer(fullName)) || (referencedModel.FindDeclaredOperations(fullName) ?? Enumerable.Empty<IEdmOperation>()).FirstOrDefault() != null)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool OperationOrNameExistsInReferencedModel(this IEdmModel model, IEdmOperation operation, string operationFullName)
	{
		foreach (IEdmModel referencedModel in model.ReferencedModels)
		{
			if (referencedModel.FindDeclaredType(operationFullName) != null || referencedModel.ExistsContainer(operationFullName) || referencedModel.FindDeclaredTerm(operationFullName) != null)
			{
				return true;
			}
			IEnumerable<IEdmOperation> candidateDuplicateOperations = referencedModel.FindDeclaredOperations(operationFullName) ?? Enumerable.Empty<IEdmOperation>();
			if (DuplicateOperationValidator.IsDuplicateOperation(operation, candidateDuplicateOperations))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool TypeIndirectlyContainsTarget(IEdmEntityType source, IEdmEntityType target, HashSetInternal<IEdmEntityType> visited, IEdmModel context)
	{
		if (visited.Add(source))
		{
			if (source.IsOrInheritsFrom(target))
			{
				return true;
			}
			foreach (IEdmNavigationProperty item in source.NavigationProperties())
			{
				if (item.ContainsTarget && TypeIndirectlyContainsTarget(item.ToEntityType(), target, visited, context))
				{
					return true;
				}
			}
			foreach (IEdmStructuredType item2 in context.FindAllDerivedTypes(source))
			{
				if (item2 is IEdmEntityType source2 && TypeIndirectlyContainsTarget(source2, target, visited, context))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static IEdmEntityType ComputeNavigationPropertyTarget(IEdmNavigationProperty property)
	{
		IEdmType definition = property.Type.Definition;
		if (definition.TypeKind == EdmTypeKind.Collection)
		{
			definition = ((IEdmCollectionType)definition).ElementType.Definition;
		}
		return (IEdmEntityType)definition;
	}
}
