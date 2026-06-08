using System;
using System.Globalization;
using System.Net.Mail;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email;

internal static class MailMessages
{
	private static void FillToAddressesFromSPSite(SPSite site, MailAddressCollection to)
	{
		AddUnique(to, site.Owner.Email);
		if (site.SecondaryContact != null)
		{
			AddUnique(to, site.SecondaryContact.Email);
		}
		foreach (SPUser siteAdministrator in site.RootWeb.SiteAdministrators)
		{
			AddUnique(to, siteAdministrator.Email);
		}
	}

	private static void AddUnique(MailAddressCollection to, string recipient)
	{
		if (!string.IsNullOrEmpty(recipient))
		{
			MailAddress item = new MailAddress(recipient);
			if (!to.Contains(item))
			{
				to.Add(item);
			}
		}
	}

	public static System.Net.Mail.MailMessage GetEvalSiteCreationMailMessage(SPSite sourceSite, SPSite evalSite)
	{
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		SPMailMessage sPMailMessage = new SPCreateEvalSiteNoUpgradeMailMessage(sourceSite, evalSite);
		sPMailMessage.Render();
		string subject = sPMailMessage.Subject;
		string body = sPMailMessage.Body;
		FillToAddressesFromSPSite(sourceSite, mailMessage.To);
		mailMessage.Body = body;
		mailMessage.Subject = subject;
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetEvalSiteUpgradedMailMessage(SPSite sourceSite, SPSite evalSite)
	{
		if (sourceSite == null || evalSite == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1585479u, ULSCat.msoulscat_WSS_Email, "sourceSite or evalSite", typeof(ArgumentNullException));
		}
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		SPMailMessage sPMailMessage = new SPCreateEvalSiteUpgradeMailMessage(sourceSite, evalSite);
		sPMailMessage.Render();
		string subject = sPMailMessage.Subject;
		string body = sPMailMessage.Body;
		FillToAddressesFromSPSite(evalSite, mailMessage.To);
		mailMessage.Body = body;
		mailMessage.Subject = subject;
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetSiteUpgradeAvailableMailMessage(SPSite site)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1585480u, ULSCat.msoulscat_WSS_Email, "site", typeof(ArgumentNullException));
		}
		SPUpgradeAvailableMailMessage sPUpgradeAvailableMailMessage = new SPUpgradeAvailableMailMessage(site);
		sPUpgradeAvailableMailMessage.Render();
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		FillToAddressesFromSPSite(site, mailMessage.To);
		mailMessage.Subject = sPUpgradeAvailableMailMessage.Subject;
		mailMessage.Body = sPUpgradeAvailableMailMessage.Body;
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetSiteUpgradedMailMessage(SPSite site)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1585481u, ULSCat.msoulscat_WSS_Email, "site", typeof(ArgumentNullException));
		}
		SPSiteUpgradedMailMessage sPSiteUpgradedMailMessage = new SPSiteUpgradedMailMessage(site);
		sPSiteUpgradedMailMessage.Render();
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		FillToAddressesFromSPSite(site, mailMessage.To);
		mailMessage.Subject = sPSiteUpgradedMailMessage.Subject;
		mailMessage.Body = sPSiteUpgradedMailMessage.Body;
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetSiteUpgradeFailedMailMessage(SPSite site)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1585482u, ULSCat.msoulscat_WSS_Email, "site", typeof(ArgumentNullException));
		}
		SPSiteUpgradeFailedMailMessage sPSiteUpgradeFailedMailMessage = new SPSiteUpgradeFailedMailMessage(site);
		sPSiteUpgradeFailedMailMessage.Render();
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		FillToAddressesFromSPSite(site, mailMessage.To);
		mailMessage.Subject = sPSiteUpgradeFailedMailMessage.Subject;
		mailMessage.Body = sPSiteUpgradeFailedMailMessage.Body;
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetEvalSiteNearingExpiryMailMessage(SPSite evalSite)
	{
		SPEvalSiteNearingExpiryMailMessage sPEvalSiteNearingExpiryMailMessage = new SPEvalSiteNearingExpiryMailMessage(evalSite);
		sPEvalSiteNearingExpiryMailMessage.Render();
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		mailMessage.Body = sPEvalSiteNearingExpiryMailMessage.Body;
		mailMessage.Subject = sPEvalSiteNearingExpiryMailMessage.Subject;
		mailMessage.Priority = MailPriority.High;
		FillToAddressesFromSPSite(evalSite, mailMessage.To);
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetEvalSiteDeletedMailMessage(SPSite evalSite, string ownerEmail, string secondaryOwnerEmail)
	{
		SPEvalSiteDeletedMailMessage sPEvalSiteDeletedMailMessage = new SPEvalSiteDeletedMailMessage(evalSite);
		sPEvalSiteDeletedMailMessage.Render();
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		mailMessage.Body = sPEvalSiteDeletedMailMessage.Body;
		mailMessage.Subject = sPEvalSiteDeletedMailMessage.Subject;
		mailMessage.Priority = MailPriority.High;
		if (!string.IsNullOrEmpty(ownerEmail))
		{
			mailMessage.To.Add(ownerEmail);
		}
		if (!string.IsNullOrEmpty(secondaryOwnerEmail))
		{
			mailMessage.To.Add(secondaryOwnerEmail);
		}
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetEvalSiteRequestedMailMessage(SPSite sourceSite)
	{
		SPEvalSiteRequestedMailMessage sPEvalSiteRequestedMailMessage = new SPEvalSiteRequestedMailMessage(sourceSite);
		sPEvalSiteRequestedMailMessage.Render();
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		mailMessage.Body = sPEvalSiteRequestedMailMessage.Body;
		mailMessage.Subject = sPEvalSiteRequestedMailMessage.Subject;
		mailMessage.Priority = MailPriority.Normal;
		FillToAddressesFromSPSite(sourceSite, mailMessage.To);
		return mailMessage;
	}

	private static string GetAppApprovalSubject(string template, SPAppMetadataDetail appMetadata)
	{
		return string.Format(CultureInfo.InvariantCulture, template, new object[1] { appMetadata.BasicDetails.Title });
	}

	private static string GetAppApprovalBody(string templateName, CultureInfo language, SPAppMetadataDetail appMetadata, string comment, string actionLink, string requestor)
	{
		return string.Format(CultureInfo.InvariantCulture, SPResource.GetString(language, templateName), SPHttpUtility.HtmlEncode(appMetadata.BasicDetails.Title), "<br><br><i>" + ((!string.IsNullOrEmpty(comment)) ? (SPHttpUtility.HtmlEncode(comment) + "</i><br><br>") : "</i>"), "<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(actionLink) + "'>", "</a>", requestor);
	}

	private static string GetAppDetailsUrl(SPWeb web, SPAppMetadataDetail appMetadata, string contentMarket)
	{
		string text = StorefrontUrl.ConstructDetailsQueryString(string.Empty, string.Empty, (appMetadata.BasicDetails.Catalog == SPAppMetadataCatalogType.OfficeOnline) ? appMetadata.BasicDetails.AssetId : appMetadata.BasicDetails.ProductId.ToString("B"), appMetadata.BasicDetails.Catalog, string.Empty, contentMarket);
		string text2 = SPUtility.MakeLayoutsUrlCore(web, "storefront.aspx", null, webRelative: false, localizable: false);
		return web.Url + text2 + "?" + text;
	}

	public static System.Net.Mail.MailMessage GetRequestAppApprovalMailMessage(SPSite corpSite, SPAppMetadataDetail appMetadata, string requestor, string justification, string appRequestsUrl, SPAppRequestType requestType)
	{
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		mailMessage.Body = GetAppApprovalBody("AppApproval_EmailRequestBody", corpSite.RootWeb.LanguageCulture, appMetadata, justification, appRequestsUrl, requestor);
		string template = string.Empty;
		switch (requestType)
		{
		case SPAppRequestType.StorePurchase:
			template = SPResource.GetString(corpSite.RootWeb.LanguageCulture, "AppApproval_EmailRequestSubjectPurchase");
			break;
		case SPAppRequestType.TenantAdminApproval:
			template = SPResource.GetString(corpSite.RootWeb.LanguageCulture, "AppApproval_EmailRequestSubject");
			break;
		}
		mailMessage.Subject = GetAppApprovalSubject(template, appMetadata);
		mailMessage.Priority = MailPriority.Normal;
		FillToAddressesFromSPSite(corpSite, mailMessage.To);
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetRejectAppRequestMailMessage(SPWeb requestorWeb, SPAppMetadataDetail appMetadata, string requestorEmail, string comments, CultureInfo language, string contentMarket)
	{
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		mailMessage.Body = GetAppApprovalBody(string.IsNullOrEmpty(comments) ? "AppApproval_EmailRejectNoCommentBody" : "AppApproval_EmailRejectCommentBody", language, appMetadata, comments, GetAppDetailsUrl(requestorWeb, appMetadata, contentMarket), null);
		mailMessage.Subject = GetAppApprovalSubject(SPResource.GetString(language, "AppApproval_EmailApproveRejectSubject"), appMetadata);
		mailMessage.Priority = MailPriority.Normal;
		mailMessage.To.Add(requestorEmail);
		return mailMessage;
	}

	public static System.Net.Mail.MailMessage GetApproveAppRequestMailMessage(SPWeb requestorWeb, SPAppMetadataDetail appMetadata, string requestorEmail, string comments, CultureInfo language, string contentMarket)
	{
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		mailMessage.Body = GetAppApprovalBody(string.IsNullOrEmpty(comments) ? "AppApproval_EmailApproveNoCommentBody" : "AppApproval_EmailApproveCommentBody", language, appMetadata, comments, GetAppDetailsUrl(requestorWeb, appMetadata, contentMarket), null);
		mailMessage.Subject = GetAppApprovalSubject(SPResource.GetString(language, "AppApproval_EmailApproveRejectSubject"), appMetadata);
		mailMessage.Priority = MailPriority.Normal;
		mailMessage.To.Add(requestorEmail);
		return mailMessage;
	}
}
