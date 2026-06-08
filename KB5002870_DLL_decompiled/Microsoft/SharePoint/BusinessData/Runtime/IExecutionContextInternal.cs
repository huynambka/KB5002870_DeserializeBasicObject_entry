using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal interface IExecutionContextInternal
{
	bool PreventNextExecution { get; set; }

	IMethodInstance FollowingMethodInstance { get; set; }
}
