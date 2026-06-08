using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmEntityContainer : EdmElement, IEdmEntityContainer, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string namespaceName;

	private readonly string name;

	private readonly List<IEdmEntityContainerElement> containerElements = new List<IEdmEntityContainerElement>();

	private readonly Dictionary<string, IEdmEntitySet> entitySetDictionary = new Dictionary<string, IEdmEntitySet>();

	private readonly Dictionary<string, IEdmSingleton> singletonDictionary = new Dictionary<string, IEdmSingleton>();

	private readonly Dictionary<string, object> operationImportDictionary = new Dictionary<string, object>();

	public IEnumerable<IEdmEntityContainerElement> Elements => containerElements;

	public string Namespace => namespaceName;

	public string Name => name;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.EntityContainer;

	public EdmEntityContainer(string namespaceName, string name)
	{
		EdmUtil.CheckArgumentNull(namespaceName, "namespaceName");
		EdmUtil.CheckArgumentNull(name, "name");
		this.namespaceName = namespaceName;
		this.name = name;
	}

	public void AddElement(IEdmEntityContainerElement element)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		containerElements.Add(element);
		switch (element.ContainerElementKind)
		{
		case EdmContainerElementKind.EntitySet:
			RegistrationHelper.AddElement((IEdmEntitySet)element, element.Name, entitySetDictionary, RegistrationHelper.CreateAmbiguousEntitySetBinding);
			break;
		case EdmContainerElementKind.Singleton:
			RegistrationHelper.AddElement((IEdmSingleton)element, element.Name, singletonDictionary, RegistrationHelper.CreateAmbiguousSingletonBinding);
			break;
		case EdmContainerElementKind.ActionImport:
		case EdmContainerElementKind.FunctionImport:
			RegistrationHelper.AddOperationImport((IEdmOperationImport)element, element.Name, operationImportDictionary);
			break;
		case EdmContainerElementKind.None:
			throw new InvalidOperationException(Strings.EdmEntityContainer_CannotUseElementWithTypeNone);
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_ContainerElementKind(element.ContainerElementKind));
		}
	}

	public virtual EdmEntitySet AddEntitySet(string name, IEdmEntityType elementType)
	{
		EdmEntitySet edmEntitySet = new EdmEntitySet(this, name, elementType);
		AddElement(edmEntitySet);
		return edmEntitySet;
	}

	public virtual EdmSingleton AddSingleton(string name, IEdmEntityType entityType)
	{
		EdmSingleton edmSingleton = new EdmSingleton(this, name, entityType);
		AddElement(edmSingleton);
		return edmSingleton;
	}

	public virtual EdmFunctionImport AddFunctionImport(IEdmFunction function)
	{
		EdmFunctionImport edmFunctionImport = new EdmFunctionImport(this, function.Name, function);
		AddElement(edmFunctionImport);
		return edmFunctionImport;
	}

	public virtual EdmFunctionImport AddFunctionImport(string name, IEdmFunction function)
	{
		EdmFunctionImport edmFunctionImport = new EdmFunctionImport(this, name, function);
		AddElement(edmFunctionImport);
		return edmFunctionImport;
	}

	public virtual EdmFunctionImport AddFunctionImport(string name, IEdmFunction function, IEdmExpression entitySet)
	{
		EdmFunctionImport edmFunctionImport = new EdmFunctionImport(this, name, function, entitySet, includeInServiceDocument: false);
		AddElement(edmFunctionImport);
		return edmFunctionImport;
	}

	public virtual EdmOperationImport AddFunctionImport(string name, IEdmFunction function, IEdmExpression entitySet, bool includeInServiceDocument)
	{
		EdmOperationImport edmOperationImport = new EdmFunctionImport(this, name, function, entitySet, includeInServiceDocument);
		AddElement(edmOperationImport);
		return edmOperationImport;
	}

	public virtual EdmActionImport AddActionImport(string name, IEdmAction action, IEdmExpression entitySet)
	{
		EdmActionImport edmActionImport = new EdmActionImport(this, name, action, entitySet);
		AddElement(edmActionImport);
		return edmActionImport;
	}

	public virtual EdmActionImport AddActionImport(IEdmAction action)
	{
		EdmActionImport edmActionImport = new EdmActionImport(this, action.Name, action, null);
		AddElement(edmActionImport);
		return edmActionImport;
	}

	public virtual EdmActionImport AddActionImport(string name, IEdmAction action)
	{
		EdmActionImport edmActionImport = new EdmActionImport(this, name, action, null);
		AddElement(edmActionImport);
		return edmActionImport;
	}

	public virtual IEdmEntitySet FindEntitySet(string setName)
	{
		if (!string.IsNullOrEmpty(setName))
		{
			if (!entitySetDictionary.TryGetValue(setName, out var value))
			{
				return null;
			}
			return value;
		}
		return null;
	}

	public virtual IEdmSingleton FindSingleton(string singletonName)
	{
		if (!singletonDictionary.TryGetValue(singletonName, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<IEdmOperationImport> FindOperationImports(string operationName)
	{
		if (operationImportDictionary.TryGetValue(operationName, out var value))
		{
			if (value is List<IEdmOperationImport> result)
			{
				return result;
			}
			return new IEdmOperationImport[1] { (IEdmOperationImport)value };
		}
		return Enumerable.Empty<IEdmOperationImport>();
	}
}
