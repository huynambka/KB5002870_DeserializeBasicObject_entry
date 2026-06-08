using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadEntityContainer : BadElement, IEdmEntityContainer, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string namespaceName;

	private readonly string name;

	public IEnumerable<IEdmEntityContainerElement> Elements => Enumerable.Empty<IEdmEntityContainerElement>();

	public string Namespace => namespaceName;

	public string Name => name;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.EntityContainer;

	public BadEntityContainer(string qualifiedName, IEnumerable<EdmError> errors)
		: base(errors)
	{
		qualifiedName = qualifiedName ?? string.Empty;
		EdmUtil.TryGetNamespaceNameFromQualifiedName(qualifiedName, out namespaceName, out name);
	}

	public IEdmEntitySet FindEntitySet(string setName)
	{
		return null;
	}

	public IEdmSingleton FindSingleton(string singletonName)
	{
		return null;
	}

	public IEnumerable<IEdmOperationImport> FindOperationImports(string operationName)
	{
		return null;
	}
}
