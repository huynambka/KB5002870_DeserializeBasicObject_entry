using System;

namespace Microsoft.Office.Web.Common;

public class ServiceFabricServiceInstance : ServiceInstance
{
	public Uri ServiceName { get; set; }

	public Guid PartitionId { get; set; }

	public string ServiceKind { get; set; }

	public long ReplicaId { get; set; }
}
