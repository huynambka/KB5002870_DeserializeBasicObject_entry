using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest;

internal class EmailDigestManager : ManagerBase
{
	private const string ULSPrefix = "EmailDigestManager::";

	private readonly IDocumentDataSource documentDataSource;

	private readonly IPeopleDataSource peopleDataSource;

	private readonly IDocumentPreviewSource documentPreviewSource;

	private readonly IProfilePictureSource profilePictureSource;

	private readonly SmtpExecutor smtpExecutor;

	private static UserProfileManager userProfileManager;

	private readonly EmailDigestTenantCache emailDigestTenantCache;

	public EmailDigestManager(IDocumentDataSource documentDataSource, IPeopleDataSource peopleDataSource, IDocumentPreviewSource documentPreviewSource, IProfilePictureSource profilePictureSource, SmtpExecutor smtpExecutor, EmailDigestTenantCache emailDigestTenantCache, SPServiceContext serviceContext)
		: base("EmailDigestManager::")
	{
		this.documentDataSource = documentDataSource;
		this.peopleDataSource = peopleDataSource;
		this.documentPreviewSource = documentPreviewSource;
		this.profilePictureSource = profilePictureSource;
		this.smtpExecutor = smtpExecutor;
		this.emailDigestTenantCache = emailDigestTenantCache;
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader(serviceContext);
		if (profileLoader == null)
		{
			throw new NullReferenceException("profileLoader");
		}
		userProfileManager = profileLoader.GetUserProfileManager();
	}

	public EmailDigestContent CreateEmailDigestContent(SPUserToken userToken, string currentUserEmail)
	{
		EmailDigestContent emailDigestContent = new EmailDigestContent();
		SPIdentityContext val = SPIdentityContext.Create(userToken);
		ULS.SendTraceTag(7644111u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestManager::created user identity");
		try
		{
			using (val.Impersonate())
			{
				PopulateDelveIcon(emailDigestContent, emailDigestTenantCache, "Delve_1.4xTiny", ".png");
				PopulateContentId(emailDigestContent);
				PopulateDocuments(emailDigestContent);
				PopulateCurrentUserHostUrl(currentUserEmail);
				PopulateLinkToDelve(emailDigestContent, emailDigestTenantCache.DelveUserPath);
				PopulateLinkToUnsubscribe(emailDigestContent, emailDigestTenantCache);
				PopulateUnsubscribeText(emailDigestContent, EmailDigestUtils.CommonStrings()["Unsubscribe"]);
				PopulateDocumentPreviewsAndLinks(emailDigestContent);
				PopulateDocumentTidbits(emailDigestContent);
				PopulateUserPicturesAndProfileLinks(emailDigestContent);
			}
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(7644112u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestManager::Failed to impersonate user: {0}", ex.GetType());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(7644113u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "EmailDigestManager::Failed to process user: {0}", ex2.GetType());
		}
		return emailDigestContent;
	}

	protected void PopulateLinkToDelve(ContentBase content, string userPath)
	{
		content.LinkToDelve = EmailDigestUtils.GetRedirectUrl(emailDigestTenantCache.DelveUserPath, content.Id);
	}

	private void PopulateDocuments(EmailDigestContent content)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("EmailDigestManager::GetEmailDigestDocuments", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			content.Documents = documentDataSource.GetEmailDigestDocuments();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PopulateUserPicturesAndProfileLinks(EmailDigestContent content)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("EmailDigestManager::GetUserPictureAndProfileLink", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			foreach (EmailDigestDocument item in content.Documents.Where((EmailDigestDocument document) => document.TidbitData != null))
			{
				string text = ((item.TidbitData.Person == null) ? string.Empty : item.TidbitData.Person.Email);
				item.TidbitData.UserPicture = profilePictureSource.GetDocumentProfilePicture(text);
				if (text != string.Empty)
				{
					string delveUserPath = string.Format(CultureInfo.InvariantCulture, "{0}?p={1}", new object[2]
					{
						emailDigestTenantCache.DelveUserPath,
						Uri.EscapeUriString(text)
					});
					item.TidbitData.LinkToPersonsDelve = EmailDigestUtils.GetRedirectUrl(delveUserPath, content.Id, item.DocId);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PopulateDocumentTidbits(EmailDigestContent content)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("EmailDigestManager::GetDocumentTidbit", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			List<string> list = new List<string>();
			foreach (EmailDigestDocument document in content.Documents)
			{
				document.DocTypePicture = EmailDigestUtils.GetDocumentTypePicture(document.DocType);
				document.TidbitData = EmailDigestTidbitProcessor.GetTidbitData(document);
				if (document.TidbitData != null && !string.IsNullOrEmpty(document.TidbitData.IndexUserId))
				{
					list.Add(document.TidbitData.IndexUserId);
				}
			}
			documentDataSource.GetActorDataFromIndex(list, content.Documents);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PopulateDocumentPreviewsAndLinks(EmailDigestContent content)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("EmailDigestManager::GetDocumentPreviewForDocuments", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			foreach (EmailDigestDocument document in content.Documents)
			{
				document.DocumentPreview = documentPreviewSource.GetDocumentPreview(document);
				document.ServerRedirectedUrl = EmailDigestUtils.GetRedirectUrl(document.ServerRedirectedUrl, content.Id, document.DocId);
				document.Path = EmailDigestUtils.GetRedirectUrl(document.Path, content.Id, document.DocId);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PopulateCurrentUserHostUrl(string currentUserEmail)
	{
		if (string.IsNullOrEmpty(emailDigestTenantCache.DelveUserPath))
		{
			emailDigestTenantCache.DelveUserPath = peopleDataSource.GetCurrentUserHostUrl(currentUserEmail);
		}
	}

	public void ProcessEmailDigestRecipientsOnSite(SPSite funSite)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("EmailDigestManager::ProcessEmailDigestRecipientsOnSite", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			List<EmailDigestPerson> emailDigestRecipients = peopleDataSource.GetEmailDigestRecipients();
			ULS.SendTraceTag(7644114u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestManager::got people to process. Count:{0}", emailDigestRecipients.Count);
			GenerateAndSendEmailDigests(funSite, emailDigestRecipients);
			peopleDataSource.UpdateEmailDigestSentTime(emailDigestRecipients);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void GenerateAndSendEmailDigests(SPSite funSite, IEnumerable<EmailDigestPerson> people)
	{
		//IL_01a8: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		foreach (EmailDigestPerson person in people)
		{
			SPMonitoredScope val = new SPMonitoredScope("EmailDigestManager::ProcessPerson", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				SPUserToken userToken = funSite.RootWeb.GetUserToken(person.AccountName);
				if (string.IsNullOrEmpty(person.Email))
				{
					ULS.SendTraceTag(7644115u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestManager::User has no email defined");
					continue;
				}
				if (IsCurrentUserOptedOut(person.Email, userProfileManager))
				{
					ULS.SendTraceTag(7644116u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestManager::User opted out of email digest. Skip");
					continue;
				}
				ULS.SendTraceTag(7644117u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestManager::Processing user");
				using EmailDigestContent emailDigestContent = CreateEmailDigestContent(userToken, person.Email);
				if (emailDigestContent == null)
				{
					ULS.SendTraceTag(7644118u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestManager::content is null. skip");
					continue;
				}
				if (emailDigestContent.Documents == null)
				{
					ULS.SendTraceTag(7644119u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestManager::content.Documents is null. skip");
					continue;
				}
				if (emailDigestContent.Documents.Count < 6)
				{
					ULS.SendTraceTag(7644120u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EmailDigestManager::Only {0} documents in feed. skip", emailDigestContent.Documents.Count);
					continue;
				}
				string emailBody = GenerateHtml(emailDigestContent, new WeeklyEmailDigestXslt());
				using MailMessage msg = smtpExecutor.CreateEmail(emailDigestContent, emailBody, person.Email);
				smtpExecutor.TrySendEmail(msg);
				person.Processed = true;
				ULS.SendTraceTag(7644121u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "EmailDigestManager::called SendMail for user");
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(7644122u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Processing failed. Exception: {0}", ((Exception)(object)ex2).GetType());
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}
}
