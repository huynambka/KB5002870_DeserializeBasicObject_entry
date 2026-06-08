using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

[DataContract]
internal class AssignmentUpdateInfo
{
	[DataMember]
	public Guid ResUid { get; set; }

	[DataMember]
	public Guid TaskUid { get; set; }
}
