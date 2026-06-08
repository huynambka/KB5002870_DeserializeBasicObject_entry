using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebControls;

[SubsetCallableType]
public enum SPDataSourceMode
{
	List,
	ListOfLists,
	CrossList,
	Webs,
	ListItem
}
