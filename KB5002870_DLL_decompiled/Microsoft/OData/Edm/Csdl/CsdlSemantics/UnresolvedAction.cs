using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedAction : UnresolvedOperation, IEdmAction, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public new EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Action;

	public UnresolvedAction(string qualifiedName, string errorMessage, EdmLocation location)
		: base(qualifiedName, errorMessage, location)
	{
	}
}
