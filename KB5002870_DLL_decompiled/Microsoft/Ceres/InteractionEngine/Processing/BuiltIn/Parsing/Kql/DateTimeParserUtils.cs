using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

internal class DateTimeParserUtils
{
	private static readonly Type DateTimeResultType = Type.GetType("System.DateTimeResult", throwOnError: true);

	private static readonly MethodInfo DateTimeResultInitMethod = GetMethod(BindingFlags.Instance, DateTimeResultType, "Init");

	private static readonly Type DateTimeParseType = Type.GetType("System.DateTimeParse", throwOnError: true);

	private static readonly MethodInfo TryParseMethod = GetMethod(BindingFlags.Static, DateTimeParseType, "TryParse", typeof(string), typeof(DateTimeFormatInfo), typeof(DateTimeStyles), DateTimeResultType.MakeByRefType());

	private static readonly FieldInfo DayField = GetField(DateTimeResultType, "Day");

	private static readonly FieldInfo MonthField = GetField(DateTimeResultType, "Month");

	private static readonly FieldInfo YearField = GetField(DateTimeResultType, "Year");

	private static readonly FieldInfo FlagsField = GetField(DateTimeResultType, "flags");

	private static readonly int HaveTimeOrHourFlags = GetParseFlagsValue("HaveTime") | GetParseFlagsValue("HaveHour");

	private static readonly FieldInfo ParsedDateField = GetField(DateTimeResultType, "parsedDate");

	private static FieldInfo GetField(IReflect type, string fieldName)
	{
		FieldInfo field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null)
		{
			throw new ArgumentException("No field named " + fieldName + " in type " + type);
		}
		return field;
	}

	private static MethodInfo GetMethod(BindingFlags bindingsFlags, IReflect type, string name, params Type[] parameterTypes)
	{
		MethodInfo method = type.GetMethod(name, BindingFlags.NonPublic | bindingsFlags, null, parameterTypes, null);
		if (method == null)
		{
			throw new ArgumentException("No such method " + name + " with arguments " + string.Join(", ", (IEnumerable<Type>)parameterTypes));
		}
		return method;
	}

	public static bool TryParseDateTime(string dateToParse, CultureInfo culture, out DateTime parsedDateTime, out bool timeOfDayPresent)
	{
		object obj = Activator.CreateInstance(DateTimeResultType);
		DateTimeResultInitMethod.Invoke(obj, new object[0]);
		object[] array = new object[4]
		{
			dateToParse,
			DateTimeFormatInfo.GetInstance(culture),
			DateTimeStyles.None,
			obj
		};
		if (!(bool)TryParseMethod.Invoke(DateTimeParseType, array))
		{
			parsedDateTime = DateTime.MinValue;
			timeOfDayPresent = false;
			return false;
		}
		obj = array[array.Length - 1];
		parsedDateTime = (DateTime)ParsedDateField.GetValue(obj);
		if ((int)YearField.GetValue(obj) == -1 && (int)MonthField.GetValue(obj) == -1 && (int)DayField.GetValue(obj) == -1)
		{
			timeOfDayPresent = true;
			return true;
		}
		int num = (int)FlagsField.GetValue(obj);
		timeOfDayPresent = (num & HaveTimeOrHourFlags) != 0;
		return true;
	}

	private static int GetParseFlagsValue(string name)
	{
		Type type = Type.GetType("System.ParseFlags", throwOnError: true);
		object value = Enum.Parse(type, name);
		object obj = Convert.ChangeType(value, Enum.GetUnderlyingType(type));
		return (int)obj;
	}
}
