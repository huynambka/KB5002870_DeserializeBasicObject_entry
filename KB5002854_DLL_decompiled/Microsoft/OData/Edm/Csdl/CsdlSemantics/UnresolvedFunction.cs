using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class UnresolvedFunction : UnresolvedOperation, IEdmFunction, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public bool IsComposable => false;

	public new EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Function;

	public UnresolvedFunction(string qualifiedName, string errorMessage, EdmLocation location)
		: base(qualifiedName, errorMessage, location)
	{
	}
}
