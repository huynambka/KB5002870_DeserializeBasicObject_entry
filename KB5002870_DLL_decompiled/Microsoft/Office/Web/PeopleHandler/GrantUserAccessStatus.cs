using System.ComponentModel;

namespace Microsoft.Office.Web.PeopleHandler;

[DefaultValue(GrantUserAccessStatus.UnrecognizedStatus)]
public enum GrantUserAccessStatus
{
	Success,
	CannotGrantPermission,
	UserDoesNotExist,
	UnrecognizedStatus
}
