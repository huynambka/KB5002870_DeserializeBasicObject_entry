using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class ServiceHealthResult
{
	[DataMember]
	public bool IsHealthy { get; private set; }

	[DataMember]
	public string Message { get; private set; }

	public ServiceHealthResult(bool healthy, string msg)
	{
		IsHealthy = healthy;
		Message = msg;
	}
}
