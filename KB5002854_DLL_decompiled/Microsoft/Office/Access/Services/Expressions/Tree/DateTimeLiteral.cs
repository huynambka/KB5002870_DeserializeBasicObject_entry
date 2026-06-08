using System;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class DateTimeLiteral : Literal
{
	public DateTime Value { get; private set; }

	public DateTimeLiteral(DateTime value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		DateTime value2 = Value;
		value2 = DateTime.SpecifyKind(value2, DateTimeKind.Unspecified);
		value = value2;
		return true;
	}
}
