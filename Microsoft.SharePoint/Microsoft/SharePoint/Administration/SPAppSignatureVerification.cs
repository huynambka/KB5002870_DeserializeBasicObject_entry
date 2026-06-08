using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000743 RID: 1859
	internal static class SPAppSignatureVerification
	{
		// Token: 0x0600487B RID: 18555 RVA: 0x00238EC8 File Offset: 0x002370C8
		internal static bool IsAppPackageSignatureValid(string filePath)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				throw new ArgumentNullException("filePath");
			}
			SIGN_RESULT result = SIGN_RESULT.NOT_TRUSTED;
			using (new SPMonitoredScope("IsAppPackageSignatureValid: SPRequest.VerifyCabSignature"))
			{
				using (SPRequest req = SPFarm.RequestNoAuth)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						result = (SIGN_RESULT)req.VerifyCabSignature(filePath);
					});
				}
			}
			switch (result)
			{
			default:
				ULS.SendTraceTag(1410627U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureValid: VerifyCabSignature returned NOT_TRUSTED. filePath ='{0}'", new object[] { filePath });
				return false;
			case SIGN_RESULT.TRUSTED:
				ULS.SendTraceTag(1410628U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureValid: VerifyCabSignature returned TRUSTED. This indicates that the file is signed by a trusted certificate, but that certificate is not the expected Microsoft certificate. filePath ='{0}'", new object[] { filePath });
				return false;
			case SIGN_RESULT.TRUSTED_MICROSOFT:
				ULS.SendTraceTag(1410629U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureValid: VerifyCabSignature returned MICROSOFT_TRUSTED. filePath ='{0}'", new object[] { filePath });
				return true;
			}
		}

		// Token: 0x0600487C RID: 18556 RVA: 0x00239064 File Offset: 0x00237264
		internal static bool IsAppPackageSignatureVerificationEnabled()
		{
			RegistryKey registryKey = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0", false);
			});
			if (registryKey != null)
			{
				try
				{
					object obj = null;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						obj = registryKey.GetValue("EnableMarketplaceDownloadSignatureVerification", 1);
					});
					int num;
					try
					{
						num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(1410631U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: FormatException caught when trying to parse registry key 'HKLM\\{0}' with name '{1}' and value '{2}'. {3}", new object[]
						{
							"SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0",
							"EnableMarketplaceDownloadSignatureVerification",
							obj,
							ex.ToString()
						});
						throw new SPException(SPResource.GetString("AppLifecycleOM_InvalidRegistryKeySetting", new object[] { "EnableMarketplaceDownloadSignatureVerification" }));
					}
					if (num == 0)
					{
						ULS.SendTraceTag(1410632U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: EnableAppSignatureVerification has value '{0}', returning false.", new object[] { num });
						return false;
					}
					if (num == 1)
					{
						ULS.SendTraceTag(1410633U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: EnableAppSignatureVerification has value '{0}', returning true.", new object[] { num });
						return true;
					}
					ULS.SendTraceTag(1410634U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: EnableAppSignatureVerification has invalid value '{0}'.", new object[] { num });
					throw new SPException(SPResource.GetString("AppLifecycleOM_InvalidRegistryKeySetting", new object[] { "EnableMarketplaceDownloadSignatureVerification" }));
				}
				finally
				{
					registryKey.Close();
				}
			}
			ULS.SendTraceTag(1410635U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: Registry key 'HKLM\\{0}' did not exist, returning false.", new object[] { "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0" });
			return false;
		}

		// Token: 0x04002D5A RID: 11610
		internal const string RegistryKeyPath = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0";

		// Token: 0x04002D5B RID: 11611
		internal const string RegistryValueName = "EnableMarketplaceDownloadSignatureVerification";
	}
}
