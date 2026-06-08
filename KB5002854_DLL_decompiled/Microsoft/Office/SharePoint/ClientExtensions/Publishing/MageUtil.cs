using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Build.Tasks.Deployment.ManifestUtilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class MageUtil
{
	private const string defaultCulture = "neutral";

	private static Version defaultVersion = new Version(1, 0, 0, 0);

	public static ApplicationManifest GenerateApplicationManifest(List<string> filesToIgnore, string appId, Version version, Processors processor, string fromDirectory)
	{
		ApplicationManifest applicationManifest = new ApplicationManifest();
		if (appId == null)
		{
			appId = "Solution1";
		}
		if (version == null)
		{
			version = defaultVersion;
		}
		if (processor == Processors.Undefined)
		{
			processor = Processors.msil;
		}
		applicationManifest.IconFile = "";
		UpdateApplicationManifest(filesToIgnore, applicationManifest, appId, version, processor, fromDirectory);
		return applicationManifest;
	}

	public static DeployManifest GenerateDeploymentManifest(string deploymentManifestPath, string appName, string appId, Version version, Processors processor, ApplicationManifest applicationManifest, string applicationManifestPath, string appCodeBase, string appProviderUrl, string minVersion, Version clientVersion)
	{
		DeployManifest deployManifest = new DeployManifest();
		deployManifest.Install = false;
		deployManifest.MapFileExtensions = true;
		deployManifest.Publisher = "DefaultPublisher";
		if (appName == null)
		{
			appName = "DefaultAppName";
		}
		if (version == null)
		{
			version = defaultVersion;
		}
		if (processor == Processors.Undefined)
		{
			processor = Processors.msil;
		}
		if (appProviderUrl == null)
		{
			appProviderUrl = "";
		}
		UpdateDeploymentManifest(deployManifest, deploymentManifestPath, appName, appId, version, processor, applicationManifest, applicationManifestPath, appCodeBase, appProviderUrl, minVersion, clientVersion);
		return deployManifest;
	}

	public static void UpdateApplicationManifest(List<string> filesToIgnore, ApplicationManifest manifest, string appId, Version version, Processors processor, string fromDirectory)
	{
		if (appId != null)
		{
			manifest.AssemblyIdentity.Name = appId;
		}
		if (version != null)
		{
			manifest.AssemblyIdentity.Version = version.ToString();
		}
		if (processor != Processors.Undefined)
		{
			manifest.AssemblyIdentity.ProcessorArchitecture = processor.ToString();
		}
		if (manifest.AssemblyIdentity.Culture == null || manifest.AssemblyIdentity.Culture.Length == 0)
		{
			manifest.AssemblyIdentity.Culture = "neutral";
		}
		SetTrustLevel(manifest);
		if (fromDirectory != null)
		{
			AppMan.AddReferences(manifest, addDeploy: false, fromDirectory, filesToIgnore, LockedFileReporter, null, null, null, new ArrayList());
			manifest.OutputMessages.Clear();
			manifest.ResolveFiles();
			manifest.UpdateFileInfo();
		}
		else
		{
			AppMan.UpdateReferenceInfo(manifest, "", null, null);
		}
	}

	public static void UpdateDeploymentManifest(DeployManifest manifest, string deploymentManifestPath, string appName, string appId, Version version, Processors processor, ApplicationManifest applicationManifest, string applicationManifestPath, string appCodeBase, string appProviderUrl, string minVersion, Version clientVersion)
	{
		manifest.Install = false;
		manifest.DisallowUrlActivation = false;
		if (appName != null)
		{
			manifest.AssemblyIdentity.Name = appId;
			if (appName.EndsWith(".app", StringComparison.Ordinal) && appName.Length > 4)
			{
				manifest.Product = appName.Substring(0, appName.Length - 4);
			}
			else
			{
				manifest.Product = appName;
			}
		}
		if (version != null)
		{
			manifest.AssemblyIdentity.Version = version.ToString();
		}
		if (processor != Processors.Undefined)
		{
			manifest.AssemblyIdentity.ProcessorArchitecture = processor.ToString();
		}
		if (manifest.AssemblyIdentity.Culture == null || manifest.AssemblyIdentity.Culture.Length == 0)
		{
			manifest.AssemblyIdentity.Culture = "neutral";
		}
		if (appProviderUrl != null)
		{
			manifest.DeploymentUrl = appProviderUrl;
		}
		if (minVersion != null)
		{
			if (minVersion != null && minVersion.Length != 0)
			{
				manifest.Install = true;
				manifest.MinimumRequiredVersion = minVersion;
			}
			else
			{
				manifest.MinimumRequiredVersion = null;
			}
		}
		if (applicationManifest != null)
		{
			SetApplicationManifestReference(manifest, deploymentManifestPath, applicationManifest, applicationManifestPath);
		}
		if (appCodeBase != null)
		{
			SetApplicationCodeBase(manifest, appCodeBase);
		}
		LobiClientInfo officeClientInfo = LobiClientUtility.GetOfficeClientInfo(clientVersion);
		if (!LobiClientUtility.IsOfficeClientVersion14(officeClientInfo))
		{
			manifest.XmlCompatibleFrameworks = new CompatibleFramework[2]
			{
				CompatibleFramework(officeClientInfo.DotNetVersion.ToString(2), "Full", officeClientInfo.DotNetRuntimeVersion.ToString(3)),
				CompatibleFramework(officeClientInfo.DotNetVersion.ToString(2), "Client", officeClientInfo.DotNetRuntimeVersion.ToString(3))
			};
		}
	}

	public static CompatibleFramework CompatibleFramework(string version, string profile, string supportedRuntime)
	{
		CompatibleFramework compatibleFramework = new CompatibleFramework();
		compatibleFramework.Version = version;
		compatibleFramework.Profile = profile;
		compatibleFramework.SupportedRuntime = supportedRuntime;
		return compatibleFramework;
	}

	public static void LockedFileReporter(string filePath)
	{
	}

	private static void SetApplicationManifestReference(DeployManifest deploymentManifest, string deploymentManifestPath, ApplicationManifest applicationManifest, string applicationManifestPath)
	{
		if (deploymentManifest == null || applicationManifest == null || deploymentManifestPath == null || applicationManifestPath == null)
		{
			return;
		}
		if (!Path.IsPathRooted(deploymentManifestPath))
		{
			deploymentManifestPath = Path.Combine(Environment.CurrentDirectory, deploymentManifestPath);
		}
		if (!Path.IsPathRooted(applicationManifestPath))
		{
			applicationManifestPath = Path.Combine(Environment.CurrentDirectory, applicationManifestPath);
		}
		string directoryName = Path.GetDirectoryName(deploymentManifestPath);
		string directoryName2 = Path.GetDirectoryName(applicationManifestPath);
		string text = applicationManifest.AssemblyIdentity.Version + "\\" + applicationManifest.AssemblyIdentity.Name + ".manifest";
		if (directoryName2.StartsWith(directoryName))
		{
			text = applicationManifestPath.Substring(directoryName.Length);
			if (text.StartsWith("\\", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1);
			}
		}
		AssemblyReference assemblyReference = new AssemblyReference(applicationManifestPath);
		assemblyReference.AssemblyIdentity = applicationManifest.AssemblyIdentity;
		deploymentManifest.AssemblyReferences.Clear();
		deploymentManifest.AssemblyReferences.Add(assemblyReference);
		deploymentManifest.EntryPoint = assemblyReference;
		deploymentManifest.ResolveFiles();
		deploymentManifest.UpdateFileInfo();
		assemblyReference.TargetPath = text;
	}

	private static void SetApplicationCodeBase(DeployManifest deploymentManifest, string appCodeBase)
	{
		if (deploymentManifest != null)
		{
			AssemblyReferenceCollection assemblyReferences = deploymentManifest.AssemblyReferences;
			AssemblyReference assemblyReference = null;
			if (assemblyReferences.Count > 0)
			{
				assemblyReference = assemblyReferences[0];
				assemblyReference.TargetPath = appCodeBase;
			}
			else
			{
				assemblyReference = new AssemblyReference(appCodeBase);
				assemblyReference.TargetPath = appCodeBase;
				assemblyReferences.Add(assemblyReference);
			}
		}
	}

	private static void SetTrustLevel(ApplicationManifest manifest)
	{
		TrustInfo trustInfo = (manifest.TrustInfo = new TrustInfo());
		trustInfo.IsFullTrust = true;
	}

	public static void SignManifest(string manifestFile, string certFile, SecureString pwd)
	{
		if (!File.Exists(manifestFile))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("MageUtilErrorManifestFileMissing"));
		}
		if (!File.Exists(certFile))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("MageUtilErrorCertificateFileMissing"));
		}
		SecurityUtilities.SignFile(certFile, pwd, null, manifestFile);
	}

	public static void SignManifest(string manifestFile, X509Certificate2 certificate)
	{
		if (!File.Exists(manifestFile))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("MageUtilErrorManifestFileMissing"));
		}
		if (certificate == null)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("MageUtilErrorCertificateObjMissing"));
		}
		SecurityUtilities.SignFile(certificate, null, manifestFile);
	}

	public static string GetReferences(SPFolder folder, string tempSrcPath)
	{
		RetrieveSrFilesForFolder(tempSrcPath, folder);
		return tempSrcPath;
	}

	public static DirectoryInfo CreateTempDirectory()
	{
		string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
		DirectorySecurity directorySecurity = new DirectorySecurity();
		directorySecurity.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().Name, FileSystemRights.FullControl, AccessControlType.Allow));
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		directoryInfo.Create(directorySecurity);
		return directoryInfo;
	}

	private static void RetrieveSrFilesForFolder(string saveToPath, SPFolder folder)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (folder == null || string.IsNullOrEmpty(saveToPath))
		{
			return;
		}
		RetrieveSrcFiles(saveToPath, folder);
		SPFolderCollection subFolders = folder.SubFolders;
		if (subFolders == null)
		{
			return;
		}
		foreach (SPFolder item in (SPBaseCollection)subFolders)
		{
			SPFolder val = item;
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(saveToPath, val.Name));
			directoryInfo.Create();
			string saveToPath2 = Path.Combine(saveToPath, directoryInfo.FullName);
			RetrieveSrFilesForFolder(saveToPath2, val);
		}
	}

	private static void RetrieveSrcFiles(string tempSrcPath, SPFolder folder)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (SPFile item in (SPBaseCollection)folder.Files)
		{
			SPFile val = item;
			string text = val.Name;
			string[] array = text.Split('.');
			if (array[array.Length - 1] == "deploy")
			{
				text = text.Remove(text.Length - 7);
			}
			if (array[array.Length - 1] != "manifest" && array[array.Length - 1] != "vsto" && array[array.Length - 1] != "oba")
			{
				using FileStream fileStream = File.Create(Path.Combine(tempSrcPath, text));
				byte[] array2 = val.OpenBinary();
				fileStream.Write(array2, 0, array2.Length);
			}
		}
	}

	public static SPFile PutFile(string srcFile, SPFolder targetFolder, string etagMatch, out bool isFileSaved)
	{
		isFileSaved = true;
		string text = SPUrlUtility.CombineUrl(targetFolder.Url, Path.GetFileName(srcFile));
		SPFile val = targetFolder.Files.Web.GetFile(text);
		using (FileStream fileStream = File.OpenRead(srcFile))
		{
			if (val == null || !val.Exists)
			{
				val = targetFolder.Files.Add(text, (Stream)fileStream);
			}
			else
			{
				try
				{
					string text2 = default(string);
					val.SaveBinary((Stream)fileStream, false, false, etagMatch, (string)null, (Stream)null, ref text2);
				}
				catch (Exception)
				{
					isFileSaved = false;
				}
			}
		}
		return val;
	}

	public static void SetDontSaveInTemplateFlag(SPFile file)
	{
		if (file.Properties.ContainsKey("DontSaveInTemplate"))
		{
			file.Properties["DontSaveInTemplate"] = true;
		}
		else
		{
			file.Properties.Add("DontSaveInTemplate", true);
		}
		file.Update();
	}
}
