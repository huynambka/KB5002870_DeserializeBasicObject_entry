using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Xml.XPath;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DataGraphicRecalcTransform
{
	private const string DefaultNamespaceUri = "";

	private const string XamlNamespaceUri = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

	private double angleDeg;

	private float locPinX;

	private float locPinY;

	private float pinX;

	private float pinY;

	private double height;

	private double width;

	private bool flipX;

	private bool flipY;

	private bool defined;

	internal DataGraphicRecalcTransform()
	{
		Reset();
	}

	internal void Reset()
	{
		angleDeg = 0.0;
		locPinX = 0f;
		locPinY = 0f;
		pinX = 0f;
		pinY = 0f;
		height = 0.0;
		width = 0.0;
		flipX = false;
		flipY = false;
		defined = false;
	}

	internal void Angle(double value)
	{
		angleDeg = value * 180.0 / Math.PI;
		defined = true;
	}

	internal void LocPinX(float value)
	{
		locPinX = value;
		defined = true;
	}

	internal void LocPinY(float value)
	{
		locPinY = value;
		defined = true;
	}

	internal void PinX(float value)
	{
		pinX = value;
		defined = true;
	}

	internal void PinY(float value)
	{
		pinY = value;
		defined = true;
	}

	internal void FlipX(bool value)
	{
		flipX = value;
		defined = true;
	}

	internal void FlipY(bool value)
	{
		flipY = value;
		defined = true;
	}

	internal void Height(double value)
	{
		height = value;
		defined = true;
	}

	internal void Width(double value)
	{
		width = value;
		defined = true;
	}

	internal bool ApplyShapeTransform(XAMLUpdater xamlUpdater, XPathNavigator currentShapeNav, Page page)
	{
		if (currentShapeNav == null)
		{
			return false;
		}
		if (!defined)
		{
			return true;
		}
		bool result = false;
		string xpathString = "./x:Canvas.RenderTransform/x:MatrixTransform";
		if (XAMLUpdater.SelectXPathNode(xpathString, currentShapeNav, xamlUpdater.NamespaceManager, out var newNode))
		{
			string localName = "Matrix";
			if (newNode.MoveToAttribute(localName, ""))
			{
				float m = ((!flipX) ? 1 : (-1));
				float m2 = ((!flipY) ? 1 : (-1));
				using Matrix matrix = new Matrix(m, 0f, 0f, m2, 0f, 0f);
				matrix.Rotate((float)angleDeg, MatrixOrder.Append);
				PointF[] array = new PointF[1]
				{
					new PointF(locPinX, locPinY)
				};
				matrix.TransformPoints(array);
				PointF[] array2 = new PointF[1]
				{
					new PointF(pinX, pinY)
				};
				PointF pointF = new PointF(array2[0].X - array[0].X, array2[0].Y - array[0].Y);
				matrix.Translate(pointF.X, pointF.Y, MatrixOrder.Append);
				using Matrix matrix2 = page.ViewTransform.Clone();
				using Matrix matrix3 = page.ViewTransformInverse.Clone();
				matrix3.Multiply(matrix, MatrixOrder.Append);
				matrix3.Multiply(matrix2, MatrixOrder.Append);
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < 6; i = checked(i + 1))
				{
					string value = matrix3.Elements[i].ToString(CultureInfo.InvariantCulture);
					stringBuilder = stringBuilder.Append(value);
					stringBuilder = stringBuilder.Append(",");
				}
				string text = stringBuilder.ToString();
				char[] trimChars = new char[1] { ',' };
				text = text.TrimEnd(trimChars);
				newNode.SetTypedValue(text);
				newNode.MoveToParent();
			}
		}
		return result;
	}

	internal bool ApplyTextTransform(XAMLUpdater xamlUpdater, XPathNavigator currentShapeNav, VGSPage vgsPage, Page page, string sheetName)
	{
		if (currentShapeNav == null)
		{
			return false;
		}
		if (!defined)
		{
			return true;
		}
		xamlUpdater.UpdateTextValue(vgsPage.PublishedDiagram.VGSApp.DocCulture.LCID, sheetName, null);
		bool result = false;
		TextTransformInfo.Alignment? vertAlignment = null;
		TextTransformInfo.Alignment? horizAlignment = null;
		double? originalBlockHeight = null;
		double? originalBlockWidth = null;
		bool flag;
		if (vgsPage.TxtTransformCache.TryGetValue(sheetName, out var value))
		{
			flag = true;
			vertAlignment = value.VerticalAlignment;
			horizAlignment = value.HorizontalAlignment;
			originalBlockHeight = value.OriginalBlockHeight;
			originalBlockWidth = value.OriginalBlockWidth;
		}
		else
		{
			flag = false;
			GetTextAttributesFromTextBlock(currentShapeNav, ref vertAlignment, ref horizAlignment, ref originalBlockHeight, ref originalBlockWidth);
		}
		using Matrix matrix = new Matrix();
		using (Matrix matrix2 = page.ViewTransform.Clone())
		{
			using Matrix matrix3 = new Matrix();
			using Matrix matrix4 = new Matrix();
			using Matrix matrix5 = new Matrix();
			using Matrix matrix6 = new Matrix();
			using Matrix matrix7 = new Matrix();
			if (vertAlignment.HasValue && horizAlignment.HasValue && originalBlockHeight.HasValue && originalBlockWidth.HasValue)
			{
				double value2 = ((vertAlignment.Value == TextTransformInfo.Alignment.Top) ? 0.0 : ((vertAlignment.Value == TextTransformInfo.Alignment.Center) ? ((height - originalBlockHeight.Value) / 2.0) : ((vertAlignment.Value == TextTransformInfo.Alignment.Bottom) ? (height - originalBlockHeight.Value) : 0.0)));
				double value3 = ((horizAlignment.Value == TextTransformInfo.Alignment.Left) ? 0.0 : ((width != 0.0 && horizAlignment.Value == TextTransformInfo.Alignment.Center) ? ((width - originalBlockWidth.Value) / 2.0) : ((width != 0.0 && horizAlignment.Value == TextTransformInfo.Alignment.Right) ? (width - originalBlockWidth.Value) : 0.0)));
				matrix3.Translate(Convert.ToSingle(value3), Convert.ToSingle(value2));
			}
			matrix4.Scale(1f, -1f);
			matrix4.Translate(0f, Convert.ToSingle(height), MatrixOrder.Append);
			matrix5.Translate(0f - locPinX, 0f - locPinY);
			matrix6.Rotate(Convert.ToSingle(angleDeg));
			matrix6.Translate(pinX, pinY, MatrixOrder.Append);
			if (!flag)
			{
				matrix7.Scale(xamlUpdater.DrawingUnitsPerPageUnit, xamlUpdater.DrawingUnitsPerPageUnit);
				matrix.Multiply(matrix7, MatrixOrder.Append);
			}
			matrix.Multiply(matrix3, MatrixOrder.Append);
			matrix.Multiply(matrix4, MatrixOrder.Append);
			matrix.Multiply(matrix5, MatrixOrder.Append);
			matrix.Multiply(matrix6, MatrixOrder.Append);
			matrix.Multiply(matrix2, MatrixOrder.Append);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 6; i = checked(i + 1))
		{
			string value4 = matrix.Elements[i].ToString(CultureInfo.InvariantCulture);
			stringBuilder = stringBuilder.Append(value4);
			stringBuilder = stringBuilder.Append(",");
		}
		string text = stringBuilder.ToString();
		char[] trimChars = new char[1] { ',' };
		text = text.TrimEnd(trimChars);
		string xpathString = "./x:Canvas/x:Glyphs/@RenderTransform | ./x:Canvas[x:Glyphs]//@Matrix";
		foreach (XPathNavigator item in XAMLUpdater.SelectXPathNodes(xpathString, currentShapeNav, xamlUpdater.NamespaceManager))
		{
			item.SetValue(text);
		}
		return result;
	}

	private static void GetTextAttributesFromTextBlock(XPathNavigator currentShapeNav, ref TextTransformInfo.Alignment? vertAlignment, ref TextTransformInfo.Alignment? horizAlignment, ref double? originalBlockHeight, ref double? originalBlockWidth)
	{
		string text = "";
		if (currentShapeNav.MoveToChild("TextBlock", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"))
		{
			if (currentShapeNav.MoveToAttribute("Tag", ""))
			{
				text = currentShapeNav.Value;
				currentShapeNav.MoveToParent();
			}
			if (currentShapeNav.MoveToAttribute("Width", ""))
			{
				originalBlockWidth = currentShapeNav.ValueAsDouble;
				currentShapeNav.MoveToParent();
			}
			if (currentShapeNav.MoveToAttribute("Height", ""))
			{
				originalBlockHeight = currentShapeNav.ValueAsDouble;
				currentShapeNav.MoveToParent();
			}
			currentShapeNav.MoveToParent();
		}
		string[] array = text.Split(';');
		if (array.Length == 8)
		{
			horizAlignment = ((array[0] == "Center") ? TextTransformInfo.Alignment.Center : ((array[0] == "Right") ? TextTransformInfo.Alignment.Right : TextTransformInfo.Alignment.Left));
			vertAlignment = ((array[1] == "Center") ? TextTransformInfo.Alignment.Center : ((array[1] == "Bottom") ? TextTransformInfo.Alignment.Bottom : TextTransformInfo.Alignment.Top));
		}
	}
}
