using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Hosting;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WSSXmlUrlResolver : XmlUrlResolver, IDisposable
{
	public const string SITE_URL = "SiteUrl";

	internal const string xslPrefix = "xsl";

	internal const string ddwrtPrefix = "ddwrt";

	internal const string xslNamespace = "http://www.w3.org/1999/XSL/Transform";

	internal const string ddwrtNamespace = "http://schemas.microsoft.com/WebParts/v2/DataView/runtime";

	private const string xslApplyTemplates = "xsl:apply-templates";

	private const string onClickValue = "return DispEx(this,event,'TRUE','FALSE','{$thisNode/@File_x0020_Type.url}','{$thisNode/@File_x0020_Type.progid}','{$XmlDefinition/List/@DefaultItemOpen}','{$thisNode/@HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon}','{$thisNode/@HTML_x0020_File_x0020_Type}','{$thisNode/@serverurl.progid}','{$thisNode/@CheckoutUser.id}','{$Userid}','{$XmlDefinition/List/@ForceCheckout}','{$thisNode/@IsCheckedoutToLocal}','{$thisNode/@PermMask}')";

	private const string clickReplace = "{$thisNode/@ecb.dispex}";

	private WebPart _webpart;

	private SPSite _site;

	internal string _webUrl;

	internal bool _forXlv;

	private Hashtable _hashTable;

	private bool allowFileAccess;

	private bool _addFileHash;

	private bool _useFileHash;

	private XmlDocument xmlDocument;

	private XmlNamespaceManager mgr;

	private WebPart Part
	{
		get
		{
			if (_webpart != null)
			{
				return _webpart;
			}
			if (!string.IsNullOrEmpty(_webUrl))
			{
				_site = new SPSite(_webUrl);
				_webpart = new DataFormWebPart();
				_webpart.Web = _site.OpenWeb();
				return _webpart;
			}
			if (_forXlv)
			{
				_webpart = new XsltListViewWebPart();
				((XsltListViewWebPart)_webpart).Xsl = " ";
				return _webpart;
			}
			return null;
		}
	}

	public WSSXmlUrlResolver(WebPart webPart, Hashtable hashTable)
	{
		_webpart = webPart;
		_hashTable = hashTable;
	}

	public WSSXmlUrlResolver(WebPart webPart, Hashtable hashTable, bool addFileHash)
		: this(webPart, hashTable)
	{
		_addFileHash = addFileHash;
	}

	internal WSSXmlUrlResolver(WebPart webPart, Hashtable hashTable, bool addFileHash, bool useFileHash)
		: this(webPart, hashTable, addFileHash)
	{
		_useFileHash = useFileHash;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (_site != null)
		{
			_site.Close();
			_site = null;
		}
		_webpart = null;
	}

	private void AddToFileHash(string strFilePath, string relativePath)
	{
		if (_hashTable == null)
		{
			return;
		}
		if (_useFileHash)
		{
			_hashTable[relativePath] = new Pair("xsl", (byte)0);
			return;
		}
		FileInfo fileInfo = new FileInfo(strFilePath);
		if (fileInfo.Exists)
		{
			_hashTable[relativePath] = new Pair(fileInfo.LastWriteTime, (byte)0);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override Uri ResolveUri(Uri baseUri, string relativeUri)
	{
		if (relativeUri != null)
		{
			relativeUri = relativeUri.Trim();
		}
		if (relativeUri != null && relativeUri.StartsWith("/_layouts/"))
		{
			Uri uri = new Uri(SPUtility.GetGenericSetupPathBase());
			string text = HostingEnvironment.MapPath(relativeUri);
			Uri uri2 = new Uri(text);
			if (uri.IsBaseOf(uri2))
			{
				allowFileAccess = true;
				if (_addFileHash)
				{
					AddToFileHash(text, relativeUri);
				}
				return uri2;
			}
			throw new InvalidOperationException();
		}
		if (relativeUri != null && relativeUri.StartsWith("~/"))
		{
			int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\", contextCompatibilityLevel);
			Uri uri3 = new Uri(versionedGenericSetupPath);
			versionedGenericSetupPath += relativeUri.Substring(2);
			Uri uri4 = new Uri(versionedGenericSetupPath);
			if (uri3.IsBaseOf(uri4))
			{
				allowFileAccess = true;
				if (_addFileHash)
				{
					AddToFileHash(versionedGenericSetupPath, relativeUri);
				}
				return uri4;
			}
			throw new InvalidOperationException();
		}
		if (relativeUri != null && relativeUri.Length > 0 && relativeUri[0] == '/' && baseUri == null)
		{
			if (AppDomain.CurrentDomain.GetData("CustomizeXslDictionary") is Dictionary<string, Tuple<string, DateTime, byte>> dictionary && dictionary.ContainsKey("SiteUrl"))
			{
				return base.ResolveUri(baseUri, dictionary["SiteUrl"].Item1 + relativeUri);
			}
			if (Part != null)
			{
				return base.ResolveUri(baseUri, Part.Web.Site.Url + relativeUri);
			}
		}
		else if (relativeUri != null && relativeUri.StartsWith("$") && Part != null && Part is DataFormWebPart dataFormWebPart)
		{
			string key = relativeUri.Substring(1);
			string text2 = (string)dataFormWebPart.ParameterValues.Collection[key];
			if (!string.IsNullOrEmpty(text2))
			{
				return ResolveUri((text2[0] == '/') ? null : baseUri, text2);
			}
		}
		if (SPUtility.IsAbsoluteUrl(relativeUri))
		{
			Uri uri5 = new Uri(relativeUri);
			bool flag = false;
			if (uri5.Scheme == Uri.UriSchemeFile && !uri5.IsUnc && uri5.IsFile && !string.IsNullOrEmpty(uri5.LocalPath) && uri5.LocalPath.EndsWith(".xsl", StringComparison.OrdinalIgnoreCase) && uri5.LocalPath.IndexOf("\\template\\layouts\\xsl\\", StringComparison.OrdinalIgnoreCase) > 0)
			{
				flag = true;
			}
			if (!flag)
			{
				if ((uri5.Scheme == Uri.UriSchemeHttps || uri5.Scheme == Uri.UriSchemeHttp) && Part != null)
				{
					Uri uri6 = new Uri(Part.Web.Site.Url);
					if (uri6.Authority == uri5.Authority)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					try
					{
						if (SPFarm.Local.AllowedSafeDomain.Contains(uri5.Host))
						{
							flag = true;
						}
					}
					catch (Exception)
					{
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(575152322u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0} url not allowed in ResloveUri, you can contact farm admin to add the host name to SPFarm.AllowedSafeDomain", relativeUri);
					throw new InvalidOperationException();
				}
			}
		}
		if (SPContext.Current == null || SPContext.Current.IsDesignTime || Part == null || Part.Page == null)
		{
			return base.ResolveUri(baseUri, relativeUri);
		}
		return base.ResolveUri(SPAlternateUrl.GetOriginalUriFromRequest(Part.Page.Request), relativeUri);
	}

	private string GetMainXslFolderPath(int compatibilityLevel)
	{
		return SPUtility.GetLayoutsSetupPath(compatibilityLevel) + Path.DirectorySeparatorChar + "xsl" + Path.DirectorySeparatorChar;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
	{
		if (absoluteUri != null && (absoluteUri.Scheme == Uri.UriSchemeHttp || absoluteUri.Scheme == Uri.UriSchemeHttps))
		{
			try
			{
				string output = null;
				if (AppDomain.CurrentDomain.GetData("CustomizeXslDictionary") is Dictionary<string, Tuple<string, DateTime, byte>> dictionary)
				{
					if (dictionary.ContainsKey(absoluteUri.AbsolutePath))
					{
						if (_hashTable != null)
						{
							_hashTable[absoluteUri.AbsoluteUri] = new Pair(dictionary[absoluteUri.AbsolutePath].Item2, dictionary[absoluteUri.AbsolutePath].Item3);
						}
						MemoryStream memoryStream = new MemoryStream();
						StreamWriter streamWriter = new StreamWriter(memoryStream);
						streamWriter.Write(dictionary[absoluteUri.AbsolutePath].Item1);
						streamWriter.Flush();
						memoryStream.Position = 0L;
						return memoryStream;
					}
					if (dictionary.Count > 0)
					{
						ULS.SendTraceTag(7439565u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0} url not in known xsl", absoluteUri.AbsolutePath);
					}
				}
				if (Part != null && Part.TryToGetFileAndTimeLevelFromDatabase(absoluteUri, out output, out var modifiedTime, out var level))
				{
					if (_hashTable != null && Part.Web != null)
					{
						_hashTable[absoluteUri.AbsoluteUri] = new Pair(modifiedTime, level);
					}
					MemoryStream memoryStream2 = new MemoryStream();
					StreamWriter streamWriter2 = new StreamWriter(memoryStream2);
					streamWriter2.Write(output);
					streamWriter2.Flush();
					memoryStream2.Position = 0L;
					return memoryStream2;
				}
			}
			catch (Exception)
			{
			}
		}
		else
		{
			if (!allowFileAccess)
			{
				throw new InvalidOperationException();
			}
			if (Part is XsltListViewWebPart lvwp && !DataFormWebPart.XSL_DEBUGGING_ENABLED && absoluteUri != null && absoluteUri.LocalPath != null)
			{
				int compatibilityLevel = SPControl.GetContextSite(HttpContext.Current)?.CompatibilityLevel ?? 15;
				string mainXslFolderPath = GetMainXslFolderPath(compatibilityLevel);
				if (string.Compare(absoluteUri.LocalPath, 0, mainXslFolderPath, 0, mainXslFolderPath.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					XPathNavigator xPathNavigator = ConvertGhostedXsl(absoluteUri.LocalPath, lvwp);
					if (xPathNavigator != null)
					{
						return xPathNavigator;
					}
				}
				else
				{
					ULS.SendTraceTag(561676u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "url not in mainXslFolderPath: " + absoluteUri.LocalPath);
				}
			}
		}
		return base.GetEntity(absoluteUri, role, ofObjectToReturn);
	}

	private XPathNavigator ConvertGhostedXsl(string filePath, XsltListViewWebPart lvwp)
	{
		bool flag = filePath.EndsWith(Path.AltDirectorySeparatorChar + "fldtypes.xsl", StringComparison.OrdinalIgnoreCase) || filePath.EndsWith(Path.DirectorySeparatorChar + "fldtypes.xsl", StringComparison.OrdinalIgnoreCase);
		if (!lvwp.IsGhosted && !flag)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(filePath))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return ConvertGhostedXsl(xmlDocument, lvwp, flag);
	}

	internal XPathNavigator ConvertGhostedXsl(XmlDocument dom, XsltListViewWebPart lvwp, bool isFldType)
	{
		try
		{
			xmlDocument = dom;
			mgr = new XmlNamespaceManager(xmlDocument.NameTable);
			mgr.AddNamespace("ddwrt", "http://schemas.microsoft.com/WebParts/v2/DataView/runtime");
			mgr.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsl:stylesheet[@ddwrt:oob='true']", mgr);
			if (xmlNode == null)
			{
				return null;
			}
			if (lvwp.IsGhosted)
			{
				ConvertHtmlTags();
			}
			if (isFldType)
			{
				int compatibilityLevel = SPControl.GetContextSite(HttpContext.Current)?.CompatibilityLevel ?? 15;
				lvwp.PreProcessCachedXSL(GetMainXslFolderPath(compatibilityLevel), xmlDocument, mgr, "fldtypes", compatibilityLevel);
				lvwp.PreProcessCachedXSL(GetMainXslFolderPath(compatibilityLevel), xmlDocument, mgr, "vwstyles", compatibilityLevel);
				if (lvwp.IsGhosted)
				{
					ConvertLinkTitleTemplate("xsl:apply-templates");
					CacheDuplicateDispEx();
					ConvertTemplateWithTag();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1768516967u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while transforming ghosted Xsl file: " + ex.ToString());
			return null;
		}
		return xmlDocument.CreateNavigator();
	}

	private void ConvertHtmlTags()
	{
		string[] array = new string[1] { "input" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//" + text, mgr);
			foreach (XmlNode item in xmlNodeList)
			{
				if (item.ChildNodes.Count <= 0)
				{
					if (item.Attributes["ddwrt:insideECB"] != null)
					{
						item.Attributes.RemoveNamedItem("ddwrt:insideECB");
						continue;
					}
					CreateXslTextNodes(item.ParentNode, item, item.OuterXml);
					item.ParentNode.RemoveChild(item);
				}
			}
		}
	}

	private void ConvertLinkTitleTemplate(string nodeName)
	{
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@ddwrt:ECB='Menu']", mgr);
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(".//table[@EventType and not(@CSrc)]");
			ConvertTableNode(xmlNode2.ParentNode, xmlNode2, nodeName);
			xmlNode2 = xmlNode.SelectSingleNode(".//div[@EventType and not(@CSrc)]");
			ConvertTableNode(xmlNode2.ParentNode, xmlNode2, nodeName);
			return;
		}
		throw new InvalidOperationException();
	}

	private void ConvertTableNode(XmlNode templateNode, XmlNode tableNode, string nodeName)
	{
		if (tableNode == null)
		{
			throw new InvalidOperationException();
		}
		string outerXml = tableNode.OuterXml;
		XmlNode xmlNode = templateNode.SelectSingleNode(".//" + nodeName, mgr);
		int num = outerXml.IndexOf(nodeName, StringComparison.Ordinal);
		if (num > 0 && xmlNode != null)
		{
			CreateXslTextNodes(templateNode, tableNode, outerXml.Substring(0, num - 1));
			num = outerXml.IndexOf(nodeName, num + nodeName.Length, StringComparison.Ordinal);
			if (num > 0)
			{
				templateNode.InsertBefore(xmlNode, tableNode);
				CreateXslTextNodes(templateNode, tableNode, outerXml.Substring(num + nodeName.Length + 1));
				templateNode.RemoveChild(tableNode);
				return;
			}
		}
		throw new InvalidOperationException();
	}

	private void ConvertTemplateWithTag()
	{
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/xsl:stylesheet/xsl:template[@ddwrt:tag]", mgr);
		foreach (XmlNode item in xmlNodeList)
		{
			TransformATag(item, item.Attributes["ddwrt:tag"].Value);
		}
		ConvertATagForHref("FieldRef_URLNoMenu_body");
		ConvertATagForHref("FieldRef_Computed_URLwMenu_body");
		ConvertATagForHref("FieldRef_Hyperlink_URL_body");
	}

	private void ConvertATagForHref(string templateName)
	{
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@name='" + templateName + "']", mgr);
		if (xmlNode != null)
		{
			ConvertATag(xmlNode.SelectSingleNode(".//a[@href='{$url}']"));
		}
	}

	private void CacheDuplicateDispEx()
	{
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@mode='Computed_DocIcon_body']", mgr);
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode(".//a[not(@href='{$FolderCTID}')]");
			if (xmlNode2 != null && xmlNode2.Attributes["onclick"].Value == "return DispEx(this,event,'TRUE','FALSE','{$thisNode/@File_x0020_Type.url}','{$thisNode/@File_x0020_Type.progid}','{$XmlDefinition/List/@DefaultItemOpen}','{$thisNode/@HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon}','{$thisNode/@HTML_x0020_File_x0020_Type}','{$thisNode/@serverurl.progid}','{$thisNode/@CheckoutUser.id}','{$Userid}','{$XmlDefinition/List/@ForceCheckout}','{$thisNode/@IsCheckedoutToLocal}','{$thisNode/@PermMask}')")
			{
				xmlNode2.Attributes["onclick"].Value = "{$thisNode/@ecb.dispex}";
			}
		}
		XmlNode xmlNode3 = xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@name='LinkFilenameNoMenu']", mgr);
		if (xmlNode3 != null)
		{
			XmlNode xmlNode4 = xmlNode3.SelectSingleNode(".//a[not(@href='{$FolderURL}')]");
			if (xmlNode4 != null && xmlNode4.Attributes["onclick"].Value == "return DispEx(this,event,'TRUE','FALSE','{$thisNode/@File_x0020_Type.url}','{$thisNode/@File_x0020_Type.progid}','{$XmlDefinition/List/@DefaultItemOpen}','{$thisNode/@HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon}','{$thisNode/@HTML_x0020_File_x0020_Type}','{$thisNode/@serverurl.progid}','{$thisNode/@CheckoutUser.id}','{$Userid}','{$XmlDefinition/List/@ForceCheckout}','{$thisNode/@IsCheckedoutToLocal}','{$thisNode/@PermMask}')")
			{
				xmlNode4.Attributes["onclick"].Value = "{$thisNode/@ecb.dispex}";
			}
		}
	}

	private void ConvertATag(XmlNode aNode)
	{
		string outerXml = aNode.OuterXml;
		int num = outerXml.IndexOf('>');
		string text = outerXml.Substring(0, num + 1);
		int num2 = text.IndexOf('{');
		int num3 = 0;
		while (num2 > 0)
		{
			CreateXslTextNode(aNode.ParentNode, aNode, text.Substring(num3, num2 - num3));
			num3 = text.IndexOf("}", num2, StringComparison.Ordinal);
			string text2 = text.Substring(num2 + 1, num3 - num2 - 1);
			if (text2 == "$url")
			{
				XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "call-template", "http://www.w3.org/1999/XSL/Transform");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("name");
				xmlAttribute.Value = "string-replace";
				xmlNode.Attributes.SetNamedItem(xmlAttribute);
				aNode.ParentNode.InsertBefore(xmlNode, aNode);
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
				xmlAttribute = xmlDocument.CreateAttribute("name");
				xmlAttribute.Value = "inputString";
				xmlNode2.Attributes.SetNamedItem(xmlAttribute);
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("select");
				xmlAttribute2.Value = text2;
				xmlNode2.Attributes.SetNamedItem(xmlAttribute2);
				xmlNode.AppendChild(xmlNode2);
				XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
				xmlAttribute = xmlDocument.CreateAttribute("name");
				xmlAttribute.Value = "oldString";
				xmlNode3.Attributes.SetNamedItem(xmlAttribute);
				xmlNode3.InnerText = "\"";
				xmlNode.AppendChild(xmlNode3);
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
				xmlAttribute = xmlDocument.CreateAttribute("name");
				xmlAttribute.Value = "newString";
				xmlNode4.Attributes.SetNamedItem(xmlAttribute);
				xmlNode4.InnerText = "%22";
				xmlNode.AppendChild(xmlNode4);
			}
			else
			{
				CreateXslValueOfNode(xmlDocument, aNode.ParentNode, aNode, text2);
			}
			num3++;
			num2 = text.IndexOf("{", num3, StringComparison.Ordinal);
		}
		if (num3 < text.Length)
		{
			CreateXslTextNode(aNode.ParentNode, aNode, text.Substring(num3));
		}
		XmlNodeList childNodes = aNode.ChildNodes;
		num = outerXml.IndexOf("</" + aNode.Name + ">", num, StringComparison.Ordinal);
		if (num > 0)
		{
			int count = childNodes.Count;
			XmlNode refChild = aNode;
			for (int num4 = count - 1; num4 >= 0; num4--)
			{
				refChild = aNode.ParentNode.InsertBefore(childNodes[num4], refChild);
			}
			CreateXslTextNodes(aNode.ParentNode, aNode, outerXml.Substring(num));
		}
		aNode.ParentNode.RemoveChild(aNode);
	}

	private void TransformATag(XmlNode templateNode, string tagName)
	{
		if (templateNode != null)
		{
			XmlNode xmlNode = templateNode.SelectSingleNode(".//" + tagName + "[not(@href='{$FolderURL}')]", mgr);
			if (xmlNode == null)
			{
				throw new InvalidOperationException();
			}
			string outerXml = xmlNode.OuterXml;
			int num = outerXml.IndexOf('>');
			if (num > 0)
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("xsl:if", mgr);
				if (xmlNodeList.Count > 0)
				{
					CreateXslTextNodes(xmlNode.ParentNode, xmlNode, outerXml.Substring(0, num));
					foreach (XmlNode item in xmlNodeList)
					{
						CreateXslIfNode(xmlNode.ParentNode, xmlNode, item);
					}
					CreateXslTextNode(xmlNode.ParentNode, xmlNode, ">");
				}
				else
				{
					CreateXslTextNodes(xmlNode.ParentNode, xmlNode, outerXml.Substring(0, num + 1));
				}
				XmlNodeList childNodes = xmlNode.ChildNodes;
				num = outerXml.IndexOf("</" + tagName + ">", num);
				if (num > 0)
				{
					int count = childNodes.Count;
					XmlNode refChild = xmlNode;
					for (int num2 = count - 1; num2 >= 0; num2--)
					{
						if (!(childNodes[num2].Name == "xsl:if"))
						{
							refChild = xmlNode.ParentNode.InsertBefore(childNodes[num2], refChild);
						}
					}
					CreateXslTextNodes(xmlNode.ParentNode, xmlNode, outerXml.Substring(num));
				}
				xmlNode.ParentNode.RemoveChild(xmlNode);
				return;
			}
		}
		throw new InvalidOperationException();
	}

	private void CreateXslIfNode(XmlNode parentNode, XmlNode beforeNode, XmlNode oldIfNode)
	{
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "if", "http://www.w3.org/1999/XSL/Transform");
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("test");
		xmlAttribute.Value = oldIfNode.Attributes["test"].Value;
		xmlNode.Attributes.SetNamedItem(xmlAttribute);
		parentNode.InsertBefore(xmlNode, beforeNode);
		XmlNode xmlNode2 = oldIfNode.SelectSingleNode("xsl:attribute", mgr);
		if (xmlNode2 == null || xmlNode2.Attributes["name"] == null)
		{
			throw new InvalidOperationException();
		}
		string text = " " + xmlNode2.Attributes["name"].Value;
		text += "=\"";
		text += xmlNode2.InnerText;
		text += "\"";
		CreateXslTextNode(xmlNode, null, text);
	}

	private void CreateXslTextNodes(XmlNode templateNode, XmlNode beforeNode, string input)
	{
		int num = input.IndexOf('{');
		int num2 = 0;
		while (num > 0)
		{
			CreateXslTextNode(templateNode, beforeNode, input.Substring(num2, num - num2));
			num2 = input.IndexOf('}', num);
			CreateXslValueOfNode(xmlDocument, templateNode, beforeNode, input.Substring(num + 1, num2 - num - 1));
			num2++;
			num = input.IndexOf('{', num2);
		}
		if (num2 < input.Length)
		{
			CreateXslTextNode(templateNode, beforeNode, input.Substring(num2));
		}
	}

	private void CreateXslTextNode(XmlNode templateNode, XmlNode beforeNode, string value)
	{
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "text", "http://www.w3.org/1999/XSL/Transform");
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("disable-output-escaping");
		xmlAttribute.Value = "yes";
		xmlNode.Attributes.SetNamedItem(xmlAttribute);
		xmlNode.InnerText = value;
		templateNode.InsertBefore(xmlNode, beforeNode);
	}

	private void CreateXslValueOfNode(XmlDocument xmlDocument, XmlNode templateNode, XmlNode beforeNode, string value)
	{
		XmlNode xmlNode = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "value-of", "http://www.w3.org/1999/XSL/Transform");
		XmlAttribute xmlAttribute = this.xmlDocument.CreateAttribute("select");
		xmlAttribute.Value = value;
		xmlNode.Attributes.SetNamedItem(xmlAttribute);
		templateNode.InsertBefore(xmlNode, beforeNode);
	}
}
