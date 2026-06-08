using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsDecimalTypeReference : CsdlSemanticsPrimitiveTypeReference, IEdmDecimalTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	public int? Precision => ((CsdlDecimalTypeReference)Reference).Precision;

	public int? Scale => ((CsdlDecimalTypeReference)Reference).Scale;

	public CsdlSemanticsDecimalTypeReference(CsdlSemanticsSchema schema, CsdlDecimalTypeReference reference)
		: base(schema, reference)
	{
	}
}
