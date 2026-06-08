using System;
using System.Globalization;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;

public static class OperatorPropertyParseUtils
{
	public static bool TryParseProperty<TResult>(string propertyValue, out TResult result)
	{
		Type typeFromHandle = typeof(TResult);
		if (OperatorPropertyUtils.IsNullableType(typeFromHandle) && string.IsNullOrEmpty(propertyValue))
		{
			result = default(TResult);
			return true;
		}
		Type type = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
		try
		{
			if (type == typeof(Guid))
			{
				result = (TResult)Convert.ChangeType(new Guid(propertyValue), type, CultureInfo.InvariantCulture);
				return true;
			}
			if (OperatorPropertyUtils.IsEnumType(type))
			{
				result = (TResult)Enum.Parse(type, propertyValue);
				return true;
			}
			result = (TResult)Convert.ChangeType(propertyValue, type, CultureInfo.InvariantCulture);
			return true;
		}
		catch (Exception)
		{
			result = default(TResult);
			return false;
		}
	}

	public static bool IsPropertyValue(string propertyValue)
	{
		if (!string.IsNullOrEmpty(propertyValue) && propertyValue.StartsWith("${"))
		{
			return propertyValue.EndsWith("}");
		}
		return false;
	}
}
