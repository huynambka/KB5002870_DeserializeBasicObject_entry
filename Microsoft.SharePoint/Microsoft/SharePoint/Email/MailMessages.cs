using System;
using System.Globalization;
using System.Net.Mail;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001358 RID: 4952
	internal static class MailMessages
	{
		// Token: 0x0600C5FB RID: 50683 RVA: 0x004FC630 File Offset: 0x004FA830
		private static void FillToAddressesFromSPSite(SPSite site, MailAddressCollection to)
		{
			MailMessages.AddUnique(to, site.Owner.Email);
			if (site.SecondaryContact != null)
			{
				MailMessages.AddUnique(to, site.SecondaryContact.Email);
			}
			foreach (object obj in site.RootWeb.SiteAdministrators)
			{
				SPUser spuser = (SPUser)obj;
				MailMessages.AddUnique(to, spuser.Email);
			}
		}

		// Token: 0x0600C5FC RID: 50684 RVA: 0x004FC6C0 File Offset: 0x004FA8C0
		private static void AddUnique(MailAddressCollection to, string recipient)
		{
			if (!string.IsNullOrEmpty(recipient))
			{
				MailAddress mailAddress = new MailAddress(recipient);
				if (!to.Contains(mailAddress))
				{
					to.Add(mailAddress);
				}
			}
		}

		// Token: 0x0600C5FD RID: 50685 RVA: 0x004FC6EC File Offset: 0x004FA8EC
		public static MailMessage GetEvalSiteCreationMailMessage(SPSite sourceSite, SPSite evalSite)
		{
			MailMessage mailMessage = new MailMessage();
			SPMailMessage spmailMessage = new SPCreateEvalSiteNoUpgradeMailMessage(sourceSite, evalSite);
			spmailMessage.Render();
			string subject = spmailMessage.Subject;
			string body = spmailMessage.Body;
			MailMessages.FillToAddressesFromSPSite(sourceSite, mailMessage.To);
			mailMessage.Body = body;
			mailMessage.Subject = subject;
			return mailMessage;
		}

		// Token: 0x0600C5FE RID: 50686 RVA: 0x004FC738 File Offset: 0x004FA938
		public static MailMessage GetEvalSiteUpgradedMailMessage(SPSite sourceSite, SPSite evalSite)
		{
			if (sourceSite == null || evalSite == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1585479U, ULSCat.msoulscat_WSS_Email, "sourceSite or evalSite", typeof(ArgumentNullException));
			}
			MailMessage mailMessage = new MailMessage();
			SPMailMessage spmailMessage = new SPCreateEvalSiteUpgradeMailMessage(sourceSite, evalSite);
			spmailMessage.Render();
			string subject = spmailMessage.Subject;
			string body = spmailMessage.Body;
			MailMessages.FillToAddressesFromSPSite(evalSite, mailMessage.To);
			mailMessage.Body = body;
			mailMessage.Subject = subject;
			return mailMessage;
		}

		// Token: 0x0600C5FF RID: 50687 RVA: 0x004FC7A8 File Offset: 0x004FA9A8
		public static MailMessage GetSiteUpgradeAvailableMailMessage(SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1585480U, ULSCat.msoulscat_WSS_Email, "site", typeof(ArgumentNullException));
			}
			SPUpgradeAvailableMailMessage spupgradeAvailableMailMessage = new SPUpgradeAvailableMailMessage(site);
			spupgradeAvailableMailMessage.Render();
			MailMessage mailMessage = new MailMessage();
			MailMessages.FillToAddressesFromSPSite(site, mailMessage.To);
			mailMessage.Subject = spupgradeAvailableMailMessage.Subject;
			mailMessage.Body = spupgradeAvailableMailMessage.Body;
			return mailMessage;
		}

		// Token: 0x0600C600 RID: 50688 RVA: 0x004FC810 File Offset: 0x004FAA10
		public static MailMessage GetSiteUpgradedMailMessage(SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1585481U, ULSCat.msoulscat_WSS_Email, "site", typeof(ArgumentNullException));
			}
			SPSiteUpgradedMailMessage spsiteUpgradedMailMessage = new SPSiteUpgradedMailMessage(site);
			spsiteUpgradedMailMessage.Render();
			MailMessage mailMessage = new MailMessage();
			MailMessages.FillToAddressesFromSPSite(site, mailMessage.To);
			mailMessage.Subject = spsiteUpgradedMailMessage.Subject;
			mailMessage.Body = spsiteUpgradedMailMessage.Body;
			return mailMessage;
		}

		// Token: 0x0600C601 RID: 50689 RVA: 0x004FC878 File Offset: 0x004FAA78
		public static MailMessage GetSiteUpgradeFailedMailMessage(SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1585482U, ULSCat.msoulscat_WSS_Email, "site", typeof(ArgumentNullException));
			}
			SPSiteUpgradeFailedMailMessage spsiteUpgradeFailedMailMessage = new SPSiteUpgradeFailedMailMessage(site);
			spsiteUpgradeFailedMailMessage.Render();
			MailMessage mailMessage = new MailMessage();
			MailMessages.FillToAddressesFromSPSite(site, mailMessage.To);
			mailMessage.Subject = spsiteUpgradeFailedMailMessage.Subject;
			mailMessage.Body = spsiteUpgradeFailedMailMessage.Body;
			return mailMessage;
		}

		// Token: 0x0600C602 RID: 50690 RVA: 0x004FC8E0 File Offset: 0x004FAAE0
		public static MailMessage GetEvalSiteNearingExpiryMailMessage(SPSite evalSite)
		{
			SPEvalSiteNearingExpiryMailMessage spevalSiteNearingExpiryMailMessage = new SPEvalSiteNearingExpiryMailMessage(evalSite);
			spevalSiteNearingExpiryMailMessage.Render();
			MailMessage mailMessage = new MailMessage();
			mailMessage.Body = spevalSiteNearingExpiryMailMessage.Body;
			mailMessage.Subject = spevalSiteNearingExpiryMailMessage.Subject;
			mailMessage.Priority = MailPriority.High;
			MailMessages.FillToAddressesFromSPSite(evalSite, mailMessage.To);
			return mailMessage;
		}

		// Token: 0x0600C603 RID: 50691 RVA: 0x004FC92C File Offset: 0x004FAB2C
		public static MailMessage GetEvalSiteDeletedMailMessage(SPSite evalSite, string ownerEmail, string secondaryOwnerEmail)
		{
			SPEvalSiteDeletedMailMessage spevalSiteDeletedMailMessage = new SPEvalSiteDeletedMailMessage(evalSite);
			spevalSiteDeletedMailMessage.Render();
			MailMessage mailMessage = new MailMessage();
			mailMessage.Body = spevalSiteDeletedMailMessage.Body;
			mailMessage.Subject = spevalSiteDeletedMailMessage.Subject;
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

		// Token: 0x0600C604 RID: 50692 RVA: 0x004FC994 File Offset: 0x004FAB94
		public static MailMessage GetEvalSiteRequestedMailMessage(SPSite sourceSite)
		{
			SPEvalSiteRequestedMailMessage spevalSiteRequestedMailMessage = new SPEvalSiteRequestedMailMessage(sourceSite);
			spevalSiteRequestedMailMessage.Render();
			MailMessage mailMessage = new MailMessage();
			mailMessage.Body = spevalSiteRequestedMailMessage.Body;
			mailMessage.Subject = spevalSiteRequestedMailMessage.Subject;
			mailMessage.Priority = MailPriority.Normal;
			MailMessages.FillToAddressesFromSPSite(sourceSite, mailMessage.To);
			return mailMessage;
		}

		// Token: 0x0600C605 RID: 50693 RVA: 0x004FC9E0 File Offset: 0x004FABE0
		private static string GetAppApprovalSubject(string template, SPAppMetadataDetail appMetadata)
		{
			return string.Format(CultureInfo.InvariantCulture, template, new object[] { appMetadata.BasicDetails.Title });
		}

		// Token: 0x0600C606 RID: 50694 RVA: 0x004FCA10 File Offset: 0x004FAC10
		private static string GetAppApprovalBody(string templateName, CultureInfo language, SPAppMetadataDetail appMetadata, string comment, string actionLink, string requestor)
		{
			return string.Format(CultureInfo.InvariantCulture, SPResource.GetString(language, templateName, new object[0]), new object[]
			{
				SPHttpUtility.HtmlEncode(appMetadata.BasicDetails.Title),
				"<br><br><i>" + ((!string.IsNullOrEmpty(comment)) ? (SPHttpUtility.HtmlEncode(comment) + "</i><br><br>") : "</i>"),
				"<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(actionLink) + "'>",
				"</a>",
				requestor
			});
		}

		// Token: 0x0600C607 RID: 50695 RVA: 0x004FCAA4 File Offset: 0x004FACA4
		private static string GetAppDetailsUrl(SPWeb web, SPAppMetadataDetail appMetadata, string contentMarket)
		{
			string text = StorefrontUrl.ConstructDetailsQueryString(string.Empty, string.Empty, (appMetadata.BasicDetails.Catalog == SPAppMetadataCatalogType.OfficeOnline) ? appMetadata.BasicDetails.AssetId : appMetadata.BasicDetails.ProductId.ToString("B"), appMetadata.BasicDetails.Catalog, string.Empty, contentMarket);
			string text2 = SPUtility.MakeLayoutsUrlCore(web, "storefront.aspx", null, false, false, 0, 0);
			return web.Url + text2 + "?" + text;
		}

		// Token: 0x0600C608 RID: 50696 RVA: 0x004FCB28 File Offset: 0x004FAD28
		public static MailMessage GetRequestAppApprovalMailMessage(SPSite corpSite, SPAppMetadataDetail appMetadata, string requestor, string justification, string appRequestsUrl, SPAppRequestType requestType)
		{
			MailMessage mailMessage = new MailMessage();
			mailMessage.Body = MailMessages.GetAppApprovalBody("AppApproval_EmailRequestBody", corpSite.RootWeb.LanguageCulture, appMetadata, justification, appRequestsUrl, requestor);
			string text = string.Empty;
			switch (requestType)
			{
			case SPAppRequestType.StorePurchase:
				text = SPResource.GetString(corpSite.RootWeb.LanguageCulture, "AppApproval_EmailRequestSubjectPurchase", new object[0]);
				break;
			case SPAppRequestType.TenantAdminApproval:
				text = SPResource.GetString(corpSite.RootWeb.LanguageCulture, "AppApproval_EmailRequestSubject", new object[0]);
				break;
			}
			mailMessage.Subject = MailMessages.GetAppApprovalSubject(text, appMetadata);
			mailMessage.Priority = MailPriority.Normal;
			MailMessages.FillToAddressesFromSPSite(corpSite, mailMessage.To);
			return mailMessage;
		}

		// Token: 0x0600C609 RID: 50697 RVA: 0x004FCBD0 File Offset: 0x004FADD0
		public static MailMessage GetRejectAppRequestMailMessage(SPWeb requestorWeb, SPAppMetadataDetail appMetadata, string requestorEmail, string comments, CultureInfo language, string contentMarket)
		{
			return new MailMessage
			{
				Body = MailMessages.GetAppApprovalBody(string.IsNullOrEmpty(comments) ? "AppApproval_EmailRejectNoCommentBody" : "AppApproval_EmailRejectCommentBody", language, appMetadata, comments, MailMessages.GetAppDetailsUrl(requestorWeb, appMetadata, contentMarket), null),
				Subject = MailMessages.GetAppApprovalSubject(SPResource.GetString(language, "AppApproval_EmailApproveRejectSubject", new object[0]), appMetadata),
				Priority = MailPriority.Normal,
				To = { requestorEmail }
			};
		}

		// Token: 0x0600C60A RID: 50698 RVA: 0x004FCC44 File Offset: 0x004FAE44
		public static MailMessage GetApproveAppRequestMailMessage(SPWeb requestorWeb, SPAppMetadataDetail appMetadata, string requestorEmail, string comments, CultureInfo language, string contentMarket)
		{
			return new MailMessage
			{
				Body = MailMessages.GetAppApprovalBody(string.IsNullOrEmpty(comments) ? "AppApproval_EmailApproveNoCommentBody" : "AppApproval_EmailApproveCommentBody", language, appMetadata, comments, MailMessages.GetAppDetailsUrl(requestorWeb, appMetadata, contentMarket), null),
				Subject = MailMessages.GetAppApprovalSubject(SPResource.GetString(language, "AppApproval_EmailApproveRejectSubject", new object[0]), appMetadata),
				Priority = MailPriority.Normal,
				To = { requestorEmail }
			};
		}
	}
}
