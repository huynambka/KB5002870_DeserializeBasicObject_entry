using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class DiagramResource
{
	private string name;

	private byte[] byteData;

	[DataMember]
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

	[DataMember]
	public byte[] ByteData
	{
		get
		{
			return byteData;
		}
		set
		{
			byteData = value;
		}
	}
}
