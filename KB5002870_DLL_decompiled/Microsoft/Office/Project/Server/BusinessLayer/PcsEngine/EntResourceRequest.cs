using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class EntResourceRequest
{
	[DataMember]
	public Guid projGuid { get; internal set; }

	[DataMember]
	public short dataFormatVersion { get; internal set; }

	[DataMember]
	public Guid sessionGuid { get; internal set; }

	[DataMember]
	public string sessionDescr { get; internal set; }

	[DataMember]
	public bool isDataCompressed { get; internal set; }

	[DataMember]
	public int flags { get; internal set; }

	[DataMember]
	public string revisionsDataset { get; internal set; }
}
