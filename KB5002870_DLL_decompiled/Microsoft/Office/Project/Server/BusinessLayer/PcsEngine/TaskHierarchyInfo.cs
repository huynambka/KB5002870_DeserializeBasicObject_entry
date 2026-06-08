using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class TaskHierarchyInfo
{
	[DataMember]
	public ICollection<Guid> TaskUids { get; internal set; }

	[DataMember]
	public ICollection<int> OutlineLevels { get; internal set; }

	[DataMember]
	public Guid StatusManager { get; internal set; }

	public TaskHierarchyInfo(IEnumerable<Guid> taskUids, IEnumerable<int> outlineLevels, Guid statusManager)
	{
		TaskUids = new List<Guid>(taskUids);
		OutlineLevels = new List<int>(outlineLevels);
		StatusManager = statusManager;
	}
}
