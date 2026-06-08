using System;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility;

public class ReflectionHelper
{
	private readonly Type t;

	public Type Type => t;

	public bool IsGenericType => t.IsGenericType;

	public bool IsOpenGeneric
	{
		get
		{
			if (t.IsGenericType)
			{
				return t.ContainsGenericParameters;
			}
			return false;
		}
	}

	public bool IsArray => t.IsArray;

	public bool IsGenericArray
	{
		get
		{
			if (IsArray)
			{
				return ArrayElementType.IsGenericParameter;
			}
			return false;
		}
	}

	public Type ArrayElementType => t.GetElementType();

	public ReflectionHelper(Type typeToReflect)
	{
		t = typeToReflect;
	}

	public static bool MethodHasOpenGenericParameters(MethodBase method)
	{
		Guard.ArgumentNotNull(method, "method");
		ParameterInfo[] parameters = method.GetParameters();
		foreach (ParameterInfo parameterInfo in parameters)
		{
			ReflectionHelper reflectionHelper = new ReflectionHelper(parameterInfo.ParameterType);
			if (reflectionHelper.IsOpenGeneric)
			{
				return true;
			}
		}
		return false;
	}

	public Type GetClosedParameterType(Type[] genericArguments)
	{
		Guard.ArgumentNotNull(genericArguments, "genericArguments");
		if (IsOpenGeneric)
		{
			Type[] genericArguments2 = Type.GetGenericArguments();
			for (int i = 0; i < genericArguments2.Length; i++)
			{
				genericArguments2[i] = genericArguments[genericArguments2[i].GenericParameterPosition];
			}
			return Type.GetGenericTypeDefinition().MakeGenericType(genericArguments2);
		}
		if (Type.IsGenericParameter)
		{
			return genericArguments[Type.GenericParameterPosition];
		}
		if (IsArray && ArrayElementType.IsGenericParameter)
		{
			int arrayRank;
			if ((arrayRank = Type.GetArrayRank()) == 1)
			{
				return genericArguments[Type.GetElementType().GenericParameterPosition].MakeArrayType();
			}
			return genericArguments[Type.GetElementType().GenericParameterPosition].MakeArrayType(arrayRank);
		}
		return Type;
	}

	public Type GetNamedGenericParameter(string parameterName)
	{
		Type genericTypeDefinition = Type.GetGenericTypeDefinition();
		Type result = null;
		int num = -1;
		Type[] genericArguments = genericTypeDefinition.GetGenericArguments();
		foreach (Type type in genericArguments)
		{
			if (type.Name == parameterName)
			{
				num = type.GenericParameterPosition;
				break;
			}
		}
		if (num != -1)
		{
			result = Type.GetGenericArguments()[num];
		}
		return result;
	}
}
