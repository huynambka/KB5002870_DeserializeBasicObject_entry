using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class Value : Argument
{
	private const string ValueNotSet = "Value is not set";

	private const string InvalidArgumentTypeFormat = "Invalid argument type '{0}' for value '{1}'";

	private static readonly Value emptyValue = new Value(new object(), new List<string>(0));

	private readonly object value;

	private readonly List<string> rawValues;

	public static Value Empty => emptyValue;

	public object ParsedValue => value;

	internal List<string> RawValues => rawValues;

	public Value(string value)
		: base(typeof(string))
	{
		this.value = value;
		rawValues = new List<string>(1);
		rawValues.Add(value);
	}

	public Value(List<string> rawValues)
		: base(typeof(List<string>))
	{
		value = rawValues;
		this.rawValues = rawValues;
	}

	private Value(object value, List<string> rawValues)
		: base(value.GetType())
	{
		this.value = value;
		this.rawValues = rawValues;
	}

	private Value(object value)
		: base(value.GetType())
	{
		this.value = value;
		rawValues = new List<string>(0);
	}

	public static Value CreateValue(List<List<KeyValuePair<string, string>>> rawValues)
	{
		if (rawValues.Count == 0)
		{
			throw new CompliancePolicyValidationException("Value is not set");
		}
		return new Value(rawValues);
	}

	public static Value CreateValue(object value)
	{
		if (value == null)
		{
			throw new CompliancePolicyValidationException("Value is not set");
		}
		return new Value(value);
	}

	public override object GetValue(PolicyEvaluationContext context)
	{
		return value;
	}

	internal static Value CreateValue(Type type, List<string> rawValues)
	{
		if (rawValues.Count == 0)
		{
			throw new CompliancePolicyValidationException("Value is not set");
		}
		if (rawValues.Count > 1 || PolicyUtils.IsTypeCollection(type))
		{
			IList list = (IList)ConstructCollection(type, rawValues.Count);
			foreach (string rawValue in rawValues)
			{
				object obj = ParseSingleValue(type, rawValue);
				list.Add(obj);
			}
			return new Value(list, rawValues);
		}
		object obj2 = ParseSingleValue(type, rawValues[0]);
		return new Value(obj2, rawValues);
	}

	internal static object ParseSingleValue(Type type, string unparsedValue)
	{
		object obj = null;
		try
		{
			if (type == typeof(int))
			{
				return Convert.ToInt32(unparsedValue);
			}
			if (type == typeof(ulong))
			{
				return Convert.ToUInt64(unparsedValue);
			}
			if (type == typeof(string) || Argument.IsTypeCollectionOfType(type, typeof(string)))
			{
				return unparsedValue;
			}
			if (type == typeof(IPAddress))
			{
				return IPAddress.Parse(unparsedValue);
			}
			if (type == typeof(DateTime))
			{
				if (PolicyUtils.TryParseNullableDateTimeUtc(unparsedValue, out var outputDate) && outputDate.HasValue)
				{
					return outputDate.Value;
				}
				throw new CompliancePolicyValidationException($"Property value '{unparsedValue}' is invalid for type DateTime.");
			}
			if (type == typeof(Guid) || Argument.IsTypeCollectionOfType(type, typeof(Guid)))
			{
				return Guid.Parse(unparsedValue);
			}
			if (type == typeof(AccessScope))
			{
				return Enum.Parse(typeof(AccessScope), unparsedValue);
			}
			if (type == typeof(bool))
			{
				return bool.Parse(unparsedValue);
			}
			if (type == typeof(long))
			{
				return long.Parse(unparsedValue);
			}
			throw new CompliancePolicyValidationException($"Invalid Property Type '{type.Name}'.");
		}
		catch (FormatException)
		{
			throw new CompliancePolicyValidationException("Invalid argument type '{0}' for value '{1}'", type.ToString(), unparsedValue);
		}
		catch (OverflowException)
		{
			throw new CompliancePolicyValidationException("Invalid argument type '{0}' for value '{1}'", type.ToString(), unparsedValue);
		}
		catch (ArgumentException)
		{
			throw new CompliancePolicyValidationException("Invalid argument type '{0}' for value '{1}'", type.ToString(), unparsedValue);
		}
	}

	internal static object ConstructCollection(Type type, int initialCapacity)
	{
		if (type == typeof(int))
		{
			return new List<int>(initialCapacity);
		}
		if (type == typeof(ulong))
		{
			return new List<ulong>(initialCapacity);
		}
		if (type == typeof(string) || Argument.IsTypeCollectionOfType(type, typeof(string)))
		{
			return new List<string>(initialCapacity);
		}
		if (type == typeof(IPAddress))
		{
			return new List<IPAddress>(initialCapacity);
		}
		if (type == typeof(DateTime))
		{
			return new List<DateTime>(initialCapacity);
		}
		if (type == typeof(Guid) || Argument.IsTypeCollectionOfType(type, typeof(Guid)))
		{
			return new List<Guid>(initialCapacity);
		}
		if (type == typeof(AccessScope))
		{
			return new List<AccessScope>(initialCapacity);
		}
		if (type == typeof(bool))
		{
			return new List<bool>(initialCapacity);
		}
		if (type == typeof(long))
		{
			return new List<long>(initialCapacity);
		}
		throw new CompliancePolicyValidationException("Invalid Property Type.");
	}
}
