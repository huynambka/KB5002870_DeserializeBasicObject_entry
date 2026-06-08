using System;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DurationConversionExpression : Expression
{
	internal Expression durationExpression;

	internal Expression unitsExpression;

	public override string Name => "ProjDurConv";

	public DurationConversionExpression(Expression durationExpression)
		: base(ExpressionType.DurationConversionExpression)
	{
		this.durationExpression = durationExpression;
		InitDependentFields(this.durationExpression.GetDependentFields());
	}

	public DurationConversionExpression(Expression durationExpression, Expression unitsExpression)
		: base(ExpressionType.DurationConversionExpression)
	{
		this.durationExpression = durationExpression;
		this.unitsExpression = unitsExpression;
		InitDependentFields(Expression.Merge(this.durationExpression.GetDependentFields(), this.unitsExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = durationExpression.Evaluate(context, nodeId);
		if (obj == null)
		{
			return null;
		}
		bool valid = false;
		int result = 0;
		if (FormulaConvert.IsNumber(obj))
		{
			valid = true;
			result = (int)FormulaConvert.ToNumber(context.TextConverter, obj) * 10;
		}
		else if (obj is string)
		{
			valid = context.TextConverter.Duration.TryParse(obj.ToString(), out result);
		}
		if (valid)
		{
			object obj2 = null;
			int num = FormulaConvert.ToInt32(value: (unitsExpression == null) ? ((object)context.DefaultDurationUnits) : unitsExpression.Evaluate(context, nodeId), textConverter: context.TextConverter, valid: ref valid);
			if (valid)
			{
				return context.TextConverter.Duration.ToString(result, (DurationFormatType)num);
			}
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", durationExpression, (unitsExpression == null) ? "" : (", " + unitsExpression), ")");
	}
}
