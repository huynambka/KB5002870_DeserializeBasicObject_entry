using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsData
{
	[DataMember(IsRequired = true)]
	public Guid CorrelationId { get; set; }

	[DataMember(IsRequired = false)]
	public long ScopeId { get; set; }

	[DataMember(IsRequired = false)]
	public DiagnosticsDataCategories Flag { get; set; }

	[DataMember(IsRequired = true)]
	public string Name { get; set; }

	[DataMember(IsRequired = true)]
	public object Value { get; set; }

	[DataMember(IsRequired = false)]
	public DateTime TimeStampUtc { get; set; }

	[DataMember(IsRequired = false)]
	public DateTime PutTimeUtc { get; set; }
}
