using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.Web.Common.Util;

public static class StringUtils
{
	public static string SerializeDictionaryToJson(Dictionary<string, string> dictionary)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SerializeDictionaryToJson(dictionary, stringBuilder);
		return stringBuilder.ToString();
	}

	public static void SerializeDictionaryToJson(Dictionary<string, string> dictionary, StringBuilder builder)
	{
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			builder.Append(item.Key);
			builder.Append(": '");
			builder.Append(MsoSpHttpUtility.EcmaScriptStringLiteralEncode(item.Value));
			builder.Append("',");
		}
		builder.Remove(checked(builder.Length - 1), 1);
	}

	public static string GetFirstXCharsOfStream(Stream responseStream, int numChars)
	{
		if (responseStream == null)
		{
			return string.Empty;
		}
		long num = Math.Min(responseStream.Length, numChars);
		char[] array = new char[num];
		new StreamReader(responseStream).Read(array, 0, checked((int)num));
		return new string(array);
	}

	public static string ToUpper(string st)
	{
		return st.ToUpperInvariant();
	}

	public static string HashForLogging(string input)
	{
		if (input == null)
		{
			return "(null)";
		}
		if (input.Length == 0)
		{
			return "(empty)";
		}
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		return Convert.ToBase64String(sHA256CryptoServiceProvider.ComputeHash(bytes));
	}
}
