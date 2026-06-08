namespace Microsoft.Office.Web.PeopleHandler;

public class GrantUserAccessResult
{
	public CheckUserAccessPerson Person { get; }

	public GrantUserAccessStatus Status { get; }

	public string Message { get; }

	public GrantUserAccessResult(CheckUserAccessPerson person, GrantUserAccessStatus status, string message)
	{
		Person = person;
		Status = status;
		Message = message;
	}
}
