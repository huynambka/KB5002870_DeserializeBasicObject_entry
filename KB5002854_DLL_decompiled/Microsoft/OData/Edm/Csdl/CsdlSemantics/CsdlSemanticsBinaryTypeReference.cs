using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsBinaryTypeReference : CsdlSemanticsPrimitiveTypeReference, IEdmBinaryTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	public bool IsUnbounded => ((CsdlBinaryTypeReference)Reference).IsUnbounded;

	public int? MaxLength => ((CsdlBinaryTypeReference)Reference).MaxLength;

	public CsdlSemanticsBinaryTypeReference(CsdlSemanticsSchema schema, CsdlBinaryTypeReference reference)
		: base(schema, reference)
	{
	}
}
