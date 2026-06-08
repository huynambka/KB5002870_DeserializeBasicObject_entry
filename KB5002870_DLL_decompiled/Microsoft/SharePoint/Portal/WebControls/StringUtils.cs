using System;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class StringUtils
{
	public static string AddButtonLabelPadding(string strButtonLabelWithoutPadding)
	{
		if (strButtonLabelWithoutPadding == null || strButtonLabelWithoutPadding.Length <= 0)
		{
			return string.Empty;
		}
		string text = strButtonLabelWithoutPadding;
		checked
		{
			if (strButtonLabelWithoutPadding.Length < 20)
			{
				int num = 20 - strButtonLabelWithoutPadding.Length;
				int num2 = unchecked(num / 2);
				int num3 = num - num2;
				text = text.PadLeft(text.Length + num2, ' ');
				text = text.PadRight(text.Length + num3, ' ');
			}
			return text;
		}
	}

	public static string GetDisableButtonsOnPostScript()
	{
		return "\r\n\t\t\t\tbDisable=true;\r\n\t\t\t\tAttachEvent('submit', Sharepoint_StartTimer, document.forms[0]);\r\n\t\t\t\tfunction Sharepoint_StartTimer()\r\n\t\t\t\t{\r\n\t\t\t\t\twindow.setTimeout(Sharepoint_DisableButtons, 1);\r\n\t\t\t\t}\r\n\t\t\t\tfunction Sharepoint_DisableButtons()\r\n\t\t\t\t{\r\n\t\t\t\t\tif(!bDisable)\t//Used for buttons that submit, but don't redraw page\r\n\t\t\t\t\t\treturn;\r\n\t\t\t\t\t\r\n\t\t\t\t\tvar curInput;\r\n\t\t\t\t\tvar allInputs = document.getElementsByTagName('input');\r\n\t\t\t\t\tfor (var i = 0; i < allInputs.length; i++) \r\n\t\t\t\t\t{\r\n\t\t\t\t\t\tcurInput = allInputs[i];\r\n\t\t\t\t\t\tif (curInput.getAttribute('DisableOnPost') == 'true') \r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tcurInput.disabled = true;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t}\r\n\t\t\t\t}\r\n\t\t\t\t";
	}

	public static string ConcatUrls(string firstPart, string secondPart)
	{
		if (firstPart.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			if (secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				firstPart = firstPart.TrimEnd('/');
			}
			return firstPart + secondPart;
		}
		if (secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return firstPart + secondPart;
		}
		return firstPart + "/" + secondPart;
	}

	public static object ChangeType(string value, Type destinationType, IFormatProvider culture)
	{
		if (destinationType.IsGenericType && !destinationType.ContainsGenericParameters)
		{
			Type genericTypeDefinition = destinationType.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Nullable<>))
			{
				if (string.IsNullOrEmpty(value))
				{
					return null;
				}
				destinationType = destinationType.GetGenericArguments()[0];
			}
		}
		if (destinationType == typeof(Guid))
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidCastException();
			}
			return new Guid(value);
		}
		if (destinationType.IsEnum)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidCastException();
			}
			try
			{
				return Enum.Parse(destinationType, value, ignoreCase: true);
			}
			catch (ArgumentException)
			{
				throw new InvalidCastException();
			}
		}
		return Convert.ChangeType(value, destinationType, culture);
	}

	public static string[] SplitIgnoringWhitespace(string input, string delimiter)
	{
		return SplitIgnoringWhitespace(input, delimiter, delimiterIsRegex: false, 0);
	}

	public static string[] SplitIgnoringWhitespace(string input, string delimiter, int maxItems)
	{
		return SplitIgnoringWhitespace(input, delimiter, delimiterIsRegex: false, 0);
	}

	public static string[] SplitIgnoringWhitespace(string input, string delimiter, bool delimiterIsRegex)
	{
		return SplitIgnoringWhitespace(input, delimiter, delimiterIsRegex, 0);
	}

	public static string[] SplitIgnoringWhitespace(string input, string delimiter, bool delimiterIsRegex, int maxItems)
	{
		if (!delimiterIsRegex)
		{
			delimiter = Regex.Escape(delimiter);
		}
		Regex regex = new Regex("\\s*" + delimiter + "\\s*", RegexOptions.Singleline);
		return regex.Split(input, maxItems);
	}

	public static string CropLongString(string strPropVal, int maxLength)
	{
		string text = StringResourceManager.GetString((LocStringId)6619);
		if (strPropVal.Length > maxLength)
		{
			return strPropVal.Substring(0, checked(maxLength - text.Length)) + text;
		}
		return strPropVal;
	}
}
