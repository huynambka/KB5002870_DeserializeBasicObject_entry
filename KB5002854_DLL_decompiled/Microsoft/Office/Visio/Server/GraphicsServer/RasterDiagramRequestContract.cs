using System.Runtime.Serialization;
using System.ServiceModel;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class RasterDiagramRequestContract : BaseRequestContract
{
	private int resolution;

	private string fileGuid;

	private HighContrastSettings hcSettings;

	[DataMember]
	public int Resolution
	{
		get
		{
			return resolution;
		}
		set
		{
			resolution = value;
		}
	}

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

	[DataMember]
	public HighContrastSettings HcSettings
	{
		get
		{
			return hcSettings;
		}
		set
		{
			hcSettings = value;
		}
	}

	internal override void ValidateRequest()
	{
		base.ValidateRequest();
		if (Resolution > 2 || Resolution < 1)
		{
			throw new FaultException<VisioGraphicsServiceFault>(ErrorHandler.GenerateException(FaultCode.InvalidResolution));
		}
	}
}
