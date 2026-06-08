using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public static class JavaScriptUtil
{
	private static Dictionary<char, string> specialCharacters;

	static JavaScriptUtil()
	{
		specialCharacters = new Dictionary<char, string>();
		specialCharacters.Add('\b', "\\b");
		specialCharacters.Add('\f', "\\f");
		specialCharacters.Add('\n', "\\n");
		specialCharacters.Add('\r', "\\r");
		specialCharacters.Add('\t', "\\t");
		specialCharacters.Add('"', "\\\"");
		specialCharacters.Add('\\', "\\\\");
	}

	public static string GetJScriptFunctionCallFormatString(string functionName, int paramNumber)
	{
		string text = functionName + '(';
		checked
		{
			for (int i = 0; i < paramNumber; i++)
			{
				text = text + "'{" + i.ToString(CultureInfo.InvariantCulture) + "}'";
				if (i < paramNumber - 1)
				{
					text += ',';
				}
			}
			return text + ");";
		}
	}

	public static string WrapString(string value)
	{
		if (value == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\"");
		foreach (char c in value)
		{
			if (specialCharacters.ContainsKey(c))
			{
				stringBuilder.Append(specialCharacters[c]);
				continue;
			}
			int num = c;
			if (num >= 32 && num <= 127)
			{
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.AppendFormat("\\u{0:X04}", num);
			}
		}
		stringBuilder.Append("\"");
		return stringBuilder.ToString();
	}

	public static string WrapStringArray(string[] values)
	{
		if (values == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		checked
		{
			for (int i = 0; i < values.Length; i++)
			{
				stringBuilder.Append(WrapString(values[i]));
				if (i < values.Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}
	}
}
