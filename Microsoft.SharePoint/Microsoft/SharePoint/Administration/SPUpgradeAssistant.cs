using System;
using System.Globalization;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C80 RID: 3200
	internal static class SPUpgradeAssistant
	{
		// Token: 0x06008953 RID: 35155 RVA: 0x003CD7C8 File Offset: 0x003CB9C8
		public static void CustomHeaderFixup(int nInstanceId)
		{
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(nInstanceId))
			{
				using (SPIisVirtualDirectory rootVirtualDirectory = spiisWebSite.RootVirtualDirectory)
				{
					SPProvisioningAssistant.AddCustomHeaders(rootVirtualDirectory, true);
					rootVirtualDirectory.Update();
				}
			}
		}

		// Token: 0x06008954 RID: 35156 RVA: 0x003CD824 File Offset: 0x003CBA24
		public static void MajorIisWebSiteFixUp(int nInstanceId, bool adminSite)
		{
			using (SPIisWebSite spiisWebSite = new SPIisWebSite(nInstanceId))
			{
				string text = "SharePoint Central Administration v3";
				string text2 = "SharePoint Central Administration v4";
				if (adminSite && string.Compare(spiisWebSite.ServerComment, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					spiisWebSite.ServerComment = text2;
					spiisWebSite.Update();
				}
				string[] array = new string[] { "_vti_bin", "_layouts", "_controltemplates" };
				string[] array2 = new string[] { "inc", "images" };
				string[] array3 = new string[] { "_vti_adm", "_admin" };
				foreach (Application application in spiisWebSite.CurrentSite.Applications)
				{
					foreach (VirtualDirectory virtualDirectory in application.VirtualDirectories)
					{
						SPUpgradeAssistant.FixMajorVersionInVirtualDirectory(spiisWebSite, virtualDirectory, array);
						if (adminSite)
						{
							SPUpgradeAssistant.FixMajorVersionInVirtualDirectory(spiisWebSite, virtualDirectory, array3);
						}
						if (string.Compare("/_layouts", virtualDirectory.Path, StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							SPUpgradeAssistant.FixMajorVersionInVirtualDirectory(spiisWebSite, virtualDirectory, array2);
						}
					}
				}
			}
		}

		// Token: 0x06008955 RID: 35157 RVA: 0x003CD9B8 File Offset: 0x003CBBB8
		private static void FixMajorVersionInVirtualDirectory(SPIisWebSite iiswebsite, VirtualDirectory virtualDirectory, string[] names)
		{
			foreach (string text in names)
			{
				if (string.Compare("/" + text, virtualDirectory.Path, StringComparison.InvariantCultureIgnoreCase) == 0 && virtualDirectory != null)
				{
					string text2 = virtualDirectory.PhysicalPath;
					if (text2 != null && text2.Contains("12"))
					{
						text2 = text2.Replace("12", 16.ToString(CultureInfo.InvariantCulture));
						virtualDirectory.PhysicalPath = text2;
						iiswebsite.CurrentServerManager.CommitChanges();
					}
				}
			}
		}

		// Token: 0x04004D57 RID: 19799
		private const string STS_FILTER_NAME = "stsfltr";
	}
}
