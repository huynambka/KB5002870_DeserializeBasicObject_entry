using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class StringConversionExpression : Expression
{
	internal Expression textExpression;

	internal Expression conversionExpression;

	internal Expression lcidExpression;

	public override string Name => "StrConv";

	public StringConversionExpression(Expression textExpression, Expression conversionExpression)
		: base(ExpressionType.StringConversionExpression)
	{
		this.textExpression = textExpression;
		this.conversionExpression = conversionExpression;
		lcidExpression = new ConstantExpression(Thread.CurrentThread.CurrentUICulture.LCID);
		InitDependentFields(Expression.Merge(this.textExpression.GetDependentFields(), this.conversionExpression.GetDependentFields(), lcidExpression.GetDependentFields()));
	}

	public StringConversionExpression(Expression textExpression, Expression conversionExpression, Expression lcidExpression)
		: base(ExpressionType.StringConversionExpression)
	{
		this.textExpression = textExpression;
		this.conversionExpression = conversionExpression;
		this.lcidExpression = lcidExpression;
		InitDependentFields(Expression.Merge(this.textExpression.GetDependentFields(), this.conversionExpression.GetDependentFields(), this.lcidExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = conversionExpression.Evaluate(context, nodeId);
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (valid)
		{
			string text = FormulaConvert.ToString(context.TextConverter, textExpression.Evaluate(context, nodeId));
			if (num == 0 || text == null)
			{
				return text;
			}
			object value2 = lcidExpression.Evaluate(context, nodeId);
			int culture = FormulaConvert.ToInt32(context.TextConverter, value2, ref valid);
			if (valid)
			{
				CultureInfo cultureInfo = new CultureInfo(culture);
				if (valid && cultureInfo != null)
				{
					switch (num)
					{
					case 1:
						return text.ToUpper(cultureInfo);
					case 2:
						return text.ToLower(cultureInfo);
					case 3:
					{
						StringBuilder stringBuilder = new StringBuilder();
						for (int i = 0; i < text.Length; i++)
						{
							if (i == 0 || char.IsWhiteSpace(text[i - 1]))
							{
								stringBuilder.Append(char.ToUpper(text[i], cultureInfo));
							}
							else
							{
								stringBuilder.Append(char.ToLower(text[i], cultureInfo));
							}
						}
						return stringBuilder.ToString();
					}
					}
				}
			}
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", textExpression, ", ", conversionExpression, ", ", lcidExpression, ")");
	}
}
