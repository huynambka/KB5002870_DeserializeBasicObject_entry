using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200121A RID: 4634
	internal class TemporaryDirectory : IDisposable
	{
		// Token: 0x1700372E RID: 14126
		// (get) Token: 0x0600B818 RID: 47128 RVA: 0x004AC0E3 File Offset: 0x004AA2E3
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x1700372F RID: 14127
		// (get) Token: 0x0600B819 RID: 47129 RVA: 0x004AC0EB File Offset: 0x004AA2EB
		public string BasePath
		{
			get
			{
				return this.basePath;
			}
		}

		// Token: 0x17003730 RID: 14128
		// (get) Token: 0x0600B81A RID: 47130 RVA: 0x004AC0F4 File Offset: 0x004AA2F4
		public string FullPath
		{
			get
			{
				Verify.NotEmptyTag(1717909302U, ULSCat.msoulscat_WSS_General, this.BasePath, "The BasePath property cannot be null or empty when accessing the FullPath property.", new object[0]);
				if (string.IsNullOrEmpty(this.fullPath))
				{
					Verify.IsFalseTag(1717909303U, ULSCat.msoulscat_WSS_General, this.directoryHasBeenCreated, "this.fullPath should never be null or empty when this.directoryHasBeenCreated is true", null);
					string text = (string.IsNullOrEmpty(this.Prefix) ? "" : this.Prefix);
					string text2 = text + Guid.NewGuid().ToString();
					this.fullPath = SPSolutionExporter.PathCombine(this.BasePath, text2);
				}
				Verify.NotEmptyTag(1717909304U, ULSCat.msoulscat_WSS_General, this.fullPath, "At this point, the full path string should not be empty.", null);
				return this.fullPath;
			}
		}

		// Token: 0x0600B81B RID: 47131 RVA: 0x004AC1B1 File Offset: 0x004AA3B1
		public TemporaryDirectory()
		{
			this.ConstructorInitialization(null, null);
		}

		// Token: 0x0600B81C RID: 47132 RVA: 0x004AC1C1 File Offset: 0x004AA3C1
		public TemporaryDirectory(string basePath)
		{
			Verify.IsTrueTag(1717909305U, ULSCat.msoulscat_WSS_General, basePath == null || basePath.Length > 0, "The basePath parameter must be either null or non-empty.", new object[0]);
			this.ConstructorInitialization(basePath, null);
		}

		// Token: 0x0600B81D RID: 47133 RVA: 0x004AC1FC File Offset: 0x004AA3FC
		~TemporaryDirectory()
		{
			this.Dispose(false);
		}

		// Token: 0x0600B81E RID: 47134 RVA: 0x004AC22C File Offset: 0x004AA42C
		public TemporaryDirectory(string basePath, string prefix)
		{
			Verify.IsTrueTag(1717909345U, ULSCat.msoulscat_WSS_General, basePath == null || basePath.Length > 0, "The basePath parameter must be either null or non-empty.", new object[0]);
			Verify.ArgumentNotEmptyTag(1717909346U, ULSCat.msoulscat_WSS_General, prefix, "prefix");
			this.ConstructorInitialization(basePath, prefix);
		}

		// Token: 0x0600B81F RID: 47135 RVA: 0x004AC288 File Offset: 0x004AA488
		private void ConstructorInitialization(string basePathValue, string prefixValue)
		{
			Verify.IsTrueTag(1717909347U, ULSCat.msoulscat_WSS_General, this.basePath == null || this.basePath.Length > 0, "The basePath parameter must be either null or non-empty.", new object[0]);
			Verify.IsTrueTag(1717909348U, ULSCat.msoulscat_WSS_General, this.prefix == null || this.prefix.Length > 0, "The prefix parameter must either be null or a non-empty value.", new object[0]);
			this.prefix = prefixValue;
			if (this.basePath == null)
			{
				this.basePath = Path.GetTempPath();
				return;
			}
			this.basePath = basePathValue;
		}

		// Token: 0x0600B820 RID: 47136 RVA: 0x004AC3F0 File Offset: 0x004AA5F0
		public void EnsureDirectoryExists()
		{
			SecurityContext.RunAsProcess(delegate
			{
				if (!Directory.Exists(this.FullPath))
				{
					if (!Directory.Exists(this.BasePath))
					{
						string @string = SPResource.GetString("SitePackaging_ErrorFailedToCreateTemporaryDirectoryBasePathNotFound", new object[0]);
						ULS.SendTraceTag(946354028U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, @string + " this.basePath = \"" + this.BasePath + "\"");
						throw new DirectoryNotFoundException(@string);
					}
					try
					{
						Directory.CreateDirectory(this.FullPath);
					}
					catch (Exception ex)
					{
						string string2 = SPResource.GetString("SitePackaging_ErrorFailedToCreateTemporaryDirectory", new object[0]);
						ULS.SendTraceTag(946365232U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string2 + " this.FullPath = \"" + this.FullPath + "\"");
						throw new InvalidOperationException(string2, ex);
					}
					this.directoryHasBeenCreated = true;
				}
			});
		}

		// Token: 0x0600B821 RID: 47137 RVA: 0x004AC404 File Offset: 0x004AA604
		public string CreateDirectory(string relativePath)
		{
			Verify.ArgumentNotEmptyTag(1717909349U, ULSCat.msoulscat_WSS_General, relativePath, "relativePath");
			string text = this.ConvertRelativePathToFullPath(relativePath);
			Directory.CreateDirectory(text);
			return text;
		}

		// Token: 0x0600B822 RID: 47138 RVA: 0x004AC436 File Offset: 0x004AA636
		public string ConvertRelativePathToFullPath(string relativePath)
		{
			Verify.ArgumentNotEmptyTag(1717909350U, ULSCat.msoulscat_WSS_General, relativePath, "relativePath");
			return SPSolutionExporter.PathCombine(this.FullPath, relativePath);
		}

		// Token: 0x0600B823 RID: 47139 RVA: 0x004AC45C File Offset: 0x004AA65C
		public string ConvertRelativePathToFullPath(string relativePath, string fileName)
		{
			Verify.ArgumentNotEmptyTag(1717909351U, ULSCat.msoulscat_WSS_General, relativePath, "relativePath");
			Verify.ArgumentNotEmptyTag(1717909352U, ULSCat.msoulscat_WSS_General, fileName, "fileName");
			string text = SPSolutionExporter.PathCombine(this.FullPath, relativePath);
			return SPSolutionExporter.PathCombine(text, fileName);
		}

		// Token: 0x0600B824 RID: 47140 RVA: 0x004AC4A9 File Offset: 0x004AA6A9
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B825 RID: 47141 RVA: 0x004AC4C8 File Offset: 0x004AA6C8
		private void Dispose(bool isDisposing)
		{
			if (!this.hasBeenDisposed)
			{
				try
				{
					if (this.directoryHasBeenCreated && Directory.Exists(this.BasePath))
					{
						if (!isDisposing)
						{
							ULS.SendTraceTag(1439711U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IDisposable:Dispose not called or Dispose failed for TemporaryDirectory {0}.", new object[] { this.FullPath });
						}
						try
						{
							ULS.SendTraceTag(946365238U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Deleting temporary directory '{0}' and its contents during execution of the Dispose method.", new object[] { this.FullPath });
							Directory.Delete(this.FullPath, true);
						}
						catch (IOException)
						{
							SecurityContext.RunAsProcess(delegate
							{
								Directory.Delete(this.FullPath, true);
							});
						}
						this.directoryHasBeenCreated = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946365281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete temporary directory: {0}, {1}", new object[] { this.FullPath, ex });
					if (isDisposing)
					{
						throw;
					}
				}
			}
			this.hasBeenDisposed = true;
		}

		// Token: 0x04006CF3 RID: 27891
		private bool directoryHasBeenCreated;

		// Token: 0x04006CF4 RID: 27892
		private string prefix;

		// Token: 0x04006CF5 RID: 27893
		private string basePath;

		// Token: 0x04006CF6 RID: 27894
		private string fullPath;

		// Token: 0x04006CF7 RID: 27895
		private bool hasBeenDisposed;
	}
}
