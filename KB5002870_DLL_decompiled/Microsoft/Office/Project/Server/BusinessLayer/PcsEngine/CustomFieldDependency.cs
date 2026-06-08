using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CustomFieldDependency
{
	[DataMember]
	public uint customFieldPid { get; internal set; }

	[DataMember]
	public ICollection<uint> dependencies { get; internal set; }
}
