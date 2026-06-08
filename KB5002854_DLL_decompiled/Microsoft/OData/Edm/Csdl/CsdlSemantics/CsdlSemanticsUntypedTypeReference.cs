using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsUntypedTypeReference : CsdlSemanticsElement, IEdmUntypedTypeReference, IEdmTypeReference, IEdmElement
{
	internal readonly CsdlUntypedTypeReference Reference;

	private readonly CsdlSemanticsSchema schema;

	private readonly IEdmUntypedType definition;

	public bool IsNullable => Reference.IsNullable;

	public IEdmType Definition => definition;

	public override CsdlSemanticsModel Model => schema.Model;

	public override CsdlElement Element => Reference;

	public CsdlSemanticsUntypedTypeReference(CsdlSemanticsSchema schema, CsdlUntypedTypeReference reference)
		: base(reference)
	{
		this.schema = schema;
		Reference = reference;
		definition = EdmCoreModel.Instance.GetUntypedType();
	}

	public override string ToString()
	{
		return this.ToTraceString();
	}
}
