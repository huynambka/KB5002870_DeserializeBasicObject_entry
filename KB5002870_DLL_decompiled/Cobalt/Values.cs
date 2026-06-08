using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Cobalt;

public class Values<T, TValueFormatter> where TValueFormatter : IValueFormatter, ICloneable, new()
{
	private static class Numeric
	{
		private static readonly Func<T, T, T> _add;

		private static readonly Func<T, T, T> _divide;

		private static readonly Func<T, T, T> _min;

		private static readonly Func<T, T, T> _max;

		private static readonly Func<T, int, T> _average;

		static Numeric()
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(T), "a");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(T), "b");
			BinaryExpression body = Expression.Add(parameterExpression, parameterExpression2);
			_add = Expression.Lambda<Func<T, T, T>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
			BinaryExpression body2 = Expression.Divide(parameterExpression, parameterExpression2);
			_divide = Expression.Lambda<Func<T, T, T>>(body2, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
			ConditionalExpression body3 = Expression.Condition(Expression.GreaterThan(parameterExpression, parameterExpression2), parameterExpression2, parameterExpression);
			_min = Expression.Lambda<Func<T, T, T>>(body3, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
			ConditionalExpression body4 = Expression.Condition(Expression.GreaterThan(parameterExpression, parameterExpression2), parameterExpression, parameterExpression2);
			_max = Expression.Lambda<Func<T, T, T>>(body4, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
			ParameterExpression parameterExpression3 = Expression.Parameter(typeof(int), "count");
			ConditionalExpression body5 = Expression.Condition(Expression.GreaterThan(parameterExpression3, Expression.Constant(0, typeof(int))), Expression.Divide(parameterExpression, Expression.Convert(parameterExpression3, typeof(T))), Expression.Constant(default(T)), typeof(T));
			_average = Expression.Lambda<Func<T, int, T>>(body5, new ParameterExpression[2] { parameterExpression, parameterExpression3 }).Compile();
		}

		public static T Add(T a, T b)
		{
			return _add(a, b);
		}

		public static T Divide(T a, T b)
		{
			return _divide(a, b);
		}

		public static T Min(T a, T b)
		{
			return _min(a, b);
		}

		public static T Max(T a, T b)
		{
			return _max(a, b);
		}

		public static T Average(T sum, int count)
		{
			return _average(sum, count);
		}
	}

	public T Min { get; private set; }

	public T Max { get; private set; }

	public int Count { get; private set; }

	public T Sum { get; set; }

	public T Average => Numeric.Average(Sum, Count);

	public IList<T> ValuesIfSmall { get; private set; }

	public Values()
	{
		ValuesIfSmall = new List<T>();
	}

	public static Values<T, TValueFormatter> Create<TSource>(IEnumerable<TSource> source, Func<TSource, T> selector)
	{
		Values<T, TValueFormatter> values = new Values<T, TValueFormatter>();
		foreach (TSource item in source)
		{
			values.Add(selector(item));
		}
		return values;
	}

	public void Add(T value)
	{
		Min = Numeric.Min(Min, value);
		Max = Numeric.Max(Max, value);
		checked
		{
			Count++;
			Sum = Numeric.Add(Sum, value);
			if (Count > 10)
			{
				ValuesIfSmall = null;
			}
			if (ValuesIfSmall != null)
			{
				ValuesIfSmall.Add(value);
			}
		}
	}

	public void AddRange(IEnumerable<T> values)
	{
		foreach (T value in values)
		{
			Add(value);
		}
	}

	public override string ToString()
	{
		TValueFormatter formatter = new TValueFormatter();
		if (Count == 0)
		{
			return "0 values";
		}
		if (ValuesIfSmall != null)
		{
			return string.Join(", ", ValuesIfSmall.Select(delegate(T v)
			{
				ref TValueFormatter reference3 = ref formatter;
				object value3 = v;
				return reference3.FormatValue(value3);
			}));
		}
		object arg = Count;
		ref TValueFormatter reference = ref formatter;
		object value = Average;
		string arg2 = reference.FormatValue(value);
		ref TValueFormatter reference2 = ref formatter;
		object value2 = Sum;
		return $"{arg} values, average {arg2}, total {reference2.FormatValue(value2)}";
	}

	public object Clone()
	{
		Values<T, TValueFormatter> values = new Values<T, TValueFormatter>();
		values.Min = Min;
		values.Max = Max;
		values.Count = Count;
		values.Sum = Sum;
		values.ValuesIfSmall = ((ValuesIfSmall != null) ? ValuesIfSmall.ToList() : null);
		return values;
	}
}
