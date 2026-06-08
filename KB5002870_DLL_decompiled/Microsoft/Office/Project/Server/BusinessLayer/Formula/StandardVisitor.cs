namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class StandardVisitor
{
	internal Expression Visit(Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression.ExpressionType switch
		{
			ExpressionType.AbsoluteValueExpression => VisitAbsoluteValueExpression(expression as AbsoluteValueExpression), 
			ExpressionType.AddExpression => VisitAddExpression(expression as AddExpression), 
			ExpressionType.AndExpression => VisitAndExpression(expression as AndExpression), 
			ExpressionType.ArcTangentExpression => VisitArcTangentExpression(expression as ArcTangentExpression), 
			ExpressionType.BinaryExpression => VisitBinaryExpression(expression as BinaryExpression), 
			ExpressionType.BooleanExpression => VisitBooleanExpression(expression as BooleanExpression), 
			ExpressionType.ByteExpression => VisitByteExpression(expression as ByteExpression), 
			ExpressionType.CharCodeExpression => VisitCharCodeExpression(expression as CharCodeExpression), 
			ExpressionType.CharExpression => VisitCharExpression(expression as CharExpression), 
			ExpressionType.ChooseExpression => VisitChooseExpression(expression as ChooseExpression), 
			ExpressionType.ConditionalExpression => VisitConditionalExpression(expression as ConditionalExpression), 
			ExpressionType.ConstantExpression => VisitConstantExpression(expression as ConstantExpression), 
			ExpressionType.ConstantGIExpression => VisitConstantGIExpression(expression as ConstantGIExpression), 
			ExpressionType.ConstantIdentifierExpression => VisitConstantIdentifierExpression(expression as ConstantIdentifierExpression), 
			ExpressionType.CosExpression => VisitCosExpression(expression as CosExpression), 
			ExpressionType.CurrencyExpression => VisitCurrencyExpression(expression as CurrencyExpression), 
			ExpressionType.CurrentDateExpression => VisitCurrentDateExpression(expression as CurrentDateExpression), 
			ExpressionType.DateAddExpression => VisitDateAddExpression(expression as DateAddExpression), 
			ExpressionType.DateConversionExpression => VisitDateConversionExpression(expression as DateConversionExpression), 
			ExpressionType.DateDiffExpression => VisitDateDiffExpression(expression as DateDiffExpression), 
			ExpressionType.DateExpression => VisitDateExpression(expression as DateExpression), 
			ExpressionType.DatePartExpression => VisitDatePartExpression(expression as DatePartExpression), 
			ExpressionType.DateSerialExpression => VisitDateSerialExpression(expression as DateSerialExpression), 
			ExpressionType.DateSubtractExpression => VisitDateSubtractExpression(expression as DateSubtractExpression), 
			ExpressionType.DateValueExpression => VisitDateValueExpression(expression as DateValueExpression), 
			ExpressionType.DayExpression => VisitDayExpression(expression as DayExpression), 
			ExpressionType.DayOfWeekExpression => VisitDayOfWeekExpression(expression as DayOfWeekExpression), 
			ExpressionType.DecimalExpression => VisitDecimalExpression(expression as DecimalExpression), 
			ExpressionType.DivideExpression => VisitDivideExpression(expression as DivideExpression), 
			ExpressionType.DoubleExpression => VisitDoubleExpression(expression as DoubleExpression), 
			ExpressionType.DurationConversionExpression => VisitDurationConversionExpression(expression as DurationConversionExpression), 
			ExpressionType.EqualExpression => VisitEqualExpression(expression as EqualExpression), 
			ExpressionType.ExpExpression => VisitExpExpression(expression as ExpExpression), 
			ExpressionType.Expression => VisitExpression(expression), 
			ExpressionType.FieldExpression => VisitFieldExpression(expression as FieldExpression), 
			ExpressionType.FindStringExpression => VisitFindStringExpression(expression as FindStringExpression), 
			ExpressionType.FixExpression => VisitFixExpression(expression as FixExpression), 
			ExpressionType.FormatExpression => VisitFormatExpression(expression as FormatExpression), 
			ExpressionType.GreaterEqualExpression => VisitGreaterEqualExpression(expression as GreaterEqualExpression), 
			ExpressionType.GreaterExpression => VisitGreaterExpression(expression as GreaterExpression), 
			ExpressionType.HexExpression => VisitHexExpression(expression as HexExpression), 
			ExpressionType.HourExpression => VisitHourExpression(expression as HourExpression), 
			ExpressionType.Int16Expression => VisitInt16Expression(expression as Int16Expression), 
			ExpressionType.Int32Expression => VisitInt32Expression(expression as Int32Expression), 
			ExpressionType.IntegerDivideExpression => VisitIntegerDivideExpression(expression as IntegerDivideExpression), 
			ExpressionType.IntExpression => VisitIntExpression(expression as IntExpression), 
			ExpressionType.IsDateExpression => VisitIsDateExpression(expression as IsDateExpression), 
			ExpressionType.IsNullExpression => VisitIsNullExpression(expression as IsNullExpression), 
			ExpressionType.IsNumericExpression => VisitIsNumericExpression(expression as IsNumericExpression), 
			ExpressionType.LeftExpression => VisitLeftExpression(expression as LeftExpression), 
			ExpressionType.LeftTrimExpression => VisitLeftTrimExpression(expression as LeftTrimExpression), 
			ExpressionType.LengthExpression => VisitLengthExpression(expression as LengthExpression), 
			ExpressionType.LessEqualExpression => VisitLessEqualExpression(expression as LessEqualExpression), 
			ExpressionType.LessExpression => VisitLessExpression(expression as LessExpression), 
			ExpressionType.LogExpression => VisitLogExpression(expression as LogExpression), 
			ExpressionType.LowerCaseExpression => VisitLowerCaseExpression(expression as LowerCaseExpression), 
			ExpressionType.MinuteExpression => VisitMinuteExpression(expression as MinuteExpression), 
			ExpressionType.ModExpression => VisitModExpression(expression as ModExpression), 
			ExpressionType.MonthExpression => VisitMonthExpression(expression as MonthExpression), 
			ExpressionType.MultiplyExpression => VisitMultiplyExpression(expression as MultiplyExpression), 
			ExpressionType.NegateExpression => VisitNegateExpression(expression as NegateExpression), 
			ExpressionType.NotEqualExpression => VisitNotEqualExpression(expression as NotEqualExpression), 
			ExpressionType.NotExpression => VisitNotExpression(expression as NotExpression), 
			ExpressionType.NowExpression => VisitNowExpression(expression as NowExpression), 
			ExpressionType.NumberExpression => VisitNumberExpression(expression as NumberExpression), 
			ExpressionType.NumberToStringExpression => VisitNumberToStringExpression(expression as NumberToStringExpression), 
			ExpressionType.OctExpression => VisitOctExpression(expression as OctExpression), 
			ExpressionType.OrExpression => VisitOrExpression(expression as OrExpression), 
			ExpressionType.ParenthesisExpression => VisitParenthesisExpression(expression as ParenthesisExpression), 
			ExpressionType.PowerExpression => VisitPowerExpression(expression as PowerExpression), 
			ExpressionType.ProjDateAddExpression => VisitProjDateAddExpression(expression as ProjDateAddExpression), 
			ExpressionType.ProjectDateValueExpression => VisitProjectDateValueExpression(expression as ProjectDateValueExpression), 
			ExpressionType.ProjDateDiffExpression => VisitProjDateDiffExpression(expression as ProjDateDiffExpression), 
			ExpressionType.ProjectDurationValueExpression => VisitProjectDurationValueExpression(expression as ProjectDurationValueExpression), 
			ExpressionType.RandomExpression => VisitRandomExpression(expression as RandomExpression), 
			ExpressionType.RepeatCharExpression => VisitRepeatCharExpression(expression as RepeatCharExpression), 
			ExpressionType.RightExpression => VisitRightExpression(expression as RightExpression), 
			ExpressionType.RightTrimExpression => VisitRightTrimExpression(expression as RightTrimExpression), 
			ExpressionType.RoundExpression => VisitRoundExpression(expression as RoundExpression), 
			ExpressionType.SecondExpression => VisitSecondExpression(expression as SecondExpression), 
			ExpressionType.SignExpression => VisitSignExpression(expression as SignExpression), 
			ExpressionType.SinExpression => VisitSinExpression(expression as SinExpression), 
			ExpressionType.SingleExpression => VisitSingleExpression(expression as SingleExpression), 
			ExpressionType.SpaceExpression => VisitSpaceExpression(expression as SpaceExpression), 
			ExpressionType.SquareRootExpression => VisitSquareRootExpression(expression as SquareRootExpression), 
			ExpressionType.StringComparisonExpression => VisitStringComparisonExpression(expression as StringComparisonExpression), 
			ExpressionType.StringConcatenationExpression => VisitStringConcatenationExpression(expression as StringConcatenationExpression), 
			ExpressionType.StringConstantExpression => VisitStringConstantExpression(expression as StringConstantExpression), 
			ExpressionType.StringConversionExpression => VisitStringConversionExpression(expression as StringConversionExpression), 
			ExpressionType.StringExpression => VisitStringExpression(expression as StringExpression), 
			ExpressionType.SubstringExpression => VisitSubstringExpression(expression as SubstringExpression), 
			ExpressionType.SubtractExpression => VisitSubtractExpression(expression as SubtractExpression), 
			ExpressionType.SwitchExpression => VisitSwitchExpression(expression as SwitchExpression), 
			ExpressionType.TanExpression => VisitTanExpression(expression as TanExpression), 
			ExpressionType.TimeExpression => VisitTimeExpression(expression as TimeExpression), 
			ExpressionType.TimerExpression => VisitTimerExpression(expression as TimerExpression), 
			ExpressionType.TimeSerialExpression => VisitTimeSerialExpression(expression as TimeSerialExpression), 
			ExpressionType.TimeValueExpression => VisitTimeValueExpression(expression as TimeValueExpression), 
			ExpressionType.TrimExpression => VisitTrimExpression(expression as TrimExpression), 
			ExpressionType.UnaryExpression => VisitUnaryExpression(expression as UnaryExpression), 
			ExpressionType.UpperCaseExpression => VisitUpperCaseExpression(expression as UpperCaseExpression), 
			ExpressionType.VariantExpression => VisitVariantExpression(expression as VariantExpression), 
			ExpressionType.YearExpression => VisitYearExpression(expression as YearExpression), 
			_ => VisitUnknownExpression(expression), 
		};
	}

	internal virtual Expression VisitAbsoluteValueExpression(AbsoluteValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitAddExpression(AddExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitAndExpression(AndExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitArcTangentExpression(ArcTangentExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitBinaryExpression(BinaryExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitBooleanExpression(BooleanExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitByteExpression(ByteExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitCharCodeExpression(CharCodeExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitCharExpression(CharExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitChooseExpression(ChooseExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		for (int i = 0; i < expression.subExpressions.Length; i++)
		{
			expression.subExpressions[i] = Visit(expression.subExpressions[i]);
		}
		return expression;
	}

	internal virtual Expression VisitConditionalExpression(ConditionalExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.conditionExpression = Visit(expression.conditionExpression);
		expression.trueExpression = Visit(expression.trueExpression);
		expression.falseExpression = Visit(expression.falseExpression);
		return expression;
	}

	internal virtual Expression VisitConstantExpression(ConstantExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitConstantGIExpression(ConstantGIExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitConstantIdentifierExpression(ConstantIdentifierExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitCosExpression(CosExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitCurrencyExpression(CurrencyExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitCurrentDateExpression(CurrentDateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitDateAddExpression(DateAddExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.intervalExpression = Visit(expression.intervalExpression);
		expression.numberExpression = Visit(expression.numberExpression);
		expression.dateExpression = Visit(expression.dateExpression);
		return expression;
	}

	internal virtual Expression VisitDateConversionExpression(DateConversionExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.dateExpression = Visit(expression.dateExpression);
		expression.unitsExpression = Visit(expression.unitsExpression);
		return expression;
	}

	internal virtual Expression VisitDateDiffExpression(DateDiffExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.unitExpression = Visit(expression.unitExpression);
		expression.date1Expression = Visit(expression.date1Expression);
		expression.date2Expression = Visit(expression.date2Expression);
		expression.dayOfTheWeekExpression = Visit(expression.dayOfTheWeekExpression);
		expression.firstWeekExpression = Visit(expression.firstWeekExpression);
		return expression;
	}

	internal virtual Expression VisitDateExpression(DateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitDatePartExpression(DatePartExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.dateExpression = Visit(expression.dateExpression);
		expression.formatExpression = Visit(expression.formatExpression);
		expression.dayExpression = Visit(expression.dayExpression);
		expression.weekExpression = Visit(expression.weekExpression);
		return expression;
	}

	internal virtual Expression VisitDateSerialExpression(DateSerialExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.yearExpression = Visit(expression.yearExpression);
		expression.monthExpression = Visit(expression.monthExpression);
		expression.dayExpression = Visit(expression.dayExpression);
		return expression;
	}

	internal virtual Expression VisitDateSubtractExpression(DateSubtractExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.dateExpression = Visit(expression.dateExpression);
		expression.durationExpression = Visit(expression.durationExpression);
		expression.calendarExpression = Visit(expression.calendarExpression);
		return expression;
	}

	internal virtual Expression VisitDateValueExpression(DateValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitDayExpression(DayExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitDayOfWeekExpression(DayOfWeekExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.dateExpression = Visit(expression.dateExpression);
		expression.startExpression = Visit(expression.startExpression);
		return expression;
	}

	internal virtual Expression VisitDecimalExpression(DecimalExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitDivideExpression(DivideExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitDoubleExpression(DoubleExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitDurationConversionExpression(DurationConversionExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.durationExpression = Visit(expression.durationExpression);
		expression.unitsExpression = Visit(expression.unitsExpression);
		return expression;
	}

	internal virtual Expression VisitEqualExpression(EqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitExpExpression(ExpExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitExpression(Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitFieldExpression(FieldExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitFindStringExpression(FindStringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.startExpression = Visit(expression.startExpression);
		expression.textExpression = Visit(expression.textExpression);
		expression.targetExpression = Visit(expression.targetExpression);
		expression.compareExpression = Visit(expression.compareExpression);
		return expression;
	}

	internal virtual Expression VisitFixExpression(FixExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitFormatExpression(FormatExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.valueExpression = Visit(expression.valueExpression);
		expression.formatExpression = Visit(expression.formatExpression);
		expression.dayExpression = Visit(expression.dayExpression);
		expression.weekExpression = Visit(expression.weekExpression);
		return expression;
	}

	internal virtual Expression VisitGreaterEqualExpression(GreaterEqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitGreaterExpression(GreaterExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitHexExpression(HexExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitHourExpression(HourExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitInt16Expression(Int16Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitInt32Expression(Int32Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitIntegerDivideExpression(IntegerDivideExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitIntExpression(IntExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitIsDateExpression(IsDateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitIsNullExpression(IsNullExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitIsNumericExpression(IsNumericExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitLeftExpression(LeftExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitLeftTrimExpression(LeftTrimExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitLengthExpression(LengthExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitLessEqualExpression(LessEqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitLessExpression(LessExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitLogExpression(LogExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitLowerCaseExpression(LowerCaseExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitMinuteExpression(MinuteExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitModExpression(ModExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitMonthExpression(MonthExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitMultiplyExpression(MultiplyExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitNegateExpression(NegateExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitNotEqualExpression(NotEqualExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitNotExpression(NotExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitNowExpression(NowExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitNumberExpression(NumberExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitNumberToStringExpression(NumberToStringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitOctExpression(OctExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitOrExpression(OrExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitParenthesisExpression(ParenthesisExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitPowerExpression(PowerExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitProjectDateValueExpression(ProjectDateValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitProjDateAddExpression(ProjDateAddExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.dateExpression = Visit(expression.dateExpression);
		expression.durationExpression = Visit(expression.durationExpression);
		expression.calendarExpression = Visit(expression.calendarExpression);
		return expression;
	}

	internal virtual Expression VisitProjDateDiffExpression(ProjDateDiffExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.date1Expression = Visit(expression.date1Expression);
		expression.date2Expression = Visit(expression.date2Expression);
		expression.calendarExpression = Visit(expression.calendarExpression);
		return expression;
	}

	internal virtual Expression VisitProjectDurationValueExpression(ProjectDurationValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitRandomExpression(RandomExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.seedExpression = Visit(expression.seedExpression);
		return expression;
	}

	internal virtual Expression VisitRepeatCharExpression(RepeatCharExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitRightExpression(RightExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitRightTrimExpression(RightTrimExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitRoundExpression(RoundExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.placesExpression = Visit(expression.placesExpression);
		expression.valueExpression = Visit(expression.valueExpression);
		return expression;
	}

	internal virtual Expression VisitSecondExpression(SecondExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitSignExpression(SignExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitSinExpression(SinExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitSingleExpression(SingleExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitSpaceExpression(SpaceExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitSquareRootExpression(SquareRootExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitStringComparisonExpression(StringComparisonExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.text1Expression = Visit(expression.text1Expression);
		expression.text2Expression = Visit(expression.text2Expression);
		expression.compareExpression = Visit(expression.compareExpression);
		return expression;
	}

	internal virtual Expression VisitStringConcatenationExpression(StringConcatenationExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitStringConstantExpression(StringConstantExpression expression)
	{
		return expression;
	}

	internal virtual Expression VisitStringConversionExpression(StringConversionExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.textExpression = Visit(expression.textExpression);
		expression.conversionExpression = Visit(expression.conversionExpression);
		expression.lcidExpression = Visit(expression.lcidExpression);
		return expression;
	}

	internal virtual Expression VisitStringExpression(StringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitSubstringExpression(SubstringExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.textExpression = Visit(expression.textExpression);
		expression.startExpression = Visit(expression.startExpression);
		expression.lengthExpression = Visit(expression.lengthExpression);
		return expression;
	}

	internal virtual Expression VisitSubtractExpression(SubtractExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression1 = Visit(expression.Expression1);
		expression.Expression2 = Visit(expression.Expression2);
		return expression;
	}

	internal virtual Expression VisitSwitchExpression(SwitchExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		for (int i = 0; i < expression.subExpressions.Length; i++)
		{
			expression.subExpressions[i] = Visit(expression.subExpressions[i]);
		}
		return expression;
	}

	internal virtual Expression VisitTanExpression(TanExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitTimeExpression(TimeExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitTimerExpression(TimerExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}

	internal virtual Expression VisitTimeSerialExpression(TimeSerialExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.hourExpression = Visit(expression.hourExpression);
		expression.minuteExpression = Visit(expression.minuteExpression);
		expression.secondExpression = Visit(expression.secondExpression);
		return expression;
	}

	internal virtual Expression VisitTimeValueExpression(TimeValueExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitTrimExpression(TrimExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitUnaryExpression(UnaryExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitUpperCaseExpression(UpperCaseExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitVariantExpression(VariantExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitYearExpression(YearExpression expression)
	{
		if (expression == null)
		{
			return null;
		}
		expression.Expression = Visit(expression.Expression);
		return expression;
	}

	internal virtual Expression VisitUnknownExpression(Expression expression)
	{
		if (expression == null)
		{
			return null;
		}
		return expression;
	}
}
