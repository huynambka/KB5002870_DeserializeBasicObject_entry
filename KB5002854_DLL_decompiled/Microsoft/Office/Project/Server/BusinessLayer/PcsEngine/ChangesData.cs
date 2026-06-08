using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(BaseChange))]
[KnownType(typeof(CustomFieldDescription))]
[KnownType(typeof(LookupTableDescription))]
public class ChangesData
{
	[DataMember]
	public ICollection<CustomFieldDescription> cfDescs { get; internal set; }

	[DataMember]
	public ICollection<LookupTableDescription> ltDescs { get; internal set; }

	[DataMember]
	public ICollection<BaseChange> changes { get; internal set; }
}
