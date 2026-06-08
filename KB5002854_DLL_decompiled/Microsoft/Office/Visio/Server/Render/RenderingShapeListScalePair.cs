using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Render;

internal struct RenderingShapeListScalePair
{
	public List<RenderingShape> RenderingShapeList { get; set; }

	public float DrawingScale { get; set; }
}
