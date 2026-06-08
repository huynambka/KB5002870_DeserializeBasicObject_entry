using System;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class SystemFunctions
{
	[FunctionInfo("Returns the value of a specified environment variable.")]
	[Groups("Environment")]
	public static string GetEnv(string variableName)
	{
		if (variableName == null)
		{
			return null;
		}
		return Environment.GetEnvironmentVariable(variableName);
	}

	[FunctionInfo("Test a given object is null and if so returns a default object.")]
	[Groups("Conditional")]
	public static object Nvl(object sourceValue, object defaultValue)
	{
		if (sourceValue == null)
		{
			return defaultValue;
		}
		return sourceValue;
	}

	[FunctionInfo("Returns the first vi for which bi is true or d if no condition is true.")]
	[Groups("Conditional")]
	public static object Decode(params object[] argList)
	{
		if (argList.Length < 3 || argList.Length % 2 != 1)
		{
			return null;
		}
		for (int i = 0; i < argList.Length; i++)
		{
			if (i % 2 == 1 && bool.TryParse(argList[i].ToString(), out var result) && result)
			{
				return argList[i - 1];
			}
		}
		return argList[argList.Length - 1];
	}
}
