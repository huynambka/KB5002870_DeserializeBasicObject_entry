using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmEntityContainer : IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	IEnumerable<IEdmEntityContainerElement> Elements { get; }

	IEdmEntitySet FindEntitySet(string setName);

	IEdmSingleton FindSingleton(string singletonName);

	IEnumerable<IEdmOperationImport> FindOperationImports(string operationName);
}
