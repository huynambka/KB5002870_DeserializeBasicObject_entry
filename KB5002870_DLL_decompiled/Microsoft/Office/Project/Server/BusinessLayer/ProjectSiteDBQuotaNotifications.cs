using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSiteDBQuotaNotifications : IDBQuotaNotifications
{
	private IPlatformContext _context;

	private Lazy<string[]> _contactEmails;

	string IDBQuotaNotifications.ProjectSiteUrl => _context.Site.Url;

	public static IDBQuotaNotifications GetInstance(IPlatformContext context)
	{
		return new ProjectSiteDBQuotaNotifications(context);
	}

	private static string[] GetContactEmailsForSiteOwners(Guid siteId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(siteId);
		try
		{
			List<string> list = new List<string>();
			if (val.Owner != null && !string.IsNullOrWhiteSpace(val.Owner.Email))
			{
				list.Add(val.Owner.Email);
			}
			else
			{
				ULS.SendTraceTag(1927393u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "The site owner does not have a valid e-mail address");
			}
			if (val.SecondaryContact != null && !string.IsNullOrWhiteSpace(val.SecondaryContact.Email))
			{
				list.Add(val.SecondaryContact.Email);
			}
			else
			{
				ULS.SendTraceTag(1927394u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "The secondary contact for the site does not have a valid e-mail address");
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list.ToArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ProjectSiteDBQuotaNotifications(IPlatformContext context)
	{
		_context = context;
		Func<string[]> valueFactory = () => GetContactEmailsForSiteOwners(_context.Site.ID);
		_contactEmails = new Lazy<string[]>(valueFactory);
	}

	bool IDBQuotaNotifications.TryGetContactEmails(out string[] emails)
	{
		emails = _contactEmails.Value;
		return emails != null;
	}

	void IDBQuotaNotifications.SendHtmlNotification(string subject, string emailBody, string[] emailAddresses)
	{
		if (subject == null)
		{
			throw new ArgumentNullException("subject");
		}
		if (emailBody == null)
		{
			throw new ArgumentNullException("emailBody");
		}
		if (emailAddresses == null || emailAddresses.Length == 0)
		{
			throw new ArgumentException("Must specify at least one e-mail address.", "emailAddresses");
		}
		if (new Admin(_context).IsEmailNotificationEnabled())
		{
			EmailDeliverySystem.SendEmail(_context, emailAddresses, subject, emailBody, Notifications.NotificationCategory.DBQuota);
		}
	}
}
