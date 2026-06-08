using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class PeopleSearchExecutor : EmailDigestSearchExecutorBase, IPeopleDataSource
{
	private const string ULSPrefix = "PeopleSearchExecutor::";

	private readonly SPServiceContext serviceContext;

	public PeopleSearchExecutor(SearchServiceApplicationProxy proxy, Guid siteSubscriptionGuid, SPServiceContext serviceContext)
		: base(proxy, siteSubscriptionGuid)
	{
		this.serviceContext = serviceContext;
	}

	public List<EmailDigestPerson> GetEmailDigestRecipients()
	{
		return (from user in Proxy.GetEmailDigestRecipients(SiteSubscriptionGuid)
			select user.Split(';') into userData
			select new EmailDigestPerson
			{
				AccountName = userData[0],
				Email = userData[1],
				Processed = false,
				Identifier = userData[0] + ';' + userData[1]
			}).ToList();
	}

	public void UpdateEmailDigestSentTime(List<EmailDigestPerson> people)
	{
		List<string> list = (from emailDigestPerson in people
			where emailDigestPerson.Processed
			select emailDigestPerson.Identifier).ToList();
		ULS.SendTraceTag(7644237u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PeopleSearchExecutor::Number of recipients to update: {0}", list.Count);
		if (list.Count > 0)
		{
			Proxy.UpdateEmailDigestSentTime(list, SiteSubscriptionGuid);
		}
	}

	public string GetCurrentUserHostUrl(string currentUserEmailAddress)
	{
		return CommonUtils.GetCurrentUserHostUrl(currentUserEmailAddress, serviceContext);
	}
}
