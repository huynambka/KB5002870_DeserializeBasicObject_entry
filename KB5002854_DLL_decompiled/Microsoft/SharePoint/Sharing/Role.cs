using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "303C5101-90D6-4CD0-A49B-CE0F71A45D69")]
public enum Role
{
	None,
	View,
	Edit,
	Owner,
	LimitedView,
	LimitedEdit,
	Review,
	RestrictedView
}
