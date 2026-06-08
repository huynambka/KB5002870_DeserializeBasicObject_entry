using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class SPAppSignatureVerification
{
	internal const string RegistryKeyPath = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0";

	internal const string RegistryValueName = "EnableMarketplaceDownloadSignatureVerification";

	internal static bool IsAppPackageSignatureValid(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			throw new ArgumentNullException("filePath");
		}
		SIGN_RESULT result = SIGN_RESULT.NOT_TRUSTED;
		using (new SPMonitoredScope("IsAppPackageSignatureValid: SPRequest.VerifyCabSignature"))
		{
			SPRequest req = SPFarm.RequestNoAuth;
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					result = (SIGN_RESULT)req.VerifyCabSignature(filePath);
				});
			}
			finally
			{
				if (req != null)
				{
					((IDisposable)req).Dispose();
				}
			}
		}
		switch (result)
		{
		default:
			ULS.SendTraceTag(1410627u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureValid: VerifyCabSignature returned NOT_TRUSTED. filePath ='{0}'", filePath);
			return false;
		case SIGN_RESULT.TRUSTED:
			ULS.SendTraceTag(1410628u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureValid: VerifyCabSignature returned TRUSTED. This indicates that the file is signed by a trusted certificate, but that certificate is not the expected Microsoft certificate. filePath ='{0}'", filePath);
			return false;
		case SIGN_RESULT.TRUSTED_MICROSOFT:
			ULS.SendTraceTag(1410629u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureValid: VerifyCabSignature returned MICROSOFT_TRUSTED. filePath ='{0}'", filePath);
			return true;
		}
	}

	internal static bool IsAppPackageSignatureVerificationEnabled()
	{
		RegistryKey registryKey = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0", writable: false);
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
					ULS.SendTraceTag(1410631u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: FormatException caught when trying to parse registry key 'HKLM\\{0}' with name '{1}' and value '{2}'. {3}", "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0", "EnableMarketplaceDownloadSignatureVerification", obj, ex.ToString());
					throw new SPException(SPResource.GetString("AppLifecycleOM_InvalidRegistryKeySetting", "EnableMarketplaceDownloadSignatureVerification"));
				}
				switch (num)
				{
				case 0:
					ULS.SendTraceTag(1410632u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: EnableAppSignatureVerification has value '{0}', returning false.", num);
					return false;
				case 1:
					ULS.SendTraceTag(1410633u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: EnableAppSignatureVerification has value '{0}', returning true.", num);
					return true;
				default:
					ULS.SendTraceTag(1410634u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: EnableAppSignatureVerification has invalid value '{0}'.", num);
					throw new SPException(SPResource.GetString("AppLifecycleOM_InvalidRegistryKeySetting", "EnableMarketplaceDownloadSignatureVerification"));
				}
			}
			finally
			{
				registryKey.Close();
			}
		}
		ULS.SendTraceTag(1410635u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppSignatureVerification: IsAppPackageSignatureVerificationEnabled: Registry key 'HKLM\\{0}' did not exist, returning false.", "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\15.0");
		return false;
	}
}
