using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
internal enum SPFieldIndexStatus
{
	None,
	Indexed,
	Enabling,
	Disabling
}
