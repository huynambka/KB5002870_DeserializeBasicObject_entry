using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal abstract class CsdlSemanticsExpression : CsdlSemanticsElement, IEdmExpression, IEdmElement
{
	private readonly CsdlSemanticsSchema schema;

	public abstract EdmExpressionKind ExpressionKind { get; }

	public CsdlSemanticsSchema Schema => schema;

	public override CsdlSemanticsModel Model => schema.Model;

	protected CsdlSemanticsExpression(CsdlSemanticsSchema schema, CsdlExpressionBase element)
		: base(element)
	{
		this.schema = schema;
	}
}
