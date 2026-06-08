using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class MoteTaskValue : BaseValue
{
	[DataMember]
	public Guid taskGuid { get; internal set; }

	[DataMember]
	public bool fDemote { get; internal set; }

	public override bool Simple => false;

	public MoteTaskValue(Guid taskGuid, bool fDemote)
	{
		this.taskGuid = taskGuid;
		this.fDemote = fDemote;
	}
}
