using System;
using System.Net.Mail;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

internal class ViralNotificationSmtpExecutor : SmtpExecutorBase
{
	private const string ULSPrefix = "ViralNotificationSmtpExecutor::";

	public ViralNotificationSmtpExecutor(SPSite spSite)
		: base(spSite, "ViralNotificationSmtpExecutor::")
	{
	}

	[Obsolete("ViralNotificationSmtpExecutor(string smtpServer, string fromAddress) is deprecated, please use ViralNotificationSmtpExecutor(SPSite spSite) instead.")]
	public ViralNotificationSmtpExecutor(string smtpServer, string fromAddress)
		: base(smtpServer, fromAddress, "ViralNotificationSmtpExecutor::")
	{
	}

	public MailMessage CreateEmail(ViralNotificationContent content, string emailBody, ViralNotificationRecipient person)
	{
		ULS.SendTraceTag(7644308u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationSmtpExecutor::Creating email with body of length {0}.", emailBody.Length);
		CreateAleternateViews(emailBody);
		string text = ViralNotificationUtils.GetRandomEmailSubject(content);
		if (text.Contains("{0}"))
		{
			text = string.Format(text, person.ViewedCount);
		}
		return CreateMailMessage(person.UserId, text);
	}
}
