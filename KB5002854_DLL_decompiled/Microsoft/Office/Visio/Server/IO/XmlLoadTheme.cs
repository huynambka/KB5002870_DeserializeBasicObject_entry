using System;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.IO;

internal static class XmlLoadTheme
{
	private const string XmlAttributeName = "name";

	private const string XmlAttributeVal = "val";

	private const string XmlAttributeSchemeEnum = "schemeEnum";

	private const string XmlAttributeSchemeGUID = "schemeGUID";

	private const string XmlAttributeTypeFace = "typeface";

	private const string XmlAttributeScript = "script";

	private const string XmlAttributeRotWithShape = "rotWithShape";

	private const string XmlAttributePos = "pos";

	private const string XmlAttributeAng = "ang";

	private const string XmlAttributeW = "w";

	private const string XmlAttributeH = "h";

	private const string XmlAttributeCap = "cap";

	private const string XmlAttributeCmpd = "cmpd";

	private const string XmlAttributeBlurRad = "blurRad";

	private const string XmlAttributeDist = "dist";

	private const string XmlAttributeDir = "dir";

	private const string XmlAttributeAlgn = "algn";

	private const string XmlAttributeSx = "sx";

	private const string XmlAttributeSy = "sy";

	private const string XmlAttributeKx = "kx";

	private const string XmlAttributeRad = "rad";

	private const string XmlAttributeEndPos = "endPos";

	private const string XmlAttributeStA = "stA";

	private const string XmlAttributeRig = "rig";

	private const string XmlAttributeRev = "rev";

	private const string XmlAttributeContour = "contourW";

	private const string XmlAttributePrstMaterial = "prstMaterial";

	private const string XmlAttributePrst = "prst";

	private const string XmlAttributeRndg = "rndg";

	private const string XmlAttributeStart = "start";

	private const string XmlAttributeEnd = "end";

	private const string XmlAttributeStartSize = "startSize";

	private const string XmlAttributeEndSize = "endSize";

	private const string XmlAttributePattern = "pattern";

	private const string XmlAttributeLnAmp = "lnAmp";

	private const string XmlAttributeFillAmp = "fillAmp";

	private const string XmlAttributeLnWeight = "lnWeight";

	private const string XmlAttributeNumPts = "numPts";

	private const string XmlAttributePath = "path";

	private const string XmlAttributeL = "l";

	private const string XmlAttributeR = "r";

	private const string XmlAttributeT = "t";

	private const string XmlAttributeB = "b";

	private const string XmlAttributeG = "g";

	private const string XmlAttributeEmbellishment = "embellishment";

	private const string XmlAttributeFillInx = "fillIdx";

	private const string XmlAttributeLineInx = "lineIdx";

	private const string XmlAttributeEffectInx = "effectIdx";

	private const string XmlAttributeFontInx = "fontIdx";

	private const string XmlAttributeStyle = "style";

	private const string XmlAttributeMonotone = "monotone";

	internal static ThemeInfo LoadThemeElements()
	{
		return new ThemeInfo();
	}

	internal static EffectSchemeInfo LoadFmtConnectorScheme(object theObject, XmlReaderController readerController)
	{
		string attribute = readerController.GetAttribute("name");
		if (attribute == null)
		{
			XmlLoadUtility.OnAttributeLoadError("fmtConnectorScheme", "name");
		}
		ThemeInfo themeInfo = (ThemeInfo)theObject;
		EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
		effectSchemeInfo.EffectScheme = new EffectScheme(attribute);
		themeInfo.FmtConnectorScheme = effectSchemeInfo.EffectScheme;
		return effectSchemeInfo;
	}

	internal static EffectSchemeInfo LoadFmtScheme(object theObject, XmlReaderController readerController)
	{
		string attribute = readerController.GetAttribute("name");
		if (attribute == null)
		{
			XmlLoadUtility.OnAttributeLoadError("fmtScheme", "name");
		}
		ThemeInfo themeInfo = (ThemeInfo)theObject;
		EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
		effectSchemeInfo.EffectScheme = new EffectScheme(attribute);
		themeInfo.FmtScheme = effectSchemeInfo.EffectScheme;
		return effectSchemeInfo;
	}

	internal static void LoadFillStyleLst(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		effectSchemeInfo.StyleIndex = 0;
	}

	internal static LineEffectSchemeInfo LoadLnStyleLst(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		effectSchemeInfo.StyleIndex = 0;
		LineEffectSchemeInfo lineEffectSchemeInfo = new LineEffectSchemeInfo();
		lineEffectSchemeInfo.EffectSchemeInfo = effectSchemeInfo;
		return lineEffectSchemeInfo;
	}

	internal static void LoadEffectStyleLst(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		effectSchemeInfo.StyleIndex = 0;
	}

	internal static void LoadEffectStyle(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		checked
		{
			effectSchemeInfo.StyleIndex++;
			ValueNode node = effectSchemeInfo.EffectScheme.EnsureRoot();
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + effectSchemeInfo.StyleIndex);
			node2.SetValue(FillFormat.ShadowTypeProperty, 1);
		}
	}

	internal static ValueNodeInfo LoadShadow(object theObject, XmlReaderController readerController, bool isOuterShdw)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(checked(EffectScheme.FillEffectProperty.Index + effectSchemeInfo.StyleIndex));
		valueNodeInfo.ColorMetaProperty = FillFormat.ShadowColorProperty;
		valueNodeInfo.AlphaMetaProperty = FillFormat.ShadowColorTransparencyProperty;
		valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
		double outValue = 0.0;
		double outValue2 = 0.0;
		if (readerController.GetAttributeAsDouble("dist", ref outValue) && readerController.GetAttributeAsDouble("dir", ref outValue2))
		{
			double value = UnitConvert.ArtToDefaultLength(outValue) * Math.Cos(UnitConvert.ArtToDefaultAngle(outValue2));
			double value2 = (0.0 - UnitConvert.ArtToDefaultLength(outValue)) * Math.Sin(UnitConvert.ArtToDefaultAngle(outValue2));
			valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowOffsetXProperty, new Numeric(value, UnitCode.TypPT));
			valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowOffsetYProperty, new Numeric(value2, UnitCode.TypPT));
		}
		double outValue3 = 0.0;
		if (readerController.GetAttributeAsDouble("blurRad", ref outValue3))
		{
			valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowBlurProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue3), UnitCode.TypPT));
		}
		double outValue4 = 100000.0;
		double outValue5 = 100000.0;
		readerController.GetAttributeAsDouble("sx", ref outValue4);
		readerController.GetAttributeAsDouble("sy", ref outValue5);
		double outValue6 = 0.0;
		double num = 0.0;
		bool flag = false;
		if (readerController.GetAttributeAsDouble("kx", ref outValue6))
		{
			flag = true;
			double num2 = Math.Atan2(0.0 - UnitConvert.ArtToDefaultAngle(outValue6), UnitConvert.ArtToFraction(outValue5));
			num = UnitConvert.ArtToPercent(outValue5) / Math.Cos(num2);
			valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowObliqueAngleProperty, new Numeric(num2, UnitCode.AngDD));
		}
		else
		{
			num = UnitConvert.ArtToPercent((outValue4 + outValue5) / 2.0);
		}
		valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowScaleProperty, new Numeric(num, UnitCode.Percent));
		if (isOuterShdw)
		{
			if (flag)
			{
				valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowTypeProperty, 2);
			}
			else
			{
				valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			}
		}
		else
		{
			valueNodeInfo.ValueNode.SetValue(FillFormat.ShadowTypeProperty, 3);
		}
		return valueNodeInfo;
	}

	internal static ValueNodeInfo LoadGlow(object theObject, XmlReaderController readerController)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(checked(EffectScheme.OtherEffectProperty.Index + effectSchemeInfo.StyleIndex));
		valueNodeInfo.ColorMetaProperty = Effects.GlowColorProperty;
		valueNodeInfo.AlphaMetaProperty = Effects.GlowColorTransparencyProperty;
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("rad", ref outValue))
		{
			valueNodeInfo.ValueNode.SetValue(Effects.GlowSizeProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		}
		return valueNodeInfo;
	}

	internal static void LoadReflection(object theObject, XmlReaderController readerController)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode node2 = node.EnsureNodeAtIndex(checked(EffectScheme.OtherEffectProperty.Index + effectSchemeInfo.StyleIndex));
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("blurRad", ref outValue))
		{
			node2.SetValue(Effects.ReflectionBlurProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		}
		double outValue2 = 0.0;
		if (readerController.GetAttributeAsDouble("endPos", ref outValue2))
		{
			node2.SetValue(Effects.ReflectionSizeProperty, new Numeric(UnitConvert.ArtToPercent(outValue2), UnitCode.Percent));
		}
		double outValue3 = 0.0;
		if (readerController.GetAttributeAsDouble("dist", ref outValue3))
		{
			node2.SetValue(Effects.ReflectionDistanceProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue3), UnitCode.TypPT));
		}
		double outValue4 = 0.0;
		if (readerController.GetAttributeAsDouble("stA", ref outValue4))
		{
			node2.SetValue(Effects.ReflectionTransparencyProperty, new Numeric(1.0 - UnitConvert.ArtToPercent(outValue4), UnitCode.Percent));
		}
	}

	internal static void LoadSoftEdge(object theObject, XmlReaderController readerController)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode node2 = node.EnsureNodeAtIndex(checked(EffectScheme.OtherEffectProperty.Index + effectSchemeInfo.StyleIndex));
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("rad", ref outValue))
		{
			node2.SetValue(Effects.SoftEdgesSizeProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		}
	}

	internal static ValueNode LoadScene3d(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		return node.EnsureNodeAtIndex(checked(EffectScheme.BevelEffectProperty.Index + effectSchemeInfo.StyleIndex));
	}

	internal static void LoadLightRig(object theObject, XmlReaderController readerController)
	{
		ValueNode node = (ValueNode)theObject;
		string attribute = readerController.GetAttribute("rig");
		BevelLightingType bevelLightingType = ThemeLoadHelper.GetBevelLightingTypeFromRig(attribute);
		if (bevelLightingType == BevelLightingType.None)
		{
			bevelLightingType = BevelLightingType.ThreePt;
		}
		node.SetValue(Bevel.LightingTypeProperty, bevelLightingType);
	}

	internal static void LoadRot(object theObject, XmlReaderController readerController)
	{
		ValueNode node = (ValueNode)theObject;
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("rev", ref outValue))
		{
			node.SetValue(Bevel.LightingAngleProperty, new Numeric(UnitConvert.ArtToDefaultAngle(outValue), UnitCode.AngDD));
		}
	}

	internal static ValueNode LoadSp3d(object theObject, XmlReaderController readerController)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(checked(EffectScheme.BevelEffectProperty.Index + effectSchemeInfo.StyleIndex));
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("contourW", ref outValue))
		{
			valueNode.SetValue(Bevel.ContourSizeProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		}
		string attribute = readerController.GetAttribute("prstMaterial");
		ValueNodeExtensions.SetValue(value: (attribute != null) ? ThemeLoadHelper.GetBevelMaterialTypeFromPrstMaterial(attribute) : BevelMaterialType.WarmMatte, node: valueNode, property: Bevel.MaterialTypeProperty);
		return valueNode;
	}

	internal static void LoadBevelT(object theObject, XmlReaderController readerController)
	{
		ValueNode node = (ValueNode)theObject;
		double outValue = 76200.0;
		readerController.GetAttributeAsDouble("w", ref outValue);
		node.SetValue(Bevel.TopWidthProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		double outValue2 = 76200.0;
		readerController.GetAttributeAsDouble("h", ref outValue2);
		node.SetValue(Bevel.TopHeightProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue2), UnitCode.TypPT));
		string attribute = readerController.GetAttribute("prst");
		BevelTopType bevelTopType = ThemeLoadHelper.GetBevelTopTypeFromPrst(attribute);
		if (bevelTopType == BevelTopType.None)
		{
			bevelTopType = BevelTopType.Circle;
		}
		node.SetValue(Bevel.TopTypeProperty, bevelTopType);
	}

	internal static ValueNodeInfo LoadContourClr(object theObject)
	{
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		valueNodeInfo.ValueNode = (ValueNode)theObject;
		valueNodeInfo.ColorMetaProperty = Bevel.ContourColorProperty;
		return valueNodeInfo;
	}

	internal static void LoadLn(object theObject, XmlReaderController readerController)
	{
		LineEffectSchemeInfo lineEffectSchemeInfo = (LineEffectSchemeInfo)theObject;
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		EffectSchemeInfo effectSchemeInfo = lineEffectSchemeInfo.EffectSchemeInfo;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(checked(EffectScheme.LineEffectProperty.Index + ++effectSchemeInfo.StyleIndex));
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("w", ref outValue))
		{
			valueNodeInfo.ValueNode.SetValue(LineFormat.WeightProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		}
		string attribute = readerController.GetAttribute("cap");
		LineCap lineCapIndexFromLn = ThemeLoadHelper.GetLineCapIndexFromLn(attribute);
		if (lineCapIndexFromLn != LineCap.None)
		{
			valueNodeInfo.ValueNode.SetValue(LineFormat.LineCapProperty, lineCapIndexFromLn);
		}
		string attribute2 = readerController.GetAttribute("cmpd");
		CompoundType lineCompoundTypeFromLn = ThemeLoadHelper.GetLineCompoundTypeFromLn(attribute2);
		if (lineCompoundTypeFromLn != CompoundType.None)
		{
			valueNodeInfo.ValueNode.SetValue(LineFormat.CompoundTypeProperty, lineCompoundTypeFromLn);
		}
		lineEffectSchemeInfo.ValueNodeInfo = valueNodeInfo;
	}

	internal static void LoadPrstDash(object theObject, XmlReaderController readerController)
	{
		string attribute = readerController.GetAttribute("val");
		LinePattern linePatternIndexFromPrstDashVal = ThemeLoadHelper.GetLinePatternIndexFromPrstDashVal(attribute);
		if (linePatternIndexFromPrstDashVal != LinePattern.None)
		{
			LineEffectSchemeInfo lineEffectSchemeInfo = (LineEffectSchemeInfo)theObject;
			lineEffectSchemeInfo.ValueNodeInfo.ValueNode.SetValue(LineFormat.PatternProperty, linePatternIndexFromPrstDashVal);
		}
	}

	internal static EffectSchemeInfo LoadFillStyles(object theObject)
	{
		ThemeInfo themeInfo = (ThemeInfo)theObject;
		EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
		effectSchemeInfo.EffectScheme = themeInfo.FmtScheme;
		effectSchemeInfo.StyleIndex = 0;
		return effectSchemeInfo;
	}

	internal static void LoadFillProps(object theObject, XmlReaderController readerController)
	{
		int outValue = 0;
		if (readerController.GetAttributeAsInt("pattern", ref outValue))
		{
			EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
			EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
			ValueNode node = effectScheme.EnsureRoot();
			ValueNode node2 = node.EnsureNodeAtIndex(checked(EffectScheme.FillEffectProperty.Index + ++effectSchemeInfo.StyleIndex));
			node2.SetValue(FillFormat.FillPatternProperty, outValue);
		}
	}

	internal static EffectSchemeInfo LoadFmtSchemeLineStyles(object theObject)
	{
		ThemeInfo themeInfo = (ThemeInfo)theObject;
		EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
		effectSchemeInfo.EffectScheme = themeInfo.FmtScheme;
		effectSchemeInfo.StyleIndex = -1;
		return effectSchemeInfo;
	}

	internal static EffectSchemeInfo LoadFmtConnectorSchemeLineStyles(object theObject)
	{
		ThemeInfo themeInfo = (ThemeInfo)theObject;
		EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
		effectSchemeInfo.EffectScheme = themeInfo.FmtConnectorScheme;
		effectSchemeInfo.StyleIndex = -1;
		return effectSchemeInfo;
	}

	internal static void LoadLineStyle(object theObject)
	{
		checked
		{
			((EffectSchemeInfo)theObject).StyleIndex++;
		}
	}

	internal static void LoadLineEx(object theObject, XmlReaderController readerController)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode node2 = node.EnsureNodeAtIndex(checked(EffectScheme.LineEffectProperty.Index + effectSchemeInfo.StyleIndex));
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("rndg", ref outValue))
		{
			node2.SetValue(LineFormat.RoundingProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue), UnitCode.TypPT));
		}
		int outValue2 = 0;
		if (readerController.GetAttributeAsInt("start", ref outValue2))
		{
			node2.SetValue(LineFormat.BeginArrowProperty, outValue2);
		}
		int outValue3 = 0;
		if (readerController.GetAttributeAsInt("startSize", ref outValue3))
		{
			node2.SetValue(LineFormat.BeginArrowSizeProperty, outValue3);
		}
		int outValue4 = 0;
		if (readerController.GetAttributeAsInt("end", ref outValue4))
		{
			node2.SetValue(LineFormat.EndArrowProperty, outValue4);
		}
		int outValue5 = 0;
		if (readerController.GetAttributeAsInt("endSize", ref outValue5))
		{
			node2.SetValue(LineFormat.EndArrowSizeProperty, outValue5);
		}
		int outValue6 = 0;
		if (readerController.GetAttributeAsInt("pattern", ref outValue6))
		{
			node2.SetValue(LineFormat.PatternProperty, outValue6);
		}
	}

	internal static void LoadSketch(object theObject, XmlReaderController readerController)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode node2 = node.EnsureNodeAtIndex(checked(EffectScheme.OtherEffectProperty.Index + effectSchemeInfo.StyleIndex));
		node2.SetValue(Effects.SketchEnabledProperty, true);
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("lnAmp", ref outValue))
		{
			node2.SetValue(Effects.SketchLineChangeProperty, new Numeric(UnitConvert.ArtToPercent(outValue), UnitCode.Percent));
		}
		int outValue2 = 0;
		if (readerController.GetAttributeAsInt("fillAmp", ref outValue2))
		{
			node2.SetValue(Effects.SketchFillChangeProperty, new Numeric(UnitConvert.ArtToPercent(outValue2), UnitCode.Percent));
		}
		int outValue3 = 0;
		if (readerController.GetAttributeAsInt("lnWeight", ref outValue3))
		{
			node2.SetValue(Effects.SketchLineWeightProperty, new Numeric(UnitConvert.ArtToDefaultLength(outValue3), UnitCode.TypPT));
		}
		int outValue4 = 0;
		if (readerController.GetAttributeAsInt("numPts", ref outValue4))
		{
			node2.SetValue(Effects.SketchAmountProperty, outValue4);
		}
	}

	internal static ValueNodeInfo LoadSolidFill(object theObject, string parentXmlElementName)
	{
		ValueNodeInfo valueNodeInfo;
		if (XmlNameMap.GetXmlNameID(parentXmlElementName) == XmlNameID.FillStyleLst)
		{
			EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
			valueNodeInfo = new ValueNodeInfo();
			EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
			ValueNode node = effectScheme.EnsureRoot();
			valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(checked(EffectScheme.FillEffectProperty.Index + ++effectSchemeInfo.StyleIndex));
			valueNodeInfo.ValueNode.SetValue(FillFormat.FillPatternProperty, 1);
			valueNodeInfo.ColorMetaProperty = FillFormat.ForegroundColorProperty;
			valueNodeInfo.AlphaMetaProperty = FillFormat.ForegroundTransparencyProperty;
			valueNodeInfo.ValueNode.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
		}
		else
		{
			LineEffectSchemeInfo lineEffectSchemeInfo = (LineEffectSchemeInfo)theObject;
			valueNodeInfo = lineEffectSchemeInfo.ValueNodeInfo;
			valueNodeInfo.ColorMetaProperty = LineFormat.ColorProperty;
			valueNodeInfo.AlphaMetaProperty = LineFormat.ColorTransparencyProperty;
		}
		return valueNodeInfo;
	}

	internal static EffectSchemeInfo LoadPattFill(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		checked
		{
			effectSchemeInfo.StyleIndex++;
			return effectSchemeInfo;
		}
	}

	internal static ValueNodeInfo LoadFgClr(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(checked(EffectScheme.FillEffectProperty.Index + effectSchemeInfo.StyleIndex));
		valueNodeInfo.ColorMetaProperty = FillFormat.ForegroundColorProperty;
		valueNodeInfo.AlphaMetaProperty = FillFormat.ForegroundTransparencyProperty;
		return valueNodeInfo;
	}

	internal static ValueNodeInfo LoadBgClr(object theObject)
	{
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(checked(EffectScheme.FillEffectProperty.Index + effectSchemeInfo.StyleIndex));
		valueNodeInfo.ColorMetaProperty = FillFormat.BackgroundColorProperty;
		valueNodeInfo.AlphaMetaProperty = FillFormat.BackgroundTransparencyProperty;
		return valueNodeInfo;
	}

	internal static ValueNodeInfo LoadGradFill(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		checked
		{
			ValueNodeInfo valueNodeInfo;
			if (XmlNameMap.GetXmlNameID(parentXmlElementName) == XmlNameID.FillStyleLst)
			{
				EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
				ValueNode node = effectSchemeInfo.EffectScheme.EnsureRoot();
				valueNodeInfo = new ValueNodeInfo();
				valueNodeInfo.isLineGradient = false;
				valueNodeInfo.ValueNode = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + ++effectSchemeInfo.StyleIndex);
				ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + effectSchemeInfo.StyleIndex);
				node2.SetValue(FillFormat.ForegroundColorProperty, new TColor(255));
				node2.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
				ValueNode node3 = valueNodeInfo.ValueNode.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
				node3.SetValue(Gradient.FillGradientEnabledProperty, true);
				int outValue = 0;
				if (readerController.GetAttributeAsInt("rotWithShape", ref outValue))
				{
					if (outValue == 1)
					{
						node3.SetValue(Gradient.RotateGradientWithShapeProperty, true);
					}
					else
					{
						node3.SetValue(Gradient.RotateGradientWithShapeProperty, false);
					}
				}
			}
			else
			{
				LineEffectSchemeInfo lineEffectSchemeInfo = (LineEffectSchemeInfo)theObject;
				ValueNode node4 = lineEffectSchemeInfo.EffectSchemeInfo.EffectScheme.EnsureRoot();
				valueNodeInfo = new ValueNodeInfo();
				valueNodeInfo.isLineGradient = true;
				valueNodeInfo.ValueNode = node4.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + lineEffectSchemeInfo.EffectSchemeInfo.StyleIndex);
				ValueNode node5 = node4.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + lineEffectSchemeInfo.EffectSchemeInfo.StyleIndex);
				node5.SetValue(LineFormat.ColorProperty, new TColor(255));
				ValueNode node6 = valueNodeInfo.ValueNode.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
				node6.SetValue(Gradient.LineGradientEnabledProperty, true);
				int outValue2 = 0;
				if (readerController.GetAttributeAsInt("rotWithShape", ref outValue2) && outValue2 == 1)
				{
					node6.SetValue(Gradient.RotateGradientWithShapeProperty, true);
				}
			}
			return valueNodeInfo;
		}
	}

	internal static void LoadGsLst(object theObject)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		valueNodeInfo.Index = 0;
	}

	internal static ValueNodeInfo LoadGs(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		ValueNodeInfo valueNodeInfo2 = new ValueNodeInfo();
		checked
		{
			if (valueNodeInfo.isLineGradient)
			{
				valueNodeInfo2.ValueNode = valueNodeInfo.ValueNode.EnsureNodeAtIndex(GradientEffect.LineGradientStopProperty.Index + valueNodeInfo.Index++);
			}
			else
			{
				valueNodeInfo2.ValueNode = valueNodeInfo.ValueNode.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + valueNodeInfo.Index++);
			}
			double outValue = 0.0;
			if (readerController.GetAttributeAsDouble("pos", ref outValue))
			{
				valueNodeInfo2.ValueNode.SetValue(GradientStop.PositionProperty, new Numeric(UnitConvert.ArtToPercent(outValue), UnitCode.Percent));
			}
			valueNodeInfo2.ColorMetaProperty = GradientStop.ColorProperty;
			valueNodeInfo2.AlphaMetaProperty = GradientStop.ColorTransparencyProperty;
			return valueNodeInfo2;
		}
	}

	internal static void LoadPath(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		valueNodeInfo.GradientType = GradientType.Path;
		string attribute = readerController.GetAttribute("path");
		if (attribute != null)
		{
			switch (XmlNameMap.GetXmlNameID(attribute))
			{
			case XmlNameID.Circle:
				valueNodeInfo.GradientType = GradientType.Circle;
				break;
			case XmlNameID.Rect:
				valueNodeInfo.GradientType = GradientType.Rect;
				break;
			}
		}
	}

	internal static void LoadFillToRect(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		ValueNode node = valueNodeInfo.ValueNode.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
		double outValue = 0.0;
		double outValue2 = 0.0;
		double outValue3 = 0.0;
		double outValue4 = 0.0;
		readerController.GetAttributeAsDouble("l", ref outValue);
		readerController.GetAttributeAsDouble("t", ref outValue3);
		readerController.GetAttributeAsDouble("r", ref outValue2);
		readerController.GetAttributeAsDouble("b", ref outValue4);
		GradientDirection gradientDirectionFromFillToRect = ThemeLoadHelper.GetGradientDirectionFromFillToRect(valueNodeInfo.GradientType, UnitConvert.ArtToPercent(outValue), UnitConvert.ArtToPercent(outValue3), UnitConvert.ArtToPercent(outValue2), UnitConvert.ArtToPercent(outValue4));
		node.SetValue(Gradient.FillGradientDirectionProperty, gradientDirectionFromFillToRect);
	}

	internal static void LoadLin(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		ValueNode node = valueNodeInfo.ValueNode.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
		double outValue = 0.0;
		readerController.GetAttributeAsDouble("ang", ref outValue);
		if (valueNodeInfo.isLineGradient)
		{
			node.SetValue(Gradient.LineGradientDirectionProperty, 0);
			node.SetValue(Gradient.LineGradientAngleProperty, new Numeric(UnitConvert.ArtToDefaultAngle(outValue), UnitCode.AngDD));
		}
		else
		{
			node.SetValue(Gradient.FillGradientDirectionProperty, 0);
			node.SetValue(Gradient.FillGradientAngleProperty, new Numeric(UnitConvert.ArtToDefaultAngle(outValue), UnitCode.AngDD));
		}
	}

	internal static void LoadSchemeClr(object theObject, XmlReaderController readerController)
	{
		string attribute = readerController.GetAttribute("val");
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		TColor tColor = new TColor(Color.Empty);
		switch (attribute)
		{
		case "phClr":
			tColor = new TColor(255);
			break;
		case "dk1":
			tColor = new TColor(ColorItem.Dark);
			break;
		case "lt1":
			tColor = new TColor(ColorItem.Light);
			break;
		case "accent1":
			tColor = new TColor(ColorItem.Accent1);
			break;
		case "accent2":
			tColor = new TColor(ColorItem.Accent2);
			break;
		case "accent3":
			tColor = new TColor(ColorItem.Accent3);
			break;
		case "accent4":
			tColor = new TColor(ColorItem.Accent4);
			break;
		case "accent5":
			tColor = new TColor(ColorItem.Accent5);
			break;
		case "accent6":
			tColor = new TColor(ColorItem.Accent6);
			break;
		case "bkgnd":
			tColor = new TColor(ColorItem.Background);
			break;
		default:
		{
			if (Color.TryParseWithoutPrefix(attribute, out var color))
			{
				valueNodeInfo.ValueNode.SetValue(valueNodeInfo.ColorMetaProperty, color);
			}
			return;
		}
		}
		valueNodeInfo.ValueNode.SetValue(valueNodeInfo.ColorMetaProperty, tColor);
	}

	internal static void LoadTint(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue))
		{
			FormulaBase formulaBase = valueNodeInfo.ValueNode.PrimitiveGetFormula(valueNodeInfo.ColorMetaProperty.Position);
			if (formulaBase == null)
			{
				formulaBase = new ColorFormula();
			}
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.Tint, UnitConvert.ArtToPercent(outValue));
			valueNodeInfo.ValueNode.PrimitiveSetFormula(valueNodeInfo.ColorMetaProperty.Position, formulaBase);
		}
	}

	internal static void LoadShade(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue))
		{
			FormulaBase formulaBase = valueNodeInfo.ValueNode.PrimitiveGetFormula(valueNodeInfo.ColorMetaProperty.Position);
			if (formulaBase == null)
			{
				formulaBase = new ColorFormula();
			}
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.Shade, UnitConvert.ArtToPercent(outValue));
			valueNodeInfo.ValueNode.PrimitiveSetFormula(valueNodeInfo.ColorMetaProperty.Position, formulaBase);
		}
	}

	internal static void LoadSatMod(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue))
		{
			FormulaBase formulaBase = valueNodeInfo.ValueNode.PrimitiveGetFormula(valueNodeInfo.ColorMetaProperty.Position);
			if (formulaBase == null)
			{
				formulaBase = new ColorFormula();
			}
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.SatMod, UnitConvert.ArtToFraction(outValue));
			valueNodeInfo.ValueNode.PrimitiveSetFormula(valueNodeInfo.ColorMetaProperty.Position, formulaBase);
		}
	}

	internal static void LoadLumMod(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue))
		{
			FormulaBase formulaBase = valueNodeInfo.ValueNode.PrimitiveGetFormula(valueNodeInfo.ColorMetaProperty.Position);
			if (formulaBase == null)
			{
				formulaBase = new ColorFormula();
			}
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.LumMod, UnitConvert.ArtToFraction(outValue));
			valueNodeInfo.ValueNode.PrimitiveSetFormula(valueNodeInfo.ColorMetaProperty.Position, formulaBase);
		}
	}

	internal static void LoadSatOff(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue))
		{
			FormulaBase formulaBase = valueNodeInfo.ValueNode.PrimitiveGetFormula(valueNodeInfo.ColorMetaProperty.Position);
			if (formulaBase == null)
			{
				formulaBase = new ColorFormula();
			}
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.SatOff, UnitConvert.ArtToFraction(outValue));
			valueNodeInfo.ValueNode.PrimitiveSetFormula(valueNodeInfo.ColorMetaProperty.Position, formulaBase);
		}
	}

	internal static void LoadLumOff(object theObject, XmlReaderController readerController)
	{
		ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue))
		{
			FormulaBase formulaBase = valueNodeInfo.ValueNode.PrimitiveGetFormula(valueNodeInfo.ColorMetaProperty.Position);
			if (formulaBase == null)
			{
				formulaBase = new ColorFormula();
			}
			ColorFormula.AppendMod(formulaBase.Buffer, ColorMod.LumOff, UnitConvert.ArtToFraction(outValue));
			valueNodeInfo.ValueNode.PrimitiveSetFormula(valueNodeInfo.ColorMetaProperty.Position, formulaBase);
		}
	}

	internal static void LoadAlpha(object theObject, XmlReaderController readerController)
	{
		double outValue = 0.0;
		if (readerController.GetAttributeAsDouble("val", ref outValue))
		{
			ValueNodeInfo valueNodeInfo = (ValueNodeInfo)theObject;
			valueNodeInfo.ValueNode.SetValue(valueNodeInfo.AlphaMetaProperty, new Numeric(1.0 - UnitConvert.ArtToPercent(outValue), UnitCode.Percent));
		}
	}

	internal static FontScheme LoadFontScheme(XmlReaderController readerController)
	{
		string attribute = readerController.GetAttribute("name");
		if (attribute == null)
		{
			XmlLoadUtility.OnAttributeLoadError("fontScheme", "name");
		}
		return new FontScheme(attribute);
	}

	internal static void LoadLatinFont(object theObject, XmlReaderController readerController)
	{
		FontScheme fontScheme = (FontScheme)theObject;
		string attribute = readerController.GetAttribute("typeface");
		if (attribute == null)
		{
			XmlLoadUtility.OnAttributeLoadError("latin", "typeface");
		}
		fontScheme.LatinFontName = attribute;
	}

	internal static void LoadFont(object theObject, XmlReaderController readerController)
	{
		FontScheme fontScheme = (FontScheme)theObject;
		string attribute = readerController.GetAttribute("script");
		string attribute2 = readerController.GetAttribute("typeface");
		if (attribute == null)
		{
			XmlLoadUtility.OnAttributeLoadError("font", "script");
		}
		if (attribute2 == null)
		{
			XmlLoadUtility.OnAttributeLoadError("font", "typeface");
		}
		if (ThemeHelper.TryGetScriptTagFromString(attribute, out var tag))
		{
			fontScheme.AddSchemeNonLatinFont(tag, attribute2);
		}
	}

	internal static ColorScheme LoadClrScheme(XmlReaderController readerController)
	{
		ColorScheme colorScheme = new ColorScheme();
		string attribute = readerController.GetAttribute("name");
		if (attribute == null)
		{
			XmlLoadUtility.OnAttributeLoadError("clrScheme", "name");
		}
		colorScheme.Name = attribute;
		return colorScheme;
	}

	internal static void LoadSrgbClrAttributes(object theObject, XmlReaderController readerController)
	{
		Color color = Color.Empty;
		string attribute = readerController.GetAttribute("val");
		if (!Color.TryParseWithoutPrefix(attribute, out color))
		{
			XmlLoadUtility.OnAttributeLoadError("srgbClr", "val");
		}
		if (theObject is ColorScheme colorScheme)
		{
			colorScheme.SetColor(readerController.VsdxPart.CurrentColorItem, color);
		}
		if (theObject is VariationColorScheme variationColorScheme)
		{
			variationColorScheme.SetColor(checked(readerController.VsdxPart.CurrentVarColorIndex - 1), color);
		}
		if (theObject is ValueNodeInfo valueNodeInfo)
		{
			valueNodeInfo.ValueNode.SetValue(valueNodeInfo.ColorMetaProperty, color);
		}
	}

	internal static void LoadScrgbClrAttributes(object theObject, XmlReaderController readerController)
	{
		Color empty = Color.Empty;
		int outValue = 0;
		int outValue2 = 0;
		int outValue3 = 0;
		readerController.GetAttributeAsInt("r", ref outValue);
		readerController.GetAttributeAsInt("g", ref outValue2);
		readerController.GetAttributeAsInt("b", ref outValue3);
		empty = Color.FromRgb(outValue, outValue2, outValue3);
		if (theObject is ColorScheme colorScheme)
		{
			colorScheme.SetColor(readerController.VsdxPart.CurrentColorItem, empty);
		}
		if (theObject is VariationColorScheme variationColorScheme)
		{
			variationColorScheme.SetColor(checked(readerController.VsdxPart.CurrentVarColorIndex - 1), empty);
		}
		if (theObject is ValueNodeInfo valueNodeInfo)
		{
			valueNodeInfo.ValueNode.SetValue(valueNodeInfo.ColorMetaProperty, empty);
		}
	}

	internal static void LoadSchemeID(object theObject, XmlReaderController readerController, string parentXmlElementName)
	{
		int outValue = 0;
		if (readerController.GetAttributeAsInt("schemeEnum", ref outValue))
		{
			Document document = (Document)readerController.Root;
			if (theObject is ThemeInfo themeInfo)
			{
				if (XmlNameMap.GetXmlNameID(parentXmlElementName) == XmlNameID.FmtSchemeEx)
				{
					if (themeInfo.FmtScheme != null)
					{
						document.SchemeManager.AddEffectScheme(outValue, themeInfo.FmtScheme);
					}
					return;
				}
				if (XmlNameMap.GetXmlNameID(parentXmlElementName) == XmlNameID.FmtConnectorSchemeEx)
				{
					if (themeInfo.FmtConnectorScheme != null)
					{
						document.SchemeManager.AddConnectorScheme(outValue, themeInfo.FmtConnectorScheme);
					}
					return;
				}
			}
			else
			{
				if (theObject is ColorScheme colorScheme)
				{
					if (outValue == ColorScheme.CustomColorSchemeIndex)
					{
						string attribute = readerController.GetAttribute("schemeGUID");
						Result<Guid> result = TGuid.ValueFromString(attribute, EntryContext.Empty, ConvertOptions.Default);
						if (result.ErrorCode == ErrorCode.NoError)
						{
							document.SchemeManager.AddCustomColorScheme(result.Value, colorScheme);
						}
					}
					else
					{
						document.SchemeManager.AddColorScheme(outValue, colorScheme);
					}
					return;
				}
				if (theObject is FontScheme fontScheme)
				{
					document.SchemeManager.AddFontScheme(outValue, fontScheme);
					return;
				}
				if (theObject is ThemeScheme themeScheme)
				{
					document.SchemeManager.AddThemeScheme(outValue, themeScheme);
					return;
				}
			}
		}
		XmlLoadUtility.OnAttributeLoadError("schemeEnum", "val");
	}

	internal static ThemeScheme LoadThemeScheme(object theObject)
	{
		ThemeScheme themeScheme = new ThemeScheme();
		if (theObject is ThemeInfo themeInfo)
		{
			themeInfo.ThemeScheme = themeScheme;
		}
		return themeScheme;
	}

	internal static void LoadEmbellishment(object theObject, XmlReaderController readerController)
	{
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue) && theObject is ThemeScheme themeScheme)
		{
			themeScheme.Embellishment = outValue;
		}
	}

	internal static void LoadMultiformat(object theObject, XmlReaderController readerController)
	{
		int outValue = 0;
		if (readerController.GetAttributeAsInt("val", ref outValue) && theObject is ThemeScheme themeScheme)
		{
			themeScheme.Multiformat = outValue;
		}
	}

	internal static void LoadVariationClrSchemeLst(object theObject)
	{
		ColorScheme colorScheme = theObject as ColorScheme;
		colorScheme.InitializeVariationColorSchemes();
	}

	internal static VariationColorScheme LoadVariationClrScheme(object theObject, XmlReaderController readerController)
	{
		ColorScheme colorScheme = theObject as ColorScheme;
		VariationColorScheme variationColorScheme = new VariationColorScheme();
		int outValue = 0;
		if (readerController.GetAttributeAsInt("monotone", ref outValue))
		{
			variationColorScheme.IsMonotone = Convert.ToBoolean(outValue);
		}
		colorScheme.AddVariationColorScheme(variationColorScheme);
		return variationColorScheme;
	}

	internal static VariationStyleScheme LoadVariationStyleScheme(object theObject, XmlReaderController readerController)
	{
		VariationStyleScheme variationStyleScheme = new VariationStyleScheme();
		int outValue = 0;
		if (readerController.GetAttributeAsInt("embellishment", ref outValue))
		{
			variationStyleScheme.Embellishment = checked((ushort)outValue);
		}
		if (theObject is ThemeScheme themeScheme)
		{
			themeScheme.AddVariationStyleScheme(variationStyleScheme);
		}
		return variationStyleScheme;
	}

	internal static void LoadVarStyle(object theObject, XmlReaderController readerController)
	{
		VariationStyle variationStyle = new VariationStyle();
		int outValue = 0;
		checked
		{
			if (readerController.GetAttributeAsInt("fillIdx", ref outValue))
			{
				variationStyle.FillIndex = (byte)outValue;
			}
			int outValue2 = 0;
			if (readerController.GetAttributeAsInt("lineIdx", ref outValue2))
			{
				variationStyle.LineIndex = (byte)outValue2;
			}
			int outValue3 = 0;
			if (readerController.GetAttributeAsInt("effectIdx", ref outValue3))
			{
				variationStyle.EffectIndex = (byte)outValue3;
			}
			int outValue4 = 0;
			if (readerController.GetAttributeAsInt("fontIdx", ref outValue4))
			{
				variationStyle.FontIndex = (byte)outValue4;
			}
			if (theObject is VariationStyleScheme variationStyleScheme)
			{
				variationStyleScheme.AddVariationStyle(variationStyle);
			}
		}
	}

	internal static EffectSchemeInfo LoadConnectorFontStyles(object theObject)
	{
		if (theObject is ThemeInfo themeInfo)
		{
			EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
			effectSchemeInfo.EffectScheme = themeInfo.FmtConnectorScheme;
			effectSchemeInfo.StyleIndex = 0;
			return effectSchemeInfo;
		}
		return null;
	}

	internal static EffectSchemeInfo LoadFontStyles(object theObject)
	{
		if (theObject is ThemeInfo themeInfo)
		{
			EffectSchemeInfo effectSchemeInfo = new EffectSchemeInfo();
			effectSchemeInfo.EffectScheme = themeInfo.FmtScheme;
			effectSchemeInfo.StyleIndex = 0;
			return effectSchemeInfo;
		}
		return null;
	}

	internal static ValueNodeInfo LoadFontProps(object theObject, XmlReaderController readerController)
	{
		int outValue = 0;
		readerController.GetAttributeAsInt("style", ref outValue);
		EffectSchemeInfo effectSchemeInfo = (EffectSchemeInfo)theObject;
		EffectScheme effectScheme = effectSchemeInfo.EffectScheme;
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(checked(EffectScheme.FontEffectProperty.Index + ++effectSchemeInfo.StyleIndex));
		valueNode.SetValue(CharacterFormat.StyleProperty, outValue);
		ValueNodeInfo valueNodeInfo = new ValueNodeInfo();
		valueNodeInfo.ValueNode = valueNode;
		valueNodeInfo.ColorMetaProperty = CharacterFormat.ColorProperty;
		return valueNodeInfo;
	}
}
