using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Expressions.External;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;
using Microsoft.Ceres.Evaluation.Operators.Expressions.StateFunctions;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

public class FunctionRegistry
{
	private readonly Dictionary<string, List<FunctionInfo>> functionsByname = new Dictionary<string, List<FunctionInfo>>();

	private readonly Dictionary<string, ConstantInfo> constantsByname = new Dictionary<string, ConstantInfo>();

	private readonly Dictionary<string, List<ConstantInfo>> constantsByTypeName = new Dictionary<string, List<ConstantInfo>>();

	private readonly Dictionary<string, Type> knownTypes = new Dictionary<string, Type>();

	private static FunctionRegistry instance;

	private ExpressionEngineMetadata externalMetadata;

	private readonly object externalMetadataLock = new object();

	public static FunctionRegistry Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new FunctionRegistry();
				instance.AddType(typeof(RunningAggregators));
				instance.AddType(typeof(StringFunctions));
				instance.AddType(typeof(ConversionFunctions));
				instance.AddType(typeof(DateFunctions));
				instance.AddType(typeof(DatePartConstant));
				instance.AddType(typeof(FileFunctions));
				instance.AddType(typeof(GeneralFunctions));
				instance.AddType(typeof(CollectionFunctions));
				instance.AddType(typeof(MetadataFunctions));
				instance.AddType(typeof(MathFunctions));
				instance.AddType(typeof(UrlFunctions));
				instance.AddType(typeof(FlightingFunctions));
				instance.AddType(typeof(QueryTransformFunctions));
				instance.AddEnum(typeof(RegexOptionConstant));
				instance.AddEnum(typeof(StringSplitOptions));
			}
			return instance;
		}
	}

	public ExpressionEngineMetadata GetMetadata()
	{
		lock (externalMetadataLock)
		{
			if (externalMetadata != null)
			{
				return externalMetadata;
			}
			List<FunctionMetadata> list = new List<FunctionMetadata>();
			List<ConstantMetadata> list2 = new List<ConstantMetadata>();
			foreach (List<FunctionInfo> value in functionsByname.Values)
			{
				List<string> list3 = new List<string>();
				foreach (FunctionInfo item3 in value)
				{
					List<ParameterMetadata> list4 = new List<ParameterMetadata>();
					ParameterInfo[] parametersWithoutStateVariable = item3.ParametersWithoutStateVariable;
					foreach (ParameterInfo parameterInfo in parametersWithoutStateVariable)
					{
						Type type = parameterInfo.ParameterType;
						if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
						{
							type = type.GetGenericArguments()[0];
						}
						ParameterMetadata item = new ParameterMetadata(parameterInfo.Name, type.Name);
						list4.Add(item);
					}
					Type type2 = item3.MethodInfo.ReturnType;
					if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(Nullable<>))
					{
						type2 = type2.GetGenericArguments()[0];
					}
					FunctionMetadata functionMetadata = new FunctionMetadata(groups: (item3.GroupsAttributes == null) ? new List<string>() : item3.GroupsAttributes.Select((GroupsAttribute g) => g.Group).ToList(), name: item3.MethodInfo.Name, returnType: type2.Name, parameters: list4, description: (item3.FunctionInfoAttribute != null) ? item3.FunctionInfoAttribute.Description : null);
					if (!list3.Contains(functionMetadata.ToString()))
					{
						list.Add(functionMetadata);
						list3.Add(functionMetadata.ToString());
					}
				}
			}
			foreach (ConstantInfo item4 in constantsByTypeName.Values.SelectMany((List<ConstantInfo> result) => result))
			{
				Type type3 = item4.ValueType;
				if (type3.IsGenericType && type3.GetGenericTypeDefinition() == typeof(Nullable<>))
				{
					type3 = type3.GetGenericArguments()[0];
				}
				ConstantMetadata item2 = new ConstantMetadata(item4.Name, type3.Name);
				list2.Add(item2);
			}
			externalMetadata = new ExpressionEngineMetadata(list, list2);
			return externalMetadata;
		}
	}

	public void AddType(Type type)
	{
		lock (externalMetadataLock)
		{
			externalMetadata = null;
			if (type.IsEnum)
			{
				AddEnum(type);
			}
			else
			{
				if (HasType(type.Name))
				{
					return;
				}
				MethodInfo[] methods = type.GetMethods();
				MethodInfo[] array = methods;
				foreach (MethodInfo methodInfo in array)
				{
					FunctionInfoAttribute functionInfoAttribute = (FunctionInfoAttribute)methodInfo.GetCustomAttributes(typeof(FunctionInfoAttribute), inherit: false).FirstOrDefault();
					if (functionInfoAttribute != null)
					{
						GroupsAttribute[] groupsAttributes = (GroupsAttribute[])methodInfo.GetCustomAttributes(typeof(GroupsAttribute), inherit: false);
						FunctionInfo functionInfo = new FunctionInfo(methodInfo, functionInfoAttribute, groupsAttributes, type);
						AddFunction(functionInfo);
					}
				}
				knownTypes[type.Name] = type;
			}
		}
	}

	private void AddEnum(Type type)
	{
		string[] names = Enum.GetNames(type);
		foreach (string text in names)
		{
			AddConstant(text, Enum.Parse(type, text), type, type);
		}
	}

	private void AddConstant(string name, object value, Type definingType, Type valueType)
	{
		ConstantInfo constantInfo = new ConstantInfo(name, value, definingType, valueType);
		if (constantsByname.TryGetValue(name, out var _))
		{
			constantsByname[name] = null;
		}
		else
		{
			constantsByname[name] = constantInfo;
		}
		if (!constantsByTypeName.TryGetValue(definingType.Name, out var value3))
		{
			value3 = new List<ConstantInfo>();
			constantsByTypeName[definingType.Name] = value3;
		}
		value3.Add(constantInfo);
	}

	internal ConstantInfo GetConstant(string name)
	{
		if (constantsByname.TryGetValue(name, out var value) && value == null)
		{
			throw new ParseException(string.Format(CultureInfo.InvariantCulture, "The reference to {0} is ambigious", new object[1] { name }));
		}
		return value;
	}

	internal ConstantInfo GetConstant(string typeName, string name)
	{
		if (!constantsByTypeName.TryGetValue(typeName, out var value))
		{
			return null;
		}
		return value.Where((ConstantInfo ci) => ci.Name.Equals(name)).FirstOrDefault();
	}

	public void AddAssembly(Assembly assembly)
	{
		lock (externalMetadataLock)
		{
			externalMetadata = null;
			IEnumerable<Type> enumerable = from typ in assembly.GetTypes()
				where typ.GetCustomAttributes(typeof(FunctionClassInfoAttribute), inherit: false).Length == 1
				select typ;
			foreach (Type item in enumerable)
			{
				AddType(item);
			}
		}
	}

	internal IEnumerable<FunctionInfo> GetFunctionsByName(Type type, string name)
	{
		return from fi in GetFunctionsByName(name)
			where fi.EnclosingType == type
			select fi;
	}

	internal IEnumerable<FunctionInfo> GetFunctionsByName(string name)
	{
		if (!functionsByname.TryGetValue(name, out var value))
		{
			return new List<FunctionInfo>();
		}
		return value;
	}

	internal void AddFunction(Type type, string methodName, bool addNullableVariant)
	{
		MethodInfo[] array = (from mi in type.GetMethods(BindingFlags.Static | BindingFlags.Public)
			where mi.Name.Equals(methodName)
			select mi).ToArray();
		MethodInfo[] array2 = array;
		foreach (MethodInfo methodInfo in array2)
		{
			FunctionInfo functionInfo = new FunctionInfo(methodInfo, new FunctionInfoAttribute(string.Empty), new GroupsAttribute[0], type);
			AddFunction(functionInfo);
			if (addNullableVariant && ContainsPrimitiveArguments(methodInfo))
			{
				NullableVersionFunctionInfo functionInfo2 = new NullableVersionFunctionInfo(functionInfo);
				AddFunction(functionInfo2);
			}
		}
		if (!knownTypes.ContainsKey(type.Name))
		{
			knownTypes[type.Name] = type;
		}
	}

	private static bool ContainsPrimitiveArguments(MethodInfo info)
	{
		return (from p in info.GetParameters()
			where p.ParameterType.IsPrimitive
			select p).Any();
	}

	private void AddFunction(FunctionInfo functionInfo)
	{
		if (!functionsByname.TryGetValue(functionInfo.MethodInfo.Name, out var value))
		{
			value = new List<FunctionInfo>();
			functionsByname[functionInfo.MethodInfo.Name] = value;
		}
		value.Add(functionInfo);
	}

	public void RemoveType(Type type)
	{
		lock (externalMetadataLock)
		{
			externalMetadata = null;
			foreach (KeyValuePair<string, List<FunctionInfo>> item in functionsByname)
			{
				item.Value.RemoveAll((FunctionInfo fi) => fi.EnclosingType == type);
			}
			if (knownTypes.ContainsKey(type.Name))
			{
				knownTypes.Remove(type.Name);
			}
		}
	}

	internal bool HasType(string name)
	{
		return knownTypes.ContainsKey(name);
	}

	internal Type GetType(string name)
	{
		knownTypes.TryGetValue(name, out var value);
		return value;
	}
}
