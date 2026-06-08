using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal abstract class IDataSourceConsumer : ISampleData
{
	protected const string wzXSL = "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">\r\n                                       <xsl:output method=\"xml\" indent=\"no\"/>\r\n                                       <xsl:template match=\"/\"><xsl:copy-of select=\".\"/></xsl:template>\r\n                                       </xsl:stylesheet>";

	protected string _sourceName;

	protected bool _hasSeparateRoot;

	protected string _resultRoot = "Rows";

	protected string _resultRow = "Row";

	public abstract bool ShowSampleData { get; set; }

	public string SourceName
	{
		get
		{
			return _sourceName;
		}
		set
		{
			_sourceName = XmlConvert.EncodeLocalName(value);
		}
	}

	public string ResultRoot
	{
		get
		{
			return _resultRoot;
		}
		set
		{
			_resultRoot = value;
		}
	}

	public string ResultRow
	{
		get
		{
			return _resultRow;
		}
		set
		{
			_resultRow = value;
		}
	}

	public bool HasSeparateRoot
	{
		get
		{
			return _hasSeparateRoot;
		}
		set
		{
			_hasSeparateRoot = value;
		}
	}

	public abstract XPathNavigator GetXPathNavigator();

	public abstract XmlDocument GetXMLDom(ResultContentType eQueryType);

	public static void ThrowGenericException()
	{
		throw new Exception(WebPartPageResource.GetString("DataViewGenericError"));
	}

	public MemoryStream GetXMLMemoryStream()
	{
		XsltArgumentList arguments = new XsltArgumentList();
		MemoryStream memoryStream = new MemoryStream();
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">\r\n                                       <xsl:output method=\"xml\" indent=\"no\"/>\r\n                                       <xsl:template match=\"/\"><xsl:copy-of select=\".\"/></xsl:template>\r\n                                       </xsl:stylesheet>"));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XPathDocument xPathDocument = new XPathDocument(xmlTextReader);
		XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
		xslCompiledTransform.Load(xPathDocument.CreateNavigator(), XsltSettings.Default, null);
		XPathNavigator xPathNavigator = GetXPathNavigator();
		if (xPathNavigator != null)
		{
			XmlWriterSettings xmlWriterSettings = xslCompiledTransform.OutputSettings.Clone();
			xmlWriterSettings.CheckCharacters = false;
			xslCompiledTransform.Transform(xPathNavigator, arguments, XmlWriter.Create(memoryStream, xmlWriterSettings), null);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
		throw new Exception();
	}
}
