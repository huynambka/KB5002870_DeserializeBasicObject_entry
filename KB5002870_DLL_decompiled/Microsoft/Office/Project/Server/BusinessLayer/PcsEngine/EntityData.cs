using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(AssignedResourcesValue))]
[KnownType(typeof(BooleanValue))]
[KnownType(typeof(DateValue))]
[KnownType(typeof(DoubleValue))]
[KnownType(typeof(DurationValue))]
[KnownType(typeof(GuidValue))]
[KnownType(typeof(LinkValue))]
[KnownType(typeof(LongValue))]
[KnownType(typeof(LookUpTableValue))]
[KnownType(typeof(StringValue))]
public class EntityData
{
	[DataMember]
	public Guid row { get; internal set; }

	[DataMember]
	public EntityType entityType { get; internal set; }

	[DataMember]
	public ICollection<BaseValue> values { get; internal set; }

	public override string ToString()
	{
		return $"EntityData for {row} - values : {((values != null) ? values.Count : 0)}";
	}
}
