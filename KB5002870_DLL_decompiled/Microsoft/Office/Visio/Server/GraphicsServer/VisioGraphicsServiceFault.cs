using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class VisioGraphicsServiceFault
{
	private FaultCode error;

	private int flags;

	private string details;

	[DataMember]
	public FaultCode Error
	{
		get
		{
			return error;
		}
		set
		{
			error = value;
		}
	}

	[DataMember]
	public int Flags
	{
		get
		{
			return flags;
		}
		set
		{
			flags = value;
		}
	}

	[DataMember]
	public string Details
	{
		get
		{
			return details;
		}
		set
		{
			details = value;
		}
	}
}
