using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartTagReader
{
	private string _tag;

	private string _storageKeyString;

	private Assembly _assembly;

	private string _partNamespace;

	private WebPart _webPart;

	private SPWeb _spWeb;

	private SPWebPartManager _manager;

	public WebPart WebPart => _webPart;

	public WebPartTagReader(SPWebPartManager manager, Uri webPartPageUri, string assemblyName, string partNamespace, string webPartTag, string storageKeyString, SPWeb spWeb)
	{
		_storageKeyString = storageKeyString;
		_tag = webPartTag;
		_spWeb = spWeb;
		_manager = manager;
		_partNamespace = partNamespace;
		_assembly = SPAssemblyLoader.LoadForObjectModel(spWeb.Site, assemblyName);
		ParseWebPartTag();
	}

	private void ParseWebPartTag()
	{
		TagParser tagParser = null;
		string text = string.Empty;
		TagParser tagParser2 = new TagParser(_tag, 0, ignoreDuplicateAttrs: false, shouldEnforceMaxLessThan: false);
		if (!tagParser2.IsValidTag || !tagParser2.ParseName())
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
		}
		int num = tagParser2.Name.IndexOf(':');
		if (num == -1)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
		}
		tagParser2.Name.Substring(0, num);
		string text2 = tagParser2.Name.Substring(num + 1);
		Type type = _assembly.GetType(_partNamespace + "." + text2, throwOnError: false, ignoreCase: true);
		if (null == type)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
		}
		if (!type.IsSubclassOf(typeof(WebPart)))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
		}
		if (!tagParser2.ParseAttributes() || !tagParser2.ContainsRunAt || string.Compare((string)tagParser2.Attributes["runat"], "server", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
		}
		int num2;
		if (!tagParser2.IsEmpty)
		{
			num2 = _tag.LastIndexOf("<");
			if (num2 < 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			tagParser = new TagParser(_tag, num2, ignoreDuplicateAttrs: false, shouldEnforceMaxLessThan: false);
			if (!tagParser.IsValidTag || !tagParser.ParseName() || !tagParser.IsEndTag || tagParser.Name != tagParser2.Name)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidWebPartTag"));
			}
			text = _tag.Substring(tagParser2.EndPos + 1, tagParser.StartPos - tagParser2.EndPos - 1);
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
		StringWriter w = new StringWriter(stringBuilder);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		TypeCacheEntry typeCacheEntry = null;
		foreach (string key in tagParser2.Attributes.Keys)
		{
			string text4 = key;
			string text5 = text4.ToLower(CultureInfo.InvariantCulture);
			if (text5 != "WebPart".ToLower(CultureInfo.InvariantCulture) && text5 != "runat" && !text5.StartsWith("__"))
			{
				if (typeCacheEntry == null)
				{
					typeCacheEntry = _spWeb.TypeCache[type, _spWeb.IsAppWeb, false];
				}
				TypeCacheEntry.PropertyMapping propertyMapping = typeCacheEntry.Namespaces[text5] as TypeCacheEntry.PropertyMapping;
				string text6 = null;
				string text7 = (string)tagParser2.Attributes[text4];
				if (propertyMapping != null)
				{
					text6 = propertyMapping.Namespace;
					text4 = propertyMapping.PropertyName;
				}
				if (text6 == "http://schemas.microsoft.com/WebPart/v2")
				{
					text6 = null;
				}
				string prefix = ((text6 == null) ? string.Empty : "nse");
				xmlTextWriter.WriteStartElement(prefix, text4, text6);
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
		WebPartImporter webPartImporter = WebPartImporter.ImportFromNamespace(_manager, text, clearConnections: false, type, _spWeb);
		_webPart = webPartImporter.ImportedWebPart as WebPart;
		WSSProps.AssignIdAndStorageKey(_webPart, tagParser2, _storageKeyString, _manager.AttachedProperties);
	}
}
