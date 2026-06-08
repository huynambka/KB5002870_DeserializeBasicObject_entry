using System.ComponentModel;

namespace Microsoft.Office.Web.PeopleHandler;

[DefaultValue(CheckUserAccessStatus.UnrecognizedStatus)]
public enum CheckUserAccessStatus
{
	Success,
	UserDoesNotExist,
	UnrecognizedStatus
}
