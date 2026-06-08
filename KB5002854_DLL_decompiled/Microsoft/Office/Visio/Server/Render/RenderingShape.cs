using System.Collections.Generic;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingShape : RObject
{
	private Shape shape;

	private RenderingShape parent;

	private List<RenderingShape> children;

	private RenderingPath renderingPath;

	private RenderingText renderingText;

	private RenderingForeignObject renderingForeignObject;

	private Rect boundsNonTextNoEffects;

	private GroupShapeBuilder generalGsb;

	private GroupShapeBuilder nonTextGsb;

	private bool cacheShared;

	internal long masterId;

	private int bitmapEnabledCacheEntryId = -1;

	private float effectsDistanceFromGround;

	private bool lineOnlySimpleShape;

	private Rect pathBounds;

	private Rect pathBoundsNoEffects;

	private Rect foreignObjectBounds;

	private Rect foreignObjectBoundsNoEffects;

	private RenderingContext context;

	private bool isVisible = true;

	private Layer formatLayer;

	private GroupDisplayModes groupMode = GroupDisplayModes.BehindSubshapes;

	private bool useFallbackHittest;

	internal GroupShapeBuilder GeneralGsb => generalGsb;

	internal GroupShapeBuilder NonTextGsb
	{
		get
		{
			return nonTextGsb;
		}
		set
		{
			nonTextGsb = value;
		}
	}

	internal Shape Shape => shape;

	internal long MasterId => masterId;

	internal int BitmapEnabledCacheEntryId
	{
		get
		{
			return bitmapEnabledCacheEntryId;
		}
		set
		{
			bitmapEnabledCacheEntryId = value;
		}
	}

	internal bool LineOnlySimpleShape
	{
		get
		{
			if (cacheShared)
			{
				return lineOnlySimpleShape;
			}
			if (shape.Shapes != null && shape.Shapes.Count != 0)
			{
				return false;
			}
			if (renderingPath != null && renderingPath.LineOnlyNoEndPath)
			{
				return renderingForeignObject == null;
			}
			return false;
		}
		set
		{
			lineOnlySimpleShape = value;
		}
	}

	internal float EffectsDistanceFromGround
	{
		get
		{
			return effectsDistanceFromGround;
		}
		set
		{
			effectsDistanceFromGround = value;
		}
	}

	internal Rect PathBounds
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (cacheShared)
			{
				return pathBounds;
			}
			if (renderingPath != null)
			{
				return renderingPath.Bounds;
			}
			return Rect.RectZero;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			pathBounds = value;
		}
	}

	internal Rect PathBoundsNoEffects
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (cacheShared)
			{
				return pathBoundsNoEffects;
			}
			if (renderingPath != null)
			{
				return renderingPath.BoundsNoEffects;
			}
			return Rect.RectZero;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			pathBoundsNoEffects = value;
		}
	}

	internal Rect ForeignObjectBounds
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (cacheShared)
			{
				return foreignObjectBounds;
			}
			if (renderingForeignObject != null)
			{
				return renderingForeignObject.Bounds;
			}
			return Rect.RectZero;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			foreignObjectBounds = value;
		}
	}

	internal Rect ForeignObjectBoundsNoEffects
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (cacheShared)
			{
				return foreignObjectBoundsNoEffects;
			}
			if (renderingForeignObject != null)
			{
				return renderingForeignObject.BoundsNoEffects;
			}
			return Rect.RectZero;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			foreignObjectBoundsNoEffects = value;
		}
	}

	internal bool CacheShared
	{
		get
		{
			return cacheShared;
		}
		set
		{
			cacheShared = value;
		}
	}

	internal bool IsVisible => isVisible;

	internal Layer FormatLayer => formatLayer;

	internal RenderingShape(Shape shape, RenderingShape parent, RenderingContext context)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		this.shape = shape;
		this.parent = parent;
		generalGsb = new GroupShapeBuilder();
		this.context = context;
		this.context.ResetShapeContext(shape);
		GetVisibleAndFormatOverrides();
	}

	internal void Process(bool applyTransform, IRenderingObserver observer)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (context.CacheSupported)
		{
			CheckCache();
		}
		Translate(applyTransform);
		Rect boundsOverride = Rect.RectZero;
		UpdateFillBoundsOverride(ref boundsOverride, -1);
		ProduceOutlineAndBounds(LineOnlySimpleShape, observer);
	}

	private void CheckCache()
	{
		Shape shape = this.shape;
		masterId = RenderingCache.GetMasterId(shape);
		if (masterId == -1 || !RenderingCache.ShouldCacheShapeBuilder(shape, context.PageThemeProperties) || (RenderingCache.HasChildNodes(shape) && !RenderingCache.GetDisplayBeforeChildren(shape)))
		{
			return;
		}
		RenderingCacheEntry renderingCacheEntry = context.RenderingCache.FindAMatch(this);
		if (renderingCacheEntry == null)
		{
			context.RenderingCache.CreateNewCacheEntry(this);
			return;
		}
		renderingCacheEntry.IncrementReferenceCount();
		if (renderingCacheEntry.ReferenceCount == RenderingCache.MinBitmapCacheThreshhold && renderingCacheEntry.EnableBitmapCaching())
		{
			context.RenderingCache.BitmapCacheEnabledNonTextGsbList.Add((ShapeBuilder)(object)renderingCacheEntry.RenderingShape.NonTextGsb);
			renderingCacheEntry.BitmapEnabledCacheEntryId = checked(context.RenderingCache.BitmapCacheEnabledNonTextGsbList.Count - 1);
			if (!renderingCacheEntry.RenderingShape.CacheShared)
			{
				renderingCacheEntry.RenderingShape.CacheShared = true;
				renderingCacheEntry.RenderingShape.bitmapEnabledCacheEntryId = renderingCacheEntry.BitmapEnabledCacheEntryId;
			}
		}
		if (renderingCacheEntry.BitmapEnabledCacheEntryId > -1)
		{
			renderingCacheEntry.CopyDataTo(this);
		}
	}

	internal void Translate(bool applyTransform)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		Logger.Current.StartMethodTag(1446852u, LogCategory.RDM, "RenderingShape.Translate()");
		InnerShapeContainer shapes = shape.Shapes;
		bool flag = shapes != null && shapes.Count > 0;
		bool flag2 = isVisible && !shape.ShouldHideText;
		context.FormatLayer = FormatLayer;
		if (nonTextGsb == null)
		{
			nonTextGsb = new GroupShapeBuilder();
		}
		else
		{
			cacheShared = true;
		}
		bool flag3 = RenderingCache.HasReflection(shape.Effects);
		bool needReflectionBounds = context.NeedReflectionBounds;
		if (flag3)
		{
			context.NeedReflectionBounds = true;
		}
		if (flag && groupMode == GroupDisplayModes.InFrontOfSubShapes)
		{
			if (!cacheShared)
			{
				TranslateSubshapes(shapes, nonTextGsb);
			}
			flag = false;
		}
		if (isVisible)
		{
			if (!cacheShared)
			{
				TranslatePath(shape, nonTextGsb);
				TranslateForeignData(shape, nonTextGsb);
			}
			if (flag2 && flag)
			{
				TranslateText(shape, nonTextGsb, applyShadow: false);
				flag2 = false;
			}
		}
		if (flag && !cacheShared)
		{
			TranslateSubshapes(shapes, nonTextGsb);
		}
		EffectParams effectParams = null;
		if (nonTextGsb.ShapeCount > 0)
		{
			if (!cacheShared)
			{
				effectParams = SetEffectsForNonText(shape, context, nonTextGsb);
			}
			if (cacheShared)
			{
				ResetCacheParent();
			}
			else
			{
				generalGsb.Add((ShapeBuilder)(object)nonTextGsb);
			}
		}
		else
		{
			nonTextGsb = null;
		}
		if (flag2)
		{
			TranslateText(shape, generalGsb, applyShadow: true);
		}
		GroupShapeBuilder val = null;
		if (generalGsb.ShapeCount > 0)
		{
			if (generalGsb.ShapeCount == 1 && nonTextGsb != null)
			{
				if (!cacheShared)
				{
					effectsDistanceFromGround = SetEffectsForAll(shape, context, nonTextGsb, effectParams);
					val = nonTextGsb;
				}
			}
			else
			{
				effectsDistanceFromGround = SetEffectsForAll(shape, context, generalGsb, null);
				val = generalGsb;
			}
			if (applyTransform)
			{
				TransformLocalToParent(shape, generalGsb, effectsDistanceFromGround);
			}
		}
		else
		{
			generalGsb = null;
		}
		ProcessBounds();
		if (flag3 && val != null)
		{
			((ShapeBuilder)val).SpecialEffectsSpaceLevel = -1;
			((ShapeBuilder)val).SpecialEffectsBounds = GetBoundsNonTextNoEffectInPage();
		}
		context.NeedReflectionBounds = needReflectionBounds;
		if (renderingPath != null && renderingPath.IsHighGeometryDensity && context.SketchEffectEnabled)
		{
			useFallbackHittest = true;
		}
		context.SketchEffectHelper = null;
		if (renderingPath != null)
		{
			renderingPath.CleanupGeo();
		}
	}

	private void TranslateSubshapes(InnerShapeContainer subShapes, GroupShapeBuilder theNonTextGsb)
	{
		if (subShapes == null || subShapes.Count <= 0)
		{
			return;
		}
		children = new List<RenderingShape>();
		RenderingContext renderingContext = new RenderingContext(context);
		bool oddFlipXAccumulated = context.OddFlipXAccumulated;
		bool oddFlipYAccumulated = context.OddFlipYAccumulated;
		for (int i = 0; i < subShapes.Count; i = checked(i + 1))
		{
			renderingContext.OddFlipXAccumulated = oddFlipXAccumulated;
			renderingContext.OddFlipYAccumulated = oddFlipYAccumulated;
			RenderingShape renderingShape = new RenderingShape(subShapes[i], this, renderingContext);
			renderingShape.Translate(applyTransform: true);
			if (renderingShape.GeneralGsb != null)
			{
				ProcessBoundsFromChild(renderingShape);
				theNonTextGsb.Add((ShapeBuilder)(object)renderingShape.GeneralGsb);
				children.Add(renderingShape);
			}
		}
		if (children.Count == 0)
		{
			children = null;
		}
	}

	private void ProcessBounds()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Rect val = PathBounds;
		if (!((Rect)(ref val)).IsEmpty)
		{
			((Rect)(ref bounds)).SetUnionIfNotEmpty(PathBounds);
			if (context.NeedReflectionBounds || (shape.Gradient.FillGradientEnabled && shape.Gradient.UseGroupGradient))
			{
				((Rect)(ref boundsNonTextNoEffects)).SetUnionIfNotEmpty(PathBoundsNoEffects);
			}
		}
		Rect val2 = ForeignObjectBounds;
		if (!((Rect)(ref val2)).IsEmpty)
		{
			((Rect)(ref bounds)).SetUnionIfNotEmpty(ForeignObjectBounds);
			if (context.NeedReflectionBounds || (shape.Gradient.FillGradientEnabled && shape.Gradient.UseGroupGradient))
			{
				((Rect)(ref boundsNonTextNoEffects)).SetUnionIfNotEmpty(ForeignObjectBoundsNoEffects);
			}
		}
		if (renderingText != null)
		{
			Rect val3 = renderingText.Bounds;
			if (!((Rect)(ref val3)).IsEmpty)
			{
				((Rect)(ref bounds)).SetUnionIfNotEmpty(renderingText.Bounds);
			}
		}
	}

	private void ProcessBoundsFromChild(RenderingShape childRenderingShape)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (context.NeedReflectionBounds || childRenderingShape.shape.Gradient.UseGroupGradient)
		{
			((Rect)(ref boundsNonTextNoEffects)).SetUnionIfNotEmpty(childRenderingShape.TransformBoundsToParent(childRenderingShape.boundsNonTextNoEffects));
		}
		Rect val = childRenderingShape.Bounds;
		if (!((Rect)(ref val)).IsEmpty)
		{
			((Rect)(ref bounds)).SetUnionIfNotEmpty(childRenderingShape.TransformBoundsToParent(childRenderingShape.Bounds));
		}
		if (childRenderingShape.useFallbackHittest && !useFallbackHittest)
		{
			useFallbackHittest = true;
		}
	}

	internal Rect GetBoundsNonTextNoEffectsNoChildren()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Rect rectZero = Rect.RectZero;
		if (renderingPath != null)
		{
			Rect val = renderingPath.Bounds;
			if (!((Rect)(ref val)).IsEmpty)
			{
				((Rect)(ref rectZero)).SetUnionIfNotEmpty(renderingPath.BoundsNoEffects);
			}
		}
		if (renderingForeignObject != null)
		{
			Rect val2 = renderingForeignObject.Bounds;
			if (!((Rect)(ref val2)).IsEmpty)
			{
				((Rect)(ref rectZero)).SetUnionIfNotEmpty(renderingForeignObject.BoundsNoEffects);
			}
		}
		return rectZero;
	}

	internal void UpdateFillBoundsOverride(ref Rect boundsOverride, int depth)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Rect boundsOverride2 = boundsOverride;
		checked
		{
			depth++;
			Gradient gradient = shape.Gradient;
			if (gradient.FillGradientEnabled && gradient.UseGroupGradient)
			{
				if (((Rect)(ref boundsOverride2)).IsEmpty)
				{
					boundsOverride2 = boundsNonTextNoEffects;
					depth = 0;
				}
				if (renderingPath != null && renderingPath.FillFsb != null)
				{
					if (gradient.RotateGradientWithShape)
					{
						renderingPath.FillFsb.FillBoundsOverride = boundsOverride2;
						renderingPath.FillFsb.FillSpaceLevel = depth * 2 + 3;
					}
					else
					{
						renderingPath.FillFsb.FillBoundsOverride = GetBoundsNonTextNoEffectInPage(depth);
						renderingPath.FillFsb.FillSpaceLevel = -1;
					}
				}
			}
			else
			{
				if (renderingPath != null && renderingPath.FillFsb != null && gradient.FillGradientEnabled && !gradient.RotateGradientWithShape)
				{
					GradientDirection fillGradientDirection = unchecked((GradientDirection)gradient.FillGradientDirection);
					if (fillGradientDirection == GradientDirection.RadialTopLeft || fillGradientDirection == GradientDirection.RadialTopRight || fillGradientDirection == GradientDirection.RadialBottomLeft || fillGradientDirection == GradientDirection.RadialFirst)
					{
						renderingPath.FillFsb.FillBoundsOverride = TransformBoundsToPage(GetBoundsNonTextNoEffectsNoChildren());
					}
					renderingPath.FillFsb.FillSpaceLevel = -1;
				}
				boundsOverride2 = boundsNonTextNoEffects;
				depth = 0;
			}
			if (children != null && children.Count > 0)
			{
				for (int i = 0; i < children.Count; i++)
				{
					children[i].UpdateFillBoundsOverride(ref boundsOverride2, depth);
				}
			}
		}
	}

	internal Rect GetBoundsNonTextNoEffectInPage()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		RenderingShape renderingShape = this;
		while (renderingShape.shape.Parent.GetTypeCode() == VObject.TypeCode.Shape)
		{
			renderingShape = renderingShape.parent;
		}
		return renderingShape.TransformBoundsToPage(renderingShape.boundsNonTextNoEffects);
	}

	internal Rect GetBoundsNonTextNoEffectInPage(int depth)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		RenderingShape renderingShape = this;
		if (depth > 0)
		{
			for (int i = 0; i < depth; i = checked(i + 1))
			{
				renderingShape = renderingShape.parent;
			}
		}
		return renderingShape.TransformBoundsToPage(renderingShape.boundsNonTextNoEffects);
	}

	internal Rect TransformBoundsToPage(Rect bounds)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return TransformBoundsToPage(bounds, GeneralGsb);
	}

	internal static Rect TransformBoundsToPage(Rect bounds, GroupShapeBuilder gsb)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Matrix16 shapeToViewMatrix = ((ShapeBuilder)gsb).GetShapeToViewMatrix(true, 0f);
		return ((Rect)(ref bounds)).GetTransformedBounds(RenderUtility.TranslatePartial(shapeToViewMatrix));
	}

	internal Rect TransformBoundsToParent(Rect bounds)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Matrix9A val = RenderUtility.GetVisioToSBMatrix() * RenderUtility.Translate(shape.XForm) * RenderUtility.GetSBToVisioMatrix();
		return ((Rect)(ref bounds)).GetTransformedBounds(val);
	}

	private Bounds ComputeBoundsInImageCoordinates(GroupShapeBuilder gsb, Rect localBounds)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Rect val = TransformBoundsToPage(localBounds, gsb);
		val = val * (float)RenderingPage.PixelPerInch * context.DrawingScale;
		val.Left += 0.5f;
		val.Top += 0.5f;
		val.Right += 0.5f;
		val.Bottom += 0.5f;
		return checked(new Bounds((int)val.Left, (int)val.Top, (int)val.Right, (int)val.Bottom));
	}

	private static Point2D[] ComputeOneDEndPoints(Shape shape)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		XForm1D xForm1D = shape.XForm1D;
		Point2D[] array = (Point2D[])(object)new Point2D[2]
		{
			new Point2D((float)xForm1D.BeginX, (float)xForm1D.BeginY),
			new Point2D((float)xForm1D.EndX, (float)xForm1D.EndY)
		};
		if (shape.Parent.GetTypeCode() != VObject.TypeCode.Page)
		{
			Matrix matrix = Helper.CalcTransformLocToPage(shape.Parent);
			RenderUtility.ApplyMatrixToPoint2D(matrix, ref array[0]);
			RenderUtility.ApplyMatrixToPoint2D(matrix, ref array[1]);
		}
		return array;
	}

	private List<Point2D> ComputeOutline(Shape currentShape, GroupShapeBuilder gsb, Rect fallbackBounds, bool isLineOnlySimpleShape)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		float num = 5f / context.DrawingScale;
		float num2 = 0.125f / context.DrawingScale;
		List<Point2D> list = new List<Point2D>();
		if (useFallbackHittest || !gsb.GetHitTestPolygon(num, num2, isLineOnlySimpleShape, (IList<Point2D>)list))
		{
			if (useFallbackHittest)
			{
				Logger.Current.LogMessageTag(2482590u, LogCategory.RDM, LogTraceLevel.Medium, "This shape {0} or one of its subshapes contains more geometries with sketch effects than the high density threshhold. Fallback to shape bounding box for outline.", currentShape.ID);
			}
			else
			{
				Logger.Current.LogMessageTag(1446865u, LogCategory.RDM, LogTraceLevel.Medium, "Failed to compute the outline for shape {0}. Fallback to shape bounding box.", currentShape.ID);
			}
			Bounds bounds = ComputeBoundsInImageCoordinates(gsb, fallbackBounds);
			Point2D item = default(Point2D);
			((Point2D)(ref item))._002Ector((float)bounds.Left, (float)bounds.Bottom);
			list.Add(item);
			list.Add(new Point2D((float)bounds.Right, (float)bounds.Bottom));
			list.Add(new Point2D((float)bounds.Right, (float)bounds.Top));
			list.Add(new Point2D((float)bounds.Left, (float)bounds.Top));
			list.Add(item);
		}
		return list;
	}

	internal void ProduceOutlineAndBounds(bool isLineOnlySimpleShape, IRenderingObserver observer)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		ShapeInfo shapeInfo = ShapeInfo.FromShape(shape);
		observer?.OnShapeBegin(shapeInfo);
		if (children != null && children.Count > 0)
		{
			for (int i = 0; i < children.Count; i = checked(i + 1))
			{
				children[i].ProduceOutlineAndBounds(children[i].LineOnlySimpleShape, observer);
			}
		}
		if (observer == null)
		{
			return;
		}
		if (generalGsb != null)
		{
			shapeInfo.Rendered = true;
			if (shapeInfo.Accessible)
			{
				if (shapeInfo.Draw1DSelection)
				{
					shapeInfo.OneDEndPoints = ComputeOneDEndPoints(shapeInfo.Shape);
				}
				shapeInfo.Outline = ComputeOutline(shapeInfo.Shape, generalGsb, Bounds, isLineOnlySimpleShape);
				shapeInfo.Bounds = ComputeBoundsFromOutline(shapeInfo.Outline);
			}
		}
		observer.OnShapeComplete();
	}

	internal static Bounds ComputeBoundsFromOutline(List<Point2D> outline)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Rect rectZero = Rect.RectZero;
		checked
		{
			if (outline != null || outline.Count > 1)
			{
				Point2D val = outline[0];
				rectZero.Left = val.X;
				rectZero.Top = val.Y;
				rectZero.Right = val.X;
				rectZero.Bottom = val.Y;
				for (int i = 1; i < outline.Count; i++)
				{
					Point2D val2 = outline[i];
					if (rectZero.Left > val2.X)
					{
						rectZero.Left = val2.X;
					}
					if (rectZero.Top > val2.Y)
					{
						rectZero.Top = val2.Y;
					}
					if (rectZero.Right < val2.X)
					{
						rectZero.Right = val2.X;
					}
					if (rectZero.Bottom < val2.Y)
					{
						rectZero.Bottom = val2.Y;
					}
				}
			}
			return new Bounds((int)rectZero.Left, (int)rectZero.Top, (int)rectZero.Right, (int)rectZero.Bottom);
		}
	}

	private static EffectParams SetEffectsForNonText(Shape shape, RenderingContext context, GroupShapeBuilder gsb)
	{
		RenderingEffects renderingEffects = new RenderingEffects(shape, context);
		renderingEffects.SetShadow();
		renderingEffects.SetGlow();
		if (renderingEffects.EffectParams != null)
		{
			((ShapeBuilder)gsb).EffectParams = renderingEffects.EffectParams;
			((ShapeBuilder)gsb).SpecialEffectsSpaceLevel = -1;
		}
		return renderingEffects.EffectParams;
	}

	private static float SetEffectsForAll(Shape shape, RenderingContext context, GroupShapeBuilder gsb, EffectParams effectParams)
	{
		RenderingEffects renderingEffects = new RenderingEffects(shape, context);
		renderingEffects.SetReflection(effectParams);
		if (effectParams == null && renderingEffects.EffectParams != null)
		{
			((ShapeBuilder)gsb).EffectParams = renderingEffects.EffectParams;
		}
		renderingEffects.Apply3DRotation(gsb);
		return renderingEffects.DistanceFromGround / context.DrawingScale;
	}

	private void TranslatePath(Shape currentShape, GroupShapeBuilder gsb)
	{
		if (currentShape.Geometries.Count > 0)
		{
			renderingPath = new RenderingPath(context);
			renderingPath.Translate(currentShape);
			if (renderingPath.PathGsb != null)
			{
				gsb.Add((ShapeBuilder)(object)renderingPath.PathGsb);
			}
		}
	}

	private void TranslateForeignData(Shape currentShape, GroupShapeBuilder gsb)
	{
		if (HasForeignObject(currentShape))
		{
			renderingForeignObject = new RenderingForeignObject(currentShape, context);
			renderingForeignObject.Translate();
			if (renderingForeignObject.ForeignObjectGsb != null)
			{
				gsb.Add((ShapeBuilder)(object)renderingForeignObject.ForeignObjectGsb);
			}
		}
	}

	internal static bool HasForeignObject(Shape currentShape)
	{
		if (currentShape == null)
		{
			return false;
		}
		if (currentShape.ForeignData != null)
		{
			return currentShape.ForeignData.DataStream != null;
		}
		return false;
	}

	private void TranslateText(Shape currentShape, GroupShapeBuilder gsb, bool applyShadow)
	{
		if (currentShape.RichText == null || currentShape.RichText.TextEmpty)
		{
			return;
		}
		renderingText = new RenderingText(currentShape, context);
		renderingText.Translate(applyShadow);
		if (renderingText.TextGsb != null)
		{
			if (renderingText.TextBackgroundSb != null)
			{
				gsb.Add((ShapeBuilder)(object)renderingText.TextBackgroundSb);
			}
			gsb.Add((ShapeBuilder)(object)renderingText.TextGsb);
		}
	}

	internal static void TransformLocalToParent(Shape shape, GroupShapeBuilder gsb, float distanceFromGround = 0f)
	{
		if (GeometryUtility.FZero(distanceFromGround, 0f))
		{
			((ShapeBuilder)gsb).DocumentTransform = Matrix16.Translation(RenderUtility.GetVisioToSBMatrix() * RenderUtility.Translate(shape.XForm) * RenderUtility.GetSBToVisioMatrix());
			return;
		}
		Matrix16 val = Matrix16.Translation(0f, 0f, distanceFromGround);
		((ShapeBuilder)gsb).DocumentTransform = val * Matrix16.Translation(RenderUtility.GetVisioToSBMatrix() * RenderUtility.Translate(shape.XForm) * RenderUtility.GetSBToVisioMatrix());
	}

	internal static bool IsLineGradientEnabled(Shape shape)
	{
		if (shape.Gradient.LineGradientEnabled)
		{
			return shape.LineGradientStops != null;
		}
		return false;
	}

	internal static bool HasAnyLine(Shape shape)
	{
		return shape.LineFormat.Pattern != 0;
	}

	internal static bool IsFillGradientEnabled(Shape shape)
	{
		if (shape.Gradient.FillGradientEnabled)
		{
			return shape.FillGradientStops != null;
		}
		return false;
	}

	internal static bool HasAnyFill(Shape shape)
	{
		if (!IsFillGradientEnabled(shape))
		{
			return shape.FillFormat.FillPattern != 0;
		}
		return true;
	}

	internal static bool HasAnyPath(Shape shape)
	{
		GeometryList geometries = shape.Geometries;
		for (int i = 0; i < geometries.Count; i = checked(i + 1))
		{
			if (geometries[i] != null)
			{
				return true;
			}
		}
		return false;
	}

	private void GetVisibleAndFormatOverrides()
	{
		groupMode = Helper.GetGroupDisplayMode(shape);
		isVisible = groupMode != GroupDisplayModes.None;
		if (isVisible)
		{
			Page page = shape.Page as Page;
			SortedSet<int> sortedSet = null;
			if (page != null && page.Layers != null && page.Layers.Count > 0)
			{
				sortedSet = LayerHelper.GetLayerIndicesForShape(shape);
			}
			if (isVisible)
			{
				isVisible = Helper.IsVisible(shape, sortedSet, page);
			}
			if (isVisible && sortedSet != null)
			{
				formatLayer = LayerHelper.GetLayerForFilter(page, sortedSet, LayerHelper.LayerFilters.Format);
			}
		}
	}

	internal void ResetCacheParent()
	{
		((ShapeBuilder)nonTextGsb).RemoveFromGroup();
		GeneralGsb.Add((ShapeBuilder)(object)nonTextGsb, 0);
	}
}
