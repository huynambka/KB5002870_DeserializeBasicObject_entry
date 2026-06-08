namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class IconSetRule
{
	private string name;

	private string formula;

	private string image;

	internal string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	internal string Formula
	{
		get
		{
			return formula;
		}
		set
		{
			formula = value;
		}
	}

	internal string Image
	{
		get
		{
			return image;
		}
		set
		{
			image = value;
		}
	}
}
