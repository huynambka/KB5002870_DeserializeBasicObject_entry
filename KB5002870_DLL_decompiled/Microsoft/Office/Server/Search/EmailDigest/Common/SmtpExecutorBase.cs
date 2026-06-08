using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

internal class SmtpExecutorBase
{
	private const string HtmlTagsRegExp = "<[^>]+?>";

	private readonly string ULSPrefix;

	protected readonly List<Guid> addedUserPictures = new List<Guid>();

	protected bool delveIconAttached;

	protected SPSite spSite;

	protected AlternateView htmlView;

	protected AlternateView plainView;

	protected string smtpServer;

	protected SmtpExecutorBase(SPSite spSite, string ULSPrefix)
	{
		this.spSite = spSite;
		this.ULSPrefix = ULSPrefix;
	}

	[Obsolete("SmtpExecutor(string smtpServer, string fromAddress) is deprecated, please use SmtpExecutor(SPSite spSite) instead.")]
	protected SmtpExecutorBase(string smtpServer, string fromAddress, string ULSPrefix)
	{
		this.smtpServer = smtpServer;
		this.ULSPrefix = ULSPrefix;
	}

	protected void CreateAleternateViews(string emailBody)
	{
		plainView = AlternateView.CreateAlternateViewFromString(Regex.Replace(emailBody, "<[^>]+?>", ""), Encoding.UTF8, "text/plain");
		htmlView = AlternateView.CreateAlternateViewFromString(emailBody, Encoding.UTF8, "text/html");
	}

	protected MailMessage CreateMailMessage(string to, string subject)
	{
		MailMessage mailMessage = new MailMessage();
		mailMessage.AlternateViews.Add(plainView);
		mailMessage.AlternateViews.Add(htmlView);
		mailMessage.IsBodyHtml = true;
		mailMessage.Subject = subject;
		mailMessage.To.Add(new MailAddress(to));
		return mailMessage;
	}

	protected void AddDelveIcon(DelveIcon delveIcon)
	{
		if (delveIcon == null || delveIcon.Data == null)
		{
			ULS.SendTraceTag(7644052u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ULSPrefix + "Delve icon not found");
		}
		else if (!delveIconAttached)
		{
			ULS.SendTraceTag(7644053u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "adding Delve icon");
			AddLinkedPreviews(delveIcon.Id, delveIcon.MimeType, delveIcon.Data, delveIcon.Link);
			delveIconAttached = true;
			ULS.SendTraceTag(7644054u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "done with attachment");
		}
	}

	protected void AddLinkedPreviews(string id, string mime, Stream data, string link)
	{
		if (data != null && data.Length > 0)
		{
			ULS.SendTraceTag(7644055u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Creating linked resource with id {0}, mime {1}, link {2}, length {3}", id, mime, link, data.Length);
			LinkedResource linkedResource = new LinkedResource(data, mime);
			linkedResource.ContentId = id;
			linkedResource.ContentType.MediaType = mime;
			linkedResource.TransferEncoding = TransferEncoding.Base64;
			LinkedResource linkedResource2 = linkedResource;
			linkedResource2.ContentType.Name = linkedResource2.ContentId;
			linkedResource2.ContentLink = new Uri(link);
			htmlView.LinkedResources.Add(linkedResource2);
		}
	}

	public MailMessage CreateEmail(string emailBody, string to, string emailSubject)
	{
		ULS.SendTraceTag(7644056u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Creating email with body of length {0}.", emailBody.Length);
		CreateAleternateViews(emailBody);
		return CreateMailMessage(to, emailSubject);
	}

	public bool TrySendEmail(MailMessage msg)
	{
		ULS.SendTraceTag(7644057u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Sending email");
		bool flag = SPMailMessageHelper.TrySendMailMessage(spSite, msg);
		if (flag)
		{
			ULS.SendTraceTag(7644058u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Mail sent");
		}
		else
		{
			ULS.SendTraceTag(7644059u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ULSPrefix + "Failure sending email");
		}
		return flag;
	}

	[Obsolete("SendEmail is deprecated, please use TrySendEmail instead.")]
	public void SendEmail(MailMessage msg)
	{
		ULS.SendTraceTag(7644060u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Sending email through smtp server: {0}", smtpServer);
		try
		{
			SmtpClient smtpClient = new SmtpClient(smtpServer);
			smtpClient.Send(msg);
		}
		catch (SmtpException ex)
		{
			ULS.SendTraceTag(7644061u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ULSPrefix + "Failure sending email: {0}", ex.GetType());
		}
	}
}
