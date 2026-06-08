using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JsonUtilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class JsonUtility
{
	private const string JSON_REGEX = "({|}|\\(|\\)|\\]|\\[)";

	private const string CacheKeyPrefix = "JsGridPropertyTypeSerializationInfo";

	private static long JS_BASELINE_TICKS = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

	private static readonly string[] s_encodingReplacements;

	private static readonly Regex s_jsonEncodingRegex;

	public static long DateTicksToJsTicks(long dateTicks)
	{
		return (dateTicks - JS_BASELINE_TICKS) / 10000;
	}

	public static long JsTicksToDateTicks(long jsTicks)
	{
		return 10000 * jsTicks + JS_BASELINE_TICKS;
	}

	[Obsolete("IsValidLeftHandJsonString has been deprecated.")]
	public static bool IsValidLeftHandJsonString(string json)
	{
		return !Regex.IsMatch(json, "({|}|\\(|\\)|\\]|\\[)", RegexOptions.Multiline | RegexOptions.CultureInvariant);
	}

	public static DateTime? DeserializeDateTime(string serializedDate)
	{
		DateTime? result = null;
		if (serializedDate != null)
		{
			serializedDate = UnquoteStringInternal(serializedDate);
			if (serializedDate.StartsWith("\\/Date(", StringComparison.Ordinal))
			{
				serializedDate = serializedDate.Substring(1, serializedDate.Length - 2);
			}
			if (serializedDate.StartsWith("/Date(", StringComparison.Ordinal))
			{
				try
				{
					result = new DateTime(JsTicksToDateTicks(long.Parse(serializedDate.Substring(6, serializedDate.Length - 2 - 6))));
					return result;
				}
				catch (ArgumentOutOfRangeException)
				{
				}
				catch (FormatException)
				{
				}
			}
		}
		return result;
	}

	public static string SerializeDateTime(DateTime dt)
	{
		return "\"\\/Date(" + DateTicksToJsTicks(dt.Ticks).ToString(CultureInfo.InvariantCulture) + ")\\/\"";
	}

	[Obsolete("GetPropertiesToSerializeForType has been deprecated.")]
	public static IEnumerable<PropertyInfo> GetPropertiesToSerializeForType(Type t)
	{
		return GetPropertiesToSerializeForTypeInternal(t);
	}

	private static IEnumerable<PropertyInfo> GetPropertiesToSerializeForTypeInternal(Type t)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "{0} : {1}-{2}", new object[3] { "JsGridPropertyTypeSerializationInfo", t.Assembly, t.FullName });
		IEnumerable<PropertyInfo> enumerable = HttpRuntime.Cache[key] as IEnumerable<PropertyInfo>;
		if (enumerable == null)
		{
			enumerable = (IEnumerable<PropertyInfo>)(HttpRuntime.Cache[key] = from inf in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				where inf.CanRead && inf.GetCustomAttributes(typeof(JsonIgnore), inherit: true).Length == 0
				select inf);
		}
		return enumerable;
	}

	public static string SerializeToJsonFromProperties(Serializer s, object obj)
	{
		if (obj == null)
		{
			return null;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (PropertyInfo item in GetPropertiesToSerializeForTypeInternal(obj.GetType()))
		{
			dictionary[CanonicalizeJSName(item.Name)] = item.GetValue(obj, null);
		}
		return ((s == null) ? Serializer.Shared : s).SerializeToJson(dictionary);
	}

	public static string EncodeFunctionCall(string name, IEnumerable<string> args)
	{
		if (name == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(name.Replace(";", ";;"));
		foreach (string arg in args)
		{
			if (arg != null)
			{
				stringBuilder.Append("<;>");
				stringBuilder.Append(arg.Replace(";", ";;"));
			}
		}
		return QuoteAndJsonEncode(stringBuilder.ToString());
	}

	[Obsolete("Use QuoteAndJsonEncode instead.")]
	public static string QuoteString(string s)
	{
		return "\"" + s + "\"";
	}

	[Obsolete("UnquoteString has been deprecated.")]
	public static string UnquoteString(string s)
	{
		return UnquoteStringInternal(s);
	}

	internal static string UnquoteStringInternal(string s)
	{
		if (s != null)
		{
			if (!s.StartsWith("\"", StringComparison.Ordinal) || !s.EndsWith("\"", StringComparison.Ordinal))
			{
				return s;
			}
			return s.Substring(1, s.Length - 2);
		}
		return null;
	}

	public static string JsonEncode(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s_jsonEncodingRegex.Replace(s, (Match match) => s_encodingReplacements[(uint)match.Value[0]]);
		}
		return s;
	}

	public static string QuoteAndJsonEncode(string s)
	{
		return "\"" + JsonEncode(s) + "\"";
	}

	private static string CanonicalizeJSName(string name)
	{
		return new string(name[0], 1).ToLowerInvariant() + name.Substring(1);
	}

	static JsonUtility()
	{
		string[] array = new string[93];
		array[0] = "";
		array[8] = "\\b";
		array[9] = "\\t";
		array[10] = "\\n";
		array[11] = "\\u000b";
		array[12] = "\\f";
		array[13] = "\\r";
		array[34] = "\\\"";
		array[47] = "\\/";
		array[92] = "\\\\";
		s_encodingReplacements = array;
		s_jsonEncodingRegex = new Regex('[' + "\\\\" + '"' + '/' + '\b' + '\f' + '\n' + '\r' + '\v' + '\t' + '\0' + ']', RegexOptions.Compiled);
	}
}
