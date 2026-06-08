namespace Microsoft.Office.Server.Search.ContentProcessing;

public interface IThrottlingManager
{
	void CheckThrottle();

	void RecordThrottle(string retryAfter);

	void RecordUnavailable(string retryAfter);

	void RecordSuccessful();
}
