using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class ErrorEntity
{
	[DataMember]
	public string Code { get; set; }

	[DataMember]
	public string Message { get; set; }
}
