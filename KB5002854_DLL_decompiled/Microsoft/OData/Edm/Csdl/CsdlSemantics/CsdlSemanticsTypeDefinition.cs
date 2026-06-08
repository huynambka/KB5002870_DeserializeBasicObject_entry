using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsTypeDefinition : CsdlSemanticsElement, IEdmType, IEdmElement
{
	public abstract EdmTypeKind TypeKind { get; }

	public EdmSchemaElementKind SchemaElementKind => EdmSchemaElementKind.TypeDefinition;

	protected CsdlSemanticsTypeDefinition(CsdlElement element)
		: base(element)
	{
	}

	public override string ToString()
	{
		return this.ToTraceString();
	}
}
