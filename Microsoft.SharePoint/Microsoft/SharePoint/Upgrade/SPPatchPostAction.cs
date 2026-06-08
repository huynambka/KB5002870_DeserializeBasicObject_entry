using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003088 RID: 12424
	internal class SPPatchPostAction
	{
		// Token: 0x0601E11A RID: 123162 RVA: 0x00A63DA0 File Offset: 0x00A61FA0
		public static void ExecuteAll()
		{
			ULS.SendTraceTag(963013473U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Patch Post Actions: executing ApplyApplicationContentToLocalServerNoDatabaseAccess");
			SPPatchPostAction.ApplyApplicationContentToLocalServerNoDatabaseAccess();
			ULS.SendTraceTag(1635202157U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Patch Post Actions: executing SecureResources");
			SPPatchPostAction.SecureResources();
			ULS.SendTraceTag(1635202158U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Patch Post Actions: Successfully finished.");
		}

		// Token: 0x0601E11B RID: 123163 RVA: 0x00A63DFC File Offset: 0x00A61FFC
		private static List<SPIisWebSite> GetLocalIisWebSitesNoDatabaseAccess()
		{
			List<SPIisWebSite> list = new List<SPIisWebSite>();
			ULS.SendTraceTag(963013474U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Searching for local SharePoint IIS web sites.");
			using (ServerManager serverManager = new ServerManager())
			{
				foreach (Site site in serverManager.Sites)
				{
					int num = (int)site.Id;
					if (num != -1)
					{
						Version buildVersionOnIisWebSite = SPProvisioningAssistant.GetBuildVersionOnIisWebSite(num);
						if (buildVersionOnIisWebSite != null && buildVersionOnIisWebSite.Major == 16)
						{
							string name = site.Name;
							ULS.SendTraceTag(963013475U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found local SharePoint IIS web site, instance = [{0}] and comment = [{1}].", new object[] { num, name });
							list.Add(new SPIisWebSite(num)
							{
								ServerComment = name
							});
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0601E11C RID: 123164 RVA: 0x00A63F04 File Offset: 0x00A62104
		private static void ApplyApplicationContentToLocalServerNoDatabaseAccess()
		{
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			foreach (SPIisWebSite spiisWebSite in SPPatchPostAction.GetLocalIisWebSitesNoDatabaseAccess())
			{
				using (spiisWebSite)
				{
					DirectoryInfo rootVirtualDirectoryPhysicalPath = spiisWebSite.GetRootVirtualDirectoryPhysicalPath();
					if (SPUtilityInternal.StsCompareStrings(spiisWebSite.ServerComment, SPConstants.AdminSiteName))
					{
						ULS.SendTraceTag(963013476U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Copying admin application content to local SharePoint IIS web site [{0}].", new object[] { spiisWebSite.ServerComment });
						SPAdministrationWebApplication.CopyAdminAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.IfOlder);
						SPAdministrationWebApplication.CopyAdminAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.FileHash);
					}
					ULS.SendTraceTag(963013477U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Copying application content to local SharePoint IIS web site [{0}].", new object[] { spiisWebSite.ServerComment });
					SPWebApplication.CopyAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.IfOlder);
					SPWebApplication.CopyAppDomainDirectories(rootVirtualDirectoryPhysicalPath, SPProvisioningAssistant.OverwriteSetting.FileHash);
					string text = rootVirtualDirectoryPhysicalPath + "\\web.config";
					ULS.SendTraceTag(963013478U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Merging web.config file at [{0}].", new object[] { text });
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(text);
					ULS.SendTraceTag(4318938U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPPatchPostAction.ApplyApplicationContentToLocalServerNoDatabaseAccess: Merging web.config for file '{0}'.", new object[] { text });
					SPAspConfigurationFile.MergeWebConfig(xmlDocument);
					xmlDocument.Save(text);
				}
			}
		}

		// Token: 0x0601E11D RID: 123165 RVA: 0x00A640A4 File Offset: 0x00A622A4
		internal static void ProgressUpdateEvent(object sender, SPResourceAccessUpdateArgs args)
		{
			ULS.SendTraceTag(1635202159U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, args.Message);
		}

		// Token: 0x0601E11E RID: 123166 RVA: 0x00A640BD File Offset: 0x00A622BD
		private static void SecureResources()
		{
			SPResourceAccess.SecureResources(SPServer.LocalServerRole == SPServerRole.SingleServer, new EventHandler<SPResourceAccessUpdateArgs>(SPPatchPostAction.ProgressUpdateEvent));
		}

		// Token: 0x040191B2 RID: 102834
		internal static readonly string s_W3SVC = "IIS://localhost/w3svc";
	}
}
