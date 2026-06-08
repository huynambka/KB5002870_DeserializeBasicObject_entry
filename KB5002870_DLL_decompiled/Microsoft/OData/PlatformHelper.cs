using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class PlatformHelper
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static readonly Type[] EmptyTypes = new Type[0];

	internal static readonly Regex DateValidator = CreateCompiled("^(\\d{4})-(0?[1-9]|1[012])-(0?[1-9]|[12]\\d|3[0|1])$", RegexOptions.Singleline);

	internal static readonly Regex TimeOfDayValidator = CreateCompiled("^(0?\\d|1\\d|2[0-3]):(0?\\d|[1-5]\\d)(:(0?\\d|[1-5]\\d)(\\.\\d{1,7})?)?$", RegexOptions.Singleline);

	internal static readonly Regex PotentialDateTimeOffsetValidator = CreateCompiled("^(\\d{2,4})-(\\d{1,2})-(\\d{1,2})(T|(\\s+))(\\d{1,2}):(\\d{1,2})", RegexOptions.Singleline);

	internal static readonly string UriSchemeHttp = "http";

	internal static readonly string UriSchemeHttps = "https";

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static Assembly GetAssembly(this Type type)
	{
		return type.GetTypeInfo().Assembly;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsValueType(this Type type)
	{
		return type.GetTypeInfo().IsValueType;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsAbstract(this Type type)
	{
		return type.GetTypeInfo().IsAbstract;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsGenericType(this Type type)
	{
		return type.GetTypeInfo().IsGenericType;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsGenericTypeDefinition(this Type type)
	{
		return type.GetTypeInfo().IsGenericTypeDefinition;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsVisible(this Type type)
	{
		return type.GetTypeInfo().IsVisible;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsInterface(this Type type)
	{
		return type.GetTypeInfo().IsInterface;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsClass(this Type type)
	{
		return type.GetTypeInfo().IsClass;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsEnum(this Type type)
	{
		return type.GetTypeInfo().IsEnum;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static Type GetBaseType(this Type type)
	{
		return type.GetTypeInfo().BaseType;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool ContainsGenericParameters(this Type type)
	{
		return type.GetTypeInfo().ContainsGenericParameters;
	}

	internal static Date ConvertStringToDate(string text)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (text == null || !DateValidator.IsMatch(text))
		{
			throw new FormatException(string.Format(CultureInfo.InvariantCulture, "String '{0}' was not recognized as a valid Edm.Date.", new object[1] { text }));
		}
		return Date.Parse(text, (IFormatProvider)CultureInfo.InvariantCulture);
	}

	internal static TimeOfDay ConvertStringToTimeOfDay(string text)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (text == null || !TimeOfDayValidator.IsMatch(text))
		{
			throw new FormatException(string.Format(CultureInfo.InvariantCulture, "String '{0}' was not recognized as a valid Edm.TimeOfDay.", new object[1] { text }));
		}
		return TimeOfDay.Parse(text, (IFormatProvider)CultureInfo.InvariantCulture);
	}

	internal static DateTimeOffset ConvertStringToDateTimeOffset(string text)
	{
		text = AddSecondsPaddingIfMissing(text);
		DateTimeOffset result = XmlConvert.ToDateTimeOffset(text);
		ValidateTimeZoneInformationInDateTimeOffsetString(text);
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	private static void ValidateTimeZoneInformationInDateTimeOffsetString(string text)
	{
		if ((text.Length > 1 && (text[text.Length - 1] == 'Z' || text[text.Length - 1] == 'z')) || (text.Length > 6 && (text[text.Length - 6] == '-' || text[text.Length - 6] == '+')))
		{
			return;
		}
		throw new FormatException(Strings.PlatformHelper_DateTimeOffsetMustContainTimeZone(text));
	}

	internal static string AddSecondsPaddingIfMissing(string text)
	{
		int num = text.IndexOf("T", StringComparison.Ordinal);
		int num2 = num + 6;
		if (num > 0 && (text.Length == num2 || (text.Length > num2 && text[num2] != ':')))
		{
			text = text.Insert(num2, ":00");
		}
		return text;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static Type GetTypeOrThrow(string typeName)
	{
		return Type.GetType(typeName, throwOnError: true);
	}

	internal static UnicodeCategory GetUnicodeCategory(char c)
	{
		return CharUnicodeInfo.GetUnicodeCategory(c);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsProperty(MemberInfo member)
	{
		return member is PropertyInfo;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsPrimitive(this Type type)
	{
		return type.GetTypeInfo().IsPrimitive;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsSealed(this Type type)
	{
		return type.GetTypeInfo().IsSealed;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool IsMethod(MemberInfo member)
	{
		return member is MethodInfo;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static bool AreMembersEqual(MemberInfo member1, MemberInfo member2)
	{
		return (object)member1 == member2;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static IEnumerable<PropertyInfo> GetPublicProperties(this Type type, bool instanceOnly)
	{
		return type.GetPublicProperties(instanceOnly, declaredOnly: false);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static IEnumerable<PropertyInfo> GetPublicProperties(this Type type, bool instanceOnly, bool declaredOnly)
	{
		IEnumerable<PropertyInfo> source = (declaredOnly ? type.GetTypeInfo().DeclaredProperties : type.GetRuntimeProperties());
		return source.Where((PropertyInfo p) => IsPublic(p) && (!instanceOnly || IsInstance(p)));
	}

	internal static IEnumerable<PropertyInfo> GetNonPublicProperties(this Type type, bool instanceOnly, bool declaredOnly)
	{
		IEnumerable<PropertyInfo> source = (declaredOnly ? type.GetTypeInfo().DeclaredProperties : type.GetRuntimeProperties());
		return source.Where((PropertyInfo p) => !IsPublic(p) && (!instanceOnly || IsInstance(p)));
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static IEnumerable<ConstructorInfo> GetInstanceConstructors(this Type type, bool isPublic)
	{
		return type.GetTypeInfo().DeclaredConstructors.Where((ConstructorInfo c) => !c.IsStatic && isPublic == c.IsPublic);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static ConstructorInfo GetInstanceConstructor(this Type type, bool isPublic, Type[] argTypes)
	{
		return type.GetInstanceConstructors(isPublic).SingleOrDefault((ConstructorInfo c) => CheckTypeArgs(c, argTypes));
	}

	internal static bool TryGetMethod(this Type type, string name, Type[] parameterTypes, out MethodInfo foundMethod)
	{
		foundMethod = null;
		try
		{
			foundMethod = GetMethod(type, name, parameterTypes);
			return (object)foundMethod != null;
		}
		catch (ArgumentNullException)
		{
			return false;
		}
	}

	internal static IEnumerable<MethodInfo> GetMethods(this Type type)
	{
		return type.GetRuntimeMethods();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static MethodInfo GetMethod(this Type type, string name, bool isPublic, bool isStatic)
	{
		return (from m in type.GetRuntimeMethods()
			where m.Name == name && isPublic == m.IsPublic && isStatic == m.IsStatic
			select m).SingleOrDefault();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static MethodInfo GetMethod(this Type type, string name, Type[] types, bool isPublic, bool isStatic)
	{
		MethodInfo method = GetMethod(type, name, types);
		if (isPublic == method.IsPublic && isStatic == method.IsStatic)
		{
			return method;
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static IEnumerable<MethodInfo> GetPublicStaticMethods(this Type type)
	{
		return from m in type.GetRuntimeMethods()
			where m.IsPublic && m.IsStatic
			select m;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Code is shared among multiple assemblies and this method should be available as a helper in case it is needed in new code.")]
	internal static IEnumerable<Type> GetNonPublicNestedTypes(this Type type)
	{
		return from t in type.GetTypeInfo().DeclaredNestedTypes
			where !t.IsNestedPublic
			select t.AsType();
	}

	private static bool CheckTypeArgs(ConstructorInfo constructorInfo, Type[] types)
	{
		ParameterInfo[] parameters = constructorInfo.GetParameters();
		if (parameters.Length != types.Length)
		{
			return false;
		}
		for (int i = 0; i < parameters.Length; i++)
		{
			if ((object)parameters[i].ParameterType != types[i])
			{
				return false;
			}
		}
		return true;
	}

	internal static bool IsAssignableFrom(this Type thisType, Type otherType)
	{
		return thisType.GetTypeInfo().IsAssignableFrom(otherType.GetTypeInfo());
	}

	internal static bool IsSubclassOf(this Type thisType, Type otherType)
	{
		if ((object)thisType == otherType)
		{
			return false;
		}
		Type baseType = thisType.GetTypeInfo().BaseType;
		while ((object)baseType != null)
		{
			if ((object)baseType == otherType)
			{
				return true;
			}
			baseType = baseType.GetTypeInfo().BaseType;
		}
		return false;
	}

	internal static MethodInfo GetMethod(this Type type, string name)
	{
		return (from m in type.GetRuntimeMethods()
			where m.IsPublic && m.Name == name
			select m).SingleOrDefault();
	}

	internal static MethodInfo GetMethod(this Type type, string name, Type[] types)
	{
		return type.GetRuntimeMethod(name, types);
	}

	internal static MethodInfo GetMethodWithGenericArgs(this Type type, string name, bool isPublic, bool isStatic, int genericArgCount)
	{
		return type.GetRuntimeMethods().Single((MethodInfo m) => m.Name == name && m.IsPublic == isPublic && m.IsStatic == isStatic && m.GetGenericArguments().Count() == genericArgCount);
	}

	internal static PropertyInfo GetProperty(this Type type, string name, Type returnType)
	{
		PropertyInfo runtimeProperty = type.GetRuntimeProperty(name);
		if ((object)runtimeProperty != null && (object)runtimeProperty.PropertyType == returnType)
		{
			return runtimeProperty;
		}
		return null;
	}

	internal static PropertyInfo GetProperty(this Type type, string name)
	{
		return type.GetRuntimeProperty(name);
	}

	internal static MethodInfo GetGetMethod(this PropertyInfo propertyInfo)
	{
		MethodInfo getMethod = propertyInfo.GetMethod;
		if ((object)getMethod != null && getMethod.IsPublic)
		{
			return getMethod;
		}
		return null;
	}

	internal static MethodInfo GetSetMethod(this PropertyInfo propertyInfo)
	{
		MethodInfo setMethod = propertyInfo.SetMethod;
		if ((object)setMethod != null && setMethod.IsPublic)
		{
			return setMethod;
		}
		return null;
	}

	internal static MethodInfo GetBaseDefinition(this MethodInfo methodInfo)
	{
		return methodInfo.GetRuntimeBaseDefinition();
	}

	internal static IEnumerable<PropertyInfo> GetProperties(this Type type)
	{
		return type.GetPublicProperties(instanceOnly: false);
	}

	internal static IEnumerable<FieldInfo> GetFields(this Type type)
	{
		return from m in type.GetRuntimeFields()
			where m.IsPublic
			select m;
	}

	internal static IEnumerable<object> GetCustomAttributes(this Type type, Type attributeType, bool inherit)
	{
		return CustomAttributeExtensions.GetCustomAttributes(type.GetTypeInfo(), attributeType, inherit);
	}

	internal static IEnumerable<object> GetCustomAttributes(this Type type, bool inherit)
	{
		return CustomAttributeExtensions.GetCustomAttributes(type.GetTypeInfo(), inherit);
	}

	internal static Type[] GetGenericArguments(this Type type)
	{
		if (type.GetTypeInfo().IsGenericTypeDefinition)
		{
			return type.GetTypeInfo().GenericTypeParameters;
		}
		return type.GenericTypeArguments;
	}

	internal static IEnumerable<Type> GetInterfaces(this Type type)
	{
		return type.GetTypeInfo().ImplementedInterfaces;
	}

	internal static bool IsInstanceOfType(this Type type, object obj)
	{
		return type.GetTypeInfo().IsAssignableFrom(obj.GetType().GetTypeInfo());
	}

	internal static Type GetType(this Assembly assembly, string typeName, bool throwOnError)
	{
		Type type = assembly.GetType(typeName);
		if ((object)type == null && throwOnError)
		{
			throw new TypeLoadException();
		}
		return type;
	}

	internal static IEnumerable<Type> GetTypes(this Assembly assembly)
	{
		return assembly.DefinedTypes.Select((TypeInfo dt) => dt.AsType());
	}

	internal static FieldInfo GetField(this Type type, string name)
	{
		return GetFields(type).SingleOrDefault((FieldInfo field) => field.Name == name);
	}

	private static bool IsInstance(PropertyInfo propertyInfo)
	{
		if ((object)propertyInfo.GetMethod == null || propertyInfo.GetMethod.IsStatic)
		{
			if ((object)propertyInfo.SetMethod != null)
			{
				return !propertyInfo.SetMethod.IsStatic;
			}
			return false;
		}
		return true;
	}

	private static bool IsPublic(PropertyInfo propertyInfo)
	{
		if ((object)propertyInfo.GetMethod == null || !propertyInfo.GetMethod.IsPublic)
		{
			if ((object)propertyInfo.SetMethod != null)
			{
				return propertyInfo.SetMethod.IsPublic;
			}
			return false;
		}
		return true;
	}

	public static Regex CreateCompiled(string pattern, RegexOptions options)
	{
		options = options;
		return new Regex(pattern, options);
	}
}
