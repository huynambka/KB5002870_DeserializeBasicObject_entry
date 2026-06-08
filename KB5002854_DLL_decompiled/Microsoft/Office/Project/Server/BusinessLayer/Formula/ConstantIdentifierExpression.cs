using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ConstantIdentifierExpression : Expression
{
	private readonly string constant;

	public override string Name => constant;

	public ConstantIdentifierExpression(string constant)
		: base(ExpressionType.ConstantIdentifierExpression)
	{
		this.constant = constant;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return new BasicParseInfoProvider(CultureInfo.InvariantCulture).GetConstant(constant).Evaluate();
	}
}
