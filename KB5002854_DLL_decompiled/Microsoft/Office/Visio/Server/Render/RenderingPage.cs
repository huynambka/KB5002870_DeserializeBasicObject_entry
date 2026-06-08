using System;
using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingPage : RObject
{
	private const float MaximumSupportedAreaSize = 24000f;

	private const float MaximumSupportedLength = 682.6562f;

	private const int MaximumRDMCreationTime = 180;

	public static readonly int PixelPerInch = 96;

	public static readonly float MinFishBowlEdge = 0.5f;

	public static readonly float LargePageLength = 48f;

	private List<RenderingShape> renderingShapes;

	private List<RenderingShapeListScalePair> backgroundRenderingShapes;

	private bool sameDrawingScaleForBackground;

	private SbRasterPngCollection pngs;

	private float pageHeight;

	private float pageWidth;

	private FigureShapeBuilder pageRectangleSB;

	private FigureShapeBuilder fishBowlRectangleSB;

	private List<ShapeBuilder> sbShapes;

	private List<int> shapesToCaches;

	private DateTime pageStartTime;

	private Rect pageBounds;

	private Rect contentBounds;

	private Rect fishBowlBounds;

	private Rect renderFrameBounds;

	private bool hasFishBowl;

	private RenderingContext context;

	internal List<ShapeBuilder> SbShapes
	{
		get
		{
			if (sbShapes != null)
			{
				return sbShapes;
			}
			return GetSBShapes();
		}
	}

	internal Rect ContentBounds
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!((Rect)(ref contentBounds)).IsEmpty)
			{
				return contentBounds;
			}
			return GetContentBounds();
		}
	}

	internal Rect PageBounds
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (((Rect)(ref pageBounds)).IsEmpty)
			{
				pageBounds = new Rect(0f, 0f - pageHeight, pageWidth, 0f);
			}
			return pageBounds;
		}
	}

	internal Rect FishBowlBounds
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (((Rect)(ref fishBowlBounds)).IsEmpty)
			{
				CalcFishBowlBounds();
			}
			return fishBowlBounds;
		}
	}

	internal Rect RenderFrameBounds
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (((Rect)(ref renderFrameBounds)).IsEmpty)
			{
				if (hasFishBowl)
				{
					renderFrameBounds = FishBowlBounds;
				}
				else
				{
					renderFrameBounds = pageBounds;
				}
			}
			return renderFrameBounds;
		}
	}

	public override Rect Bounds => pageBounds;

	internal RenderingPage(string name)
	{
		base.Name = name;
		renderingShapes = new List<RenderingShape>();
		backgroundRenderingShapes = new List<RenderingShapeListScalePair>();
		sameDrawingScaleForBackground = true;
		pngs = new SbRasterPngCollection();
	}

	public byte[] GetImage(ZoomScale zoom)
	{
		Logger.Current.StartMethodTag(1446727u, LogCategory.RDM, "RenderingPage.GetImage");
		SbRasterPng sbRasterPng = Rasterize(zoom);
		return sbRasterPng.Png.ToArray();
	}

	internal void Translate(Page page, IRenderingObserver observer, HighContrastSettings hcSettings)
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		Logger.Current.StartMethodTag(1446728u, LogCategory.RDM, "RenderingPage.Translate(Page, IRenderingObserver");
		pageStartTime = DateTime.UtcNow;
		if (!page.IsRenderable)
		{
			Logger.Current.LogMessageTag(1446729u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered a page that is marked as not renderable. {0}. Is throwing an exception now.", page.Name);
			throw new ArgumentException(null, "page");
		}
		PageProperties properties = page.Properties;
		pageHeight = (float)properties.Height;
		pageWidth = (float)properties.Width;
		context = new RenderingContext(page, hcSettings);
		Page backgroundPage = page.BackgroundPage;
		if (backgroundPage != null)
		{
			float drawingScale = context.DrawingScale;
			Stack<Page> stack = new Stack<Page>();
			while (backgroundPage != null)
			{
				stack.Push(backgroundPage);
				if (sameDrawingScaleForBackground && !GeometryUtility.FEqual(drawingScale, (float)Helper.GetPageToDrawScale(backgroundPage), 1E-09f))
				{
					sameDrawingScaleForBackground = false;
				}
				backgroundPage = backgroundPage.BackgroundPage;
			}
			while (stack.Count > 0)
			{
				context.CurrentPageIsBackground = true;
				backgroundPage = stack.Pop();
				if (!sameDrawingScaleForBackground)
				{
					context.DrawingScale = (float)Helper.GetPageToDrawScale(backgroundPage);
				}
				RenderingShapeListScalePair item = new RenderingShapeListScalePair
				{
					RenderingShapeList = new List<RenderingShape>(),
					DrawingScale = context.DrawingScale
				};
				TranslateShapes(backgroundPage, item.RenderingShapeList);
				backgroundRenderingShapes.Add(item);
			}
			context.DrawingScale = drawingScale;
		}
		context.CurrentPageIsBackground = false;
		ProcessShapes(page, observer);
		ClearOMShapeCache();
		GetContentBounds();
		CalcFishBowlBounds();
		if (hasFishBowl)
		{
			PrepareFishBowlRectangle();
		}
		Rect val = RenderFrameBounds;
		float num = ((Rect)(ref val)).Width * context.DrawingScale;
		Rect val2 = RenderFrameBounds;
		float num2 = ((Rect)(ref val2)).Height * context.DrawingScale;
		if (num > LargePageLength || num2 > LargePageLength)
		{
			Logger.Current.LogMessageTag(2126226u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered a page that has large size of {0} inch width and {1} inch height. The rendering might fail if page size is too large.", num, num2);
		}
		PreparePageRectangle();
		checked
		{
			if (observer != null)
			{
				observer.OnPageComplete(RenderFrameBounds, context.DrawingScale);
				if (observer is SimpleDocument simpleDocument)
				{
					Bounds bounds = default(Bounds);
					double num3 = (float)PixelPerInch * context.DrawingScale;
					bounds.Left = (int)((double)(ContentBounds.Left - RenderFrameBounds.Left) * num3);
					bounds.Right = (int)((double)(ContentBounds.Right - RenderFrameBounds.Left) * num3);
					bounds.Top = (int)((double)(ContentBounds.Top - RenderFrameBounds.Top) * num3);
					bounds.Bottom = (int)((double)(ContentBounds.Bottom - RenderFrameBounds.Top) * num3);
					simpleDocument.ContentBounds = bounds;
				}
			}
		}
	}

	private void ProcessShapes(Page page, IRenderingObserver observer)
	{
		int count = page.Shapes.Count;
		if (count > 0)
		{
			for (int i = 0; i < count; i = checked(i + 1))
			{
				CheckElapsedTime();
				RenderingShape renderingShape = new RenderingShape(page.Shapes[i], null, context);
				renderingShape.Process(applyTransform: true, observer);
				renderingShapes.Add(renderingShape);
			}
		}
	}

	private void TranslateShapes(Page page, List<RenderingShape> backgroundRenderingShapeList)
	{
		if (!context.CurrentPageIsBackground)
		{
			return;
		}
		int count = page.Shapes.Count;
		if (count > 0)
		{
			for (int i = 0; i < count; i = checked(i + 1))
			{
				CheckElapsedTime();
				RenderingShape renderingShape = new RenderingShape(page.Shapes[i], null, context);
				renderingShape.Translate(applyTransform: true);
				backgroundRenderingShapeList.Add(renderingShape);
			}
		}
	}

	private void CheckElapsedTime()
	{
		if ((DateTime.UtcNow - pageStartTime).TotalSeconds > 180.0)
		{
			Logger.Current.LogMessageTag(2482589u, LogCategory.RDM, LogTraceLevel.High, "The RDM creation time for the page exceeds the maximum limit of {0} seconds.", 180);
			throw new TimeoutException("RDM creation timeout.");
		}
	}

	private void CalcFishBowlBounds()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		Rect val = PageBounds;
		Rect val2 = ContentBounds;
		if (((Rect)(ref val)).IsContaining(val2))
		{
			hasFishBowl = false;
			return;
		}
		hasFishBowl = true;
		float num = ((0f - (val2.Left - val.Left) > MinFishBowlEdge) ? (val2.Left - MinFishBowlEdge) : (val.Left - MinFishBowlEdge));
		float num2 = ((0f - (val2.Top - val.Top) > MinFishBowlEdge) ? (val2.Top - MinFishBowlEdge) : (val.Top - MinFishBowlEdge));
		float num3 = ((val2.Right - val.Right > MinFishBowlEdge) ? (val2.Right + MinFishBowlEdge) : (val.Right + MinFishBowlEdge));
		float num4 = ((val2.Bottom - val.Bottom > MinFishBowlEdge) ? (val2.Bottom + MinFishBowlEdge) : (val.Bottom + MinFishBowlEdge));
		fishBowlBounds = new Rect(num, num2, num3, num4);
	}

	private void PreparePageRectangle()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Logger.Current.StartMethodTag(1446734u, LogCategory.RDM, "RenderingPage.PreparePageRectangle");
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(0f, pageHeight, pageWidth, 0f);
		Color color = default(Color);
		if (hasFishBowl)
		{
			((Color)(ref color))._002Ector((byte)240, (byte)240, (byte)240, 0f);
		}
		else
		{
			((Color)(ref color))._002Ector(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0f);
		}
		pageRectangleSB = RenderingPath.TranslateRectangle(rect, color);
	}

	private void PrepareFishBowlRectangle()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Logger.Current.StartMethodTag(1446735u, LogCategory.RDM, "RenderingPage.PrepareFishBowlRectangle");
		Rect rect = default(Rect);
		((Rect)(ref rect))._002Ector(fishBowlBounds.Left, 0f - fishBowlBounds.Top, fishBowlBounds.Right, 0f - fishBowlBounds.Bottom);
		fishBowlRectangleSB = RenderingPath.TranslateRectangle(rect, new Color(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0f));
	}

	private List<ShapeBuilder> GetSBShapes()
	{
		if (sbShapes != null)
		{
			return sbShapes;
		}
		sbShapes = new List<ShapeBuilder>();
		if (context.RenderingCache.BitmapCacheEnabledNonTextGsbList.Count > 0)
		{
			shapesToCaches = new List<int>();
		}
		if (fishBowlRectangleSB != null)
		{
			AddToSbList((ShapeBuilder)(object)fishBowlRectangleSB, -1);
		}
		if (pageRectangleSB != null)
		{
			AddToSbList((ShapeBuilder)(object)pageRectangleSB, -1);
		}
		checked
		{
			if (backgroundRenderingShapes != null && backgroundRenderingShapes.Count > 0)
			{
				for (int i = 0; i < backgroundRenderingShapes.Count; i++)
				{
					List<RenderingShape> renderingShapeList = backgroundRenderingShapes[i].RenderingShapeList;
					for (int j = 0; j < renderingShapeList.Count; j++)
					{
						RenderingShape renderingShape = renderingShapeList[j];
						if (renderingShape.GeneralGsb != null)
						{
							AddToSbList((ShapeBuilder)(object)renderingShape.GeneralGsb, -1);
						}
					}
				}
			}
			if (renderingShapes != null && renderingShapes.Count > 0)
			{
				for (int k = 0; k < renderingShapes.Count; k++)
				{
					RenderingShape renderingShape2 = renderingShapes[k];
					if (renderingShape2.GeneralGsb != null)
					{
						AddToSbList((ShapeBuilder)(object)renderingShape2.GeneralGsb, renderingShape2.BitmapEnabledCacheEntryId);
					}
				}
			}
			if (sbShapes != null && sbShapes.Count <= 0)
			{
				sbShapes = null;
			}
			if (shapesToCaches != null && shapesToCaches.Count <= 0)
			{
				shapesToCaches = null;
			}
			return sbShapes;
		}
	}

	private void AddToSbList(ShapeBuilder sb, int bitmapEnabledCacheId)
	{
		sbShapes.Add(sb);
		if (shapesToCaches != null)
		{
			shapesToCaches.Add(bitmapEnabledCacheId);
		}
	}

	private Rect GetContentBounds()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Logger.Current.StartMethodTag(1446737u, LogCategory.RDM, "RenderingPage.GetContentBounds");
		if (!((Rect)(ref contentBounds)).IsEmpty)
		{
			return contentBounds;
		}
		if (renderingShapes != null && renderingShapes.Count > 0)
		{
			for (int i = 0; i < renderingShapes.Count; i = checked(i + 1))
			{
				RenderingShape renderingShape = renderingShapes[i];
				((Rect)(ref contentBounds)).SetUnionIfNotEmpty(renderingShape.TransformBoundsToParent(renderingShape.Bounds));
			}
		}
		return contentBounds;
	}

	private static ViewScale GetViewScale(ZoomScale zoom, float drawingScale)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		float scale = GetScale(zoom, drawingScale, bApplyDpi: false);
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector((float)PixelPerInch, (float)PixelPerInch);
		return new ViewScale(1f, new Point2D(scale, scale), val);
	}

	private void SetViewScale(ZoomScale zoom)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		float scale = GetScale(zoom, context.DrawingScale, bApplyDpi: false);
		Point2D val = default(Point2D);
		((Point2D)(ref val))._002Ector((float)PixelPerInch, (float)PixelPerInch);
		ViewScale val2 = new ViewScale(1f, new Point2D(scale, scale), val);
		checked
		{
			try
			{
				if (sameDrawingScaleForBackground)
				{
					List<ShapeBuilder> list = SbShapes;
					for (int i = 0; i < list.Count; i++)
					{
						list[i].SetViewScale(val2);
					}
					return;
				}
				if (fishBowlRectangleSB != null)
				{
					((ShapeBuilder)fishBowlRectangleSB).SetViewScale(val2);
				}
				if (pageRectangleSB != null)
				{
					((ShapeBuilder)pageRectangleSB).SetViewScale(val2);
				}
				if (renderingShapes != null && renderingShapes.Count > 0)
				{
					for (int j = 0; j < renderingShapes.Count; j++)
					{
						if (renderingShapes[j].GeneralGsb != null)
						{
							((ShapeBuilder)renderingShapes[j].GeneralGsb).SetViewScale(val2);
						}
					}
				}
				if (backgroundRenderingShapes == null || backgroundRenderingShapes.Count <= 0)
				{
					return;
				}
				for (int k = 0; k < backgroundRenderingShapes.Count; k++)
				{
					List<RenderingShape> renderingShapeList = backgroundRenderingShapes[k].RenderingShapeList;
					float drawingScale = backgroundRenderingShapes[k].DrawingScale;
					float scale2 = GetScale(zoom, drawingScale, bApplyDpi: false);
					ViewScale val3 = new ViewScale(1f, new Point2D(scale2, scale2), val);
					try
					{
						for (int l = 0; l < renderingShapeList.Count; l++)
						{
							if (renderingShapeList[l].GeneralGsb != null)
							{
								((ShapeBuilder)renderingShapeList[l].GeneralGsb).SetViewScale(val3);
							}
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	internal SbRasterPng GetSbRasterPng(ZoomScale zoom)
	{
		Logger.Current.StartMethodTag(1446740u, LogCategory.RDM, "RenderingPage.GetSbRasterPng");
		pngs.TryGetItem((int)zoom, out var item);
		if (item == null)
		{
			return Rasterize(zoom);
		}
		return item;
	}

	internal void Rasterize()
	{
		Rasterize(ZoomScale.Zoom80);
		Rasterize(ZoomScale.Zoom40);
		Rasterize(ZoomScale.Zoom60);
		Rasterize(ZoomScale.Zoom120);
	}

	private static float GetScale(ZoomScale zoom, float drawingScale, bool bApplyDpi)
	{
		float num = (float)zoom / 100f * drawingScale;
		if (bApplyDpi)
		{
			return num * (float)PixelPerInch;
		}
		return num;
	}

	private SbRasterPng Rasterize(ZoomScale zoom)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Logger.Current.StartMethodTag(1446742u, LogCategory.RDM, "RenderingPage.Rasterize(ZoomScale)");
		SbRasterPng sbRasterPng = null;
		SetViewScale(zoom);
		float scale = GetScale(zoom, context.DrawingScale, bApplyDpi: true);
		Rect val = RenderFrameBounds * scale;
		Image val2 = ShapeBuilder.RenderToBitmap((IList<ShapeBuilder>)SbShapes, (IList<int>)shapesToCaches, (IList<ShapeBuilder>)context.RenderingCache.BitmapCacheEnabledNonTextGsbList, val);
		if (val2 != null)
		{
			sbRasterPng = new SbRasterPng(zoom, val2.SaveToPng());
			if (sbRasterPng != null)
			{
				pngs.Add((int)zoom, sbRasterPng);
			}
			else
			{
				Logger.Current.LogMessageTag(2126228u, LogCategory.RDM, LogTraceLevel.Medium, "SaveToPng from image failed for zoom level {0}. The display will only use images from other zoom levels.", zoom);
			}
		}
		else
		{
			Logger.Current.LogMessageTag(2126229u, LogCategory.RDM, LogTraceLevel.Medium, "RenderToBitmap failed to create image for zoom level {0}. The display will only use images from other zoom levels.", zoom);
		}
		return sbRasterPng;
	}

	internal void ClearOMShapeCache()
	{
		for (int i = 0; i < renderingShapes.Count; i = checked(i + 1))
		{
			Shape.ClearCache(renderingShapes[i].Shape);
		}
	}

	internal void SavePngToFile(string folder, string pngFilePrefix)
	{
		foreach (KeyValuePair<int, SbRasterPng> item in pngs.Dic)
		{
			Renderer.SaveFile(Renderer.GetPngFilePath(folder, pngFilePrefix, base.Name, item.Value.ZoomScale), item.Value.Png.GetBuffer());
		}
	}

	internal void GetImageDimensions(ZoomScale zoom, out double width, out double height)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		float scale = GetScale(zoom, context.DrawingScale, bApplyDpi: true);
		Rect val = RenderFrameBounds * scale;
		height = ((Rect)(ref val)).Height;
		width = ((Rect)(ref val)).Width;
	}

	internal bool IsDrawingSizeSupported()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Rect val = RenderFrameBounds;
		float num = ((Rect)(ref val)).Width * context.DrawingScale;
		Rect val2 = RenderFrameBounds;
		float num2 = ((Rect)(ref val2)).Height * context.DrawingScale;
		if (num > 682.6562f || num2 > 682.6562f)
		{
			return false;
		}
		float num3 = num * num2;
		if (num3 > 24000f)
		{
			return false;
		}
		return true;
	}
}
