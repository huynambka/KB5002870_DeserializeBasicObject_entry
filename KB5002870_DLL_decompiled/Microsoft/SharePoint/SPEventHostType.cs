using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPEventHostType
{
	Invalid = -1,
	Site,
	Web,
	List,
	ListItem,
	ContentType,
	Workflow,
	Feature,
	WorkflowList
}
