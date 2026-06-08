using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlApplyExpression : CsdlExpressionBase
{
	private readonly string function;

	private readonly List<CsdlExpressionBase> arguments;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.FunctionApplication;

	public string Function => function;

	public IEnumerable<CsdlExpressionBase> Arguments => arguments;

	public CsdlApplyExpression(string function, IEnumerable<CsdlExpressionBase> arguments, CsdlLocation location)
		: base(location)
	{
		this.function = function;
		this.arguments = new List<CsdlExpressionBase>(arguments);
	}
}
