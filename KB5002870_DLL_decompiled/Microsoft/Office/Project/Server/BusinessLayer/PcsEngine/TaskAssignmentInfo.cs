using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class TaskAssignmentInfo
{
	[DataMember]
	public Guid taskUid { get; internal set; }

	[DataMember]
	public bool anyActuals { get; internal set; }

	[DataMember]
	public ICollection<Guid> assnUids { get; internal set; }

	[DataMember]
	public ICollection<Guid> resUids { get; internal set; }
}
