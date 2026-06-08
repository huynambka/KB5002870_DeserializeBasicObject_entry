using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffFile : XliffElement
{
	internal const string DataTypeXmlName = "datatype";

	internal const string FileXmlName = "file";

	internal const string OriginalXmlName = "original";

	internal const string SourceLanguageXmlName = "source-language";

	internal const string TargetLanguageXmlName = "target-language";

	internal const string ToolIdXmlName = "tool-id";

	private long length = -1L;

	internal Guid Original { get; private set; }

	internal CultureInfo SourceLanguage { get; private set; }

	internal CultureInfo TargetLanguage { get; private set; }

	internal XliffDataType DataType { get; private set; }

	internal XliffHeader HeaderElement { get; private set; }

	internal XliffBody BodyElement { get; private set; }

	internal XliffListItemHeader ListItemHeader => HeaderElement as XliffListItemHeader;

	internal XliffTermSetItemHeader TermSetItemHeader => HeaderElement as XliffTermSetItemHeader;

	internal long Length
	{
		get
		{
			try
			{
				EnsureValidForExport();
				if (length == -1)
				{
					using MemoryStream memoryStream = new MemoryStream();
					using XliffWriter xliffWriter = new XliffWriter(memoryStream);
					Serialize(xliffWriter);
					xliffWriter.Flush();
					length = memoryStream.Length;
				}
				return length;
			}
			catch (InvalidOperationException)
			{
				return -1L;
			}
		}
	}

	internal XliffFile()
	{
	}

	internal XliffFile(Guid original, CultureInfo sourceLanguage, CultureInfo targetLanguage, XliffHeader headerElement, XliffBody bodyElement)
	{
		CommonUtilities.ConfirmNotNull((object)original, "original");
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNull((object)headerElement, "headerElement");
		CommonUtilities.ConfirmNotNull((object)bodyElement, "bodyElement");
		Original = original;
		SourceLanguage = sourceLanguage;
		TargetLanguage = targetLanguage;
		DataType = ((headerElement.HeaderType != XliffHeaderType.TermSetItem) ? XliffDataType.Html : XliffDataType.PlainText);
		HeaderElement = headerElement;
		BodyElement = bodyElement;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		foreach (XmlAttribute attribute in node.Attributes)
		{
			switch (attribute.LocalName)
			{
			case "datatype":
				DataType = XliffElement.GetDataTypeEnumFromXml(attribute.Value);
				break;
			case "original":
				Original = XliffReader.ParseGuid(attribute.Value);
				break;
			case "source-language":
				SourceLanguage = XliffReader.ParseCultureInfo(attribute.Value);
				break;
			case "target-language":
				TargetLanguage = XliffReader.ParseCultureInfo(attribute.Value);
				break;
			}
		}
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:header", nsmgr);
		if (xmlNodeList.Count != 1)
		{
			throw new XmlException();
		}
		switch (XliffHeader.GetHeaderType(xmlNodeList[0], nsmgr))
		{
		case XliffHeaderType.Unknown:
			throw new XmlException();
		case XliffHeaderType.ListItem:
			HeaderElement = new XliffListItemHeader();
			break;
		case XliffHeaderType.TermSetItem:
			HeaderElement = new XliffTermSetItemHeader();
			break;
		default:
			throw new XmlException();
		}
		HeaderElement.Deserialize(xmlNodeList[0], nsmgr);
		xmlNodeList = node.SelectNodes("xliff:body", nsmgr);
		if (xmlNodeList.Count != 1)
		{
			throw new XmlException();
		}
		BodyElement = new XliffBody();
		BodyElement.Deserialize(xmlNodeList[0], nsmgr);
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer);
	}

	internal void Serialize(XmlWriter writer)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		EnsureValidForExport();
		writer.WriteStartElement("file");
		writer.WriteAttributeString("original", Original.ToString());
		writer.WriteAttributeString("source-language", SourceLanguage.Name);
		writer.WriteAttributeString("target-language", TargetLanguage.Name);
		writer.WriteAttributeString("datatype", XliffElement.GetDataTypeXmlFromEnum(DataType));
		writer.WriteAttributeString("tool-id", "SharePoint Server 2019");
		HeaderElement.Serialize(writer, this);
		BodyElement.Serialize(writer, this);
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		_ = Original;
		if (Original == Guid.Empty)
		{
			throw new InvalidOperationException();
		}
		if (SourceLanguage == null)
		{
			throw new InvalidOperationException();
		}
		if (TargetLanguage == null)
		{
			throw new InvalidOperationException();
		}
		if (DataType == XliffDataType.None || DataType == XliffDataType.Unknown)
		{
			throw new InvalidOperationException();
		}
		if (HeaderElement == null)
		{
			throw new InvalidOperationException();
		}
		HeaderElement.EnsureValidForExport();
		if (BodyElement == null)
		{
			throw new InvalidOperationException();
		}
		BodyElement.EnsureValidForExport();
	}

	internal sealed override bool IsImportable()
	{
		_ = Original;
		if (Original == Guid.Empty)
		{
			return false;
		}
		if (HeaderElement == null || !HeaderElement.IsImportable())
		{
			return false;
		}
		if (BodyElement == null || !BodyElement.IsImportable())
		{
			return false;
		}
		return true;
	}
}
