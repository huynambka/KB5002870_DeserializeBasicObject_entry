using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsPrimitiveTypeReference : CsdlSemanticsElement, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	internal readonly CsdlPrimitiveTypeReference Reference;

	private readonly CsdlSemanticsSchema schema;

	private readonly IEdmPrimitiveType definition;

	public bool IsNullable => Reference.IsNullable;

	public IEdmType Definition => definition;

	public override CsdlSemanticsModel Model => schema.Model;

	public override CsdlElement Element => Reference;

	public CsdlSemanticsPrimitiveTypeReference(CsdlSemanticsSchema schema, CsdlPrimitiveTypeReference reference)
		: base(reference)
	{
		this.schema = schema;
		Reference = reference;
		definition = EdmCoreModel.Instance.GetPrimitiveType(Reference.Kind);
	}

	public override string ToString()
	{
		return this.ToTraceString();
	}
}
