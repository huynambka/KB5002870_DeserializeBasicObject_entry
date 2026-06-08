using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Web.Compilation;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E39 RID: 11833
	internal class WebPartImporter
	{
		// Token: 0x0601C9DD RID: 117213 RVA: 0x009C4558 File Offset: 0x009C2758
		protected WebPartImporter(SPWebPartManager manager, XmlReader reader, Uri webPartPageUri, SPWeb spWeb)
		{
			if (manager != null && spWeb != null && manager != spWeb.WebPartManager)
			{
				throw new ArgumentException();
			}
			this._manager = manager;
			this._webPartPageUri = webPartPageUri;
			this._xmlDocument = WebPartImporter.CreateXdoc(reader);
			this._webPartXml = this._xmlDocument.DocumentElement.OuterXml;
			this._xmlNamespace = this.CreateNamespaceManager(this._xmlDocument.DocumentElement.NamespaceURI);
			this._spWeb = spWeb;
			this._extension = ImportExtension.Dwp;
			if (this._xmlDocument != null)
			{
				XmlElement documentElement = this._xmlDocument.DocumentElement;
				if ("http://schemas.microsoft.com/WebPart/v2" == documentElement.NamespaceURI)
				{
					this._extension = ImportExtension.Dwp;
					return;
				}
				this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadXmlNamespace), this.CreateXPathExp(WebPartImporter.ParentNode.WebParts, "webPart"), false);
				if (string.Compare(this._namespaceURI, "http://schemas.microsoft.com/WebPart/v3") != 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownNamespace"));
				}
				this._extension = ImportExtension.WebPart;
			}
		}

		// Token: 0x0601C9DE RID: 117214 RVA: 0x009C4653 File Offset: 0x009C2853
		protected WebPartImporter(SPWebPartManager manager, XmlReader reader, Assembly assembly, string typeName, SPWeb spWeb)
			: this(manager, reader, null, spWeb)
		{
			this._assembly = assembly;
			this._typeName = typeName;
		}

		// Token: 0x1700949F RID: 38047
		// (get) Token: 0x0601C9DF RID: 117215 RVA: 0x009C466F File Offset: 0x009C286F
		internal string ZoneID
		{
			get
			{
				return this._zoneID;
			}
		}

		// Token: 0x170094A0 RID: 38048
		// (get) Token: 0x0601C9E0 RID: 117216 RVA: 0x009C4677 File Offset: 0x009C2877
		internal ImportExtension Extension
		{
			get
			{
				return this._extension;
			}
		}

		// Token: 0x170094A1 RID: 38049
		// (get) Token: 0x0601C9E1 RID: 117217 RVA: 0x009C467F File Offset: 0x009C287F
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x170094A2 RID: 38050
		// (get) Token: 0x0601C9E2 RID: 117218 RVA: 0x009C4687 File Offset: 0x009C2887
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x170094A3 RID: 38051
		// (get) Token: 0x0601C9E3 RID: 117219 RVA: 0x009C468F File Offset: 0x009C288F
		public WebPart ImportedWebPart
		{
			get
			{
				return this._webPart;
			}
		}

		// Token: 0x170094A4 RID: 38052
		// (get) Token: 0x0601C9E4 RID: 117220 RVA: 0x009C4697 File Offset: 0x009C2897
		public string ErrorMessage
		{
			get
			{
				return this._errorMessage;
			}
		}

		// Token: 0x170094A5 RID: 38053
		// (get) Token: 0x0601C9E5 RID: 117221 RVA: 0x009C469F File Offset: 0x009C289F
		private string ListViewGuid
		{
			get
			{
				return this._listViewGuid;
			}
		}

		// Token: 0x170094A6 RID: 38054
		// (get) Token: 0x0601C9E6 RID: 117222 RVA: 0x009C46A8 File Offset: 0x009C28A8
		internal bool IsIncludedFilterChanged
		{
			get
			{
				return this._webPart != null && this._webPart is WebPart && this._isIncludedFilterValue != null && string.Compare(((WebPart)this._webPart).AuthorizationFilter, this._isIncludedFilterValue, true, CultureInfo.InvariantCulture) != 0;
			}
		}

		// Token: 0x0601C9E7 RID: 117223 RVA: 0x009C46FC File Offset: 0x009C28FC
		private XmlNamespaceManager CreateNamespaceManager(string ns)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(this._xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wp", ns);
			xmlNamespaceManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
			xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
			return xmlNamespaceManager;
		}

		// Token: 0x0601C9E8 RID: 117224 RVA: 0x009C4747 File Offset: 0x009C2947
		protected void RemoveNode(XmlNode xnode)
		{
			xnode.ParentNode.RemoveChild(xnode);
		}

		// Token: 0x0601C9E9 RID: 117225 RVA: 0x009C4758 File Offset: 0x009C2958
		private string CreateXPathExpHelper(string prefix, string elem)
		{
			return string.Format(CultureInfo.InvariantCulture, "/{0}:{1}", new object[] { prefix, elem });
		}

		// Token: 0x0601C9EA RID: 117226 RVA: 0x009C4784 File Offset: 0x009C2984
		protected string CreateXPathExp(string nodeName)
		{
			return this.CreateXPathExp(nodeName, null);
		}

		// Token: 0x0601C9EB RID: 117227 RVA: 0x009C4790 File Offset: 0x009C2990
		protected string CreateXPathExp(string nodeName, string attributeName)
		{
			string text = this.CreateXPathExpHelper("wp", "WebPart");
			if (nodeName != null)
			{
				text += this.CreateXPathExpHelper("wp", nodeName);
			}
			if (attributeName != null)
			{
				text = text + "/@" + attributeName;
			}
			return text;
		}

		// Token: 0x0601C9EC RID: 117228 RVA: 0x009C47D5 File Offset: 0x009C29D5
		protected string CreateXPathExp(WebPartImporter.ParentNode parentNode, string nodeName)
		{
			return this.CreateXPathExp(parentNode, nodeName, null);
		}

		// Token: 0x0601C9ED RID: 117229 RVA: 0x009C47E0 File Offset: 0x009C29E0
		protected string CreateXPathExp(WebPartImporter.ParentNode parentNode, string nodeName, string attributeName)
		{
			return this.CreateXPathExp(parentNode, "wpv3", nodeName, attributeName);
		}

		// Token: 0x0601C9EE RID: 117230 RVA: 0x009C47F0 File Offset: 0x009C29F0
		protected string CreateXPathExp(WebPartImporter.ParentNode parentNode, string nodePrefix, string nodeName, string attributeName)
		{
			string text = this.CreateXPathExpHelper("wpv3", "webPart");
			text = text.Substring(1);
			switch (parentNode)
			{
			case WebPartImporter.ParentNode.WebParts:
				nodeName = null;
				break;
			case WebPartImporter.ParentNode.MetaData:
				text += this.CreateXPathExpHelper("wpv3", "metaData");
				break;
			case WebPartImporter.ParentNode.Data:
				text += this.CreateXPathExpHelper("wpv3", "data");
				text += this.CreateXPathExpHelper("wpv3", "properties");
				break;
			}
			if (nodeName != null)
			{
				text += this.CreateXPathExpHelper(nodePrefix, nodeName);
			}
			if (attributeName != null)
			{
				text = text + "/@" + attributeName;
			}
			return text;
		}

		// Token: 0x0601C9EF RID: 117231 RVA: 0x009C48A0 File Offset: 0x009C2AA0
		protected void ProcessNodes(WebPartImporter.ProcessNode fixupNode, string xpath, bool deleteProcessedNodes)
		{
			int num = 0;
			foreach (object obj in this._xmlDocument.DocumentElement.SelectNodes(xpath, this._xmlNamespace))
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (num > 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
				}
				if (fixupNode != null)
				{
					fixupNode(xmlNode);
				}
				if (deleteProcessedNodes && xmlNode.NodeType != XmlNodeType.Attribute)
				{
					this.RemoveNode(xmlNode);
				}
				num++;
			}
		}

		// Token: 0x0601C9F0 RID: 117232 RVA: 0x009C493C File Offset: 0x009C2B3C
		protected void AddElement(string name, string value)
		{
			XmlElement xmlElement = this._xmlDocument.CreateElement(name, "http://schemas.microsoft.com/WebPart/v2");
			xmlElement.InnerText = value;
			this._xmlDocument.DocumentElement.AppendChild(xmlElement);
		}

		// Token: 0x0601C9F1 RID: 117233 RVA: 0x009C4974 File Offset: 0x009C2B74
		private void ProcessWebPartID(XmlNode xnode)
		{
			XmlAttribute xmlAttribute = (XmlAttribute)xnode;
			this._listViewGuid = xmlAttribute.Value;
		}

		// Token: 0x0601C9F2 RID: 117234 RVA: 0x009C4994 File Offset: 0x009C2B94
		private void ReadAssembly(XmlNode xnode)
		{
			this._assemblyName = xnode.InnerText;
		}

		// Token: 0x0601C9F3 RID: 117235 RVA: 0x009C49A2 File Offset: 0x009C2BA2
		private void ReadIsIncludedFilter(XmlNode xnode)
		{
			this._isIncludedFilterValue = xnode.InnerText;
		}

		// Token: 0x0601C9F4 RID: 117236 RVA: 0x009C49B0 File Offset: 0x009C2BB0
		private void ReadTypeName(XmlNode xnode)
		{
			this._typeName = xnode.InnerText;
		}

		// Token: 0x0601C9F5 RID: 117237 RVA: 0x009C49C0 File Offset: 0x009C2BC0
		private void ParseTypeName(XmlNode xnode)
		{
			this._typeName = xnode.InnerText;
			int num = this._typeName.IndexOf(',') + 1;
			if (num >= 1)
			{
				this._assemblyName = this._typeName.Substring(num);
			}
		}

		// Token: 0x0601C9F6 RID: 117238 RVA: 0x009C49FF File Offset: 0x009C2BFF
		private void ReadImportErrorMessage(XmlNode xnode)
		{
			this._importErrorMessage = xnode.InnerText;
		}

		// Token: 0x0601C9F7 RID: 117239 RVA: 0x009C4A0D File Offset: 0x009C2C0D
		private void ReadXmlNamespace(XmlNode xnode)
		{
			this._namespaceURI = xnode.NamespaceURI;
		}

		// Token: 0x0601C9F8 RID: 117240 RVA: 0x009C4A1C File Offset: 0x009C2C1C
		private void ReadSolutiondId(XmlNode xSolutionElement)
		{
			if (xSolutionElement != null)
			{
				XmlNodeList xmlNodeList = xSolutionElement.SelectNodes("@SolutionId | @sp:SolutionId", this._xmlNamespace);
				bool flag = false;
				if (xmlNodeList != null)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						string namespaceOfPrefix = xmlNode.GetNamespaceOfPrefix(xmlNode.Prefix);
						if (!string.IsNullOrEmpty(namespaceOfPrefix) && namespaceOfPrefix.Equals("http://schemas.microsoft.com/sharepoint/"))
						{
							if (flag)
							{
								throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
							}
							this._solutionId = xmlNode.Value;
							flag = true;
						}
					}
				}
				if (flag)
				{
					Guid guid = new Guid(this._solutionId);
					double num = 0.0;
					bool flag2 = true;
					SPUserCodeSolutionPackage.GetSolutionInfo(this._spWeb.Site, null, guid, SPSolutionLevel.Active, out this._solutionHash, out this._solutionValidatorsHash, out this._solutionValidationErrorUrl, out this._solutionValidationErrorMessage, out num, out flag2);
				}
			}
		}

		// Token: 0x0601C9F9 RID: 117241 RVA: 0x009C4B20 File Offset: 0x009C2D20
		private void QualifyTypeName(XmlNode xnode)
		{
			xnode.Value = this._type.AssemblyQualifiedName;
		}

		// Token: 0x0601C9FA RID: 117242 RVA: 0x009C4B34 File Offset: 0x009C2D34
		protected virtual void ProcessDwpFile()
		{
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ProcessWebPartID), this.CreateXPathExp(null, "__WebPartId"), true);
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadAssembly), this.CreateXPathExp("Assembly"), true);
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadTypeName), this.CreateXPathExp("TypeName"), true);
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadIsIncludedFilter), this.CreateXPathExp("IsIncludedFilter"), true);
		}

		// Token: 0x0601C9FB RID: 117243 RVA: 0x009C4BBC File Offset: 0x009C2DBC
		private void ProcessWebPartFile()
		{
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ParseTypeName), this.CreateXPathExp(WebPartImporter.ParentNode.MetaData, "type", "name"), false);
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadImportErrorMessage), this.CreateXPathExp(WebPartImporter.ParentNode.MetaData, "importErrorMessage"), false);
			this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadSolutiondId), this.CreateXPathExp(WebPartImporter.ParentNode.MetaData, "sp", "Solution", null), false);
		}

		// Token: 0x0601C9FC RID: 117244 RVA: 0x009C4C34 File Offset: 0x009C2E34
		private void ReadMissingAssembly(XmlNode xnode)
		{
			if (xnode.InnerText != null && xnode.InnerText.Length != 0)
			{
				this._missingAssembly = xnode.InnerText;
				if (this._missingAssembly.Length > 1024)
				{
					this._missingAssembly = this._missingAssembly.Substring(0, 1024);
					return;
				}
			}
			else
			{
				this._missingAssembly = WebPartPageResource.GetString("DefaultMissingAssemblyError", new object[] { this._assemblyName });
			}
		}

		// Token: 0x170094A7 RID: 38055
		// (get) Token: 0x0601C9FD RID: 117245 RVA: 0x009C4CAD File Offset: 0x009C2EAD
		private bool SafeControlCheckEnabled
		{
			get
			{
				return this._manager == null || !this._manager.DisableSafeControlsCheck;
			}
		}

		// Token: 0x0601C9FE RID: 117246 RVA: 0x009C4CC8 File Offset: 0x009C2EC8
		private void CreateWebPart(bool clearConnections)
		{
			try
			{
				bool flag = ImportExtension.WebPart == this._extension;
				if (flag)
				{
					this.ProcessWebPartFile();
				}
				else
				{
					this.ProcessDwpFile();
					if (this._assembly == null)
					{
						if (this._assemblyName == null)
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("NullAssemblyName"));
						}
						if (this._assemblyName.Length == 0)
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("EmptyAssemblyName"));
						}
					}
				}
				if (this._typeName == null)
				{
					string text;
					if (flag)
					{
						text = WebPartPageResource.GetString("NullTypeName", new object[] { "type", "webpart" });
					}
					else
					{
						text = WebPartPageResource.GetString("NullTypeName", new object[] { "TypeName", "dwp" });
					}
					throw new WebPartPageUserException(text);
				}
				if (this._typeName.Length == 0)
				{
					string text2;
					if (flag)
					{
						text2 = WebPartPageResource.GetString("EmptyTypeName", new object[] { "type", "webpart" });
					}
					else
					{
						text2 = WebPartPageResource.GetString("EmptyTypeName", new object[] { "TypeName", "dwp" });
					}
					throw new WebPartPageUserException(WebPartPageResource.GetString(text2));
				}
				if (null == this._assembly)
				{
					if (!string.IsNullOrEmpty(this._solutionId))
					{
						Guid guid = new Guid(this._solutionId);
						this._webPart = SPUserCodeWebPartRemoteExecutionHelper.ImportUserCodeWebPart(this._spWeb, this._manager, guid, this._solutionHash, this._solutionValidatorsHash, this._solutionValidationErrorUrl, this._solutionValidationErrorMessage, this._webPartXml);
						if (this._webPart == null)
						{
							if (string.IsNullOrEmpty(this._errorMessage))
							{
								this._errorMessage = WebPartPageResource.GetString("DefaultImportErrorMessage");
							}
							throw new WebPartPageUserException(this._errorMessage);
						}
						return;
					}
					else
					{
						try
						{
							if (this.SafeControlCheckEnabled)
							{
								this._assembly = SPAssemblyLoader.LoadForObjectModel(this._spWeb.Site, this._assemblyName);
							}
							else
							{
								this._assembly = SPAssemblyLoader.Load(this._assemblyName);
							}
						}
						catch
						{
						}
					}
				}
				int num = this._typeName.IndexOf(',');
				bool flag2 = num > -1;
				if (flag2 && null != this._assembly)
				{
					this._typeName = this._typeName.Substring(0, num);
				}
				this._type = this.GetTypeForObjectModel(this._assembly, this._typeName);
				if (null == this._assembly && null != this._type)
				{
					this._assembly = this._type.Assembly;
				}
				if (null == this._assembly)
				{
					this.ProcessNodes(new WebPartImporter.ProcessNode(this.ReadMissingAssembly), this.CreateXPathExp("MissingAssembly"), false);
					if (!string.IsNullOrEmpty(this._missingAssembly))
					{
						throw new WebPartPageUserException(this._missingAssembly);
					}
					if (!string.IsNullOrEmpty(this._importErrorMessage))
					{
						throw new WebPartPageUserException(this._importErrorMessage);
					}
					throw new WebPartPageUserException(WebPartPageResource.GetString("DefaultImportErrorMessage"));
				}
				else
				{
					if (null == this._type)
					{
						throw new SafeControls.UnsafeControlException();
					}
					if (this.SafeControlCheckEnabled)
					{
						string text3 = null;
						if (!this._spWeb.SafeControls.IsSafeControl(this._spWeb.IsAppWeb, this._type, out text3))
						{
							throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text3));
						}
						if (!this._spWeb.AllowContributorsToEditScriptableParts && !this._spWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) && !this._spWeb.SafeControls.SafeAgainstScript(this._type, out text3))
						{
							throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(text3));
						}
					}
					if (flag)
					{
						if (this._type != null && SPWebPartManager.GetEffectiveWebPartType(this._type, SerializationTarget.Export) != EffectiveWebPartType.AspNet)
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartFormatInvalidForType"));
						}
						if (!flag2)
						{
							this.ProcessNodes(new WebPartImporter.ProcessNode(this.QualifyTypeName), this.CreateXPathExp(WebPartImporter.ParentNode.MetaData, "type", "name"), false);
						}
						foreach (object obj in this._xmlDocument.DocumentElement.SelectNodes(this.CreateXPathExp(WebPartImporter.ParentNode.Data, "property"), this._xmlNamespace))
						{
							XmlNode xmlNode = (XmlNode)obj;
							XmlAttribute xmlAttribute = xmlNode.Attributes["name"];
							if (xmlNode.NodeType == XmlNodeType.Element && xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value) && !string.IsNullOrEmpty(xmlNode.InnerText) && string.Compare(xmlAttribute.Value, "Title", StringComparison.Ordinal) != 0 && string.Compare(xmlAttribute.Value, "Description", StringComparison.Ordinal) != 0 && string.Compare(xmlAttribute.Value, "ImportErrorMessage", StringComparison.Ordinal) != 0 && xmlNode.InnerText.Contains("$Resources"))
							{
								MemberInfo[] member = this._type.GetMember(xmlAttribute.Value);
								if (member.Length != 0)
								{
									PropertyInfo propertyInfo = (PropertyInfo)member[0];
									if (!(Attribute.GetCustomAttribute(propertyInfo, typeof(MultilingualAttribute), true) is MultilingualAttribute))
									{
										xmlNode.InnerText = SPUtility.GetLocalizedString(xmlNode.InnerText, null, this._spWeb.Language);
									}
								}
							}
						}
						this._webPartXml = this._xmlDocument.DocumentElement.OuterXml;
						using (StringReader stringReader = new StringReader(this._webPartXml))
						{
							XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							this._zoneID = "TopZone";
							try
							{
								SPAssemblyLoader.SetSiteForAssemblyResolveEvent(this._spWeb.Site);
								this._webPart = this._manager.ImportWebPartBase(xmlTextReader, this._importErrorMessage);
							}
							finally
							{
								SPAssemblyLoader.SetSiteForAssemblyResolveEvent(null);
							}
						}
					}
					else
					{
						if (this._type == typeof(ListViewWebPart))
						{
							this._xmlNamespace.AddNamespace("lvwp", "http://schemas.microsoft.com/WebPart/v2/ListView");
							foreach (object obj2 in this._xmlDocument.DocumentElement.SelectNodes(this.CreateXPathExpHelper("wp", "WebPart") + "/lvwp:ViewFlag", this._xmlNamespace))
							{
								XmlNode xmlNode2 = (XmlNode)obj2;
								this.RemoveNode(xmlNode2);
							}
							if (this._xmlDocument.DocumentElement.SelectSingleNode(this.CreateXPathExpHelper("wp", "WebPart") + "/lvwp:ListViewXml", this._xmlNamespace) == null && this.ListViewGuid != null)
							{
								XmlElement xmlElement = this._xmlDocument.CreateElement("ListViewXml", "http://schemas.microsoft.com/WebPart/v2/ListView");
								string text4;
								this._spWeb.Request.GetUncustomizedDefaultView(this._spWeb.Url, this.ListViewGuid, out text4);
								xmlElement.InnerText = text4;
								this._xmlDocument.DocumentElement.AppendChild(xmlElement);
							}
							this._xmlNamespace.RemoveNamespace("lvwp", "http://schemas.microsoft.com/WebPart/v2/ListView");
						}
						if (this.SafeControlCheckEnabled)
						{
							TypeCacheEntry typeCacheEntry = this._spWeb.TypeCache[this._type, this._spWeb.IsAppWeb, !this.SafeControlCheckEnabled];
							this._xmlNamespace.AddNamespace("wpunknownprop", "http://schemas.microsoft.com/WebPart/Unknown");
							foreach (object obj3 in this._xmlDocument.DocumentElement.SelectNodes(this.CreateXPathExpHelper("wp", "WebPart") + "/wpunknownprop:*", this._xmlNamespace))
							{
								XmlNode xmlNode3 = (XmlNode)obj3;
								if (xmlNode3.NodeType == XmlNodeType.Element)
								{
									TypeCacheEntry.PropertyMapping propertyMapping = typeCacheEntry.Namespaces[xmlNode3.LocalName.ToLower(CultureInfo.InvariantCulture)] as TypeCacheEntry.PropertyMapping;
									if (propertyMapping != null)
									{
										XmlElement xmlElement2 = this._xmlDocument.CreateElement(propertyMapping.PropertyName, propertyMapping.Namespace);
										xmlElement2.InnerText = xmlNode3.InnerText;
										xmlNode3.ParentNode.ReplaceChild(xmlElement2, xmlNode3);
									}
								}
							}
							this._xmlNamespace.RemoveNamespace("wpunknownprop", "http://schemas.microsoft.com/WebPart/Unknown");
						}
						foreach (object obj4 in this._xmlDocument.DocumentElement.SelectNodes(this.CreateXPathExpHelper("wp", "WebPart") + "/*", this._xmlNamespace))
						{
							XmlNode xmlNode4 = (XmlNode)obj4;
							if (xmlNode4.NodeType == XmlNodeType.Element && !string.IsNullOrEmpty(xmlNode4.InnerText) && string.Compare(xmlNode4.LocalName, "Title", StringComparison.Ordinal) != 0 && string.Compare(xmlNode4.LocalName, "Description", StringComparison.Ordinal) != 0 && string.Compare(xmlNode4.LocalName, "ImportErrorMessage", StringComparison.Ordinal) != 0 && xmlNode4.InnerText.Contains("$Resources"))
							{
								MemberInfo[] member2 = this._type.GetMember(xmlNode4.LocalName);
								if (member2.Length != 0)
								{
									PropertyInfo propertyInfo2 = (PropertyInfo)member2[0];
									if (!(Attribute.GetCustomAttribute(propertyInfo2, typeof(MultilingualAttribute), true) is MultilingualAttribute))
									{
										xmlNode4.InnerText = SPUtility.GetLocalizedString(xmlNode4.InnerText, null, this._spWeb.Language);
									}
								}
							}
						}
						StringWriter stringWriter = new StringWriter();
						XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
						this._xmlDocument.WriteTo(xmlTextWriter);
						string text5 = stringWriter.ToString();
						if (!this.SafeControlCheckEnabled)
						{
							XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text5));
							xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
							XmlSerializer xmlSerializer = this._spWeb.TypeCache[this._type, this._spWeb.IsAppWeb, !this.SafeControlCheckEnabled].XmlSerializer;
							this._webPart = (WebPart)xmlSerializer.Deserialize(xmlTextReader2);
							WebPart.DoPostDeserializationTasks((WebPart)this._webPart, this._manager, null, null);
						}
						else
						{
							this._webPart = WebPart.Parse(text5, this._type, null, this._spWeb);
						}
						this.ImportPostProcess(clearConnections);
					}
				}
			}
			catch (Exception ex)
			{
				if (this._assemblyName == null)
				{
					ULS.SendTraceTag(946615396U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error importing WebPart. {0}", new object[] { ex.Message });
				}
				else if (this._typeName == null)
				{
					ULS.SendTraceTag(946615397U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error importing WebPart. Assembly {0}. {1}", new object[]
					{
						(this._assemblyName != null) ? this._assemblyName : string.Empty,
						ex.Message
					});
				}
				else
				{
					ULS.SendTraceTag(946615398U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error importing WebPart. Assembly {0}, TypeName. {1}. {2}", new object[]
					{
						(this._assemblyName != null) ? this._assemblyName : string.Empty,
						(this._typeName != null) ? this._typeName : string.Empty,
						ex.Message
					});
				}
				throw;
			}
		}

		// Token: 0x0601C9FF RID: 117247 RVA: 0x009C58CC File Offset: 0x009C3ACC
		private Type GetTypeForObjectModel(Assembly assembly, string typeName)
		{
			return WebPartImporter.GetTypeForObjectModel(assembly, typeName, this._spWeb, this.SafeControlCheckEnabled);
		}

		// Token: 0x0601CA00 RID: 117248 RVA: 0x009C58E4 File Offset: 0x009C3AE4
		internal static Type GetTypeForObjectModel(Assembly assembly, string typeName, SPWeb spWeb, bool safeControlEnabled)
		{
			Type type;
			if (null == assembly)
			{
				type = Type.GetType(typeName);
				if (null == type)
				{
					type = BuildManager.GetType(typeName, false);
				}
				if (null == type)
				{
					if (safeControlEnabled)
					{
						type = spWeb.SafeControls.GetTypeFromSafeAssembly(typeName);
					}
					else
					{
						type = SPAssemblyLoader.GetTypeForBinAssembly(spWeb.Site, typeName);
					}
				}
			}
			else
			{
				type = assembly.GetType(typeName, false, true);
			}
			return type;
		}

		// Token: 0x0601CA01 RID: 117249 RVA: 0x009C5948 File Offset: 0x009C3B48
		private void ImportPostProcess(bool clearConnections)
		{
			WebPart webPart = this._webPart as WebPart;
			if (webPart != null)
			{
				if (this._isIncludedFilterValue != null)
				{
					webPart.AuthorizationFilter = this._isIncludedFilterValue;
				}
				if (clearConnections)
				{
					webPart.Connections = string.Empty;
					webPart.ConnectionID = Guid.Empty;
				}
			}
			ListViewWebPart listViewWebPart = this._webPart as ListViewWebPart;
			if (listViewWebPart != null)
			{
				listViewWebPart.ViewGuid = this.ListViewGuid;
			}
		}

		// Token: 0x0601CA02 RID: 117250 RVA: 0x009C59AC File Offset: 0x009C3BAC
		internal static WebPartImporter Import(SPWebPartManager manager, XmlReader reader, bool clearConnections, SPWeb spWeb)
		{
			return WebPartImporter.Import(manager, reader, clearConnections, (spWeb == null) ? null : new Uri(spWeb.DefaultUrl), spWeb);
		}

		// Token: 0x0601CA03 RID: 117251 RVA: 0x009C59C8 File Offset: 0x009C3BC8
		internal static WebPartImporter Import(SPWebPartManager manager, XmlReader reader, bool clearConnections, Uri webPartPageUri, SPWeb spWeb)
		{
			if (manager != null && spWeb != null && manager != spWeb.WebPartManager)
			{
				throw new ArgumentException();
			}
			WebPartImporter webPartImporter = new WebPartImporter(manager, reader, webPartPageUri, spWeb);
			webPartImporter.CreateWebPart(clearConnections);
			return webPartImporter;
		}

		// Token: 0x0601CA04 RID: 117252 RVA: 0x009C5A00 File Offset: 0x009C3C00
		internal static WebPartImporter ImportFromNamespace(SPWebPartManager manager, string webPartXml, bool clearConnections, Type type, SPWeb spWeb)
		{
			if (manager != null && spWeb != null && manager != spWeb.WebPartManager)
			{
				throw new ArgumentException();
			}
			StringReader stringReader = new StringReader(webPartXml);
			WebPartImporter webPartImporter = new WebPartImporter(manager, new XmlTextReader(stringReader)
			{
				DtdProcessing = DtdProcessing.Prohibit
			}, type.Assembly, type.FullName, spWeb);
			webPartImporter.CreateWebPart(clearConnections);
			return webPartImporter;
		}

		// Token: 0x0601CA05 RID: 117253 RVA: 0x009C5A58 File Offset: 0x009C3C58
		private static XmlDocument CreateXdoc(XmlReader reader)
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.Load(reader);
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CanNotParseDWP"));
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			if (documentElement.NamespaceURI == "urn:schemas-microsoft-com:webpart:")
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("OldNamespaceError"));
			}
			if (!string.IsNullOrEmpty(documentElement.NamespaceURI) && documentElement.NamespaceURI != "http://schemas.microsoft.com/WebPart/v2")
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("UnknownNamespace"));
			}
			return xmlDocument;
		}

		// Token: 0x0601CA06 RID: 117254 RVA: 0x009C5AF0 File Offset: 0x009C3CF0
		public string CreateDwp()
		{
			if (this.ImportedWebPart is WebPart)
			{
				WebPart webPart = this.ImportedWebPart as WebPart;
				string text = webPart.WriteXml();
				string text2 = string.Format("<{0}>{1}</{2}><{3}>{4}</{5}>", new object[] { "Assembly", this.AssemblyName, "Assembly", "TypeName", this.TypeName, "TypeName" });
				return text.Insert(text.IndexOf("</WebPart>"), text2);
			}
			return null;
		}

		// Token: 0x04017E81 RID: 97921
		protected const string Prefix = "wp";

		// Token: 0x04017E82 RID: 97922
		protected const string PrefixV3 = "wpv3";

		// Token: 0x04017E83 RID: 97923
		protected const string PrefixSharePoint = "sp";

		// Token: 0x04017E84 RID: 97924
		protected Uri _webPartPageUri;

		// Token: 0x04017E85 RID: 97925
		protected Type _type;

		// Token: 0x04017E86 RID: 97926
		protected string _typeName;

		// Token: 0x04017E87 RID: 97927
		protected Assembly _assembly;

		// Token: 0x04017E88 RID: 97928
		protected string _assemblyName;

		// Token: 0x04017E89 RID: 97929
		protected string _isIncludedFilterValue;

		// Token: 0x04017E8A RID: 97930
		protected WebPart _webPart;

		// Token: 0x04017E8B RID: 97931
		protected string _listViewGuid;

		// Token: 0x04017E8C RID: 97932
		protected string _webPartXml;

		// Token: 0x04017E8D RID: 97933
		protected XmlDocument _xmlDocument;

		// Token: 0x04017E8E RID: 97934
		protected XmlNamespaceManager _xmlNamespace;

		// Token: 0x04017E8F RID: 97935
		private SPWeb _spWeb;

		// Token: 0x04017E90 RID: 97936
		private SPWebPartManager _manager;

		// Token: 0x04017E91 RID: 97937
		private ImportExtension _extension;

		// Token: 0x04017E92 RID: 97938
		private string _zoneID;

		// Token: 0x04017E93 RID: 97939
		private string _importErrorMessage;

		// Token: 0x04017E94 RID: 97940
		private string _missingAssembly;

		// Token: 0x04017E95 RID: 97941
		private string _errorMessage;

		// Token: 0x04017E96 RID: 97942
		private string _namespaceURI;

		// Token: 0x04017E97 RID: 97943
		private string _solutionId;

		// Token: 0x04017E98 RID: 97944
		private string _solutionHash;

		// Token: 0x04017E99 RID: 97945
		private string _solutionValidatorsHash;

		// Token: 0x04017E9A RID: 97946
		private string _solutionValidationErrorUrl;

		// Token: 0x04017E9B RID: 97947
		private string _solutionValidationErrorMessage;

		// Token: 0x02002E3A RID: 11834
		// (Invoke) Token: 0x0601CA08 RID: 117256
		protected delegate void ProcessNode(XmlNode xnode);

		// Token: 0x02002E3B RID: 11835
		protected enum ParentNode
		{
			// Token: 0x04017E9D RID: 97949
			WebParts,
			// Token: 0x04017E9E RID: 97950
			MetaData,
			// Token: 0x04017E9F RID: 97951
			Data
		}
	}
}
