using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public static class CustomUriFunctions
{
	private static readonly Dictionary<string, FunctionSignatureWithReturnType[]> CustomFunctions = new Dictionary<string, FunctionSignatureWithReturnType[]>(StringComparer.Ordinal);

	private static readonly object Locker = new object();

	public static void AddCustomUriFunction(string functionName, FunctionSignatureWithReturnType functionSignature)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(functionName, "customFunctionName");
		ExceptionUtils.CheckArgumentNotNull(functionSignature, "newCustomFunctionSignature");
		ValidateFunctionWithReturnType(functionSignature);
		lock (Locker)
		{
			if (BuiltInUriFunctions.TryGetBuiltInFunction(functionName, out var signatures) && signatures.Any((FunctionSignatureWithReturnType builtInFunction) => AreFunctionsSignatureEqual(functionSignature, builtInFunction)))
			{
				throw new ODataException(Strings.CustomUriFunctions_AddCustomUriFunction_BuiltInExistsFullSignature(functionName));
			}
			AddCustomFunction(functionName, functionSignature);
		}
	}

	public static bool RemoveCustomUriFunction(string functionName, FunctionSignatureWithReturnType functionSignature)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(functionName, "customFunctionName");
		ExceptionUtils.CheckArgumentNotNull(functionSignature, "customFunctionSignature");
		ValidateFunctionWithReturnType(functionSignature);
		lock (Locker)
		{
			if (!CustomFunctions.TryGetValue(functionName, out var value))
			{
				return false;
			}
			FunctionSignatureWithReturnType[] array = value.SkipWhile((FunctionSignatureWithReturnType funcOverload) => AreFunctionsSignatureEqual(funcOverload, functionSignature)).ToArray();
			if (array.Length == value.Length)
			{
				return false;
			}
			if (array.Length == 0)
			{
				return CustomFunctions.Remove(functionName);
			}
			CustomFunctions[functionName] = array;
			return true;
		}
	}

	public static bool RemoveCustomUriFunction(string functionName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(functionName, "customFunctionName");
		lock (Locker)
		{
			return CustomFunctions.Remove(functionName);
		}
	}

	internal static bool TryGetCustomFunction(string name, out FunctionSignatureWithReturnType[] signatures)
	{
		lock (Locker)
		{
			return CustomFunctions.TryGetValue(name, out signatures);
		}
	}

	private static void AddCustomFunction(string customFunctionName, FunctionSignatureWithReturnType newCustomFunctionSignature)
	{
		if (!CustomFunctions.TryGetValue(customFunctionName, out var value))
		{
			CustomFunctions.Add(customFunctionName, new FunctionSignatureWithReturnType[1] { newCustomFunctionSignature });
			return;
		}
		if (value.Any((FunctionSignatureWithReturnType existingFunction) => AreFunctionsSignatureEqual(existingFunction, newCustomFunctionSignature)))
		{
			throw new ODataException(Strings.CustomUriFunctions_AddCustomUriFunction_CustomFunctionOverloadExists(customFunctionName));
		}
		CustomFunctions[customFunctionName] = value.Concat(new FunctionSignatureWithReturnType[1] { newCustomFunctionSignature }).ToArray();
	}

	private static bool AreFunctionsSignatureEqual(FunctionSignatureWithReturnType functionOne, FunctionSignatureWithReturnType functionTwo)
	{
		if (!EdmElementComparer.IsEquivalentTo(functionOne.ReturnType, functionTwo.ReturnType))
		{
			return false;
		}
		if (functionOne.ArgumentTypes.Length != functionTwo.ArgumentTypes.Length)
		{
			return false;
		}
		for (int i = 0; i < functionOne.ArgumentTypes.Length; i++)
		{
			if (!EdmElementComparer.IsEquivalentTo(functionOne.ArgumentTypes[i], functionTwo.ArgumentTypes[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static void ValidateFunctionWithReturnType(FunctionSignatureWithReturnType functionSignature)
	{
		if (functionSignature != null)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(functionSignature.ReturnType, "functionSignatureWithReturnType must contain a return type");
		}
	}
}
