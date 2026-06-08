using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Infrastructure;

public static class Util
{
	private static readonly HashSet<Type> allowedForDeserializationTypes;

	private static readonly HashSet<string> allowedAssemblies;

	private static readonly HashSet<string> allowedTypeStrings;

	static Util()
	{
		allowedForDeserializationTypes = new HashSet<Type>
		{
			typeof(bool),
			typeof(byte),
			typeof(sbyte),
			typeof(short),
			typeof(ushort),
			typeof(int),
			typeof(uint),
			typeof(long),
			typeof(ulong),
			typeof(IntPtr),
			typeof(UIntPtr),
			typeof(char),
			typeof(double),
			typeof(float),
			typeof(decimal),
			typeof(string),
			typeof(DateTime),
			typeof(DateTimeOffset),
			typeof(TimeSpan),
			typeof(Guid),
			typeof(CommandType),
			typeof(List<>),
			typeof(Nullable<>)
		};
		allowedAssemblies = new HashSet<string> { "mscorlib", "System.Data" };
		allowedTypeStrings = new HashSet<string>();
		allowedTypeStrings = new HashSet<string>(allowedForDeserializationTypes.Select((Type t) => t.FullName));
	}

	public static bool IsAllowedForDeserialization(Type type)
	{
		if (allowedForDeserializationTypes.Contains(type))
		{
			return true;
		}
		if (type.IsGenericType)
		{
			if (allowedForDeserializationTypes.Contains(type.GetGenericTypeDefinition()))
			{
				return type.GenericTypeArguments.All(IsAllowedForDeserialization);
			}
			return false;
		}
		return false;
	}

	public static bool IsAllowedForDeserialization(string typeName)
	{
		if (string.IsNullOrWhiteSpace(typeName))
		{
			return false;
		}
		try
		{
			Type type = Type.GetType(typeName, AssemblyResolver, TypeResolver);
			return !(type == null) && IsAllowedForDeserialization(type);
		}
		catch
		{
			return false;
		}
	}

	private static Assembly AssemblyResolver(AssemblyName assemblyName)
	{
		if (assemblyName == null || !allowedAssemblies.Contains(assemblyName.Name))
		{
			throw new InvalidOperationException($"Assembly loading is not allowed.");
		}
		return Assembly.Load(assemblyName);
	}

	private static Type TypeResolver(Assembly assembly, string name, bool throwOnError)
	{
		if (!allowedTypeStrings.Contains(name))
		{
			throw new InvalidOperationException($"Assembly loading is not allowed.");
		}
		AssemblyName assemblyName = ((assembly == null) ? null : assembly.GetName());
		if (assemblyName != null && !allowedAssemblies.Contains(assemblyName.Name))
		{
			throw new InvalidOperationException($"Type loading is not allowed from this assembly.");
		}
		if (!(assembly == null))
		{
			return assembly.GetType(name);
		}
		return Type.GetType(name);
	}

	public static IList<string> Split(char delimiter, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			throw new ArgumentNullException("str");
		}
		IList<string> list = new List<string>(5);
		int num = 0;
		int length = str.Length;
		for (int i = 0; i < length; i++)
		{
			if (str[i] == delimiter && i < length - 1 && str[i + 1] == delimiter)
			{
				i++;
			}
			else if (str[i] == delimiter)
			{
				if (i - num > 0)
				{
					list.Add(str.Substring(num, i - num));
				}
				i++;
				num = i;
			}
		}
		if (num < length)
		{
			list.Add(str.Substring(num));
		}
		return list;
	}

	public static MemberInfo ProbeType(Type type, string fieldOrPropertyName, BindingFlags value)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		MemberInfo memberInfo = null;
		memberInfo = type.GetField(fieldOrPropertyName, value);
		if (memberInfo == null)
		{
			memberInfo = type.GetProperty(fieldOrPropertyName, value);
		}
		return memberInfo;
	}

	[CLSCompliant(false)]
	public static object GetReflectedValue(MemberInfo fieldOrProperty, object instance, ITypeDescriptor parentTypeForFieldOrProperty)
	{
		FieldInfo fieldInfo = fieldOrProperty as FieldInfo;
		if (fieldInfo != null)
		{
			return fieldInfo.GetValue(instance);
		}
		PropertyInfo propertyInfo = fieldOrProperty as PropertyInfo;
		if (propertyInfo != null)
		{
			try
			{
				return propertyInfo.GetValue(instance, null);
			}
			catch (TargetParameterCountException)
			{
				throw new InvalidMetadataObjectException();
			}
		}
		throw new InvalidMetadataObjectException();
	}

	[CLSCompliant(false)]
	public static void SetReflectedValue(MemberInfo fieldOrProperty, object instance, ITypeDescriptor parentTypeForFieldOrProperty, object value)
	{
		FieldInfo fieldInfo = fieldOrProperty as FieldInfo;
		if (fieldInfo != null)
		{
			fieldInfo.SetValue(instance, value);
			return;
		}
		PropertyInfo propertyInfo = fieldOrProperty as PropertyInfo;
		if (propertyInfo != null)
		{
			propertyInfo.SetValue(instance, value, null);
			return;
		}
		throw new InvalidMetadataObjectException();
	}

	public static string EscapeDotNotationPath(string unescaped)
	{
		if (unescaped == null)
		{
			throw new ArgumentNullException("unescaped");
		}
		string text = unescaped.Replace("\\", "\\\\");
		text = text.Replace(".", "\\.");
		return text.Replace("[", "\\[");
	}

	public static string Escape(char valueToEscape, string unescapedStr)
	{
		if (unescapedStr == null)
		{
			throw new ArgumentNullException("unescapedStr");
		}
		string oldValue = new string(valueToEscape, 1);
		string newValue = new string(valueToEscape, 2);
		return unescapedStr.Replace(oldValue, newValue);
	}

	public static string Unescape(char valueToUnescape, string escapedStr)
	{
		if (escapedStr == null)
		{
			throw new ArgumentNullException("escapedStr");
		}
		string oldValue = new string(valueToUnescape, 2);
		string newValue = new string(valueToUnescape, 1);
		return escapedStr.Replace(oldValue, newValue);
	}
}
