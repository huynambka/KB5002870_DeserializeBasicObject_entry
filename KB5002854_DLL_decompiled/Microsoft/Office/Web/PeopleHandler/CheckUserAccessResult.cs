namespace Microsoft.Office.Web.PeopleHandler;

public class CheckUserAccessResult
{
	public CheckUserAccessPerson Person { get; }

	public CheckUserAccessStatus Status { get; }

	public string Message { get; }

	public bool UserCanRead { get; }

	public bool UserCanWrite { get; }

	public bool UserCanReview { get; }

	public CheckUserAccessResult(CheckUserAccessPerson person, CheckUserAccessStatus status, string message, bool userCanRead, bool userCanWrite, bool userCanReview)
	{
		Person = person;
		Status = status;
		Message = message;
		UserCanRead = userCanRead;
		UserCanWrite = userCanWrite;
		UserCanReview = userCanReview;
	}
}
