using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Utilities;

internal static class HtmlJsonUtil
{
	internal static JsonSerializationOptions GetJsonOptions(string[] propertyOptions, bool isForCollection)
	{
		int num = 0;
		JsonSerializationOptions jsonSerializationOptions = null;
		if (propertyOptions != null)
		{
			num = propertyOptions.Length;
		}
		checked
		{
			if (num > 0)
			{
				jsonSerializationOptions = new JsonSerializationOptions();
				if (isForCollection)
				{
					for (int i = 0; i < num; i++)
					{
						jsonSerializationOptions.ChildItemProperties.Add(propertyOptions[i]);
					}
				}
				else
				{
					for (int j = 0; j < num; j++)
					{
						jsonSerializationOptions.Properties.Add(propertyOptions[j]);
					}
				}
			}
			return jsonSerializationOptions;
		}
	}

	internal static void WriteHtmlJsonData(object obj, HtmlTextWriter htmlWriter, JsonSerializationOptions options, string divID)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (htmlWriter == null)
		{
			throw new ArgumentNullException("htmlWriter");
		}
		if (string.IsNullOrWhiteSpace(divID))
		{
			throw new ArgumentNullException("divID");
		}
		htmlWriter.Write("<div id=\"" + divID + "\" style=\"display: none; white-space: pre;\">");
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			JsonUtility.SerializeToJson(obj, textWriter, options);
			textWriter.Flush();
		}
		WriteHTMLEscapedJSON(stringBuilder.ToString(), htmlWriter);
		htmlWriter.Write("</div>");
	}

	private static void WriteHTMLEscapedJSON(string s, HtmlTextWriter writer)
	{
		foreach (char c in s)
		{
			switch (c)
			{
			case '<':
				writer.Write("&lt;");
				break;
			case '>':
				writer.Write("&gt;");
				break;
			case '&':
				writer.Write("&amp;");
				break;
			default:
				writer.Write(c);
				break;
			}
		}
	}
}
