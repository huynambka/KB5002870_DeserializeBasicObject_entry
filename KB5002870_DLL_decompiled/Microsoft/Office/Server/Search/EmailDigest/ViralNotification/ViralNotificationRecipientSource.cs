using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

internal class ViralNotificationRecipientSource
{
	private const string ULSPrefix = "ViralNotificationRecipientSource::";

	private SearchServiceApplicationProxy proxy;

	private readonly Guid? siteSubscriptionGuid;

	private readonly SPServiceContext serviceContext;

	public ViralNotificationRecipientSource(SearchServiceApplicationProxy proxy, Guid siteSubscriptionGuid, SPServiceContext serviceContext)
	{
		this.serviceContext = serviceContext;
		this.proxy = proxy;
		this.siteSubscriptionGuid = siteSubscriptionGuid;
	}

	public List<ViralNotificationRecipient> GetViralNotificationRecipients()
	{
		return proxy.GetViralNotificationRecipients(siteSubscriptionGuid);
	}

	public void UpdateViralNotificationSentTime(List<string> people)
	{
		ULS.SendTraceTag(7644307u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationRecipientSource::Number of recipients to update: {0}", people.Count);
		if (people.Count > 0)
		{
			proxy.UpdateViralNotificationSentTime(people, siteSubscriptionGuid);
		}
	}

	public string GetCurrentUserHostUrl(string currentUserEmailAddress)
	{
		return CommonUtils.GetCurrentUserHostUrl(currentUserEmailAddress, serviceContext);
	}
}
