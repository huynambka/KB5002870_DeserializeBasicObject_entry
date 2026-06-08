using System.Collections.Generic;
using System.Drawing.Drawing2D;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class Page
{
	private string pageName;

	private Matrix viewTransform;

	private Matrix viewTransformInverse;

	private SortedDictionary<string, ShapeDataGraphic> shapeDataGraphics;

	public string PageName
	{
		get
		{
			return pageName;
		}
		set
		{
			pageName = value;
		}
	}

	public Matrix ViewTransform
	{
		get
		{
			return viewTransform;
		}
		set
		{
			viewTransform = value;
			viewTransformInverse = viewTransform.Clone();
			viewTransformInverse.Invert();
		}
	}

	public Matrix ViewTransformInverse => viewTransformInverse;

	public SortedDictionary<string, ShapeDataGraphic> ShapeDataGraphics => shapeDataGraphics;

	public Page()
	{
		shapeDataGraphics = new SortedDictionary<string, ShapeDataGraphic>();
	}
}
