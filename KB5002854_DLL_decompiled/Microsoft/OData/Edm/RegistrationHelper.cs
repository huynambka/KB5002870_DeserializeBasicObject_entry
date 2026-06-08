using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal static class RegistrationHelper
{
	internal static void RegisterSchemaElement(IEdmSchemaElement element, Dictionary<string, IEdmSchemaType> schemaTypeDictionary, Dictionary<string, IEdmTerm> valueTermDictionary, Dictionary<string, IList<IEdmOperation>> functionGroupDictionary, Dictionary<string, IEdmEntityContainer> containerDictionary)
	{
		string name = element.FullName();
		switch (element.SchemaElementKind)
		{
		case EdmSchemaElementKind.Action:
		case EdmSchemaElementKind.Function:
			AddOperation((IEdmOperation)element, name, functionGroupDictionary);
			break;
		case EdmSchemaElementKind.TypeDefinition:
			AddElement((IEdmSchemaType)element, name, schemaTypeDictionary, CreateAmbiguousTypeBinding);
			break;
		case EdmSchemaElementKind.Term:
			AddElement((IEdmTerm)element, name, valueTermDictionary, CreateAmbiguousTermBinding);
			break;
		case EdmSchemaElementKind.EntityContainer:
		{
			if (containerDictionary.Count > 0)
			{
				throw new InvalidOperationException(Strings.EdmModel_CannotAddMoreThanOneEntityContainerToOneEdmModel);
			}
			IEdmEntityContainer element2 = (IEdmEntityContainer)element;
			AddElement(element2, name, containerDictionary, CreateAmbiguousEntityContainerBinding);
			AddElement(element2, element.Name, containerDictionary, CreateAmbiguousEntityContainerBinding);
			break;
		}
		case EdmSchemaElementKind.None:
			throw new InvalidOperationException(Strings.EdmModel_CannotUseElementWithTypeNone);
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_SchemaElementKind(element.SchemaElementKind));
		}
	}

	internal static void RegisterProperty(IEdmProperty element, string name, Dictionary<string, IEdmProperty> dictionary)
	{
		AddElement(element, name, dictionary, CreateAmbiguousPropertyBinding);
	}

	internal static void AddElement<T>(T element, string name, Dictionary<string, T> elementDictionary, Func<T, T, T> ambiguityCreator) where T : class, IEdmElement
	{
		if (elementDictionary.TryGetValue(name, out var value))
		{
			elementDictionary[name] = ambiguityCreator(value, element);
		}
		else
		{
			elementDictionary[name] = element;
		}
	}

	internal static void AddOperation(IEdmOperation operation, string name, Dictionary<string, IList<IEdmOperation>> operationListDictionary)
	{
		IList<IEdmOperation> value = null;
		if (!operationListDictionary.TryGetValue(name, out value))
		{
			value = new List<IEdmOperation>();
			operationListDictionary.Add(name, value);
		}
		value.Add(operation);
	}

	internal static void AddOperationImport(IEdmOperationImport operationImport, string name, Dictionary<string, object> operationListDictionary)
	{
		object value = null;
		if (operationListDictionary.TryGetValue(name, out value))
		{
			List<IEdmOperationImport> list = value as List<IEdmOperationImport>;
			if (list == null)
			{
				IEdmOperationImport item = (IEdmOperationImport)value;
				list = new List<IEdmOperationImport>();
				list.Add(item);
				operationListDictionary[name] = list;
			}
			list.Add(operationImport);
		}
		else
		{
			operationListDictionary[name] = operationImport;
		}
	}

	internal static IEdmSchemaType CreateAmbiguousTypeBinding(IEdmSchemaType first, IEdmSchemaType second)
	{
		if (first == second)
		{
			return first;
		}
		if (first is AmbiguousTypeBinding ambiguousTypeBinding)
		{
			ambiguousTypeBinding.AddBinding(second);
			return ambiguousTypeBinding;
		}
		return new AmbiguousTypeBinding(first, second);
	}

	internal static IEdmTerm CreateAmbiguousTermBinding(IEdmTerm first, IEdmTerm second)
	{
		if (first is AmbiguousTermBinding ambiguousTermBinding)
		{
			ambiguousTermBinding.AddBinding(second);
			return ambiguousTermBinding;
		}
		return new AmbiguousTermBinding(first, second);
	}

	internal static IEdmEntitySet CreateAmbiguousEntitySetBinding(IEdmEntitySet first, IEdmEntitySet second)
	{
		if (first is AmbiguousEntitySetBinding ambiguousEntitySetBinding)
		{
			ambiguousEntitySetBinding.AddBinding(second);
			return ambiguousEntitySetBinding;
		}
		return new AmbiguousEntitySetBinding(first, second);
	}

	internal static IEdmSingleton CreateAmbiguousSingletonBinding(IEdmSingleton first, IEdmSingleton second)
	{
		if (first is AmbiguousSingletonBinding ambiguousSingletonBinding)
		{
			ambiguousSingletonBinding.AddBinding(second);
			return ambiguousSingletonBinding;
		}
		return new AmbiguousSingletonBinding(first, second);
	}

	internal static IEdmEntityContainer CreateAmbiguousEntityContainerBinding(IEdmEntityContainer first, IEdmEntityContainer second)
	{
		if (first is AmbiguousEntityContainerBinding ambiguousEntityContainerBinding)
		{
			ambiguousEntityContainerBinding.AddBinding(second);
			return ambiguousEntityContainerBinding;
		}
		return new AmbiguousEntityContainerBinding(first, second);
	}

	private static IEdmProperty CreateAmbiguousPropertyBinding(IEdmProperty first, IEdmProperty second)
	{
		if (first is AmbiguousPropertyBinding ambiguousPropertyBinding)
		{
			ambiguousPropertyBinding.AddBinding(second);
			return ambiguousPropertyBinding;
		}
		return new AmbiguousPropertyBinding(first.DeclaringType, first, second);
	}
}
