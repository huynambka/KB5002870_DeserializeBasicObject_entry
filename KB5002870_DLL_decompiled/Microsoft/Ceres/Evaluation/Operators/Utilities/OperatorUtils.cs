using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class OperatorUtils
{
	private static readonly Dictionary<Type, OperatorAttribute> cachedAttributes = new Dictionary<Type, OperatorAttribute>();

	public static OperatorAttribute GetOperatorAttribute(Type operatorType)
	{
		lock (cachedAttributes)
		{
			if (cachedAttributes.TryGetValue(operatorType, out var value))
			{
				return value;
			}
			value = ((!(operatorType.GetCustomAttributes(typeof(OperatorAttribute), inherit: false) is OperatorAttribute[] array) || array.Length <= 0) ? new OperatorAttribute(string.Empty) : array[0]);
			cachedAttributes[operatorType] = value;
			return value;
		}
	}
}
