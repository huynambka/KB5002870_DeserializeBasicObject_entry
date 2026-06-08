using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CustomFieldMappingEntry
{
	[DataMember]
	public Guid cfUid { get; internal set; }

	[DataMember]
	public uint cfPid { get; internal set; }
}
