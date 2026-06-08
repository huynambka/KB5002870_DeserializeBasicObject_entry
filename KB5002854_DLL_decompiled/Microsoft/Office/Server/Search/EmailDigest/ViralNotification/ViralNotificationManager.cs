using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.EmailDigest;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

internal class ViralNotificationManager : ManagerBase
{
	private const string ULSPrefix = "ViralNotificationManager::";

	private readonly ViralNotificationSmtpExecutor viralNotificationSmtpExecutor;

	private static UserProfileManager userProfileManager;

	private readonly ViralNotificationTenantCache viralNotificationTenantCache;

	private readonly ViralNotificationRecipientSource viralNotificationRecipientSource;

	internal ViralNotificationManager(ViralNotificationRecipientSource viralNotificationRecipientSource, ViralNotificationSmtpExecutor viralNotificationSmtpExecutor, ViralNotificationTenantCache viralNotificationTenantCache, SPServiceContext serviceContext)
	{
		this.viralNotificationSmtpExecutor = viralNotificationSmtpExecutor;
		this.viralNotificationTenantCache = viralNotificationTenantCache;
		this.viralNotificationRecipientSource = viralNotificationRecipientSource;
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader(serviceContext);
		if (profileLoader == null)
		{
			throw new NullReferenceException("profileLoader");
		}
		userProfileManager = profileLoader.GetUserProfileManager();
	}

	internal void ProcessViralNotificationRecipientsOnSite(SPSite funSite)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ViralNotificationManager::ProcessViralNotificationRecipientsOnSite", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			List<ViralNotificationRecipient> viralNotificationRecipients = viralNotificationRecipientSource.GetViralNotificationRecipients();
			ULS.SendTraceTag(7644299u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationManager::got people to process. Count:{0}", viralNotificationRecipients.Count);
			GenerateAndSendViralNotifications(viralNotificationRecipients);
			List<string> people = (from Person in viralNotificationRecipients
				where Person.Processed
				select Person.UserId).ToList();
			viralNotificationRecipientSource.UpdateViralNotificationSentTime(people);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void GenerateAndSendViralNotifications(IEnumerable<ViralNotificationRecipient> people)
	{
		//IL_01ad: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ViralNotificationManager-GenerateAndSendViralNotifications", TaggingUtilities.ReserveTag(9191578u), TaggingUtilities.ReserveTag(9191579u), TaggingUtilities.ReserveTag(9191580u), (SPLogType)0);
		foreach (ViralNotificationRecipient person in people)
		{
			SPMonitoredScope val = new SPMonitoredScope("ViralNotificationManager::ViralNotificationRecipient", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				if (string.IsNullOrEmpty(person.UserId))
				{
					ULS.SendTraceTag(7644300u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationManager::User has no email defined");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16781790u), "User has no email defined");
					continue;
				}
				if (IsCurrentUserOptedOut(person.UserId, userProfileManager))
				{
					ULS.SendTraceTag(7644301u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationManager::User opted out of viral notification. Skip");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16781791u), "User opted out of viral notification. Skip");
					continue;
				}
				ULS.SendTraceTag(7644302u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationManager::Processing user");
				using ViralNotificationContent viralNotificationContent = CreateViralNotificationContent(person);
				if (viralNotificationContent == null)
				{
					ULS.SendTraceTag(7644303u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ViralNotificationManager::content is null. skip");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16781792u), "content is null. skip");
					continue;
				}
				string emailBody = GenerateHtml(viralNotificationContent, viralNotificationContent.ViralEmailXslt);
				using MailMessage msg = viralNotificationSmtpExecutor.CreateEmail(viralNotificationContent, emailBody, person);
				viralNotificationSmtpExecutor.TrySendEmail(msg);
				person.Processed = true;
				ULS.SendTraceTag(7644304u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ViralNotificationManager::called SendMail for user");
				viralNotificationContent.SlapiLogEntries["SentMail"] = "true";
				ViralNotificationUtils.LogSlapiEntries(viralNotificationContent);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9191581u), (Exception)(object)ex2);
				person.Processed = false;
				ULS.SendTraceTag(7644305u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Processing failed. Exception: {0}", ((Exception)(object)ex2).GetType());
				SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
				{
					{ "EventType", "Usage" },
					{
						"Message",
						$"ViralNotification#{{\"Exception\":{((Exception)(object)ex2).GetType()}}}"
					}
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		sPReliabilityMonitor.Success();
	}

	protected void PopulateLinkToDelve(ViralNotificationContent content)
	{
		content.LinkToDelve = ViralNotificationUtils.GetDelveProfileRedirectUrl(viralNotificationTenantCache.DelveUserPath, content);
	}

	private void PopulateCurrentUserHostUrl(string currentUserEmail)
	{
		viralNotificationTenantCache.DelveUserPath = viralNotificationRecipientSource.GetCurrentUserHostUrl(currentUserEmail);
	}

	public ViralNotificationContent CreateViralNotificationContent(ViralNotificationRecipient viralNotificationRecipient)
	{
		ViralNotificationContent viralNotificationContent = new ViralNotificationContent();
		viralNotificationContent.SlapiLogEntries = new Dictionary<string, object>();
		try
		{
			PopulateDelveIcon(viralNotificationContent, viralNotificationTenantCache, "Delve_1.4xTiny", ".png");
			PopulateContentId(viralNotificationContent);
			PopulateViralEmailType(viralNotificationContent);
			PopulateCurrentUserHostUrl(viralNotificationRecipient.UserId);
			PopulateLinkToDelve(viralNotificationContent);
			PopulateLinkToLearnMoreDelve(viralNotificationContent);
			PopulateLinkToUnsubscribe(viralNotificationContent, viralNotificationTenantCache);
			PopulateUnsubscribeText(viralNotificationContent, ViralNotificationUtils.CommonStrings()["Unsubscribe"]);
			PopulateEmailText(viralNotificationContent, viralNotificationRecipient);
			ViralNotificationUtils.PopulateApplinks(viralNotificationTenantCache.DelveUserPath, viralNotificationContent);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644306u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "ViralNotificationManager::Failed to process user: {0}", ex.GetType());
		}
		return viralNotificationContent;
	}

	private void PopulateEmailText(ViralNotificationContent content, ViralNotificationRecipient viralNotificationRecipient)
	{
		ViralNotificationUtils.SetViralEmailText(content, viralNotificationRecipient);
	}

	private void PopulateLinkToLearnMoreDelve(ViralNotificationContent content)
	{
		content.LinkToLearnMoreDelve = ViralNotificationUtils.GetLearnMoreDelveRedirectUrl(viralNotificationTenantCache.DelveUserPath, content);
	}

	private void PopulateViralEmailType(ViralNotificationContent content)
	{
		content.ViralEmailXslt = new ViralEmailV1();
		content.SlapiLogEntries["ViralEmailXslt"] = "ViralEmailV1.xslt";
	}

	protected void PopulateLinkToUnsubscribe(ViralNotificationContent content, TenantCacheBase tenantCache)
	{
		content.LinkToUnsubscribe = ViralNotificationUtils.GetUnsubscribeLink(tenantCache.DelveUserPath, content);
	}
}
