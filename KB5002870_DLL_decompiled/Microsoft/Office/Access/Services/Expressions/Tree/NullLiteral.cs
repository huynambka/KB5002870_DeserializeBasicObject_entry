using System;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class NullLiteral : Literal
{
	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = DBNull.Value;
		return true;
	}
}
