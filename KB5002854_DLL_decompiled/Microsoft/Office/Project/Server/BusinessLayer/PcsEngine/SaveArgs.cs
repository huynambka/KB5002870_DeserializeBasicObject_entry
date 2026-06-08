using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class SaveArgs
{
	[DataMember]
	public Guid jobGuid { get; internal set; }

	[DataMember]
	public string version { get; internal set; }

	[DataMember]
	public int chunkSize { get; internal set; }
}
