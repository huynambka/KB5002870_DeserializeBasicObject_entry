using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMonitoredScopeData
{
	public DateTime PutTimeUtc { get; set; }

	[DataMember(IsRequired = true)]
	public Guid CorrelationId { get; set; }

	[DataMember(IsRequired = false)]
	public long Id { get; set; }

	[DataMember(IsRequired = false)]
	public long ParentId { get; set; }

	[DataMember(IsRequired = true)]
	public string Name { get; set; }

	[DataMember(IsRequired = false)]
	public string Machine { get; set; }

	[DataMember(IsRequired = true)]
	public DateTime StartTimeUtc { get; set; }

	[DataMember(IsRequired = true)]
	public DateTime EndTimeUtc { get; set; }

	[DataMember(IsRequired = false)]
	public DiagnosticsDataCategories AvailableDataCategory { get; set; }

	[DataMember(IsRequired = false)]
	public List<SPDiagnosticsData> DiagnosticsData { get; set; }

	[DataMember(IsRequired = false)]
	public List<SPMonitoredScopeData> Children { get; set; }
}
