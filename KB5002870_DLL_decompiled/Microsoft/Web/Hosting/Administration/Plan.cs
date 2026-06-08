using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Plan
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Description { get; set; }
}
