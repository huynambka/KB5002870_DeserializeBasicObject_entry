using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200177C RID: 6012
	internal class ExportDataFileManager : DataFileManager
	{
		// Token: 0x0600F93F RID: 63807 RVA: 0x006179D8 File Offset: 0x00615BD8
		public ExportDataFileManager(SPExportSettings settings)
			: base(settings)
		{
			this.m_exportSettings = settings;
			this.m_nameGenerator = new SPFileNameGenerator(".dat");
		}

		// Token: 0x0600F940 RID: 63808 RVA: 0x006179F8 File Offset: 0x00615BF8
		public override void Initialize()
		{
			if (base.DeploymentSettings.UseBlob == BlobType.None)
			{
				if (base.DeploymentSettings.FileCompression)
				{
					base.CreateTempDirectory(true);
				}
				this.VerifyDataFileLocation();
				Stream stream = this.GetStream(base.ExportSettingsFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
				stream.Close();
			}
		}

		// Token: 0x0600F941 RID: 63809 RVA: 0x00617A44 File Offset: 0x00615C44
		public override FileInfo GetNextManifestFile()
		{
			string text;
			if (base.NextManifestFileId == 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}.xml", new object[] { "Manifest" });
			}
			else
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}.xml", new object[]
				{
					"Manifest",
					base.NextManifestFileId.ToString(CultureInfo.InvariantCulture)
				});
			}
			FileInfo fileInfo = new FileInfo(Path.Combine(base.DataFilePath, text));
			base.ManifestFiles.Add(text);
			base.NextManifestFileId++;
			return fileInfo;
		}

		// Token: 0x0600F942 RID: 63810 RVA: 0x00617AE4 File Offset: 0x00615CE4
		public override Stream GetNextManifestStream()
		{
			Stream stream;
			if (base.DeploymentSettings.UseBlob == BlobType.None)
			{
				FileInfo nextManifestFile = this.GetNextManifestFile();
				stream = File.Create(nextManifestFile.FullName);
			}
			else
			{
				stream = SPUtility.CreateCoordinatedStreamBuffer(0L);
			}
			return stream;
		}

		// Token: 0x0600F943 RID: 63811 RVA: 0x00617B1C File Offset: 0x00615D1C
		public Stream GetStream(FileInfo info, FileMode mode, FileAccess access, FileShare share = FileShare.ReadWrite)
		{
			Stream stream;
			if (base.DeploymentSettings.UseBlob == BlobType.None)
			{
				stream = info.Open(mode, access, share);
			}
			else
			{
				stream = SPUtility.CreateCoordinatedStreamBuffer(0L);
			}
			return stream;
		}

		// Token: 0x0600F944 RID: 63812 RVA: 0x00617B4C File Offset: 0x00615D4C
		public void PrepareMetadataFileForClose(XmlTextWriter writer, FileInfo info)
		{
			writer.Flush();
			this.PrepareMetadataFileForClose(writer.BaseStream, info);
		}

		// Token: 0x0600F945 RID: 63813 RVA: 0x00617B61 File Offset: 0x00615D61
		public void PrepareMetadataFileForClose(Stream stream, FileInfo info)
		{
			if (base.DeploymentSettings.UseBlob != BlobType.None)
			{
				stream.Seek(0L, SeekOrigin.Begin);
				base.DeploymentSettings.AzureHelper.UploadFromStream(base.DeploymentSettings.AzureContainerManifestUri, stream, info.Name);
			}
		}

		// Token: 0x0600F946 RID: 63814 RVA: 0x00617B9C File Offset: 0x00615D9C
		public string AddFile(Stream fileStream)
		{
			if (fileStream == null)
			{
				throw new ArgumentNullException("fileStream");
			}
			DateTime dateTime = DateTime.UtcNow;
			string text = this.m_nameGenerator.NextFileName();
			base.DeploymentSettings.Logger.Statistics.IncrementFile();
			if (base.DeploymentSettings.UseBlob == BlobType.None)
			{
				using (FileStream fileStream2 = File.Create(Path.Combine(base.DataFilePath, text)))
				{
					int num = 65536;
					if (SPGlobal.IsSPO && !SPKillSwitch.IsActivated(new Guid("d570c3ee-7319-498c-b205-77aa3904fd43"), "11/21/2017", "ImproveExportProgressExp"))
					{
						num = ExportDataFileManager.StreamReadChunkSizeInBytes;
					}
					byte[] array = new byte[num];
					Aes aes = null;
					CryptoStream cryptoStream = null;
					try
					{
						if (!SPKillSwitch.IsActivated(new Guid("a6424897-0651-420a-a786-3f38d2177d1b"), "02/15/2018", "EncryptCopyLocalData") && base.DeploymentSettings.EncryptionMethod == SPMigrationJobEncryptionMethod.AES256CBC)
						{
							aes = new AesCryptoServiceProvider();
							aes.Key = base.DeploymentSettings.Key;
							aes.GenerateIV();
							fileStream2.Write(aes.IV, 0, aes.IV.Length);
							cryptoStream = new CryptoStream(fileStream2, aes.CreateEncryptor(), CryptoStreamMode.Write);
						}
						long num2 = fileStream.Length;
						long num3 = 0L;
						while (num2 > 0L)
						{
							int num4 = fileStream.Read(array, 0, num);
							if (num4 == 0)
							{
								break;
							}
							if (cryptoStream != null)
							{
								cryptoStream.Write(array, 0, num4);
							}
							else
							{
								fileStream2.Write(array, 0, num4);
							}
							num3 += (long)num4;
							num2 -= (long)num4;
							if (!SPKillSwitch.IsActivated(new Guid("d570c3ee-7319-498c-b205-77aa3904fd43"), "11/21/2017", "ImproveExportProgressExp"))
							{
								base.DeploymentSettings.Logger.Statistics.AddToByteProcessed((long)num4);
								base.DeploymentSettings.Logger.RealTimeLogger.LogJobProgress(base.DeploymentSettings.Logger.Statistics, null, base.DeploymentSettings.MigrationType);
								if (base.DeploymentSettings.MigrationJobWorkItem != null && dateTime.AddSeconds(base.DeploymentSettings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.UtcNow) <= 0)
								{
									dateTime = DateTime.UtcNow;
								}
							}
						}
					}
					finally
					{
						if (aes != null)
						{
							aes.Clear();
						}
						if (cryptoStream != null)
						{
							cryptoStream.Close();
						}
					}
					if (SPKillSwitch.IsActivated(new Guid("d570c3ee-7319-498c-b205-77aa3904fd43"), "11/21/2017", "ImproveExportProgressExp"))
					{
						base.DeploymentSettings.Logger.Statistics.AddToByteProcessed(fileStream.Length);
					}
					return text;
				}
			}
			throw new InvalidOperationException("Invalid BlobType setting is specified for this SKU.");
		}

		// Token: 0x0600F947 RID: 63815 RVA: 0x00617E40 File Offset: 0x00616040
		public string AddFile(byte[] fileBinary)
		{
			if (fileBinary == null)
			{
				throw new ArgumentNullException("fileBinary");
			}
			string text = this.m_nameGenerator.NextFileName();
			base.DeploymentSettings.Logger.Statistics.AddToByteProcessed((long)fileBinary.Length);
			base.DeploymentSettings.Logger.Statistics.IncrementFile();
			if (base.DeploymentSettings.UseBlob == BlobType.None)
			{
				using (FileStream fileStream = File.Create(Path.Combine(base.DataFilePath, text)))
				{
					fileStream.Write(fileBinary, 0, fileBinary.GetLength(0));
					return text;
				}
			}
			using (Stream stream = SPUtility.CreateCoordinatedStreamBuffer((long)fileBinary.Length))
			{
				stream.Write(fileBinary, 0, fileBinary.Length);
				base.DeploymentSettings.AzureHelper.UploadFromStream(base.DeploymentSettings.AzureContainerSourceUri, stream, text);
			}
			return text;
		}

		// Token: 0x0600F948 RID: 63816 RVA: 0x0061806C File Offset: 0x0061626C
		public void Compress(SPRequest request)
		{
			if (base.DeploymentSettings.FileCompression)
			{
				FileInfo fileInfo = new FileInfo(base.CompressedFile);
				if (!fileInfo.Directory.Exists)
				{
					DataFileManager.CreateDirectoryAsProcessAccount(fileInfo.Directory.FullName, true);
				}
				SecurityContext.RunAsProcess(delegate
				{
					uint num = (uint)((uint)this.m_exportSettings.FileMaxSize << 20);
					string text = null;
					try
					{
						text = request.BuildCabinetFile(this.DataFilePath, this.CompressedFile, num);
					}
					catch (SPException ex)
					{
						if (ex.ErrorCode == -2130575171)
						{
							throw;
						}
						this.m_exportSettings.Logger.Log(DeploymentLogSeverity.Error, ex.Message);
						this.m_exportSettings.Logger.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
						string @string = SPResource.GetString("FailedToCompressCab", new object[0]);
						SPException ex2 = new SPException(@string, ex);
						throw ex2;
					}
					if (string.IsNullOrEmpty(text))
					{
						return;
					}
					char[] array = new char[] { '\n' };
					foreach (string text2 in text.Split(array))
					{
						if (!string.IsNullOrEmpty(text2) && !this.m_exportSettings.InternalDataFiles.Contains(text2))
						{
							this.m_exportSettings.InternalDataFiles.Add(text2);
						}
					}
				});
			}
		}

		// Token: 0x0600F949 RID: 63817 RVA: 0x006180DC File Offset: 0x006162DC
		private void VerifyDataFileLocation()
		{
			if (base.DeploymentSettings.FileCompression)
			{
				this.VerifyFileLocation();
				return;
			}
			this.VerifyDirectoryLocation();
		}

		// Token: 0x0600F94A RID: 63818 RVA: 0x006180F8 File Offset: 0x006162F8
		private void VerifyFileLocation()
		{
			bool flag = false;
			FileInfo fileInfo = new FileInfo(base.CompressedFile);
			FileStream fileStream;
			if (!fileInfo.Exists)
			{
				if (!fileInfo.Directory.Exists)
				{
					fileInfo.Directory.Create();
					flag = true;
				}
				fileStream = fileInfo.Create();
				fileStream.Close();
				try
				{
					this.VerifyPotentialFileExistance(fileInfo);
				}
				finally
				{
					fileInfo.Delete();
					if (flag)
					{
						fileInfo.Directory.Delete();
					}
				}
				return;
			}
			if (!this.m_exportSettings.OverwriteExistingDataFile)
			{
				throw new SPException(SPResource.GetString("DataFileExists", new object[] { base.CompressedFile }));
			}
			fileStream = fileInfo.Open(FileMode.Open, FileAccess.ReadWrite);
			fileStream.Close();
			this.VerifyPotentialFileExistance(fileInfo);
		}

		// Token: 0x0600F94B RID: 63819 RVA: 0x006181B8 File Offset: 0x006163B8
		private void VerifyPotentialFileExistance(FileInfo fileInfo)
		{
			if (fileInfo == null)
			{
				throw new ArgumentNullException("fileInfo");
			}
			if (this.m_exportSettings.OverwriteExistingDataFile)
			{
				return;
			}
			DirectoryInfo directory = fileInfo.Directory;
			string text = fileInfo.Name.Substring(0, fileInfo.Name.LastIndexOf(fileInfo.Extension));
			FileInfo[] files = directory.GetFiles(text + "*" + fileInfo.Extension);
			string text2 = text + "[0-9]+" + fileInfo.Extension;
			for (int i = 0; i < files.Length; i++)
			{
				if (!object.Equals(files[i], fileInfo.Name) && Regex.IsMatch(files[i].Name, text2))
				{
					throw new SPException(SPResource.GetString("PotentialDataFileExists", new object[] { files[i].Name }));
				}
			}
		}

		// Token: 0x0600F94C RID: 63820 RVA: 0x0061828C File Offset: 0x0061648C
		private void VerifyDirectoryLocation()
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(base.DataFilePath);
			if (directoryInfo.Exists)
			{
				if (directoryInfo.GetFiles().Length > 0 && !this.m_exportSettings.OverwriteExistingDataFile)
				{
					throw new SPException(SPResource.GetString("DataFileExists", new object[] { base.DataFilePath }));
				}
			}
			else
			{
				directoryInfo.Create();
			}
		}

		// Token: 0x04009A7A RID: 39546
		private const string constManifestFileName = "Manifest";

		// Token: 0x04009A7B RID: 39547
		private SPExportSettings m_exportSettings;

		// Token: 0x04009A7C RID: 39548
		private SPFileNameGenerator m_nameGenerator;

		// Token: 0x04009A7D RID: 39549
		private static readonly int StreamReadChunkSizeInBytes = 16777216;
	}
}
