using System;
using System.Collections.ObjectModel;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x0200147E RID: 5246
	internal static class SPIrmSettingsHelper
	{
		// Token: 0x0600D463 RID: 54371 RVA: 0x0054391D File Offset: 0x00541B1D
		internal static string ValidateIrmClientStatus(string certificateServer)
		{
			return SPIrmSettingsHelper.ValidateIrmClientStatus(false, certificateServer);
		}

		// Token: 0x0600D464 RID: 54372 RVA: 0x00543928 File Offset: 0x00541B28
		internal static string ValidateIrmClientStatus(bool irmUseAD, string certificateServer)
		{
			string text = string.Empty;
			string empty = string.Empty;
			int num = -1;
			using (SPRequest request = SPFarm.Request)
			{
				if (!request.IrmClientPresent())
				{
					throw new SPException(SPResource.GetString("IrmNoClient", new object[0]));
				}
				num = request.IrmClientReady(irmUseAD, certificateServer, out empty);
			}
			if (num != 0)
			{
				switch (num)
				{
				case 1:
					text = SPResource.GetString("IrmUnknownFailure", new object[0]);
					break;
				case 2:
					text = SPResource.GetString("IrmNoServer", new object[0]);
					break;
				case 3:
					text = SPResource.GetString("IrmNoPermissions", new object[0]);
					if (!string.IsNullOrEmpty(empty))
					{
						text = SPResource.GetString("IrmNoPermissionsAsUser", new object[] { empty });
					}
					break;
				case 4:
					text = SPResource.GetString("IrmNoTrust", new object[0]);
					break;
				case 5:
					text = SPResource.GetString("IrmInvalidDomain", new object[0]);
					break;
				case 6:
					text = SPResource.GetString("IrmWrongClient", new object[0]);
					break;
				default:
					text = SPResource.GetString("IrmUnknownFailure", new object[0]);
					break;
				}
			}
			return text;
		}

		// Token: 0x0600D465 RID: 54373 RVA: 0x00543A68 File Offset: 0x00541C68
		internal static bool IsSiteSubscriptionIrmEnabled(SPSite site)
		{
			bool flag = false;
			SPIrmSettings irmSettings = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings;
			if (irmSettings != null && (irmSettings.IrmRMSEnabled || irmSettings.IrmAddinsEnabled))
			{
				flag = true;
				if (irmSettings.IrmSubscriptionScopeSettingsEnabled && site != null && site.SiteSubscription != null)
				{
					return (site.SubscriptionSettingsCacheFlags & 4096L) != 0L;
				}
			}
			return flag;
		}

		// Token: 0x0600D466 RID: 54374 RVA: 0x00543ACC File Offset: 0x00541CCC
		internal static bool IsSiteSubscriptionIrmEnabled(SPWeb web)
		{
			SPSite site = web.Site;
			bool flag = false;
			SPIrmSettings irmSettings = SPFarm.Local.Services.GetValue<SPWebService>().IrmSettings;
			if (irmSettings != null && (irmSettings.IrmRMSEnabled || irmSettings.IrmAddinsEnabled))
			{
				flag = true;
				if (irmSettings.IrmSubscriptionScopeSettingsEnabled && site != null && site.SiteSubscription != null)
				{
					flag = web.SiteSubscriptionSettingsCache != null && web.SiteSubscriptionSettingsCache.IsIRMEnabledForSiteSubscription;
				}
			}
			return flag;
		}

		// Token: 0x0600D467 RID: 54375 RVA: 0x00543B38 File Offset: 0x00541D38
		internal static X509Certificate2 GetServiceCertificateSubjectName(string certificateName)
		{
			X509Certificate2 x509Certificate = null;
			X509Store x509Store = new X509Store("MY", StoreLocation.LocalMachine);
			try
			{
				x509Store.Open(OpenFlags.ReadOnly);
				X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindBySubjectName, certificateName, false);
				if (x509Certificate2Collection == null || x509Certificate2Collection.Count == 0)
				{
					x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindBySubjectDistinguishedName, certificateName, false);
				}
				if (x509Certificate2Collection != null && x509Certificate2Collection.Count > 0)
				{
					x509Certificate = x509Certificate2Collection[0];
				}
			}
			finally
			{
				x509Store.Close();
			}
			return x509Certificate;
		}

		// Token: 0x0600D468 RID: 54376 RVA: 0x00543BB4 File Offset: 0x00541DB4
		internal static void EnsureServiceAuthenticationCertificateProvisioned(X509Certificate2 certificate, SecureString certificatePassword)
		{
			SPCertificateStore spcertificateStore = SPCertificateStore.GetMachineCertificateStore("MY", SPFarm.Local);
			if (spcertificateStore == null)
			{
				ULS.SendTraceTag(1648275U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "The local My certificate store is null. Attempting to provision it.");
				spcertificateStore = SPCertificateStore.EnsureMachineCertificateStore("MY", SPFarm.Local);
				spcertificateStore.Update();
			}
			SPCertificate spcertificate = SPCertificate.GetCertificateByName("IrmServiceAuthCert", SPFarm.Local);
			if (spcertificate != null)
			{
				ULS.SendTraceTag(1648273U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Found existing IRM Service Authentication Certificate in the Config DB");
				if (string.Compare(spcertificate.Thumbprint, certificate.Thumbprint, StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (spcertificateStore.GetCertificateByThumbprint(spcertificate.Thumbprint) != null)
					{
						spcertificateStore.RemoveCertificate(spcertificate);
						spcertificateStore.Update();
					}
					else
					{
						spcertificate.Delete();
					}
					spcertificate = null;
					ULS.SendTraceTag(1648274U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Deleted existing IRM Service Authentication Certificate from Config DB");
				}
			}
			try
			{
				CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
				cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
				cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
				cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount(SPConstants.WorkerProcessGroupName), CryptoKeyRights.ReadData | CryptoKeyRights.GenericRead, AccessControlType.Allow));
				cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), CryptoKeyRights.ReadData | CryptoKeyRights.GenericRead, AccessControlType.Allow));
				if (spcertificate == null)
				{
					spcertificate = new SPCertificate("IrmServiceAuthCert", spcertificateStore, certificate, certificatePassword, cryptoKeySecurity);
				}
				else
				{
					spcertificate.Import(certificate, certificatePassword, cryptoKeySecurity);
				}
				spcertificate.Update();
				spcertificate.Provision();
				spcertificateStore.Deploy();
				ULS.SendTraceTag(1648276U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Provisioned IRM Service Authentication Certificate");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1648277U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.High, "An error occurred when provisioning the IRM Service Authentication Certificate. Error details: {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x0600D469 RID: 54377 RVA: 0x00543D84 File Offset: 0x00541F84
		internal static bool IsRMSSettingsUIEnabled(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPFileIrmSettingsUI, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8999371U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPFileRightsManagementSettings::IsFileIrmSettingsUIEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600D46A RID: 54378 RVA: 0x00543DE8 File Offset: 0x00541FE8
		internal static bool GetRMSTemplates(SPWeb web, out Collection<TemplateInfo> templateList)
		{
			templateList = new Collection<TemplateInfo>();
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			Guid guid = Guid.Empty;
			if (web.Site.SiteSubscription != null)
			{
				guid = web.Site.SiteSubscription.Id.Id;
			}
			if (!SPInformationRightsManagementFileSettings.IsFlightingEnabledForGettingRMSTemplates(guid))
			{
				ULS.SendTraceTag(16848204U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.High, "User is trying to get a list of IRM templates but the SPIrmGetRMSTemplates flight is currently turned off");
				return false;
			}
			bool flag = web.Request.IrmGetTemplateList(web.Url, web.Site.ID, web.RegionalSettings.LocaleId, sp2DSafeArrayWriter);
			if (flag)
			{
				ULS.SendTraceTag(17110239U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Verbose, "Successfully get list of RMS templates");
				object[,] dataArray = sp2DSafeArrayWriter.DataArray;
				for (int i = 0; i < sp2DSafeArrayWriter.RowCount; i++)
				{
					string text = dataArray[0, i] as string;
					string text2 = dataArray[1, i] as string;
					string text3 = dataArray[2, i] as string;
					TemplateInfo templateInfo = new TemplateInfo(text, text2, text3);
					templateList.Add(templateInfo);
				}
			}
			else
			{
				ULS.SendTraceTag(17110240U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.High, "Failed to get list of RMS templates");
			}
			return flag;
		}

		// Token: 0x04008683 RID: 34435
		internal const string SubscriptionIrmServerUrlProperty = "IrmServerUrl";

		// Token: 0x04008684 RID: 34436
		internal const string ServiceAuthenticationCertificatePersistedName = "IrmServiceAuthCert";
	}
}
