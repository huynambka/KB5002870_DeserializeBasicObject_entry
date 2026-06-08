using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.OpenXml;
using Microsoft.Office.Server.OpenXml.Internal.Excel;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal sealed class ExcelChartCollection : IDisposable
{
	public delegate void WriteXmlData(XmlTextWriter xmlwrtr);

	public const string ChartXMLNS = "http://schemas.openxmlformats.org/drawingml/2006/chart";

	public const string DrawingXMLNS = "http://schemas.openxmlformats.org/drawingml/2006/main";

	public const string ExcelDrawingXMLNS = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing";

	private int m_nextChartId;

	private OfficePart m_partWorksheet;

	private string m_strRelIdDrawing;

	private OfficePart m_partDrawing;

	private Stream m_stmDrawing;

	private XmlTextWriter m_xmlwrtrDrawing;

	private HashSet<int> m_usedAxisIds = new HashSet<int>();

	private Random m_rnd = new Random();

	public string DrawingRelationshipId => m_strRelIdDrawing;

	public void Dispose()
	{
		Reset(null);
	}

	public void Reset(OfficePart partWorksheet)
	{
		if (m_xmlwrtrDrawing != null)
		{
			m_xmlwrtrDrawing.Close();
			m_xmlwrtrDrawing = null;
		}
		if (m_stmDrawing != null)
		{
			m_stmDrawing.Dispose();
			m_stmDrawing = null;
		}
		if (m_partDrawing != null)
		{
			m_partDrawing.Dispose();
			m_partDrawing = null;
		}
		m_strRelIdDrawing = null;
		m_partWorksheet = partWorksheet;
	}

	private void EnsureDrawingPart()
	{
		if (m_partDrawing == null)
		{
			if (m_partWorksheet == null)
			{
				throw new InvalidOperationException();
			}
			m_partDrawing = m_partWorksheet.AddRelatedPart(ExcelPackage.DrawingPartType, ExcelPackage.DrawingContentType, out m_strRelIdDrawing);
			m_stmDrawing = m_partDrawing.GetStream(FileAccess.Write, fForwardOnly: true);
			m_xmlwrtrDrawing = new XmlTextWriter(m_stmDrawing, Encoding.UTF8);
			m_xmlwrtrDrawing.Formatting = Formatting.Indented;
			m_xmlwrtrDrawing.WriteStartDocument(standalone: true);
			m_xmlwrtrDrawing.WriteStartElement("xdr", "wsDr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			m_xmlwrtrDrawing.WriteAttributeString("xmlns", "a", null, "http://schemas.openxmlformats.org/drawingml/2006/main");
		}
	}

	public void WriteChart(char colAnchor, int rowAnchor, int charDelta, int rowDelta, WriteXmlData delWrtChart)
	{
		if (m_partDrawing == null)
		{
			EnsureDrawingPart();
		}
		string text = (++m_nextChartId).ToString(CultureInfo.InvariantCulture);
		string value = "Chart " + text;
		string value2 = WriteChartPart(delWrtChart);
		m_xmlwrtrDrawing.WriteStartElement("twoCellAnchor", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		WriteDrawingAnchor(src: true, colAnchor, rowAnchor);
		WriteDrawingAnchor(src: false, (char)(colAnchor + charDelta), rowAnchor + rowDelta);
		m_xmlwrtrDrawing.WriteStartElement("graphicFrame", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		m_xmlwrtrDrawing.WriteAttributeString("macro", string.Empty);
		m_xmlwrtrDrawing.WriteStartElement("nvGraphicFramePr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		m_xmlwrtrDrawing.WriteStartElement("cNvPr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		m_xmlwrtrDrawing.WriteAttributeString("id", text);
		m_xmlwrtrDrawing.WriteAttributeString("name", value);
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteElementString("cNvGraphicFramePr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", string.Empty);
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteStartElement("xfrm", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		m_xmlwrtrDrawing.WriteStartElement("off", "http://schemas.openxmlformats.org/drawingml/2006/main");
		m_xmlwrtrDrawing.WriteAttributeString("x", "0");
		m_xmlwrtrDrawing.WriteAttributeString("y", "0");
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteStartElement("ext", "http://schemas.openxmlformats.org/drawingml/2006/main");
		m_xmlwrtrDrawing.WriteAttributeString("cx", "0");
		m_xmlwrtrDrawing.WriteAttributeString("cy", "0");
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteStartElement("graphic", "http://schemas.openxmlformats.org/drawingml/2006/main");
		m_xmlwrtrDrawing.WriteStartElement("graphicData", "http://schemas.openxmlformats.org/drawingml/2006/main");
		m_xmlwrtrDrawing.WriteAttributeString("uri", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		m_xmlwrtrDrawing.WriteStartElement("c", "chart", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		m_xmlwrtrDrawing.WriteAttributeString("r", "id", OfficePackage.OfficeRelationshipsNS, value2);
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteEndElement();
		m_xmlwrtrDrawing.WriteElementString("clientData", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", string.Empty);
		m_xmlwrtrDrawing.WriteEndElement();
	}

	private void WriteDrawingAnchor(bool src, char colAnchor, int rowAnchor)
	{
		m_xmlwrtrDrawing.WriteStartElement(src ? "from" : "to", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		m_xmlwrtrDrawing.WriteElementString("col", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", (colAnchor - 65).ToString(CultureInfo.InvariantCulture));
		m_xmlwrtrDrawing.WriteElementString("colOff", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", "0");
		m_xmlwrtrDrawing.WriteElementString("row", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", (rowAnchor - 1).ToString(CultureInfo.InvariantCulture));
		m_xmlwrtrDrawing.WriteElementString("rowOff", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing", "0");
		m_xmlwrtrDrawing.WriteEndElement();
	}

	private string WriteChartPart(WriteXmlData delWrtChart)
	{
		string strRelId;
		using OfficePart officePart = m_partDrawing.AddRelatedPart(ExcelPackage.ChartPartType, ExcelPackage.ChartContentType, out strRelId);
		using Stream w = officePart.GetStream(FileAccess.Write, fForwardOnly: true);
		using XmlTextWriter xmlTextWriter = new XmlTextWriter(w, Encoding.UTF8);
		xmlTextWriter.Formatting = Formatting.Indented;
		delWrtChart(xmlTextWriter);
		return strRelId;
	}

	public void FlushDrawings()
	{
		if (m_xmlwrtrDrawing != null)
		{
			m_xmlwrtrDrawing.WriteEndElement();
			m_xmlwrtrDrawing.Flush();
		}
	}

	public void FlushDrawingsAndWriteDrawingReferences(XmlTextWriter xmlwrtr)
	{
		if (!string.IsNullOrEmpty(DrawingRelationshipId))
		{
			FlushDrawings();
			ExcelWorksheetRelatedDataReferenceCollection.WriteRelatedDataRelationship(xmlwrtr, "drawing", DrawingRelationshipId);
		}
	}

	private int GetNextAxisId()
	{
		int num;
		do
		{
			num = m_rnd.Next();
		}
		while (m_usedAxisIds.Contains(num));
		m_usedAxisIds.Add(num);
		return num;
	}

	public static void WriteChartData(XmlTextWriter xmlwrtr, string strTitle, WriteXmlData delWrtChart)
	{
		xmlwrtr.WriteStartDocument(standalone: true);
		xmlwrtr.WriteStartElement("c", "chartSpace", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("xmlns", "a", null, "http://schemas.openxmlformats.org/drawingml/2006/main");
		xmlwrtr.WriteStartElement("chart", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		WriteChartTitle(xmlwrtr, strTitle, null);
		xmlwrtr.WriteStartElement("autoTitleDeleted", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("plotArea", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteElementString("layout", "http://schemas.openxmlformats.org/drawingml/2006/chart", string.Empty);
		delWrtChart(xmlwrtr);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("legend", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("legendPos", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "r");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteElementString("layout", "http://schemas.openxmlformats.org/drawingml/2006/chart", string.Empty);
		xmlwrtr.WriteStartElement("overlay", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("plotVisOnly", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "1");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("dispBlanksAs", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "gap");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("showDLblsOverMax", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
	}

	private static void WriteChartTitle(XmlTextWriter xmlwrtr, string strTitle, WriteXmlData delWrtOrientationAttribs)
	{
		xmlwrtr.WriteStartElement("title", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("tx", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("rich", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("bodyPr", "http://schemas.openxmlformats.org/drawingml/2006/main");
		delWrtOrientationAttribs?.Invoke(xmlwrtr);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteElementString("lstStyle", "http://schemas.openxmlformats.org/drawingml/2006/main", string.Empty);
		xmlwrtr.WriteStartElement("p", "http://schemas.openxmlformats.org/drawingml/2006/main");
		xmlwrtr.WriteStartElement("pPr", "http://schemas.openxmlformats.org/drawingml/2006/main");
		xmlwrtr.WriteElementString("defRPr", "http://schemas.openxmlformats.org/drawingml/2006/main", string.Empty);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("r", "http://schemas.openxmlformats.org/drawingml/2006/main");
		xmlwrtr.WriteElementString("t", "http://schemas.openxmlformats.org/drawingml/2006/main", strTitle);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteElementString("layout", "http://schemas.openxmlformats.org/drawingml/2006/chart", string.Empty);
		xmlwrtr.WriteStartElement("overlay", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
	}

	public void WriteLineChart(XmlTextWriter xmlwrtr, WriteXmlData delWrtSeries)
	{
		WriteLineChart(xmlwrtr, null, horizAxisTop: false, deleteHorizAxis: false, null, vertAxisRight: false, deleteVertAxis: false, delWrtSeries);
	}

	public void WriteLineChart(XmlTextWriter xmlwrtr, string strHorizAxisTitle, bool horizAxisTop, bool deleteHorizAxis, string strVertAxisTitle, bool vertAxisRight, bool deleteVertAxis, WriteXmlData delWrtSeries)
	{
		string text = GetNextAxisId().ToString(CultureInfo.InvariantCulture);
		string text2 = GetNextAxisId().ToString(CultureInfo.InvariantCulture);
		xmlwrtr.WriteStartElement("lineChart", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("grouping", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "standard");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("varyColors", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		delWrtSeries(xmlwrtr);
		xmlwrtr.WriteStartElement("marker", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "1");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("smooth", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("axId", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", text);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("axId", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", text2);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		WriteLineChartAxis(xmlwrtr, vertAxis: false, strHorizAxisTitle, deleteHorizAxis, horizAxisTop, text, text2);
		WriteLineChartAxis(xmlwrtr, vertAxis: true, strVertAxisTitle, deleteVertAxis, vertAxisRight, text, text2);
	}

	public static void WriteLineChartSeries(XmlTextWriter xmlwrtr, string strCellIdSeriesName, string strRefHorizAxis, string strRefVertAxis, ref int seriesIndex)
	{
		string value = seriesIndex++.ToString(CultureInfo.InvariantCulture);
		xmlwrtr.WriteStartElement("ser", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("idx", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", value);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("order", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", value);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("tx", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("strRef", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteElementString("f", "http://schemas.openxmlformats.org/drawingml/2006/chart", strCellIdSeriesName);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("marker", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("symbol", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "none");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("cat", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("numRef", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteElementString("f", "http://schemas.openxmlformats.org/drawingml/2006/chart", strRefHorizAxis);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("val", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("numRef", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteElementString("f", "http://schemas.openxmlformats.org/drawingml/2006/chart", strRefVertAxis);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("smooth", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "0");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
	}

	private static void WriteLineChartAxis(XmlTextWriter xmlwrtr, bool vertAxis, string strAxisTitle, bool deleteAxis, bool flipAxisPos, string strAxisIdBottom, string strAxisIdLeft)
	{
		if (!vertAxis && flipAxisPos)
		{
			throw new ArgumentException("flipAxisPos");
		}
		xmlwrtr.WriteStartElement(vertAxis ? "valAx" : "dateAx", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("axId", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", vertAxis ? strAxisIdLeft : strAxisIdBottom);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("scaling", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteStartElement("orientation", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "minMax");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("delete", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", deleteAxis ? "1" : "0");
		xmlwrtr.WriteEndElement();
		string value = ((!vertAxis) ? ((!flipAxisPos) ? "b" : "t") : ((!flipAxisPos) ? "l" : "r"));
		xmlwrtr.WriteStartElement("axPos", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", value);
		xmlwrtr.WriteEndElement();
		if (!string.IsNullOrEmpty(strAxisTitle))
		{
			WriteChartTitle(xmlwrtr, strAxisTitle, delegate(XmlTextWriter _xmlwrtr)
			{
				if (vertAxis)
				{
					_xmlwrtr.WriteAttributeString("vert", "horz");
					_xmlwrtr.WriteAttributeString("rot", (!flipAxisPos) ? "-5400000" : "5400000");
				}
			});
		}
		xmlwrtr.WriteStartElement("majorTickMark", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "out");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("minorTickMark", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "none");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("tickLblPos", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", "nextTo");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("crossAx", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", vertAxis ? strAxisIdBottom : strAxisIdLeft);
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteStartElement("crosses", "http://schemas.openxmlformats.org/drawingml/2006/chart");
		xmlwrtr.WriteAttributeString("val", (!flipAxisPos) ? "autoZero" : "max");
		xmlwrtr.WriteEndElement();
		xmlwrtr.WriteEndElement();
	}
}
