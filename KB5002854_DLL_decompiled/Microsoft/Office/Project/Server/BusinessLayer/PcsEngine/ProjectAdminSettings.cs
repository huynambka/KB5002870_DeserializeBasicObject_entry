using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class ProjectAdminSettings
{
	[DataMember]
	public bool protectedActuals { get; internal set; }

	[DataMember]
	public bool canSaveUnprotectedBaseline { get; internal set; }

	[DataMember]
	public bool inVisibilityModeSync { get; internal set; }

	[DataMember]
	public bool inStatusApprovalsOrPreview { get; internal set; }
}
