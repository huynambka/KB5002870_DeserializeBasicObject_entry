using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsFunction : CsdlSemanticsOperation, IEdmFunction, IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly CsdlFunction function;

	public bool IsComposable => function.IsComposable;

	public override EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.Function;

	public CsdlSemanticsFunction(CsdlSemanticsSchema context, CsdlFunction function)
		: base(context, function)
	{
		this.function = function;
	}
}
