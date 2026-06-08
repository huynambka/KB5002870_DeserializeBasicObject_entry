using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPAppWebBackup
{
	private class WebRenamer
	{
		private string newTargetName;

		public WebRenamer(string newTargetName)
		{
			this.newTargetName = newTargetName;
		}

		internal void OnStartedRenameToCopy(object sender, SPDeploymentEventArgs args)
		{
			SPImportObjectCollection rootObjects = args.RootObjects;
			if (rootObjects.Count == 1)
			{
				SPImportObject sPImportObject = rootObjects[0];
				ULS.SendTraceTag(3768907u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Reparenting rootObject from {0} to {1}", sPImportObject.TargetName, newTargetName);
				sPImportObject.TargetName = newTargetName;
			}
			else
			{
				ULS.SendTraceTag(3768908u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Not reparenting because no objects were provided, probably because RetainObjectIdentity = true.");
			}
		}
	}

	private SPWeb appWeb;

	private static int MaxCabSize = 49;

	internal SPAppWebBackup(SPWeb appWeb)
	{
		this.appWeb = appWeb;
	}

	internal void CreateCopy(string newName)
	{
		string name = appWeb.Name;
		ULS.SendTraceTag(3768899u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Creating a copy of web {0} to {1}", name, newName);
		using TemporaryDirectory temporaryDirectory = new TemporaryDirectory();
		temporaryDirectory.EnsureDirectoryExists();
		ExportToFile(temporaryDirectory.FullPath + "\\prime.cab", appWeb);
		ImportFromFile(temporaryDirectory.FullPath + "\\prime.cab", newName);
	}

	internal void ExportToFile(string fullPath)
	{
		ExportToFile(fullPath, appWeb);
	}

	internal void ExportToFile(string fullPath, List<string> webRelativeFileUrls)
	{
		SPExportSettings sPExportSettings = CreateExportSettings(fullPath, appWeb);
		foreach (string webRelativeFileUrl in webRelativeFileUrls)
		{
			SPExportObject sPExportObject = new SPExportObject();
			sPExportObject.Url = appWeb.ServerRelativeUrl + '/' + webRelativeFileUrl;
			sPExportObject.Type = SPDeploymentObjectType.File;
			ULS.SendTraceTag(3768900u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Adding file {0} to export package '{1}'", sPExportObject.Url, fullPath);
			sPExportSettings.ExportObjects.Add(sPExportObject);
		}
		string name = appWeb.Name;
		ULS.SendTraceTag(3768901u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Ready to export files of web {0} to '{1}'", name, fullPath);
		using (SPExport sPExport = new SPExport(sPExportSettings))
		{
			sPExport.Run();
		}
		ULS.SendTraceTag(3768902u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Completed export of files of web {0}", name);
	}

	private void ExportToFile(string fullPath, SPWeb web)
	{
		SPExportSettings sPExportSettings = CreateExportSettings(fullPath, web);
		SPExportObject sPExportObject = new SPExportObject();
		sPExportObject.Id = web.ID;
		sPExportObject.Type = SPDeploymentObjectType.Web;
		sPExportObject.ExcludeChildren = false;
		sPExportSettings.ExportObjects.Add(sPExportObject);
		string name = web.Name;
		ULS.SendTraceTag(3768903u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Ready to export web {0} to '{1}'", name, fullPath);
		using (SPExport sPExport = new SPExport(sPExportSettings))
		{
			sPExport.Run();
		}
		ULS.SendTraceTag(3768904u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Completed export of {0}", name);
	}

	private SPExportSettings CreateExportSettings(string fullPath, SPWeb web)
	{
		string directoryName = Path.GetDirectoryName(fullPath);
		string fileName = Path.GetFileName(fullPath);
		SPExportSettings sPExportSettings = new SPExportSettings(new Uri(web.Site.Url), directoryName, fileName);
		sPExportSettings.ExportMethod = SPExportMethodType.ExportAll;
		sPExportSettings.OverwriteExistingDataFile = true;
		sPExportSettings.LogFilePath = Path.Combine(directoryName, "\\log");
		sPExportSettings.HaltOnNonfatalError = true;
		sPExportSettings.HaltOnWarning = true;
		sPExportSettings.ExcludeDependencies = true;
		sPExportSettings.AllowApps = true;
		sPExportSettings.IncludeSecurity = SPIncludeSecurity.All;
		sPExportSettings.FileMaxSize = MaxCabSize;
		return sPExportSettings;
	}

	private void ImportFromFile(string fullPath, string newWebName)
	{
		string directoryName = Path.GetDirectoryName(fullPath);
		string fileName = Path.GetFileName(fullPath);
		ImportFromFile(appWeb.Site, appWeb.ParentWeb, newWebName, directoryName, fileName, preserveIds: false, doWebRename: true);
	}

	internal static void ImportFromFile(SPSite site, SPWeb parentWeb, string targetWebName, string importFolder, string importFileName, bool preserveIds, bool doWebRename)
	{
		SPImportSettings sPImportSettings = new SPImportSettings(new Uri(site.Url), importFolder, importFileName);
		sPImportSettings.LogFilePath = Path.Combine(importFolder, "\\log");
		sPImportSettings.WebUrl = parentWeb.Url;
		sPImportSettings.HaltOnNonfatalError = true;
		sPImportSettings.HaltOnWarning = true;
		sPImportSettings.AllowApps = true;
		sPImportSettings.RetainObjectIdentity = preserveIds;
		sPImportSettings.IncludeSecurity = SPIncludeSecurity.All;
		sPImportSettings.UserInfoDateTime = SPImportUserInfoDateTimeOption.ImportAll;
		sPImportSettings.UseSecurityMappingDirectly = true;
		ULS.SendTraceTag(3768905u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Ready to import to {0}", targetWebName);
		using (SPImport sPImport = new SPImport(sPImportSettings))
		{
			if (doWebRename)
			{
				WebRenamer webRenamer = new WebRenamer(targetWebName);
				sPImport.Started += webRenamer.OnStartedRenameToCopy;
			}
			sPImport.Run();
		}
		ULS.SendTraceTag(3768906u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Completed import of {0}", targetWebName);
	}
}
