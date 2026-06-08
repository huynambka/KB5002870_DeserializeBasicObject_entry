using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsAction : CsdlSemanticsOperation, IEdmAction, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	public override EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Action;

	public CsdlSemanticsAction(CsdlSemanticsSchema context, CsdlAction action)
		: base(context, action)
	{
	}
}
