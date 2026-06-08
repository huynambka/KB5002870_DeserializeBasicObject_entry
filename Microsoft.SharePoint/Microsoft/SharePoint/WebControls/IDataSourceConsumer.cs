using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D02 RID: 11522
	internal abstract class IDataSourceConsumer : ISampleData
	{
		// Token: 0x0601BDF3 RID: 114163
		public abstract XPathNavigator GetXPathNavigator();

		// Token: 0x0601BDF4 RID: 114164
		public abstract XmlDocument GetXMLDom(ResultContentType eQueryType);

		// Token: 0x17009161 RID: 37217
		// (get) Token: 0x0601BDF5 RID: 114165
		// (set) Token: 0x0601BDF6 RID: 114166
		public abstract bool ShowSampleData { get; set; }

		// Token: 0x17009162 RID: 37218
		// (get) Token: 0x0601BDF7 RID: 114167 RVA: 0x00977DBF File Offset: 0x00975FBF
		// (set) Token: 0x0601BDF8 RID: 114168 RVA: 0x00977DC7 File Offset: 0x00975FC7
		public string SourceName
		{
			get
			{
				return this._sourceName;
			}
			set
			{
				this._sourceName = XmlConvert.EncodeLocalName(value);
			}
		}

		// Token: 0x17009163 RID: 37219
		// (get) Token: 0x0601BDF9 RID: 114169 RVA: 0x00977DD5 File Offset: 0x00975FD5
		// (set) Token: 0x0601BDFA RID: 114170 RVA: 0x00977DDD File Offset: 0x00975FDD
		public string ResultRoot
		{
			get
			{
				return this._resultRoot;
			}
			set
			{
				this._resultRoot = value;
			}
		}

		// Token: 0x17009164 RID: 37220
		// (get) Token: 0x0601BDFB RID: 114171 RVA: 0x00977DE6 File Offset: 0x00975FE6
		// (set) Token: 0x0601BDFC RID: 114172 RVA: 0x00977DEE File Offset: 0x00975FEE
		public string ResultRow
		{
			get
			{
				return this._resultRow;
			}
			set
			{
				this._resultRow = value;
			}
		}

		// Token: 0x17009165 RID: 37221
		// (get) Token: 0x0601BDFD RID: 114173 RVA: 0x00977DF7 File Offset: 0x00975FF7
		// (set) Token: 0x0601BDFE RID: 114174 RVA: 0x00977DFF File Offset: 0x00975FFF
		public bool HasSeparateRoot
		{
			get
			{
				return this._hasSeparateRoot;
			}
			set
			{
				this._hasSeparateRoot = value;
			}
		}

		// Token: 0x0601BDFF RID: 114175 RVA: 0x00977E08 File Offset: 0x00976008
		public static void ThrowGenericException()
		{
			throw new Exception(WebPartPageResource.GetString("DataViewGenericError"));
		}

		// Token: 0x0601BE00 RID: 114176 RVA: 0x00977E1C File Offset: 0x0097601C
		public MemoryStream GetXMLMemoryStream()
		{
			XsltArgumentList xsltArgumentList = new XsltArgumentList();
			MemoryStream memoryStream = new MemoryStream();
			XPathDocument xpathDocument = new XPathDocument(new XmlTextReader(new StringReader("<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">\r\n                                       <xsl:output method=\"xml\" indent=\"no\"/>\r\n                                       <xsl:template match=\"/\"><xsl:copy-of select=\".\"/></xsl:template>\r\n                                       </xsl:stylesheet>"))
			{
				DtdProcessing = DtdProcessing.Prohibit
			});
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xpathDocument.CreateNavigator(), XsltSettings.Default, null);
			XPathNavigator xpathNavigator = this.GetXPathNavigator();
			if (xpathNavigator != null)
			{
				XmlWriterSettings xmlWriterSettings = xslCompiledTransform.OutputSettings.Clone();
				xmlWriterSettings.CheckCharacters = false;
				xslCompiledTransform.Transform(xpathNavigator, xsltArgumentList, XmlWriter.Create(memoryStream, xmlWriterSettings), null);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				return memoryStream;
			}
			throw new Exception();
		}

		// Token: 0x04017525 RID: 95525
		protected const string wzXSL = "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">\r\n                                       <xsl:output method=\"xml\" indent=\"no\"/>\r\n                                       <xsl:template match=\"/\"><xsl:copy-of select=\".\"/></xsl:template>\r\n                                       </xsl:stylesheet>";

		// Token: 0x04017526 RID: 95526
		protected string _sourceName;

		// Token: 0x04017527 RID: 95527
		protected bool _hasSeparateRoot;

		// Token: 0x04017528 RID: 95528
		protected string _resultRoot = "Rows";

		// Token: 0x04017529 RID: 95529
		protected string _resultRow = "Row";
	}
}
