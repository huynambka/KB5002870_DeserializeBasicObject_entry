using System;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DataGraphicRecalcColor
{
	internal enum GraphicElementType
	{
		None,
		Path,
		Rectangle,
		Ellipse
	}

	internal enum FillType
	{
		None,
		Solid,
		Gradients2,
		Gradients3,
		Radial
	}

	internal enum FillPatterns
	{
		NoPattern = 0,
		SolidPattern = 1,
		HatchedBDiagonal = 2,
		HatchedCrossFill = 3,
		HatchedDiagCross = 4,
		HatchedFDiagonal = 5,
		HatchedHorizontal = 6,
		HatchedVertical = 7,
		Pattern8 = 8,
		Pattern9 = 9,
		Pattern10 = 10,
		Pattern11 = 11,
		Pattern12 = 12,
		Pattern13 = 13,
		Pattern14 = 14,
		Pattern15 = 15,
		Pattern16 = 16,
		Pattern17 = 17,
		Pattern18 = 18,
		Pattern19 = 19,
		Pattern20 = 20,
		Pattern21 = 21,
		Pattern22 = 22,
		Pattern23 = 23,
		Pattern24 = 24,
		GradientFirst = 25,
		GradientLeftToRightHorz = 25,
		GradientCenterOutHorz = 26,
		GradientRightToLeftHorz = 27,
		GradientTopToBottomVert = 28,
		GradientCenterOutVert = 29,
		GradientBottomToTopVert = 30,
		GradientTopLeftRect = 31,
		GradientTopRightRect = 32,
		GradientBottomLeftRect = 33,
		GradientBottomRightRect = 34,
		GradientCenterOutRect = 35,
		GradientTopLeftRadial = 36,
		GradientTopRightRadial = 37,
		GradientBottomLeftRadial = 38,
		GradientBottomRightRadial = 39,
		GradientCenterOutRadial = 40,
		GradientLast = 41,
		NumFillPatterns = 41,
		CustomFillPattern = 254
	}

	private const string DefaultNamespaceUri = "";

	private const string AttributeColor = "Color";

	private const string AttributeOpacity = "Opacity";

	private const string AttributeOffset = "Offset";

	private const string AttributeStartPoint = "StartPoint";

	private const string AttributeEndPoint = "EndPoint";

	private const string AttributeCenter = "Center";

	private const string AttributeGradientOrigin = "GradientOrigin";

	private const string AttributeRadiusX = "RadiusX";

	private const string AttributeRadiusY = "RadiusY";

	private const string ElementSolidColorBrush = "SolidColorBrush";

	private const string ElementLinearGradientBrush = "LinearGradientBrush";

	private const string ElementLinearGradientBrushGradientStops = "LinearGradientBrush.GradientStops";

	private const string ElementRadialGradientBrush = "RadialGradientBrush";

	private const string ElementRadialGradientBrushGradientStops = "RadialGradientBrush.GradientStops";

	private const string ElementGradientStop = "GradientStop";

	private const string ElementTextBlockForeground = "TextBlock.Foreground";

	private const string GeometryPath = "Path";

	private const string GeometryRectangle = "Rectangle";

	private const string GeometryEllipse = "Ellipse";

	private const string GraphicXPathCurrent = "./x:{0}";

	private const string GraphicXPathCurrentFill = "./x:{0}.Fill";

	private const string GraphicXPathRootFill = "/x:{0}.Fill";

	private const string GraphicXPathStrokeColor = "./x:{0}/x:{0}.Stroke/x:SolidColorBrush";

	private const string GraphicXPathFill = "./x:{0}/x:{0}.Fill";

	private const string GraphicXPathElementFill = "{0}.Fill";

	private const string GraphicXPathCurrentNoLine = "./x:{0}[not(contains(@Name,'_line'))]";

	private string foregroundColorString;

	private string backgroundColorString;

	private float foregroundTrans;

	private float backgroundTrans;

	private float lineColorTrans;

	private FillPatterns pattern;

	private string startPoint;

	private string endPoint;

	private string offset1;

	private string offset2;

	private string offset3;

	private string gradientOrigin;

	private string center;

	private string radiusX;

	private string radiusY;

	private string lineColorString;

	private string textColorString;

	private PublishedDiagram publishedDiagram;

	private XAMLUpdater xamlUpdater;

	internal DataGraphicRecalcColor(VGSPage vgsPage, XAMLUpdater xamlUpdaterIn)
	{
		pattern = FillPatterns.SolidPattern;
		publishedDiagram = vgsPage.PublishedDiagram;
		xamlUpdater = xamlUpdaterIn;
	}

	internal static GraphicElementType GetGraphicTypeFromName(XPathNavigator shapeGraphic, out string graphicTypeString)
	{
		GraphicElementType result = GraphicElementType.None;
		graphicTypeString = "";
		if (shapeGraphic == null)
		{
			return GraphicElementType.None;
		}
		if (string.Compare(shapeGraphic.LocalName, "Path", StringComparison.Ordinal) == 0)
		{
			result = GraphicElementType.Path;
			graphicTypeString = "Path";
		}
		else if (string.Compare(shapeGraphic.LocalName, "Rectangle", StringComparison.Ordinal) == 0)
		{
			result = GraphicElementType.Rectangle;
			graphicTypeString = "Rectangle";
		}
		else if (string.Compare(shapeGraphic.LocalName, "Ellipse", StringComparison.Ordinal) == 0)
		{
			result = GraphicElementType.Ellipse;
			graphicTypeString = "Ellipse";
		}
		return result;
	}

	internal static GraphicElementType GetGraphicType(XPathNavigator shapeGraphic, XAMLUpdater xamlUpdater, out string graphicTypeString)
	{
		GraphicElementType graphicElementType = GraphicElementType.None;
		graphicTypeString = "";
		if (shapeGraphic == null)
		{
			return GraphicElementType.None;
		}
		string xpathString = "./x:Path";
		if (XAMLUpdater.SelectXPathNode(xpathString, shapeGraphic, xamlUpdater.NamespaceManager, out var newNode))
		{
			graphicElementType = GraphicElementType.Path;
			graphicTypeString = "Path";
		}
		if (graphicElementType == GraphicElementType.None)
		{
			xpathString = "./x:Rectangle";
			if (XAMLUpdater.SelectXPathNode(xpathString, shapeGraphic, xamlUpdater.NamespaceManager, out newNode))
			{
				graphicElementType = GraphicElementType.Rectangle;
				graphicTypeString = "Rectangle";
			}
		}
		if (graphicElementType == GraphicElementType.None)
		{
			xpathString = "./x:Ellipse";
			if (XAMLUpdater.SelectXPathNode(xpathString, shapeGraphic, xamlUpdater.NamespaceManager, out newNode))
			{
				graphicElementType = GraphicElementType.Ellipse;
				graphicTypeString = "Ellipse";
			}
		}
		return graphicElementType;
	}

	internal static void AddOpacityAttribute(XmlWriter element, string opacityValue)
	{
		if (element != null && !string.IsNullOrEmpty(opacityValue))
		{
			element.WriteAttributeString("Opacity", opacityValue);
		}
	}

	internal static string ApplyTransparency(string colorString, float transparency)
	{
		if (colorString == null || colorString.Length == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(colorString);
		if (transparency > 0f && (double)transparency <= 1.0)
		{
			string s = colorString.TrimStart('#');
			int num = int.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			num &= 0xFFFFFF;
			int num2 = checked((int)(255f * (1f - transparency)));
			stringBuilder.Append("#");
			stringBuilder.Append(num2.ToString("X2", CultureInfo.InvariantCulture));
			stringBuilder.Append(num.ToString("X6", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	internal void Reset()
	{
		foregroundColorString = null;
		backgroundColorString = null;
		foregroundTrans = 0f;
		backgroundTrans = 0f;
		lineColorTrans = 0f;
		startPoint = null;
		endPoint = null;
		offset1 = null;
		offset2 = null;
		offset3 = null;
		gradientOrigin = null;
		center = null;
		radiusX = null;
		radiusY = null;
		lineColorString = null;
		textColorString = null;
		pattern = FillPatterns.SolidPattern;
	}

	internal void FillPattern(FormulaToken token)
	{
		if (token != null)
		{
			pattern = token.ToFillPattern();
		}
	}

	internal void Foreground(FormulaToken token)
	{
		if (token != null)
		{
			foregroundColorString = token.ToXAMLColor(publishedDiagram);
		}
	}

	internal void ForegroundTrans(FormulaToken token)
	{
		if (token != null && token.ConvertToFloat())
		{
			foregroundTrans = (float)Convert.ToDouble(token.TokenValue, CultureInfo.InvariantCulture);
		}
	}

	internal void Background(FormulaToken token)
	{
		if (token != null)
		{
			backgroundColorString = token.ToXAMLColor(publishedDiagram);
		}
	}

	internal void BackgroundTrans(FormulaToken token)
	{
		if (token != null && token.ConvertToFloat())
		{
			backgroundTrans = (float)Convert.ToDouble(token.TokenValue, CultureInfo.InvariantCulture);
		}
	}

	internal void LineColor(FormulaToken token)
	{
		if (token != null)
		{
			lineColorString = token.ToXAMLColor(publishedDiagram);
		}
	}

	internal void LineColorTrans(FormulaToken token)
	{
		if (token != null && token.ConvertToFloat())
		{
			lineColorTrans = (float)Convert.ToDouble(token.TokenValue, CultureInfo.InvariantCulture);
		}
	}

	internal void TextColor(FormulaToken token)
	{
		if (token != null)
		{
			textColorString = token.ToXAMLColor(publishedDiagram);
		}
	}

	internal bool UpdateColorNode(XPathNavigator colorNode, string startElement)
	{
		if (colorNode == null)
		{
			return false;
		}
		XPathNavigator xPathNavigator = colorNode.Clone();
		bool flag = false;
		string opacityValue = null;
		if (colorNode.MoveToFirstChild())
		{
			opacityValue = colorNode.GetAttribute("Opacity", "");
			colorNode.MoveToParent();
		}
		switch (GetFillMapping())
		{
		case FillType.Solid:
			if (foregroundColorString != null)
			{
				XmlWriter xmlWriter3 = colorNode.InsertAfter();
				xmlWriter3.WriteStartElement(startElement);
				xmlWriter3.WriteStartElement("SolidColorBrush");
				xmlWriter3.WriteAttributeString("Color", foregroundColorString);
				AddOpacityAttribute(xmlWriter3, opacityValue);
				xmlWriter3.WriteEndElement();
				xmlWriter3.WriteEndElement();
				xmlWriter3.Flush();
				xmlWriter3.Close();
				colorNode.MoveToParent();
				flag = true;
			}
			break;
		case FillType.Gradients2:
			if (foregroundColorString != null && backgroundColorString != null)
			{
				XmlWriter xmlWriter2 = colorNode.InsertAfter();
				xmlWriter2.WriteStartElement(startElement);
				xmlWriter2.WriteStartElement("LinearGradientBrush");
				xmlWriter2.WriteAttributeString("StartPoint", startPoint);
				xmlWriter2.WriteAttributeString("EndPoint", endPoint);
				AddOpacityAttribute(xmlWriter2, opacityValue);
				xmlWriter2.WriteStartElement("LinearGradientBrush.GradientStops");
				xmlWriter2.WriteStartElement("GradientStop");
				xmlWriter2.WriteAttributeString("Color", foregroundColorString);
				xmlWriter2.WriteAttributeString("Offset", offset1);
				xmlWriter2.WriteEndElement();
				xmlWriter2.WriteStartElement("GradientStop");
				xmlWriter2.WriteAttributeString("Color", backgroundColorString);
				xmlWriter2.WriteAttributeString("Offset", offset2);
				xmlWriter2.WriteEndElement();
				xmlWriter2.WriteEndElement();
				xmlWriter2.WriteEndElement();
				xmlWriter2.WriteEndElement();
				xmlWriter2.Flush();
				xmlWriter2.Close();
				colorNode.MoveToParent();
				flag = true;
			}
			break;
		case FillType.Gradients3:
			if (foregroundColorString != null && backgroundColorString != null)
			{
				XmlWriter xmlWriter4 = colorNode.InsertAfter();
				xmlWriter4.WriteStartElement(startElement);
				xmlWriter4.WriteStartElement("LinearGradientBrush");
				xmlWriter4.WriteAttributeString("StartPoint", startPoint);
				xmlWriter4.WriteAttributeString("EndPoint", endPoint);
				AddOpacityAttribute(xmlWriter4, opacityValue);
				xmlWriter4.WriteStartElement("LinearGradientBrush.GradientStops");
				xmlWriter4.WriteStartElement("GradientStop");
				xmlWriter4.WriteAttributeString("Color", backgroundColorString);
				xmlWriter4.WriteAttributeString("Offset", offset1);
				xmlWriter4.WriteEndElement();
				xmlWriter4.WriteStartElement("GradientStop");
				xmlWriter4.WriteAttributeString("Color", foregroundColorString);
				xmlWriter4.WriteAttributeString("Offset", offset2);
				xmlWriter4.WriteEndElement();
				xmlWriter4.WriteStartElement("GradientStop");
				xmlWriter4.WriteAttributeString("Color", backgroundColorString);
				xmlWriter4.WriteAttributeString("Offset", offset3);
				xmlWriter4.WriteEndElement();
				xmlWriter4.WriteEndElement();
				xmlWriter4.WriteEndElement();
				xmlWriter4.WriteEndElement();
				xmlWriter4.Flush();
				xmlWriter4.Close();
				colorNode.MoveToParent();
				flag = true;
			}
			break;
		case FillType.Radial:
			if (foregroundColorString != null && backgroundColorString != null)
			{
				XmlWriter xmlWriter = colorNode.InsertAfter();
				xmlWriter.WriteStartElement(startElement);
				xmlWriter.WriteStartElement("RadialGradientBrush");
				xmlWriter.WriteAttributeString("Center", center);
				xmlWriter.WriteAttributeString("GradientOrigin", gradientOrigin);
				xmlWriter.WriteAttributeString("RadiusX", radiusX);
				xmlWriter.WriteAttributeString("RadiusY", radiusY);
				AddOpacityAttribute(xmlWriter, opacityValue);
				xmlWriter.WriteStartElement("RadialGradientBrush.GradientStops");
				xmlWriter.WriteStartElement("GradientStop");
				xmlWriter.WriteAttributeString("Color", foregroundColorString);
				xmlWriter.WriteAttributeString("Offset", offset1);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("GradientStop");
				xmlWriter.WriteAttributeString("Color", backgroundColorString);
				xmlWriter.WriteAttributeString("Offset", offset2);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				xmlWriter.Close();
				colorNode.MoveToParent();
				flag = true;
			}
			break;
		case FillType.None:
			flag = true;
			break;
		}
		if (flag)
		{
			xPathNavigator.DeleteSelf();
		}
		return flag;
	}

	internal bool ApplyNoFill(XPathNavigator geometryNavigator, int sectionIndex)
	{
		bool result = false;
		if (geometryNavigator == null)
		{
			return false;
		}
		if (GetGraphicTypeFromName(geometryNavigator, out var graphicTypeString) != GraphicElementType.None)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "./x:{0}[contains(@Name,'_G{1}_')]/x:{0}.Fill | ./x:Canvas[@Tag = 'Shdw']/x:{0}[contains(@Name,'_G{1}_')]/x:{0}.Fill", new object[2]
			{
				graphicTypeString,
				sectionIndex.ToString(CultureInfo.InvariantCulture)
			});
			if (XAMLUpdater.SelectXPathNode(text, geometryNavigator, xamlUpdater.NamespaceManager, out var newNode))
			{
				pattern = FillPatterns.NoPattern;
				result = UpdateColorNode(newNode, text);
			}
		}
		return result;
	}

	internal bool ApplyNoLine(XPathNavigator geometryNavigator, int sectionIndex)
	{
		bool result = false;
		if (geometryNavigator == null)
		{
			return false;
		}
		if (GetGraphicTypeFromName(geometryNavigator, out var graphicTypeString) != GraphicElementType.None)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "./x:{0}[contains(@Name,'_G{1}_')]/x:{0}.Stroke | ./x:Canvas[@Tag = 'Shdw']/x:{0}[contains(@Name,'_G{1}_')]/x:{0}.Stroke", new object[2]
			{
				graphicTypeString,
				sectionIndex.ToString(CultureInfo.InvariantCulture)
			});
			if (XAMLUpdater.SelectXPathNode(text, geometryNavigator, xamlUpdater.NamespaceManager, out var newNode))
			{
				pattern = FillPatterns.NoPattern;
				result = UpdateColorNode(newNode, text);
			}
		}
		return result;
	}

	internal bool ApplyFillColor(XPathNavigator shapeGraphic)
	{
		bool flag = false;
		if (shapeGraphic == null)
		{
			return false;
		}
		if (foregroundTrans != 0f)
		{
			foregroundColorString = ApplyTransparency(foregroundColorString, foregroundTrans);
		}
		if (backgroundTrans != 0f)
		{
			backgroundColorString = ApplyTransparency(backgroundColorString, backgroundTrans);
		}
		if (GetGraphicType(shapeGraphic, xamlUpdater, out var graphicTypeString) != GraphicElementType.None)
		{
			string xpathString = string.Format(CultureInfo.InvariantCulture, "./x:{0}[not(contains(@Name,'_line'))]", new object[1] { graphicTypeString });
			string text = string.Format(CultureInfo.InvariantCulture, "{0}.Fill", new object[1] { graphicTypeString });
			string xpathString2 = string.Format(CultureInfo.InvariantCulture, "./x:{0}.Fill", new object[1] { graphicTypeString });
			XPathNodeIterator xPathNodeIterator = XAMLUpdater.SelectXPathNodes(xpathString, shapeGraphic, xamlUpdater.NamespaceManager);
			while (xPathNodeIterator.MoveNext())
			{
				XPathNavigator current = xPathNodeIterator.Current;
				if (current == null)
				{
					continue;
				}
				XPathNavigator newNode = null;
				bool flag2 = false;
				flag = XAMLUpdater.SelectXPathNode(xpathString2, current, xamlUpdater.NamespaceManager, out newNode);
				if (!flag)
				{
					XmlWriter xmlWriter = current.PrependChild();
					xmlWriter.WriteStartElement(text);
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
					xmlWriter.Close();
					flag = XAMLUpdater.SelectXPathNode(xpathString2, current, xamlUpdater.NamespaceManager, out newNode);
					flag2 = true;
				}
				if (flag)
				{
					flag = UpdateColorNode(newNode, text);
					if (!flag && flag2)
					{
						newNode.DeleteSelf();
					}
				}
			}
		}
		return flag;
	}

	internal bool ApplyLineColor(XPathNavigator shapeGraphic)
	{
		bool result = false;
		if (shapeGraphic == null)
		{
			return false;
		}
		if (lineColorString == null || lineColorString.Length == 0)
		{
			return true;
		}
		if (lineColorTrans != 0f)
		{
			lineColorString = ApplyTransparency(lineColorString, lineColorTrans);
		}
		if (GetGraphicType(shapeGraphic, xamlUpdater, out var graphicTypeString) != GraphicElementType.None)
		{
			string xpathString = string.Format(CultureInfo.InvariantCulture, "./x:{0}/x:{0}.Stroke/x:SolidColorBrush", new object[1] { graphicTypeString });
			XPathNodeIterator xPathNodeIterator = XAMLUpdater.SelectXPathNodes(xpathString, shapeGraphic, xamlUpdater.NamespaceManager);
			while (xPathNodeIterator.MoveNext())
			{
				XPathNavigator current = xPathNodeIterator.Current;
				if (current != null && current.MoveToAttribute("Color", ""))
				{
					current.SetTypedValue(lineColorString);
					current.MoveToParent();
					result = true;
				}
			}
		}
		return result;
	}

	internal bool ApplyTextColor(XPathNavigator shapeGraphic)
	{
		bool flag = false;
		if (shapeGraphic == null)
		{
			return false;
		}
		if (textColorString == null || textColorString.Length == 0)
		{
			return true;
		}
		string xpathString = "./x:TextBlock/x:TextBlock.Foreground/x:SolidColorBrush";
		if (XAMLUpdater.SelectXPathNode(xpathString, shapeGraphic, xamlUpdater.NamespaceManager, out var newNode) && newNode.MoveToAttribute("Color", ""))
		{
			newNode.SetTypedValue(textColorString);
			newNode.MoveToParent();
			flag = true;
		}
		if (!flag)
		{
			xpathString = "./x:TextBlock";
			if (XAMLUpdater.SelectXPathNode(xpathString, shapeGraphic, xamlUpdater.NamespaceManager, out var newNode2))
			{
				XmlWriter xmlWriter = newNode2.PrependChild();
				xmlWriter.WriteStartElement("TextBlock.Foreground");
				xmlWriter.WriteStartElement("SolidColorBrush");
				xmlWriter.WriteAttributeString("Color", textColorString);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				xmlWriter.Close();
				newNode2.MoveToParent();
				flag = true;
			}
		}
		return flag;
	}

	internal FillType GetFillMapping()
	{
		FillType result = FillType.None;
		if (pattern == FillPatterns.NoPattern)
		{
			result = FillType.None;
		}
		else if (pattern == FillPatterns.SolidPattern)
		{
			result = FillType.Solid;
		}
		else if (pattern < FillPatterns.GradientFirst)
		{
			result = FillType.Solid;
		}
		else if (pattern >= FillPatterns.GradientFirst && pattern < FillPatterns.GradientLast)
		{
			switch (pattern)
			{
			case FillPatterns.GradientFirst:
				result = FillType.Gradients2;
				startPoint = "0,0.5";
				endPoint = "1,0.5";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientCenterOutHorz:
				result = FillType.Gradients3;
				startPoint = "0,0.5";
				endPoint = "1,0.5";
				offset1 = "0";
				offset2 = "0.5";
				offset3 = "1";
				break;
			case FillPatterns.GradientRightToLeftHorz:
				result = FillType.Gradients2;
				startPoint = "1,0.5";
				endPoint = "0,0.5";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientTopToBottomVert:
				result = FillType.Gradients2;
				startPoint = "0.5,0";
				endPoint = "0.5,1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientCenterOutVert:
				result = FillType.Gradients3;
				startPoint = "0.5,0";
				endPoint = "0.5,1";
				offset1 = "0";
				offset2 = "0.5";
				offset3 = "1";
				break;
			case FillPatterns.GradientBottomToTopVert:
				result = FillType.Gradients2;
				startPoint = "0.5,1";
				endPoint = "0.5,0";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientTopLeftRect:
				result = FillType.Radial;
				gradientOrigin = "0,0";
				center = "0,0";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientTopRightRect:
				result = FillType.Radial;
				gradientOrigin = "1,0";
				center = "1,0";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientBottomLeftRect:
				result = FillType.Radial;
				gradientOrigin = "0,1";
				center = "0,1";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientBottomRightRect:
				result = FillType.Radial;
				gradientOrigin = "1,1";
				center = "1,1";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientCenterOutRect:
				result = FillType.Radial;
				gradientOrigin = "0.5,0.5";
				center = "0.5,0.5";
				radiusX = "0.6";
				radiusY = "0.6";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientTopLeftRadial:
				result = FillType.Radial;
				gradientOrigin = "0,0";
				center = "0,0";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientTopRightRadial:
				result = FillType.Radial;
				gradientOrigin = "1,0";
				center = "1,0";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientBottomLeftRadial:
				result = FillType.Radial;
				gradientOrigin = "0,1";
				center = "0,1";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientBottomRightRadial:
				result = FillType.Radial;
				gradientOrigin = "1,1";
				center = "1,1";
				radiusX = "1";
				radiusY = "1";
				offset1 = "0";
				offset2 = "1";
				break;
			case FillPatterns.GradientCenterOutRadial:
				result = FillType.Radial;
				gradientOrigin = "0.5,0.5";
				center = "0.5,0.5";
				radiusX = "0.5";
				radiusY = "0.5";
				offset1 = "0";
				offset2 = "1";
				break;
			}
		}
		return result;
	}
}
