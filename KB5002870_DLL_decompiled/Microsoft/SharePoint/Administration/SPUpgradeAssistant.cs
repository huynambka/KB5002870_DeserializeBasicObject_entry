using System;
using System.Globalization;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

internal static class SPUpgradeAssistant
{
	private const string STS_FILTER_NAME = "stsfltr";

	public static void CustomHeaderFixup(int nInstanceId)
	{
		using SPIisWebSite sPIisWebSite = new SPIisWebSite(nInstanceId);
		using SPIisVirtualDirectory sPIisVirtualDirectory = sPIisWebSite.RootVirtualDirectory;
		SPProvisioningAssistant.AddCustomHeaders(sPIisVirtualDirectory, enableClientIntegration: true);
		sPIisVirtualDirectory.Update();
	}

	public static void MajorIisWebSiteFixUp(int nInstanceId, bool adminSite)
	{
		using SPIisWebSite sPIisWebSite = new SPIisWebSite(nInstanceId);
		string strB = "SharePoint Central Administration v3";
		string serverComment = "SharePoint Central Administration v4";
		if (adminSite && string.Compare(sPIisWebSite.ServerComment, strB, StringComparison.OrdinalIgnoreCase) == 0)
		{
			sPIisWebSite.ServerComment = serverComment;
			sPIisWebSite.Update();
		}
		string[] names = new string[3] { "_vti_bin", "_layouts", "_controltemplates" };
		string[] names2 = new string[2] { "inc", "images" };
		string[] names3 = new string[2] { "_vti_adm", "_admin" };
		foreach (Application item in (ConfigurationElementCollectionBase<Application>)(object)sPIisWebSite.CurrentSite.Applications)
		{
			foreach (VirtualDirectory item2 in (ConfigurationElementCollectionBase<VirtualDirectory>)(object)item.VirtualDirectories)
			{
				FixMajorVersionInVirtualDirectory(sPIisWebSite, item2, names);
				if (adminSite)
				{
					FixMajorVersionInVirtualDirectory(sPIisWebSite, item2, names3);
				}
				if (string.Compare("/_layouts", item2.Path, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					FixMajorVersionInVirtualDirectory(sPIisWebSite, item2, names2);
				}
			}
		}
	}

	private static void FixMajorVersionInVirtualDirectory(SPIisWebSite iiswebsite, VirtualDirectory virtualDirectory, string[] names)
	{
		foreach (string text in names)
		{
			if (string.Compare("/" + text, virtualDirectory.Path, StringComparison.InvariantCultureIgnoreCase) == 0 && virtualDirectory != null)
			{
				string physicalPath = virtualDirectory.PhysicalPath;
				if (physicalPath != null && physicalPath.Contains("12"))
				{
					physicalPath = physicalPath.Replace("12", 16.ToString(CultureInfo.InvariantCulture));
					virtualDirectory.PhysicalPath = physicalPath;
					iiswebsite.CurrentServerManager.CommitChanges();
				}
			}
		}
	}
}
