using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsPathExpression : CsdlSemanticsExpression, IEdmPathExpression, IEdmExpression, IEdmElement
{
	protected readonly CsdlPathExpression Expression;

	protected readonly IEdmEntityType BindingContext;

	protected readonly Cache<CsdlSemanticsPathExpression, IEnumerable<string>> PathCache = new Cache<CsdlSemanticsPathExpression, IEnumerable<string>>();

	protected static readonly Func<CsdlSemanticsPathExpression, IEnumerable<string>> ComputePathFunc = (CsdlSemanticsPathExpression me) => me.ComputePath();

	public override CsdlElement Element => Expression;

	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.Path;

	public IEnumerable<string> PathSegments => PathCache.GetValue(this, ComputePathFunc, null);

	public string Path => Expression.Path;

	public CsdlSemanticsPathExpression(CsdlPathExpression expression, IEdmEntityType bindingContext, CsdlSemanticsSchema schema)
		: base(schema, expression)
	{
		Expression = expression;
		BindingContext = bindingContext;
	}

	private IEnumerable<string> ComputePath()
	{
		return Expression.Path.Split(new char[1] { '/' }, StringSplitOptions.None);
	}
}
