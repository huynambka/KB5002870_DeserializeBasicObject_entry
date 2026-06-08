using System;
using System.Collections.Generic;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt.OpcSchema;

internal static class ContentTypesXml
{
	public class ContentTypesHashTable
	{
		private readonly Dictionary<string, string> _defaultContentTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, string> _overrideContentTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		public ContentTypesHashTable(Bytes contentTypesZipItem)
		{
			ReadFromXml(contentTypesZipItem);
		}

		public bool GetContentType(PartUri partUri, out string contentType)
		{
			string key = partUri.ToString();
			_overrideContentTypes.TryGetValue(key, out contentType);
			if (contentType != null)
			{
				return true;
			}
			_defaultContentTypes.TryGetValue(partUri.FileExtension, out contentType);
			if (contentType != null)
			{
				return true;
			}
			return false;
		}

		private void ReadFromXml(Bytes contentTypesXml)
		{
			using XmlReader xmlReader = XmlReader.Create(new StreamFromBytes(contentTypesXml));
			while (xmlReader.Read())
			{
				if (xmlReader.LocalName == "Default" && xmlReader.NamespaceURI == "http://schemas.openxmlformats.org/package/2006/content-types")
				{
					string attribute = xmlReader.GetAttribute("Extension");
					string attribute2 = xmlReader.GetAttribute("ContentType");
					if (string.IsNullOrEmpty(attribute) || string.IsNullOrEmpty(attribute2))
					{
						throw new ErrorExceptionTag(23660383u, ErrorValue.FdaSchemaInvalid);
					}
					_defaultContentTypes.Add(attribute, attribute2);
				}
				if (xmlReader.LocalName == "Override" && xmlReader.NamespaceURI == "http://schemas.openxmlformats.org/package/2006/content-types")
				{
					string attribute3 = xmlReader.GetAttribute("PartName");
					string attribute4 = xmlReader.GetAttribute("ContentType");
					if (string.IsNullOrEmpty(attribute3) || string.IsNullOrEmpty(attribute4))
					{
						throw new ErrorExceptionTag(23660384u, ErrorValue.FdaSchemaInvalid);
					}
					_overrideContentTypes.Add(attribute3, attribute4);
				}
			}
		}
	}

	private const string XmlDeclarationText = "version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"";

	private const string TypesNamespace = "http://schemas.openxmlformats.org/package/2006/content-types";

	private const string RootNodeName = "Types";

	private const string ContentTypeAttributeName = "ContentType";

	private const string DefaultElementName = "Default";

	private const string ExtensionAttributeName = "Extension";

	private const string OverrideElementName = "Override";

	private const string PartNameAttributeName = "PartName";

	private const string RelsExtension = "rels";

	private const string RelsContentType = "application/vnd.openxmlformats-package.relationships+xml";

	private const string XmlExtension = "xml";

	private const string XmlContentType = "application/xml";

	public static readonly PartUri ContentTypesPartUri = PartUri.Create("/[Content_Types].xml");

	public static Atom BuildContentTypesXml(PackageRoot packageRoot)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(atomBuilder))
		{
			xmlWriter.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"");
			xmlWriter.WriteWhitespace("\r\n");
			xmlWriter.WriteStartElement("Types", "http://schemas.openxmlformats.org/package/2006/content-types");
			Dictionary<ValueTuple<string, string>, uint> extensionAndContentTypeFrequency = GetExtensionAndContentTypeFrequency(packageRoot);
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<ValueTuple<string, string>> hashSet2 = new HashSet<ValueTuple<string, string>>();
			foreach (KeyValuePair<ValueTuple<string, string>, uint> item3 in extensionAndContentTypeFrequency)
			{
				string item = item3.Key.Item1;
				string item2 = item3.Key.Item2;
				if (item3.Value > 1 && item != string.Empty)
				{
					if (!hashSet.Contains(item))
					{
						WriteDefaultElement(xmlWriter, item, item2);
						hashSet.Add(item3.Key.Item1);
					}
					else
					{
						hashSet2.Add(item3.Key);
					}
				}
			}
			foreach (PartRoot item4 in new DepthFirstPartTraverser(packageRoot))
			{
				ValueTuple<string, string> valueTuple = new ValueTuple<string, string>(item4.Uri.FileExtension.ToLower(), item4.ContentType.ToLower());
				if (extensionAndContentTypeFrequency[valueTuple] == 1 || item4.Uri.FileExtension == string.Empty || hashSet2.Contains(valueTuple))
				{
					WriteOverrideElement(xmlWriter, item4);
				}
			}
			xmlWriter.WriteEndElement();
		}
		return atomBuilder.FinishBuild();
	}

	private static Dictionary<ValueTuple<string, string>, uint> GetExtensionAndContentTypeFrequency(PackageRoot packageRoot)
	{
		Dictionary<ValueTuple<string, string>, uint> dictionary = new Dictionary<ValueTuple<string, string>, uint>();
		dictionary[new ValueTuple<string, string>("rels", "application/vnd.openxmlformats-package.relationships+xml")] = 2u;
		dictionary[new ValueTuple<string, string>("xml", "application/xml")] = 2u;
		foreach (PartRoot item in new DepthFirstPartTraverser(packageRoot))
		{
			ValueTuple<string, string> key = new ValueTuple<string, string>(item.Uri.FileExtension.ToLower(), item.ContentType.ToLower());
			dictionary.TryGetValue(key, out var value);
			value = (dictionary[key] = checked(value + 1));
		}
		return dictionary;
	}

	private static void WriteDefaultElement(XmlWriter xmlWriter, string fileExtension, string contentType)
	{
		xmlWriter.WriteStartElement("Default", "http://schemas.openxmlformats.org/package/2006/content-types");
		xmlWriter.WriteAttributeString("Extension", fileExtension);
		xmlWriter.WriteAttributeString("ContentType", contentType);
		xmlWriter.WriteEndElement();
	}

	private static void WriteOverrideElement(XmlWriter xmlWriter, PartRoot partRoot)
	{
		xmlWriter.WriteStartElement("Override", "http://schemas.openxmlformats.org/package/2006/content-types");
		xmlWriter.WriteAttributeString("PartName", partRoot.Uri.ToString());
		xmlWriter.WriteAttributeString("ContentType", partRoot.ContentType);
		xmlWriter.WriteEndElement();
	}
}
