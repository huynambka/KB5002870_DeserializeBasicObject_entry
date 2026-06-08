using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Properties;
using System.Text;
using System.Web.Http;
using Newtonsoft.Json.Linq;

namespace System.Net.Http.Formatting;

internal static class FormUrlEncodedJson
{
	private class ArrayCandidate
	{
		public int Key { get; set; }

		public string Value { get; set; }

		public ArrayCandidate(int key, string value)
		{
			Key = key;
			Value = value;
		}
	}

	private const string ApplicationFormUrlEncoded = "application/x-www-form-urlencoded";

	private const int MinDepth = 0;

	private static readonly string[] _emptyPath = new string[1] { string.Empty };

	public static JObject Parse(IEnumerable<KeyValuePair<string, string>> nameValuePairs)
	{
		return ParseInternal(nameValuePairs, int.MaxValue, throwOnError: true);
	}

	public static JObject Parse(IEnumerable<KeyValuePair<string, string>> nameValuePairs, int maxDepth)
	{
		return ParseInternal(nameValuePairs, maxDepth, throwOnError: true);
	}

	public static bool TryParse(IEnumerable<KeyValuePair<string, string>> nameValuePairs, out JObject value)
	{
		return (value = ParseInternal(nameValuePairs, int.MaxValue, throwOnError: false)) != null;
	}

	public static bool TryParse(IEnumerable<KeyValuePair<string, string>> nameValuePairs, int maxDepth, out JObject value)
	{
		return (value = ParseInternal(nameValuePairs, maxDepth, throwOnError: false)) != null;
	}

	private static JObject ParseInternal(IEnumerable<KeyValuePair<string, string>> nameValuePairs, int maxDepth, bool throwOnError)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (nameValuePairs == null)
		{
			throw Error.ArgumentNull("nameValuePairs");
		}
		if (maxDepth <= 0)
		{
			throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxDepth", maxDepth, 1);
		}
		JObject val = new JObject();
		foreach (KeyValuePair<string, string> nameValuePair in nameValuePairs)
		{
			string key = nameValuePair.Key;
			string value = nameValuePair.Value;
			if (key == null)
			{
				if (string.IsNullOrEmpty(value))
				{
					if (throwOnError)
					{
						throw Error.Argument("nameValuePairs", System.Net.Http.Properties.Resources.QueryStringNameShouldNotNull);
					}
					return null;
				}
				string[] path = new string[1] { value };
				if (!Insert(val, path, null, throwOnError))
				{
					return null;
				}
			}
			else
			{
				string[] path2 = GetPath(key, maxDepth, throwOnError);
				if (path2 == null || !Insert(val, path2, value, throwOnError))
				{
					return null;
				}
			}
		}
		FixContiguousArrays((JToken)(object)val);
		return val;
	}

	private static string[] GetPath(string key, int maxDepth, bool throwOnError)
	{
		if (string.IsNullOrWhiteSpace(key))
		{
			return _emptyPath;
		}
		if (!ValidateQueryString(key, throwOnError))
		{
			return null;
		}
		string[] array = key.Split('[');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].EndsWith("]", StringComparison.Ordinal))
			{
				array[i] = array[i].Substring(0, array[i].Length - 1);
			}
		}
		if (array.Length >= maxDepth)
		{
			if (throwOnError)
			{
				throw Error.Argument(System.Net.Http.Properties.Resources.MaxDepthExceeded, maxDepth);
			}
			return null;
		}
		return array;
	}

	private static bool ValidateQueryString(string key, bool throwOnError)
	{
		bool flag = false;
		for (int i = 0; i < key.Length; i++)
		{
			switch (key[i])
			{
			case '[':
				if (!flag)
				{
					flag = true;
					break;
				}
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.NestedBracketNotValid, "application/x-www-form-urlencoded", i);
				}
				return false;
			case ']':
				if (flag)
				{
					flag = false;
					break;
				}
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.UnMatchedBracketNotValid, "application/x-www-form-urlencoded", i);
				}
				return false;
			}
		}
		if (flag)
		{
			if (throwOnError)
			{
				throw Error.Argument(System.Net.Http.Properties.Resources.NestedBracketNotValid, "application/x-www-form-urlencoded", key.LastIndexOf('['));
			}
			return false;
		}
		return true;
	}

	private static bool Insert(JObject root, string[] path, string value, bool throwOnError)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		JObject val = root;
		JObject parent = null;
		for (int i = 0; i < path.Length - 1; i++)
		{
			if (string.IsNullOrEmpty(path[i]))
			{
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.InvalidArrayInsert, BuildPathString(path, i));
				}
				return false;
			}
			if (!((IDictionary<string, JToken>)val).ContainsKey(path[i]))
			{
				val[path[i]] = (JToken)new JObject();
			}
			else if (val[path[i]] == null || val[path[i]] is JValue)
			{
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.FormUrlEncodedMismatchingTypes, BuildPathString(path, i));
				}
				return false;
			}
			parent = val;
			JToken obj = val[path[i]];
			val = (JObject)(object)((obj is JObject) ? obj : null);
		}
		string value2 = path[path.Length - 1];
		if (string.IsNullOrEmpty(value2) && path.Length > 1)
		{
			if (!AddToArray(parent, path, value, throwOnError))
			{
				return false;
			}
		}
		else
		{
			if (val == null)
			{
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.FormUrlEncodedMismatchingTypes, BuildPathString(path, path.Length - 1));
				}
				return false;
			}
			if (!AddToObject(val, path, value, throwOnError))
			{
				return false;
			}
		}
		return true;
	}

	private static bool AddToObject(JObject obj, string[] path, string value, bool throwOnError)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		int num = path.Length - 1;
		string text = path[num];
		if (((IDictionary<string, JToken>)obj).ContainsKey(text))
		{
			if (obj[text] == null || (int)obj[text].Type == 10)
			{
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.FormUrlEncodedMismatchingTypes, BuildPathString(path, num));
				}
				return false;
			}
			if (path.Length != 1)
			{
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.JQuery13CompatModeNotSupportNestedJson, BuildPathString(path, num));
				}
				return false;
			}
			if ((int)obj[text].Type == 8)
			{
				string text2 = obj[text].ToObject<string>();
				JObject val = new JObject();
				val.Add("0", JToken.op_Implicit(text2));
				val.Add("1", JToken.op_Implicit(value));
				obj[text] = (JToken)(object)val;
			}
			else if (obj[text] is JObject)
			{
				JToken obj2 = obj[text];
				JObject val2 = (JObject)(object)((obj2 is JObject) ? obj2 : null);
				string index = GetIndex(val2, throwOnError);
				if (index == null)
				{
					return false;
				}
				val2.Add(index, JToken.op_Implicit(value));
			}
		}
		else if (value == null)
		{
			obj[text] = null;
		}
		else
		{
			obj[text] = JToken.op_Implicit(value);
		}
		return true;
	}

	private static bool AddToArray(JObject parent, string[] path, string value, bool throwOnError)
	{
		string text = path[path.Length - 2];
		JToken obj = parent[text];
		JObject val = (JObject)(object)((obj is JObject) ? obj : null);
		if (val == null)
		{
			if (throwOnError)
			{
				throw Error.Argument(System.Net.Http.Properties.Resources.FormUrlEncodedMismatchingTypes, BuildPathString(path, path.Length - 1));
			}
			return false;
		}
		string index = GetIndex(val, throwOnError);
		if (index == null)
		{
			return false;
		}
		val.Add(index, JToken.op_Implicit(value));
		return true;
	}

	private static string GetIndex(JObject jsonObject, bool throwOnError)
	{
		int num = -1;
		if (((JContainer)jsonObject).Count > 0)
		{
			IEnumerable<string> keys = ((IDictionary<string, JToken>)jsonObject).Keys;
			foreach (string item in keys)
			{
				if (int.TryParse(item, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result) && result > num)
				{
					num = result;
					continue;
				}
				if (throwOnError)
				{
					throw Error.Argument(System.Net.Http.Properties.Resources.FormUrlEncodedMismatchingTypes, item);
				}
				return null;
			}
		}
		return (num + 1).ToString(CultureInfo.InvariantCulture);
	}

	private static void FixContiguousArrays(JToken jv)
	{
		JArray val = (JArray)(object)((jv is JArray) ? jv : null);
		if (val != null)
		{
			for (int i = 0; i < ((JContainer)val).Count; i++)
			{
				if (val[i] != null)
				{
					val[i] = FixSingleContiguousArray(val[i]);
					FixContiguousArrays(val[i]);
				}
			}
			return;
		}
		JObject val2 = (JObject)(object)((jv is JObject) ? jv : null);
		if (val2 == null || ((JContainer)val2).Count <= 0)
		{
			return;
		}
		List<string> list = new List<string>(((IDictionary<string, JToken>)val2).Keys);
		foreach (string item in list)
		{
			if (val2[item] != null)
			{
				val2[item] = FixSingleContiguousArray(val2[item]);
				FixContiguousArrays(val2[item]);
			}
		}
	}

	private static JToken FixSingleContiguousArray(JToken original)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		JObject val = (JObject)(object)((original is JObject) ? original : null);
		if (val != null && ((JContainer)val).Count > 0)
		{
			List<string> keys = new List<string>(((IDictionary<string, JToken>)val).Keys);
			if (CanBecomeArray(keys, out var sortedKeys))
			{
				JArray val2 = new JArray();
				{
					foreach (string item in sortedKeys)
					{
						val2.Add(val[item]);
					}
					return (JToken)(object)val2;
				}
			}
		}
		return original;
	}

	private static bool CanBecomeArray(List<string> keys, out List<string> sortedKeys)
	{
		List<ArrayCandidate> list = new List<ArrayCandidate>();
		sortedKeys = null;
		bool flag = true;
		foreach (string key in keys)
		{
			if (!int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				flag = false;
				break;
			}
			string text = result.ToString(CultureInfo.InvariantCulture);
			if (!text.Equals(key, StringComparison.Ordinal))
			{
				flag = false;
				break;
			}
			list.Add(new ArrayCandidate(result, text));
		}
		if (flag)
		{
			list.Sort((ArrayCandidate x, ArrayCandidate y) => x.Key - y.Key);
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].Key != num)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			sortedKeys = new List<string>(list.Select((ArrayCandidate x) => x.Value));
		}
		return flag;
	}

	private static string BuildPathString(string[] path, int i)
	{
		StringBuilder stringBuilder = new StringBuilder(path[0]);
		for (int j = 1; j <= i; j++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}]", new object[1] { path[j] });
		}
		return stringBuilder.ToString();
	}
}
