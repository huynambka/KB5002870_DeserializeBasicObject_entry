using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Mail;
using System.Xml.Linq;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Utilities;

internal static class SPAppApprovalUtility
{
	internal static void AddAppApproval(Guid productId, string assetId, string title, string justification, string permissionXml, SPWeb web)
	{
		using SPServiceContextScope sPServiceContextScope = new SPServiceContextScope(SPServiceContext.GetContext(web.Site));
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(sPServiceContextScope.Context);
		if (proxy == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		proxy.AddAppApproval(productId, assetId, title, justification, NormalizeAppPermissionXml(permissionXml));
	}

	internal static void RemoveApprovedAppById(Guid approvalId, SPWeb web)
	{
		using SPServiceContextScope sPServiceContextScope = new SPServiceContextScope(SPServiceContext.GetContext(web.Site));
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(sPServiceContextScope.Context);
		if (proxy == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		proxy.RemoveApprovedAppById(approvalId);
	}

	internal static bool IsAppTenantRightRequestApproved(Guid productId, string fullPermissionXml, SPWeb web)
	{
		bool flag = false;
		using SPServiceContextScope sPServiceContextScope = new SPServiceContextScope(SPServiceContext.GetContext(web.Site));
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(sPServiceContextScope.Context);
		if (proxy == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		return proxy.IsAppApproved(productId, NormalizeAppPermissionXml(fullPermissionXml));
	}

	internal static string NormalizeAppPermissionXml(string permissionXml)
	{
		string text = permissionXml;
		if (!text.TrimStart().StartsWith("<App ", StringComparison.OrdinalIgnoreCase) && !text.TrimStart().StartsWith("<App>", StringComparison.OrdinalIgnoreCase))
		{
			text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\">\r\n{0}\r\n</App>\r\n", new object[1] { permissionXml });
		}
		XElement xElement = XElement.Parse(text);
		IEnumerable<XElement> enumerable = xElement.DescendantsAndSelf();
		foreach (XElement item in enumerable)
		{
			foreach (XAttribute item2 in item.Attributes())
			{
				if (item2.IsNamespaceDeclaration)
				{
					item2.Remove();
				}
			}
			item.Name = item.Name.LocalName;
		}
		return xElement.ToString(SaveOptions.DisableFormatting);
	}

	internal static void SendAppRequestEmail(SPWeb web, SPAppMetadataDetail appMetadata, string requestor, string justification, string appRequestsUrl, SPAppRequestType requestType)
	{
		string webUrl = web.Url;
		Guid siteId = web.Site.ID;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(siteId, web.Site.Zone);
			SPWeb sPWeb = sPSite.OpenWeb(webUrl);
			SPCorporateCuratedGallerySettingsBase sPCorporateCuratedGallerySettingsBase = null;
			Guid empty = Guid.Empty;
			try
			{
				sPCorporateCuratedGallerySettingsBase = SPCorporateCuratedGallerySettingsFactory.GetSettings(sPWeb);
				empty = sPCorporateCuratedGallerySettingsBase.HostSiteId;
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(3540827u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "app approval flow experienced error when trying to get corporate gallery site id.  Is the corporate gallery settings feature not activated?.  siteid:{0}, webid:{1} message:{2}", sPWeb.Site.ID, sPWeb.ID, ex.Message);
				throw;
			}
			using (SPSite sPSite2 = new SPSite(empty, sPWeb.Site.Zone))
			{
				System.Net.Mail.MailMessage requestAppApprovalMailMessage = MailMessages.GetRequestAppApprovalMailMessage(sPSite2, appMetadata, requestor, justification, appRequestsUrl, requestType);
				using (SPSmtpClient sPSmtpClient = new SPSmtpClient(sPSite.WebApplication))
				{
					sPSmtpClient.TrySend(requestAppApprovalMailMessage);
				}
				sPSite2.Close();
			}
			sPWeb.Close();
			sPSite.Close();
		});
	}

	internal static void SendAppApprovedEmail(SPWeb web, SPAppMetadataDetail appMetadata, string requestorEmail, int lcid, string comments, string contentMarket)
	{
		System.Net.Mail.MailMessage approveAppRequestMailMessage = MailMessages.GetApproveAppRequestMailMessage(web, appMetadata, requestorEmail, comments, CultureInfo.GetCultureInfo(lcid), contentMarket);
		using SPSmtpClient sPSmtpClient = new SPSmtpClient(web.Site.WebApplication);
		sPSmtpClient.TrySend(approveAppRequestMailMessage);
	}

	internal static void SendAppRejectedEmail(SPWeb web, SPAppMetadataDetail appMetadata, string requestorEmail, int lcid, string comments, string contentMarket)
	{
		System.Net.Mail.MailMessage rejectAppRequestMailMessage = MailMessages.GetRejectAppRequestMailMessage(web, appMetadata, requestorEmail, comments, CultureInfo.GetCultureInfo(lcid), contentMarket);
		using SPSmtpClient sPSmtpClient = new SPSmtpClient(web.Site.WebApplication);
		sPSmtpClient.TrySend(rejectAppRequestMailMessage);
	}

	internal static bool IsAppPermissionRequestFlowEnabled(SPContext spContext)
	{
		bool flag = false;
		if (spContext != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, ExpFeatureId.AppPermissionRequestFlow);
		}
		VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
		IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.AppPermissionRequestFlow, new KeyValuePair<string, string>[0]);
		return expFeature.Enabled;
	}
}
