using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CreateAssignmentValue : BaseValue
{
	[DataMember]
	public Guid assnGuid { get; internal set; }

	[DataMember]
	public Guid taskGuid { get; internal set; }

	[DataMember]
	public Guid resGuid { get; internal set; }

	public override bool Simple => false;

	public CreateAssignmentValue(Guid assnGuid, Guid taskGuid, Guid resGuid)
	{
		this.assnGuid = assnGuid;
		this.taskGuid = taskGuid;
		this.resGuid = resGuid;
	}
}
