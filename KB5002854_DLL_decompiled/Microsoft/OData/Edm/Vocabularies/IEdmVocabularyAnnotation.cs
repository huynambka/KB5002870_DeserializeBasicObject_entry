namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmVocabularyAnnotation : IEdmElement
{
	string Qualifier { get; }

	IEdmTerm Term { get; }

	IEdmVocabularyAnnotatable Target { get; }

	IEdmExpression Value { get; }
}
