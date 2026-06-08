namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PageSettings
{
	private double viewScale;

	private Point viewCenter;

	public double ViewScale
	{
		get
		{
			return viewScale;
		}
		set
		{
			viewScale = value;
		}
	}

	public Point ViewCenter
	{
		get
		{
			return viewCenter;
		}
		set
		{
			viewCenter = value;
		}
	}

	internal PageSettings()
	{
	}
}
