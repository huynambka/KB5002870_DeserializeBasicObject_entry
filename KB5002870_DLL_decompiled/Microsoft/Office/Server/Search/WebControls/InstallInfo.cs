using System;
using System.IO;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

internal static class InstallInfo
{
	public static bool GetInstallRoot(out string strInstallPath)
	{
		strInstallPath = null;
		string text = string.Empty;
		if (string.Empty == text)
		{
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					text = Path.GetFullPath(Path.Combine(SetupUtility.InstallLocationBinPath, "Convert\\"));
				}
			}
			catch (SecurityException)
			{
				ULS.SendTraceTag(1684943922u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the install path registry by a SecurityException.");
				return false;
			}
			catch (IOException)
			{
				ULS.SendTraceTag(1684943923u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the install path registry by an IOException.");
				return false;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1684943924u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DualChineseSearchWebpart: Can't get the install path registry by a ArgumentException.");
				return false;
			}
		}
		strInstallPath = text;
		return !string.IsNullOrEmpty(strInstallPath);
	}
}
