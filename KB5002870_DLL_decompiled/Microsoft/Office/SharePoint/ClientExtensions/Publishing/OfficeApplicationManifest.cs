using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class OfficeApplicationManifest
{
	private OfficeAddIn vstoAddin;

	private OfficeDocument vstoDocument;

	public OfficeAddIn AddIn => vstoAddin;

	public OfficeDocument Document => vstoDocument;

	public OfficeApplicationManifest(OfficeAddIn addIn)
	{
		if (addIn == null)
		{
			throw new ArgumentNullException("addIn");
		}
		vstoAddin = addIn;
	}

	public OfficeApplicationManifest(OfficeDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		vstoDocument = document;
	}

	private XmlWriter CreateCustomXmlWriter(StringWriter writer)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "  ";
		xmlWriterSettings.OmitXmlDeclaration = true;
		return XmlWriter.Create(writer, xmlWriterSettings);
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstov4", "customization", "urn:schemas-microsoft-com:vsto.v4");
		if (vstoAddin != null)
		{
			vstoAddin.Save(writer);
		}
		if (vstoDocument != null)
		{
			vstoDocument.Save(writer);
		}
		writer.WriteEndElement();
	}

	public string ToXml()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = CreateCustomXmlWriter(stringWriter);
		Save(xmlWriter);
		xmlWriter.Flush();
		return stringWriter.ToString();
	}
}
