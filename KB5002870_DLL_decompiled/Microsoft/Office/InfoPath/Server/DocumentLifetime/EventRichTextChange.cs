using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;
using HTMLCHECKERLib;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventRichTextChange : EventChange
{
	private const int MaxRecursiveDepth = 100;

	private static List<string> _htmlElementsToRemove = CreateListOfElementToRemove();

	internal override EventType Type => EventType.RichTextChange;

	internal EventRichTextChange()
	{
	}

	private static List<string> CreateListOfElementToRemove()
	{
		List<string> list = new List<string>();
		list.Add("applet".ToUpperInvariant());
		list.Add("area".ToUpperInvariant());
		list.Add("basefont".ToUpperInvariant());
		list.Add("bdo".ToUpperInvariant());
		list.Add("bgsound".ToUpperInvariant());
		list.Add("embed".ToUpperInvariant());
		list.Add("fieldset".ToUpperInvariant());
		list.Add("form".ToUpperInvariant());
		list.Add("frame".ToUpperInvariant());
		list.Add("frameset".ToUpperInvariant());
		list.Add("iframe".ToUpperInvariant());
		list.Add("legend".ToUpperInvariant());
		list.Add("marquee".ToUpperInvariant());
		list.Add("object".ToUpperInvariant());
		list.Add("param".ToUpperInvariant());
		list.Add("q".ToUpperInvariant());
		list.Add("ruby".ToUpperInvariant());
		list.Add("script".ToUpperInvariant());
		list.Add("textarea".ToUpperInvariant());
		return list;
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		XPathNavigator editableNode = bindingServices.CreateNavigator(nodeById);
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(_controlId);
		if (snippetElementById != null && snippetElementById.FormattingInfo != null)
		{
			string text = snippetElementById.FormattingInfo.Unformat(_newValue);
			if (GenericUtils.IsDatatypeValid(snippetElementById, text))
			{
				_newValue = text;
			}
		}
		if (document.Browser.RootBrowserType != BrowserType.IE)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSRICHTEXTPLAINTEXTCONVERT);
		}
		SetValue(editableNode, _newValue);
	}

	internal static string CloseEmptyHtmlTagsForXhtml(string html)
	{
		string pattern = "(?<tag><\\s*(?:br|hr|img)[^>]*)(?<!/\\s*)>";
		string replacement = "${tag} />";
		Regex regex = new Regex(pattern);
		return regex.Replace(html, replacement);
	}

	internal static string HtmlToCleanXHtml(string html, bool makeDomCompatible)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (string.IsNullOrEmpty(html))
		{
			return html;
		}
		XMLPProcessorClass val = new XMLPProcessorClass();
		IHTMLtoXHTML val2 = (IHTMLtoXHTML)(object)val;
		string text = "";
		if (val2 != null)
		{
			try
			{
				string safeHtmlStandardSecurity = SafeHtml.GetSafeHtmlStandardSecurity(html);
				string text2 = CloseEmptyHtmlTagsForXhtml(safeHtmlStandardSecurity);
				if (makeDomCompatible)
				{
					string xhtml = val2.Convert(text2);
					return XHTMLFixer(xhtml);
				}
				return safeHtmlStandardSecurity;
			}
			catch
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSRICHTEXTCONVERTFAILURE);
				throw;
			}
		}
		throw new InvalidOperationException();
	}

	internal new static void SetValue(XPathNavigator editableNode, string newValue)
	{
		if (!string.IsNullOrEmpty(newValue))
		{
			XmlUtils.RemoveXsiNil(editableNode);
			if (!newValue.Contains("<"))
			{
				XPathNavigator xPathNavigator = editableNode.Clone();
				xPathNavigator.MoveToChild(XPathNodeType.Text);
				if (xPathNavigator.Value == newValue)
				{
					return;
				}
			}
			string innerXml = HtmlToCleanXHtml(newValue, makeDomCompatible: true);
			editableNode.InnerXml = innerXml;
			return;
		}
		if (editableNode.NodeType == XPathNodeType.Attribute)
		{
			editableNode.SetValue(string.Empty);
			return;
		}
		XPathNavigator xPathNavigator2 = editableNode.Clone();
		while (xPathNavigator2.MoveToFirstChild())
		{
			xPathNavigator2.DeleteSelf();
			xPathNavigator2.MoveTo(editableNode);
		}
		if (editableNode.NodeType != XPathNodeType.Element)
		{
			return;
		}
		using (new InfoPathXmlDocument.InternalBehaviorPermitted(((IGetXmlDocument)editableNode).OwningDocument, permitInternalBehavior: true))
		{
			SetToNilIfAppropriate(editableNode);
		}
	}

	private static string XHTMLFixer(string xhtml)
	{
		string text = xhtml.Replace("&nbsp;", "&#160;");
		if (!RichTextBox.ContainsRichText(text))
		{
			return text;
		}
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.PreserveWhitespace = true;
		safeXmlDocument.SafeLoadXml(text);
		XmlNode xmlNode = safeXmlDocument.SelectSingleNode("/html[count(*) = 1]/div[contains(@class, 'ExternalClass') and count(*) = 1]");
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("html[count(*) = 1]/div[contains(@class, 'ExternalClass') and count(*) = 1]");
			while (xmlNode2 != null)
			{
				xmlNode = xmlNode2;
				try
				{
					xmlNode2 = xmlNode.SelectSingleNode("html[count(*) = 1]/div[contain(@class, 'ExternalClass') and count(*) = 1]");
				}
				catch
				{
					break;
				}
			}
			if (xmlNode.ChildNodes.Count == 1 && xmlNode.FirstChild.NodeType == XmlNodeType.Element)
			{
				safeXmlDocument.SafeLoadXml(xmlNode.InnerXml);
			}
			else
			{
				safeXmlDocument.SafeLoadXml("<html>" + xmlNode.InnerXml + "</html>");
			}
		}
		List<XmlNode> list = new List<XmlNode>();
		ULS.SendTraceTag(1831892346u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Entering event rich text change.");
		try
		{
			XHTMLFixerDomRecurser(list, safeXmlDocument.DocumentElement, 0);
		}
		finally
		{
			ULS.SendTraceTag(1831892528u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Leaving event rich text change.");
		}
		foreach (XmlNode item in list)
		{
			if (_htmlElementsToRemove.Contains(item.Name.ToUpperInvariant()))
			{
				item.ParentNode.RemoveChild(item);
			}
			else if (item.NodeType == XmlNodeType.Element && item.ParentNode.NodeType == XmlNodeType.Document)
			{
				XmlAttribute xmlAttribute = safeXmlDocument.CreateAttribute("xmlns");
				xmlAttribute.Value = "http://www.w3.org/1999/xhtml";
				item.Attributes.Append(xmlAttribute);
				xmlAttribute = safeXmlDocument.CreateAttribute("xml:space", "http://www.w3.org/XML/1998/namespace");
				xmlAttribute.Value = "preserve";
				item.Attributes.Append(xmlAttribute);
			}
			else if (item.Name == "a")
			{
				if (item.Attributes["target"] == null)
				{
					XmlAttribute xmlAttribute2 = safeXmlDocument.CreateAttribute("target");
					xmlAttribute2.Value = "_blank";
					item.Attributes.Append(xmlAttribute2);
				}
				else if (string.IsNullOrEmpty(item.Attributes["target"].Value) || item.Attributes["target"].Value.ToLowerInvariant() == "_self")
				{
					item.Attributes["target"].Value = "_blank";
				}
			}
		}
		string text2 = safeXmlDocument.InnerXml;
		string text3 = "</p>";
		string text4 = "</div>";
		if (text2.Contains(text3))
		{
			text2 = RichTextPromotionFix(text3, text2);
		}
		if (text2.Contains(text4))
		{
			text2 = RichTextPromotionFix(text4, text2);
		}
		return text2;
	}

	private static string RichTextPromotionFix(string tag, string docXml)
	{
		string[] separator = new string[1] { tag };
		string value = tag + "\n";
		string[] array = docXml.Split(separator, StringSplitOptions.None);
		string[] array2 = new string[array.Length];
		string empty = string.Empty;
		int num = 0;
		string[] array3 = array;
		foreach (string text in array3)
		{
			empty = (array[0].Equals(text) ? text : (text.StartsWith("\n") ? text.Insert(0, tag) : text.Insert(0, value)));
			array2[num] = empty;
			num++;
		}
		return string.Join(string.Empty, array2);
	}

	private static void XHTMLFixerDomRecurser(List<XmlNode> nodeList, XmlElement element, int recursiveDepth)
	{
		if (recursiveDepth > 100)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.XmlRichTextStackOverflow);
		}
		if (element == null)
		{
			return;
		}
		nodeList.Add(element);
		foreach (XmlNode childNode in element.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				XHTMLFixerDomRecurser(nodeList, childNode as XmlElement, recursiveDepth + 1);
			}
		}
		foreach (XmlNode attribute in element.Attributes)
		{
			attribute.Value = HttpEncodingUtility.HtmlAttributeDecode(attribute.Value);
			attribute.Value = attribute.Value.Replace("&apos;", "'");
		}
	}

	private static void SetToNilIfAppropriate(XPathNavigator element)
	{
		if (element.NodeType == XPathNodeType.Element)
		{
			XmlUtils.AddXsiNilToElementIfNillable(element);
		}
	}
}
