using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmOperation : IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	IEdmTypeReference ReturnType { get; }

	IEnumerable<IEdmOperationParameter> Parameters { get; }

	bool IsBound { get; }

	IEdmPathExpression EntitySetPath { get; }

	IEdmOperationParameter FindParameter(string name);
}
