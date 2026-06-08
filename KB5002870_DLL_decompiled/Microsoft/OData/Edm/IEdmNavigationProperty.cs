using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmNavigationProperty : IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	IEdmNavigationProperty Partner { get; }

	EdmOnDeleteAction OnDelete { get; }

	bool ContainsTarget { get; }

	IEdmReferentialConstraint ReferentialConstraint { get; }
}
