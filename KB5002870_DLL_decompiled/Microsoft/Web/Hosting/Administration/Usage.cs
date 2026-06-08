using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Usage
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Unit { get; set; }

	[DataMember]
	public long CurrentValue { get; set; }

	[DataMember]
	public long Limit { get; set; }

	[DataMember]
	public DateTime NextResetTime { get; set; }
}
