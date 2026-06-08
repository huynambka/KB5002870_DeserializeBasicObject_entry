using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class TaskLeafDescendantsInfo
{
	[DataMember]
	public Guid taskUid { get; internal set; }

	[DataMember]
	public uint leafDescendantsCount { get; internal set; }
}
