using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;

public class JsonParser
{
	private interface IJsonContainer
	{
		void AddValue(string name, object value);
	}

	private class JsonArray : List<object>, IJsonContainer
	{
		public void AddValue(string name, object value)
		{
			Add(value);
		}
	}

	private class JsonObject : Dictionary<string, object>, IJsonContainer
	{
		public void AddValue(string name, object value)
		{
			base[name] = value;
		}
	}

	private static readonly string[] DateTimeFormats = new string[6] { "yyyyMMddTHHmmsszzz", "yyyyMMddTHHmmsszz", "yyyyMMddTHHmmssZ", "yyyy-MM-ddTHH:mm:sszzz", "yyyy-MM-ddTHH:mm:sszz", "yyyy-MM-ddTHH:mm:ssZ" };

	public IDictionary<string, object> ParseProperties(string json)
	{
		using StringReader inputReader = new StringReader(json);
		IDictionary<string, object> dictionary = DeserializeWithNewtonsoft(inputReader);
		FixUpData(dictionary);
		return dictionary;
	}

	public IDictionary<string, object> ParseProperties(byte[] json)
	{
		using MemoryStream stream = new MemoryStream(json, writable: false);
		using StreamReader inputReader = new StreamReader(stream);
		IDictionary<string, object> dictionary = DeserializeWithNewtonsoft(inputReader);
		FixUpData(dictionary);
		return dictionary;
	}

	private IDictionary<string, object> DeserializeWithNewtonsoft(TextReader inputReader)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Invalid comparison between Unknown and I4
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		JsonTextReader val = new JsonTextReader(inputReader);
		try
		{
			((JsonReader)val).FloatParseHandling = (FloatParseHandling)0;
			((JsonReader)val).DateParseHandling = (DateParseHandling)0;
			string text = null;
			Stack<IJsonContainer> stack = new Stack<IJsonContainer>();
			while (((JsonReader)val).Read())
			{
				JsonToken tokenType = ((JsonReader)val).TokenType;
				switch (tokenType - 1)
				{
				case 0:
				{
					JsonObject jsonObject = new JsonObject();
					if (stack.Count > 0)
					{
						stack.Peek().AddValue(text, jsonObject);
					}
					stack.Push(jsonObject);
					break;
				}
				case 12:
					if (stack.Count > 1)
					{
						stack.Pop();
					}
					break;
				case 1:
				{
					JsonArray jsonArray = new JsonArray();
					if (stack.Count > 0)
					{
						stack.Peek().AddValue(text, jsonArray);
					}
					stack.Push(jsonArray);
					break;
				}
				case 13:
					if (stack.Count > 1)
					{
						stack.Pop();
					}
					break;
				case 3:
					text = ((JsonReader)val).Value.ToString();
					break;
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
					stack.Peek().AddValue(text, ((JsonReader)val).Value);
					break;
				default:
					throw new NotImplementedException("Unknown token: " + ((JsonReader)val).TokenType);
				case 4:
					break;
				}
				if (text != null && (int)((JsonReader)val).TokenType != 4)
				{
					text = null;
				}
			}
			if (stack.Count != 1)
			{
				throw new JsonException("Expected exactly one entry left on the stack");
			}
			if (stack.Peek() is JsonObject result)
			{
				return result;
			}
			throw new JsonException("Expected last entry on the stack to be an object");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void FixUpData(IDictionary<string, object> dict)
	{
		List<string> list = dict.Keys.ToList();
		foreach (string item in list)
		{
			if (dict[item] is IDictionary<string, object>)
			{
				IDictionary<string, object> dictionary = (IDictionary<string, object>)dict[item];
				if (dictionary.Count == 2 && dictionary.ContainsKey("type") && dictionary.ContainsKey("value") && dictionary["type"] is string)
				{
					string text = (string)dictionary["type"];
					if (string.Equals("long", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Convert.ToInt64(dictionary["value"]);
					}
					else if (string.Equals("short", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Convert.ToInt32(dictionary["value"]);
					}
					else if (string.Equals("int", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Convert.ToInt32(dictionary["value"]);
					}
					else if (string.Equals("bool", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Convert.ToBoolean(dictionary["value"]);
					}
					else if (string.Equals("float", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Convert.ToSingle(dictionary["value"]);
					}
					else if (string.Equals("double", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Convert.ToDouble(dictionary["value"]);
					}
					else if (string.Equals("string", text, StringComparison.InvariantCultureIgnoreCase))
					{
						if (dictionary["value"] == null)
						{
							dict[item] = null;
						}
						else
						{
							dict[item] = Convert.ToString(dictionary["value"]);
						}
					}
					else if (string.Equals("datetime", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = DateTime.ParseExact((string)dictionary["value"], DateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
					}
					else if (string.Equals("Guid", text, StringComparison.InvariantCultureIgnoreCase))
					{
						dict[item] = Guid.Parse((string)dictionary["value"]);
					}
					else if (string.Equals("blob", text, StringComparison.InvariantCultureIgnoreCase))
					{
						if (dictionary["value"] == null)
						{
							dict[item] = null;
							continue;
						}
						byte[] value = Convert.FromBase64String((string)dictionary["value"]);
						dict[item] = value;
					}
					else if (!string.Equals("richtext", text, StringComparison.InvariantCultureIgnoreCase))
					{
						throw new ArgumentException("Unknown type in JSON: " + text);
					}
				}
				else if (dictionary.Count == 2 && dictionary.ContainsKey("type") && dictionary.ContainsKey("values") && dictionary["type"] is string && dictionary["values"] is IList)
				{
					string text2 = (string)dictionary["type"];
					IList list2 = (IList)dictionary["values"];
					if (string.Equals("long", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<long> list3 = new List<long>(list2.Count);
						foreach (object item2 in list2)
						{
							list3.Add(Convert.ToInt64(item2));
						}
						dict[item] = list3;
					}
					else if (string.Equals("short", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<int> list4 = new List<int>(list2.Count);
						foreach (object item3 in list2)
						{
							list4.Add(Convert.ToInt32(item3));
						}
						dict[item] = list4;
					}
					else if (string.Equals("int", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<int> list5 = new List<int>(list2.Count);
						foreach (object item4 in list2)
						{
							list5.Add(Convert.ToInt32(item4));
						}
						dict[item] = list5;
					}
					else if (string.Equals("float", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<float> list6 = new List<float>(list2.Count);
						foreach (object item5 in list2)
						{
							list6.Add(Convert.ToSingle(item5));
						}
						dict[item] = list6;
					}
					else if (string.Equals("double", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<double> list7 = new List<double>(list2.Count);
						foreach (object item6 in list2)
						{
							list7.Add(Convert.ToDouble(item6));
						}
						dict[item] = list7;
					}
					else if (string.Equals("bool", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<bool> list8 = new List<bool>(list2.Count);
						foreach (object item7 in list2)
						{
							list8.Add(Convert.ToBoolean(item7));
						}
						dict[item] = list8;
					}
					else if (string.Equals("string", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<string> list9 = new List<string>(list2.Count);
						foreach (object item8 in list2)
						{
							list9.Add((item8 == null) ? null : Convert.ToString(item8));
						}
						dict[item] = list9;
					}
					else if (string.Equals("datetime", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<DateTime> list10 = new List<DateTime>(list2.Count);
						foreach (object item9 in list2)
						{
							list10.Add(DateTime.ParseExact((string)item9, DateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind));
						}
						dict[item] = list10;
					}
					else if (string.Equals("Guid", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<Guid> list11 = new List<Guid>(list2.Count);
						foreach (object item10 in list2)
						{
							list11.Add(Guid.Parse((string)item10));
						}
						dict[item] = list11;
					}
					else if (string.Equals("blob", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						List<byte[]> list12 = new List<byte[]>(list2.Count);
						foreach (object item11 in list2)
						{
							list12.Add((item11 == null) ? null : Convert.FromBase64String((string)item11));
						}
						dict[item] = list12;
					}
					else if (!string.Equals("richtext", text2, StringComparison.InvariantCultureIgnoreCase))
					{
						throw new ArgumentException("Unknown JSON type for array: " + text2);
					}
				}
				else
				{
					FixUpData(dictionary);
				}
			}
			else if (dict[item] is decimal)
			{
				dict[item] = Convert.ToDouble(dict[item]);
			}
		}
	}
}
