using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal interface IPeopleDataSource
{
	List<EmailDigestPerson> GetEmailDigestRecipients();

	void UpdateEmailDigestSentTime(List<EmailDigestPerson> people);

	string GetCurrentUserHostUrl(string currentUserEmailAddress);
}
