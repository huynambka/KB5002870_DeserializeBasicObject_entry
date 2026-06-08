using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class SiteRepositoryDev
{
	[DataMember(IsRequired = false)]
	public string WebRootSubPath { get; set; }

	[DataMember(IsRequired = false)]
	public Uri SiteUri { get; set; }
}
