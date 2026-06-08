using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.OData.Edm;

namespace System.Web.OData.Query.Expressions;

internal class ClrCanonicalFunctions
{
	internal const string StartswithFunctionName = "startswith";

	internal const string EndswithFunctionName = "endswith";

	internal const string ContainsFunctionName = "contains";

	internal const string SubstringFunctionName = "substring";

	internal const string LengthFunctionName = "length";

	internal const string IndexofFunctionName = "indexof";

	internal const string TolowerFunctionName = "tolower";

	internal const string ToupperFunctionName = "toupper";

	internal const string TrimFunctionName = "trim";

	internal const string ConcatFunctionName = "concat";

	internal const string YearFunctionName = "year";

	internal const string MonthFunctionName = "month";

	internal const string DayFunctionName = "day";

	internal const string HourFunctionName = "hour";

	internal const string MinuteFunctionName = "minute";

	internal const string SecondFunctionName = "second";

	internal const string MillisecondFunctionName = "millisecond";

	internal const string FractionalSecondsFunctionName = "fractionalseconds";

	internal const string RoundFunctionName = "round";

	internal const string FloorFunctionName = "floor";

	internal const string CeilingFunctionName = "ceiling";

	internal const string CastFunctionName = "cast";

	internal const string IsofFunctionName = "isof";

	internal const string DateFunctionName = "date";

	internal const string TimeFunctionName = "time";

	private static string _defaultString;

	private static Enum _defaultEnum;

	public static readonly MethodInfo StartsWith;

	public static readonly MethodInfo EndsWith;

	public static readonly MethodInfo Contains;

	public static readonly MethodInfo SubstringStart;

	public static readonly MethodInfo SubstringStartAndLength;

	public static readonly MethodInfo SubstringStartNoThrow;

	public static readonly MethodInfo SubstringStartAndLengthNoThrow;

	public static readonly MethodInfo IndexOf;

	public static readonly MethodInfo ToLower;

	public static readonly MethodInfo ToUpper;

	public static readonly MethodInfo Trim;

	public static readonly MethodInfo Concat;

	public static readonly MethodInfo CeilingOfDouble;

	public static readonly MethodInfo RoundOfDouble;

	public static readonly MethodInfo FloorOfDouble;

	public static readonly MethodInfo CeilingOfDecimal;

	public static readonly MethodInfo RoundOfDecimal;

	public static readonly MethodInfo FloorOfDecimal;

	public static readonly MethodInfo HasFlag;

	public static readonly Dictionary<string, PropertyInfo> DateProperties;

	public static readonly Dictionary<string, PropertyInfo> DateTimeProperties;

	public static readonly Dictionary<string, PropertyInfo> DateTimeOffsetProperties;

	public static readonly Dictionary<string, PropertyInfo> TimeOfDayProperties;

	public static readonly Dictionary<string, PropertyInfo> TimeSpanProperties;

	public static readonly PropertyInfo Length;

	public static readonly PropertyInfo DateTimeKindPropertyInfo;

	public static readonly MethodInfo ToUniversalTimeDateTime;

	public static readonly MethodInfo ToUniversalTimeDateTimeOffset;

	public static readonly MethodInfo ToOffsetFunction;

	public static readonly MethodInfo GetUtcOffset;

	static ClrCanonicalFunctions()
	{
		_defaultString = null;
		_defaultEnum = null;
		DateProperties = new KeyValuePair<string, PropertyInfo>[3]
		{
			new KeyValuePair<string, PropertyInfo>("year", typeof(Date).GetProperty("Year")),
			new KeyValuePair<string, PropertyInfo>("month", typeof(Date).GetProperty("Month")),
			new KeyValuePair<string, PropertyInfo>("day", typeof(Date).GetProperty("Day"))
		}.ToDictionary((KeyValuePair<string, PropertyInfo> kvp) => kvp.Key, (KeyValuePair<string, PropertyInfo> kvp) => kvp.Value);
		DateTimeProperties = new KeyValuePair<string, PropertyInfo>[7]
		{
			new KeyValuePair<string, PropertyInfo>("year", typeof(DateTime).GetProperty("Year")),
			new KeyValuePair<string, PropertyInfo>("month", typeof(DateTime).GetProperty("Month")),
			new KeyValuePair<string, PropertyInfo>("day", typeof(DateTime).GetProperty("Day")),
			new KeyValuePair<string, PropertyInfo>("hour", typeof(DateTime).GetProperty("Hour")),
			new KeyValuePair<string, PropertyInfo>("minute", typeof(DateTime).GetProperty("Minute")),
			new KeyValuePair<string, PropertyInfo>("second", typeof(DateTime).GetProperty("Second")),
			new KeyValuePair<string, PropertyInfo>("millisecond", typeof(DateTime).GetProperty("Millisecond"))
		}.ToDictionary((KeyValuePair<string, PropertyInfo> kvp) => kvp.Key, (KeyValuePair<string, PropertyInfo> kvp) => kvp.Value);
		DateTimeOffsetProperties = new KeyValuePair<string, PropertyInfo>[7]
		{
			new KeyValuePair<string, PropertyInfo>("year", typeof(DateTimeOffset).GetProperty("Year")),
			new KeyValuePair<string, PropertyInfo>("month", typeof(DateTimeOffset).GetProperty("Month")),
			new KeyValuePair<string, PropertyInfo>("day", typeof(DateTimeOffset).GetProperty("Day")),
			new KeyValuePair<string, PropertyInfo>("hour", typeof(DateTimeOffset).GetProperty("Hour")),
			new KeyValuePair<string, PropertyInfo>("minute", typeof(DateTimeOffset).GetProperty("Minute")),
			new KeyValuePair<string, PropertyInfo>("second", typeof(DateTimeOffset).GetProperty("Second")),
			new KeyValuePair<string, PropertyInfo>("millisecond", typeof(DateTimeOffset).GetProperty("Millisecond"))
		}.ToDictionary((KeyValuePair<string, PropertyInfo> kvp) => kvp.Key, (KeyValuePair<string, PropertyInfo> kvp) => kvp.Value);
		TimeOfDayProperties = new KeyValuePair<string, PropertyInfo>[4]
		{
			new KeyValuePair<string, PropertyInfo>("hour", typeof(TimeOfDay).GetProperty("Hours")),
			new KeyValuePair<string, PropertyInfo>("minute", typeof(TimeOfDay).GetProperty("Minutes")),
			new KeyValuePair<string, PropertyInfo>("second", typeof(TimeOfDay).GetProperty("Seconds")),
			new KeyValuePair<string, PropertyInfo>("millisecond", typeof(TimeOfDay).GetProperty("Milliseconds"))
		}.ToDictionary((KeyValuePair<string, PropertyInfo> kvp) => kvp.Key, (KeyValuePair<string, PropertyInfo> kvp) => kvp.Value);
		TimeSpanProperties = new KeyValuePair<string, PropertyInfo>[4]
		{
			new KeyValuePair<string, PropertyInfo>("hour", typeof(TimeSpan).GetProperty("Hours")),
			new KeyValuePair<string, PropertyInfo>("minute", typeof(TimeSpan).GetProperty("Minutes")),
			new KeyValuePair<string, PropertyInfo>("second", typeof(TimeSpan).GetProperty("Seconds")),
			new KeyValuePair<string, PropertyInfo>("millisecond", typeof(TimeSpan).GetProperty("Milliseconds"))
		}.ToDictionary((KeyValuePair<string, PropertyInfo> kvp) => kvp.Key, (KeyValuePair<string, PropertyInfo> kvp) => kvp.Value);
		Length = typeof(string).GetProperty("Length");
		DateTimeKindPropertyInfo = typeof(DateTime).GetProperty("Kind");
		ToUniversalTimeDateTime = typeof(DateTime).GetMethod("ToUniversalTime", BindingFlags.Instance | BindingFlags.Public);
		ToUniversalTimeDateTimeOffset = typeof(DateTimeOffset).GetMethod("ToUniversalTime", BindingFlags.Instance | BindingFlags.Public);
		ToOffsetFunction = typeof(DateTimeOffset).GetMethod("ToOffset", BindingFlags.Instance | BindingFlags.Public);
		GetUtcOffset = typeof(TimeZoneInfo).GetMethod("GetUtcOffset", new Type[1] { typeof(DateTime) });
		StartsWith = MethodOf((object _) => _defaultString.StartsWith(null));
		EndsWith = MethodOf((object _) => _defaultString.EndsWith(null));
		IndexOf = MethodOf((object _) => _defaultString.IndexOf(null));
		SubstringStart = MethodOf((object _) => _defaultString.Substring(0));
		SubstringStartAndLength = MethodOf((object _) => _defaultString.Substring(0, 0));
		SubstringStartNoThrow = MethodOf((object _) => ClrSafeFunctions.SubstringStart(null, 0));
		SubstringStartAndLengthNoThrow = MethodOf((object _) => ClrSafeFunctions.SubstringStartAndLength(null, 0, 0));
		Contains = MethodOf((object _) => _defaultString.Contains(null));
		ToLower = MethodOf((object _) => _defaultString.ToLower());
		ToUpper = MethodOf((object _) => _defaultString.ToUpper());
		Trim = MethodOf((object _) => _defaultString.Trim());
		Concat = MethodOf((object _) => string.Concat(null, null));
		CeilingOfDecimal = MethodOf((object _) => Math.Ceiling(0m));
		RoundOfDecimal = MethodOf((object _) => Math.Round(0m));
		FloorOfDecimal = MethodOf((object _) => Math.Floor(0m));
		CeilingOfDouble = MethodOf((object _) => Math.Ceiling(0.0));
		RoundOfDouble = MethodOf((object _) => Math.Round(0.0));
		FloorOfDouble = MethodOf((object _) => Math.Floor(0.0));
		HasFlag = MethodOf((object _) => _defaultEnum.HasFlag(null));
	}

	private static MethodInfo MethodOf<TReturn>(Expression<Func<object, TReturn>> expression)
	{
		return MethodOf((Expression)expression);
	}

	private static MethodInfo MethodOf(Expression expression)
	{
		LambdaExpression lambdaExpression = expression as LambdaExpression;
		return (lambdaExpression.Body as MethodCallExpression).Method;
	}
}
