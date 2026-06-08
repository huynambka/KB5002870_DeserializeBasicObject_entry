using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200176A RID: 5994
	internal abstract class DataFileManager
	{
		// Token: 0x0600F84A RID: 63562 RVA: 0x00610D1C File Offset: 0x0060EF1C
		public DataFileManager(SPDeploymentSettings settings)
		{
			this.m_deploymentSettings = settings;
		}

		// Token: 0x17004CA3 RID: 19619
		// (get) Token: 0x0600F84B RID: 63563 RVA: 0x00610D2C File Offset: 0x0060EF2C
		public string CompressedFile
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_compressedFile))
				{
					if (string.IsNullOrEmpty(this.m_deploymentSettings.FileLocation))
					{
						this.m_compressedFile = Path.Combine(Directory.GetCurrentDirectory(), this.m_deploymentSettings.BaseFileName);
					}
					else
					{
						this.m_compressedFile = Path.Combine(Path.GetFullPath(this.m_deploymentSettings.FileLocation), this.m_deploymentSettings.BaseFileName);
					}
				}
				return this.m_compressedFile;
			}
		}

		// Token: 0x17004CA4 RID: 19620
		// (get) Token: 0x0600F84C RID: 63564 RVA: 0x00610DA1 File Offset: 0x0060EFA1
		public SPDeploymentSettings DeploymentSettings
		{
			get
			{
				return this.m_deploymentSettings;
			}
		}

		// Token: 0x17004CA5 RID: 19621
		// (get) Token: 0x0600F84D RID: 63565 RVA: 0x00610DAC File Offset: 0x0060EFAC
		public string DataFilePath
		{
			get
			{
				if (this.m_dataFilePath == null)
				{
					if (this.DeploymentSettings.FileCompression)
					{
						this.m_dataFilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
					}
					else
					{
						this.m_dataFilePath = (string.IsNullOrEmpty(this.DeploymentSettings.FileLocation) ? Directory.GetCurrentDirectory() : Path.GetFullPath(this.DeploymentSettings.FileLocation));
					}
				}
				return this.m_dataFilePath;
			}
		}

		// Token: 0x17004CA6 RID: 19622
		// (get) Token: 0x0600F84E RID: 63566 RVA: 0x00610E28 File Offset: 0x0060F028
		public FileInfo ExportSettingsFile
		{
			get
			{
				if (this.m_exportSettingsFile == null)
				{
					this.m_exportSettingsFile = new FileInfo(Path.Combine(this.DataFilePath, "ExportSettings.xml"));
				}
				return this.m_exportSettingsFile;
			}
		}

		// Token: 0x17004CA7 RID: 19623
		// (get) Token: 0x0600F84F RID: 63567 RVA: 0x00610E53 File Offset: 0x0060F053
		public FileInfo FileMapFile
		{
			get
			{
				if (this.m_fileMapFile == null)
				{
					this.m_fileMapFile = new FileInfo(Path.Combine(this.DataFilePath, "FileMap.xml"));
				}
				return this.m_fileMapFile;
			}
		}

		// Token: 0x17004CA8 RID: 19624
		// (get) Token: 0x0600F850 RID: 63568 RVA: 0x00610E80 File Offset: 0x0060F080
		public FileInfo SystemDataFile
		{
			get
			{
				if (this.m_systemDataFile == null)
				{
					string text = DataFileManager.SafePathCombine(this.DataFilePath, "SystemData.xml");
					this.m_systemDataFile = new FileInfo(text);
				}
				return this.m_systemDataFile;
			}
		}

		// Token: 0x17004CA9 RID: 19625
		// (get) Token: 0x0600F851 RID: 63569 RVA: 0x00610EB8 File Offset: 0x0060F0B8
		public FileInfo RootObjectMapFile
		{
			get
			{
				if (this.m_rootObjectMapFile == null)
				{
					string text = DataFileManager.SafePathCombine(this.DataFilePath, "RootObjectMap.xml");
					this.m_rootObjectMapFile = new FileInfo(text);
				}
				return this.m_rootObjectMapFile;
			}
		}

		// Token: 0x17004CAA RID: 19626
		// (get) Token: 0x0600F852 RID: 63570 RVA: 0x00610EF0 File Offset: 0x0060F0F0
		public FileInfo LookupListMapFile
		{
			get
			{
				if (this.m_lookupListMapFile == null)
				{
					string text = DataFileManager.SafePathCombine(this.DataFilePath, "LookupListMap.xml");
					this.m_lookupListMapFile = new FileInfo(text);
				}
				return this.m_lookupListMapFile;
			}
		}

		// Token: 0x17004CAB RID: 19627
		// (get) Token: 0x0600F853 RID: 63571 RVA: 0x00610F28 File Offset: 0x0060F128
		public FileInfo UserGroupMapFile
		{
			get
			{
				if (this.m_userGroupMapFile == null)
				{
					string text = DataFileManager.SafePathCombine(this.DataFilePath, "UserGroup.xml");
					this.m_userGroupMapFile = new FileInfo(text);
				}
				return this.m_userGroupMapFile;
			}
		}

		// Token: 0x17004CAC RID: 19628
		// (get) Token: 0x0600F854 RID: 63572 RVA: 0x00610F60 File Offset: 0x0060F160
		public List<string> ManifestFiles
		{
			get
			{
				if (this.m_manifestFiles == null)
				{
					this.m_manifestFiles = new List<string>();
				}
				return this.m_manifestFiles;
			}
		}

		// Token: 0x17004CAD RID: 19629
		// (get) Token: 0x0600F855 RID: 63573 RVA: 0x00610F7B File Offset: 0x0060F17B
		// (set) Token: 0x0600F856 RID: 63574 RVA: 0x00610F83 File Offset: 0x0060F183
		protected int NextManifestFileId
		{
			get
			{
				return this.m_nextManifestFileId;
			}
			set
			{
				this.m_nextManifestFileId = value;
			}
		}

		// Token: 0x17004CAE RID: 19630
		// (get) Token: 0x0600F857 RID: 63575 RVA: 0x00610F8C File Offset: 0x0060F18C
		public string ExportSettingsFileName
		{
			get
			{
				return "ExportSettings.xml";
			}
		}

		// Token: 0x17004CAF RID: 19631
		// (get) Token: 0x0600F858 RID: 63576 RVA: 0x00610F93 File Offset: 0x0060F193
		public string FileMapFileName
		{
			get
			{
				return "FileMap.xml";
			}
		}

		// Token: 0x17004CB0 RID: 19632
		// (get) Token: 0x0600F859 RID: 63577 RVA: 0x00610F9A File Offset: 0x0060F19A
		public string SystemDataFileName
		{
			get
			{
				return "SystemData.xml";
			}
		}

		// Token: 0x17004CB1 RID: 19633
		// (get) Token: 0x0600F85A RID: 63578 RVA: 0x00610FA1 File Offset: 0x0060F1A1
		public string RootObjectMapFileName
		{
			get
			{
				return "RootObjectMap.xml";
			}
		}

		// Token: 0x17004CB2 RID: 19634
		// (get) Token: 0x0600F85B RID: 63579 RVA: 0x00610FA8 File Offset: 0x0060F1A8
		public string LookupListMapFileName
		{
			get
			{
				return "LookupListMap.xml";
			}
		}

		// Token: 0x17004CB3 RID: 19635
		// (get) Token: 0x0600F85C RID: 63580 RVA: 0x00610FAF File Offset: 0x0060F1AF
		public string UserGroupMapFileName
		{
			get
			{
				return "UserGroup.xml";
			}
		}

		// Token: 0x0600F85D RID: 63581
		public abstract void Initialize();

		// Token: 0x0600F85E RID: 63582
		public abstract FileInfo GetNextManifestFile();

		// Token: 0x0600F85F RID: 63583
		public abstract Stream GetNextManifestStream();

		// Token: 0x0600F860 RID: 63584 RVA: 0x00610FB6 File Offset: 0x0060F1B6
		public void CreateTempDirectory(bool allowCurrentUserWriteAccess)
		{
			DataFileManager.CreateDirectoryAsProcessAccount(this.DataFilePath, allowCurrentUserWriteAccess);
		}

		// Token: 0x0600F861 RID: 63585 RVA: 0x00610FC4 File Offset: 0x0060F1C4
		public void DeleteTempDirectory()
		{
			for (int i = 1; i <= 3; i++)
			{
				if (this.DeploymentSettings.FileCompression)
				{
					try
					{
						DataFileManager.DeleteDirectoryAsProcessAccount(this.DataFilePath);
						break;
					}
					catch (Exception ex)
					{
						if (this.DeploymentSettings != null)
						{
							this.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
						}
						Thread.Sleep(i * 1000);
					}
				}
			}
		}

		// Token: 0x0600F862 RID: 63586 RVA: 0x0061111C File Offset: 0x0060F31C
		public static void CreateDirectoryAsProcessAccount(string strDir, bool allowCurrentUserWriteAccess)
		{
			SecurityIdentifier currentUser = WindowsIdentity.GetCurrent().User;
			SecurityContext.RunAsProcess(delegate
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
				try
				{
					directoryInfo.Create();
				}
				catch (IOException)
				{
					throw new SPException(SPResource.GetString("CannotCreateTempFolder", new object[] { strDir }));
				}
				if (!WindowsIdentity.GetCurrent().User.Equals(currentUser))
				{
					DirectorySecurity accessControl = directoryInfo.GetAccessControl();
					accessControl.SetAccessRuleProtection(true, false);
					accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(currentUser, allowCurrentUserWriteAccess ? FileSystemRights.FullControl : FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					directoryInfo.SetAccessControl(accessControl);
				}
			});
		}

		// Token: 0x0600F863 RID: 63587 RVA: 0x00611190 File Offset: 0x0060F390
		public static void DeleteDirectoryAsProcessAccount(string strDir)
		{
			SecurityContext.RunAsProcess(delegate
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
				if (directoryInfo.Exists)
				{
					directoryInfo.Delete(true);
				}
			});
		}

		// Token: 0x0600F864 RID: 63588 RVA: 0x006111DC File Offset: 0x0060F3DC
		internal static string SafePathCombine(string firstPath, string secondPath)
		{
			string path = null;
			SecurityContext.RunAsProcess(delegate
			{
				path = Path.Combine(firstPath, secondPath);
			});
			return path;
		}

		// Token: 0x0600F865 RID: 63589 RVA: 0x0061121C File Offset: 0x0060F41C
		public Stream FileStreamFromDataFile(string dataFileName)
		{
			string text;
			return this.FileStreamFromDataFile(dataFileName, out text, true);
		}

		// Token: 0x0600F866 RID: 63590 RVA: 0x00611234 File Offset: 0x0060F434
		public Stream FileStreamFromDataFile(string dataFileName, out string contentMD5, bool logIfNotExist = true)
		{
			Stream stream = null;
			contentMD5 = string.Empty;
			if (this.DeploymentSettings.UseBlob != BlobType.None)
			{
				try
				{
					DateTimeOffset? dateTimeOffset;
					long num;
					this.DeploymentSettings.AzureHelper.DownloadToStreamRequireSnapshot(null, this.DeploymentSettings.AzureContainerManifestUri, dataFileName, out stream, out dateTimeOffset, out contentMD5, out num);
					this.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Important, null, string.Format(CultureInfo.InvariantCulture, "Downloaded {0}: SnapShotTime == {1}; MD5 == {2}; Size == {3} bytes", new object[] { dataFileName, dateTimeOffset, contentMD5, num }));
				}
				catch (Exception ex)
				{
					if (logIfNotExist)
					{
						this.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Error, null, string.Format("Unable to download {0} with exception '{1}'", dataFileName, ex.Message));
					}
					if (stream != null)
					{
						stream.Close();
					}
					return null;
				}
				return stream;
			}
			string text = DataFileManager.SafePathCombine(this.DataFilePath, dataFileName);
			FileInfo fileInfo = new FileInfo(text);
			if (!fileInfo.Exists)
			{
				return null;
			}
			stream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
			return stream;
		}

		// Token: 0x04009A03 RID: 39427
		internal const string g_ExportSettingsFileName = "ExportSettings.xml";

		// Token: 0x04009A04 RID: 39428
		internal const string g_FileMapFileName = "FileMap.xml";

		// Token: 0x04009A05 RID: 39429
		internal const string g_SystemDataFileName = "SystemData.xml";

		// Token: 0x04009A06 RID: 39430
		internal const string g_RootObjectMapFileName = "RootObjectMap.xml";

		// Token: 0x04009A07 RID: 39431
		internal const string g_LookupListMapFileName = "LookupListMap.xml";

		// Token: 0x04009A08 RID: 39432
		internal const string g_UserGroupMapFileName = "UserGroup.xml";

		// Token: 0x04009A09 RID: 39433
		private string m_compressedFile;

		// Token: 0x04009A0A RID: 39434
		private string m_dataFilePath;

		// Token: 0x04009A0B RID: 39435
		private FileInfo m_exportSettingsFile;

		// Token: 0x04009A0C RID: 39436
		private List<string> m_manifestFiles;

		// Token: 0x04009A0D RID: 39437
		private int m_nextManifestFileId;

		// Token: 0x04009A0E RID: 39438
		private FileInfo m_fileMapFile;

		// Token: 0x04009A0F RID: 39439
		private FileInfo m_systemDataFile;

		// Token: 0x04009A10 RID: 39440
		private FileInfo m_rootObjectMapFile;

		// Token: 0x04009A11 RID: 39441
		private FileInfo m_lookupListMapFile;

		// Token: 0x04009A12 RID: 39442
		private FileInfo m_userGroupMapFile;

		// Token: 0x04009A13 RID: 39443
		private SPDeploymentSettings m_deploymentSettings;
	}
}
