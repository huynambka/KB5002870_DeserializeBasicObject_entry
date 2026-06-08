using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class DeleteEntityValue : BaseValue
{
	[DataMember]
	public EntityType entityType { get; internal set; }

	[DataMember]
	public Guid entityGuid { get; internal set; }

	public override bool Simple => false;

	public DeleteEntityValue(EntityType entityType, Guid entityGuid)
	{
		this.entityType = entityType;
		this.entityGuid = entityGuid;
	}
}
