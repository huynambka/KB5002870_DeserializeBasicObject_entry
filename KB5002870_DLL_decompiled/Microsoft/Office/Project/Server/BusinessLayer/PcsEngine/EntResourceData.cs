using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class EntResourceData
{
	[DataMember]
	public ICollection<byte> data { get; internal set; }

	[DataMember]
	public string revDataset { get; internal set; }

	[DataMember]
	public ICollection<Guid> projGuidsNoPermission { get; internal set; }

	[DataMember]
	public ICollection<Guid> resGuidsRolledOver { get; internal set; }
}
