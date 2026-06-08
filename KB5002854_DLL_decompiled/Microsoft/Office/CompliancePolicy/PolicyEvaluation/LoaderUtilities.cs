using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal static class LoaderUtilities
{
	public static string GetStringProperty(IDictionary<string, string> properties, string name, string container)
	{
		if (properties == null || !properties.TryGetValue(name, out var value))
		{
			throw new CompliancePolicyValidationException($"Property value {name} missing for {container}");
		}
		if (string.IsNullOrEmpty(value))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return value;
	}

	public static int GetIntegerProperty(IDictionary<string, string> properties, string name, string container, int? minValue = null, int? maxValue = null)
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!int.TryParse(stringProperty, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		if (minValue.HasValue && result < minValue)
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be smaller than {minValue}");
		}
		if (maxValue.HasValue && result > maxValue)
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be greater than {maxValue}");
		}
		return result;
	}

	public static long GetLongProperty(IDictionary<string, string> properties, string name, string container)
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!long.TryParse(stringProperty, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static long? GetOptionalLongProperty(IDictionary<string, string> properties, string name, string container)
	{
		if (properties == null || !properties.TryGetValue(name, out var value))
		{
			return null;
		}
		if (!long.TryParse(value, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static byte GetByteProperty(IDictionary<string, string> properties, string name, string container)
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!byte.TryParse(stringProperty, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static decimal GetDecimalProperty(IDictionary<string, string> properties, string name, string container)
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!decimal.TryParse(stringProperty, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static double GetDoubleProperty(IDictionary<string, string> properties, string name, string container)
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!double.TryParse(stringProperty, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static bool GetBooleanProperty(IDictionary<string, string> properties, string name, string container)
	{
		if (properties == null || !properties.TryGetValue(name, out var value))
		{
			return false;
		}
		if (!bool.TryParse(value, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static bool? GetOptionalBooleanProperty(IDictionary<string, string> properties, string name, string container)
	{
		if (properties == null || !properties.TryGetValue(name, out var value))
		{
			return null;
		}
		if (!bool.TryParse(value, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static string GetOptionalStringProperty(IDictionary<string, string> properties, string name, string container)
	{
		if (properties == null || !properties.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}

	public static int? GetOptionalIntegerProperty(IDictionary<string, string> properties, string name, string container)
	{
		if (properties == null || !properties.TryGetValue(name, out var value))
		{
			return null;
		}
		if (!int.TryParse(value, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		return result;
	}

	public static T? GetOptionalEnumProperty<T>(IDictionary<string, string> properties, string name, string container, bool allowInteger = true) where T : struct
	{
		if (properties == null || !properties.TryGetValue(name, out var _))
		{
			return null;
		}
		return GetEnumProperty<T>(properties, name, container, allowInteger);
	}

	public static T GetEnumProperty<T>(IDictionary<string, string> properties, string name, string container, bool allowInteger = true) where T : struct
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!allowInteger && int.TryParse(stringProperty, out var _))
		{
			throw new CompliancePolicyValidationException($"Integer value {stringProperty} for {name} is not valid");
		}
		if (!Enum.TryParse<T>(stringProperty, ignoreCase: true, out var result2))
		{
			throw new CompliancePolicyValidationException($"Property value {stringProperty} for {name} cannot be parsed");
		}
		return result2;
	}

	public static T GetEnumProperty<T>(IDictionary<string, string> properties, string name, string container, T defaultValue, bool allowInteger = true) where T : struct
	{
		if (properties == null || !properties.TryGetValue(name, out var _))
		{
			return defaultValue;
		}
		return GetEnumProperty<T>(properties, name, container, allowInteger);
	}

	public static TimeSpan GetTimeSpanProperty(IDictionary<string, string> properties, string name, string container, TimeSpan? min = null, TimeSpan? max = null)
	{
		string stringProperty = GetStringProperty(properties, name, container);
		if (!TimeSpan.TryParse(stringProperty, out var result))
		{
			throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be parsed");
		}
		if (min.HasValue)
		{
			TimeSpan value = result;
			TimeSpan? timeSpan = min;
			if (value < timeSpan)
			{
				throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be smaller than {min}");
			}
		}
		if (max.HasValue)
		{
			TimeSpan value2 = result;
			TimeSpan? timeSpan2 = max;
			if (value2 > timeSpan2)
			{
				throw new CompliancePolicyValidationException($"Property value {name} for {container} cannot be greater than {max}");
			}
		}
		return result;
	}
}
