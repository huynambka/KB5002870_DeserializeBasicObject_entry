using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.EmailDigest;

internal class ViralNotificationHandler
{
	private readonly SearchServiceApplication searchServiceApplication;

	internal ViralNotificationHandler(SearchServiceApplication searchServiceApplication)
	{
		this.searchServiceApplication = searchServiceApplication;
		if (!ViralNotificationTableHelper.ViralNotificationRecipientsTableExists(searchServiceApplication))
		{
			ViralNotificationTableHelper.CreateViralNotificationRecipientsTable(searchServiceApplication);
		}
		ViralNotificationTableHelper.CreateSprocRetrieveViralNotificationRecipients(searchServiceApplication);
		ViralNotificationTableHelper.CreateSprocUpdateViralNotificationSentTime(searchServiceApplication);
	}

	internal void UpdateViralNotificationSentTime(List<string> updatedPeople, Guid? tenantId)
	{
		ViralNotificationTableHelper.UpdateViralNotificationSentTime(searchServiceApplication, updatedPeople, tenantId);
	}

	internal List<ViralNotificationRecipient> GetViralNotificationRecipients(Guid? tenantId)
	{
		return ViralNotificationTableHelper.GetViralNotificationRecipients(searchServiceApplication, tenantId);
	}
}
