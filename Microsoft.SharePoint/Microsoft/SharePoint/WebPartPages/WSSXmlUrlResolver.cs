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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DBE RID: 11710
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class WSSXmlUrlResolver : XmlUrlResolver, IDisposable
	{
		// Token: 0x0601C663 RID: 116323 RVA: 0x009B04C6 File Offset: 0x009AE6C6
		public WSSXmlUrlResolver(WebPart webPart, Hashtable hashTable)
		{
			this._webpart = webPart;
			this._hashTable = hashTable;
		}

		// Token: 0x0601C664 RID: 116324 RVA: 0x009B04DC File Offset: 0x009AE6DC
		public WSSXmlUrlResolver(WebPart webPart, Hashtable hashTable, bool addFileHash)
			: this(webPart, hashTable)
		{
			this._addFileHash = addFileHash;
		}

		// Token: 0x0601C665 RID: 116325 RVA: 0x009B04ED File Offset: 0x009AE6ED
		internal WSSXmlUrlResolver(WebPart webPart, Hashtable hashTable, bool addFileHash, bool useFileHash)
			: this(webPart, hashTable, addFileHash)
		{
			this._useFileHash = useFileHash;
		}

		// Token: 0x0601C666 RID: 116326 RVA: 0x009B0500 File Offset: 0x009AE700
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this._site != null)
			{
				this._site.Close();
				this._site = null;
			}
			this._webpart = null;
		}

		// Token: 0x0601C667 RID: 116327 RVA: 0x009B0524 File Offset: 0x009AE724
		private void AddToFileHash(string strFilePath, string relativePath)
		{
			if (this._hashTable != null)
			{
				if (this._useFileHash)
				{
					this._hashTable[relativePath] = new Pair("xsl", 0);
					return;
				}
				FileInfo fileInfo = new FileInfo(strFilePath);
				if (fileInfo.Exists)
				{
					this._hashTable[relativePath] = new Pair(fileInfo.LastWriteTime, 0);
				}
			}
		}

		// Token: 0x170093B9 RID: 37817
		// (get) Token: 0x0601C668 RID: 116328 RVA: 0x009B0590 File Offset: 0x009AE790
		private WebPart Part
		{
			get
			{
				if (this._webpart != null)
				{
					return this._webpart;
				}
				if (!string.IsNullOrEmpty(this._webUrl))
				{
					this._site = new SPSite(this._webUrl);
					this._webpart = new DataFormWebPart();
					this._webpart.Web = this._site.OpenWeb();
					return this._webpart;
				}
				if (this._forXlv)
				{
					this._webpart = new XsltListViewWebPart();
					((XsltListViewWebPart)this._webpart).Xsl = " ";
					return this._webpart;
				}
				return null;
			}
		}

		// Token: 0x0601C669 RID: 116329 RVA: 0x009B0624 File Offset: 0x009AE824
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
					this.allowFileAccess = true;
					if (this._addFileHash)
					{
						this.AddToFileHash(text, relativeUri);
					}
					return uri2;
				}
				throw new InvalidOperationException();
			}
			else if (relativeUri != null && relativeUri.StartsWith("~/"))
			{
				int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
				string text2 = SPUtility.GetVersionedGenericSetupPath("template\\", contextCompatibilityLevel);
				Uri uri3 = new Uri(text2);
				text2 += relativeUri.Substring(2);
				Uri uri4 = new Uri(text2);
				if (uri3.IsBaseOf(uri4))
				{
					this.allowFileAccess = true;
					if (this._addFileHash)
					{
						this.AddToFileHash(text2, relativeUri);
					}
					return uri4;
				}
				throw new InvalidOperationException();
			}
			else
			{
				if (relativeUri != null && relativeUri.Length > 0 && relativeUri[0] == '/' && baseUri == null)
				{
					Dictionary<string, Tuple<string, DateTime, byte>> dictionary = AppDomain.CurrentDomain.GetData("CustomizeXslDictionary") as Dictionary<string, Tuple<string, DateTime, byte>>;
					if (dictionary != null && dictionary.ContainsKey("SiteUrl"))
					{
						return base.ResolveUri(baseUri, dictionary["SiteUrl"].Item1 + relativeUri);
					}
					if (this.Part != null)
					{
						return base.ResolveUri(baseUri, this.Part.Web.Site.Url + relativeUri);
					}
				}
				else if (relativeUri != null && relativeUri.StartsWith("$") && this.Part != null)
				{
					DataFormWebPart dataFormWebPart = this.Part as DataFormWebPart;
					if (dataFormWebPart != null)
					{
						string text3 = relativeUri.Substring(1);
						string text4 = (string)dataFormWebPart.ParameterValues.Collection[text3];
						if (!string.IsNullOrEmpty(text4))
						{
							return this.ResolveUri((text4[0] == '/') ? null : baseUri, text4);
						}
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
						if ((uri5.Scheme == Uri.UriSchemeHttps || uri5.Scheme == Uri.UriSchemeHttp) && this.Part != null)
						{
							Uri uri6 = new Uri(this.Part.Web.Site.Url);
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
							ULS.SendTraceTag(575152322U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0} url not allowed in ResloveUri, you can contact farm admin to add the host name to SPFarm.AllowedSafeDomain", new object[] { relativeUri });
							throw new InvalidOperationException();
						}
					}
				}
				if (SPContext.Current == null || SPContext.Current.IsDesignTime || this.Part == null || this.Part.Page == null)
				{
					return base.ResolveUri(baseUri, relativeUri);
				}
				return base.ResolveUri(SPAlternateUrl.GetOriginalUriFromRequest(this.Part.Page.Request), relativeUri);
			}
		}

		// Token: 0x0601C66A RID: 116330 RVA: 0x009B0998 File Offset: 0x009AEB98
		private string GetMainXslFolderPath(int compatibilityLevel)
		{
			return string.Concat(new object[]
			{
				SPUtility.GetLayoutsSetupPath(compatibilityLevel),
				Path.DirectorySeparatorChar,
				"xsl",
				Path.DirectorySeparatorChar
			});
		}

		// Token: 0x0601C66B RID: 116331 RVA: 0x009B09E0 File Offset: 0x009AEBE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			if (absoluteUri != null)
			{
				if (!(absoluteUri.Scheme == Uri.UriSchemeHttp))
				{
					if (!(absoluteUri.Scheme == Uri.UriSchemeHttps))
					{
						goto IL_01AE;
					}
				}
				try
				{
					string text = null;
					Dictionary<string, Tuple<string, DateTime, byte>> dictionary = AppDomain.CurrentDomain.GetData("CustomizeXslDictionary") as Dictionary<string, Tuple<string, DateTime, byte>>;
					if (dictionary != null)
					{
						if (dictionary.ContainsKey(absoluteUri.AbsolutePath))
						{
							if (this._hashTable != null)
							{
								this._hashTable[absoluteUri.AbsoluteUri] = new Pair(dictionary[absoluteUri.AbsolutePath].Item2, dictionary[absoluteUri.AbsolutePath].Item3);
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
							ULS.SendTraceTag(7439565U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0} url not in known xsl", new object[] { absoluteUri.AbsolutePath });
						}
					}
					DateTime dateTime;
					byte b;
					if (this.Part != null && this.Part.TryToGetFileAndTimeLevelFromDatabase(absoluteUri, out text, out dateTime, out b))
					{
						if (this._hashTable != null && this.Part.Web != null)
						{
							this._hashTable[absoluteUri.AbsoluteUri] = new Pair(dateTime, b);
						}
						MemoryStream memoryStream2 = new MemoryStream();
						StreamWriter streamWriter2 = new StreamWriter(memoryStream2);
						streamWriter2.Write(text);
						streamWriter2.Flush();
						memoryStream2.Position = 0L;
						return memoryStream2;
					}
					goto IL_027C;
				}
				catch (Exception)
				{
					goto IL_027C;
				}
			}
			IL_01AE:
			if (!this.allowFileAccess)
			{
				throw new InvalidOperationException();
			}
			XsltListViewWebPart xsltListViewWebPart = this.Part as XsltListViewWebPart;
			if (xsltListViewWebPart != null && !DataFormWebPart.XSL_DEBUGGING_ENABLED && absoluteUri != null && absoluteUri.LocalPath != null)
			{
				SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
				int num = ((contextSite == null) ? 15 : contextSite.CompatibilityLevel);
				string mainXslFolderPath = this.GetMainXslFolderPath(num);
				if (string.Compare(absoluteUri.LocalPath, 0, mainXslFolderPath, 0, mainXslFolderPath.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					XPathNavigator xpathNavigator = this.ConvertGhostedXsl(absoluteUri.LocalPath, xsltListViewWebPart);
					if (xpathNavigator != null)
					{
						return xpathNavigator;
					}
				}
				else
				{
					ULS.SendTraceTag(561676U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "url not in mainXslFolderPath: " + absoluteUri.LocalPath });
				}
			}
			IL_027C:
			return base.GetEntity(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x0601C66C RID: 116332 RVA: 0x009B0C94 File Offset: 0x009AEE94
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
			return this.ConvertGhostedXsl(xmlDocument, lvwp, flag);
		}

		// Token: 0x0601C66D RID: 116333 RVA: 0x009B0D2C File Offset: 0x009AEF2C
		internal XPathNavigator ConvertGhostedXsl(XmlDocument dom, XsltListViewWebPart lvwp, bool isFldType)
		{
			try
			{
				this.xmlDocument = dom;
				this.mgr = new XmlNamespaceManager(this.xmlDocument.NameTable);
				this.mgr.AddNamespace("ddwrt", "http://schemas.microsoft.com/WebParts/v2/DataView/runtime");
				this.mgr.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
				XmlNode xmlNode = this.xmlDocument.SelectSingleNode("/xsl:stylesheet[@ddwrt:oob='true']", this.mgr);
				if (xmlNode == null)
				{
					return null;
				}
				if (lvwp.IsGhosted)
				{
					this.ConvertHtmlTags();
				}
				if (isFldType)
				{
					SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
					int num = ((contextSite == null) ? 15 : contextSite.CompatibilityLevel);
					lvwp.PreProcessCachedXSL(this.GetMainXslFolderPath(num), this.xmlDocument, this.mgr, "fldtypes", num);
					lvwp.PreProcessCachedXSL(this.GetMainXslFolderPath(num), this.xmlDocument, this.mgr, "vwstyles", num);
					if (lvwp.IsGhosted)
					{
						this.ConvertLinkTitleTemplate("xsl:apply-templates");
						this.CacheDuplicateDispEx();
						this.ConvertTemplateWithTag();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1768516967U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while transforming ghosted Xsl file: " + ex.ToString() });
				return null;
			}
			return this.xmlDocument.CreateNavigator();
		}

		// Token: 0x0601C66E RID: 116334 RVA: 0x009B0E88 File Offset: 0x009AF088
		private void ConvertHtmlTags()
		{
			string[] array = new string[] { "input" };
			foreach (string text in array)
			{
				XmlNodeList xmlNodeList = this.xmlDocument.SelectNodes("//" + text, this.mgr);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.ChildNodes.Count <= 0)
					{
						if (xmlNode.Attributes["ddwrt:insideECB"] != null)
						{
							xmlNode.Attributes.RemoveNamedItem("ddwrt:insideECB");
						}
						else
						{
							this.CreateXslTextNodes(xmlNode.ParentNode, xmlNode, xmlNode.OuterXml);
							xmlNode.ParentNode.RemoveChild(xmlNode);
						}
					}
				}
			}
		}

		// Token: 0x0601C66F RID: 116335 RVA: 0x009B0F84 File Offset: 0x009AF184
		private void ConvertLinkTitleTemplate(string nodeName)
		{
			XmlNode xmlNode = this.xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@ddwrt:ECB='Menu']", this.mgr);
			if (xmlNode != null)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode(".//table[@EventType and not(@CSrc)]");
				this.ConvertTableNode(xmlNode2.ParentNode, xmlNode2, nodeName);
				xmlNode2 = xmlNode.SelectSingleNode(".//div[@EventType and not(@CSrc)]");
				this.ConvertTableNode(xmlNode2.ParentNode, xmlNode2, nodeName);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0601C670 RID: 116336 RVA: 0x009B0FE8 File Offset: 0x009AF1E8
		private void ConvertTableNode(XmlNode templateNode, XmlNode tableNode, string nodeName)
		{
			if (tableNode == null)
			{
				throw new InvalidOperationException();
			}
			string outerXml = tableNode.OuterXml;
			XmlNode xmlNode = templateNode.SelectSingleNode(".//" + nodeName, this.mgr);
			int num = outerXml.IndexOf(nodeName, StringComparison.Ordinal);
			if (num > 0 && xmlNode != null)
			{
				this.CreateXslTextNodes(templateNode, tableNode, outerXml.Substring(0, num - 1));
				num = outerXml.IndexOf(nodeName, num + nodeName.Length, StringComparison.Ordinal);
				if (num > 0)
				{
					templateNode.InsertBefore(xmlNode, tableNode);
					this.CreateXslTextNodes(templateNode, tableNode, outerXml.Substring(num + nodeName.Length + 1));
					templateNode.RemoveChild(tableNode);
					return;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0601C671 RID: 116337 RVA: 0x009B1084 File Offset: 0x009AF284
		private void ConvertTemplateWithTag()
		{
			XmlNodeList xmlNodeList = this.xmlDocument.SelectNodes("/xsl:stylesheet/xsl:template[@ddwrt:tag]", this.mgr);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				this.TransformATag(xmlNode, xmlNode.Attributes["ddwrt:tag"].Value);
			}
			this.ConvertATagForHref("FieldRef_URLNoMenu_body");
			this.ConvertATagForHref("FieldRef_Computed_URLwMenu_body");
			this.ConvertATagForHref("FieldRef_Hyperlink_URL_body");
		}

		// Token: 0x0601C672 RID: 116338 RVA: 0x009B1128 File Offset: 0x009AF328
		private void ConvertATagForHref(string templateName)
		{
			XmlNode xmlNode = this.xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@name='" + templateName + "']", this.mgr);
			if (xmlNode != null)
			{
				this.ConvertATag(xmlNode.SelectSingleNode(".//a[@href='{$url}']"));
			}
		}

		// Token: 0x0601C673 RID: 116339 RVA: 0x009B116C File Offset: 0x009AF36C
		private void CacheDuplicateDispEx()
		{
			XmlNode xmlNode = this.xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@mode='Computed_DocIcon_body']", this.mgr);
			if (xmlNode != null)
			{
				XmlNode xmlNode2 = xmlNode.SelectSingleNode(".//a[not(@href='{$FolderCTID}')]");
				if (xmlNode2 != null && xmlNode2.Attributes["onclick"].Value == "return DispEx(this,event,'TRUE','FALSE','{$thisNode/@File_x0020_Type.url}','{$thisNode/@File_x0020_Type.progid}','{$XmlDefinition/List/@DefaultItemOpen}','{$thisNode/@HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon}','{$thisNode/@HTML_x0020_File_x0020_Type}','{$thisNode/@serverurl.progid}','{$thisNode/@CheckoutUser.id}','{$Userid}','{$XmlDefinition/List/@ForceCheckout}','{$thisNode/@IsCheckedoutToLocal}','{$thisNode/@PermMask}')")
				{
					xmlNode2.Attributes["onclick"].Value = "{$thisNode/@ecb.dispex}";
				}
			}
			XmlNode xmlNode3 = this.xmlDocument.SelectSingleNode("/xsl:stylesheet/xsl:template[@name='LinkFilenameNoMenu']", this.mgr);
			if (xmlNode3 != null)
			{
				XmlNode xmlNode4 = xmlNode3.SelectSingleNode(".//a[not(@href='{$FolderURL}')]");
				if (xmlNode4 != null && xmlNode4.Attributes["onclick"].Value == "return DispEx(this,event,'TRUE','FALSE','{$thisNode/@File_x0020_Type.url}','{$thisNode/@File_x0020_Type.progid}','{$XmlDefinition/List/@DefaultItemOpen}','{$thisNode/@HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon}','{$thisNode/@HTML_x0020_File_x0020_Type}','{$thisNode/@serverurl.progid}','{$thisNode/@CheckoutUser.id}','{$Userid}','{$XmlDefinition/List/@ForceCheckout}','{$thisNode/@IsCheckedoutToLocal}','{$thisNode/@PermMask}')")
				{
					xmlNode4.Attributes["onclick"].Value = "{$thisNode/@ecb.dispex}";
				}
			}
		}

		// Token: 0x0601C674 RID: 116340 RVA: 0x009B1244 File Offset: 0x009AF444
		private void ConvertATag(XmlNode aNode)
		{
			string outerXml = aNode.OuterXml;
			int num = outerXml.IndexOf('>');
			string text = outerXml.Substring(0, num + 1);
			int i = text.IndexOf('{');
			int num2 = 0;
			while (i > 0)
			{
				this.CreateXslTextNode(aNode.ParentNode, aNode, text.Substring(num2, i - num2));
				num2 = text.IndexOf("}", i, StringComparison.Ordinal);
				string text2 = text.Substring(i + 1, num2 - i - 1);
				if (text2 == "$url")
				{
					XmlNode xmlNode = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "call-template", "http://www.w3.org/1999/XSL/Transform");
					XmlAttribute xmlAttribute = this.xmlDocument.CreateAttribute("name");
					xmlAttribute.Value = "string-replace";
					xmlNode.Attributes.SetNamedItem(xmlAttribute);
					aNode.ParentNode.InsertBefore(xmlNode, aNode);
					XmlNode xmlNode2 = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
					xmlAttribute = this.xmlDocument.CreateAttribute("name");
					xmlAttribute.Value = "inputString";
					xmlNode2.Attributes.SetNamedItem(xmlAttribute);
					XmlAttribute xmlAttribute2 = this.xmlDocument.CreateAttribute("select");
					xmlAttribute2.Value = text2;
					xmlNode2.Attributes.SetNamedItem(xmlAttribute2);
					xmlNode.AppendChild(xmlNode2);
					XmlNode xmlNode3 = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
					xmlAttribute = this.xmlDocument.CreateAttribute("name");
					xmlAttribute.Value = "oldString";
					xmlNode3.Attributes.SetNamedItem(xmlAttribute);
					xmlNode3.InnerText = "\"";
					xmlNode.AppendChild(xmlNode3);
					XmlNode xmlNode4 = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "with-param", "http://www.w3.org/1999/XSL/Transform");
					xmlAttribute = this.xmlDocument.CreateAttribute("name");
					xmlAttribute.Value = "newString";
					xmlNode4.Attributes.SetNamedItem(xmlAttribute);
					xmlNode4.InnerText = "%22";
					xmlNode.AppendChild(xmlNode4);
				}
				else
				{
					this.CreateXslValueOfNode(this.xmlDocument, aNode.ParentNode, aNode, text2);
				}
				num2++;
				i = text.IndexOf("{", num2, StringComparison.Ordinal);
			}
			if (num2 < text.Length)
			{
				this.CreateXslTextNode(aNode.ParentNode, aNode, text.Substring(num2));
			}
			XmlNodeList childNodes = aNode.ChildNodes;
			num = outerXml.IndexOf("</" + aNode.Name + ">", num, StringComparison.Ordinal);
			if (num > 0)
			{
				int count = childNodes.Count;
				XmlNode xmlNode5 = aNode;
				for (int j = count - 1; j >= 0; j--)
				{
					xmlNode5 = aNode.ParentNode.InsertBefore(childNodes[j], xmlNode5);
				}
				this.CreateXslTextNodes(aNode.ParentNode, aNode, outerXml.Substring(num));
			}
			aNode.ParentNode.RemoveChild(aNode);
		}

		// Token: 0x0601C675 RID: 116341 RVA: 0x009B1534 File Offset: 0x009AF734
		private void TransformATag(XmlNode templateNode, string tagName)
		{
			if (templateNode != null)
			{
				XmlNode xmlNode = templateNode.SelectSingleNode(".//" + tagName + "[not(@href='{$FolderURL}')]", this.mgr);
				if (xmlNode == null)
				{
					throw new InvalidOperationException();
				}
				string outerXml = xmlNode.OuterXml;
				int num = outerXml.IndexOf('>');
				if (num > 0)
				{
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("xsl:if", this.mgr);
					if (xmlNodeList.Count > 0)
					{
						this.CreateXslTextNodes(xmlNode.ParentNode, xmlNode, outerXml.Substring(0, num));
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode2 = (XmlNode)obj;
							this.CreateXslIfNode(xmlNode.ParentNode, xmlNode, xmlNode2);
						}
						this.CreateXslTextNode(xmlNode.ParentNode, xmlNode, ">");
					}
					else
					{
						this.CreateXslTextNodes(xmlNode.ParentNode, xmlNode, outerXml.Substring(0, num + 1));
					}
					XmlNodeList childNodes = xmlNode.ChildNodes;
					num = outerXml.IndexOf("</" + tagName + ">", num);
					if (num > 0)
					{
						int count = childNodes.Count;
						XmlNode xmlNode3 = xmlNode;
						for (int i = count - 1; i >= 0; i--)
						{
							if (!(childNodes[i].Name == "xsl:if"))
							{
								xmlNode3 = xmlNode.ParentNode.InsertBefore(childNodes[i], xmlNode3);
							}
						}
						this.CreateXslTextNodes(xmlNode.ParentNode, xmlNode, outerXml.Substring(num));
					}
					xmlNode.ParentNode.RemoveChild(xmlNode);
					return;
				}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0601C676 RID: 116342 RVA: 0x009B16D4 File Offset: 0x009AF8D4
		private void CreateXslIfNode(XmlNode parentNode, XmlNode beforeNode, XmlNode oldIfNode)
		{
			XmlNode xmlNode = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "if", "http://www.w3.org/1999/XSL/Transform");
			XmlAttribute xmlAttribute = this.xmlDocument.CreateAttribute("test");
			xmlAttribute.Value = oldIfNode.Attributes["test"].Value;
			xmlNode.Attributes.SetNamedItem(xmlAttribute);
			parentNode.InsertBefore(xmlNode, beforeNode);
			XmlNode xmlNode2 = oldIfNode.SelectSingleNode("xsl:attribute", this.mgr);
			if (xmlNode2 == null || xmlNode2.Attributes["name"] == null)
			{
				throw new InvalidOperationException();
			}
			string text = " " + xmlNode2.Attributes["name"].Value;
			text += "=\"";
			text += xmlNode2.InnerText;
			text += "\"";
			this.CreateXslTextNode(xmlNode, null, text);
		}

		// Token: 0x0601C677 RID: 116343 RVA: 0x009B17BC File Offset: 0x009AF9BC
		private void CreateXslTextNodes(XmlNode templateNode, XmlNode beforeNode, string input)
		{
			int i = input.IndexOf('{');
			int num = 0;
			while (i > 0)
			{
				this.CreateXslTextNode(templateNode, beforeNode, input.Substring(num, i - num));
				num = input.IndexOf('}', i);
				this.CreateXslValueOfNode(this.xmlDocument, templateNode, beforeNode, input.Substring(i + 1, num - i - 1));
				num++;
				i = input.IndexOf('{', num);
			}
			if (num < input.Length)
			{
				this.CreateXslTextNode(templateNode, beforeNode, input.Substring(num));
			}
		}

		// Token: 0x0601C678 RID: 116344 RVA: 0x009B1838 File Offset: 0x009AFA38
		private void CreateXslTextNode(XmlNode templateNode, XmlNode beforeNode, string value)
		{
			XmlNode xmlNode = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "text", "http://www.w3.org/1999/XSL/Transform");
			XmlAttribute xmlAttribute = this.xmlDocument.CreateAttribute("disable-output-escaping");
			xmlAttribute.Value = "yes";
			xmlNode.Attributes.SetNamedItem(xmlAttribute);
			xmlNode.InnerText = value;
			templateNode.InsertBefore(xmlNode, beforeNode);
		}

		// Token: 0x0601C679 RID: 116345 RVA: 0x009B189C File Offset: 0x009AFA9C
		private void CreateXslValueOfNode(XmlDocument xmlDocument, XmlNode templateNode, XmlNode beforeNode, string value)
		{
			XmlNode xmlNode = this.xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "value-of", "http://www.w3.org/1999/XSL/Transform");
			XmlAttribute xmlAttribute = this.xmlDocument.CreateAttribute("select");
			xmlAttribute.Value = value;
			xmlNode.Attributes.SetNamedItem(xmlAttribute);
			templateNode.InsertBefore(xmlNode, beforeNode);
		}

		// Token: 0x040179DD RID: 96733
		public const string SITE_URL = "SiteUrl";

		// Token: 0x040179DE RID: 96734
		internal const string xslPrefix = "xsl";

		// Token: 0x040179DF RID: 96735
		internal const string ddwrtPrefix = "ddwrt";

		// Token: 0x040179E0 RID: 96736
		internal const string xslNamespace = "http://www.w3.org/1999/XSL/Transform";

		// Token: 0x040179E1 RID: 96737
		internal const string ddwrtNamespace = "http://schemas.microsoft.com/WebParts/v2/DataView/runtime";

		// Token: 0x040179E2 RID: 96738
		private const string xslApplyTemplates = "xsl:apply-templates";

		// Token: 0x040179E3 RID: 96739
		private const string onClickValue = "return DispEx(this,event,'TRUE','FALSE','{$thisNode/@File_x0020_Type.url}','{$thisNode/@File_x0020_Type.progid}','{$XmlDefinition/List/@DefaultItemOpen}','{$thisNode/@HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon}','{$thisNode/@HTML_x0020_File_x0020_Type}','{$thisNode/@serverurl.progid}','{$thisNode/@CheckoutUser.id}','{$Userid}','{$XmlDefinition/List/@ForceCheckout}','{$thisNode/@IsCheckedoutToLocal}','{$thisNode/@PermMask}')";

		// Token: 0x040179E4 RID: 96740
		private const string clickReplace = "{$thisNode/@ecb.dispex}";

		// Token: 0x040179E5 RID: 96741
		private WebPart _webpart;

		// Token: 0x040179E6 RID: 96742
		private SPSite _site;

		// Token: 0x040179E7 RID: 96743
		internal string _webUrl;

		// Token: 0x040179E8 RID: 96744
		internal bool _forXlv;

		// Token: 0x040179E9 RID: 96745
		private Hashtable _hashTable;

		// Token: 0x040179EA RID: 96746
		private bool allowFileAccess;

		// Token: 0x040179EB RID: 96747
		private bool _addFileHash;

		// Token: 0x040179EC RID: 96748
		private bool _useFileHash;

		// Token: 0x040179ED RID: 96749
		private XmlDocument xmlDocument;

		// Token: 0x040179EE RID: 96750
		private XmlNamespaceManager mgr;
	}
}
