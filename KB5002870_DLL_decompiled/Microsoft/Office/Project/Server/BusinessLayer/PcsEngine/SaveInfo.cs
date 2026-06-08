using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class SaveInfo
{
	[DataMember]
	public Guid projectGuid { get; internal set; }

	[DataMember]
	public string version { get; internal set; }

	[DataMember]
	public bool lastSaveSucceeded { get; internal set; }

	[DataMember]
	public bool isNewProject { get; internal set; }

	[DataMember]
	public bool isOverwrite { get; internal set; }
}
