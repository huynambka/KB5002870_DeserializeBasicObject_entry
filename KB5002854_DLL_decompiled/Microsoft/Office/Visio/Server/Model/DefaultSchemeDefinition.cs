using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal static class DefaultSchemeDefinition
{
	internal static Dictionary<int, ColorScheme> CreateDefaultColorSchemes()
	{
		Dictionary<int, ColorScheme> dictionary = new Dictionary<int, ColorScheme>();
		Color[] colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(159, 184, 205),
			Color.FromRgb(114, 124, 163),
			Color.FromRgb(210, 218, 122),
			Color.FromRgb(250, 218, 122),
			Color.FromRgb(184, 132, 114),
			Color.FromRgb(142, 115, 106),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(1, new ColorScheme("visThemeColorsAdjacency", colors));
		colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(169, 165, 124),
			Color.FromRgb(156, 190, 189),
			Color.FromRgb(210, 203, 108),
			Color.FromRgb(149, 163, 157),
			Color.FromRgb(200, 159, 93),
			Color.FromRgb(177, 160, 137),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(2, new ColorScheme("visThemeColorsAngles", colors));
		colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(189, 211, 101),
			Color.FromRgb(181, 166, 144),
			Color.FromRgb(255, 172, 117),
			Color.FromRgb(188, 193, 133),
			Color.FromRgb(191, 136, 86),
			Color.FromRgb(252, 182, 90),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(3, new ColorScheme("visThemeColorsApothecary", colors));
		colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(136, 158, 226),
			Color.FromRgb(168, 188, 143),
			Color.FromRgb(114, 187, 211),
			Color.FromRgb(216, 193, 108),
			Color.FromRgb(133, 114, 211),
			Color.FromRgb(173, 129, 198),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(4, new ColorScheme("visThemeColorsAustin", colors));
		colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(91, 153, 183),
			Color.FromRgb(107, 198, 107),
			Color.FromRgb(120, 185, 201),
			Color.FromRgb(188, 177, 118),
			Color.FromRgb(201, 186, 110),
			Color.FromRgb(216, 127, 127),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(5, new ColorScheme("visThemeColorsFoundry", colors));
		colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(219, 133, 83),
			Color.FromRgb(148, 182, 210),
			Color.FromRgb(165, 171, 129),
			Color.FromRgb(216, 178, 92),
			Color.FromRgb(123, 167, 157),
			Color.FromRgb(150, 140, 140),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(6, new ColorScheme("visThemeColorsBlackTie", colors));
		colors = new Color[9]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(152, 199, 35),
			Color.FromRgb(89, 176, 185),
			Color.FromRgb(222, 174, 0),
			Color.FromRgb(183, 123, 180),
			Color.FromRgb(224, 119, 60),
			Color.FromRgb(169, 141, 99),
			Color.FromRgb(255, 255, 255)
		};
		dictionary.Add(7, new ColorScheme("visThemeColorsPaper", colors));
		return dictionary;
	}

	internal static Dictionary<int, FontScheme> CreateDefaultFontSchemes()
	{
		Dictionary<int, FontScheme> dictionary = new Dictionary<int, FontScheme>();
		dictionary.Add(1, new FontScheme("visThemeColorsUrban", "Calibri"));
		dictionary.Add(2, new FontScheme("visThemeColorsVerve", "Arial"));
		dictionary.Add(3, new FontScheme("visThemeColorsThatch", "Times New Roman"));
		dictionary.Add(4, new FontScheme("visThemeColorsWaveform", "Tahoma"));
		dictionary.Add(5, new FontScheme("visThemeColorsTrek", "Calibri"));
		dictionary.Add(6, new FontScheme("visThemeColorsExecutive", "Arial"));
		dictionary.Add(7, new FontScheme("visThemeColorsOriel", "Tahoma"));
		return dictionary;
	}

	internal static Dictionary<int, EffectScheme> CreateDefaultEffectSchemes()
	{
		Dictionary<int, EffectScheme> dictionary = new Dictionary<int, EffectScheme>();
		dictionary.Add(1, CreateDefaultEffectScheme1());
		dictionary.Add(2, CreateDefaultEffectScheme2());
		dictionary.Add(3, CreateDefaultEffectScheme3());
		dictionary.Add(4, CreateDefaultEffectScheme4());
		dictionary.Add(5, CreateDefaultEffectScheme5());
		dictionary.Add(6, CreateDefaultEffectScheme6());
		dictionary.Add(7, CreateDefaultEffectScheme7());
		return dictionary;
	}

	internal static Dictionary<int, EffectScheme> CreateDefaultConnectorSchemes()
	{
		Dictionary<int, EffectScheme> dictionary = new Dictionary<int, EffectScheme>();
		dictionary.Add(1, CreateDefaultConnectorScheme1());
		dictionary.Add(2, CreateDefaultConnectorScheme2());
		dictionary.Add(3, CreateDefaultConnectorScheme3());
		dictionary.Add(4, CreateDefaultConnectorScheme4());
		dictionary.Add(5, CreateDefaultConnectorScheme5());
		dictionary.Add(6, CreateDefaultConnectorScheme6());
		dictionary.Add(7, CreateDefaultConnectorScheme7());
		return dictionary;
	}

	private static EffectScheme CreateDefaultEffectScheme1()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsBasicShadow");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(3.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index);
			valueNode.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(FillFormat.BackgroundColorProperty.Position, new ColorFormula(25));
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.121));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.121));
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(FillFormat.BackgroundColorProperty.Position, new ColorFormula(25));
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.65);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-3.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.02);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(FillFormat.BackgroundColorProperty.Position, new ColorFormula(25));
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.65);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-3.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.02);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(270.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(50));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(90));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(270.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-30));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-10));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 1);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(5.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 2);
			valueNode.SetValue(Bevel.LightingTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingAngleProperty, UnitConvert.DegreesToDefault(20.0));
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultEffectScheme2()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsBevelHighlight");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(1.5));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.4);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, 0);
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(7.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(FillFormat.BackgroundColorProperty.Position, new ColorFormula(45));
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.4);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, 0);
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(7.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.BackgroundColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(FillFormat.BackgroundColorProperty.Position, new ColorFormula(20));
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.35);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, 0);
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(9.0));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(66.7));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(65));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 30);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(65));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(66.7));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(40));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-10));
			valueNode.SetValue(GradientStop.PositionProperty, 30);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-10));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(40));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(3.5));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 5);
			valueNode.SetValue(Bevel.LightingTypeProperty, 14);
			valueNode.SetValue(Bevel.LightingAngleProperty, UnitConvert.DegreesToDefault(30.0));
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultEffectScheme3()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsSquare");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(1.25));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(1.75));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.121));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.121));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.72);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.66);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 0.96);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(3.5));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(84.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-2));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-26));
			valueNode.SetValue(GradientStop.PositionProperty, 40);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(90.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(20));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-20));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 6);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 4);
			valueNode.SetValue(Bevel.LightingTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingAngleProperty, UnitConvert.DegreesToDefault(340.0));
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultEffectScheme4()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsButton");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.9));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(3.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.55);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.657));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.657));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(10.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.55);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(15.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.55);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(15.0));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 5);
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.PositionProperty, 20);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(70));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.LineGradientDirectionProperty, 3);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(139.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-20));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 33);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(35));
			valueNode.SetValue(GradientStop.PositionProperty, 47);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(35));
			valueNode.SetValue(GradientStop.PositionProperty, 53);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 4);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 68);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 5);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-20));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 1);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 2);
			valueNode.SetValue(Bevel.LightingTypeProperty, 3);
			valueNode.SetValue(Bevel.LightingAngleProperty, UnitConvert.DegreesToDefault(335.0));
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultEffectScheme5()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsDecal");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.9));
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(1.0));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.5));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(100));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.55);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.657));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.657));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(10.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.62);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(8.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.62);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(8.0));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 0);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(90.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(90));
			valueNode.SetValue(GradientStop.PositionProperty, 20);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(50));
			valueNode.SetValue(GradientStop.PositionProperty, 48);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(25));
			valueNode.SetValue(GradientStop.PositionProperty, 49);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(35));
			valueNode.SetValue(GradientStop.PositionProperty, 92);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 4);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(45));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 0);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(90.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(50));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 48);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-10));
			valueNode.SetValue(GradientStop.PositionProperty, 49);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(10));
			valueNode.SetValue(GradientStop.PositionProperty, 92);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 4);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(20));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 1);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(4.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(5.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 9);
			valueNode.SetValue(Bevel.LightingTypeProperty, 6);
			valueNode.SetValue(Bevel.LightingAngleProperty, UnitConvert.DegreesToDefault(25.0));
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultEffectScheme6()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsOutline");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.4));
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(1.5));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.4));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(100));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.65);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(3.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.65);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(3.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(3.0));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 0);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(120.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(90));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(40));
			valueNode.SetValue(GradientStop.PositionProperty, 30);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(50));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(90));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 0);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(120.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-10));
			valueNode.SetValue(GradientStop.PositionProperty, 40);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-28));
			valueNode.SetValue(GradientStop.PositionProperty, 70);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-45));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 3);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(15.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(3.5));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 15);
			valueNode.SetValue(Bevel.LightingAngleProperty, UnitConvert.DegreesToDefault(59.0));
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultEffectScheme7()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsSimpleShadow");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(1.0));
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.5));
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(100));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.65);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(5.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.66);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, 0);
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-4.0));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(5.0));
			ValueNode node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 1);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 0);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(116.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(90));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(40));
			valueNode.SetValue(GradientStop.PositionProperty, 30);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(50));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(90));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			node2 = node.EnsureNodeAtIndex(EffectScheme.GradientEffectProperty.Index + 2);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.GradientProperty.Index);
			valueNode.SetValue(Gradient.FillGradientDirectionProperty, 0);
			valueNode.SetValue(Gradient.FillGradientAngleProperty, UnitConvert.DegreesToDefault(116.0));
			valueNode.SetValue(Gradient.FillGradientEnabledProperty, true);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(20));
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 1);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-15));
			valueNode.SetValue(GradientStop.PositionProperty, 30);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 2);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-15));
			valueNode.SetValue(GradientStop.PositionProperty, 50);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 3);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(-5));
			valueNode.SetValue(GradientStop.PositionProperty, 60);
			valueNode = node2.EnsureNodeAtIndex(GradientEffect.FillGradientStopProperty.Index + 4);
			valueNode.SetValue(GradientStop.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(GradientStop.ColorProperty.Position, new ColorFormula(20));
			valueNode.SetValue(GradientStop.PositionProperty, 100);
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 4);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(15.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 4);
			valueNode.SetValue(Bevel.LightingTypeProperty, 3);
			valueNode.SetValue(Bevel.LightingAngleProperty, 0);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme1()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsSubdued");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 21);
			valueNode.SetValue(LineFormat.EndArrowProperty, 14);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme2()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsToy");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 20);
			valueNode.SetValue(LineFormat.EndArrowProperty, 6);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme3()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsPillow");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 11);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme4()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsStripes");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 42);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme5()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsMesh");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 10);
			valueNode.SetValue(LineFormat.EndArrowProperty, 13);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme6()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsBevelIllusion");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 21);
			valueNode.SetValue(LineFormat.EndArrowProperty, 16);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}

	private static EffectScheme CreateDefaultConnectorScheme7()
	{
		EffectScheme effectScheme = new EffectScheme("visThemeEffectsBevelHighlight");
		ValueNode node = effectScheme.EnsureRoot();
		ValueNode valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index);
		valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(0.75));
		valueNode.SetValue(LineFormat.EndArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.EndArrowProperty, 4);
		valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 2);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
		valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
		checked
		{
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 1);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.EndArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.BeginArrowSizeProperty, 3);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.LineEffectProperty.Index + 2);
			valueNode.SetValue(LineFormat.WeightProperty, UnitConvert.PointsToDefault(2.0));
			valueNode.SetValue(LineFormat.PatternProperty, 1);
			valueNode.SetValue(LineFormat.RoundingProperty, 0.125);
			valueNode.SetValue(LineFormat.BeginArrowProperty, 11);
			valueNode.SetValue(LineFormat.EndArrowProperty, 4);
			valueNode.SetValue(LineFormat.ColorProperty, Color.Empty);
			valueNode.PrimitiveSetFormula(LineFormat.ColorProperty.Position, new ColorFormula(-50));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(1.414));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-1.414));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 1);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.FillEffectProperty.Index + 2);
			valueNode.SetValue(FillFormat.ShadowPatternProperty, 1);
			valueNode.SetValue(FillFormat.ShadowColorTransparencyProperty, 0.6);
			valueNode.SetValue(FillFormat.ShadowTypeProperty, 1);
			valueNode.SetValue(FillFormat.ShadowOffsetXProperty, UnitConvert.PointsToDefault(2.828));
			valueNode.SetValue(FillFormat.ShadowOffsetYProperty, UnitConvert.PointsToDefault(-2.828));
			valueNode.SetValue(FillFormat.ShadowScaleProperty, 1.0);
			valueNode.SetValue(FillFormat.ShadowBlurProperty, UnitConvert.PointsToDefault(4.0));
			valueNode = node.EnsureNodeAtIndex(EffectScheme.BevelEffectProperty.Index + 2);
			valueNode.SetValue(Bevel.TopTypeProperty, 5);
			valueNode.SetValue(Bevel.TopWidthProperty, UnitConvert.PointsToDefault(9.0));
			valueNode.SetValue(Bevel.TopHeightProperty, UnitConvert.PointsToDefault(8.0));
			valueNode.SetValue(Bevel.MaterialTypeProperty, 1);
			valueNode.SetValue(Bevel.LightingTypeProperty, 2);
			return effectScheme;
		}
	}
}
