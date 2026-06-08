using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmOperationParameter : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	IEdmTypeReference Type { get; }

	IEdmOperation DeclaringOperation { get; }
}
