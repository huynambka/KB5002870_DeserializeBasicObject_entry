using System;
using System.Collections;
using System.IO;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200178C RID: 6028
	internal class ImportDataFileManager : DataFileManager
	{
		// Token: 0x0600FA0F RID: 64015 RVA: 0x00622C91 File Offset: 0x00620E91
		public ImportDataFileManager(SPImportSettings settings)
			: base(settings)
		{
			this.m_fileMap = new Hashtable();
		}

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x0600FA10 RID: 64016 RVA: 0x00622CA8 File Offset: 0x00620EA8
		// (remove) Token: 0x0600FA11 RID: 64017 RVA: 0x00622CE0 File Offset: 0x00620EE0
		public event EventHandler<SPDeploymentGetDataFileEventArgs> GetDataFile;

		// Token: 0x0600FA12 RID: 64018 RVA: 0x00622D15 File Offset: 0x00620F15
		internal void OnGetDataFile(SPDeploymentGetDataFileEventArgs e)
		{
			if (this.GetDataFile != null)
			{
				this.GetDataFile(this, e);
			}
		}

		// Token: 0x0600FA13 RID: 64019 RVA: 0x00622D2C File Offset: 0x00620F2C
		public override void Initialize()
		{
			this.VerifyDataFileLocation();
			if (base.DeploymentSettings.FileCompression)
			{
				base.CreateTempDirectory(false);
			}
		}

		// Token: 0x0600FA14 RID: 64020 RVA: 0x00622D48 File Offset: 0x00620F48
		public override FileInfo GetNextManifestFile()
		{
			FileInfo fileInfo = null;
			if (base.NextManifestFileId < base.ManifestFiles.Count)
			{
				string text = base.ManifestFiles[base.NextManifestFileId];
				fileInfo = new FileInfo(Path.Combine(base.DataFilePath, text));
				base.NextManifestFileId++;
			}
			return fileInfo;
		}

		// Token: 0x0600FA15 RID: 64021 RVA: 0x00622DA0 File Offset: 0x00620FA0
		public override Stream GetNextManifestStream()
		{
			Stream stream = null;
			if (base.NextManifestFileId < base.ManifestFiles.Count)
			{
				string text = base.ManifestFiles[base.NextManifestFileId];
				string text2;
				stream = base.FileStreamFromDataFile(text, out text2, true);
				base.NextManifestFileId++;
				if (this.GetDataFile != null)
				{
					this.OnGetDataFile(new SPDeploymentGetDataFileEventArgs(text, text2));
				}
			}
			return stream;
		}

		// Token: 0x0600FA16 RID: 64022 RVA: 0x00622E30 File Offset: 0x00621030
		public void Uncompress(SPRequest request)
		{
			if (base.DeploymentSettings.FileCompression)
			{
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						request.ExtractFilesFromCabinet(this.DataFilePath, this.CompressedFile);
					});
				}
				catch (SPException ex)
				{
					base.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Error, ex.Message);
					base.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
					string @string = SPResource.GetString("FailedToUncompressCab", new object[0]);
					SPException ex2 = new SPException(@string, ex);
					throw ex2;
				}
			}
		}

		// Token: 0x0600FA17 RID: 64023 RVA: 0x00622ED8 File Offset: 0x006210D8
		public bool FileExists(string filename)
		{
			return this.m_fileMap[filename] != null;
		}

		// Token: 0x0600FA18 RID: 64024 RVA: 0x00622EEC File Offset: 0x006210EC
		private void VerifyDataFileLocation()
		{
			if (base.DeploymentSettings.FileCompression)
			{
				this.VerifyFileLocation();
				return;
			}
			this.VerifyDirectoryLocation();
		}

		// Token: 0x0600FA19 RID: 64025 RVA: 0x00622F08 File Offset: 0x00621108
		private void VerifyFileLocation()
		{
			FileInfo fileInfo = new FileInfo(base.CompressedFile);
			if (fileInfo.Exists)
			{
				FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read);
				fileStream.Close();
				return;
			}
			string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.CompressedFile });
			throw new FileNotFoundException(@string);
		}

		// Token: 0x0600FA1A RID: 64026 RVA: 0x00622F60 File Offset: 0x00621160
		private void VerifyDirectoryLocation()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(base.DataFilePath);
			if (!directoryInfo.Exists)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { base.DataFilePath });
				throw new FileNotFoundException(@string);
			}
		}

		// Token: 0x04009AA9 RID: 39593
		private Hashtable m_fileMap;
	}
}
