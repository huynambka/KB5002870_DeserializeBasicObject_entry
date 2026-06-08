using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class AssignedResource
{
	[DataMember]
	public string name { get; internal set; }

	[DataMember]
	public double units { get; internal set; }

	[DataMember]
	public ResourceType type { get; internal set; }

	[DataMember]
	public string matLabel { get; internal set; }

	[DataMember]
	public int rateScale { get; internal set; }

	[DataMember]
	public double cost { get; internal set; }

	[DataMember]
	public bool isBudget { get; internal set; }

	[DataMember]
	public AssnUpdateType updateType { get; internal set; }

	[DataMember]
	public Guid assnGuid { get; internal set; }

	[DataMember]
	public Guid rscGuid { get; internal set; }

	public AssignedResource(AssnUpdateType updateType, Guid assnGuid, Guid rscGuid)
	{
		this.updateType = updateType;
		this.assnGuid = assnGuid;
		this.rscGuid = rscGuid;
	}
}
