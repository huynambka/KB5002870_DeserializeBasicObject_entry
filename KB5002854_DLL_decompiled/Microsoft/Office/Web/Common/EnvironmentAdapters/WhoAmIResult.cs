namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class WhoAmIResult
{
	public string Name;

	public string Login;

	public string SipAddress;

	public string EmailAddress;

	public bool IsAnonymous;

	public WhoAmIResult()
	{
	}

	public WhoAmIResult(string name, string login, string emailAddress, string sipAddress, bool isAnonymous)
	{
		Name = name;
		Login = login;
		EmailAddress = emailAddress;
		SipAddress = sipAddress;
		IsAnonymous = isAnonymous;
	}

	public static WhoAmIResult FromBaseDocument(BaseDocument baseDoc)
	{
		Log.ShipAssertTag(6407379u, (LogCategory)699, !baseDoc.SupportsCobalt, "Creating a WhoAmIResult from a cobalt supported BaseDocument directly. We should call the GetWhoAmI() request for cobalt backed base documents.");
		return new WhoAmIResult(baseDoc.BestGuessUserFriendlyName, baseDoc.BestGuessUserId, string.Empty, string.Empty, isAnonymous: false);
	}
}
