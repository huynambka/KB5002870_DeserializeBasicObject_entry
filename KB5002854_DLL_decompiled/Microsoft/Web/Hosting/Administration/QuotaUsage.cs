using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract]
public class QuotaUsage
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Units { get; set; }

	[DataMember]
	public long CurrentValue { get; set; }

	[DataMember]
	public long Limit { get; set; }

	[DataMember]
	public DateTime NextResetTime { get; set; }
}
