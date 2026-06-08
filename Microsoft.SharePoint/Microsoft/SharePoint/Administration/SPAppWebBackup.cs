using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001D90 RID: 7568
	internal class SPAppWebBackup
	{
		// Token: 0x06012B00 RID: 76544 RVA: 0x007276CB File Offset: 0x007258CB
		internal SPAppWebBackup(SPWeb appWeb)
		{
			this.appWeb = appWeb;
		}

		// Token: 0x06012B01 RID: 76545 RVA: 0x007276DC File Offset: 0x007258DC
		internal void CreateCopy(string newName)
		{
			string name = this.appWeb.Name;
			ULS.SendTraceTag(3768899U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Creating a copy of web {0} to {1}", new object[] { name, newName });
			using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory())
			{
				temporaryDirectory.EnsureDirectoryExists();
				this.ExportToFile(temporaryDirectory.FullPath + "\\prime.cab", this.appWeb);
				this.ImportFromFile(temporaryDirectory.FullPath + "\\prime.cab", newName);
			}
		}

		// Token: 0x06012B02 RID: 76546 RVA: 0x00727778 File Offset: 0x00725978
		internal void ExportToFile(string fullPath)
		{
			this.ExportToFile(fullPath, this.appWeb);
		}

		// Token: 0x06012B03 RID: 76547 RVA: 0x00727788 File Offset: 0x00725988
		internal void ExportToFile(string fullPath, List<string> webRelativeFileUrls)
		{
			SPExportSettings spexportSettings = this.CreateExportSettings(fullPath, this.appWeb);
			foreach (string text in webRelativeFileUrls)
			{
				SPExportObject spexportObject = new SPExportObject();
				spexportObject.Url = this.appWeb.ServerRelativeUrl + '/' + text;
				spexportObject.Type = SPDeploymentObjectType.File;
				ULS.SendTraceTag(3768900U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Adding file {0} to export package '{1}'", new object[] { spexportObject.Url, fullPath });
				spexportSettings.ExportObjects.Add(spexportObject);
			}
			string name = this.appWeb.Name;
			ULS.SendTraceTag(3768901U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Ready to export files of web {0} to '{1}'", new object[] { name, fullPath });
			using (SPExport spexport = new SPExport(spexportSettings))
			{
				spexport.Run();
			}
			ULS.SendTraceTag(3768902U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Completed export of files of web {0}", new object[] { name });
		}

		// Token: 0x06012B04 RID: 76548 RVA: 0x007278C8 File Offset: 0x00725AC8
		private void ExportToFile(string fullPath, SPWeb web)
		{
			SPExportSettings spexportSettings = this.CreateExportSettings(fullPath, web);
			SPExportObject spexportObject = new SPExportObject();
			spexportObject.Id = web.ID;
			spexportObject.Type = SPDeploymentObjectType.Web;
			spexportObject.ExcludeChildren = false;
			spexportSettings.ExportObjects.Add(spexportObject);
			string name = web.Name;
			ULS.SendTraceTag(3768903U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Ready to export web {0} to '{1}'", new object[] { name, fullPath });
			using (SPExport spexport = new SPExport(spexportSettings))
			{
				spexport.Run();
			}
			ULS.SendTraceTag(3768904U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Completed export of {0}", new object[] { name });
		}

		// Token: 0x06012B05 RID: 76549 RVA: 0x0072798C File Offset: 0x00725B8C
		private SPExportSettings CreateExportSettings(string fullPath, SPWeb web)
		{
			string directoryName = Path.GetDirectoryName(fullPath);
			string fileName = Path.GetFileName(fullPath);
			return new SPExportSettings(new Uri(web.Site.Url), directoryName, fileName)
			{
				ExportMethod = SPExportMethodType.ExportAll,
				OverwriteExistingDataFile = true,
				LogFilePath = Path.Combine(directoryName, "\\log"),
				HaltOnNonfatalError = true,
				HaltOnWarning = true,
				ExcludeDependencies = true,
				AllowApps = true,
				IncludeSecurity = SPIncludeSecurity.All,
				FileMaxSize = SPAppWebBackup.MaxCabSize
			};
		}

		// Token: 0x06012B06 RID: 76550 RVA: 0x00727A10 File Offset: 0x00725C10
		private void ImportFromFile(string fullPath, string newWebName)
		{
			string directoryName = Path.GetDirectoryName(fullPath);
			string fileName = Path.GetFileName(fullPath);
			SPAppWebBackup.ImportFromFile(this.appWeb.Site, this.appWeb.ParentWeb, newWebName, directoryName, fileName, false, true);
		}

		// Token: 0x06012B07 RID: 76551 RVA: 0x00727A4C File Offset: 0x00725C4C
		internal static void ImportFromFile(SPSite site, SPWeb parentWeb, string targetWebName, string importFolder, string importFileName, bool preserveIds, bool doWebRename)
		{
			SPImportSettings spimportSettings = new SPImportSettings(new Uri(site.Url), importFolder, importFileName);
			spimportSettings.LogFilePath = Path.Combine(importFolder, "\\log");
			spimportSettings.WebUrl = parentWeb.Url;
			spimportSettings.HaltOnNonfatalError = true;
			spimportSettings.HaltOnWarning = true;
			spimportSettings.AllowApps = true;
			spimportSettings.RetainObjectIdentity = preserveIds;
			spimportSettings.IncludeSecurity = SPIncludeSecurity.All;
			spimportSettings.UserInfoDateTime = SPImportUserInfoDateTimeOption.ImportAll;
			spimportSettings.UseSecurityMappingDirectly = true;
			ULS.SendTraceTag(3768905U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Ready to import to {0}", new object[] { targetWebName });
			using (SPImport spimport = new SPImport(spimportSettings))
			{
				if (doWebRename)
				{
					SPAppWebBackup.WebRenamer webRenamer = new SPAppWebBackup.WebRenamer(targetWebName);
					spimport.Started += webRenamer.OnStartedRenameToCopy;
				}
				spimport.Run();
			}
			ULS.SendTraceTag(3768906U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Completed import of {0}", new object[] { targetWebName });
		}

		// Token: 0x0400C538 RID: 50488
		private SPWeb appWeb;

		// Token: 0x0400C539 RID: 50489
		private static int MaxCabSize = 49;

		// Token: 0x02001D91 RID: 7569
		private class WebRenamer
		{
			// Token: 0x06012B09 RID: 76553 RVA: 0x00727B55 File Offset: 0x00725D55
			public WebRenamer(string newTargetName)
			{
				this.newTargetName = newTargetName;
			}

			// Token: 0x06012B0A RID: 76554 RVA: 0x00727B64 File Offset: 0x00725D64
			internal void OnStartedRenameToCopy(object sender, SPDeploymentEventArgs args)
			{
				SPImportObjectCollection rootObjects = args.RootObjects;
				if (rootObjects.Count == 1)
				{
					SPImportObject spimportObject = rootObjects[0];
					ULS.SendTraceTag(3768907U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Reparenting rootObject from {0} to {1}", new object[] { spimportObject.TargetName, this.newTargetName });
					spimportObject.TargetName = this.newTargetName;
					return;
				}
				ULS.SendTraceTag(3768908U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Not reparenting because no objects were provided, probably because RetainObjectIdentity = true.");
			}

			// Token: 0x0400C53A RID: 50490
			private string newTargetName;
		}
	}
}
