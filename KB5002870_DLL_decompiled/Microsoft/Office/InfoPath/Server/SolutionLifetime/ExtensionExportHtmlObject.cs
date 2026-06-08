using System;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionExportHtmlObject
{
	private const string _solutionPI = "/child::processing-instruction(\"mso-infoPathSolution\")";

	private string _intro;

	private string _introSubmittedBy;

	private ImageAttachmentHelper _imageAttachmentHelper;

	private XmlDocument _xmlDocument;

	internal ExtensionExportHtmlObject(string intro, string introSubmittedBy, ImageAttachmentHelper imageAttachmentHelper, XmlDocument xmlDocument)
	{
		_intro = intro;
		_introSubmittedBy = introSubmittedBy;
		_imageAttachmentHelper = imageAttachmentHelper;
		_xmlDocument = xmlDocument;
	}

	public object fixupUrl(string url)
	{
		if (_imageAttachmentHelper != null)
		{
			return _imageAttachmentHelper.OnImageFound(url);
		}
		return url;
	}

	public object getLanguage()
	{
		string text = string.Empty;
		if (_xmlDocument != null)
		{
			text = _xmlDocument.CreateNavigator().XmlLang;
			if (string.IsNullOrEmpty(text))
			{
				XPathNavigator xPathNavigator = _xmlDocument.CreateNavigator().SelectSingleNode("/child::processing-instruction(\"mso-infoPathSolution\")");
				if (xPathNavigator != null)
				{
					string value = xPathNavigator.Value;
					CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
					int num = compareInfo.IndexOf(value, "language", CompareOptions.IgnoreCase);
					if (num != -1)
					{
						int num2 = compareInfo.IndexOf(value, "=", num, CompareOptions.IgnoreCase);
						if (num2 != -1)
						{
							int num3 = compareInfo.IndexOf(value, "\"", num2, CompareOptions.IgnoreCase);
							if (num3 != -1)
							{
								int num4 = compareInfo.IndexOf(value, "\"", num3 + 1, CompareOptions.IgnoreCase);
								text = value.Substring(num3 + 1, num4 - (num3 + 1));
							}
						}
					}
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = CultureInfo.CurrentCulture.Name;
		}
		return text;
	}

	public object getPreBody()
	{
		if (!string.IsNullOrEmpty(_intro) || !string.IsNullOrEmpty(_introSubmittedBy))
		{
			return GetPreBody(_intro, _introSubmittedBy);
		}
		return string.Empty;
	}

	internal static string GetPreBody(string intro, string introSubmittedBy)
	{
		return "<div style=\"word-wrap:break-word;color:windowtext;background:window;font-size:10.0pt;font-family:Tahoma;\" class=\"D38B7128-85A9-4481-A264-D05E46BC1B50\">" + SPHttpUtility.HtmlEncode(introSubmittedBy) + "<br/>" + SPHttpUtility.HtmlEncode(intro) + "<hr/></div>";
	}

	public static string getFileAttachmentHTML(XPathNavigator[] nodes)
	{
		XPathNavigator xPathNavigator = nodes[0];
		xPathNavigator.SetValue(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ControlNameFileAttachment));
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("@style");
		xPathNavigator2.SetValue("border:1 solid;padding:3px;mso-element:ip-textbox;" + xPathNavigator2.Value);
		return nodes[0].OuterXml;
	}

	public static string getHyperlinkBoxEmptyText()
	{
		return InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterHyperlinkBoxPrint);
	}

	public static object convertWidthToPx(string width)
	{
		if (width.EndsWith("px", StringComparison.Ordinal))
		{
			return width.Substring(0, width.Length - 2);
		}
		return width;
	}

	public static object convertHeightToPx(string height)
	{
		if (height.EndsWith("px", StringComparison.Ordinal))
		{
			return height.Substring(0, height.Length - 2);
		}
		return height;
	}

	public static object getObjectSnapshotUrl(string source, string controlId, string className)
	{
		return string.Empty;
	}
}
