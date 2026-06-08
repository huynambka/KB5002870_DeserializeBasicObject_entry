using System;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FormulaWritingVisitor : StandardVisitor
{
	private StringBuilder formulaBuilder;

	private bool giVisit;

	private bool regVisit;

	private TextConverter textConv;

	private ITextConvCultureProvider context;

	private char listSeparator;

	internal string Formula => formulaBuilder.ToString();

	internal FormulaWritingVisitor()
	{
		formulaBuilder = new StringBuilder();
		listSeparator = ',';
		textConv = new TextConverter(new TranslationFormulaDataProvider.HardwiredEnglishCultureProvider());
	}

	public string VisitGI(Expression giFormula)
	{
		giVisit = true;
		Visit(giFormula);
		giVisit = false;
		return Formula;
	}

	public Expression VisitRegional(Expression expression, ITextConvCultureProvider context)
	{
		TextConverter textConverter = textConv;
		regVisit = true;
		listSeparator = context.LocaleCulture.TextInfo.ListSeparator[0];
		textConv = new TextConverter(context);
		this.context = context;
		Expression result = Visit(expression);
		listSeparator = ',';
		regVisit = false;
		textConv = textConverter;
		return result;
	}

	internal override Expression VisitAbsoluteValueExpression(AbsoluteValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitAddExpression(AddExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" + ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitAndExpression(AndExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.AppendFormat(" {0} ", expression.Name);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitArcTangentExpression(ArcTangentExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitBooleanExpression(BooleanExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitByteExpression(ByteExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitCharCodeExpression(CharCodeExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitCharExpression(CharExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitChooseExpression(ChooseExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.subExpressions[0] = Visit(expression.subExpressions[0]);
		for (int i = 1; i < expression.subExpressions.Length; i++)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.subExpressions[i] = Visit(expression.subExpressions[i]);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitConditionalExpression(ConditionalExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.conditionExpression = Visit(expression.conditionExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.trueExpression = Visit(expression.trueExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.falseExpression = Visit(expression.falseExpression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitConstantExpression(ConstantExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		if (regVisit && expression.IsDate())
		{
			DateTime date = expression.GetDate();
			Microsoft.Office.Project.Conversion.Utilities.ConvertToDateTime(date, out var result, context.LocaleCulture);
			formulaBuilder.Append("#");
			formulaBuilder.AppendFormat("{0}", textConv.Date.ToString(result, DateFormatType.ShortDate));
			formulaBuilder.Append("#");
		}
		else if (giVisit)
		{
			formulaBuilder.AppendFormat("{0}", expression.GIName);
		}
		else
		{
			object value = expression.Value;
			int? num = value as int?;
			double? num2 = (num.HasValue ? ((double?)null) : (value as double?));
			decimal? num3 = ((num.HasValue || num2.HasValue) ? ((decimal?)null) : (value as decimal?));
			if (num.HasValue || num2.HasValue || num3.HasValue)
			{
				formulaBuilder.AppendFormat("{0}", num.HasValue ? num.Value.ToString(textConv.NumberFormat) : (num2.HasValue ? num2.Value.ToString(textConv.NumberFormat) : num3.Value.ToString(textConv.NumberFormat)));
			}
			else
			{
				formulaBuilder.AppendFormat("{0}", expression.Name);
			}
		}
		return expression;
	}

	internal override Expression VisitConstantGIExpression(ConstantGIExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}", expression.Name);
		return expression;
	}

	internal override Expression VisitConstantIdentifierExpression(ConstantIdentifierExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}", expression.Name);
		return expression;
	}

	internal override Expression VisitCosExpression(CosExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitCurrencyExpression(CurrencyExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitCurrentDateExpression(CurrentDateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}()", expression.Name);
		return expression;
	}

	internal override Expression VisitDateAddExpression(DateAddExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.intervalExpression = Visit(expression.intervalExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.numberExpression = Visit(expression.numberExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.dateExpression = Visit(expression.dateExpression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDateConversionExpression(DateConversionExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.dateExpression = Visit(expression.dateExpression);
		if (expression.unitsExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.unitsExpression = Visit(expression.unitsExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDateDiffExpression(DateDiffExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.unitExpression = Visit(expression.unitExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.date1Expression = Visit(expression.date1Expression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.date2Expression = Visit(expression.date2Expression);
		if (expression.dayOfTheWeekExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.dayOfTheWeekExpression = Visit(expression.dayOfTheWeekExpression);
			if (expression.firstWeekExpression != null)
			{
				formulaBuilder.AppendFormat("{0} ", listSeparator);
				expression.firstWeekExpression = Visit(expression.firstWeekExpression);
			}
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDateExpression(DateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDatePartExpression(DatePartExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.formatExpression = Visit(expression.formatExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.dateExpression = Visit(expression.dateExpression);
		if (expression.dayExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.dayExpression = Visit(expression.dayExpression);
			if (expression.weekExpression != null)
			{
				formulaBuilder.AppendFormat("{0} ", listSeparator);
				expression.weekExpression = Visit(expression.weekExpression);
			}
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDateSerialExpression(DateSerialExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.yearExpression = Visit(expression.yearExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.monthExpression = Visit(expression.monthExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.dayExpression = Visit(expression.dayExpression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDateSubtractExpression(DateSubtractExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.dateExpression = Visit(expression.dateExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.durationExpression = Visit(expression.durationExpression);
		if (expression.calendarExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.calendarExpression = Visit(expression.calendarExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDateValueExpression(DateValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDayExpression(DayExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDayOfWeekExpression(DayOfWeekExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.dateExpression = Visit(expression.dateExpression);
		if (expression.startExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.startExpression = Visit(expression.startExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDecimalExpression(DecimalExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDivideExpression(DivideExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" / ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitDoubleExpression(DoubleExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitDurationConversionExpression(DurationConversionExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.durationExpression = Visit(expression.durationExpression);
		if (expression.unitsExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.unitsExpression = Visit(expression.unitsExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitEqualExpression(EqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" = ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitExpExpression(ExpExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitFieldExpression(FieldExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("[{0}]", expression.Name);
		return expression;
	}

	internal override Expression VisitFindStringExpression(FindStringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		if (expression.startExpression != null)
		{
			expression.startExpression = Visit(expression.startExpression);
			formulaBuilder.AppendFormat("{0} ", listSeparator);
		}
		expression.textExpression = Visit(expression.textExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.targetExpression = Visit(expression.targetExpression);
		if (expression.compareExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.compareExpression = Visit(expression.compareExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitFixExpression(FixExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitFormatExpression(FormatExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.valueExpression = Visit(expression.valueExpression);
		if (expression.formatExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.formatExpression = Visit(expression.formatExpression);
			if (expression.dayExpression != null)
			{
				formulaBuilder.AppendFormat("{0} ", listSeparator);
				expression.dayExpression = Visit(expression.dayExpression);
				if (expression.weekExpression != null)
				{
					formulaBuilder.AppendFormat("{0} ", listSeparator);
					expression.weekExpression = Visit(expression.weekExpression);
				}
			}
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitGreaterEqualExpression(GreaterEqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" >= ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitGreaterExpression(GreaterExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" > ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitHexExpression(HexExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitHourExpression(HourExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitInt16Expression(Int16Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitInt32Expression(Int32Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitIntegerDivideExpression(IntegerDivideExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" \\ ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitIntExpression(IntExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitIsDateExpression(IsDateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitIsNullExpression(IsNullExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitIsNumericExpression(IsNumericExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitLeftExpression(LeftExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.Expression2 = Visit(expression.Expression2);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitLeftTrimExpression(LeftTrimExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitLengthExpression(LengthExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitLessEqualExpression(LessEqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" <= ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitLessExpression(LessExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" < ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitLogExpression(LogExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitLowerCaseExpression(LowerCaseExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitMinuteExpression(MinuteExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitModExpression(ModExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.AppendFormat(" {0} ", expression.Name);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitMonthExpression(MonthExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitMultiplyExpression(MultiplyExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" * ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitNegateExpression(NegateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.Append("-");
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal override Expression VisitNotEqualExpression(NotEqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" <> ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitNotExpression(NotExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0} ", expression.Name);
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal override Expression VisitNowExpression(NowExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.Append("Now()");
		return expression;
	}

	internal override Expression VisitNumberExpression(NumberExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitNumberToStringExpression(NumberToStringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitOctExpression(OctExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitOrExpression(OrExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.AppendFormat(" {0} ", expression.Name);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitParenthesisExpression(ParenthesisExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.Append("(");
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitPowerExpression(PowerExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" ^ ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitProjectDateValueExpression(ProjectDateValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitProjDateAddExpression(ProjDateAddExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.dateExpression = Visit(expression.dateExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.durationExpression = Visit(expression.durationExpression);
		if (expression.calendarExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.calendarExpression = Visit(expression.calendarExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitProjDateDiffExpression(ProjDateDiffExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.date1Expression = Visit(expression.date1Expression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.date2Expression = Visit(expression.date2Expression);
		if (expression.calendarExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.calendarExpression = Visit(expression.calendarExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitProjectDurationValueExpression(ProjectDurationValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitRandomExpression(RandomExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.seedExpression = Visit(expression.seedExpression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitRepeatCharExpression(RepeatCharExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.Expression2 = Visit(expression.Expression2);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitRightExpression(RightExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.Expression2 = Visit(expression.Expression2);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitRightTrimExpression(RightTrimExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitRoundExpression(RoundExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.valueExpression = Visit(expression.valueExpression);
		if (expression.placesExpression != null)
		{
			formulaBuilder.Append(",");
			expression.placesExpression = Visit(expression.placesExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSecondExpression(SecondExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSignExpression(SignExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSinExpression(SinExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSingleExpression(SingleExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSpaceExpression(SpaceExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSquareRootExpression(SquareRootExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitStringComparisonExpression(StringComparisonExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.text1Expression = Visit(expression.text1Expression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.text2Expression = Visit(expression.text2Expression);
		if (expression.compareExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.compareExpression = Visit(expression.compareExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitStringConcatenationExpression(StringConcatenationExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" & ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitStringConstantExpression(StringConstantExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}", expression.Name);
		return expression;
	}

	internal override Expression VisitStringConversionExpression(StringConversionExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.textExpression = Visit(expression.textExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.conversionExpression = Visit(expression.conversionExpression);
		if (expression.lcidExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.lcidExpression = Visit(expression.lcidExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitStringExpression(StringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSubstringExpression(SubstringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.textExpression = Visit(expression.textExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.startExpression = Visit(expression.startExpression);
		if (expression.lengthExpression != null)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.lengthExpression = Visit(expression.lengthExpression);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitSubtractExpression(SubtractExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		formulaBuilder.Append(" - ");
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal override Expression VisitSwitchExpression(SwitchExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.subExpressions[0] = Visit(expression.subExpressions[0]);
		for (int i = 1; i < expression.subExpressions.Length; i++)
		{
			formulaBuilder.AppendFormat("{0} ", listSeparator);
			expression.subExpressions[i] = Visit(expression.subExpressions[i]);
		}
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitTanExpression(TanExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitTimeExpression(TimeExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}()", expression.Name);
		return expression;
	}

	internal override Expression VisitTimerExpression(TimerExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}()", expression.Name);
		return expression;
	}

	internal override Expression VisitTimeSerialExpression(TimeSerialExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.hourExpression = Visit(expression.hourExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.minuteExpression = Visit(expression.minuteExpression);
		formulaBuilder.AppendFormat("{0} ", listSeparator);
		expression.secondExpression = Visit(expression.secondExpression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitTimeValueExpression(TimeValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitTrimExpression(TrimExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitUpperCaseExpression(UpperCaseExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitVariantExpression(VariantExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitYearExpression(YearExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		formulaBuilder.AppendFormat("{0}(", expression.Name);
		expression.Expression = Visit(expression.Expression);
		formulaBuilder.Append(")");
		return expression;
	}

	internal override Expression VisitUnknownExpression(Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}
}
