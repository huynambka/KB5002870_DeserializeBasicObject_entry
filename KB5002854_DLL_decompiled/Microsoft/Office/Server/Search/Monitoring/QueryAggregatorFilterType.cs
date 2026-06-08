using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract]
public enum QueryAggregatorFilterType
{
	TenantId,
	ApplicationType,
	ResultPageUrl,
	ImsFlow,
	CustomTags,
	Constellation
}
