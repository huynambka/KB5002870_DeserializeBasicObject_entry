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

namespace Microsoft.SharePoint.JsonUtilities
{
	// Token: 0x02001C06 RID: 7174
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class JsonUtility
	{
		// Token: 0x06011D29 RID: 73001 RVA: 0x006E4699 File Offset: 0x006E2899
		public static long DateTicksToJsTicks(long dateTicks)
		{
			return (dateTicks - JsonUtility.JS_BASELINE_TICKS) / 10000L;
		}

		// Token: 0x06011D2A RID: 73002 RVA: 0x006E46A9 File Offset: 0x006E28A9
		public static long JsTicksToDateTicks(long jsTicks)
		{
			return 10000L * jsTicks + JsonUtility.JS_BASELINE_TICKS;
		}

		// Token: 0x06011D2B RID: 73003 RVA: 0x006E46B9 File Offset: 0x006E28B9
		[Obsolete("IsValidLeftHandJsonString has been deprecated.")]
		public static bool IsValidLeftHandJsonString(string json)
		{
			return !Regex.IsMatch(json, "({|}|\\(|\\)|\\]|\\[)", RegexOptions.Multiline | RegexOptions.CultureInvariant);
		}

		// Token: 0x06011D2C RID: 73004 RVA: 0x006E46D0 File Offset: 0x006E28D0
		public static DateTime? DeserializeDateTime(string serializedDate)
		{
			DateTime? dateTime = null;
			if (serializedDate != null)
			{
				serializedDate = JsonUtility.UnquoteStringInternal(serializedDate);
				if (serializedDate.StartsWith("\\/Date(", StringComparison.Ordinal))
				{
					serializedDate = serializedDate.Substring(1, serializedDate.Length - 2);
				}
				if (serializedDate.StartsWith("/Date(", StringComparison.Ordinal))
				{
					try
					{
						dateTime = new DateTime?(new DateTime(JsonUtility.JsTicksToDateTicks(long.Parse(serializedDate.Substring(6, serializedDate.Length - 2 - 6)))));
					}
					catch (ArgumentOutOfRangeException)
					{
					}
					catch (FormatException)
					{
					}
				}
			}
			return dateTime;
		}

		// Token: 0x06011D2D RID: 73005 RVA: 0x006E4768 File Offset: 0x006E2968
		public static string SerializeDateTime(DateTime dt)
		{
			return "\"\\/Date(" + JsonUtility.DateTicksToJsTicks(dt.Ticks).ToString(CultureInfo.InvariantCulture) + ")\\/\"";
		}

		// Token: 0x06011D2E RID: 73006 RVA: 0x006E479D File Offset: 0x006E299D
		[Obsolete("GetPropertiesToSerializeForType has been deprecated.")]
		public static IEnumerable<PropertyInfo> GetPropertiesToSerializeForType(Type t)
		{
			return JsonUtility.GetPropertiesToSerializeForTypeInternal(t);
		}

		// Token: 0x06011D2F RID: 73007 RVA: 0x006E47C8 File Offset: 0x006E29C8
		private static IEnumerable<PropertyInfo> GetPropertiesToSerializeForTypeInternal(Type t)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0} : {1}-{2}", new object[] { "JsGridPropertyTypeSerializationInfo", t.Assembly, t.FullName });
			IEnumerable<PropertyInfo> enumerable = HttpRuntime.Cache[text] as IEnumerable<PropertyInfo>;
			if (enumerable == null)
			{
				enumerable = (HttpRuntime.Cache[text] = from inf in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
					where inf.CanRead && inf.GetCustomAttributes(typeof(JsonIgnore), true).Length == 0
					select inf);
			}
			return enumerable;
		}

		// Token: 0x06011D30 RID: 73008 RVA: 0x006E4854 File Offset: 0x006E2A54
		public static string SerializeToJsonFromProperties(Serializer s, object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (PropertyInfo propertyInfo in JsonUtility.GetPropertiesToSerializeForTypeInternal(obj.GetType()))
			{
				dictionary[JsonUtility.CanonicalizeJSName(propertyInfo.Name)] = propertyInfo.GetValue(obj, null);
			}
			return ((s == null) ? Serializer.Shared : s).SerializeToJson(dictionary);
		}

		// Token: 0x06011D31 RID: 73009 RVA: 0x006E48D4 File Offset: 0x006E2AD4
		public static string EncodeFunctionCall(string name, IEnumerable<string> args)
		{
			if (name == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(name.Replace(";", ";;"));
			foreach (string text in args)
			{
				if (text != null)
				{
					stringBuilder.Append("<;>");
					stringBuilder.Append(text.Replace(";", ";;"));
				}
			}
			return JsonUtility.QuoteAndJsonEncode(stringBuilder.ToString());
		}

		// Token: 0x06011D32 RID: 73010 RVA: 0x006E4964 File Offset: 0x006E2B64
		[Obsolete("Use QuoteAndJsonEncode instead.")]
		public static string QuoteString(string s)
		{
			return "\"" + s + "\"";
		}

		// Token: 0x06011D33 RID: 73011 RVA: 0x006E4976 File Offset: 0x006E2B76
		[Obsolete("UnquoteString has been deprecated.")]
		public static string UnquoteString(string s)
		{
			return JsonUtility.UnquoteStringInternal(s);
		}

		// Token: 0x06011D34 RID: 73012 RVA: 0x006E497E File Offset: 0x006E2B7E
		internal static string UnquoteStringInternal(string s)
		{
			if (s == null)
			{
				return null;
			}
			if (!s.StartsWith("\"", StringComparison.Ordinal) || !s.EndsWith("\"", StringComparison.Ordinal))
			{
				return s;
			}
			return s.Substring(1, s.Length - 2);
		}

		// Token: 0x06011D35 RID: 73013 RVA: 0x006E49C6 File Offset: 0x006E2BC6
		public static string JsonEncode(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				return JsonUtility.s_jsonEncodingRegex.Replace(s, (Match match) => JsonUtility.s_encodingReplacements[(int)match.Value[0]]);
			}
			return s;
		}

		// Token: 0x06011D36 RID: 73014 RVA: 0x006E49FA File Offset: 0x006E2BFA
		public static string QuoteAndJsonEncode(string s)
		{
			return "\"" + JsonUtility.JsonEncode(s) + "\"";
		}

		// Token: 0x06011D37 RID: 73015 RVA: 0x006E4A11 File Offset: 0x006E2C11
		private static string CanonicalizeJSName(string name)
		{
			return new string(name[0], 1).ToLowerInvariant() + name.Substring(1);
		}

		// Token: 0x0400BA84 RID: 47748
		private const string JSON_REGEX = "({|}|\\(|\\)|\\]|\\[)";

		// Token: 0x0400BA85 RID: 47749
		private const string CacheKeyPrefix = "JsGridPropertyTypeSerializationInfo";

		// Token: 0x0400BA86 RID: 47750
		private static long JS_BASELINE_TICKS = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

		// Token: 0x0400BA87 RID: 47751
		private static readonly string[] s_encodingReplacements = new string[]
		{
			"", null, null, null, null, null, null, null, "\\b", "\\t",
			"\\n", "\\u000b", "\\f", "\\r", null, null, null, null, null, null,
			null, null, null, null, null, null, null, null, null, null,
			null, null, null, null, "\\\"", null, null, null, null, null,
			null, null, null, null, null, null, null, "\\/", null, null,
			null, null, null, null, null, null, null, null, null, null,
			null, null, null, null, null, null, null, null, null, null,
			null, null, null, null, null, null, null, null, null, null,
			null, null, null, null, null, null, null, null, null, null,
			null, null, "\\\\"
		};

		// Token: 0x0400BA88 RID: 47752
		private static readonly Regex s_jsonEncodingRegex = new Regex(string.Concat(new object[]
		{
			'[', "\\\\", '"', '/', '\b', '\f', '\n', '\r', '\v', '\t',
			'\0', ']'
		}), RegexOptions.Compiled);
	}
}
