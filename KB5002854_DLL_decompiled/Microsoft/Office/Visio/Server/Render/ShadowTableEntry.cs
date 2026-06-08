using Microsoft.Office.Graphics;

namespace Microsoft.Office.Visio.Server.Render;

internal struct ShadowTableEntry
{
	private readonly ShadowType shadowType;

	private readonly double scaleX;

	private readonly double scaleY;

	private readonly double skewX;

	private readonly double skewY;

	private readonly OartRectAlignment artAlignment;

	private readonly Alignment gelAlignment;

	internal ShadowType ShadowType => shadowType;

	internal double ScaleX => scaleX;

	internal double ScaleY => scaleY;

	internal double SkewX => skewX;

	internal double SkewY => skewY;

	internal OartRectAlignment OartArtAlignment => artAlignment;

	internal Alignment GelAlignment => gelAlignment;

	internal ShadowTableEntry(ShadowType shadowType, double scaleX, double scaleY, double skewX, double skewY, OartRectAlignment artAlignment, Alignment gelAlignment)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		this.shadowType = shadowType;
		this.scaleX = scaleX;
		this.scaleY = scaleY;
		this.skewX = skewX;
		this.skewY = skewY;
		this.artAlignment = artAlignment;
		this.gelAlignment = gelAlignment;
	}
}
