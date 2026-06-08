using Microsoft.Office.Graphics;

namespace Microsoft.Office.Visio.Server.Render;

internal interface IRenderingObserver
{
	void OnShapeBegin(ShapeInfo shape);

	void OnShapeComplete();

	void OnPageComplete(Rect pageRenderFrameBounds, float drawingScale);
}
