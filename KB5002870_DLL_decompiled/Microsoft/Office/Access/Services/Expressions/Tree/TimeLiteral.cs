using System;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class TimeLiteral : Literal
{
	public DateTime Value { get; private set; }

	public TimeLiteral(DateTime value)
	{
		Value = value;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		DateTime value2 = Value;
		TimeSpan timeOfDay = DateTime.SpecifyKind(value2, DateTimeKind.Unspecified).TimeOfDay;
		value = new TimeSpan(timeOfDay.Hours, timeOfDay.Minutes, timeOfDay.Seconds);
		return true;
	}
}
