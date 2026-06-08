using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class VectorDiagramRequestContract : BaseRequestContract
{
	private string fileGuid;

	[DataMember]
	public string FileGuid
	{
		get
		{
			return fileGuid;
		}
		set
		{
			fileGuid = value;
		}
	}
}
