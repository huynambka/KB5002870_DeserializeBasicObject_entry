namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmTerm : IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	IEdmTypeReference Type { get; }

	string AppliesTo { get; }

	string DefaultValue { get; }
}
