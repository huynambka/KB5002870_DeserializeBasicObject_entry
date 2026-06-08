using System.Globalization;
using System.Text;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal sealed class StringUtilities
{
	private const string ResxSourceTemplate = "$Resources:AccsrvWss,{0};";

	private const string ResxFile = "AccsrvWss";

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
		value = SPHttpUtility.UrlPathEncode(value, true, encodeUnicode);
		return value.Replace("`", "%60");
	}

	internal static string GetLocalizedString(SPWeb web, string resxId)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "$Resources:AccsrvWss,{0};", new object[1] { resxId });
		return SPUtility.GetLocalizedString(text, "AccsrvWss", web.Language);
	}

	internal static string BuildBatchDeleteCommand(SPList list, SPListItemCollection spItems, bool returnOnError)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		int capacity = 70 + 143 * ((SPBaseCollection)spItems).Count;
		StringBuilder stringBuilder = new StringBuilder(capacity);
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch OnError=\"{0}\">", new object[1] { returnOnError ? "Return" : "Continue" }));
		string format = string.Format(CultureInfo.InvariantCulture, "<Method><SetList>{0}</SetList><SetVar Name=\"ID\">{{0}}</SetVar><SetVar Name=\"Cmd\">Delete</SetVar></Method>", new object[1] { list.ID });
		foreach (SPListItem item in (SPBaseCollection)spItems)
		{
			SPListItem val = item;
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, format, new object[1] { ((SPItem)val).ID }));
		}
		stringBuilder.Append("</Batch>");
		return stringBuilder.ToString();
	}

	internal static string StripBracketing(string input)
	{
		if (ParseObjectAndProperty(input, out var objectName, out var propertyName))
		{
			return objectName + "." + propertyName;
		}
		return Unbracket(input);
	}

	internal static string ToScrubUserName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Empty;
		}
		return "<name>" + name + "</name>";
	}
}
