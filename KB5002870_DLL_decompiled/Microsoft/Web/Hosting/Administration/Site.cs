using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Site
{
	[DataMember(IsRequired = false)]
	public string Name { get; set; }

	[DataMember(IsRequired = false)]
	public string State { get; set; }

	[DataMember(IsRequired = false)]
	public string[] HostNames { get; set; }

	[DataMember(IsRequired = false)]
	public string WebSpace { get; set; }

	[DataMember(IsRequired = false)]
	public Uri SelfLink { get; set; }

	[DataMember(IsRequired = false)]
	public string RepositorySiteName { get; set; }
}
