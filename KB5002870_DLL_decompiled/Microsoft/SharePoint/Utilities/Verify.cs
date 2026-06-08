using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class Verify
{
	private static string ErrorEnumTypeValueOutOfRange = "Specified value '{0}' for '{1}' does not exist in the enumeration.";

	private static string ErrorArgumentIsNullOrEmpty = "Specified value for '{0}' is invalid ('{1}')";

	private static string ErrorArgumentOutOfRange = "Specified value '{0}' for '{1}' lies outside of expected range [{2},{3}]";

	private static string ErrorMustSpecifyExceptionType = "Must specify an exception type! Your type is: {0}";

	[DebuggerHidden]
	private static void DoFailTag(uint tag, ULSCat category, Type type, string format, params object[] args)
	{
		string text = ((args == null) ? format : string.Format(CultureInfo.CurrentCulture, format, args));
		if (null != type)
		{
			if (type.IsSubclassOf(typeof(Exception)))
			{
				Exception exception = (Exception)Activator.CreateInstance(type, text);
				throw SPUserCodeTracing.TraceExceptionTag(tag, category, exception, null);
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, ErrorMustSpecifyExceptionType, new object[1] { type.ToString() }));
		}
	}

	[DebuggerHidden]
	private static void DoTestTag(uint tag, ULSCat category, bool expression, Type type, string format, params object[] args)
	{
		if (!expression)
		{
			DoFailTag(tag, category, type, format, args);
		}
	}

	[DebuggerHidden]
	public static void FailTag(uint tag, ULSCat category, Type type, string format, params object[] args)
	{
		DoFailTag(tag, category, type, format, args);
	}

	[DebuggerHidden]
	public static void NotEmptyTag(uint tag, ULSCat category, string obj, Type type, string format, params object[] args)
	{
		DoTestTag(tag, category, !string.IsNullOrEmpty(obj), type, format, args);
	}

	[DebuggerHidden]
	public static void NotEmptyTag(uint tag, ULSCat category, string obj, string format, params object[] args)
	{
		NotEmptyTag(tag, category, obj, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void NotEmptyTag(uint tag, ULSCat category, Guid obj, Type type, string format, params object[] args)
	{
		DoTestTag(tag, category, Guid.Empty != obj, type, format, args);
	}

	[DebuggerHidden]
	public static void NotEmptyTag(uint tag, ULSCat category, Guid obj, string format, params object[] args)
	{
		NotEmptyTag(tag, category, obj, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void NotEmptyTag(uint tag, ULSCat category, ICollection obj, Type type, string format, params object[] args)
	{
		DoTestTag(tag, category, obj != null && obj.Count > 0, type, format, args);
	}

	[DebuggerHidden]
	public static void NotEmptyTag(uint tag, ULSCat category, ICollection obj, string format, params object[] args)
	{
		NotEmptyTag(tag, category, obj, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void NotNullTag(uint tag, ULSCat category, object obj, Type type, string format, params object[] args)
	{
		DoTestTag(tag, category, null != obj, type, format, args);
	}

	[DebuggerHidden]
	public static void NotNullTag(uint tag, ULSCat category, object obj, string format, params object[] args)
	{
		NotNullTag(tag, category, obj, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void AreEqualTag<T>(uint tag, ULSCat category, T p1, T p2, Type type, string format, params object[] args)
	{
		DoTestTag(tag, category, p1?.Equals(p2) ?? false, type, format, args);
	}

	[DebuggerHidden]
	public static void AreEqualTag<T>(uint tag, ULSCat category, T p1, T p2, string format, params object[] args)
	{
		AreEqualTag(tag, category, p1, p2, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void IsTrueTag(uint tag, ULSCat category, bool expression, Type type, string format, params object[] args)
	{
		DoTestTag(tag, category, expression, type, format, args);
	}

	[DebuggerHidden]
	public static void IsTrueTag(uint tag, ULSCat category, bool expression, string format, params object[] args)
	{
		IsTrueTag(tag, category, expression, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void IsFalseTag(uint tag, ULSCat category, bool expression, Type type, string format, params object[] args)
	{
		IsTrueTag(tag, category, !expression, type, format, args);
	}

	[DebuggerHidden]
	public static void IsFalseTag(uint tag, ULSCat category, bool expression, string format, params object[] args)
	{
		IsTrueTag(tag, category, !expression, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void IsTypeTag(uint tag, ULSCat category, Type type, object instance, Type exceptionType, string format, params object[] args)
	{
		DoTestTag(tag, category, null != type && type.IsInstanceOfType(instance), exceptionType, format, args);
	}

	[DebuggerHidden]
	public static void IsTypeTag(uint tag, ULSCat category, Type type, object instance, string format, params object[] args)
	{
		IsTypeTag(tag, category, type, instance, typeof(InvalidOperationException), format, args);
	}

	[DebuggerHidden]
	public static void IsValidEnumTypeTag<TType>(string fieldName, TType value, uint tag, ULSCat category)
	{
		DoTestTag(tag, category, EnumUtilities.IsValidEnumType(value), typeof(ArgumentOutOfRangeException), ErrorEnumTypeValueOutOfRange, value, fieldName);
	}

	[DebuggerHidden]
	public static void IsWithinRangeTag<T>(uint tag, ULSCat category, T value, T minValue, T maxValue) where T : IComparable
	{
		int expression;
		if (value != null)
		{
			object obj = minValue;
			if (value.CompareTo(obj) >= 0)
			{
				object obj2 = maxValue;
				expression = ((value.CompareTo(obj2) <= 0) ? 1 : 0);
				goto IL_003d;
			}
		}
		expression = 0;
		goto IL_003d;
		IL_003d:
		DoTestTag(tag, category, (byte)expression != 0, typeof(ArgumentOutOfRangeException), ErrorArgumentOutOfRange, value, "value", minValue, maxValue);
	}

	[DebuggerHidden]
	public static void ArgumentNotNullTag(uint tag, ULSCat category, object parameterValue, string parameterName)
	{
		NotNullTag(tag, category, parameterValue, typeof(ArgumentNullException), ErrorArgumentIsNullOrEmpty, parameterName, parameterValue);
	}

	[DebuggerHidden]
	public static void ArgumentNotEmptyTag(uint tag, ULSCat category, string parameterValue, string parameterName)
	{
		DoTestTag(tag, category, !string.IsNullOrEmpty(parameterValue), typeof(ArgumentNullException), ErrorArgumentIsNullOrEmpty, parameterName, parameterValue);
	}

	[DebuggerHidden]
	public static void ArgumentNotEmptyTag(uint tag, ULSCat category, Array parameterValue, string parameterName)
	{
		DoTestTag(tag, category, parameterValue != null && 0 < parameterValue.Length, typeof(ArgumentNullException), ErrorArgumentIsNullOrEmpty, parameterName, parameterValue);
	}

	[DebuggerHidden]
	public static void ArgumentNotEmptyTag(uint tag, ULSCat category, Guid parameterValue, string parameterName)
	{
		DoTestTag(tag, category, parameterValue != Guid.Empty, typeof(ArgumentNullException), ErrorArgumentIsNullOrEmpty, parameterName, parameterValue);
	}

	[DebuggerHidden]
	public static void ArgumentWithinRangeTag<T>(uint tag, ULSCat category, T parameterValue, string parameterName, T minValue, T maxValue) where T : IComparable
	{
		int expression;
		if (parameterValue != null)
		{
			object obj = minValue;
			if (parameterValue.CompareTo(obj) >= 0)
			{
				object obj2 = maxValue;
				expression = ((parameterValue.CompareTo(obj2) <= 0) ? 1 : 0);
				goto IL_003e;
			}
		}
		expression = 0;
		goto IL_003e;
		IL_003e:
		DoTestTag(tag, category, (byte)expression != 0, typeof(ArgumentOutOfRangeException), ErrorArgumentOutOfRange, parameterValue, parameterName, minValue, maxValue);
	}
}
