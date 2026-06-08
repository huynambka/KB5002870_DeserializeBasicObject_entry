using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(BatchDataChange))]
[KnownType(typeof(CreateChange))]
[KnownType(typeof(CreateChange))]
[KnownType(typeof(DeleteChange))]
[KnownType(typeof(OperationChange))]
[KnownType(typeof(SingleDataChange))]
public class BaseChange
{
	[DataMember]
	public Guid row { get; internal set; }

	[DataMember]
	public EntityType entityType { get; internal set; }
}
