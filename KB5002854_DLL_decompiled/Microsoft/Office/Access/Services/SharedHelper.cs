namespace Microsoft.Office.Access.Services;

public static class SharedHelper
{
	public const char AccessHyperlinkDelimiter = '#';

	public static string ToLower(string str)
	{
		return str.ToLowerInvariant();
	}

	private static string[] Split(string stringToSearch, char charToSearchFor)
	{
		return stringToSearch.Split(charToSearchFor);
	}

	private static bool Contains(string stringToSearch, string stringToSearchFor)
	{
		return stringToSearch.Contains(stringToSearchFor);
	}

	public static bool IsStringNullOrEmpty(string str)
	{
		return string.IsNullOrEmpty(str);
	}

	public static string GetNamespaceInitStringFromFunctionName(string functionName)
	{
		string text = "";
		string[] array = Split(functionName, '.');
		if (array != null && array.Length > 1)
		{
			text = "var ";
			string text2 = "";
			for (int i = 0; i < array.Length - 1; i++)
			{
				text2 += array[i];
				string text3 = text;
				text = text3 + text2 + " = " + text2 + " || {};\n";
				text2 += ".";
			}
		}
		return text;
	}

	public static string GetEmbeddedExpressionFunctionName(string viewName, string functionName)
	{
		return AddFunctionToNamespaces(new string[2]
		{
			"Expression",
			ToLower(viewName)
		}, functionName);
	}

	public static string GetEmbeddedUIMacroFunctionName(string viewName, string controlName, string eventName)
	{
		if (Contains(controlName, " "))
		{
			controlName = EncodeSpacesInStringUtility.EncodeSpacesInString(controlName);
		}
		string functionName = EncodeSpacesInStringUtility.NormalizeString(ToLower(controlName + "_" + eventName));
		return AddFunctionToNamespaces(new string[2]
		{
			"UIMacro",
			ToLower(viewName)
		}, functionName);
	}

	public static string AddFunctionToNamespaces(string[] functionNamespaces, string functionName)
	{
		if (functionNamespaces != null)
		{
			string text = "";
			for (int i = 0; i < functionNamespaces.Length; i++)
			{
				text = text + EncodeSpacesInStringUtility.NormalizeString(EncodeSpacesInStringUtility.EncodeSpacesInString(functionNamespaces[i])) + ".";
			}
			functionName = text + functionName;
		}
		return functionName;
	}

	public static void ParseHyperlinkString(string hyperlink, out string href, out string description)
	{
		if (IsStringNullOrEmpty(hyperlink))
		{
			href = "";
			description = "";
			return;
		}
		string[] array = Split(hyperlink, '#');
		if (array.Length == 1)
		{
			href = hyperlink;
			description = hyperlink;
			return;
		}
		description = array[0];
		href = array[1];
		if (array.Length >= 3 && !IsStringNullOrEmpty(array[2]))
		{
			href = href + '#' + array[2];
		}
		if (IsStringNullOrEmpty(description))
		{
			description = href;
		}
	}
}
