namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class DataGraphicDef
{
	private string defID;

	private string defShapeID;

	internal string DefID
	{
		get
		{
			return defID;
		}
		set
		{
			defID = value;
		}
	}

	internal string DefShapeID
	{
		get
		{
			return defShapeID;
		}
		set
		{
			defShapeID = value;
		}
	}
}
