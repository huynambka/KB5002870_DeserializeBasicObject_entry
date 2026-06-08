using System;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class ServiceInstance
{
	public string MachineName { get; set; }

	public string MachineId { get; set; }

	public string MachineFunction { get; set; }

	public OfficeServiceType ServiceType { get; set; }

	public Uri ServiceUri { get; set; }

	public Guid SqmMid { get; set; }

	public Guid SqmUid { get; set; }

	public string Cluster { get; set; }

	public uint ScaleUnit { get; set; }

	public bool IsInCluster(string cluster)
	{
		return cluster.Equals(Cluster, StringComparison.OrdinalIgnoreCase);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		OfficeServiceType serviceType = ServiceType;
		stringBuilder.AppendFormat("ServiceType: {0}\n", (serviceType != null) ? serviceType.Name : null);
		stringBuilder.AppendFormat("ServiceUri: {0}\n", ServiceUri?.AbsolutePath);
		stringBuilder.AppendFormat("MachineName: {0}\n", MachineName);
		stringBuilder.AppendFormat("MachineId: {0}\n", MachineId);
		stringBuilder.AppendFormat("MachineFunction: {0}\n", MachineFunction);
		stringBuilder.AppendFormat("SqmMid: {0}\n", SqmMid);
		stringBuilder.AppendFormat("SqmUid: {0}\n", SqmUid);
		stringBuilder.AppendFormat("Cluster: {0}\n", Cluster);
		stringBuilder.AppendFormat("ScaleUnit: {0}\n", ScaleUnit);
		return stringBuilder.ToString();
	}
}
