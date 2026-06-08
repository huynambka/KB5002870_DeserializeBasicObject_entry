using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Packaging;

[DataContract]
internal class SPTargetWebAppDeploymentGroupTaskData : SPAppDeploymentGroupTaskData
{
	[DataMember]
	private bool isClientSideSolution;

	internal bool IsClientSideSolution
	{
		get
		{
			return isClientSideSolution;
		}
		set
		{
			isClientSideSolution = value;
		}
	}
}
