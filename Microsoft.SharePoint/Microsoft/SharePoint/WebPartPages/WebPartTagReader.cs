using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FC0 RID: 12224
	internal class WebPartTagReader
	{
		// Token: 0x0601D97B RID: 121211 RVA: 0x00A321B8 File Offset: 0x00A303B8
		public WebPartTagReader(SPWebPartManager manager, Uri webPartPageUri, string assemblyName, string partNamespace, string webPartTag, string storageKeyString, SPWeb spWeb)
		{
			this._storageKeyString = storageKeyString;
			this._tag = webPartTag;
			this._spWeb = spWeb;
			this._manager = manager;
			this._partNamespace = partNamespace;
			this._assembly = SPAssemblyLoader.LoadForObjectModel(spWeb.Site, assemblyName);
			this.ParseWebPartTag();
		}

		// Token: 0x1700983B RID: 38971
		// (get) Token: 0x0601D97C RID: 121212 RVA: 0x00A3220B File Offset: 0x00A3040B
		public WebPart WebPart
		{
			get
			{
				return this._webPart;
			}
		}

		// Token: 0x0601D97D RID: 121213 RVA: 0x00A32214 File Offset: 0x00A30414
		private void ParseWebPartTag()
		{
			string text = string.Empty;
			TagParser tagParser = new TagParser(this._tag, 0, false, false);
			if (!tagParser.IsValidTag || !tagParser.ParseName())
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			int num = tagParser.Name.IndexOf(':');
			if (num == -1)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			tagParser.Name.Substring(0, num);
			string text2 = tagParser.Name.Substring(num + 1);
			Type type = this._assembly.GetType(this._partNamespace + "." + text2, false, true);
			if (null == type)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			if (!type.IsSubclassOf(typeof(WebPart)))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
			}
			if (!tagParser.ParseAttributes() || !tagParser.ContainsRunAt || string.Compare((string)tagParser.Attributes["runat"], "server", true, CultureInfo.InvariantCulture) != 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			int num2;
			if (!tagParser.IsEmpty)
			{
				num2 = this._tag.LastIndexOf("<");
				if (num2 < 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
				}
				TagParser tagParser2 = new TagParser(this._tag, num2, false, false);
				if (!tagParser2.IsValidTag || !tagParser2.ParseName() || !tagParser2.IsEndTag || tagParser2.Name != tagParser.Name)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
				}
				text = this._tag.Substring(tagParser.EndPos + 1, tagParser2.StartPos - tagParser.EndPos - 1);
			}
			num2 = text.LastIndexOf("<");
			if (num2 != -1 && text.IndexOf("/>", num2) != -1)
			{
				num2 = -1;
			}
			if (num2 == -1)
			{
				text = "<WebPart xmlns=\"http://schemas.microsoft.com/WebPart/v2\">";
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			TypeCacheEntry typeCacheEntry = null;
			foreach (object obj in tagParser.Attributes.Keys)
			{
				string text3 = (string)obj;
				string text4 = text3;
				string text5 = text4.ToLower(CultureInfo.InvariantCulture);
				if (text5 != "WebPart".ToLower(CultureInfo.InvariantCulture) && text5 != "runat" && !text5.StartsWith("__"))
				{
					if (typeCacheEntry == null)
					{
						typeCacheEntry = this._spWeb.TypeCache[type, this._spWeb.IsAppWeb, false];
					}
					TypeCacheEntry.PropertyMapping propertyMapping = typeCacheEntry.Namespaces[text5] as TypeCacheEntry.PropertyMapping;
					string text6 = null;
					string text7 = (string)tagParser.Attributes[text4];
					if (propertyMapping != null)
					{
						text6 = propertyMapping.Namespace;
						text4 = propertyMapping.PropertyName;
					}
					if (text6 == "http://schemas.microsoft.com/WebPart/v2")
					{
						text6 = null;
					}
					string text8 = ((text6 == null) ? string.Empty : "nse");
					xmlTextWriter.WriteStartElement(text8, text4, text6);
					xmlTextWriter.WriteString(text7);
					xmlTextWriter.WriteEndElement();
				}
			}
			if (num2 == -1)
			{
				text += stringBuilder.ToString();
				text += "</WebPart>";
			}
			else if (stringBuilder.Length > 0)
			{
				text = text.Insert(num2, stringBuilder.ToString());
			}
			WebPartImporter webPartImporter = WebPartImporter.ImportFromNamespace(this._manager, text, false, type, this._spWeb);
			this._webPart = webPartImporter.ImportedWebPart as WebPart;
			WSSProps.AssignIdAndStorageKey(this._webPart, tagParser, this._storageKeyString, this._manager.AttachedProperties);
		}

		// Token: 0x04018BF9 RID: 101369
		private string _tag;

		// Token: 0x04018BFA RID: 101370
		private string _storageKeyString;

		// Token: 0x04018BFB RID: 101371
		private Assembly _assembly;

		// Token: 0x04018BFC RID: 101372
		private string _partNamespace;

		// Token: 0x04018BFD RID: 101373
		private WebPart _webPart;

		// Token: 0x04018BFE RID: 101374
		private SPWeb _spWeb;

		// Token: 0x04018BFF RID: 101375
		private SPWebPartManager _manager;
	}
}
