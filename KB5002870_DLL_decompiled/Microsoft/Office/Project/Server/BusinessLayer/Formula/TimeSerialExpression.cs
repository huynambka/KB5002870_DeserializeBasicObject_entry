using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TimeSerialExpression : Expression
{
	internal Expression hourExpression;

	internal Expression minuteExpression;

	internal Expression secondExpression;

	public override string Name => "TimeSerial";

	public TimeSerialExpression(Expression hourExpression, Expression minuteExpression, Expression secondExpression)
		: base(ExpressionType.TimeSerialExpression)
	{
		this.hourExpression = hourExpression;
		this.minuteExpression = minuteExpression;
		this.secondExpression = secondExpression;
		InitDependentFields(Expression.Merge(this.hourExpression.GetDependentFields(), this.minuteExpression.GetDependentFields(), this.secondExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = hourExpression.Evaluate(context, nodeId);
		object value2 = minuteExpression.Evaluate(context, nodeId);
		object value3 = secondExpression.Evaluate(context, nodeId);
		bool valid = true;
		short num = 0;
		short minutes = 0;
		short seconds = 0;
		num = FormulaConvert.ToInt16(context.TextConverter, value, ref valid);
		if (valid)
		{
			minutes = FormulaConvert.ToInt16(context.TextConverter, value2, ref valid);
		}
		if (valid)
		{
			seconds = FormulaConvert.ToInt16(context.TextConverter, value3, ref valid);
		}
		if (valid)
		{
			return FormulaConvert.InternalBaseDate.Add(new TimeSpan(num, minutes, seconds));
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", hourExpression, ", ", minuteExpression, ", ", secondExpression, ")");
	}
}
