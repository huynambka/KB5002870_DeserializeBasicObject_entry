namespace Microsoft.Office.Visio.Server.Model;

internal struct MetaFileInfo
{
	private short mapMode;

	private double extensionX;

	private double extensionY;

	public short MapMode
	{
		get
		{
			return mapMode;
		}
		set
		{
			mapMode = value;
		}
	}

	public double XExtension
	{
		get
		{
			return extensionX;
		}
		set
		{
			extensionX = value;
		}
	}

	public double YExtension
	{
		get
		{
			return extensionY;
		}
		set
		{
			extensionY = value;
		}
	}
}
