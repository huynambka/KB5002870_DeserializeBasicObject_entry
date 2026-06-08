using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class VectorDiagram : DiagramBase
{
	private string areaMaps;

	private RenderedPage outputPage;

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
	public RenderedPage OutputPage
	{
		get
		{
			return outputPage;
		}
		set
		{
			outputPage = value;
		}
	}
}
