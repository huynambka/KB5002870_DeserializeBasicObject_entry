using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingContext
{
	internal Layer FormatLayer { get; set; }

	internal float DrawingScale { get; set; }

	internal SketchEffectHelper SketchEffectHelper { get; set; }

	internal bool SketchEffectEnabled { get; set; }

	internal long RenderingPageID { get; set; }

	internal bool CurrentPageIsBackground { get; set; }

	internal bool OddFlipXAccumulated { get; set; }

	internal bool OddFlipYAccumulated { get; set; }

	internal RenderingCache RenderingCache { get; set; }

	internal ThemeProperties PageThemeProperties { get; set; }

	internal bool CacheSupported { get; set; }

	internal bool NeedReflectionBounds { get; set; }

	internal bool IsHighContrast { get; set; }

	internal string BackgroundColor { get; set; }

	internal string ForegroundColor { get; set; }

	internal RenderingContext(Page page, HighContrastSettings hcSettings)
	{
		FormatLayer = null;
		SketchEffectEnabled = false;
		SketchEffectHelper = null;
		CurrentPageIsBackground = false;
		RenderingPageID = page.ID;
		DrawingScale = (float)Helper.GetPageToDrawScale(page);
		OddFlipXAccumulated = false;
		OddFlipYAccumulated = false;
		RenderingCache = new RenderingCache();
		PageThemeProperties = page.ThemeProperties;
		CacheSupported = true;
		NeedReflectionBounds = false;
		IsHighContrast = hcSettings.IsHighContrast;
		BackgroundColor = hcSettings.BackgroundColor;
		ForegroundColor = hcSettings.ForegroundColor;
	}

	internal RenderingContext(RenderingContext contextOther, bool disableSketch = false)
	{
		FormatLayer = contextOther.FormatLayer;
		if (!disableSketch)
		{
			SketchEffectEnabled = contextOther.SketchEffectEnabled;
			SketchEffectHelper = contextOther.SketchEffectHelper;
		}
		else
		{
			SketchEffectHelper = null;
			SketchEffectEnabled = false;
		}
		DrawingScale = contextOther.DrawingScale;
		RenderingPageID = contextOther.RenderingPageID;
		CurrentPageIsBackground = contextOther.CurrentPageIsBackground;
		OddFlipXAccumulated = contextOther.OddFlipXAccumulated;
		OddFlipYAccumulated = contextOther.OddFlipYAccumulated;
		NeedReflectionBounds = contextOther.NeedReflectionBounds;
		IsHighContrast = contextOther.IsHighContrast;
		BackgroundColor = contextOther.BackgroundColor;
		ForegroundColor = contextOther.ForegroundColor;
	}

	internal void ResetShapeContext(Shape shape)
	{
		SketchEffectHelper = null;
		SketchEffectEnabled = shape.Effects.SketchEnabled;
		FormatLayer = null;
		if (shape.Parent is Page)
		{
			OddFlipXAccumulated = false;
			OddFlipYAccumulated = false;
		}
		XForm xForm = shape.XForm;
		OddFlipXAccumulated ^= xForm.FlipX;
		OddFlipYAccumulated ^= xForm.FlipY;
	}
}
