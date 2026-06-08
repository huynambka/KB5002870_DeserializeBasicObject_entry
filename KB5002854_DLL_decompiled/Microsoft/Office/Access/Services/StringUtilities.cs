using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class StringUtilities
{
	private const string ResxSourceTemplate = "$Resources:AccsvcWss,{0};";

	private const string ResxFile = "AccsvcWss";

	private static readonly KeyValuePair<string, string>[] JavaScriptSequencesToEscape = new KeyValuePair<string, string>[7]
	{
		new KeyValuePair<string, string>("\\", "\\u005c"),
		new KeyValuePair<string, string>("'", "\\u0027"),
		new KeyValuePair<string, string>("\n", "\\u000a"),
		new KeyValuePair<string, string>("\r", "\\u000d"),
		new KeyValuePair<string, string>("\u2028", "\\u2028"),
		new KeyValuePair<string, string>("\u2029", "\\u2029"),
		new KeyValuePair<string, string>("]]>", "\\u005d\\u005d\\u003e")
	};

	public static IEnumerable<string> SplitIntoChunks(this string input, int chunkSize)
	{
		if (chunkSize <= 0)
		{
			throw new ArgumentException();
		}
		int length = input.Length;
		for (int position = 0; position < length; position += chunkSize)
		{
			yield return input.Substring(position, Math.Min(length - position, chunkSize));
		}
	}

	internal static string Bracket(string input)
	{
		if (IsBracketed(input))
		{
			return input;
		}
		return '[' + input + ']';
	}

	internal static string Unbracket(string input)
	{
		if (IsBracketed(input))
		{
			return input.Substring(1, input.Length - 2);
		}
		return input;
	}

	internal static bool IsBracketed(string input)
	{
		if (input != null && input.Length >= 2 && input[0] == '[')
		{
			return input[input.Length - 1] == ']';
		}
		return false;
	}

	internal static bool ParseObjectAndProperty(string input, out string objectName, out string propertyName)
	{
		bool flag = false;
		objectName = null;
		propertyName = null;
		if (input == null)
		{
			return false;
		}
		int i;
		for (i = 0; i < input.Length; i++)
		{
			if (input[i] == '[')
			{
				flag = true;
			}
			else if (flag && input[i] == ']')
			{
				flag = false;
			}
			else if (!flag && (input[i] == '.' || input[i] == '!'))
			{
				break;
			}
		}
		if (i >= input.Length)
		{
			return false;
		}
		objectName = Unbracket(input.Substring(0, i).Trim());
		propertyName = StripBracketing(input.Substring(i + 1).Trim());
		return true;
	}

	internal static string EncodeForHttpHeader(string value, bool encodeUnicode)
	{
		value = Encoding.UrlPathEncode(value, allowHashParameter: true, encodeUnicode);
		return value.Replace("`", "%60");
	}

	internal static string CreateJavaScriptStringLiteral(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		KeyValuePair<string, string>[] javaScriptSequencesToEscape = JavaScriptSequencesToEscape;
		for (int i = 0; i < javaScriptSequencesToEscape.Length; i++)
		{
			KeyValuePair<string, string> keyValuePair = javaScriptSequencesToEscape[i];
			value = value.Replace(keyValuePair.Key, keyValuePair.Value);
		}
		return "'" + value + "'";
	}

	internal static string GetLocalizedString(Application app, string resxId)
	{
		string source = string.Format(CultureInfo.InvariantCulture, "$Resources:AccsvcWss,{0};", new object[1] { resxId });
		return app.GetLocalizedString(source, "AccsvcWss");
	}

	internal static string StripBracketing(string input)
	{
		if (ParseObjectAndProperty(input, out var objectName, out var propertyName))
		{
			return objectName + "." + propertyName;
		}
		return Unbracket(input);
	}

	internal static void ProcessName(string name, ArrayList propertyElements, bool stripBrackets, out bool isProperty, out bool hasBrackets)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = true;
		hasBrackets = false;
		isProperty = false;
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(295937u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.ProcessName: The operation failed.  The name property cannot be set to an empty string.");
			throw new ArgumentException("The operation failed.  The name property cannot be set to an empty string.");
		}
		for (int i = 0; i < name.Length; i++)
		{
			char c = name[i];
			if (c != '.' && c != '!')
			{
				num3 = i;
			}
			switch (c)
			{
			case '[':
				if (num != 0)
				{
					ULS.SendTraceTag(295938u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.ProcessName: The operation failed.  The name ({0}) property cannot contain nested brackets at position {1}.", name, i);
					throw new ArgumentException("The operation failed.  The name property cannot contain nested brackets.");
				}
				if (!hasBrackets)
				{
					hasBrackets = true;
				}
				if (stripBrackets)
				{
					num2++;
				}
				num++;
				break;
			case ']':
				if (num != 1)
				{
					ULS.SendTraceTag(295939u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.ProcessName: The operation failed.  The name property ({0}) is missing an open bracket or \"[\".", name);
					throw new ArgumentException("The operation failed.  The name property (" + name + ") is missing an open bracket or \"[\".");
				}
				if (name[i - 1] == '[')
				{
					ULS.SendTraceTag(295940u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.ProcessName: The operation failed.  The name property ({0}) can not contain empty brackets \"[]\".", name);
					throw new ArgumentException("The operation failed.  The name property (" + name + ") can not contain empty brackets \"[]\".");
				}
				if (stripBrackets)
				{
					num3--;
				}
				num--;
				break;
			}
			if ((c == '.' || c == '!') && num == 0)
			{
				isProperty = true;
				if (flag)
				{
					ULS.SendTraceTag(295941u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.ProcessName: The operation failed. The name property ({0}) cannot begin with a \".\" or \"!\".", name);
					throw new ArgumentException("The operation failed. The name property (" + name + ") cannot begin with a \".\" or \"!\".");
				}
				flag = true;
				if (propertyElements != null)
				{
					string value = name.Substring(num2, num3 - num2 + 1);
					propertyElements.Add(value);
					propertyElements.Add(c);
				}
				num2 = i + 1;
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(295942u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.ProcessName: The operation failed.  The name property ({0}) cannot end with a \".\" or \"!\".", name);
			throw new ArgumentException("The operation failed.  The name property (" + name + ") cannot end with a \".\" or \"!\".");
		}
		if (propertyElements != null)
		{
			string value2 = name.Substring(num2, num3 - num2 + 1);
			propertyElements.Add(value2);
		}
	}

	internal static string FullyQualifyFieldName(string originalName, string source)
	{
		string alias;
		string input = GetNameWithAlias(originalName, allowFiveParts: true, out alias);
		if (!string.IsNullOrEmpty(alias))
		{
			if (!string.IsNullOrEmpty(source) && !SqlIdentifierComparer.Comparer.Equals(alias, source))
			{
				input = originalName;
			}
			else
			{
				source = alias;
			}
		}
		if (!string.IsNullOrEmpty(source))
		{
			return Bracket(source) + "." + Bracket(input);
		}
		return Bracket(input);
	}

	internal static string GetNameWithAlias(string fullName, bool allowFiveParts, out string alias)
	{
		ArrayList arrayList = new ArrayList(3);
		ProcessName(fullName, arrayList, stripBrackets: true, out var _, out var _);
		if (arrayList.Count == 1)
		{
			alias = null;
			return (string)arrayList[0];
		}
		if (arrayList.Count == 3)
		{
			if (!arrayList[1].Equals('.'))
			{
				ULS.SendTraceTag(376930u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.GetNameWithAlias: The operation failed.  The name property ({0}) format is not as expected", fullName);
				throw new ArgumentException("The operation failed.  The name property (" + fullName + ") should follow the format: Table.Field)");
			}
			alias = (string)arrayList[0];
			return (string)arrayList[2];
		}
		if (allowFiveParts && arrayList.Count == 5)
		{
			if (!arrayList[1].Equals('.') || !arrayList[3].Equals('.'))
			{
				ULS.SendTraceTag(2421460u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.GetNameWithAlias: The operation failed.  The name property ({0}) format is not as expected", fullName);
				throw new ArgumentException("The operation failed.  The name property (" + fullName + ") should follow the format: Query.Table.Field)");
			}
			alias = (string)arrayList[0];
			return (string)arrayList[2] + "." + (string)arrayList[4];
		}
		ULS.SendTraceTag(376931u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Monitorable, "StringUtilities.GetNameWithAlias: The operation failed.  The name property ({0}) format is not as expected", fullName);
		throw new ArgumentException("The operation failed.  The name property (" + fullName + ") is not following the expected format.");
	}

	internal static string NormalizeNewlines(string value)
	{
		return Regex.Replace(value, "\r?\n", "\r\n");
	}

	internal static string EscapeApostrophe(string value)
	{
		return value.Replace("'", "''");
	}

	internal static string ToScrubFreeVersionString(Version version)
	{
		return ToScrubFreeVersionString((version == null) ? string.Empty : version.ToString());
	}

	internal static string ToScrubFreeVersionString(string stringVersion)
	{
		ULS.SendTraceTag(3285072u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "StringUtilities.ToScrubFreeVersionString: VersionString = {0}.", stringVersion);
		if (!Version.TryParse(stringVersion, out var _))
		{
			return stringVersion;
		}
		return stringVersion.Replace('.', '-');
	}

	internal static string ToScrubString(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		return "<name>" + str + "</name>";
	}
}
