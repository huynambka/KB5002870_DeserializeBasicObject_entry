using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;
using Microsoft.Office.Visio.Server.TextComposer;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class XAMLUpdater
{
	public struct TextUpdate
	{
		public string content;

		public string color;

		public string id;
	}

	internal enum CoordCacheStates
	{
		Invalid,
		True,
		False
	}

	public struct ShapeReference
	{
		public string ShapeID;

		public int SectionIndex;

		public bool HasModel;

		public bool IsEllipse;

		public ShapeReference(string shapeID, int sectionIndex, bool hasModel, bool isEllipse)
		{
			ShapeID = shapeID;
			SectionIndex = sectionIndex;
			HasModel = hasModel;
			IsEllipse = isEllipse;
		}
	}

	private const string ShapeGraphicsXPath = "//*[@Name={0}]";

	private const string DefaultNamespaceUri = "";

	private const string XamlNamespaceUri = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

	private const string BeginX = "BeginX";

	private const string BeginY = "BeginY";

	private const string EndX = "EndX";

	private const string EndY = "EndY";

	private const string Angle = "Angle";

	private const string FlipX = "FlipX";

	private const string FlipY = "FlipY";

	private const string Width = "Width";

	private const string Height = "Height";

	private const string LocPinX = "LocPinX";

	private const string LocPinY = "LocPinY";

	private const string PinX = "PinX";

	private const string PinY = "PinY";

	private const string HideText = "HideText";

	private const string FillBackground = "FillBackground";

	private const string FillBackgroundTrans = "FillBackgroundTrans";

	private const string FillForeground = "FillForeground";

	private const string FillForegroundTrans = "FillForegroundTrans";

	private const string FillPattern = "FillPattern";

	private const string ShadowObliqueAngle = "ShadowObliqueAngle";

	private const string ShadowOffsetX = "ShadowOffsetX";

	private const string ShadowOffsetY = "ShadowOffsetY";

	private const string ShadowScaleFactor = "ShadowScaleFactor";

	private const string ShadowType = "ShadowType";

	private const string ShadowBackground = "ShadowBackground";

	private const string ShadowBackgroundTrans = "ShadowBackgroundTrans";

	private const string ShadowForeground = "ShadowForeground";

	private const string ShadowForegroundTrans = "ShadowForegroundTrans";

	private const string ShadowPattern = "ShadowPattern";

	private const string BeginArrow = "BeginArrow";

	private const string BeginArrowSize = "BeginArrowSize";

	private const string EndArrow = "EndArrow";

	private const string EndArrowSize = "EndArrowSize";

	private const string FontWeight = "FontWeight";

	private const string FontStyle = "FontStyle";

	private const string LineCap = "LineCap";

	private const string LineColor = "LineColor";

	private const string LineColorTrans = "LineColorTrans";

	private const string LinePattern = "LinePattern";

	private const string LineWeight = "LineWeight";

	private const string Matrix = "Matrix";

	private const string MatrixTransform = "MatrixTransform";

	private const string TransformGroup = "TransformGroup";

	private const string TranslateTransform = "TranslateTransform";

	private const string SkewTransform = "SkewTransform";

	private const string Rounding = "Rounding";

	private const string AlignBottom = "AlignBottom";

	private const string AlignCenter = "AlignCenter";

	private const string AlignLeft = "AlignLeft";

	private const string AlignMiddle = "AlignMiddle";

	private const string AlignRight = "AlignRight";

	private const string AlignTop = "AlignTop";

	private const string RenderTransform = "RenderTransform";

	private const string TextBlock = "TextBlock";

	private const string TextBlockRenderTransform = "TextBlock.RenderTransform";

	private const string GlyphsRenderTransform = "Glyphs.RenderTransform";

	private const string CanvasRenderTransform = "Canvas.RenderTransform";

	private const string TextAngle = "TextAngle";

	private const string TextLocPinX = "TextLocPinX";

	private const string TextLocPinY = "TextLocPinY";

	private const string TextPinX = "TextPinX";

	private const string TextPinY = "TextPinY";

	private const string TextHeight = "TextHeight";

	private const string TextWidth = "TextWidth";

	private const string NoFillGeom = "NoFillGeom";

	private const string NoLineGeom = "NoLineGeom";

	private const string NoShowGeom = "NoShowGeom";

	private const string TextColor = "TextColor";

	private const string StrokeThickness = "StrokeThickness";

	private const string Visibility = "Visibility";

	private const string Opacity = "Opacity";

	private const string Source = "Source";

	private const string CollapsedValue = "Collapsed";

	private const string VisibleValue = "Visible";

	private const string Indices = "Indices";

	private const string UnicodeString = "UnicodeString";

	private const string FontFamily = "FontFamily";

	private const string FontSize = "FontSize";

	private const string FontUri = "FontUri";

	private const string Tag = "Tag";

	private const string GlyphsFill = "Glyphs.Fill";

	private const string SolidColorBrush = "SolidColorBrush";

	private const string ColorTag = "Color";

	private const string FillTag = "Fill";

	private const string Canvas = "Canvas";

	private const string AttributeColor = "Color";

	private const string SelectXPath = "//xaml:{0}";

	private const string ShapeTypeFill = "{0}.Fill";

	private const string ShapeTypeStroke = "{0}.Stroke";

	private const string ElementLinearGradientBrush = "LinearGradientBrush";

	private const string ElementRadialGradientBrush = "RadialGradientBrush";

	private const string ElementTextBlockForeground = "TextBlock.Foreground";

	private const string GlyphXPath = "//xaml:Glyphs";

	private const string CanvasXPath = "//xaml:Canvas";

	private const string CanvasBackground = "Canvas.Background";

	private const string ImageBrush = "ImageBrush";

	private const char MoveToChar = 'M';

	private const char LineToChar = 'L';

	private const char ArcChar = 'A';

	private const char DoneChar = 'Z';

	private const string DefaultTextColor = "#FF000000";

	private string cachedSheetNameToNavigateTo;

	private XmlNamespaceManager namespaceManager;

	private string sheetName;

	private XPathNavigator fullShapeGraphicsNavigator;

	private XPathNavigator currentShapeNavigator;

	private DataGraphicRecalcColor colorRecalc;

	private DataGraphicRecalcTransform transformRecalc = new DataGraphicRecalcTransform();

	private DataGraphicRecalcTransform textTransformRecalc = new DataGraphicRecalcTransform();

	private bool updated;

	private Dictionary<ShapeReference, List<GeometryCoord>> updatedPathData = new Dictionary<ShapeReference, List<GeometryCoord>>();

	private Dictionary<string, TextUpdate> updatedTextData = new Dictionary<string, TextUpdate>();

	private VGSPage vgsPage;

	private PublishedDiagram publishedDiagram;

	private List<DiagramResource> updatedFonts;

	private float drawingUnitsPerPageUnit = 1f;

	internal bool Updated
	{
		get
		{
			return updated;
		}
		set
		{
			updated = value;
		}
	}

	internal List<DiagramResource> UpdatedFonts => updatedFonts;

	internal XmlNamespaceManager NamespaceManager => namespaceManager;

	public float DrawingUnitsPerPageUnit => drawingUnitsPerPageUnit;

	internal XAMLUpdater(XPathNavigator navigator, VGSPage page)
	{
		fullShapeGraphicsNavigator = navigator;
		updatedFonts = new List<DiagramResource>();
		namespaceManager = new XmlNamespaceManager(fullShapeGraphicsNavigator.NameTable);
		namespaceManager.AddNamespace("x", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
		vgsPage = page;
		publishedDiagram = vgsPage.PublishedDiagram;
		colorRecalc = new DataGraphicRecalcColor(vgsPage, this);
		SetPageToViewportTransform();
	}

	private void SetPageToViewportTransform()
	{
		bool flag = false;
		XPathNodeIterator xPathNodeIterator = SelectXPathNodes("//x:Canvas[x:TextBlock/x:Run][x:Canvas/x:Glyphs]", fullShapeGraphicsNavigator, NamespaceManager);
		while (!flag && xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			float? num = null;
			XPathNodeIterator xPathNodeIterator2 = SelectXPathNodes("x:TextBlock/x:Run/@FontSize", current, NamespaceManager);
			if (xPathNodeIterator2.MoveNext())
			{
				num = Convert.ToSingle(xPathNodeIterator2.Current.Value, CultureInfo.InvariantCulture);
			}
			XPathNodeIterator xPathNodeIterator3 = SelectXPathNodes("x:Canvas/x:Glyphs/@FontRenderingEmSize", current, NamespaceManager);
			if (num.HasValue && xPathNodeIterator3.MoveNext())
			{
				float num2 = Convert.ToSingle(xPathNodeIterator3.Current.Value, CultureInfo.InvariantCulture);
				if ((double)num2 > 0.0001)
				{
					drawingUnitsPerPageUnit = num.Value / num2;
					flag = true;
				}
			}
		}
	}

	public static XPathNodeIterator SelectXPathNodes(string xpathString, XPathNavigator currentNode, XmlNamespaceManager namespaceManager)
	{
		XPathExpression xPathExpression = currentNode.Compile(xpathString);
		xPathExpression.SetContext(namespaceManager);
		return currentNode.Select(xPathExpression);
	}

	internal static double AttributeValueOrZero(XPathNavigator navigator, string name)
	{
		double result = 0.0;
		if (navigator.MoveToAttribute(name, ""))
		{
			result = navigator.ValueAsDouble;
			navigator.MoveToParent();
		}
		return result;
	}

	internal static string XPathExpressionForGeometrySectionModel(string elementType, int sectionIndex)
	{
		return string.Format(CultureInfo.InvariantCulture, "(./x:{0})[contains(@Name,'_G{1}_')][contains(@Name,'_model')]", new object[2]
		{
			elementType,
			sectionIndex.ToString(CultureInfo.InvariantCulture)
		});
	}

	internal static string XPathExpressionForGeometrySection(string elementType, int sectionIndex)
	{
		return string.Format(CultureInfo.InvariantCulture, "(./x:{0} | ./x:Canvas[@Tag = 'Shdw']/x:{0})[contains(@Name,'_G{1}_')][not(contains(@Name, '_model'))]", new object[2]
		{
			elementType,
			sectionIndex.ToString(CultureInfo.InvariantCulture)
		});
	}

	internal static bool SelectXPathNode(string xpathString, XPathNavigator currentNode, XmlNamespaceManager namespaceManager, out XPathNavigator newNode)
	{
		XPathExpression xPathExpression = currentNode.Compile(xpathString);
		xPathExpression.SetContext(namespaceManager);
		newNode = currentNode.SelectSingleNode(xPathExpression);
		return newNode != null;
	}

	internal static void ColorAndVisibilityFromGlyphNodes(XPathNodeIterator glyphNodes, out string selectedColor, out string visibleState)
	{
		selectedColor = "";
		visibleState = "Visible";
		XPathNodeIterator xPathNodeIterator = glyphNodes.Clone();
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			if (current.MoveToAttribute("Visibility", ""))
			{
				visibleState = current.Value;
				current.MoveToParent();
			}
			if (current.MoveToChild("Glyphs.Fill", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				if (current.MoveToChild("SolidColorBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
				{
					if (current.MoveToAttribute("Color", ""))
					{
						selectedColor = current.Value;
						current.MoveToParent();
					}
					current.MoveToParent();
				}
				current.MoveToParent();
			}
			else if (current.MoveToAttribute("Fill", ""))
			{
				selectedColor = current.Value;
				current.MoveToParent();
			}
			if (!string.IsNullOrEmpty(selectedColor))
			{
				break;
			}
		}
	}

	internal static string GetColor(string rawColor)
	{
		string result = "";
		if (rawColor.StartsWith("#") && rawColor.Length == 7)
		{
			rawColor = rawColor.TrimStart('#');
			result = $"#FF{rawColor.ToUpper()}";
		}
		return result;
	}

	internal static void SetContrast(ref string xmlString, string bgColor, string fgColor)
	{
		string color = GetColor(bgColor);
		string color2 = GetColor(fgColor);
		if (!string.IsNullOrEmpty(color) && !string.IsNullOrEmpty(color2))
		{
			XmlDocument xmlDocument = new XmlDocument();
			VwaUtility.SafeLoadXml(xmlString, xmlDocument);
			XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("xaml", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
			XPathNodeIterator glyphNodesIterator = SelectXPathNodes("//xaml:Glyphs", xPathNavigator, xmlNamespaceManager);
			xmlDocument = setTextContrast(xmlDocument, glyphNodesIterator, color2);
			xmlDocument = setShapesContrast(xmlDocument, xPathNavigator, xmlNamespaceManager, color, color2);
			xmlString = xmlDocument.OuterXml;
		}
	}

	private static XmlDocument setTextContrast(XmlDocument xmlDoc, XPathNodeIterator glyphNodesIterator, string foregroundColor)
	{
		while (glyphNodesIterator.MoveNext())
		{
			XPathNavigator current = glyphNodesIterator.Current;
			if (current.MoveToAttribute("Visibility", ""))
			{
				Console.WriteLine(current.Value);
				current.MoveToParent();
			}
			if (!current.MoveToChild("Glyphs.Fill", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				continue;
			}
			if (current.MoveToChild("SolidColorBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				if (current.MoveToAttribute("Color", ""))
				{
					if (!string.IsNullOrEmpty(current.Value))
					{
						current.SetValue(foregroundColor);
					}
					current.MoveToParent();
				}
				current.MoveToParent();
			}
			current.MoveToParent();
		}
		return xmlDoc;
	}

	private static XmlDocument setShapesContrast(XmlDocument xmlDoc, XPathNavigator docNavigator, XmlNamespaceManager manager, string backgroundColor, string foregroundColor)
	{
		XPathNodeIterator xPathNodeIterator = SelectXPathNodes("//xaml:Canvas", docNavigator, manager);
		XPathNavigator current = xPathNodeIterator.Current;
		if (current.MoveToFollowing("Canvas.Background", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			if (current.MoveToChild("SolidColorBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				if (current.MoveToAttribute("Color", ""))
				{
					current.SetValue(backgroundColor);
					current.MoveToParent();
				}
				current.MoveToParent();
			}
			current.MoveToRoot();
		}
		string[] array = new string[3] { "Path", "Rectangle", "Ellipse" };
		string[] array2 = array;
		foreach (string arg in array2)
		{
			string xpathString = $"//xaml:{arg}";
			string localName = $"{arg}.Fill";
			string localName2 = $"{arg}.Stroke";
			XPathNodeIterator xPathNodeIterator2 = SelectXPathNodes(xpathString, docNavigator, manager);
			while (xPathNodeIterator2.MoveNext())
			{
				XPathNavigator current2 = xPathNodeIterator2.Current;
				if (current2.MoveToChild(localName, "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
				{
					if (current2.MoveToChild("SolidColorBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
					{
						if (current2.MoveToAttribute("Color", ""))
						{
							if (!string.IsNullOrEmpty(current2.Value))
							{
								current2.SetValue(backgroundColor);
							}
							current2.MoveToParent();
						}
						current2.MoveToParent();
					}
					else if (current2.MoveToChild("ImageBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation") || current2.MoveToChild("LinearGradientBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation") || current2.MoveToChild("RadialGradientBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
					{
						XPathNavigator xPathNavigator = current2.Clone();
						XmlWriter xmlWriter = current2.InsertAfter();
						xmlWriter.WriteStartElement("SolidColorBrush");
						xmlWriter.WriteAttributeString("Color", backgroundColor);
						xmlWriter.WriteEndElement();
						xmlWriter.Flush();
						xmlWriter.Close();
						current2.MoveToParent();
						xPathNavigator.DeleteSelf();
					}
					current2.MoveToParent();
				}
				if (!current2.MoveToChild(localName2, "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
				{
					continue;
				}
				if (current2.MoveToChild("SolidColorBrush", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
				{
					if (current2.MoveToAttribute("Color", ""))
					{
						if (!string.IsNullOrEmpty(current2.Value))
						{
							current2.SetValue(foregroundColor);
						}
						current2.MoveToParent();
					}
					current2.MoveToParent();
				}
				current2.MoveToParent();
			}
		}
		return xmlDoc;
	}

	internal static string RenderTransformFromTextBlock(XPathNavigator textBlockNav)
	{
		string result = "";
		if (textBlockNav.MoveToChild("TextBlock.RenderTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			if (textBlockNav.MoveToChild("MatrixTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				if (textBlockNav.MoveToAttribute("Matrix", ""))
				{
					result = textBlockNav.Value;
					textBlockNav.MoveToParent();
				}
				textBlockNav.MoveToParent();
			}
			textBlockNav.MoveToParent();
		}
		else if (textBlockNav.MoveToAttribute("RenderTransform", ""))
		{
			result = textBlockNav.Value;
			textBlockNav.MoveToParent();
		}
		return result;
	}

	internal static double HeightFromTextBlock(XPathNavigator textBlockNav)
	{
		double result = 0.0;
		if (textBlockNav.MoveToAttribute("Height", ""))
		{
			string value = textBlockNav.Value;
			result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			textBlockNav.MoveToParent();
		}
		return result;
	}

	internal static double WidthFromTextBlock(XPathNavigator textBlockNav)
	{
		double result = 0.0;
		if (textBlockNav.MoveToAttribute("Width", ""))
		{
			string value = textBlockNav.Value;
			result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			textBlockNav.MoveToParent();
		}
		return result;
	}

	internal static string TagFromTextBlock(XPathNavigator textBlockNav)
	{
		string result = "Left;Top;;1.2;0.0;0.0;0.0;0.0";
		if (textBlockNav.MoveToAttribute("Tag", ""))
		{
			result = textBlockNav.Value;
			textBlockNav.MoveToParent();
		}
		return result;
	}

	internal static double FontSizeFromTextRun(XPathNavigator runNav)
	{
		double result = 0.0;
		if (runNav.MoveToAttribute("FontSize", ""))
		{
			string value = runNav.Value;
			result = Convert.ToSingle(value, CultureInfo.InvariantCulture);
			runNav.MoveToParent();
		}
		return result;
	}

	internal static string FontFamilyFromTextRun(XPathNavigator runNav)
	{
		string result = "Calibri";
		if (runNav.MoveToAttribute("FontFamily", ""))
		{
			result = runNav.Value;
			runNav.MoveToParent();
		}
		return result;
	}

	internal static void FontStyleFromTextRun(XPathNavigator runNav, ref bool isBold, ref bool isItalic)
	{
		if (runNav.MoveToAttribute("FontWeight", ""))
		{
			if (runNav.Value == "Bold")
			{
				isBold = true;
			}
			runNav.MoveToParent();
		}
		if (runNav.MoveToAttribute("FontStyle", ""))
		{
			if (runNav.Value == "Italic")
			{
				isItalic = true;
			}
			runNav.MoveToParent();
		}
	}

	internal static void RunObfuscation(string fileName, byte[] bytes)
	{
		string g = fileName.Split('.')[0];
		byte[] array = new Guid(g).ToByteArray();
		ref byte reference = ref bytes[0];
		checked
		{
			reference ^= array[15];
			ref byte reference2 = ref bytes[1];
			reference2 ^= array[14];
			ref byte reference3 = ref bytes[2];
			reference3 ^= array[13];
			ref byte reference4 = ref bytes[3];
			reference4 ^= array[12];
			ref byte reference5 = ref bytes[4];
			reference5 ^= array[11];
			ref byte reference6 = ref bytes[5];
			reference6 ^= array[10];
			ref byte reference7 = ref bytes[6];
			reference7 ^= array[9];
			ref byte reference8 = ref bytes[7];
			reference8 ^= array[8];
			ref byte reference9 = ref bytes[8];
			reference9 ^= array[6];
			ref byte reference10 = ref bytes[9];
			reference10 ^= array[7];
			ref byte reference11 = ref bytes[10];
			reference11 ^= array[4];
			ref byte reference12 = ref bytes[11];
			reference12 ^= array[5];
			ref byte reference13 = ref bytes[12];
			reference13 ^= array[0];
			ref byte reference14 = ref bytes[13];
			reference14 ^= array[1];
			ref byte reference15 = ref bytes[14];
			reference15 ^= array[2];
			ref byte reference16 = ref bytes[15];
			reference16 ^= array[3];
			ref byte reference17 = ref bytes[16];
			reference17 ^= array[15];
			ref byte reference18 = ref bytes[17];
			reference18 ^= array[14];
			ref byte reference19 = ref bytes[18];
			reference19 ^= array[13];
			ref byte reference20 = ref bytes[19];
			reference20 ^= array[12];
			ref byte reference21 = ref bytes[20];
			reference21 ^= array[11];
			ref byte reference22 = ref bytes[21];
			reference22 ^= array[10];
			ref byte reference23 = ref bytes[22];
			reference23 ^= array[9];
			ref byte reference24 = ref bytes[23];
			reference24 ^= array[8];
			ref byte reference25 = ref bytes[24];
			reference25 ^= array[6];
			ref byte reference26 = ref bytes[25];
			reference26 ^= array[7];
			ref byte reference27 = ref bytes[26];
			reference27 ^= array[4];
			ref byte reference28 = ref bytes[27];
			reference28 ^= array[5];
			ref byte reference29 = ref bytes[28];
			reference29 ^= array[0];
			ref byte reference30 = ref bytes[29];
			reference30 ^= array[1];
			ref byte reference31 = ref bytes[30];
			reference31 ^= array[2];
			ref byte reference32 = ref bytes[31];
			reference32 ^= array[3];
		}
	}

	private static void AddNewGlyphsNodes(XPathNavigator glyphsCanvasNav, List<List<Chunk>> lines)
	{
		foreach (List<Chunk> line in lines)
		{
			for (int i = 0; i < line.Count; i = checked(i + 1))
			{
				glyphsCanvasNav.AppendChildElement("", "Glyphs", null, null);
			}
		}
	}

	internal static void CreateUnmanagedFontSubsetBytes(byte[] managedBytes, string fontUri, ref IntPtr unmanagedBytes, ref int countOfBytes)
	{
		byte[] array = (byte[])managedBytes.Clone();
		RunObfuscation(fontUri, array);
		unmanagedBytes = Marshal.AllocHGlobal(array.Length);
		countOfBytes = array.Length;
		Marshal.Copy(array, 0, unmanagedBytes, countOfBytes);
	}

	internal static void DoTheRounding(double radius, ref List<PointF> points, ref List<GeometryCoord> result)
	{
		PointF pointF = points[0];
		PointF pointF2 = points[1];
		PointF pointF3 = points[2];
		PointF pointF4 = new PointF(pointF.X - pointF2.X, pointF.Y - pointF2.Y);
		PointF pointF5 = new PointF(pointF3.X - pointF2.X, pointF3.Y - pointF2.Y);
		float num = Convert.ToSingle(Math.Sqrt(pointF4.X * pointF4.X + pointF4.Y * pointF4.Y));
		float num2 = Convert.ToSingle(Math.Sqrt(pointF5.X * pointF5.X + pointF5.Y * pointF5.Y));
		double num3 = Convert.ToDouble(pointF4.X * pointF5.Y - pointF4.Y * pointF5.X);
		double x = Convert.ToDouble(pointF4.X * pointF5.X + pointF4.Y * pointF5.Y);
		if (Math.Abs(num) > 0.1f && Math.Abs(num2) > 0.1f && Math.Abs(num3) > 0.10000000149011612)
		{
			double num4 = Math.Atan2(num3, x);
			EllipticalArcToCoord.SweepDirection sweepDir = ((!(num4 < 0.0)) ? EllipticalArcToCoord.SweepDirection.Counterclockwise : EllipticalArcToCoord.SweepDirection.Clockwise);
			float num5 = Convert.ToSingle(Math.Tan(Math.Abs(num4) / 2.0));
			float val = Convert.ToSingle(Math.Min(radius, num5 * num2));
			val = Convert.ToSingle(Math.Min(val, num5 * num));
			float num6 = 1f - val / (num5 * num);
			float num7 = val / (num5 * num2);
			PointF pointF6 = new PointF(pointF.X + num6 * (pointF2.X - pointF.X), pointF.Y + num6 * (pointF2.Y - pointF.Y));
			PointF value = new PointF(pointF2.X + num7 * (pointF3.X - pointF2.X), pointF2.Y + num7 * (pointF3.Y - pointF2.Y));
			string x2 = Convert.ToString(pointF6.X, CultureInfo.InvariantCulture);
			string y = Convert.ToString(pointF6.Y, CultureInfo.InvariantCulture);
			result.Add(new LineToCoord(x2, y, 'L'));
			result.Add(new EllipticalArcToCoord(result[checked(result.Count - 1)], radius, radius, 0.0, EllipticalArcToCoord.ArcType.SmallArc, sweepDir, value.X, value.Y, 'A'));
			points.RemoveAt(0);
			points[0] = value;
		}
		else
		{
			result.Add(new LineToCoord(pointF2.X.ToString(CultureInfo.InvariantCulture), pointF2.Y.ToString(CultureInfo.InvariantCulture), 'L'));
			points.RemoveAt(0);
		}
	}

	internal static void FlushPoints(ref List<PointF> points, ref List<GeometryCoord> pathElements)
	{
		if (points.Count > 0)
		{
			points.RemoveAt(0);
			foreach (PointF point in points)
			{
				pathElements.Add(new LineToCoord(point.X.ToString(CultureInfo.InvariantCulture), point.Y.ToString(CultureInfo.InvariantCulture), 'L'));
			}
		}
		points.Clear();
	}

	internal bool InitSheet(string currentSheetName)
	{
		bool flag = false;
		if (fullShapeGraphicsNavigator == null)
		{
			return false;
		}
		updated = false;
		colorRecalc.Reset();
		transformRecalc.Reset();
		textTransformRecalc.Reset();
		return SetCurrentShapeNavigator(currentSheetName);
	}

	internal XPathNavigator GetCurrentShapeNavigator(bool getClone)
	{
		if (getClone && currentShapeNavigator != null)
		{
			return currentShapeNavigator.Clone();
		}
		return currentShapeNavigator;
	}

	internal bool SetCurrentShapeNavigator(string sheetNameToNavigateTo)
	{
		if (fullShapeGraphicsNavigator == null)
		{
			return false;
		}
		if (currentShapeNavigator != null && sheetNameToNavigateTo == cachedSheetNameToNavigateTo)
		{
			return true;
		}
		cachedSheetNameToNavigateTo = sheetNameToNavigateTo;
		sheetName = sheetNameToNavigateTo;
		string xpath = string.Format(CultureInfo.InvariantCulture, "//*[@Name={0}]", new object[1] { VwaUtility.XPathEscapeSingleQuote(sheetName) });
		XPathExpression xPathExpression = fullShapeGraphicsNavigator.Compile(xpath);
		xPathExpression.SetContext(namespaceManager);
		currentShapeNavigator = fullShapeGraphicsNavigator.SelectSingleNode(xPathExpression);
		return currentShapeNavigator != null;
	}

	internal bool PostUpdate(Page page)
	{
		bool result = false;
		transformRecalc.ApplyShapeTransform(this, GetCurrentShapeNavigator(getClone: true), page);
		textTransformRecalc.ApplyTextTransform(this, GetCurrentShapeNavigator(getClone: true), vgsPage, page, sheetName);
		bool flag = colorRecalc.ApplyFillColor(GetCurrentShapeNavigator(getClone: true));
		bool flag2 = colorRecalc.ApplyLineColor(GetCurrentShapeNavigator(getClone: true));
		bool flag3 = colorRecalc.ApplyTextColor(GetCurrentShapeNavigator(getClone: true));
		if (flag || flag2 || flag3)
		{
			updated = true;
		}
		currentShapeNavigator = null;
		return result;
	}

	internal List<GeometryCoord> PostUpdateGeometryFromModel(ShapeReference shapeReference, List<GeometryCoord> pathElements)
	{
		List<GeometryCoord> pathElements2 = new List<GeometryCoord>();
		checked
		{
			if (SetCurrentShapeNavigator(shapeReference.ShapeID))
			{
				string xpathString = XPathExpressionForGeometrySectionModel(shapeReference.IsEllipse ? "Ellipse" : "Path", shapeReference.SectionIndex);
				SelectXPathNode(xpathString, currentShapeNavigator, NamespaceManager, out var newNode);
				if (shapeReference.IsEllipse && pathElements.Count == 1 && pathElements[0] is EllipseCoord)
				{
					EllipseCoord ellipseCoord = pathElements[0] as EllipseCoord;
					if (newNode != null)
					{
						AssignAttributeValue(newNode, "Canvas.Left", ellipseCoord.CanvasLeft, addAttribute: false);
						AssignAttributeValue(newNode, "Canvas.Top", ellipseCoord.CanvasTop, addAttribute: false);
						AssignAttributeValue(newNode, "Width", ellipseCoord.Width, addAttribute: false);
						AssignAttributeValue(newNode, "Height", ellipseCoord.Height, addAttribute: false);
					}
					return ellipseCoord.PathMarkup;
				}
				double num = 0.0;
				if (newNode != null && newNode.MoveToAttribute("Tag", ""))
				{
					num = newNode.ValueAsDouble;
					newNode.MoveToParent();
				}
				using (Matrix matrix = vgsPage.PublishedDiagram.VGSDataGraphic.GetPage(vgsPage.PageName).ViewTransform.Clone())
				{
					Point[] array = new Point[1]
					{
						new Point(1, 0)
					};
					matrix.VectorTransformPoints(array);
					num *= Math.Sqrt(Convert.ToDouble(array[0].X * array[0].X + array[0].Y * array[0].Y));
				}
				List<PointF> points = new List<PointF>();
				foreach (GeometryCoord pathElement in pathElements)
				{
					if (pathElement == null)
					{
						continue;
					}
					if (pathElement is LineToCoord lineToCoord)
					{
						PointF item = new PointF(Convert.ToSingle(lineToCoord.XCoordAsDouble()), Convert.ToSingle(lineToCoord.YCoordAsDouble()));
						points.Add(item);
						if (points.Count < 3)
						{
							if (points.Count == 1)
							{
								pathElements2.Add(new LineToCoord(points[0].X.ToString(CultureInfo.InvariantCulture), points[0].Y.ToString(CultureInfo.InvariantCulture), 'M'));
							}
						}
						else
						{
							DoTheRounding(num, ref points, ref pathElements2);
						}
					}
					else if (pathElement is EllipticalArcToCoord ellipticalArcToCoord)
					{
						FlushPoints(ref points, ref pathElements2);
						pathElements2.Add(ellipticalArcToCoord);
						points.Add(ellipticalArcToCoord.EndPoint);
					}
				}
				double num2 = 0.1;
				if (pathElements[0] is LineToCoord && points.Count == 2 && pathElements.Count >= 2 && Math.Abs((double)points[1].X - (pathElements[0] as LineToCoord).XCoordAsDouble()) < num2 && Math.Abs((double)points[1].Y - (pathElements[0] as LineToCoord).YCoordAsDouble()) < num2)
				{
					pathElements2.RemoveAt(0);
					points.Add(new PointF(Convert.ToSingle((pathElements[1] as LineToCoord).XCoordAsDouble()), Convert.ToSingle((pathElements[1] as LineToCoord).YCoordAsDouble())));
					DoTheRounding(num, ref points, ref pathElements2);
					if (pathElements2[pathElements2.Count - 1] is EllipticalArcToCoord)
					{
						LineToCoord item2 = new LineToCoord((pathElements2[pathElements2.Count - 1] as EllipticalArcToCoord).EndPoint.X.ToString(CultureInfo.InvariantCulture), (pathElements2[pathElements2.Count - 1] as EllipticalArcToCoord).EndPoint.Y.ToString(CultureInfo.InvariantCulture), 'M');
						pathElements2.Insert(0, item2);
					}
				}
				else
				{
					FlushPoints(ref points, ref pathElements2);
				}
			}
			return pathElements2;
		}
	}

	internal bool PostUpdateGeometry()
	{
		ULS.SendTraceTag(1647602017u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering XAMLUpdater.PostUpdateGeometry");
		bool result = false;
		foreach (KeyValuePair<ShapeReference, List<GeometryCoord>> updatedPathDatum in updatedPathData)
		{
			List<GeometryCoord> list = (updatedPathDatum.Key.HasModel ? PostUpdateGeometryFromModel(updatedPathDatum.Key, updatedPathDatum.Value) : updatedPathDatum.Value);
			if (!SetCurrentShapeNavigator(updatedPathDatum.Key.ShapeID))
			{
				continue;
			}
			string xpathString = XPathExpressionForGeometrySection("Path", updatedPathDatum.Key.SectionIndex);
			XPathNodeIterator xPathNodeIterator = SelectXPathNodes(xpathString, currentShapeNavigator, NamespaceManager);
			while (xPathNodeIterator.MoveNext())
			{
				XPathNavigator current2 = xPathNodeIterator.Current;
				if (!current2.MoveToAttribute("Data", ""))
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder();
				CoordCacheStates coordCacheStates = CoordCacheStates.Invalid;
				CoordCacheStates coordCacheStates2 = CoordCacheStates.Invalid;
				double value = 0.0;
				double value2 = 0.0;
				for (int i = 0; i < list.Count; i = checked(i + 1))
				{
					string value3 = "";
					if (list[i] is LineToCoord lineToCoord)
					{
						value3 = lineToCoord.GetXAMLString();
						if (!updatedPathDatum.Key.IsEllipse)
						{
							if (coordCacheStates != CoordCacheStates.False)
							{
								if (coordCacheStates == CoordCacheStates.Invalid)
								{
									coordCacheStates = CoordCacheStates.True;
								}
								else if (!lineToCoord.IsXCoordEqual(value))
								{
									coordCacheStates = CoordCacheStates.False;
								}
								value = lineToCoord.XCoordAsDouble();
							}
							if (coordCacheStates2 != CoordCacheStates.False)
							{
								if (coordCacheStates2 == CoordCacheStates.Invalid)
								{
									coordCacheStates2 = CoordCacheStates.True;
								}
								else if (!lineToCoord.IsYCoordEqual(value2))
								{
									coordCacheStates2 = CoordCacheStates.False;
								}
								value2 = lineToCoord.YCoordAsDouble();
							}
						}
					}
					else if (list[i] is EllipticalArcToCoord ellipticalArcToCoord)
					{
						value3 = ellipticalArcToCoord.GetXAMLString();
					}
					stringBuilder.Append(value3);
					stringBuilder.Append(" ");
				}
				string text = stringBuilder.ToString().TrimEnd(' ');
				if (text != null)
				{
					current2.SetTypedValue(text);
					if (coordCacheStates == CoordCacheStates.True || coordCacheStates2 == CoordCacheStates.True)
					{
						current2.MoveToParent();
						AssignAttributeValue(current2, "Visibility", "Collapsed", addAttribute: true);
					}
					result = true;
				}
			}
		}
		currentShapeNavigator = null;
		updatedPathData.Clear();
		return result;
	}

	internal void SetTextValue(string sheetID, string newValue, string newColor, string runID)
	{
		try
		{
			updatedTextData.Add(sheetID, new TextUpdate
			{
				content = newValue,
				color = newColor,
				id = runID
			});
		}
		catch (ArgumentNullException)
		{
		}
	}

	internal bool FlushRecalcedText()
	{
		List<string> list = new List<string>(updatedTextData.Keys);
		bool result = false;
		foreach (string item in list)
		{
			if (InitSheet(item) && UpdateTextValue(publishedDiagram.VGSApp.DocCulture.LCID, item, null))
			{
				result = true;
			}
		}
		return result;
	}

	internal bool UpdateTextValue(int documentLCID, string textSheetID, double? recalculatedWidth)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		if (updatedTextData.TryGetValue(textSheetID, out var value))
		{
			string content = value.content;
			string color = value.color;
			string id = value.id;
			XPathNavigator xPathNavigator = null;
			if (textSheetID == sheetName)
			{
				xPathNavigator = currentShapeNavigator.Clone();
				if (!xPathNavigator.MoveToChild("TextBlock", "http://schemas.microsoft.com/winfx/2006/xaml/presentation") || !xPathNavigator.MoveToChild("Run", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
				{
					return false;
				}
			}
			else
			{
				string xpath = string.Format(CultureInfo.InvariantCulture, "//*[@Name={0}]", new object[1] { id });
				XPathExpression xPathExpression = fullShapeGraphicsNavigator.Compile(xpath);
				xPathExpression.SetContext(namespaceManager);
				xPathNavigator = fullShapeGraphicsNavigator.SelectSingleNode(xPathExpression);
			}
			if (xPathNavigator == null)
			{
				return false;
			}
			if (xPathNavigator.MoveToFirstChild())
			{
				bool flag;
				for (flag = true; flag && xPathNavigator.NodeType != XPathNodeType.Text; flag = xPathNavigator.MoveToNext())
				{
				}
				if (flag && xPathNavigator.NodeType == XPathNodeType.Text)
				{
					string value2 = xPathNavigator.Value;
					if (content == null || value2.Trim() != content)
					{
						updated = true;
						long ticks = DateTime.UtcNow.Ticks;
						PerfmonDuration val = new PerfmonDuration();
						val.Start(PCID.VsrvVGSTextDataBindingTime, PCID.VsrvVGSTextDataBindingTimeBase);
						if (ConvertTextBlockToGlyph(xPathNavigator, content ?? value2, color, documentLCID, textSheetID, recalculatedWidth))
						{
							updatedTextData.Remove(textSheetID);
						}
						val.End();
						long ticks2 = checked(DateTime.UtcNow.Ticks - ticks);
						TimeSpan timeSpan = new TimeSpan(ticks2);
						ULS.SendTraceTag(963406963u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Verbose, "Update Dynamic text WITH Uniscribe: {0:N2} milliseconds", timeSpan.Milliseconds);
					}
					else
					{
						updatedTextData.Remove(textSheetID);
					}
				}
			}
			else if (!string.IsNullOrEmpty(content))
			{
				updated = true;
				if (ConvertTextBlockToGlyph(xPathNavigator, content, color, documentLCID, textSheetID, recalculatedWidth))
				{
					updatedTextData.Remove(textSheetID);
				}
			}
			return true;
		}
		return false;
	}

	internal void ApplyItalicSimulation(XPathNavigator chunkNav, double originX, double originY)
	{
		chunkNav.AppendChildElement("", "Glyphs.RenderTransform", null, null);
		if (!chunkNav.MoveToChild("Glyphs.RenderTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			return;
		}
		chunkNav.AppendChildElement("", "TransformGroup", null, null);
		if (chunkNav.MoveToChild("TransformGroup", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			chunkNav.AppendChildElement("", "TranslateTransform", null, null);
			chunkNav.AppendChildElement("", "SkewTransform", null, null);
			if (chunkNav.MoveToChild("SkewTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				AssignAttributeValue(chunkNav, "AngleX", "-15", addAttribute: true);
				AssignAttributeValue(chunkNav, "AngleY", "0", addAttribute: true);
				chunkNav.MoveToParent();
			}
			chunkNav.AppendChildElement("", "TranslateTransform", null, null);
			XPathNodeIterator xPathNodeIterator = SelectXPathNodes("./x:TranslateTransform", chunkNav, NamespaceManager);
			if (xPathNodeIterator.MoveNext())
			{
				XPathNavigator current = xPathNodeIterator.Current;
				AssignAttributeValue(current, "X", (0.0 - originX).ToString(CultureInfo.InvariantCulture), addAttribute: true);
				AssignAttributeValue(current, "Y", (0.0 - originY).ToString(CultureInfo.InvariantCulture), addAttribute: true);
				if (xPathNodeIterator.MoveNext())
				{
					XPathNavigator current2 = xPathNodeIterator.Current;
					AssignAttributeValue(current2, "X", originX.ToString(CultureInfo.InvariantCulture), addAttribute: true);
					AssignAttributeValue(current2, "Y", originY.ToString(CultureInfo.InvariantCulture), addAttribute: true);
				}
			}
			chunkNav.MoveToParent();
		}
		chunkNav.MoveToParent();
	}

	internal string FontUriFromGlyphNodes(XPathNodeIterator glyphNodes)
	{
		string value = "";
		XPathNodeIterator xPathNodeIterator = glyphNodes.Clone();
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			if (current.MoveToAttribute("FontUri", ""))
			{
				string value2 = current.Value;
				if (!vgsPage.ResourceRemapping.TryGetValue(value2, out value))
				{
					value = Guid.NewGuid().ToString() + ".odttf";
					vgsPage.ResourceRemapping.Add(value2, value);
				}
				break;
			}
		}
		return value;
	}

	internal void UpdateGlyphsRenderTransform(XPathNavigator glyphsCanvasNavigator, string matrixValue)
	{
		if (!glyphsCanvasNavigator.MoveToChild("Canvas.RenderTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			glyphsCanvasNavigator.PrependChildElement("", "Canvas.RenderTransform", null, null);
		}
		else
		{
			glyphsCanvasNavigator.MoveToParent();
		}
		if (glyphsCanvasNavigator.MoveToChild("Canvas.RenderTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			if (!glyphsCanvasNavigator.MoveToChild("MatrixTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				glyphsCanvasNavigator.PrependChildElement("", "MatrixTransform", null, null);
			}
			else
			{
				glyphsCanvasNavigator.MoveToParent();
			}
			if (glyphsCanvasNavigator.MoveToChild("MatrixTransform", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				AssignAttributeValue(glyphsCanvasNavigator, "Matrix", matrixValue, addAttribute: true);
				glyphsCanvasNavigator.MoveToParent();
			}
			glyphsCanvasNavigator.MoveToParent();
		}
	}

	internal void StoreNewFontInResources(FontRecord fontRecord, string fontUri)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		if (fontRecord.cbNew == 0)
		{
			return;
		}
		byte[] array = new byte[fontRecord.cbNew];
		Marshal.Copy(fontRecord.rgbNew, array, 0, fontRecord.cbNew);
		RunObfuscation(fontUri, array);
		DiagramResource val = null;
		foreach (DiagramResource updatedFont in updatedFonts)
		{
			if (string.Compare(fontUri, updatedFont.Name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(1731278709u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Updating font {0}.", fontUri);
				val = updatedFont;
				break;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(1731278710u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Creating new font {0}.", fontUri);
			val = new DiagramResource();
			val.Name = fontRecord.resourceName;
			updatedFonts.Add(val);
		}
		val.ByteData = array;
	}

	internal bool WriteNodesForComposedLine(XPathNodeIterator newGlyphsNodes, List<Chunk> line, string fontUri, double fontSize, string fontColor, string visibility, bool simulateItalic, double originY, double offsetX, double GdiUnitsPerPageUnit)
	{
		double num = 0.0;
		num += offsetX;
		bool flag = false;
		foreach (Chunk item in line)
		{
			if (flag)
			{
				flag = false;
			}
			else if (!newGlyphsNodes.MoveNext())
			{
				return false;
			}
			XPathNavigator current2 = newGlyphsNodes.Current;
			if (string.IsNullOrEmpty(item.indices))
			{
				AssignAttributeValue(current2, "UnicodeString", item.unicodeString, addAttribute: true);
			}
			else
			{
				AssignAttributeValue(current2, "Indices", item.indices.Trim(";".ToCharArray()), addAttribute: true);
			}
			AssignAttributeValue(current2, "OriginX", num.ToString(CultureInfo.InvariantCulture), addAttribute: true);
			AssignAttributeValue(current2, "OriginY", originY.ToString(CultureInfo.InvariantCulture), addAttribute: true);
			AssignAttributeValue(current2, "FontUri", fontUri, addAttribute: true);
			AssignAttributeValue(current2, "FontRenderingEmSize", fontSize.ToString(CultureInfo.InvariantCulture), addAttribute: true);
			AssignAttributeValue(current2, "Fill", fontColor, addAttribute: true);
			AssignAttributeValue(current2, "Visibility", visibility, addAttribute: true);
			if (simulateItalic)
			{
				ApplyItalicSimulation(current2, num, originY);
			}
			num += (double)item.a / GdiUnitsPerPageUnit;
			if (current2.MoveToAttribute("UnicodeString", "") && string.IsNullOrEmpty(current2.Value))
			{
				current2.MoveToParent();
				XPathNavigator xPathNavigator = current2.Clone();
				if (newGlyphsNodes.MoveNext())
				{
					flag = true;
				}
				xPathNavigator.DeleteSelf();
			}
		}
		return true;
	}

	internal void DeleteExistingGlyphs(ref XPathNavigator currentNav, ref string fontUri, ref string glyphsColor, ref string visibleState)
	{
		XPathNavigator currentNode = currentNav.Clone();
		if (SelectXPathNode("ancestor::x:Canvas[1]/x:Canvas/x:Glyphs", currentNav, NamespaceManager, out currentNav))
		{
			currentNav.MoveToParent();
			XPathNodeIterator xPathNodeIterator = SelectXPathNodes("./x:Glyphs", currentNav, NamespaceManager);
			fontUri = FontUriFromGlyphNodes(xPathNodeIterator);
			ColorAndVisibilityFromGlyphNodes(xPathNodeIterator, out glyphsColor, out visibleState);
			bool flag = xPathNodeIterator.MoveNext();
			while (flag)
			{
				XPathNavigator xPathNavigator = xPathNodeIterator.Current.Clone();
				flag = xPathNodeIterator.MoveNext();
				xPathNavigator?.DeleteSelf();
			}
		}
		else
		{
			SelectXPathNode("ancestor::x:Canvas[1]", currentNode, NamespaceManager, out currentNav);
			currentNav.AppendChildElement("", "Canvas", null, null);
			SelectXPathNode("x:Canvas[last()]", currentNav, NamespaceManager, out currentNav);
			fontUri = Guid.NewGuid().ToString() + ".odttf";
		}
	}

	internal bool ConvertTextBlockToGlyph(XPathNavigator currentNav, string unicodeStr, string newColorValue, int documentLCID, string textSheetID, double? recalculatedWidth)
	{
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		if (currentNav.NodeType == XPathNodeType.Text)
		{
			currentNav.MoveToParent();
		}
		unicodeStr = unicodeStr.Trim();
		bool isBold = false;
		bool isItalic = false;
		string fontName = FontFamilyFromTextRun(currentNav);
		double num = FontSizeFromTextRun(currentNav);
		FontStyleFromTextRun(currentNav, ref isBold, ref isItalic);
		currentNav.MoveToParent();
		double num2 = recalculatedWidth ?? WidthFromTextBlock(currentNav);
		string text = TagFromTextBlock(currentNav);
		double num3 = HeightFromTextBlock(currentNav);
		string matrixValue = RenderTransformFromTextBlock(currentNav);
		if (DrawingUnitsPerPageUnit != 1f)
		{
			ApplyPageScale(ref matrixValue);
		}
		TextTransformInfo.Alignment alignment = TextTransformInfo.Alignment.Left;
		TextTransformInfo.Alignment alignment2 = TextTransformInfo.Alignment.Top;
		bool rTL = false;
		double num4 = 1.2;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		string[] array = text.Split(';');
		if (array.Length == 8)
		{
			alignment = ((array[0] == "Center") ? TextTransformInfo.Alignment.Center : ((array[0] == "Right") ? TextTransformInfo.Alignment.Right : TextTransformInfo.Alignment.Left));
			alignment2 = ((array[1] == "Center") ? TextTransformInfo.Alignment.Center : ((array[1] == "Bottom") ? TextTransformInfo.Alignment.Bottom : TextTransformInfo.Alignment.Top));
			rTL = array[2] == "RTL";
			num4 = num * (double)Convert.ToSingle(array[3], CultureInfo.InvariantCulture);
			num5 = Convert.ToSingle(array[4], CultureInfo.InvariantCulture);
			num6 = Convert.ToSingle(array[5], CultureInfo.InvariantCulture);
			num7 = Convert.ToSingle(array[6], CultureInfo.InvariantCulture);
			num8 = Convert.ToSingle(array[7], CultureInfo.InvariantCulture);
		}
		string fontUri = string.Empty;
		string empty = string.Empty;
		string glyphsColor = "#FF000000";
		string visibleState = "Visible";
		DeleteExistingGlyphs(ref currentNav, ref fontUri, ref glyphsColor, ref visibleState);
		glyphsColor = ((newColorValue.Length > 0) ? newColorValue : glyphsColor);
		IntPtr unmanagedBytes = new IntPtr(0);
		int countOfBytes = 0;
		foreach (DiagramResource updatedFont in updatedFonts)
		{
			if (string.Compare(updatedFont.Name, fontUri, StringComparison.OrdinalIgnoreCase) == 0)
			{
				CreateUnmanagedFontSubsetBytes(updatedFont.ByteData, fontUri, ref unmanagedBytes, ref countOfBytes);
				break;
			}
		}
		FontRecord val = new FontRecord();
		val.resourceName = fontUri;
		val.rgb = unmanagedBytes;
		val.cb = countOfBytes;
		GlyphGenerator val2 = new GlyphGenerator();
		checked
		{
			try
			{
				double num9 = ((num > 1E-05) ? (100.0 / num) : 1000.0);
				val2.Font = val;
				val2.FontName = fontName;
				val2.FontSize = (int)(num * num9);
				val2.LineWidth = (int)((num2 - num5 - num6) * num9);
				val2.RTL = rTL;
				val2.LocaleId = documentLCID;
				val2.Bold = isBold;
				val2.Italic = isItalic;
				List<List<Chunk>> list = val2.RenderText(unicodeStr);
				double num10 = (double)val2.Font.ascent / num9;
				double num11 = (double)val2.Font.descent / num9;
				double num12 = num10 + num11 + num7 + num8 + (double)(list.Count - 1) * num4;
				empty = val2.Font.resourceName;
				if (val2.Font.cb != 0)
				{
					Marshal.FreeHGlobal(val2.Font.rgb);
				}
				if (val2.Font.cbNew != 0)
				{
					StoreNewFontInResources(val2.Font, empty);
					val2.Font.FreeNewFont();
				}
				bool simulateItalic = val2.Font.simulateItalic;
				UpdateGlyphsRenderTransform(currentNav, matrixValue);
				AddNewGlyphsNodes(currentNav, list);
				XPathNodeIterator newGlyphsNodes = SelectXPathNodes("./x:Glyphs", currentNav, NamespaceManager);
				double num13 = 0.0;
				num13 += num10;
				double num14 = alignment2 switch
				{
					TextTransformInfo.Alignment.Center => (num3 - num12) / 2.0, 
					TextTransformInfo.Alignment.Bottom => num3 - num12, 
					TextTransformInfo.Alignment.Top => 0.0, 
					_ => 0.0, 
				} + num7;
				num13 += num14;
				double num15 = 0.0;
				foreach (List<Chunk> item in list)
				{
					double num16 = 0.0;
					foreach (Chunk item2 in item)
					{
						num16 += (double)item2.a / num9;
					}
					num15 = Math.Max(num16, num15);
					num16 += num5 + num6;
					double offsetX = alignment switch
					{
						TextTransformInfo.Alignment.Center => (num2 - num16) / 2.0, 
						TextTransformInfo.Alignment.Right => num2 - num16, 
						TextTransformInfo.Alignment.Left => 0.0, 
						_ => 0.0, 
					} + num5;
					if (!WriteNodesForComposedLine(newGlyphsNodes, item, empty, num, glyphsColor, visibleState, simulateItalic, num13, offsetX, num9))
					{
						return false;
					}
					num13 += num4;
				}
				if (!vgsPage.TxtTransformCache.ContainsKey(textSheetID))
				{
					TextTransformInfo value = new TextTransformInfo(num12, num3, num2, num7, num8, alignment2, alignment, num15 + num5 + num6);
					vgsPage.TxtTransformCache.Add(textSheetID, value);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return true;
		}
	}

	private void ApplyPageScale(ref string matrixValue)
	{
		if (DrawingUnitsPerPageUnit < 1E-05f)
		{
			return;
		}
		using Matrix matrix = new Matrix();
		float num = 1f / DrawingUnitsPerPageUnit;
		matrix.Scale(num, num, MatrixOrder.Append);
		char[] separator = new char[1] { ',' };
		string[] array = matrixValue.Split(separator);
		if (array.Length == 6)
		{
			float m = Convert.ToSingle(array[0], CultureInfo.InvariantCulture);
			float m2 = Convert.ToSingle(array[1], CultureInfo.InvariantCulture);
			float m3 = Convert.ToSingle(array[2], CultureInfo.InvariantCulture);
			float m4 = Convert.ToSingle(array[3], CultureInfo.InvariantCulture);
			float dx = Convert.ToSingle(array[4], CultureInfo.InvariantCulture);
			float dy = Convert.ToSingle(array[5], CultureInfo.InvariantCulture);
			using (Matrix matrix2 = new Matrix(m, m2, m3, m4, dx, dy))
			{
				matrix.Multiply(matrix2, MatrixOrder.Append);
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 6; i = checked(i + 1))
			{
				string value = matrix.Elements[i].ToString(CultureInfo.InvariantCulture);
				stringBuilder = stringBuilder.Append(value);
				stringBuilder = stringBuilder.Append(",");
			}
			matrixValue = stringBuilder.ToString();
			char[] trimChars = new char[1] { ',' };
			matrixValue = matrixValue.TrimEnd(trimChars);
		}
	}

	internal bool UpdateGeometry(XPathNavigator currentGeomPathNode, Geometry geometryElement, PointF newPoints)
	{
		XPathNavigator xPathNavigator = currentGeomPathNode.Clone();
		string name = geometryElement.Name;
		int sectionIndex = geometryElement.SectionIndex;
		string pointOffset = geometryElement.PointOffset;
		Geometry.GeomCoords geomCoord = geometryElement.GeomCoord;
		bool isXCoord = geometryElement.IsXCoord;
		bool isYCoord = geometryElement.IsYCoord;
		bool isEllipse = geometryElement.IsEllipse;
		bool usingModel = geometryElement.UsingModel;
		bool flag = false;
		if (isEllipse && !usingModel)
		{
			return false;
		}
		if (xPathNavigator != null)
		{
			int num = checked(Convert.ToInt32(pointOffset, CultureInfo.InvariantCulture) - 1);
			string newValue = "";
			double num2 = 0.0;
			if (isXCoord)
			{
				double num3 = AttributeValueOrZero(xPathNavigator, "Canvas.Left");
				double num4 = (double)newPoints.X - ((geomCoord == Geometry.GeomCoords.lineToX) ? num3 : 0.0);
				num2 = num4;
				newValue = num4.ToString(CultureInfo.InvariantCulture);
			}
			else if (isYCoord)
			{
				double num5 = AttributeValueOrZero(xPathNavigator, "Canvas.Top");
				double num6 = (double)newPoints.Y - ((geomCoord == Geometry.GeomCoords.lineToY) ? num5 : 0.0);
				num2 = num6;
				newValue = num6.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				num2 = newPoints.X;
			}
			if (!updatedPathData.TryGetValue(new ShapeReference(name, sectionIndex, usingModel, isEllipse), out var value))
			{
				if (isEllipse)
				{
					EllipseCoord item = new EllipseCoord(AttributeValueOrZero(xPathNavigator, "Canvas.Left"), AttributeValueOrZero(xPathNavigator, "Canvas.Top"), AttributeValueOrZero(xPathNavigator, "Width"), AttributeValueOrZero(xPathNavigator, "Height"));
					value = new List<GeometryCoord>();
					value.Add(item);
				}
				else if (xPathNavigator.MoveToAttribute("Data", ""))
				{
					value = UpdatePathData(xPathNavigator);
				}
				updatedPathData.Add(new ShapeReference(name, sectionIndex, usingModel, isEllipse), value);
			}
			if (!isEllipse && value != null && num < value.Count)
			{
				if (value[num] is LineToCoord lineToCoord)
				{
					lineToCoord.UpdateValue(newValue, geomCoord);
					flag = true;
				}
				else if (value[num] is EllipticalArcToCoord ellipticalArcToCoord)
				{
					ellipticalArcToCoord.UpdateValue(num2, geomCoord);
					flag = true;
				}
			}
			else if (isEllipse && value != null && value.Count == 1)
			{
				EllipseCoord ellipseCoord = value[0] as EllipseCoord;
				ellipseCoord.UpdateValue(num2, geomCoord);
				flag = true;
			}
		}
		if (flag)
		{
			updated = true;
		}
		return flag;
	}

	private static List<GeometryCoord> UpdatePathData(XPathNavigator geometryPathNode)
	{
		string text = geometryPathNode.ToString();
		char[] separator = new char[1] { ' ' };
		string[] array = text.Split(separator);
		List<GeometryCoord> list = new List<GeometryCoord>();
		int num = 0;
		bool flag = false;
		checked
		{
			while (num < array.Length && !flag)
			{
				flag = true;
				string text2 = array[num];
				if (text2.Length <= 0)
				{
					continue;
				}
				char c = char.ToUpper(text2[0], CultureInfo.InvariantCulture);
				if (!char.IsLetter(c))
				{
					continue;
				}
				switch (c)
				{
				case 'L':
				case 'M':
					if (num + 1 < array.Length)
					{
						LineToCoord item3 = new LineToCoord(array[num++], array[num++], c);
						list.Add(item3);
						flag = false;
					}
					break;
				case 'A':
					if (num + 6 < array.Length)
					{
						double radX = Convert.ToDouble(char.IsLetter(array[num][0]) ? array[num].Substring(1) : array[num], CultureInfo.InvariantCulture);
						num++;
						double radY = Convert.ToDouble(array[num++], CultureInfo.InvariantCulture);
						double angle = Convert.ToDouble(array[num++], CultureInfo.InvariantCulture);
						EllipticalArcToCoord.ArcType type = ((array[num++] == "0") ? EllipticalArcToCoord.ArcType.SmallArc : EllipticalArcToCoord.ArcType.LargeArc);
						EllipticalArcToCoord.SweepDirection sweepDir = ((array[num++] == "0") ? EllipticalArcToCoord.SweepDirection.Counterclockwise : EllipticalArcToCoord.SweepDirection.Clockwise);
						double endX = Convert.ToDouble(array[num++], CultureInfo.InvariantCulture);
						double endY = Convert.ToDouble(array[num++], CultureInfo.InvariantCulture);
						EllipticalArcToCoord item2 = new EllipticalArcToCoord((list.Count > 0) ? list[list.Count - 1] : null, radX, radY, angle, type, sweepDir, endX, endY, c);
						list.Add(item2);
						flag = false;
					}
					break;
				case 'Z':
				{
					LineToCoord item = new LineToCoord('Z');
					list.Add(item);
					flag = false;
					num++;
					break;
				}
				}
			}
			return list;
		}
	}

	internal bool UpdateImageAttribute(XPathNavigator shapeGraphic, string xpath)
	{
		if (shapeGraphic == null)
		{
			return false;
		}
		bool flag = false;
		XPathNodeIterator xPathNodeIterator = SelectXPathNodes(xpath, shapeGraphic, NamespaceManager);
		int num = 0;
		bool flag2 = xPathNodeIterator.MoveNext();
		while (flag2)
		{
			XPathNavigator current = xPathNodeIterator.Current;
			num = checked(num + 1);
			if (num > 1)
			{
				current.MoveToParent();
				XPathNavigator xPathNavigator = current.Clone();
				flag2 = xPathNodeIterator.MoveNext();
				xPathNavigator?.DeleteSelf();
				continue;
			}
			double num2 = 0.0;
			if (current.MoveToAttribute("Canvas.Left", ""))
			{
				num2 = Convert.ToDouble(current.ToString(), CultureInfo.InvariantCulture);
				current.MoveToParent();
			}
			double num3 = 0.0;
			double num4 = 0.0;
			if (current.MoveToChild("Image.Clip", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
			{
				if (current.MoveToChild("RectangleGeometry", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
				{
					if (current.MoveToAttribute("Rect", ""))
					{
						string text = current.ToString();
						char[] separator = new char[2] { ' ', ',' };
						string[] array = text.Split(separator);
						if (array.Length >= 7)
						{
							num3 = Convert.ToDouble(array[0], CultureInfo.InvariantCulture);
							num4 = Convert.ToDouble(array[4], CultureInfo.InvariantCulture);
							current.MoveToParent();
							flag = true;
						}
					}
					current.MoveToParent();
				}
				current.MoveToParent();
			}
			string newValue = (num2 + num3).ToString(CultureInfo.InvariantCulture);
			string newValue2 = num4.ToString(CultureInfo.InvariantCulture);
			if (flag)
			{
				flag = AssignAttributeValue(current, "Canvas.Left", newValue, addAttribute: true);
			}
			if (flag)
			{
				flag = AssignAttributeValue(current, "Width", newValue2, addAttribute: true);
			}
			if (flag)
			{
				flag = DeleteNode(".//x:Image.Clip");
			}
			flag2 = xPathNodeIterator.MoveNext();
		}
		if (flag)
		{
			updated = true;
		}
		return flag;
	}

	internal bool UpdateAttribute(string publishedAttributeName, int sectionIndex, FormulaToken newValueAsToken)
	{
		bool flag = false;
		XPathNavigator xPathNavigator = GetCurrentShapeNavigator(getClone: true);
		if (xPathNavigator == null)
		{
			return false;
		}
		if (UpdateColorAttribute(publishedAttributeName, newValueAsToken))
		{
			flag = true;
		}
		else if (UpdateTransformAttribute(publishedAttributeName, newValueAsToken))
		{
			flag = true;
		}
		else if (UpdateTextTransformAttribute(publishedAttributeName, newValueAsToken))
		{
			flag = true;
		}
		else if (string.Compare(publishedAttributeName, "TextWidth", StringComparison.Ordinal) == 0)
		{
			string xpath = ".//x:TextBlock";
			string xamlAttributeName = "Width";
			flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken, XAMLType.String, addAttribute: false);
		}
		else if (string.Compare(publishedAttributeName, "HideText", StringComparison.Ordinal) == 0)
		{
			string xpath = ".//x:Glyphs";
			string xamlAttributeName = "Visibility";
			flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken, XAMLType.Visibility, addAttribute: true);
		}
		else if (string.Compare(publishedAttributeName, "LineWeight", StringComparison.Ordinal) == 0)
		{
			newValueAsToken.ConvertToTypoPt();
			if (DataGraphicRecalcColor.GetGraphicType(xPathNavigator, this, out var graphicTypeString) != DataGraphicRecalcColor.GraphicElementType.None)
			{
				string xpath = string.Format(CultureInfo.InvariantCulture, "(./x:{0} | ./x:Canvas[@Tag = 'Shdw']/x:{0})[contains(@Name,'_line')]", new object[1] { graphicTypeString });
				string xamlAttributeName = "StrokeThickness";
				flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken, XAMLType.String, addAttribute: true);
			}
		}
		else if (string.Compare(publishedAttributeName, "NoFillGeom", StringComparison.Ordinal) == 0)
		{
			flag = !newValueAsToken.ToBool() || colorRecalc.ApplyNoFill(xPathNavigator, sectionIndex);
		}
		else if (string.Compare(publishedAttributeName, "NoLineGeom", StringComparison.Ordinal) == 0)
		{
			flag = !newValueAsToken.ToBool() || colorRecalc.ApplyNoLine(xPathNavigator, sectionIndex);
		}
		else if (string.Compare(publishedAttributeName, "NoShowGeom", StringComparison.Ordinal) == 0)
		{
			if (DataGraphicRecalcColor.GetGraphicType(xPathNavigator, this, out var graphicTypeString2) != DataGraphicRecalcColor.GraphicElementType.None)
			{
				string xpath = XPathExpressionForGeometrySection(graphicTypeString2, sectionIndex);
				string xamlAttributeName = "Visibility";
				flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken, XAMLType.Visibility, addAttribute: true);
			}
		}
		else if (string.Compare(publishedAttributeName, "Image", StringComparison.Ordinal) == 0)
		{
			string xpath = ".//x:Image";
			flag = UpdateImageAttribute(xPathNavigator, xpath);
			string xamlAttributeName = "Opacity";
			FormulaToken newValueAsToken2 = new FormulaToken("0");
			if (sectionIndex == -1)
			{
				flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken2, XAMLType.String, addAttribute: true);
			}
			else
			{
				newValueAsToken2 = new FormulaToken("1");
				flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken2, XAMLType.String, addAttribute: true);
				xamlAttributeName = "Source";
				flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken, XAMLType.String, addAttribute: true);
			}
		}
		else if (string.Compare(publishedAttributeName, "Rounding", StringComparison.Ordinal) == 0)
		{
			if (DataGraphicRecalcColor.GetGraphicType(xPathNavigator, this, out var graphicTypeString3) != DataGraphicRecalcColor.GraphicElementType.None)
			{
				string xpath = string.Format(CultureInfo.InvariantCulture, "(./x:{0} | ./x:Canvas[@Tag = 'Shdw']/x:{0})[contains(@Name,'_model')]", new object[1] { graphicTypeString3 });
				string xamlAttributeName = "Tag";
				flag = UpdateAttributeHelper(xPathNavigator, xpath, xamlAttributeName, newValueAsToken, XAMLType.String, addAttribute: true);
			}
		}
		else
		{
			flag = false;
		}
		if (flag)
		{
			updated = true;
		}
		return flag;
	}

	internal bool UpdateColorAttribute(string publishedAttributeName, FormulaToken resultToken)
	{
		bool result = true;
		if (string.Compare(publishedAttributeName, "FillPattern", StringComparison.Ordinal) == 0)
		{
			colorRecalc.FillPattern(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "FillForeground", StringComparison.Ordinal) == 0)
		{
			colorRecalc.Foreground(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "FillForegroundTrans", StringComparison.Ordinal) == 0)
		{
			colorRecalc.ForegroundTrans(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "FillBackground", StringComparison.Ordinal) == 0)
		{
			colorRecalc.Background(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "FillBackgroundTrans", StringComparison.Ordinal) == 0)
		{
			colorRecalc.BackgroundTrans(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "LineColor", StringComparison.Ordinal) == 0)
		{
			colorRecalc.LineColor(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "LineColorTrans", StringComparison.Ordinal) == 0)
		{
			colorRecalc.LineColorTrans(resultToken);
		}
		else if (string.Compare(publishedAttributeName, "TextColor", StringComparison.Ordinal) == 0)
		{
			colorRecalc.TextColor(resultToken);
		}
		else
		{
			result = false;
		}
		return result;
	}

	internal bool UpdateTransformAttribute(string publishedAttributeName, FormulaToken resultToken)
	{
		bool result = true;
		if (string.Compare(publishedAttributeName, "Angle", StringComparison.Ordinal) == 0)
		{
			transformRecalc.Angle(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "FlipX", StringComparison.Ordinal) == 0)
		{
			transformRecalc.FlipX(resultToken.ToBool());
		}
		else if (string.Compare(publishedAttributeName, "FlipY", StringComparison.Ordinal) == 0)
		{
			transformRecalc.FlipY(resultToken.ToBool());
		}
		else if (string.Compare(publishedAttributeName, "LocPinX", StringComparison.Ordinal) == 0)
		{
			transformRecalc.LocPinX(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "LocPinY", StringComparison.Ordinal) == 0)
		{
			transformRecalc.LocPinY(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "PinX", StringComparison.Ordinal) == 0)
		{
			transformRecalc.PinX(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "PinY", StringComparison.Ordinal) == 0)
		{
			transformRecalc.PinY(resultToken.ToSingle());
		}
		else
		{
			result = false;
		}
		return result;
	}

	internal bool UpdateTextTransformAttribute(string publishedAttributeName, FormulaToken resultToken)
	{
		bool result = true;
		if (string.Compare(publishedAttributeName, "TextAngle", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.Angle(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "TextLocPinX", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.LocPinX(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "TextLocPinY", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.LocPinY(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "TextPinX", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.PinX(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "TextPinY", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.PinY(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "TextHeight", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.Height(resultToken.ToSingle());
		}
		else if (string.Compare(publishedAttributeName, "TextWidth", StringComparison.Ordinal) == 0)
		{
			textTransformRecalc.Width(resultToken.ToSingle());
			UpdateTextValue(vgsPage.PublishedDiagram.VGSApp.DocCulture.LCID, sheetName, resultToken.ToSingle());
		}
		else
		{
			result = false;
		}
		return result;
	}

	internal bool UpdateAttributeHelper(XPathNavigator shapeGraphic, string xpath, string xamlAttributeName, FormulaToken newValueAsToken, XAMLType xamlType, bool addAttribute)
	{
		bool result = false;
		if (newValueAsToken.GetTokenAsXAMLValue(xamlType, publishedDiagram, out var newValue))
		{
			XPathExpression xPathExpression = shapeGraphic.Compile(xpath);
			xPathExpression.SetContext(namespaceManager);
			XPathNodeIterator xPathNodeIterator = shapeGraphic.Select(xPathExpression);
			while (xPathNodeIterator.MoveNext())
			{
				XPathNavigator current = xPathNodeIterator.Current;
				result = AssignAttributeValue(current, xamlAttributeName, newValue, addAttribute);
			}
		}
		return result;
	}

	internal bool UpdateAttributeHelper(XPathNavigator attributeNav, string xamlAttributeName, FormulaToken newValueAsToken, XAMLType xamlType, bool addAttribute)
	{
		bool result = false;
		if (attributeNav == null)
		{
			return false;
		}
		if (newValueAsToken.GetTokenAsXAMLValue(xamlType, publishedDiagram, out var newValue))
		{
			result = AssignAttributeValue(attributeNav, xamlAttributeName, newValue, addAttribute);
		}
		return result;
	}

	internal bool AssignAttributeValue(XPathNavigator attributeNav, string xamlAttributeName, string newValue, bool addAttribute)
	{
		bool flag = false;
		if (attributeNav == null)
		{
			return false;
		}
		if (attributeNav.MoveToAttribute(xamlAttributeName, ""))
		{
			attributeNav.SetTypedValue(newValue);
			attributeNav.MoveToParent();
			flag = true;
		}
		else if (addAttribute)
		{
			XmlWriter xmlWriter = attributeNav.CreateAttributes();
			xmlWriter.WriteAttributeString(xamlAttributeName, newValue);
			xmlWriter.Close();
			flag = true;
		}
		if (flag)
		{
			updated = true;
		}
		return flag;
	}

	internal bool DeleteNode(string xpath)
	{
		bool result = true;
		XPathNavigator xPathNavigator = GetCurrentShapeNavigator(getClone: true);
		if (xPathNavigator == null)
		{
			return false;
		}
		XPathExpression xPathExpression = xPathNavigator.Compile(xpath);
		xPathExpression.SetContext(namespaceManager);
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(xPathExpression);
		if (xPathNodeIterator.MoveNext())
		{
			XPathNavigator xPathNavigator2 = xPathNodeIterator.Current.Clone();
			if (xPathNavigator2 != null)
			{
				xPathNavigator2.DeleteSelf();
				updated = true;
			}
		}
		return result;
	}
}
