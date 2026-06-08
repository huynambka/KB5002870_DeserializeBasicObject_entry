using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("D25DA749-C1C4-4e48-84F0-FD7DEEECB065")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class NotificationJobDefinition : SPAllSitesJobDefinition
{
	public static Guid NotificationJobGuid => new Guid("C02C63C2-12D8-4ec0-B678-F05C7E00570E");

	internal static string DefaultTimerJobName => "SchedulingNotification";

	public override string DisplayName => Resources.GetFormattedString("NotificationTimerJobTitle", NotificationJobGuid.ToString());

	public override string Description => Resources.GetString("NotificationTimerJobDescription");

	public NotificationJobDefinition()
	{
	}

	public NotificationJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override void ProcessSite(SPSite siteToProcess, SPJobState jobState)
	{
		if (siteToProcess == null)
		{
			throw new ArgumentNullException("siteToProcess");
		}
		if (siteToProcess.Features[FeatureIds.PublishingResources] != null)
		{
			TimerJobUtility tju = new TimerJobUtility("NotificationJobDefinition.ProcessSite", jobState);
			tju.CancellationGranularity = IterationGranularity.Item;
			tju.ResumeGranularity = IterationGranularity.SiteCollection;
			tju.ProcessSite(siteToProcess, delegate(SPSite site)
			{
				SPWeb rootWeb = site.RootWeb;
				ULS.SendWatsonOnExceptionTag(946305385u, ULSCat.msoulscat_CMS_Publishing, "Unable to process notification list on root web", fRethrowException: false, delegate
				{
					SPList val = null;
					try
					{
						val = Store.GetListByUrl(rootWeb, "Notification Pages");
						if (val != null)
						{
							ProcessNotificationList(tju, val);
							CacheManagerFactory.TryGetManager(site)?.FlushCache(logFlush: false);
						}
					}
					catch (FileNotFoundException)
					{
					}
					if (val == null)
					{
						ULS.SendTraceTag(913322290u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to process notification list because it does not exist");
					}
				}, delegate(Exception exception)
				{
					ULS.SendTraceTag(946305386u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unable to process notification list on root web ({0}). Exception {1}", rootWeb.Url, exception.Message);
				}, null);
			});
		}
		else
		{
			ULS.SendTraceTag(947467125u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Skipped scheduling email notifications on site {0} because it does not have CMS publishing resources feature active", siteToProcess.Url);
		}
	}

	private static string GetEmailMessageBody(PublishingPageVersion pageVersion)
	{
		string name = pageVersion.Name;
		string url = pageVersion.Uri.ToString();
		StringBuilder stringBuilder = new StringBuilder();
		if (pageVersion.ScheduleEndNotificationsEnabled)
		{
			string text = string.Empty;
			if (pageVersion.ListItem.File != null && pageVersion.ListItem.File.Exists)
			{
				text = pageVersion.ListItem.File.ServerRelativeUrl;
			}
			string text2 = "PageSettings.aspx";
			string text3 = "?Region=Scheduling&Page=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)pageVersion.ListItem).ID.ToString(CultureInfo.InvariantCulture));
			if (!string.IsNullOrEmpty(text))
			{
				string text4 = text3;
				text3 = text4 + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text) + "&CancelSource=" + SPHttpUtility.UrlKeyValueEncode(text);
			}
			string url2 = SPUtility.GetWebLayoutsFolder(pageVersion.ListItem.Web) + text2 + text3;
			string intervalString = GetIntervalString(pageVersion.ScheduleEndNotificationInterval, pageVersion.ScheduleEndNotificationIntervalUnit);
			string text5 = pageVersion.EndDate.ToLocalTime().ToString();
			stringBuilder.Append("<p>");
			stringBuilder.Append(Resources.GetFormattedString("SchedulingEndDateEmailLineOne", SPHttpUtility.HtmlEncode(name), SPHttpUtility.HtmlEncode(intervalString), SPHttpUtility.HtmlEncode(text5), CommonUtilities.MakeClickableHtmlLink(url, Resources.GetString("SchedulingEmailHyperlinkName"))));
			stringBuilder.Append("</p>");
			stringBuilder.Append("<p>");
			stringBuilder.Append(Resources.GetFormattedString("SchedulingEndDateEmailLineTwo", SPHttpUtility.HtmlEncode(text5), CommonUtilities.MakeClickableHtmlLink(url2, Resources.GetString("SchedulingEmailEndDateHyperlinkName"))));
			stringBuilder.Append("</p>");
		}
		else
		{
			string intervalString2 = GetIntervalString(pageVersion.ReviewRequestInterval, pageVersion.ReviewRequestIntervalUnit);
			stringBuilder.Append("<p>");
			stringBuilder.Append(Resources.GetFormattedString("SchedulingReviewEmailLineOne", SPHttpUtility.HtmlEncode(name), SPHttpUtility.HtmlEncode(intervalString2)));
			stringBuilder.Append("</p>");
			stringBuilder.Append("<p>");
			stringBuilder.Append(Resources.GetFormattedString("SchedulingReviewEmailLineTwo", CommonUtilities.MakeClickableHtmlLink(url, Resources.GetString("SchedulingEmailHyperlinkName"))));
			stringBuilder.Append("</p>");
		}
		stringBuilder.Append("<p><strong>");
		stringBuilder.Append(Resources.GetString("SchedulingEmailDoNotReply"));
		stringBuilder.Append("</strong></p>");
		return stringBuilder.ToString();
	}

	private static string GetEmailMessageSubject(PublishingPageVersion pageVersion)
	{
		string text = "";
		if (pageVersion.ScheduleEndNotificationsEnabled)
		{
			return SPHttpUtility.HtmlEncode(Resources.GetFormattedString("SchedulingEmailEndDateSubject", pageVersion.Name));
		}
		return SPHttpUtility.HtmlEncode(Resources.GetFormattedString("SchedulingEmailReviewSubject", pageVersion.Name));
	}

	private static string GetIntervalString(int interval, IntervalUnit unit)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(interval);
		stringBuilder.Append(' ');
		stringBuilder.Append(unit.ToString());
		if (interval != 1)
		{
			stringBuilder.Append('s');
		}
		return stringBuilder.ToString();
	}

	private static string GetPageContactEmail(PublishingPageVersion pageVersion, PublishingWeb parentWeb)
	{
		//IL_002f: Expected O, but got Unknown
		string contactEmail = pageVersion.GetContactEmail();
		if (string.IsNullOrEmpty(contactEmail))
		{
			SPFile defaultPage = parentWeb.DefaultPage;
			if (defaultPage != null)
			{
				try
				{
					PublishingPage publishingPage = PublishingPage.GetPublishingPage(defaultPage.Item);
					contactEmail = publishingPage.GetContactEmail();
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode != -2146232832)
					{
						throw;
					}
				}
				catch (ArgumentException)
				{
				}
			}
		}
		return contactEmail;
	}

	private static void ProcessNotificationList(ContentIterator ci, SPList notifyList)
	{
		SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Leq, "DeliveryDate", (SPFieldType)4, SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.Now.ToLocalTime()), CamlHelper.BuiltInOrderBy.NVPField);
		ci.ProcessListItems(notifyList, camlQuery, delegate(SPListItem notifyItem)
		{
			string urlFieldValue = CommonUtilities.GetUrlFieldValue(notifyItem, FieldId.NotificationListUrl);
			SPWeb webToClose = null;
			try
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(urlFieldValue, notifyList.ParentWeb.Site, out webToClose);
				if (publishingPage != null)
				{
					PublishingWeb publishingWeb = publishingPage.PublishingWeb;
					PublishingPageVersion publishingPageVersion = CommonUtilities.GetLatestMajorVersionScheduledItem(publishingPage, publishingWeb.Web) as PublishingPageVersion;
					if (!ValidatePage(publishingPageVersion))
					{
						((SPItem)notifyItem).Delete();
						ULS.SendTraceTag(947156089u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Removed the scheduling notification on the page '" + urlFieldValue + "' because it is no longer valid.");
					}
					else
					{
						string pageContactEmail = GetPageContactEmail(publishingPageVersion, publishingWeb);
						if (!string.IsNullOrEmpty(pageContactEmail))
						{
							UpdateNotificationItemDeliveryDate(notifyItem, publishingPageVersion);
							SendNotificationEmail(publishingPageVersion, pageContactEmail, publishingWeb);
						}
						else
						{
							ULS.SendTraceTag(926248808u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to send scheduling notification email because there was no page contact for '{0}'", publishingPageVersion.Uri.ToString());
						}
					}
				}
				else
				{
					ULS.SendTraceTag(2389347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Can't send scheduling notification on the page '{0}' because it can't be retrieved", urlFieldValue);
				}
			}
			finally
			{
				if (webToClose != null)
				{
					webToClose.Close();
					webToClose = null;
				}
			}
		}, (SPListItem notifyItem, Exception e) => true);
	}

	private static void SendNotificationEmail(PublishingPageVersion pageVersion, string recipientEmail, PublishingWeb parentWeb)
	{
		CmsSecurityUtilities.RunWithWebCulture(parentWeb.Web, delegate
		{
			string emailMessageBody = GetEmailMessageBody(pageVersion);
			string emailMessageSubject = GetEmailMessageSubject(pageVersion);
			if (CommonUtilities.SendEmail(parentWeb.Web, recipientEmail, emailMessageSubject, emailMessageBody, "text/html"))
			{
				ULS.SendTraceTag(926442861u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Sent scheduling notification email successfully for page '{0}'.", pageVersion.Uri.ToString());
			}
			else
			{
				ULS.SendTraceTag(926442862u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Failed to send notification email for page '{0}'.", pageVersion.Uri.ToString());
			}
		});
	}

	private static void UpdateNotificationItemDeliveryDate(SPListItem notifyItem, PublishingPageVersion pageVersion)
	{
		if (pageVersion.ReviewRequestsEnabled)
		{
			DateTime dateTime = DateTime.UtcNow + pageVersion.ReviewRequestTimeSpan;
			notifyItem[FieldId.NotificationListDeliveryDate] = dateTime;
			((SPItem)notifyItem).Update();
		}
		else
		{
			((SPItem)notifyItem).Delete();
		}
	}

	private static bool ValidatePage(PublishingPageVersion pageVersion)
	{
		if (pageVersion == null)
		{
			return false;
		}
		if (!pageVersion.ReviewRequestsEnabled && !pageVersion.ScheduleEndNotificationsEnabled)
		{
			return false;
		}
		if (pageVersion.StartDate != DateTime.MinValue && pageVersion.StartDate.ToLocalTime() > DateTime.Now)
		{
			return false;
		}
		if (pageVersion.EndDate != ScheduledItem.NeverEndDate && pageVersion.EndDate.ToLocalTime() < DateTime.Now)
		{
			return false;
		}
		return true;
	}
}
