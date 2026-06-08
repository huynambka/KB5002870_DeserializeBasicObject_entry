using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmEnumMember : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	IEdmEnumMemberValue Value { get; }

	IEdmEnumType DeclaringType { get; }
}
