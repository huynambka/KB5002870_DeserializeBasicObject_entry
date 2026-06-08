using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal static class SimpleDocumentWriter
{
	private const string XmlPageElement = "Page";

	private const string XmlPagesElement = "Pages";

	private const string XmlPageInfoElement = "PageInfo";

	private const string XmlShapeInfoElement = "ShapeInfo";

	private const string XmlHyperlinksElement = "Hyperlinks";

	private const string XmlHyperlinkElement = "Hyperlink";

	private const string XmlShapeDataItemsElement = "ShapeDataItems";

	private const string XmlShapeDataElement = "ShapeData";

	private const string XmlShapesElement = "Shapes";

	private const string XmlShapeElement = "Shape";

	private const string XmlPathElement = "Path";

	private const string XmlDocumentIDAttribute = "DocumentID";

	private const string XmlDocumentETagAttribute = "DocumentTimestamp";

	private const string XmlRequiresCheckoutAttribute = "RequiresCheckout";

	private const string XmlReadOnlyAttribute = "ReadOnly";

	private const string XmlRefreshWarningAttribute = "RefreshWarning";

	private const string XmlViewOnlyAttribute = "ViewOnly";

	private const string XmlUnsupportedFeaturesAttribute = "UnsupportedFeatures";

	private const string XmlDataBindingConflictAttribute = "DataBindingConflict";

	private const string XmlPageIdAttribute = "ID";

	private const string XmlPageContentBoundsAttribute = "ContentBounds";

	private const string XmlNameAttribute = "Name";

	private const string XmlDisplayNameAttribute = "DisplayName";

	private const string XmlAltTextAttribute = "visAltText";

	private const string XmlAltDescriptionAttribute = "visAltDescription";

	private const string XmlGuidAttribute = "Guid";

	private const string XmlTabOrderInfoAttribute = "TabOrderString";

	private const string XmlShapeTextAttribute = "ShapeText";

	private const string XmlLayoutAttribute = "Layout";

	private const string XmlDescriptionAttribute = "Description";

	private const string XmlSubAddressAttribute = "SubAddress";

	private const string XmlSubAddressShapeAttribute = "SubAddressShape";

	private const string XmlDefaultAttribute = "Default";

	private const string XmlZoomAttribute = "Zoom";

	private const string XmlValueAttribute = "Value";

	private const string XmlFormatAttribute = "Format";

	private const string XmlFormattedValueAttribute = "FormattedValue";

	private const string XmlTypeAttribute = "Type";

	private const string XmlLangIDAttribute = "LangID";

	private const string XmlUnitLabelAttribute = "UnitLabel";

	private const string XmlCalendarIDAttribute = "CalendarID";

	private const string XmlCurrencyIDAttribute = "CurrencyID";

	private const string XmlServerActionAttribute = "ServerAction";

	private const string XmlUnitAttribute = "Unit";

	private const string XmlDisplayUnitAttribute = "DisplayUnit";

	private const string XmlBindingIDAttribute = "BindingID";

	private const string XmlHyperlinkIDAttribute = "BindingID";

	private const string XmlShapeAttribute = "Shape";

	private const string XmlDataAttribute = "Data";

	public static void CompressToStream(SimpleDocument simpleDocument, Stream stream)
	{
		GZipStream gZipStream = new GZipStream(stream, CompressionMode.Compress, leaveOpen: true);
		try
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.CloseOutput = true;
			using XmlWriter writer = XmlWriter.Create(gZipStream, xmlWriterSettings);
			gZipStream = null;
			Write(simpleDocument, writer);
		}
		finally
		{
			gZipStream?.Dispose();
		}
	}

	public static void Write(SimpleDocument simpleDocument, XmlWriter writer)
	{
		writer.WriteStartElement("Page");
		WriteDocumentInfo(simpleDocument, writer);
		WritePageInfo(simpleDocument, writer);
		WriteShapeInfo(simpleDocument, writer);
		WriteOutlines(simpleDocument, writer);
		writer.WriteEndElement();
	}

	private static void WriteDocumentInfo(SimpleDocument simpleDocument, XmlWriter writer)
	{
		writer.WriteAttributeString("DocumentID", simpleDocument.ID);
		writer.WriteAttributeString("DocumentTimestamp", simpleDocument.ETag);
		writer.WriteAttributeString("RequiresCheckout", simpleDocument.FileRequiresCheckout ? "1" : "0");
		writer.WriteAttributeString("ReadOnly", simpleDocument.FileReadOnly ? "1" : "0");
		writer.WriteAttributeString("RefreshWarning", simpleDocument.RefreshWarning ? "1" : "0");
		writer.WriteAttributeString("ViewOnly", simpleDocument.FileViewOnly ? "1" : "0");
		Document ownerDocument = simpleDocument.Page.OwnerDocument;
		if (ownerDocument.HasUnsupportedFeatures)
		{
			writer.WriteAttributeString("UnsupportedFeatures", ((int)ownerDocument.Info.UnsupportedFeatures).ToString(CultureInfo.InvariantCulture));
		}
		writer.WriteAttributeString("DataBindingConflict", ownerDocument.Info.ExistDataBindingConflicts ? "1" : "0");
	}

	private static void WritePageInfo(SimpleDocument simpleDocument, XmlWriter writer)
	{
		Page page = simpleDocument.Page;
		string value = (string.IsNullOrEmpty(page.DisplayName) ? page.Name : page.DisplayName);
		writer.WriteAttributeString("Name", value);
		Bounds contentBounds = simpleDocument.ContentBounds;
		checked
		{
			writer.WriteAttributeString("ContentBounds", string.Format(CultureInfo.InvariantCulture, "{{\"x\":{0},\"y\":{1},\"width\":{2},\"height\":{3}}}", contentBounds.Left, contentBounds.Top, contentBounds.Right - contentBounds.Left, contentBounds.Bottom - contentBounds.Top));
			writer.WriteStartElement("Pages");
			PageContainer pages = page.OwnerDocument.Pages;
			for (int i = 0; i < pages.Count; i++)
			{
				page = pages[i];
				if (page.IsRenderable)
				{
					writer.WriteStartElement("PageInfo");
					writer.WriteAttributeString("ID", page.ID.ToString(CultureInfo.InvariantCulture));
					value = (string.IsNullOrEmpty(page.DisplayName) ? page.Name : page.DisplayName);
					writer.WriteAttributeString("Name", value);
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
		}
	}

	private static void WriteShapeInfo(SimpleDocument simpleDocument, XmlWriter writer)
	{
		for (ShapeInfo shapeInfo = simpleDocument.First; shapeInfo != null; shapeInfo = shapeInfo.Next)
		{
			WriteOneShapeInfo(shapeInfo, writer);
		}
	}

	private static void WriteOneShapeInfo(ShapeInfo shapeInfo, XmlWriter writer)
	{
		Shape shape = shapeInfo.Shape;
		writer.WriteStartElement("ShapeInfo");
		writer.WriteAttributeString("Name", shapeInfo.ShapeID);
		string value = shapeInfo.TabYIndex + "_" + shapeInfo.TabXIndex;
		writer.WriteAttributeString("TabOrderString", value);
		if (shapeInfo.Shape.RichText != null)
		{
			string plainText = shapeInfo.Shape.RichText.GetPlainText(shapeInfo.Shape);
			if (!string.IsNullOrEmpty(plainText))
			{
				writer.WriteAttributeString("ShapeText", plainText);
			}
		}
		if (!string.IsNullOrEmpty(shape.DisplayName))
		{
			writer.WriteAttributeString("DisplayName", shape.DisplayName);
		}
		else if (!string.IsNullOrEmpty(shape.Name))
		{
			writer.WriteAttributeString("DisplayName", shape.Name);
		}
		if (shape.User != null)
		{
			UserItem userItem = shape.User["visAltText"];
			if (userItem != null)
			{
				string value2 = (string)userItem.Value;
				writer.WriteAttributeString("visAltText", value2);
			}
			UserItem userItem2 = shape.User["visAltDescription"];
			if (userItem2 != null)
			{
				string value3 = (string)userItem2.Value;
				writer.WriteAttributeString("visAltDescription", value3);
			}
		}
		if (shape.Guid != null)
		{
			writer.WriteAttributeString("Guid", ((Guid)shape.Guid).ToString("D"));
		}
		Bounds bounds = shapeInfo.Bounds;
		if (shapeInfo.Draw1DSelection)
		{
			writer.WriteAttributeString("Layout", string.Format(CultureInfo.InvariantCulture, "{{\"type\":\"1D\",\"points\":{{\"beginX\":{0},\"beginY\":{1},\"endX\":{2},\"endY\":{3}}}}}", shapeInfo.OneDEndPoints[0].X, shapeInfo.OneDEndPoints[0].Y, shapeInfo.OneDEndPoints[1].X, shapeInfo.OneDEndPoints[1].Y));
		}
		else
		{
			writer.WriteAttributeString("Layout", checked(string.Format(CultureInfo.InvariantCulture, "{{\"type\":\"2D\",\"bounds\":{{\"x\":{0},\"y\":{1},\"width\":{2},\"height\":{3}}}}}", bounds.Left, bounds.Top, bounds.Right - bounds.Left, bounds.Bottom - bounds.Top)));
		}
		WriteHyperlinkInfo(shapeInfo.Hyperlinks, writer);
		WriteDataItemInfo(shapeInfo.DataItems, writer);
		writer.WriteEndElement();
	}

	private static void WriteHyperlinkInfo(List<HyperlinkInfo> hyperlinks, XmlWriter writer)
	{
		if (hyperlinks == null)
		{
			return;
		}
		writer.WriteStartElement("Hyperlinks");
		foreach (HyperlinkInfo hyperlink in hyperlinks)
		{
			WriteOneHyperlinkInfo(hyperlink, writer);
		}
		writer.WriteEndElement();
	}

	private static void WriteOneHyperlinkInfo(HyperlinkInfo hyperlinkInfo, XmlWriter writer)
	{
		writer.WriteStartElement("Hyperlink");
		writer.WriteAttributeString("Name", hyperlinkInfo.Name);
		if (!string.IsNullOrEmpty(hyperlinkInfo.Target))
		{
			writer.WriteAttributeString("Value", hyperlinkInfo.Target);
		}
		if (!string.IsNullOrEmpty(hyperlinkInfo.Description))
		{
			writer.WriteAttributeString("Description", hyperlinkInfo.Description);
		}
		if (!string.IsNullOrEmpty(hyperlinkInfo.PageName))
		{
			writer.WriteAttributeString("SubAddress", hyperlinkInfo.PageName);
		}
		if (!string.IsNullOrEmpty(hyperlinkInfo.ShapeName))
		{
			writer.WriteAttributeString("SubAddressShape", hyperlinkInfo.ShapeName);
		}
		if (!string.IsNullOrEmpty(hyperlinkInfo.Zoom))
		{
			writer.WriteAttributeString("Zoom", hyperlinkInfo.Zoom);
		}
		writer.WriteAttributeString("Default", hyperlinkInfo.IsDefault ? "true" : "false");
		writer.WriteEndElement();
	}

	private static void WriteDataItemInfo(List<DataItemInfo> dataItems, XmlWriter writer)
	{
		if (dataItems == null)
		{
			return;
		}
		writer.WriteStartElement("ShapeDataItems");
		foreach (DataItemInfo dataItem in dataItems)
		{
			WriteOneDataItemInfo(dataItem, writer);
		}
		writer.WriteEndElement();
	}

	private static void WriteOneDataItemInfo(DataItemInfo dataItemInfo, XmlWriter writer)
	{
		writer.WriteStartElement("ShapeData");
		writer.WriteAttributeString("Name", dataItemInfo.Label);
		if (!string.IsNullOrEmpty(dataItemInfo.FormattedValue))
		{
			writer.WriteAttributeString("FormattedValue", dataItemInfo.FormattedValue.TrimEnd());
		}
		if (!string.IsNullOrEmpty(dataItemInfo.Value))
		{
			writer.WriteAttributeString("Value", dataItemInfo.Value);
		}
		if (!string.IsNullOrEmpty(dataItemInfo.Format))
		{
			writer.WriteAttributeString("Format", dataItemInfo.Format);
		}
		writer.WriteEndElement();
	}

	private static void WriteOutlines(SimpleDocument simpleDocument, XmlWriter writer)
	{
		writer.WriteStartElement("Shapes");
		for (ShapeInfo shapeInfo = simpleDocument.Last; shapeInfo != null; shapeInfo = shapeInfo.Previous)
		{
			if (shapeInfo.Outline != null)
			{
				writer.WriteStartElement("Shape");
				writer.WriteAttributeString("Name", shapeInfo.ShapeID);
				WriteOneOutline(shapeInfo.Outline, writer);
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
	}

	private static void WriteOneOutline(List<Point2D> outline, XmlWriter writer)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		writer.WriteStartElement("Path");
		writer.WriteAttributeString("Shape", "poly");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Point2D item in outline)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0},{1}", checked(new object[2]
			{
				(int)item.X,
				(int)item.Y
			})));
		}
		writer.WriteAttributeString("Data", stringBuilder.ToString());
		writer.WriteEndElement();
	}
}
