using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class AmbiguousEntityContainerBinding : AmbiguousBinding<IEdmEntityContainer>, IEdmEntityContainer, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly string namespaceName;

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.EntityContainer;

	public string Namespace => namespaceName;

	public IEnumerable<IEdmEntityContainerElement> Elements => Enumerable.Empty<IEdmEntityContainerElement>();

	public AmbiguousEntityContainerBinding(IEdmEntityContainer first, IEdmEntityContainer second)
		: base(first, second)
	{
		namespaceName = first.Namespace ?? string.Empty;
	}

	public IEdmEntitySet FindEntitySet(string name)
	{
		return null;
	}

	public IEdmSingleton FindSingleton(string name)
	{
		return null;
	}

	public IEnumerable<IEdmOperationImport> FindOperationImports(string operationName)
	{
		return null;
	}
}
