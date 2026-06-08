namespace Microsoft.Office.Server.Search.Query.Ims.Http;

public interface ISearchChallengeProvider
{
	string GetChallenge(string realm);
}
