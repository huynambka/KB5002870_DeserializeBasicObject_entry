using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CustomFieldDescription
{
	[DataMember]
	public Guid customFieldUid { get; internal set; }

	[DataMember]
	public uint customFieldPid { get; internal set; }

	[DataMember]
	public string formula { get; internal set; }

	[DataMember]
	public RollupType rollupType { get; internal set; }

	[DataMember]
	public short fieldType { get; internal set; }

	[DataMember]
	public EntityType entityType { get; internal set; }

	[DataMember]
	public Guid lookupTableUid { get; internal set; }

	[DataMember]
	public bool isMultiValued { get; internal set; }

	[DataMember]
	public bool usesCalendars { get; internal set; }

	[DataMember]
	public int modRevCounter { get; internal set; }

	[DataMember(Order = 0)]
	public bool computeOnLoad { get; internal set; }
}
