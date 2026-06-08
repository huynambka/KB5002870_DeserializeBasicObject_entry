using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsStringTypeReference : CsdlSemanticsPrimitiveTypeReference, IEdmStringTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	public bool IsUnbounded => ((CsdlStringTypeReference)Reference).IsUnbounded;

	public int? MaxLength => ((CsdlStringTypeReference)Reference).MaxLength;

	public bool? IsUnicode => ((CsdlStringTypeReference)Reference).IsUnicode;

	public CsdlSemanticsStringTypeReference(CsdlSemanticsSchema schema, CsdlStringTypeReference reference)
		: base(schema, reference)
	{
	}
}
