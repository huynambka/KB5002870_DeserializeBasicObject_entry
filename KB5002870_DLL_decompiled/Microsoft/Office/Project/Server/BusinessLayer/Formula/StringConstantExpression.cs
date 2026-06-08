using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class StringConstantExpression : Expression
{
	private readonly string constant;

	private readonly char quoteChar;

	public override string Name
	{
		get
		{
			if (constant == null)
			{
				return "#ERROR";
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{0}", new object[3] { quoteChar, constant, quoteChar });
		}
	}

	public StringConstantExpression(string constant, char quoteChar)
		: base(ExpressionType.StringConstantExpression)
	{
		this.constant = constant;
		this.quoteChar = quoteChar;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return constant.Replace(string.Format(CultureInfo.InvariantCulture, "{0}{0}", new object[1] { quoteChar }), string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { quoteChar }));
	}
}
