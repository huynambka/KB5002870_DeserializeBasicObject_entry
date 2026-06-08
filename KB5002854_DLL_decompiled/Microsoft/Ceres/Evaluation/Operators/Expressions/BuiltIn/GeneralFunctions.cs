using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class GeneralFunctions
{
	[FunctionInfo("Checks whether the supplied object is null.")]
	[Groups("Boolean")]
	public static bool IsNull(object value)
	{
		return value == null;
	}

	[FunctionInfo("Verifies whether a given string represents a date according to a given format.")]
	[Groups("Boolean")]
	[Groups("Date")]
	public static bool? IsDate(string input, string format)
	{
		if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(format))
		{
			return null;
		}
		try
		{
			DateTime.ParseExact(input, format, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			return false;
		}
		return true;
	}

	[FunctionInfo("Checks whether the specified string is a number.")]
	[Groups("Boolean")]
	public static bool? IsNumber(string input)
	{
		if (input == null)
		{
			return null;
		}
		double result;
		return double.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
	}

	[FunctionInfo("Checks whether a list contains an element similar to the given item.")]
	[Groups("Boolean")]
	[Groups("Collections")]
	public static bool? In<TElement>(TElement item, IList<TElement> list) where TElement : class
	{
		if (item == null || list == null)
		{
			return null;
		}
		return list.Contains(item);
	}

	[FunctionInfo("Defines conditional execution.")]
	[Groups("Conditional")]
	[LazyEvaluateArguments]
	[ReturnTypeHelper(ReturnHelper = "IfThenElseTypeHelper")]
	public static object IfThenElse(bool? condition, object thenBranch, object elseBranch)
	{
		throw new NotImplementedException("This version should never be called.");
	}

	[FunctionInfo("Defines conditional execution.")]
	[Groups("Conditional")]
	public static object IfThenElse(IFieldTuple record, Func<IFieldTuple, object> condition, Func<IFieldTuple, object> thenBranch, Func<IFieldTuple, object> elseBranch)
	{
		bool? flag = (bool?)condition(record);
		if (flag.HasValue && flag.Value)
		{
			return thenBranch(record);
		}
		return elseBranch(record);
	}

	public static Type IfThenElseTypeHelper(Expression[] args)
	{
		if (args[1].Type == args[2].Type)
		{
			return args[1].Type;
		}
		if (args[1].Type == typeof(object) && ExpressionParser.IsNullLiteral(args[1]))
		{
			return args[2].Type;
		}
		if (args[2].Type == typeof(object) && ExpressionParser.IsNullLiteral(args[2]))
		{
			return args[1].Type;
		}
		throw new ParseException($"Cannot compute return type for IfThenElse: Then-branch has type {FunctionBinder.GetTypeName(args[1].Type)} and Else-branch has type {FunctionBinder.GetTypeName(args[2].Type)}. They must be equal.");
	}

	[FunctionInfo("If the first argument is null, returns the value in the second argument.")]
	[Groups("Conditional")]
	public static T NullValue<T>(T value, T replacement)
	{
		if (value == null)
		{
			return replacement;
		}
		return value;
	}
}
