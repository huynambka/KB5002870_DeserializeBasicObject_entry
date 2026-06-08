namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSByteData
{
	private string name;

	private byte[] byteData;

	public string Name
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

	public byte[] GetByteData()
	{
		return byteData;
	}

	public void SetByteData(byte[] data)
	{
		byteData = data;
	}
}
