using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class RenderedPage
{
	private string shapeInfo;

	private string xaml;

	private DiagramResource[] resources;

	private int width;

	private int height;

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

	[DataMember]
	public string Xaml
	{
		get
		{
			return xaml;
		}
		set
		{
			xaml = value;
		}
	}

	[DataMember]
	public DiagramResource[] Resources
	{
		get
		{
			return resources;
		}
		set
		{
			resources = value;
		}
	}

	public bool HasResources => resources.Length > 0;

	internal int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	internal int Height
	{
		get
		{
			return height;
		}
		set
		{
			height = value;
		}
	}
}
