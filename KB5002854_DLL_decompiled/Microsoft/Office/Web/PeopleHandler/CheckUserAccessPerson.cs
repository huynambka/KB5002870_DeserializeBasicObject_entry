namespace Microsoft.Office.Web.PeopleHandler;

public class CheckUserAccessPerson
{
	public string Id { get; }

	public string Provider { get; }

	public CheckUserAccessPerson(string id, string provider)
	{
		Id = id;
		Provider = provider;
	}
}
