using Microsoft.Office.Graphics;

namespace Microsoft.Office.Visio.Server.Render;

internal class RenderingCacheEntry : RObject
{
	private RenderingShape renderingShape;

	private int referenceCount;

	private int bitmapEnabledCacheEntryId;

	internal RenderingShape RenderingShape
	{
		get
		{
			return renderingShape;
		}
		set
		{
			renderingShape = value;
		}
	}

	internal int ReferenceCount
	{
		get
		{
			return referenceCount;
		}
		set
		{
			referenceCount = value;
		}
	}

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

	internal RenderingCacheEntry(RenderingShape renShape)
	{
		renderingShape = renShape;
		referenceCount = 1;
		bitmapEnabledCacheEntryId = -1;
	}

	internal void IncrementReferenceCount()
	{
		checked
		{
			referenceCount++;
		}
	}

	internal void CopyDataTo(RenderingShape renShape)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		RenderingShape renderingShape = this.renderingShape;
		renShape.NonTextGsb = renderingShape.NonTextGsb;
		renShape.BitmapEnabledCacheEntryId = renderingShape.BitmapEnabledCacheEntryId;
		renShape.EffectsDistanceFromGround = renderingShape.EffectsDistanceFromGround;
		renShape.LineOnlySimpleShape = renderingShape.LineOnlySimpleShape;
		renShape.PathBounds = renderingShape.PathBounds;
		renShape.PathBoundsNoEffects = renderingShape.PathBoundsNoEffects;
		renShape.ForeignObjectBounds = renderingShape.ForeignObjectBounds;
		renShape.ForeignObjectBoundsNoEffects = renderingShape.ForeignObjectBoundsNoEffects;
	}

	internal bool EnableBitmapCaching()
	{
		if (renderingShape == null)
		{
			return false;
		}
		GroupShapeBuilder nonTextGsb = RenderingShape.NonTextGsb;
		if (nonTextGsb != null)
		{
			((ShapeBuilder)nonTextGsb).CacheEnabled = true;
			return true;
		}
		return false;
	}

	internal void DisableBitmapCaching()
	{
		if (renderingShape != null && renderingShape.NonTextGsb != null)
		{
			GroupShapeBuilder nonTextGsb = renderingShape.NonTextGsb;
			((ShapeBuilder)nonTextGsb).CacheEnabled = false;
			((ShapeBuilder)nonTextGsb).DestroyCache();
		}
	}
}
