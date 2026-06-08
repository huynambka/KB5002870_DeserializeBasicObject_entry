using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(BooleanValue))]
[KnownType(typeof(DoubleValue))]
[KnownType(typeof(LongValue))]
[KnownType(typeof(StringValue))]
public class LookupTableDescription
{
	[DataMember]
	public uint lookupTablePid { get; internal set; }

	[DataMember]
	public ICollection<Guid> itemUids { get; internal set; }

	[DataMember]
	public ICollection<BaseValue> itemValues { get; internal set; }
}
