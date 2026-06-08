using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ULSLogEntry
{
	[DataMember]
	public DateTime Timestamp { get; set; }

	[DataMember]
	public string Process { get; set; }

	[DataMember]
	public uint ThreadID { get; set; }

	[DataMember]
	public string Area { get; set; }

	[DataMember]
	public string Category { get; set; }

	[DataMember]
	public string EventID { get; set; }

	[DataMember]
	public string Level { get; set; }

	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public Guid Correlation { get; set; }
}
