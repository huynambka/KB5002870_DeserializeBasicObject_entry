using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class VariationsEmail
{
	private struct ContactInformation
	{
		public string Emails;

		public string Source;
	}

	internal enum SyncOrCreate
	{
		SyncTargetUpdated,
		SyncSourceUpdated,
		Create
	}

	private static string GetFailureSubjectLine(SPSite site, string variationsRoot, string labelName)
	{
		return Resources.GetFormattedString("VariationsFailureEmailSubject", CommonUtilities.ConvertToAbsoluteUrl(variationsRoot, site), labelName);
	}

	private static string GetVariationsLogUrl(SPSite site)
	{
		return CommonUtilities.ConvertToAbsoluteUrl(SiteAdminUrls.GetUrl(SiteAdminPages.VariationLogs, site.RootWeb), site);
	}

	private static string GetPageFailureEmailBody(PublishingPage page, VariationCreateUpdateError.Type errorType, string contactSourceUrl)
	{
		string empty = string.Empty;
		SPSite site = page.PublishingWeb.Web.Site;
		empty = ((errorType != VariationCreateUpdateError.Type.PageSyncFailedToCheckinTarget) ? Resources.GetFormattedString("VariationsNotificationEmailPageFailure15") : Resources.GetFormattedString("VariationNotificationEmailBodyCheckedOutPage15", page.Uri.AbsoluteUri));
		return empty + Resources.GetFormattedString("VariationNotificationEmailBodyFailure15", contactSourceUrl, GetVariationsLogUrl(site));
	}

	private static ContactInformation GetEmailAddressesAndSources(PublishingPage page)
	{
		ContactInformation result = default(ContactInformation);
		PublishingWeb publishingWeb = page.PublishingWeb;
		VariationLabel variationLabel = ((page.Label != null) ? page.Label : publishingWeb.Label);
		SPWeb web = publishingWeb.Web;
		result.Emails = page.GetContactEmail();
		if (!string.IsNullOrEmpty(result.Emails))
		{
			result.Source = page.Uri.AbsoluteUri;
		}
		else
		{
			result.Emails = variationLabel.GetOwnerEmails(web);
			if (!string.IsNullOrEmpty(result.Emails))
			{
				result.Source = CommonUtilities.ConvertToAbsoluteUrl(variationLabel.TopWebUrl, web.Site);
			}
		}
		return result;
	}

	private static ContactInformation GetEmailAddressesAndSources(PublishingWeb primaryWeb, PublishingWeb secondaryWeb)
	{
		ContactInformation result = new ContactInformation
		{
			Emails = primaryWeb.Label.GetOwnerEmails(primaryWeb.Web)
		};
		string siteCollectionRelativeUrl = string.Empty;
		if (string.IsNullOrEmpty(result.Emails))
		{
			SPFile defaultPage = secondaryWeb.DefaultPage;
			if (defaultPage != null)
			{
				result.Emails = PublishingPage.GetContactEmailOnListItem(defaultPage.Item);
				siteCollectionRelativeUrl = defaultPage.ServerRelativeUrl;
			}
		}
		else
		{
			siteCollectionRelativeUrl = primaryWeb.Label.TopWebUrl;
		}
		result.Source = CommonUtilities.ConvertToAbsoluteUrl(siteCollectionRelativeUrl, primaryWeb.Web.Site);
		return result;
	}

	internal static void SendPageSynchronizationFailureEmail(CachedVariationSettings cvs, VariationCreateUpdateError.Type errorType, PublishingPage sourcePage, PublishingPage destPage)
	{
		if (!cvs.SendNotificationEmail)
		{
			return;
		}
		string emailBody = string.Empty;
		if (cvs.SiteCompatibilityLevel < 15)
		{
			string text = CommonUtilities.ConvertToAbsoluteUrl(SiteAdminUrls.GetUrl(SiteAdminPages.VariationLogs), VariationContext.RootSite);
			if (errorType == VariationCreateUpdateError.Type.PageSyncFailedToCheckinTarget)
			{
				emailBody = Resources.GetFormattedString("VariationNotificationEmailBodyCheckedOutPage", sourcePage.Uri.ToString(), sourcePage.Title, (destPage != null) ? destPage.Uri.ToString() : string.Empty, (destPage != null) ? destPage.Uri.ToString() : string.Empty, text);
			}
			SendSynchronizationFailureEmail14(sourcePage, destPage, emailBody, text);
		}
		else
		{
			string empty = string.Empty;
			PublishingPage publishingPage = ((destPage != null) ? destPage : sourcePage);
			ContactInformation emailAddressesAndSources = GetEmailAddressesAndSources(publishingPage);
			if (!string.IsNullOrEmpty(emailAddressesAndSources.Emails))
			{
				empty = publishingPage.PublishingWeb.Label.DisplayName;
				emailBody = GetPageFailureEmailBody(publishingPage, errorType, emailAddressesAndSources.Source);
				CommonUtilities.SendEmail(publishingPage.PublishingWeb.Web, emailAddressesAndSources.Emails, string.Empty, GetFailureSubjectLine(publishingPage.PublishingWeb.Web.Site, cvs.RootPublishingWebUrl, empty), emailBody, "text/html");
			}
			else
			{
				ULS.SendTraceTag(860450u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "no owner found for page {0} to send mail on variations failure", publishingPage.Uri.ToString());
			}
		}
	}

	internal static void SendPageSuccessEmail(CachedVariationSettings cvs, PublishingPage destPage, SyncOrCreate mode)
	{
		if (!cvs.SendNotificationEmail)
		{
			return;
		}
		if (cvs.SiteCompatibilityLevel < 15)
		{
			SendPageSynchronizationSuccessEmail14(destPage.Uri.ToString(), destPage);
			return;
		}
		ContactInformation emailAddressesAndSources = GetEmailAddressesAndSources(destPage);
		if (!string.IsNullOrEmpty(emailAddressesAndSources.Emails))
		{
			string subject = string.Empty;
			string text = string.Empty;
			string text2 = destPage.Title;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = destPage.Uri.AbsoluteUri;
			}
			switch (mode)
			{
			case SyncOrCreate.Create:
				subject = Resources.GetFormattedString("VariationNotificationEmailPageCreationSubject", destPage.Label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, VariationContext.RootSite));
				text = Resources.GetFormattedString("VariationPageCreateNotificationEmailSuccess15", destPage.Uri.AbsoluteUri, text2, destPage.PublishingWeb.Uri.AbsoluteUri, destPage.PublishingWeb.Title);
				text += Resources.GetFormattedString("VariationNotificationEmailPageCreatedWhatNext", destPage.Uri.AbsoluteUri + "?InitialTabId=" + SPHttpUtility.UrlKeyValueEncode("Ribbon.VariationsTab"));
				break;
			case SyncOrCreate.SyncTargetUpdated:
				subject = Resources.GetFormattedString("VariationNotificationEmailPageTargetUpdatedSubject", destPage.Label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, VariationContext.RootSite));
				text = Resources.GetFormattedString("VariationPageSyncNotificationEmailSuccess15", destPage.Uri.AbsoluteUri, text2);
				text += Resources.GetFormattedString("VariationNotificationEmailPageTargetUpdatedWhatNext", destPage.Uri.AbsoluteUri, destPage.Uri.AbsoluteUri + "?InitialTabId=" + SPHttpUtility.UrlKeyValueEncode("Ribbon.VariationsTab"));
				break;
			case SyncOrCreate.SyncSourceUpdated:
				subject = Resources.GetFormattedString("VariationNotificationEmailPageSourceUpdatedSubject", destPage.Label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, VariationContext.RootSite));
				text = Resources.GetFormattedString("VariationPageSourceUpdatedNotificationEmail15", destPage.Uri.AbsoluteUri, text2);
				text += Resources.GetFormattedString("VariationNotificationEmailPagesourceUpdatedWhatNext", destPage.Uri.AbsoluteUri + "?InitialTabId=" + SPHttpUtility.UrlKeyValueEncode("Ribbon.VariationsTab"));
				break;
			}
			text += Resources.GetFormattedString("VariationNotificationEmailBodyPageEnding", destPage.Uri.AbsoluteUri, text2);
			CommonUtilities.SendEmail(destPage.PublishingWeb.Web, emailAddressesAndSources.Emails, string.Empty, subject, text, "text/html");
		}
		else
		{
			ULS.SendTraceTag(860451u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "no owner found for page {0} to send mail on variations success", destPage.Uri.ToString());
		}
	}

	internal static void SendEmailForListSuccess(CachedVariationSettings cvs, VariationLabel label, SPList list)
	{
		if (cvs.SendNotificationEmail)
		{
			SPWeb parentWeb = list.ParentWeb;
			SPSite site = parentWeb.Site;
			string formattedString = Resources.GetFormattedString("VariationNotificationEmailListCreationSubject", label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, site));
			string text = CommonUtilities.ConvertToAbsoluteUrl(list.DefaultViewUrl, site);
			text = text + "?InitialTabId=" + SPHttpUtility.UrlKeyValueEncode("Ribbon.VariationsTabGroup.VariationsDoclibTab");
			string formattedString2 = Resources.GetFormattedString("VariationNotificationListSuccessEmail15", site.MakeFullUrl(list.RootFolder.ServerRelativeUrl), list.Title, site.MakeFullUrl(parentWeb.RootFolder.ServerRelativeUrl), parentWeb.Title);
			formattedString2 += Resources.GetFormattedString("VariationNotificationEmailListWhatNext", site.MakeFullUrl(list.RootFolder.ServerRelativeUrl), text);
			formattedString2 += Resources.GetFormattedString("VariationNotificationEmailBodyLabelEnding", site.MakeFullUrl(label.TopWebUrl), parentWeb.Title);
			string ownerEmails = label.GetOwnerEmails(parentWeb);
			if (!string.IsNullOrEmpty(ownerEmails))
			{
				CommonUtilities.SendEmail(parentWeb, ownerEmails, formattedString, formattedString2, "text/html");
				return;
			}
			ULS.SendTraceTag(860480u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "no owner found for label '{0}' to send mail on variations success", label.DisplayName);
		}
	}

	internal static void SendEmailForListFailure(CachedVariationSettings cvs, VariationLabel label, SPSite site)
	{
		if (cvs.SendNotificationEmail)
		{
			string failureSubjectLine = GetFailureSubjectLine(site, cvs.RootPublishingWebUrl, label.DisplayName);
			string text = Resources.GetString("VariationNotificationListFailureEmail15");
			text += Resources.GetFormattedString("VariationNotificationEmailBodyFailure15", label.DisplayName, GetVariationsLogUrl(site));
			string ownerEmails = label.GetOwnerEmails(site.RootWeb);
			if (!string.IsNullOrEmpty(ownerEmails))
			{
				CommonUtilities.SendEmail(site.RootWeb, ownerEmails, failureSubjectLine, text, "text/html");
				return;
			}
			ULS.SendTraceTag(860481u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "no owner found for label '{0}' to send mail on variations failure", label.DisplayName);
		}
	}

	internal static void SendEmailForCreateVariationSiteSuccess(CachedVariationSettings cvs, PublishingWeb newPubWeb)
	{
		if (!cvs.SendNotificationEmail)
		{
			return;
		}
		if (cvs.SiteCompatibilityLevel < 15)
		{
			SendEmailForCreateVariationSuccess14(newPubWeb);
			return;
		}
		VariationLabel label = newPubWeb.Label;
		PublishingWeb parentPublishingWeb = newPubWeb.ParentPublishingWeb;
		try
		{
			ContactInformation emailAddressesAndSources = GetEmailAddressesAndSources(newPubWeb, parentPublishingWeb);
			string formattedString = Resources.GetFormattedString("VariationNotificationEmailSiteCreationSubject", label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, newPubWeb.Web.Site));
			string formattedString2 = Resources.GetFormattedString("VariationNotificationEmailBodyWebSuccess15", newPubWeb.Uri.AbsoluteUri, newPubWeb.Title, parentPublishingWeb.Uri.AbsoluteUri, parentPublishingWeb.Title);
			SPList pagesList = newPubWeb.PagesList;
			string text = CommonUtilities.ConvertToAbsoluteUrl(pagesList.DefaultViewUrl, newPubWeb.Web.Site);
			text = text + "?InitialTabId=" + SPHttpUtility.UrlKeyValueEncode("Ribbon.VariationsTabGroup.VariationsDoclibTab");
			string text2 = CommonUtilities.ConvertToAbsoluteUrl(SiteAdminUrls.GetUrl(SiteAdminPages.ViewLists, newPubWeb.Web), newPubWeb.Web.Site);
			formattedString2 += Resources.GetFormattedString("VariationNotificationEmailLabelWhatNext", newPubWeb.Uri.AbsoluteUri, text, text2);
			formattedString2 += Resources.GetFormattedString("VariationNotificationEmailBodyLabelEnding", emailAddressesAndSources.Source, parentPublishingWeb.Title);
			if (!string.IsNullOrEmpty(emailAddressesAndSources.Emails))
			{
				CommonUtilities.SendEmail(parentPublishingWeb.Web, emailAddressesAndSources.Emails, formattedString, formattedString2, "text/html");
				return;
			}
			ULS.SendTraceTag(860482u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "no owner found for web {0} to send mail on variations success", newPubWeb.Uri.AbsoluteUri);
		}
		finally
		{
			parentPublishingWeb?.Close();
		}
	}

	internal static void SendEmailForCreateVariationSiteFailure(CachedVariationSettings cvs, PublishingWeb fromPubWeb, PublishingWeb targetParentPubWeb)
	{
		if (!cvs.SendNotificationEmail)
		{
			return;
		}
		if (cvs.SiteCompatibilityLevel < 15)
		{
			SendEmailForCreateVariationFailure14(fromPubWeb, targetParentPubWeb);
		}
		else if (targetParentPubWeb != null)
		{
			ContactInformation emailAddressesAndSources = GetEmailAddressesAndSources(targetParentPubWeb, fromPubWeb);
			if (!string.IsNullOrEmpty(emailAddressesAndSources.Emails))
			{
				string failureSubjectLine = GetFailureSubjectLine(targetParentPubWeb.Web.Site, cvs.RootPublishingWebUrl, targetParentPubWeb.Label.DisplayName);
				string formattedString = Resources.GetFormattedString("VariationsNotificationEmailSiteFailure15");
				formattedString += Resources.GetFormattedString("VariationNotificationEmailBodyFailure15", emailAddressesAndSources.Source, GetVariationsLogUrl(targetParentPubWeb.Web.Site));
				CommonUtilities.SendEmail(targetParentPubWeb.Web, emailAddressesAndSources.Emails, string.Empty, failureSubjectLine, formattedString, "text/html");
			}
			else
			{
				ULS.SendTraceTag(860483u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "no owner found for web {0} or {1} to send mail on variations failure", fromPubWeb.Uri.AbsoluteUri, targetParentPubWeb.Uri.AbsoluteUri);
			}
		}
	}

	internal static void SendEmailForVariationLabelCreationSuccess(CachedVariationSettings cvs, VariationLabel label, PublishingWeb parentPubWeb)
	{
		ULS.SendTraceTag(1975495u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Variations: SendEmailForVariationLabelCreationSuccess()");
		if (cvs.SiteCompatibilityLevel < 15 || !cvs.SendNotificationEmail)
		{
			return;
		}
		SPWeb web = parentPubWeb.Web;
		SPSite site = web.Site;
		string text = string.Empty;
		PublishingWeb publishingWeb = null;
		try
		{
			if (label.IsSource)
			{
				publishingWeb = parentPubWeb;
			}
			else
			{
				publishingWeb = parentPubWeb.GetVariation(label);
				if (publishingWeb == null)
				{
					publishingWeb = parentPubWeb.GetVariation(label, forceRefresh: true);
				}
			}
			if (publishingWeb != null)
			{
				SPList pagesList = publishingWeb.PagesList;
				string text2 = CommonUtilities.ConvertToAbsoluteUrl(pagesList.DefaultViewUrl, site);
				text2 = text2 + "?InitialTabId=" + SPHttpUtility.UrlKeyValueEncode("Ribbon.VariationsTabGroup.VariationsDoclibTab");
				string text3 = CommonUtilities.ConvertToAbsoluteUrl(SiteAdminUrls.GetUrl(SiteAdminPages.ViewLists, publishingWeb.Web), site);
				text = Resources.GetFormattedString("VariationNotificationEmailBodyVariationLabelSuccess15", publishingWeb.Uri.AbsoluteUri, publishingWeb.Title);
				text += Resources.GetFormattedString("VariationNotificationEmailLabelWhatNext", label.TopWebUrl, text2, text3);
				text += Resources.GetFormattedString("VariationNotificationEmailBodyLabelEnding", publishingWeb.Uri.AbsoluteUri, publishingWeb.Title);
			}
			else
			{
				ULS.SendTraceTag(1975496u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "Unable to find target web for label '{0}' to send mail on variations success", label.DisplayName);
			}
		}
		finally
		{
			if (publishingWeb != null && !label.IsSource)
			{
				publishingWeb.Close();
			}
		}
		string formattedString = Resources.GetFormattedString("VariationNotificationEmailLabelCreationSubject", label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, site));
		string ownerEmails = label.GetOwnerEmails(web);
		if (!string.IsNullOrEmpty(ownerEmails))
		{
			CommonUtilities.SendEmail(web, ownerEmails, formattedString, text, "text/html");
			return;
		}
		ULS.SendTraceTag(2155672u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "no owner found for label '{0}' to send mail on variations success", label.DisplayName);
	}

	internal static void SendEmailForCreateVariationSuccess14(PublishingWeb newPubWeb)
	{
		PublishingWeb parentPublishingWeb = newPubWeb.ParentPublishingWeb;
		try
		{
			SPFile defaultPage = parentPublishingWeb.DefaultPage;
			if (defaultPage != null)
			{
				string contactEmailOnListItem = PublishingPage.GetContactEmailOnListItem(defaultPage.Item);
				string formattedString = Resources.GetFormattedString("VariationSuccessfulSiteCreationHtmlText", newPubWeb.Url, newPubWeb.Name, parentPublishingWeb.Url, parentPublishingWeb.Url);
				string formattedString2 = Resources.GetFormattedString("VariationNotificationEmailBodySuccess", parentPublishingWeb.Url, parentPublishingWeb.Title, formattedString, newPubWeb.Url);
				if (!string.IsNullOrEmpty(contactEmailOnListItem))
				{
					CommonUtilities.SendEmail(parentPublishingWeb.Web, contactEmailOnListItem, Resources.GetString("VariationNotificationEmailSubject"), formattedString2, "text/html");
				}
			}
		}
		finally
		{
			parentPublishingWeb?.Close();
		}
	}

	internal static void SendEmailForCreateVariationFailure14(PublishingWeb fromPubWeb, PublishingWeb targetParentPubWeb)
	{
		if (targetParentPubWeb == null)
		{
			return;
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (targetParentPubWeb.DefaultPage != null)
		{
			text = PublishingPage.GetContactEmailOnListItem(targetParentPubWeb.DefaultPage.Item);
		}
		if (fromPubWeb.DefaultPage != null)
		{
			text2 = PublishingPage.GetContactEmailOnListItem(fromPubWeb.DefaultPage.Item);
		}
		if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
		{
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				text = text2;
				text2 = string.Empty;
			}
			if (string.CompareOrdinal(text, text2) == 0)
			{
				text2 = string.Empty;
			}
			string formattedString = Resources.GetFormattedString("VariationNotificationEmailBodyFailure", targetParentPubWeb.Url, targetParentPubWeb.Title, CommonUtilities.ConvertToAbsoluteUrl(SPUtility.GetLayoutsFolder(fromPubWeb.Web.Site) + "/VariationLogs.aspx", fromPubWeb.Web.Site));
			if (!string.IsNullOrEmpty(text))
			{
				CommonUtilities.SendEmail(targetParentPubWeb.Web, text, text2, Resources.GetString("VariationNotificationEmailSubject"), formattedString, "text/html");
			}
		}
	}

	internal static void SendPageSynchronizationSuccessEmail14(string destUrl, PublishingPage destPage)
	{
		string contactEmail = destPage.GetContactEmail();
		string formattedString = Resources.GetFormattedString("VariationNotificationEmailBodySuccess", destUrl, destPage.PublishingWeb.Title, Resources.GetFormattedString("VariationSuccessfulPageUpdateHtmlText", destUrl, destPage.Name), destUrl);
		if (!string.IsNullOrEmpty(contactEmail))
		{
			CommonUtilities.SendEmail(destPage.PublishingWeb.Web, contactEmail, Resources.GetString("VariationNotificationEmailSubject"), formattedString, "text/html");
		}
	}

	internal static void SendSynchronizationFailureEmail14(PublishingPage sourcePage, PublishingPage destPage, string emailBody, string statusPageUrl)
	{
		string text = destPage.GetContactEmail();
		string text2 = sourcePage.GetContactEmail();
		if (destPage == null)
		{
			text = sourcePage.GetContactEmail();
			if (string.IsNullOrEmpty(emailBody))
			{
				emailBody = Resources.GetFormattedString("VariationNotificationEmailBodyFailure", CommonUtilities.ConcatUrls(sourcePage.PublishingWeb.PagesListName, sourcePage.Url), sourcePage.Title, statusPageUrl);
			}
			if (!string.IsNullOrEmpty(text))
			{
				CommonUtilities.SendEmail(sourcePage.PublishingWeb.Web, text, "", Resources.GetString("VariationNotificationEmailSubject"), emailBody, "text/html");
			}
		}
		else
		{
			if (string.IsNullOrEmpty(emailBody))
			{
				emailBody = Resources.GetFormattedString("VariationNotificationEmailBodyFailure", CommonUtilities.ConcatUrls(destPage.PublishingWeb.Url, destPage.Url), destPage.Title, statusPageUrl);
			}
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				text = text2;
				text2 = string.Empty;
			}
			if (string.CompareOrdinal(text, text2) == 0)
			{
				text2 = string.Empty;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			CommonUtilities.SendEmail(destPage.PublishingWeb.Web, text, text2, Resources.GetString("VariationNotificationEmailSubject"), emailBody, "text/html");
		}
	}
}
