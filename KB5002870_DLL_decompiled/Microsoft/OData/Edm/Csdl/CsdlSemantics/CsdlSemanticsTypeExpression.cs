using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsTypeExpression : CsdlSemanticsElement, IEdmTypeReference, IEdmElement
{
	private readonly CsdlExpressionTypeReference expressionUsage;

	private readonly CsdlSemanticsTypeDefinition type;

	public IEdmType Definition => type;

	public bool IsNullable => expressionUsage.IsNullable;

	public override CsdlSemanticsModel Model => type.Model;

	public override CsdlElement Element => expressionUsage;

	protected CsdlSemanticsTypeExpression(CsdlExpressionTypeReference expressionUsage, CsdlSemanticsTypeDefinition type)
		: base(expressionUsage)
	{
		this.expressionUsage = expressionUsage;
		this.type = type;
	}

	public override string ToString()
	{
		return this.ToTraceString();
	}
}
