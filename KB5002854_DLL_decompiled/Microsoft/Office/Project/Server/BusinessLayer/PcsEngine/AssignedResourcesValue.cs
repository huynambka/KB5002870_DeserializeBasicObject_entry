using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class AssignedResourcesValue : BaseValue
{
	[DataMember]
	public ICollection<AssignedResource> data { get; internal set; }

	public override bool Simple => false;
}
