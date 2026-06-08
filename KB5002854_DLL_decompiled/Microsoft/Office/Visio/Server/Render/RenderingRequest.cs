namespace Microsoft.Office.Visio.Server.Render;

public class RenderingRequest
{
	private string pageName;

	private ZoomScale zoomScale;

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

	public ZoomScale ZoomScale
	{
		get
		{
			return zoomScale;
		}
		set
		{
			zoomScale = value;
		}
	}
}
