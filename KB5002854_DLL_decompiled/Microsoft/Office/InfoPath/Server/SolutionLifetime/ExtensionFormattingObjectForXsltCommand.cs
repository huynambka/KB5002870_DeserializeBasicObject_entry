using System;
using System.Text;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionFormattingObjectForXsltCommand
{
	internal ExtensionFormattingObjectForXsltCommand()
	{
	}

	public static object formatstring(XPathNavigator[] nodes, string category, string spec)
	{
		string result = string.Empty;
		if (nodes.Length == 1)
		{
			string xslDisplayFormat = "\"" + category + "\",\"" + spec + "\"";
			if (string.Compare(category, "date", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(category, "time", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(category, "datetime", StringComparison.OrdinalIgnoreCase) == 0)
			{
				XPathNavigator xPathNavigator = nodes[0];
				DateFormattingInfo dateFormattingInfo = new DateFormattingInfo(xslDisplayFormat);
				result = dateFormattingInfo.Format(xPathNavigator.Value);
			}
			else if (string.Compare(category, "currency", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(category, "number", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(category, "percentage", StringComparison.OrdinalIgnoreCase) == 0)
			{
				XPathNavigator xPathNavigator2 = nodes[0];
				NumberFormattingInfo numberFormattingInfo = new NumberFormattingInfo(xslDisplayFormat);
				result = numberFormattingInfo.Format(xPathNavigator2.Value);
			}
			else if (string.Compare(category, "string", StringComparison.OrdinalIgnoreCase) == 0)
			{
				XPathNavigator xPathNavigator3 = nodes[0];
				result = StringToHtml(xPathNavigator3.Value);
			}
		}
		return result;
	}

	public static object formatstring2(XPathNavigator[] nodes, string category, string spec, string spec2)
	{
		StringBuilder stringBuilder = new StringBuilder(spec);
		stringBuilder.Append(spec2);
		return formatstring(nodes, category, stringBuilder.ToString());
	}

	private static string StringToHtml(string text)
	{
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			string value = null;
			bool flag = true;
			int j = 0;
			bool flag2 = false;
			switch (c)
			{
			case '"':
				value = "&quot;";
				break;
			case '&':
				value = "&amp;";
				break;
			case '<':
				value = "&lt;";
				break;
			case '>':
				value = "&gt;";
				break;
			case '\n':
				value = "<br/>";
				j = 0;
				flag = false;
				break;
			case '\r':
				flag = false;
				break;
			case '\t':
			{
				int num = 8;
				int num2 = (j + num) / num * num;
				flag = false;
				for (; j < num2; j++)
				{
					if (flag2)
					{
						stringBuilder.Append("&nbsp;");
					}
					else
					{
						stringBuilder.Append(' ');
					}
					flag2 = !flag2;
				}
				break;
			}
			default:
			{
				bool flag3 = flag2;
				if (' ' == c && (flag3 || j == 0))
				{
					value = "&nbsp;";
					flag2 = false;
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			}
			}
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.Append(value);
			}
			if (flag)
			{
				j++;
			}
		}
		return stringBuilder.ToString();
	}
}
