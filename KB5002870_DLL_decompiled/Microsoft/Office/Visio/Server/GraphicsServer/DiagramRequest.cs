namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DiagramRequest : BaseRequestContract
{
	private RenderingFormat outputRenderingFormat;

	private int resolution;

	private int zoomlevel;

	private bool isSharePointLocation;

	private bool staticPage;

	private HighContrastSettings hcSetting;

	public bool IsStaticPage
	{
		get
		{
			return staticPage;
		}
		set
		{
			staticPage = value;
		}
	}

	internal RenderingFormat OutputRenderingFormat
	{
		get
		{
			return outputRenderingFormat;
		}
		set
		{
			outputRenderingFormat = value;
		}
	}

	internal int Resolution
	{
		get
		{
			return resolution;
		}
		set
		{
			resolution = value;
		}
	}

	internal int ZoomLevel
	{
		get
		{
			return zoomlevel;
		}
		set
		{
			zoomlevel = value;
		}
	}

	internal bool IsSharePointLocation
	{
		get
		{
			return isSharePointLocation;
		}
		set
		{
			isSharePointLocation = value;
		}
	}

	internal HighContrastSettings HcSettings
	{
		get
		{
			return hcSetting;
		}
		set
		{
			hcSetting = value;
		}
	}
}
