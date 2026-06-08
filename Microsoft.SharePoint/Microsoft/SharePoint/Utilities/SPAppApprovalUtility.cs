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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002007 RID: 8199
	internal static class SPAppApprovalUtility
	{
		// Token: 0x06014389 RID: 82825 RVA: 0x007D1DBC File Offset: 0x007CFFBC
		internal static void AddAppApproval(Guid productId, string assetId, string title, string justification, string permissionXml, SPWeb web)
		{
			using (SPServiceContextScope spserviceContextScope = new SPServiceContextScope(SPServiceContext.GetContext(web.Site)))
			{
				AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(spserviceContextScope.Context);
				if (proxy == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
				}
				proxy.AddAppApproval(productId, assetId, title, justification, SPAppApprovalUtility.NormalizeAppPermissionXml(permissionXml));
			}
		}

		// Token: 0x0601438A RID: 82826 RVA: 0x007D1E38 File Offset: 0x007D0038
		internal static void RemoveApprovedAppById(Guid approvalId, SPWeb web)
		{
			using (SPServiceContextScope spserviceContextScope = new SPServiceContextScope(SPServiceContext.GetContext(web.Site)))
			{
				AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(spserviceContextScope.Context);
				if (proxy == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
				}
				proxy.RemoveApprovedAppById(approvalId);
			}
		}

		// Token: 0x0601438B RID: 82827 RVA: 0x007D1EAC File Offset: 0x007D00AC
		internal static bool IsAppTenantRightRequestApproved(Guid productId, string fullPermissionXml, SPWeb web)
		{
			bool flag = false;
			using (SPServiceContextScope spserviceContextScope = new SPServiceContextScope(SPServiceContext.GetContext(web.Site)))
			{
				AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(spserviceContextScope.Context);
				if (proxy == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
				}
				flag = proxy.IsAppApproved(productId, SPAppApprovalUtility.NormalizeAppPermissionXml(fullPermissionXml));
			}
			return flag;
		}

		// Token: 0x0601438C RID: 82828 RVA: 0x007D1F28 File Offset: 0x007D0128
		internal static string NormalizeAppPermissionXml(string permissionXml)
		{
			string text = permissionXml;
			if (!text.TrimStart(new char[0]).StartsWith("<App ", StringComparison.OrdinalIgnoreCase) && !text.TrimStart(new char[0]).StartsWith("<App>", StringComparison.OrdinalIgnoreCase))
			{
				text = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\">\r\n{0}\r\n</App>\r\n", new object[] { permissionXml });
			}
			XElement xelement = XElement.Parse(text);
			IEnumerable<XElement> enumerable = xelement.DescendantsAndSelf();
			foreach (XElement xelement2 in enumerable)
			{
				foreach (XAttribute xattribute in xelement2.Attributes())
				{
					if (xattribute.IsNamespaceDeclaration)
					{
						xattribute.Remove();
					}
				}
				xelement2.Name = xelement2.Name.LocalName;
			}
			return xelement.ToString(SaveOptions.DisableFormatting);
		}

		// Token: 0x0601438D RID: 82829 RVA: 0x007D21A0 File Offset: 0x007D03A0
		internal static void SendAppRequestEmail(SPWeb web, SPAppMetadataDetail appMetadata, string requestor, string justification, string appRequestsUrl, SPAppRequestType requestType)
		{
			string webUrl = web.Url;
			Guid siteId = web.Site.ID;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(siteId, web.Site.Zone))
				{
					SPWeb spweb = spsite.OpenWeb(webUrl);
					Guid guid = Guid.Empty;
					try
					{
						SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(spweb);
						guid = settings.HostSiteId;
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(3540827U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "app approval flow experienced error when trying to get corporate gallery site id.  Is the corporate gallery settings feature not activated?.  siteid:{0}, webid:{1} message:{2}", new object[]
						{
							spweb.Site.ID,
							spweb.ID,
							ex.Message
						});
						throw;
					}
					using (SPSite spsite2 = new SPSite(guid, spweb.Site.Zone))
					{
						MailMessage requestAppApprovalMailMessage = MailMessages.GetRequestAppApprovalMailMessage(spsite2, appMetadata, requestor, justification, appRequestsUrl, requestType);
						using (SPSmtpClient spsmtpClient = new SPSmtpClient(spsite.WebApplication))
						{
							spsmtpClient.TrySend(requestAppApprovalMailMessage);
						}
						spsite2.Close();
					}
					spweb.Close();
					spsite.Close();
				}
			});
		}

		// Token: 0x0601438E RID: 82830 RVA: 0x007D2218 File Offset: 0x007D0418
		internal static void SendAppApprovedEmail(SPWeb web, SPAppMetadataDetail appMetadata, string requestorEmail, int lcid, string comments, string contentMarket)
		{
			MailMessage approveAppRequestMailMessage = MailMessages.GetApproveAppRequestMailMessage(web, appMetadata, requestorEmail, comments, CultureInfo.GetCultureInfo(lcid), contentMarket);
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(web.Site.WebApplication))
			{
				spsmtpClient.TrySend(approveAppRequestMailMessage);
			}
		}

		// Token: 0x0601438F RID: 82831 RVA: 0x007D2270 File Offset: 0x007D0470
		internal static void SendAppRejectedEmail(SPWeb web, SPAppMetadataDetail appMetadata, string requestorEmail, int lcid, string comments, string contentMarket)
		{
			MailMessage rejectAppRequestMailMessage = MailMessages.GetRejectAppRequestMailMessage(web, appMetadata, requestorEmail, comments, CultureInfo.GetCultureInfo(lcid), contentMarket);
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(web.Site.WebApplication))
			{
				spsmtpClient.TrySend(rejectAppRequestMailMessage);
			}
		}

		// Token: 0x06014390 RID: 82832 RVA: 0x007D22C8 File Offset: 0x007D04C8
		internal static bool IsAppPermissionRequestFlowEnabled(SPContext spContext)
		{
			bool flag;
			if (spContext != null)
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(spContext, ExpFeatureId.AppPermissionRequestFlow);
			}
			else
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.AppPermissionRequestFlow, new KeyValuePair<string, string>[0]);
				flag = expFeature.Enabled;
			}
			return flag;
		}
	}
}
