using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CreateTaskValue : BaseValue
{
	[DataMember]
	public Guid newTaskGuid { get; internal set; }

	[DataMember]
	public Guid taskAfterGuid { get; internal set; }

	[DataMember]
	public int outlineLevel { get; internal set; }

	[DataMember]
	public Guid managerUid { get; internal set; }

	public override bool Simple => false;

	public CreateTaskValue(Guid newTaskGuid, Guid taskAfterGuid, int outlineLevel, Guid managerUid)
	{
		this.newTaskGuid = newTaskGuid;
		this.taskAfterGuid = taskAfterGuid;
		this.outlineLevel = outlineLevel;
		this.managerUid = managerUid;
	}
}
