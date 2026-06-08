using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.EmailDigest;

internal class EmailDigestHandler
{
	private readonly SearchServiceApplication searchServiceApplication;

	internal EmailDigestHandler(SearchServiceApplication searchServiceApplication)
	{
		this.searchServiceApplication = searchServiceApplication;
		if (!EDRecipientsTableHelper.EmailDigestRecipientsTableExists(searchServiceApplication))
		{
			EDRecipientsTableHelper.CreateEmailDigestRecipientsTable(searchServiceApplication);
		}
		EDRecipientsTableHelper.CreateSprocRetrieveEmailDigestRecipients(searchServiceApplication);
		EDRecipientsTableHelper.CreateSprocUpdateEmailDigestSentTime(searchServiceApplication);
	}

	public List<string> GetEmailDigestRecipients(Guid? tenantId)
	{
		return EDRecipientsTableHelper.GetEmailDigestRecipients(searchServiceApplication, tenantId);
	}

	public void UpdateEmailDigestSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		EDRecipientsTableHelper.UpdateEmailDigestSentTime(searchServiceApplication, updatedPeople, tenantId);
	}
}
