using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class TaskChildren
{
	[DataMember]
	public Guid taskUid { get; internal set; }

	[DataMember]
	public ICollection<Guid> childrenList { get; internal set; }
}
