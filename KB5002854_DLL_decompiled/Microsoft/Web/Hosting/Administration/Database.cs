using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Database
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Password { get; set; }

	[DataMember]
	public string ConnectionString { get; set; }
}
