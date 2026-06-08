using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.Classification;

[DataContract]
public class TenantClassificationConfiguration
{
	[DataMember]
	public Guid TenantId { get; set; }

	[DataMember]
	public Guid SiteSubscriptionId { get; set; }

	[DataMember]
	public bool SaveContext { get; set; }

	[DataMember]
	public DateTime LastUpdateTime { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TenantClassificationConfiguration [TenantId={0}, SiteSubscriptionId={1}, SaveContext={2}, LastUpdateTime={3}]", TenantId, SiteSubscriptionId, SaveContext, LastUpdateTime.ToString("o", CultureInfo.InvariantCulture));
	}
}
