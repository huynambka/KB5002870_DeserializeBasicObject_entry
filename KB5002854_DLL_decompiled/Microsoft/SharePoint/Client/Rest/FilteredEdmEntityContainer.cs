using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.SharePoint.Client.Rest;

internal class FilteredEdmEntityContainer : IEdmEntityContainer, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private IEdmEntityContainer m_container;

	private FilteredEdmModelForMetadataDocument m_document;

	public string Name => ((IEdmNamedElement)m_container).Name;

	public string Namespace => ((IEdmSchemaElement)m_container).Namespace;

	public EdmSchemaElementKind SchemaElementKind => ((IEdmSchemaElement)m_container).SchemaElementKind;

	public IEnumerable<IEdmEntityContainerElement> Elements
	{
		get
		{
			IEnumerable<IEdmEntityContainerElement> elements = m_container.Elements;
			if (elements == null)
			{
				return elements;
			}
			return elements.Where((IEdmEntityContainerElement element) => !m_document.IsEdmEntityContainerElementExcluded(element));
		}
	}

	internal FilteredEdmEntityContainer(IEdmEntityContainer container, FilteredEdmModelForMetadataDocument document)
	{
		m_container = container;
		m_document = document;
	}

	public IEdmEntitySet FindEntitySet(string setName)
	{
		IEdmEntitySet val = m_container.FindEntitySet(setName);
		if (val != null && m_document.IsEdmEntitySetExcluded(val))
		{
			return null;
		}
		return val;
	}

	public IEnumerable<IEdmFunctionImport> FindFunctionImports(string functionName)
	{
		IEnumerable<IEdmFunctionImport> enumerable = m_container.FindFunctionImports(functionName);
		if (enumerable == null)
		{
			return enumerable;
		}
		return enumerable.Where((IEdmFunctionImport func) => !m_document.IsEdmFunctionImportExcluded(func));
	}
}
