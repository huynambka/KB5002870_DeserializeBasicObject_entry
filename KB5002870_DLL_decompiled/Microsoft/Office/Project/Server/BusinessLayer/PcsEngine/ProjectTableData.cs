using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class ProjectTableData
{
	[DataMember]
	public PCSTableType tableType { get; internal set; }

	[DataMember]
	public ICollection<int> pids { get; internal set; }

	[DataMember]
	public ICollection<EntityData> data { get; internal set; }
}
