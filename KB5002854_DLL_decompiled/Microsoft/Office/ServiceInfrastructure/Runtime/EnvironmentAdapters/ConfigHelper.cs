using System;
using System.Text;
using System.Web;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public static class ConfigHelper
{
	private const string _delimeter = "@@";

	private static readonly string[] _delimiterArray = new string[1] { "@@" };

	public static string ProcessValueString(object val)
	{
		string text = val as string;
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (text.IndexOf("@@", StringComparison.OrdinalIgnoreCase) == -1)
		{
			return text;
		}
		string[] array = text.Split(_delimiterArray, StringSplitOptions.None);
		StringBuilder stringBuilder = new StringBuilder(array[0]);
		bool flag = false;
		for (int i = 1; i < array.Length; i = checked(i + 1))
		{
			if (TryParseValue(array[i], out var parsedValue))
			{
				stringBuilder.Append(parsedValue);
				flag = true;
				continue;
			}
			if (!flag)
			{
				stringBuilder.Append("@@");
			}
			stringBuilder.Append(array[i]);
			flag = false;
		}
		return stringBuilder.ToString();
	}

	private static bool TryParseValue(string value, out string parsedValue)
	{
		checked
		{
			if (TryParseValueInternal(value, out parsedValue))
			{
				if (!string.IsNullOrEmpty(parsedValue) && parsedValue[parsedValue.Length - 1] == '\\')
				{
					parsedValue = parsedValue.Substring(0, parsedValue.Length - 1);
				}
				return true;
			}
			return false;
		}
	}

	private static bool TryParseValueInternal(string value, out string parsedValue)
	{
		if (string.Equals(value, "datadir", StringComparison.OrdinalIgnoreCase))
		{
			parsedValue = Config.DataDirectory;
			return true;
		}
		if (string.Equals(value, "cachedir", StringComparison.OrdinalIgnoreCase))
		{
			parsedValue = Config.CacheDirectory;
			return true;
		}
		if (string.Equals(value, "workingdir", StringComparison.OrdinalIgnoreCase))
		{
			parsedValue = Config.WorkingDirectory;
			return true;
		}
		if (string.Equals(value, "AppDomainAppPath", StringComparison.OrdinalIgnoreCase))
		{
			parsedValue = HttpRuntime.AppDomainAppPath;
			return true;
		}
		if (string.Equals(value, "TEMP", StringComparison.OrdinalIgnoreCase))
		{
			parsedValue = Environment.GetEnvironmentVariable(value);
			return true;
		}
		if (string.Equals(value, "RMJ", StringComparison.OrdinalIgnoreCase))
		{
			parsedValue = "16";
			return true;
		}
		parsedValue = value;
		return false;
	}
}
