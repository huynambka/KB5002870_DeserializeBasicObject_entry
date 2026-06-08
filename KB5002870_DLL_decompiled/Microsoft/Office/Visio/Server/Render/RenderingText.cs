using System;
using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.TextServices;
using Microsoft.Office.Visio.Utility;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingText : RObject
{
	private enum DispFontStyle
	{
		DispFontStyleRegular = 0,
		DispFontStyleBold = 1,
		DispFontStyleItalic = 2,
		DispFontStyleBoldItalic = 3,
		DispFontStyleUnderline = 4,
		DispFontStyleStrikeout = 8
	}

	private enum TextLineType
	{
		NoLine = 0,
		Overline = 1,
		StrikeThrough = 4,
		DoubleStrikeThrough = 8,
		Underline = 0x10,
		DoubleUnderline = 0x20
	}

	private enum TextRenderFlags
	{
		Default = 0,
		ImplicitEscapes = 1,
		Vertical = 2,
		RTL = 4,
		FlipCharacters = 8,
		RotVertGlyphs = 0x10
	}

	private GroupShapeBuilder textGsb;

	private FigureShapeBuilder textBackgroundSb;

	private Shape shape;

	private float textFrameHeight;

	private float textFrameWidth;

	private RenderingContext context;

	private bool existLayerColor;

	private Color layerColor;

	internal GroupShapeBuilder TextGsb => textGsb;

	internal FigureShapeBuilder TextBackgroundSb => textBackgroundSb;

	internal RenderingText(Shape shape, RenderingContext context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		this.shape = shape;
		textGsb = new GroupShapeBuilder();
		this.context = context;
	}

	internal void Translate(bool applyShadow)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		PrepareTextFrameWidthHeight();
		existLayerColor = context.FormatLayer != null && !context.FormatLayer.Color.Equals(Color.Empty);
		if (existLayerColor)
		{
			layerColor = RenderUtility.Translate(context.FormatLayer.Color, (float)context.FormatLayer.Transparency);
		}
		using (Microsoft.Office.Visio.Server.TextServices.TextServices textServices = new Microsoft.Office.Visio.Server.TextServices.TextServices(shape, context.IsHighContrast, context.ForegroundColor))
		{
			textServices.SetTextFrameHeight(textFrameHeight * context.DrawingScale);
			textServices.SetTextFrameWidth(textFrameWidth * context.DrawingScale);
			textServices.ComposeText(collectTextRuns: true, context.RenderingPageID);
			if (textServices.TextRuns != null && textServices.TextRuns.Count > 0)
			{
				foreach (RenderingTextRun textRun in textServices.TextRuns)
				{
					Translate(textRun);
				}
			}
		}
		if (textGsb.ShapeCount > 0)
		{
			Matrix9A documentTransform = GetDocumentTransform();
			Matrix16 val = Matrix16.Translation(documentTransform);
			if (val != Matrix16.Identity())
			{
				((ShapeBuilder)textGsb).DocumentTransform = val;
			}
			SetEffects(shape, context, textGsb, applyShadow);
			TextBlockFormat textBlockFormat = shape.TextBlockFormat;
			Color color = ((!context.IsHighContrast) ? textBlockFormat.TextBackground : Color.GetColorFromString(context.BackgroundColor));
			if (!color.Equals(Color.Empty))
			{
				Color color2 = RenderUtility.Translate(color, (float)textBlockFormat.TextBackgroundTransparency);
				Rect rect = default(Rect);
				((Rect)(ref rect))._002Ector(Bounds.Left, 0f - Bounds.Top, Bounds.Right, 0f - Bounds.Bottom);
				textBackgroundSb = RenderingPath.TranslateRectangle(rect, color2);
				if (val != Matrix16.Identity())
				{
					((ShapeBuilder)textBackgroundSb).DocumentTransform = val;
				}
			}
		}
		else
		{
			textGsb = null;
		}
	}

	internal void Translate(RenderingTextRun textRun)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Invalid comparison between Unknown and I4
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Invalid comparison between Unknown and I4
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		float num = 0f;
		checked
		{
			if (textRun.CharWidths != null)
			{
				for (int i = 0; i < textRun.CharWidths.Count; i++)
				{
					textRun.CharWidths[i] = textRun.CharWidths[i] / context.DrawingScale;
					num += textRun.CharWidths[i];
				}
			}
			if (GeometryUtility.FZero(textRun.FontWidthScale, 1E-09f))
			{
				textRun.FontWidthScale = 1f;
			}
			Color val = (existLayerColor ? layerColor : TranslateColor((ManagedRColor)(object)textRun.FontColor, textRun.FontTransparency));
			FigureStyle val2 = new FigureStyle(val);
			FontFlags val3 = (FontFlags)0;
			switch (textRun.FontStyle)
			{
			case 1:
				val3 = (FontFlags)(val3 | 1);
				break;
			case 2:
				val3 = (FontFlags)(val3 | 2);
				break;
			case 3:
				val3 = (FontFlags)(val3 | 3);
				break;
			}
			if (textRun.FontVertical)
			{
				val3 = (FontFlags)(val3 | 4);
			}
			float fontBaselineOffset = 0f;
			FigureShapeBuilder val9;
			if (textRun.IsGlyphs)
			{
				List<VectorUV> list = new List<VectorUV>();
				IList<RVectorUV> glyphOffsets = textRun.GlyphOffsets;
				for (int j = 0; j < glyphOffsets.Count; j++)
				{
					RVectorUV val4 = glyphOffsets[j];
					list.Add(new VectorUV(val4.U / context.DrawingScale, val4.V / context.DrawingScale));
				}
				EffectTextFlags val5 = (EffectTextFlags)0;
				if ((textRun.Flags & 4) != 0)
				{
					val5 = (EffectTextFlags)17;
				}
				RScriptAnalysis val6 = (RScriptAnalysis)(object)textRun.Analysis;
				ScriptAnalysis val7 = default(ScriptAnalysis);
				val7.eScript = val6.eScript;
				val7.RTL = val6.RTL;
				val7.layoutRTL = val6.layoutRTL;
				val7.linkBefore = val6.linkBefore;
				val7.linkAfter = val6.linkAfter;
				val7.logicalOrder = true;
				val7.noGlyphIndex = val6.noGlyphIndex;
				val7.s.uBidiLevel = val6.s.uBidiLevel;
				val7.s.overrideDirection = val6.s.overrideDirection;
				val7.s.inhibitSymSwap = val6.s.inhibitSymSwap;
				val7.s.charShape = val6.s.charShape;
				val7.s.digitSubstitute = val6.s.digitSubstitute;
				val7.s.inhibitLigate = val6.s.inhibitLigate;
				val7.s.displayZWG = val6.s.displayZWG;
				val7.s.arabicNumContext = val6.s.arabicNumContext;
				val7.s.gcpClusters = val6.s.gcpClusters;
				val7.s.reserved = val6.s.reserved;
				val7.s.engineReserved = val6.s.engineReserved;
				GlyphsPrimitive val8 = new GlyphsPrimitive(textRun.Text, textRun.Glyphs, textRun.FontHeight / context.DrawingScale, textRun.FamilyName, val3, textRun.CharWidths, textRun.CharWidths, (IList<VectorUV>)list, (ValueType)(object)val7, (ushort)textRun.LangID, val5, textRun.FontWidthScale);
				if (textRun.FontVertical)
				{
					((FigurePrimitive)val8).LayoutTransform = GetVerticalGlyphLayoutTransform(textRun, val8, (val5 & 1) != 0, num);
				}
				else
				{
					((FigurePrimitive)val8).LayoutTransform = GetLayoutTransform(textRun, 0f, (val5 & 1) != 0, num);
				}
				((Rect)(ref bounds)).SetUnionIfNotEmpty(val8.TextLayoutBounds);
				val9 = new FigureShapeBuilder((FigurePrimitive)(object)val8, val2);
			}
			else
			{
				TextPrimitive val10 = new TextPrimitive(textRun.Text, textRun.FontHeight / context.DrawingScale, textRun.FamilyName, val3, textRun.CharWidths, (ushort)textRun.LangID, textRun.FontWidthScale);
				if (textRun.FontVertical)
				{
					fontBaselineOffset = GetFontBaselineOffset(textRun.FontHeight, val10.Height, val10.Ascent, val10.Descent);
				}
				Matrix9A layoutTransform = GetLayoutTransform(textRun, fontBaselineOffset, textRun.RtlNonGlyph, textRun.RtlNonGlyph ? num : 0f);
				((FigurePrimitive)val10).LayoutTransform = layoutTransform;
				((Rect)(ref bounds)).SetUnionIfNotEmpty(val10.TextLayoutBounds);
				val9 = new FigureShapeBuilder((FigurePrimitive)(object)val10, val2);
			}
			textGsb.Add((ShapeBuilder)(object)val9);
			if (textRun.Lines != null && textRun.Lines.Count > 0)
			{
				RenderTextLines(textRun);
			}
		}
	}

	internal void RenderTextLines(RenderingTextRun textRun)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		int count = textRun.Lines.Count;
		if (count != textRun.StrokePropsArray.Count)
		{
			Logger.Current.LogMessageTag(1680286u, LogCategory.RDM, LogTraceLevel.Medium, "The line count and stroke properties array count of the textrun are different.");
			return;
		}
		Point2D val2 = default(Point2D);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			Figure val = new Figure();
			((Point2D)(ref val2))._002Ector(textRun.Lines[i].Start.U / context.DrawingScale, textRun.Lines[i].Start.V / context.DrawingScale);
			val.MoveTo(val2);
			val.LineTo(new Point2D(textRun.Lines[i].End.U / context.DrawingScale, textRun.Lines[i].End.V / context.DrawingScale));
			Path val3 = new Path();
			val3.AddFigure(val);
			PathPrimitive val4 = new PathPrimitive(val3);
			((FigurePrimitive)val4).LayoutTransform = GetLineLayoutTransform();
			RStrokeProps val5 = textRun.StrokePropsArray[i];
			FigureStyle val6 = new FigureStyle();
			LineStyle val7 = new LineStyle();
			val7.Weight = RenderUtility.NormalizeLineWeight(val5.LineWeight) / context.DrawingScale;
			Color val8 = (existLayerColor ? layerColor : TranslateColor(val5.LineColor, val5.LineTransparency));
			val6.SetSolidOutline(val7, val8);
			FigureShapeBuilder val9 = new FigureShapeBuilder((FigurePrimitive)(object)val4, val6);
			textGsb.Add((ShapeBuilder)(object)val9);
		}
	}

	internal void PrepareTextFrameWidthHeight()
	{
		TextBlockXForm textBlockXForm = shape.TextBlockXForm;
		if (IsValidTextBlockXForm(textBlockXForm))
		{
			textFrameHeight = (float)textBlockXForm.Height;
			textFrameWidth = (float)textBlockXForm.Width;
		}
		else
		{
			XForm xForm = shape.XForm;
			textFrameHeight = (float)xForm.Height;
			textFrameWidth = (float)xForm.Width;
		}
	}

	internal static Color Translate(ManagedRColor color, float transparency)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return new Color(color.R, color.G, color.B, 1f - transparency);
	}

	internal static Matrix9A GetSBTranslation(float x, float y)
	{
		return Matrix9A.Translation(x, 0f - y);
	}

	internal static Matrix9A Translate(TextBlockXForm t)
	{
		Matrix m = Helper.CreateShapeTransformMatrix(t.PinX, t.PinY, t.LocPinX, t.LocPinY, t.Angle, flipX: false, flipY: false);
		return RenderUtility.Translate(m);
	}

	private static void SetEffects(Shape shape, RenderingContext context, GroupShapeBuilder gsb, bool applyShadow)
	{
		if (applyShadow && (!RenderingShape.HasAnyPath(shape) || !RenderingShape.HasAnyFill(shape)))
		{
			RenderingEffects renderingEffects = new RenderingEffects(shape, context);
			renderingEffects.SetShadow();
			if (renderingEffects.EffectParams != null)
			{
				((ShapeBuilder)gsb).EffectParams = renderingEffects.EffectParams;
			}
		}
		bool flag = false;
		Rotation3D rotation3D = shape.Rotation3D;
		if (rotation3D != null && !RenderUtility.IsRotation3DDefault(rotation3D))
		{
			flag = rotation3D.KeepTextFlat;
		}
		if (!flag)
		{
			return;
		}
		int shapeCount = gsb.ShapeCount;
		for (int i = 0; i < shapeCount; i = checked(i + 1))
		{
			ShapeBuilder obj = gsb.GetShape(i);
			FigureShapeBuilder val = (FigureShapeBuilder)(object)((obj is FigureShapeBuilder) ? obj : null);
			if (val != null)
			{
				((ShapeBuilder)val).HasKeepFlat = flag;
			}
		}
	}

	private static Color TranslateColor(ManagedRColor color, float transparency)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Translate(color, transparency);
	}

	private static bool IsValidTextBlockXForm(TextBlockXForm xForm)
	{
		if (xForm != null)
		{
			if (xForm.Angle == 0.0 && xForm.Height == 0.0 && xForm.LocPinX == 0.0 && xForm.LocPinY == 0.0 && xForm.PinX == 0.0 && xForm.PinY == 0.0)
			{
				return xForm.Width != 0.0;
			}
			return true;
		}
		return false;
	}

	private static float GetFontBaselineOffset(float fontHeight, float designHeight, float designAscent, float designDescent)
	{
		float result = 0f;
		if (!GeometryUtility.FZero(designHeight, 1E-09f))
		{
			result = (designAscent - designDescent) * fontHeight / designHeight;
		}
		return result;
	}

	private Matrix9A GetLayoutTransform(RenderingTextRun textRun, float fontBaselineOffset, bool isRTL, float textRunWidth)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		float num = (textRun.FontVertical ? ((textRun.OriginX - fontBaselineOffset / 2f) / context.DrawingScale) : (textRun.OriginX / context.DrawingScale));
		float num2 = textRun.OriginY / context.DrawingScale - textFrameHeight;
		if (isRTL)
		{
			if (textRun.FontVertical)
			{
				num2 += textRunWidth;
			}
			else
			{
				num -= textRunWidth;
			}
		}
		Matrix9A val = Matrix9A.Translation(num, num2);
		if (textRun.FontVertical)
		{
			val *= Matrix9A.RotationAboutPoint((float)Math.PI / 2f, new Point2D(num, num2));
		}
		return val;
	}

	private Matrix9A GetVerticalGlyphLayoutTransform(RenderingTextRun textRun, GlyphsPrimitive glyphsPrimitive, bool isRTL, float textRunWidth)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		float num = 0f;
		float num2 = 0f;
		float height = glyphsPrimitive.Height;
		if (height > 1E-06f)
		{
			num = glyphsPrimitive.Ascent * textRun.FontHeight / height;
			num2 = glyphsPrimitive.Descent * textRun.FontHeight / height;
		}
		float num3 = 0f;
		float num4 = 0f;
		if ((textRun.Flags & 0x10) != 0)
		{
			num3 = (textRun.OriginX + num2) / context.DrawingScale;
			num4 = (textRun.OriginY - num) / context.DrawingScale - textFrameHeight;
		}
		else
		{
			float num5 = num - num2;
			num3 = (textRun.OriginX - num5 / 2f) / context.DrawingScale;
			num4 = textRun.OriginY / context.DrawingScale - textFrameHeight;
		}
		if (isRTL)
		{
			if (textRun.FontVertical)
			{
				num4 -= textRunWidth;
			}
			else
			{
				num3 -= textRunWidth;
			}
		}
		return new Matrix9A(0f, 1f, -1f, 0f, num3, num4);
	}

	private Matrix9A GetLineLayoutTransform()
	{
		return Matrix9A.Translation(0f, 0f - textFrameHeight);
	}

	private Matrix9A GetDocumentTransform()
	{
		bool oddFlipXAccumulated = context.OddFlipXAccumulated;
		bool oddFlipYAccumulated = context.OddFlipYAccumulated;
		Matrix9A val = Matrix9A.Identity();
		if (oddFlipXAccumulated || oddFlipYAccumulated)
		{
			Matrix9A val2 = Matrix9A.Scaling((float)((!oddFlipXAccumulated) ? 1 : (-1)), (float)((!oddFlipYAccumulated) ? 1 : (-1)));
			Matrix9A val3 = Matrix9A.Translation(oddFlipXAccumulated ? textFrameWidth : 0f, oddFlipYAccumulated ? (0f - textFrameHeight) : 0f);
			val *= val2;
			val *= val3;
		}
		TextBlockXForm textBlockXForm = shape.TextBlockXForm;
		if (IsValidTextBlockXForm(textBlockXForm))
		{
			Matrix9A val4 = Translate(textBlockXForm);
			if (val4 != Matrix9A.Identity())
			{
				val *= RenderUtility.GetSBToVisioMatrix() * val4 * RenderUtility.GetVisioToSBMatrix();
			}
		}
		return val;
	}
}
