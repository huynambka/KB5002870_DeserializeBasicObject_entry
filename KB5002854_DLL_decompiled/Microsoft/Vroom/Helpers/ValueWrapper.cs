using System;

namespace Microsoft.Vroom.Helpers;

internal class ValueWrapper : IComparable<ValueWrapper>
{
	internal DateTimeOffset DtoValue { get; private set; }

	internal double DoubleValue { get; private set; }

	internal bool BoolValue { get; private set; }

	internal string StringValue { get; private set; }

	internal Type Type { get; private set; }

	internal ValueWrapper(string input)
	{
		double result2;
		bool result3;
		if (DateTimeOffset.TryParse(input, out var result))
		{
			DtoValue = result;
			Type = typeof(DateTimeOffset);
		}
		else if (double.TryParse(input, out result2))
		{
			DoubleValue = result2;
			Type = typeof(double);
		}
		else if (bool.TryParse(input, out result3))
		{
			BoolValue = result3;
			Type = typeof(bool);
		}
		else
		{
			StringValue = input;
			Type = typeof(string);
		}
	}

	internal ValueWrapper(bool input)
	{
		BoolValue = input;
		Type = typeof(bool);
	}

	public int CompareTo(ValueWrapper other)
	{
		if (Type != other.Type)
		{
			return -1;
		}
		if (Type == typeof(DateTimeOffset))
		{
			return DtoValue.CompareTo(other.DtoValue);
		}
		if (Type == typeof(double))
		{
			return DoubleValue.CompareTo(other.DoubleValue);
		}
		if (Type == typeof(bool))
		{
			return BoolValue.CompareTo(other);
		}
		return 0;
	}

	internal double GetDoubleRepresentation()
	{
		if (Type == typeof(DateTimeOffset))
		{
			return DtoValue.Ticks;
		}
		if (Type == typeof(double))
		{
			return DoubleValue;
		}
		if (Type == typeof(bool))
		{
			return BoolValue ? 1 : 0;
		}
		return 0.0;
	}
}
