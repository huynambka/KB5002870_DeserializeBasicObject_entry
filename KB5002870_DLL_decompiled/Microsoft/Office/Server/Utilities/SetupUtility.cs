using System;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Utilities;

internal class SetupUtility
{
	internal static string InstallLocation
	{
		get
		{
			string result = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
			{
				if (registryKey != null)
				{
					result = registryKey.GetValue("InstallPath") as string;
				}
			}
			return result;
		}
	}

	internal static string InstallLocationBinPath
	{
		get
		{
			string result = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
			{
				if (registryKey != null)
				{
					result = registryKey.GetValue("BinPath") as string;
				}
			}
			return result;
		}
	}

	internal static void RedirectToErrorPageIfTimebombHasExpired()
	{
		bool flag = false;
		try
		{
			flag = Licensing.HasExpired;
		}
		catch (Exception ex)
		{
			flag = true;
			ULS.SendTraceTag(1701721393u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Assuming trail period has ended since accessing Licensing.HasExpired failed with the following error: " + ex.ToString());
		}
		if (flag)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString("MultiPage_TrialExpired_Text"));
		}
	}
}
