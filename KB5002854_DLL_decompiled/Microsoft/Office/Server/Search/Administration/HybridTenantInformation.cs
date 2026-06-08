using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class HybridTenantInformation
{
	[DataMember]
	public long TaskId { get; set; }

	[DataMember]
	public List<RefeedTenantInformation> RefeedTenants { get; set; }

	public HybridTenantInformation()
	{
		TaskId = 0L;
		RefeedTenants = new List<RefeedTenantInformation>();
	}
}
