using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class RasterDiagram : DiagramBase
{
	private string areaMaps;

	private byte[] image;

	private string shapeInfo;

	[DataMember]
	public string AreaMaps
	{
		get
		{
			return areaMaps;
		}
		set
		{
			areaMaps = value;
		}
	}

	[DataMember]
	public byte[] Image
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

	[DataMember]
	public string ShapeInfo
	{
		get
		{
			return shapeInfo;
		}
		set
		{
			shapeInfo = value;
		}
	}
}
