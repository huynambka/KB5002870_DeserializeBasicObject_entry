using System.IO;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class SbRasterPng : RObject
{
	private MemoryStream png;

	private ZoomScale zoomScale;

	public MemoryStream Png => png;

	public ZoomScale ZoomScale => zoomScale;

	internal SbRasterPng(ZoomScale zoomScale, MemoryStream png)
	{
		this.zoomScale = zoomScale;
		this.png = png;
	}
}
