using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class ProjectData
{
	[DataMember]
	public ICollection<ProjectTableData> data { get; internal set; }

	[DataMember]
	public uint currentChangeNumber { get; internal set; }
}
