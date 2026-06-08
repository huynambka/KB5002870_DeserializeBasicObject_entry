using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.Evaluation.Operators;

public static class OperatorMethodGenerator
{
	internal delegate void DictionaryCopy<TKey, TValue>(Dictionary<TKey, TValue> list, TKey key, TValue value);

	internal delegate void ListCopy<T>(List<T> list, T item);

	private static readonly SyntaxHandler escapeHandler = new SyntaxHandler('"', '\\');

	private static readonly SyntaxHandler escapeHandlerSingleQuotes = new SyntaxHandler('\'', '\\');

	private static readonly Type genericDictionaryImplType = typeof(Dictionary<, >);

	private static readonly Type genericListImplType = typeof(List<>);

	private static readonly Type genericDictionaryCopyType = typeof(DictionaryCopy<, >);

	private static readonly Type genericListCopyType = typeof(ListCopy<>);

	private static readonly Expression culture = Expression.Constant(CultureInfo.InvariantCulture);

	private static readonly Expression equalsExpression = Expression.Constant("=");

	private static readonly Expression nullExpression = Expression.Constant(null);

	private static readonly Expression nullString = Expression.Constant("Null");

	private static readonly Expression sep = Expression.Constant(",");

	private static readonly Expression tuplePostfix = Expression.Constant(")");

	private static readonly Expression tuplePrefix = Expression.Constant("(");

	private static readonly Expression format = Expression.Constant("{0}");

	private static readonly Expression longSuffix = Expression.Constant('L');

	private static readonly object cacheLock = new object();

	private static readonly IDictionary<Type, Func<NamedPlugIn, NamedPlugIn>> DIPC = new Dictionary<Type, Func<NamedPlugIn, NamedPlugIn>>();

	private static readonly IDictionary<Type, Func<NamedPlugIn, string>> PTSC = new Dictionary<Type, Func<NamedPlugIn, string>>();

	private static readonly MethodInfo append = typeof(StringBuilder).GetMethod("Append", new Type[1] { typeof(string) });

	private static readonly MethodInfo appendChar = typeof(StringBuilder).GetMethod("Append", new Type[1] { typeof(char) });

	private static readonly MethodInfo appendObject = typeof(StringBuilder).GetMethod("AppendFormat", new Type[3]
	{
		typeof(IFormatProvider),
		typeof(string),
		typeof(object[])
	});

	private static readonly MethodInfo inputCount = typeof(OperatorBase).GetProperty("InputCount").GetGetMethod();

	private static readonly MethodInfo doubleToString = typeof(double).GetMethod("ToString", new Type[1] { typeof(CultureInfo) });

	private static readonly MethodInfo floatToString = typeof(float).GetMethod("ToString", new Type[1] { typeof(CultureInfo) });

	private static readonly MethodInfo outputCount = typeof(OperatorBase).GetProperty("OutputCount").GetGetMethod();

	private static readonly MethodInfo tostring = typeof(object).GetMethod("ToString", new Type[0]);

	private static readonly BindingFlags internalStaticMethodBindingFlags = BindingFlags.Static | BindingFlags.NonPublic;

	private static readonly MethodInfo doAddError = typeof(OperatorMethodGenerator).GetMethod("DoAddError", internalStaticMethodBindingFlags);

	private static readonly MethodInfo duplicateIParameterizedInstance = typeof(OperatorMethodGenerator).GetMethod("DoDuplicateNamedPlugInInstance", internalStaticMethodBindingFlags);

	private static readonly MethodInfo duplicateList = typeof(OperatorMethodGenerator).GetMethod("DoDuplicateList", internalStaticMethodBindingFlags);

	private static readonly MethodInfo concatenateIDictionaryToString = typeof(OperatorMethodGenerator).GetMethod("ConcatenateIDictionaryToString", internalStaticMethodBindingFlags);

	private static readonly MethodInfo concatenateIEnumerableToString = typeof(OperatorMethodGenerator).GetMethod("ConcatenateIEnumerableToString", internalStaticMethodBindingFlags);

	private static readonly MethodInfo iparameterizedInstanceToString = typeof(OperatorMethodGenerator).GetMethod("NamedPlugInInstanceToString", internalStaticMethodBindingFlags);

	private static readonly MethodInfo listToString = typeof(OperatorMethodGenerator).GetMethod("ListToString", internalStaticMethodBindingFlags);

	private static readonly MethodInfo appendString = typeof(OperatorMethodGenerator).GetMethod("StringBuilderAppendString", internalStaticMethodBindingFlags);

	private static readonly MethodInfo objectToObjectArray = typeof(OperatorMethodGenerator).GetMethod("ObjectToObjectArray", internalStaticMethodBindingFlags);

	public static Action<OperatorBase, OperatorStatus> CreateValidateInputOutput(Type operatorType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(OperatorBase), "operator");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(OperatorStatus), "operatorStatus");
		OperatorAttribute operatorAttribute = OperatorUtils.GetOperatorAttribute(operatorType);
		Expression valueExpression = Expression.Call(parameterExpression, inputCount);
		Expression left = CreateMinMaxValidationExpression(errorMessage: (operatorAttribute.MinInputCount != operatorAttribute.MaxInputCount) ? ("The number of inputs must be >= " + operatorAttribute.MinInputCount + " and <= " + operatorAttribute.MaxInputCount) : ("The number of inputs must be exactly " + operatorAttribute.MinInputCount), minValue: operatorAttribute.MinInputCount, maxValue: operatorAttribute.MaxInputCount, operatorStatus: parameterExpression2, valueExpression: valueExpression);
		string errorMessage = ((operatorAttribute.MinOutputCount != operatorAttribute.MaxOutputCount) ? ("The number of outputs must be >= " + operatorAttribute.MinOutputCount + " and <= " + operatorAttribute.MaxOutputCount) : ("The number of outputs must be exactly " + operatorAttribute.MinOutputCount));
		Expression valueExpression2 = Expression.Call(parameterExpression, outputCount);
		Expression right = CreateMinMaxValidationExpression(operatorAttribute.MinOutputCount, operatorAttribute.MaxOutputCount, errorMessage, parameterExpression2, valueExpression2);
		Expression body = Expression.AndAlso(left, right);
		return Expression.Lambda<Action<OperatorBase, OperatorStatus>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
	}

	public static Func<TNamedPlugIn, TNamedPlugIn> CreateMakeDuplicate<TNamedPlugIn>(Type operatorType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(TNamedPlugIn), "instance");
		Expression operatorExpression = Expression.TypeAs(parameterExpression, operatorType);
		Expression body = CreateDuplicateIParameterizedExpression(operatorType, operatorExpression);
		return Expression.Lambda<Func<TNamedPlugIn, TNamedPlugIn>>(body, new ParameterExpression[1] { parameterExpression }).Compile();
	}

	public static Func<NamedPlugIn, string> CreateToParameterString(Type instanceType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(NamedPlugIn), "instance");
		Expression buffer = Expression.New(typeof(StringBuilder));
		buffer = CreateParameterToStringExpression(parameterExpression, buffer, instanceType);
		Expression body = Expression.Call(buffer, tostring);
		return Expression.Lambda<Func<NamedPlugIn, string>>(body, new ParameterExpression[1] { parameterExpression }).Compile();
	}

	public static IDictionary<string, Func<NamedPlugIn, string>> CreateParameterValueToStringDictionary(Type instanceType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(NamedPlugIn), "instance");
		Expression expression = Expression.TypeAs(parameterExpression, instanceType);
		Expression buffer = Expression.New(typeof(StringBuilder));
		Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<PropertyAttribute>(instanceType, (IDictionary<PropertyAttribute, PropertyInfo>)dictionary);
		FilterNonGettableProperties(dictionary);
		Dictionary<string, Func<NamedPlugIn, string>> dictionary2 = new Dictionary<string, Func<NamedPlugIn, string>>(dictionary.Count);
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in dictionary)
		{
			Expression access = Expression.MakeMemberAccess(expression, item.Value);
			Expression instance = AppendParameterValue(buffer, access);
			MethodCallExpression body = Expression.Call(instance, tostring);
			dictionary2[item.Key.Name] = Expression.Lambda<Func<NamedPlugIn, string>>(body, new ParameterExpression[1] { parameterExpression }).Compile();
		}
		return dictionary2;
	}

	public static IDictionary<string, Func<NamedPlugIn, string>> CreateParameterToStringDictionary(Type instanceType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(NamedPlugIn), "instance");
		Expression instanceParam = Expression.TypeAs(parameterExpression, instanceType);
		Expression buffer = Expression.New(typeof(StringBuilder));
		Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<PropertyAttribute>(instanceType, (IDictionary<PropertyAttribute, PropertyInfo>)dictionary);
		FilterNonGettableProperties(dictionary);
		Dictionary<string, Func<NamedPlugIn, string>> dictionary2 = new Dictionary<string, Func<NamedPlugIn, string>>(dictionary.Count);
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in dictionary)
		{
			Expression instance = AppendParameter(buffer, item.Key.ToString(), item.Value, instanceParam);
			MethodCallExpression body = Expression.Call(instance, tostring);
			dictionary2[item.Key.Name] = Expression.Lambda<Func<NamedPlugIn, string>>(body, new ParameterExpression[1] { parameterExpression }).Compile();
		}
		return dictionary2;
	}

	public static Action<NamedPlugIn, bool> CreateInstantiateDefaultValues(Type instanceType, Func<string, PropertyWrapper, object> defaultValueExtractor)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(NamedPlugIn), "instance");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(bool), "overwriteOnlyDefaultValues");
		Expression instanceExpression = Expression.TypeAs(parameterExpression, instanceType);
		Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<PropertyAttribute>(instanceType, (IDictionary<PropertyAttribute, PropertyInfo>)dictionary);
		FilterNonGettableProperties(dictionary);
		FilterNonSettableProperties(dictionary);
		List<Expression> list = new List<Expression>();
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in dictionary)
		{
			if (!string.IsNullOrEmpty(item.Key.DefaultValue))
			{
				PropertyWrapper arg = new PropertyWrapper(new ReadOnlyCollection<ParameterInfo>(item.Value.GetSetMethod().GetParameters()));
				arg.Attribute = item.Key;
				object defaultValue = defaultValueExtractor(item.Key.DefaultValue, arg);
				list.Add(CreateSetValueIfNotNull(item, instanceExpression, parameterExpression2, defaultValue));
			}
		}
		if (list.Count > 0)
		{
			BlockExpression body = Expression.Block(list);
			return Expression.Lambda<Action<NamedPlugIn, bool>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
		}
		return VoidMethod;
	}

	private static void VoidMethod(NamedPlugIn obj, bool b)
	{
	}

	private static Expression CreateSetValueIfNotNull(KeyValuePair<PropertyAttribute, PropertyInfo> member, Expression instanceExpression, Expression overwriteOnlyDefaultValueExpression, object defaultValue)
	{
		MemberExpression memberAccess = Expression.MakeMemberAccess(instanceExpression, member.Value);
		Expression ifTrue = CreateSetValueIfNotDefault(instanceExpression, member, memberAccess, defaultValue);
		return Expression.IfThenElse(overwriteOnlyDefaultValueExpression, ifTrue, CreateSetDefaultValue(instanceExpression, member, defaultValue));
	}

	private static Expression CreateSetValueIfNotDefault(Expression instanceExpression, KeyValuePair<PropertyAttribute, PropertyInfo> member, MemberExpression memberAccess, object defaultValue)
	{
		BinaryExpression test = ((!member.Value.PropertyType.IsValueType) ? Expression.Equal(memberAccess, nullExpression) : Expression.Equal(memberAccess, Expression.Default(memberAccess.Type)));
		return Expression.IfThen(test, CreateSetDefaultValue(instanceExpression, member, defaultValue));
	}

	private static Expression CreateSetDefaultValue(Expression instanceExpression, KeyValuePair<PropertyAttribute, PropertyInfo> member, object defaultValue)
	{
		return Expression.Call(instanceExpression, member.Value.GetSetMethod(), CreateConvertExpression(member.Value.PropertyType, Expression.Constant(defaultValue)));
	}

	internal static bool DoAddError(OperatorStatus status, string message)
	{
		status.AddError(message);
		return true;
	}

	private static Expression CreateMinMaxValidationExpression(int minValue, int maxValue, string errorMessage, ParameterExpression operatorStatus, Expression valueExpression)
	{
		Expression right = Expression.Constant(minValue, typeof(int));
		Expression right2 = Expression.Constant(maxValue, typeof(int));
		Expression arg = Expression.Constant(errorMessage, typeof(string));
		Expression right3 = Expression.Call(doAddError, operatorStatus, arg);
		Expression left = Expression.GreaterThanOrEqual(valueExpression, right);
		Expression right4 = Expression.LessThanOrEqual(valueExpression, right2);
		Expression left2 = Expression.AndAlso(left, right4);
		return Expression.OrElse(left2, right3);
	}

	private static Expression CreateDuplicateIParameterizedExpression(Type operatorType, Expression operatorExpression)
	{
		Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<PropertyAttribute>(operatorType, (IDictionary<PropertyAttribute, PropertyInfo>)dictionary);
		FilterNonGettableProperties(dictionary);
		List<MemberAssignment> list = new List<MemberAssignment>();
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in dictionary)
		{
			BindProperty(item.Value, list, operatorExpression);
		}
		return Expression.MemberInit(Expression.New(operatorType), list.ToArray());
	}

	private static void BindProperty(PropertyInfo member, List<MemberAssignment> bindList, Expression operatorExpression)
	{
		Expression expression = Expression.MakeMemberAccess(operatorExpression, member);
		Expression fieldCopy = InitializeFieldAccess(expression);
		Expression toBind = GetToBind(member, expression, fieldCopy);
		try
		{
			bindList.Add(Expression.Bind(member, toBind));
		}
		catch (ArgumentException innerException)
		{
			throw new ArgumentException(string.Concat("Argument type for ", member.Name, " is not assignable to attemted value: ", member.PropertyType, "!=", toBind.Type), innerException);
		}
	}

	private static Expression GetToBind(PropertyInfo member, Expression memberAccess, Expression fieldCopy)
	{
		Expression expression;
		if (memberAccess.Type.IsValueType)
		{
			expression = fieldCopy;
		}
		else
		{
			Expression test = Expression.Equal(memberAccess, nullExpression);
			Expression ifTrue = Expression.TypeAs(nullExpression, fieldCopy.Type);
			expression = Expression.Condition(test, ifTrue, fieldCopy);
			if (member.PropertyType != expression.Type)
			{
				expression = CreateConvertExpression(member.PropertyType, expression);
			}
		}
		return expression;
	}

	private static Expression InitializeFieldAccess(Expression access)
	{
		if (OperatorPropertyUtils.IsGenericListType(access.Type))
		{
			access = DuplicateList(access);
		}
		else if (OperatorPropertyUtils.IsDictionaryType(access.Type))
		{
			access = DuplicateDictionary(access);
		}
		else if (OperatorPropertyUtils.IsNonGenericListType(access.Type))
		{
			access = DuplicateTupleAsList(access);
		}
		else if (OperatorPropertyUtils.IsNamedPlugInType(access.Type))
		{
			access = DuplicateIParameterized(access);
		}
		else if (!(access.Type == typeof(int)) && !(access.Type == typeof(int?)) && !(access.Type == typeof(long)) && !(access.Type == typeof(long?)) && !(access.Type == typeof(bool)) && !(access.Type == typeof(bool?)) && !(access.Type == typeof(double)) && !(access.Type == typeof(double?)) && !(access.Type == typeof(float)) && !(access.Type == typeof(float?)) && !(access.Type == typeof(char)) && !(access.Type == typeof(char?)) && !(access.Type == typeof(string)) && !(access.Type == typeof(DateTime)) && !(access.Type == typeof(DateTime?)) && !OperatorPropertyUtils.IsIdentifierType(access.Type) && !OperatorPropertyUtils.IsExpressionType(access.Type) && !OperatorPropertyUtils.IsEnumType(access.Type) && !OperatorPropertyUtils.IsNullableType(access.Type) && !(access.Type == typeof(object)))
		{
			access = DuplicateTuple(access);
		}
		return access;
	}

	private static Expression DuplicateIParameterized(Expression access)
	{
		Expression expressionToConvert = Expression.Call(duplicateIParameterizedInstance, access);
		return CreateConvertExpression(access.Type, expressionToConvert);
	}

	private static Expression DuplicateTupleAsList(Expression access)
	{
		return Expression.Call(duplicateList, access);
	}

	private static Expression DuplicateList(Expression access)
	{
		Type type = access.Type.GetGenericArguments()[0];
		Type type2 = genericListImplType.MakeGenericType(type);
		Expression expression = Expression.New(type2);
		ParameterExpression parameterExpression = Expression.Parameter(type2, "copyToList");
		ParameterExpression parameterExpression2 = Expression.Parameter(type, "item");
		Expression access2 = CreateConvertExpression(type, parameterExpression2);
		Expression expression2 = InitializeFieldAccess(access2);
		MethodInfo method = type2.GetMethod("Add", new Type[1] { type });
		Expression body = Expression.Call(parameterExpression, method, expression2);
		Type delegateType = genericListCopyType.MakeGenericType(type);
		Delegate value = Expression.Lambda(delegateType, body, parameterExpression, parameterExpression2).Compile();
		Expression expression3 = Expression.Constant(value);
		return Expression.Call(typeof(OperatorMethodGenerator), "CopyIEnumerableToList", new Type[1] { type }, access, expression, expression3);
	}

	private static Expression DuplicateDictionary(Expression access)
	{
		Type type = access.Type.GetGenericArguments()[0];
		Type type2 = access.Type.GetGenericArguments()[1];
		Type type3 = genericDictionaryImplType.MakeGenericType(type, type2);
		Expression expression = Expression.New(type3);
		ParameterExpression parameterExpression = Expression.Parameter(type3, "copyToDictionary");
		ParameterExpression parameterExpression2 = Expression.Parameter(type, "item");
		ParameterExpression parameterExpression3 = Expression.Parameter(type2, "item");
		Expression access2 = CreateConvertExpression(type, parameterExpression2);
		Expression arg = InitializeFieldAccess(access2);
		Expression access3 = CreateConvertExpression(type2, parameterExpression3);
		Expression arg2 = InitializeFieldAccess(access3);
		MethodInfo method = type3.GetMethod("Add", new Type[2] { type, type2 });
		Expression body = Expression.Call(parameterExpression, method, arg, arg2);
		Type delegateType = genericDictionaryCopyType.MakeGenericType(type, type2);
		Delegate value = Expression.Lambda(delegateType, body, parameterExpression, parameterExpression2, parameterExpression3).Compile();
		Expression expression2 = Expression.Constant(value);
		return Expression.Call(typeof(OperatorMethodGenerator), "CopyIDictionaryToDictionary", new Type[2] { type, type2 }, access, expression, expression2);
	}

	private static Expression DuplicateTuple(Expression access)
	{
		Type type = access.Type;
		SortedDictionary<TupleAttribute, PropertyInfo> sortedDictionary = new SortedDictionary<TupleAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<TupleAttribute>(type, (IDictionary<TupleAttribute, PropertyInfo>)sortedDictionary);
		try
		{
			TupleAttribute.CheckLegalProperties(type, sortedDictionary);
		}
		catch (ArgumentException innerException)
		{
			MemberExpression memberExpression = access as MemberExpression;
			throw new ArgumentException("Caught exception while sanity checking tuple properties " + ((memberExpression != null) ? string.Concat(memberExpression.Member.ReflectedType, " had ", memberExpression.Member.Name, " tagged as parameter; not allowed") : string.Empty), innerException);
		}
		List<MemberAssignment> list = new List<MemberAssignment>(sortedDictionary.Count);
		foreach (PropertyInfo value in sortedDictionary.Values)
		{
			BindProperty(value, list, access);
		}
		return Expression.MemberInit(Expression.New(type), list.ToArray());
	}

	internal static NamedPlugIn DoDuplicateNamedPlugInInstance(NamedPlugIn obj)
	{
		if (obj == null)
		{
			return null;
		}
		lock (cacheLock)
		{
			Type type = obj.GetType();
			if (DIPC.ContainsKey(type))
			{
				return DIPC[type](obj);
			}
			Func<NamedPlugIn, NamedPlugIn> func = CreateMakeDuplicate<NamedPlugIn>(type);
			DIPC[type] = func;
			return func(obj);
		}
	}

	internal static IList DoDuplicateList(IList input)
	{
		return new ArrayList(input);
	}

	internal static List<T> CopyIEnumerableToList<T>(IEnumerable<T> from, List<T> to, ListCopy<T> action)
	{
		foreach (T item in from)
		{
			action(to, item);
		}
		return to;
	}

	internal static Dictionary<TKey, TValue> CopyIDictionaryToDictionary<TKey, TValue>(IDictionary<TKey, TValue> from, Dictionary<TKey, TValue> to, DictionaryCopy<TKey, TValue> action)
	{
		foreach (KeyValuePair<TKey, TValue> item in from)
		{
			action(to, item.Key, item.Value);
		}
		return to;
	}

	private static Expression CreateParameterToStringExpression(ParameterExpression instanceParam, Expression buffer, Type instanceType)
	{
		Expression instance = Expression.TypeAs(instanceParam, instanceType);
		buffer = NamedPlugInToString(buffer, instance);
		return buffer;
	}

	private static Expression NamedPlugInToString(Expression buffer, Expression instance)
	{
		Dictionary<PropertyAttribute, PropertyInfo> dictionary = new Dictionary<PropertyAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<PropertyAttribute>(instance.Type, (IDictionary<PropertyAttribute, PropertyInfo>)dictionary);
		FilterNonGettableProperties(dictionary);
		bool first = true;
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in dictionary)
		{
			first = GetFirst(first, ref buffer);
			buffer = AppendParameter(buffer, item.Key.ToString(), item.Value, instance);
		}
		return buffer;
	}

	private static void FilterNonGettableProperties(IDictionary<PropertyAttribute, PropertyInfo> named)
	{
		IList<PropertyAttribute> list = new List<PropertyAttribute>();
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in named)
		{
			PropertyInfo value = item.Value;
			if (!value.CanRead)
			{
				list.Add(item.Key);
			}
		}
		foreach (PropertyAttribute item2 in list)
		{
			named.Remove(item2);
		}
	}

	private static void FilterNonSettableProperties(IDictionary<PropertyAttribute, PropertyInfo> named)
	{
		IList<PropertyAttribute> list = new List<PropertyAttribute>();
		foreach (KeyValuePair<PropertyAttribute, PropertyInfo> item in named)
		{
			PropertyInfo value = item.Value;
			if (!value.CanWrite)
			{
				list.Add(item.Key);
			}
		}
		foreach (PropertyAttribute item2 in list)
		{
			named.Remove(item2);
		}
	}

	private static bool GetFirst(bool first, ref Expression buffer)
	{
		if (!first)
		{
			buffer = Expression.Call(buffer, append, sep);
		}
		return false;
	}

	private static Expression AppendParameter(Expression buffer, string header, MemberInfo member, Expression instanceParam)
	{
		Expression access = Expression.MakeMemberAccess(instanceParam, member);
		Expression expression = Expression.Constant(header);
		buffer = Expression.Call(buffer, append, expression);
		buffer = AppendParameterValue(buffer, access);
		return buffer;
	}

	private static Expression AppendParameterValue(Expression buffer, Expression access)
	{
		if (OperatorPropertyUtils.IsGenericListType(access.Type))
		{
			buffer = AppendList(buffer, access);
		}
		else if (OperatorPropertyUtils.IsDictionaryType(access.Type))
		{
			buffer = AppendMap(buffer, access);
		}
		else if (OperatorPropertyUtils.IsNonGenericListType(access.Type))
		{
			buffer = AppendTupleList(buffer, access);
		}
		else if (OperatorPropertyUtils.IsNamedPlugInType(access.Type))
		{
			buffer = AppendIParameterized(buffer, access);
		}
		else if (OperatorPropertyUtils.IsNullableType(access.Type))
		{
			buffer = AppendNullable(buffer, access);
		}
		else if (OperatorPropertyUtils.IsEnumType(access.Type))
		{
			buffer = AppendEnum(buffer, access);
		}
		else if (access.Type == typeof(double))
		{
			access = Expression.Call(access, doubleToString, culture);
			buffer = Expression.Call(buffer, append, access);
		}
		else if (access.Type == typeof(float))
		{
			access = Expression.Call(access, floatToString, culture);
			buffer = Expression.Call(buffer, append, access);
		}
		else if (access.Type == typeof(string))
		{
			buffer = AppendString(buffer, access);
		}
		else if (access.Type == typeof(char))
		{
			buffer = AppendString(buffer, Expression.Call(access, tostring));
		}
		else if (access.Type == typeof(long))
		{
			access = Expression.Call(access, tostring);
			buffer = Expression.Call(buffer, append, access);
			buffer = Expression.Call(buffer, appendChar, longSuffix);
		}
		else if (access.Type == typeof(int) || access.Type == typeof(bool) || access.Type == typeof(DateTime))
		{
			access = Expression.Call(access, tostring);
			buffer = Expression.Call(buffer, append, access);
		}
		else
		{
			buffer = ((!(access.Type == typeof(object)) && !OperatorPropertyUtils.IsIdentifierType(access.Type) && !OperatorPropertyUtils.IsExpressionType(access.Type)) ? AppendTuple(buffer, access) : AppendObject(access, buffer));
		}
		return buffer;
	}

	private static Expression AppendObject(Expression access, Expression buffer)
	{
		BinaryExpression test = Expression.Equal(access, Expression.Constant(null));
		access = ConvertToObjectArrayExpression(access);
		Expression[] arguments = new Expression[3] { culture, format, access };
		return Expression.Condition(test, Expression.Call(buffer, append, nullString), Expression.Call(buffer, appendObject, arguments));
	}

	private static Expression AppendString(Expression buffer, Expression access)
	{
		return Expression.Call(appendString, buffer, access);
	}

	private static Expression AppendMap(Expression buffer, Expression access)
	{
		Type[] genericArguments = access.Type.GetGenericArguments();
		if (genericArguments.Length != 2)
		{
			throw new ArgumentException("Dictionaries must be generic!");
		}
		Type convertToType = genericArguments[0];
		Type convertToType2 = genericArguments[1];
		ParameterExpression parameterExpression = Expression.Parameter(typeof(StringBuilder), "buffer");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(IDictionaryEnumerator), "item");
		MethodInfo getMethod = parameterExpression2.Type.GetProperty("Key").GetGetMethod();
		MethodInfo getMethod2 = parameterExpression2.Type.GetProperty("Value").GetGetMethod();
		Expression expressionToConvert = Expression.Call(parameterExpression2, getMethod);
		Expression expressionToConvert2 = Expression.Call(parameterExpression2, getMethod2);
		Expression access2 = CreateConvertExpression(convertToType, expressionToConvert);
		Expression access3 = CreateConvertExpression(convertToType2, expressionToConvert2);
		Expression instance = AppendParameterValue(parameterExpression, access2);
		Expression buffer2 = Expression.Call(instance, append, equalsExpression);
		Expression body = AppendParameterValue(buffer2, access3);
		Action<StringBuilder, IDictionaryEnumerator> value = Expression.Lambda<Action<StringBuilder, IDictionaryEnumerator>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
		Expression arg = Expression.TypeAs(access, typeof(IDictionary));
		Expression arg2 = Expression.Constant(value);
		return Expression.Call(concatenateIDictionaryToString, buffer, arg, arg2);
	}

	private static Expression AppendList(Expression buffer, Expression access)
	{
		Type convertToType = access.Type.GetGenericArguments()[0];
		ParameterExpression parameterExpression = Expression.Parameter(typeof(StringBuilder), "buffer");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(IEnumerator), "item");
		MethodInfo getMethod = parameterExpression2.Type.GetProperty("Current").GetGetMethod();
		Expression expressionToConvert = Expression.Call(parameterExpression2, getMethod);
		Expression access2 = CreateConvertExpression(convertToType, expressionToConvert);
		Expression body = AppendParameterValue(parameterExpression, access2);
		Action<StringBuilder, IEnumerator> value = Expression.Lambda<Action<StringBuilder, IEnumerator>>(body, new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
		Expression arg = Expression.TypeAs(access, typeof(IEnumerable));
		Expression arg2 = Expression.Constant(value);
		return Expression.Call(concatenateIEnumerableToString, buffer, arg, arg2);
	}

	private static Expression AppendIParameterized(Expression buffer, Expression access)
	{
		Expression expression = Expression.Call(iparameterizedInstanceToString, access);
		return Expression.Call(buffer, append, expression);
	}

	private static Expression AppendNullable(Expression buffer, Expression access)
	{
		MethodInfo getMethod = access.Type.GetProperty("HasValue").GetGetMethod();
		MethodInfo getMethod2 = access.Type.GetProperty("Value").GetGetMethod();
		Expression test = Expression.Call(access, getMethod);
		Expression access2 = Expression.Call(access, getMethod2);
		return Expression.Call(buffer, append, Expression.Condition(test, Expression.Call(AppendParameterValue(Expression.New(typeof(StringBuilder)), access2), tostring), nullString));
	}

	private static Expression AppendTuple(Expression buffer, Expression access)
	{
		Type type = access.Type;
		SortedDictionary<TupleAttribute, PropertyInfo> sortedDictionary = new SortedDictionary<TupleAttribute, PropertyInfo>();
		AttributeUtils.GetAttributedProperties<TupleAttribute>(type, (IDictionary<TupleAttribute, PropertyInfo>)sortedDictionary);
		try
		{
			TupleAttribute.CheckLegalProperties(type, sortedDictionary);
		}
		catch (ArgumentException innerException)
		{
			MemberExpression memberExpression = access as MemberExpression;
			throw new ArgumentException("Caught exception while sanity checking tuple properties " + ((memberExpression != null) ? string.Concat(memberExpression.Member.ReflectedType, " had ", memberExpression.Member.Name, " tagged as parameter; not allowed") : string.Empty), innerException);
		}
		Expression expression = Expression.Call(buffer, append, tuplePrefix);
		SortedDictionary<TupleAttribute, PropertyInfo>.Enumerator enumerator = sortedDictionary.GetEnumerator();
		if (enumerator.MoveNext())
		{
			Expression access2 = Expression.MakeMemberAccess(access, enumerator.Current.Value);
			expression = AppendParameterValue(expression, access2);
			while (enumerator.MoveNext())
			{
				expression = Expression.Call(expression, append, sep);
				access2 = Expression.MakeMemberAccess(access, enumerator.Current.Value);
				expression = AppendParameterValue(expression, access2);
			}
		}
		expression = Expression.Call(expression, append, tuplePostfix);
		Expression test = Expression.Equal(access, nullExpression);
		Expression ifTrue = Expression.Call(buffer, append, nullString);
		buffer = Expression.Condition(test, ifTrue, expression);
		return buffer;
	}

	private static Expression AppendTupleList(Expression buffer, Expression access)
	{
		return Expression.Call(null, listToString, buffer, access, tuplePrefix, tuplePostfix);
	}

	private static Expression AppendEnum(Expression buffer, Expression access)
	{
		return AppendString(buffer, Expression.Call(access, tostring));
	}

	internal static string NamedPlugInInstanceToString(NamedPlugIn obj)
	{
		if (obj == null)
		{
			return "Null";
		}
		lock (cacheLock)
		{
			Type type = obj.GetType();
			if (PTSC.ContainsKey(type))
			{
				return PTSC[type](obj);
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(NamedPlugInAttribute), inherit: false);
			if (customAttributes == null || customAttributes.Length <= 0 || !(customAttributes[0] is NamedPlugInAttribute namedPlugInAttribute))
			{
				throw new ArgumentException(type.FullName + " wasn't tagged with " + typeof(NamedPlugInAttribute).FullName + ", unable to find its name!");
			}
			Expression instance = Expression.New(typeof(StringBuilder));
			instance = Expression.Call(instance, append, Expression.Constant(namedPlugInAttribute.Name));
			instance = Expression.Call(instance, append, Expression.Constant("("));
			ParameterExpression parameterExpression = Expression.Parameter(typeof(NamedPlugIn), "instance");
			instance = CreateParameterToStringExpression(parameterExpression, instance, type);
			instance = Expression.Call(instance, append, Expression.Constant(")"));
			Expression body = Expression.Call(instance, tostring);
			Func<NamedPlugIn, string> func = Expression.Lambda<Func<NamedPlugIn, string>>(body, new ParameterExpression[1] { parameterExpression }).Compile();
			PTSC[type] = func;
			return func(obj);
		}
	}

	internal static StringBuilder ConcatenateIEnumerableToString(StringBuilder buffer, IEnumerable enumerable, Action<StringBuilder, IEnumerator> action)
	{
		if (enumerable == null)
		{
			return buffer.Append("Null");
		}
		buffer.Append("[");
		IEnumerator enumerator = enumerable.GetEnumerator();
		if (enumerator.MoveNext())
		{
			action(buffer, enumerator);
			while (enumerator.MoveNext())
			{
				buffer.Append(",");
				action(buffer, enumerator);
			}
		}
		buffer.Append("]");
		return buffer;
	}

	internal static StringBuilder ConcatenateIDictionaryToString(StringBuilder buffer, IDictionary enumerable, Action<StringBuilder, IDictionaryEnumerator> action)
	{
		if (enumerable == null)
		{
			return buffer.Append("Null");
		}
		buffer.Append("{");
		IDictionaryEnumerator enumerator = enumerable.GetEnumerator();
		if (enumerator.MoveNext())
		{
			action(buffer, enumerator);
			while (enumerator.MoveNext())
			{
				buffer.Append(",");
				action(buffer, enumerator);
			}
		}
		buffer.Append("}");
		return buffer;
	}

	private static Expression ConvertToObjectArrayExpression(Expression access)
	{
		return Expression.Call(objectToObjectArray, access);
	}

	internal static object[] ObjectToObjectArray(object o)
	{
		return new object[1] { o };
	}

	internal static StringBuilder ListToString(StringBuilder sb, IList list, string prefixCharacter, string postfixCharacter)
	{
		if (list == null)
		{
			return sb.Append("Null");
		}
		sb.Append(prefixCharacter);
		if (list.Count != 0)
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { GetToAppend(list[0]) });
			for (int i = 1; i < list.Count; i++)
			{
				sb.Append(",").AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { GetToAppend(list[i]) });
			}
		}
		sb.Append(postfixCharacter);
		return sb;
	}

	private static object GetToAppend(object item)
	{
		if (!(item is string text))
		{
			return item;
		}
		return "\"" + text + "\"";
	}

	internal static StringBuilder StringBuilderAppendString(StringBuilder sb, string s)
	{
		if (s != null)
		{
			return sb.Append("\"").Append(escapeHandler.Escape(s).Replace("'", "\\'")).Append("\"");
		}
		return sb.Append("Null");
	}

	private static Expression CreateConvertExpression(Type convertToType, Expression expressionToConvert)
	{
		if (!convertToType.IsValueType)
		{
			return Expression.TypeAs(expressionToConvert, convertToType);
		}
		return Expression.Convert(expressionToConvert, convertToType);
	}
}
