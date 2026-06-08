using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class BuiltInUriFunctions
{
	private static readonly Dictionary<string, FunctionSignatureWithReturnType[]> builtInFunctions = InitializeBuiltInFunctions();

	internal static bool TryGetBuiltInFunction(string name, out FunctionSignatureWithReturnType[] signatures)
	{
		return builtInFunctions.TryGetValue(name, out signatures);
	}

	internal static void CreateSpatialFunctions(IDictionary<string, FunctionSignatureWithReturnType[]> functions)
	{
		FunctionSignatureWithReturnType[] value = new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDouble(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)17, true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)17, true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDouble(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)25, true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)25, true))
		};
		functions.Add("geo.distance", value);
		value = new FunctionSignatureWithReturnType[4]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)25, true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)27, true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)27, true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)25, true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)17, true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)19, true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)19, true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)17, true))
		};
		functions.Add("geo.intersects", value);
		value = new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDouble(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)26, true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDouble(true), (IEdmTypeReference)EdmCoreModel.Instance.GetSpatial((EdmPrimitiveTypeKind)18, true))
		};
		functions.Add("geo.length", value);
	}

	private static Dictionary<string, FunctionSignatureWithReturnType[]> InitializeBuiltInFunctions()
	{
		Dictionary<string, FunctionSignatureWithReturnType[]> dictionary = new Dictionary<string, FunctionSignatureWithReturnType[]>(StringComparer.Ordinal);
		CreateStringFunctions(dictionary);
		CreateSpatialFunctions(dictionary);
		CreateDateTimeFunctions(dictionary);
		CreateMathFunctions(dictionary);
		return dictionary;
	}

	private static void CreateStringFunctions(IDictionary<string, FunctionSignatureWithReturnType[]> functions)
	{
		FunctionSignatureWithReturnType functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(false), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("endswith", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("indexof", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("replace", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(false), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("startswith", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("tolower", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("toupper", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("trim", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		FunctionSignatureWithReturnType[] value = new FunctionSignatureWithReturnType[6]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(true)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(true), (IEdmTypeReference)EdmCoreModel.Instance.GetInt32(true))
		};
		functions.Add("substring", value);
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetBoolean(false), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("contains", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("concat", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
		functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetString(true));
		functions.Add("length", new FunctionSignatureWithReturnType[1] { functionSignatureWithReturnType });
	}

	private static void CreateDateTimeFunctions(IDictionary<string, FunctionSignatureWithReturnType[]> functions)
	{
		FunctionSignatureWithReturnType[] array = CreateDateTimeFunctionSignatureArray();
		FunctionSignatureWithReturnType[] value = CreateDateTimeOffsetReturnDate();
		FunctionSignatureWithReturnType[] first = CreateDateTimeOffsetReturnDecimal();
		FunctionSignatureWithReturnType[] value2 = CreateDateTimeOffsetReturnTimeOfDay();
		FunctionSignatureWithReturnType[] first2 = array.Concat(CreateDurationFunctionSignatures()).ToArray();
		FunctionSignatureWithReturnType[] value3 = CreateVoidReturnDateTimeOffset();
		FunctionSignatureWithReturnType[] value4 = CreateDurationReturnDecimal();
		FunctionSignatureWithReturnType[] second = CreateDateReturnInt();
		FunctionSignatureWithReturnType[] second2 = CreateTimeOfDayReturnInt();
		FunctionSignatureWithReturnType[] second3 = CreateTimeOfDayReturnDecimal();
		FunctionSignatureWithReturnType[] value5 = array.Concat(second).ToArray();
		FunctionSignatureWithReturnType[] value6 = first2.Concat(second2).ToArray();
		FunctionSignatureWithReturnType[] value7 = first.Concat(second3).ToArray();
		functions.Add("year", value5);
		functions.Add("month", value5);
		functions.Add("day", value5);
		functions.Add("hour", value6);
		functions.Add("minute", value6);
		functions.Add("second", value6);
		functions.Add("fractionalseconds", value7);
		functions.Add("totaloffsetminutes", array);
		functions.Add("now", value3);
		functions.Add("maxdatetime", value3);
		functions.Add("mindatetime", value3);
		functions.Add("totalseconds", value4);
		functions.Add("date", value);
		functions.Add("time", value2);
	}

	private static FunctionSignatureWithReturnType[] CreateDateTimeFunctionSignatureArray()
	{
		FunctionSignatureWithReturnType functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false));
		FunctionSignatureWithReturnType functionSignatureWithReturnType2 = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, true));
		return new FunctionSignatureWithReturnType[2] { functionSignatureWithReturnType, functionSignatureWithReturnType2 };
	}

	private static IEnumerable<FunctionSignatureWithReturnType> CreateDurationFunctionSignatures()
	{
		yield return new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, false));
		yield return new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, true));
	}

	private static FunctionSignatureWithReturnType[] CreateVoidReturnDateTimeOffset()
	{
		return new FunctionSignatureWithReturnType[1]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateDateTimeOffsetReturnDate()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDate(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDate(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, true))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateDateTimeOffsetReturnDecimal()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, true))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateDateTimeOffsetReturnTimeOfDay()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)4, true))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateDurationReturnDecimal()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)15, true))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateDateReturnInt()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetDate(false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetDate(true))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateTimeOfDayReturnInt()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt32(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, true))
		};
	}

	private static FunctionSignatureWithReturnType[] CreateTimeOfDayReturnDecimal()
	{
		return new FunctionSignatureWithReturnType[2]
		{
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, false)),
			new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetTemporal((EdmPrimitiveTypeKind)33, true))
		};
	}

	private static void CreateMathFunctions(IDictionary<string, FunctionSignatureWithReturnType[]> functions)
	{
		functions.Add("round", CreateMathFunctionSignatureArray());
		functions.Add("floor", CreateMathFunctionSignatureArray());
		functions.Add("ceiling", CreateMathFunctionSignatureArray());
	}

	private static FunctionSignatureWithReturnType[] CreateMathFunctionSignatureArray()
	{
		FunctionSignatureWithReturnType functionSignatureWithReturnType = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDouble(false), (IEdmTypeReference)EdmCoreModel.Instance.GetDouble(false));
		FunctionSignatureWithReturnType functionSignatureWithReturnType2 = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDouble(false), (IEdmTypeReference)EdmCoreModel.Instance.GetDouble(true));
		FunctionSignatureWithReturnType functionSignatureWithReturnType3 = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetDecimal(false));
		FunctionSignatureWithReturnType functionSignatureWithReturnType4 = new FunctionSignatureWithReturnType((IEdmTypeReference)(object)EdmCoreModel.Instance.GetDecimal(false), (IEdmTypeReference)EdmCoreModel.Instance.GetDecimal(true));
		return new FunctionSignatureWithReturnType[4] { functionSignatureWithReturnType, functionSignatureWithReturnType3, functionSignatureWithReturnType2, functionSignatureWithReturnType4 };
	}
}
