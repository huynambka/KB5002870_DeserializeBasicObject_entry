using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02000862 RID: 2146
	[Guid("6C8D1CC7-2849-4e8f-B151-CD4C0B87917A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMergeLogFilesJobDefinition : SPServerJobDefinition
	{
		// Token: 0x17001889 RID: 6281
		// (get) Token: 0x060057F0 RID: 22512 RVA: 0x002A4BB3 File Offset: 0x002A2DB3
		// (set) Token: 0x060057F1 RID: 22513 RVA: 0x002A4BBB File Offset: 0x002A2DBB
		internal string FailureMessage
		{
			get
			{
				return this._failureMessage;
			}
			private set
			{
				this._failureMessage = value;
			}
		}

		// Token: 0x1700188A RID: 6282
		// (get) Token: 0x060057F2 RID: 22514 RVA: 0x002A4BC4 File Offset: 0x002A2DC4
		// (set) Token: 0x060057F3 RID: 22515 RVA: 0x002A4BCC File Offset: 0x002A2DCC
		internal int Progress
		{
			get
			{
				return this.progress;
			}
			private set
			{
				if (this.progress != value)
				{
					this.progress = value;
					this.Update();
					base.UpdateProgress(value);
				}
			}
		}

		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x060057F4 RID: 22516 RVA: 0x002A4BEB File Offset: 0x002A2DEB
		internal bool IsJobCompleted
		{
			get
			{
				return SPJobDefinition.JobHasCompleted(base.Id);
			}
		}

		// Token: 0x060057F5 RID: 22517 RVA: 0x002A4BF8 File Offset: 0x002A2DF8
		public SPMergeLogFilesJobDefinition()
		{
		}

		// Token: 0x060057F6 RID: 22518 RVA: 0x002A4C00 File Offset: 0x002A2E00
		internal SPMergeLogFilesJobDefinition(string name, SPServer server)
			: base(name, server)
		{
		}

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x060057F7 RID: 22519 RVA: 0x002A4C0C File Offset: 0x002A2E0C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("CollectLogsJobTitle", new object[] { base.Server.DisplayName });
			}
		}

		// Token: 0x1700188D RID: 6285
		// (get) Token: 0x060057F8 RID: 22520 RVA: 0x002A4C39 File Offset: 0x002A2E39
		public override string Description
		{
			get
			{
				return SPResource.GetString("MergeLogsStartJobDescription", new object[0]);
			}
		}

		// Token: 0x060057F9 RID: 22521 RVA: 0x002A4C4C File Offset: 0x002A2E4C
		public override void Execute(SPJobState jobState)
		{
			ULS.SendTraceTag(942959721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Job started");
			try
			{
				this.Progress = 5;
				SPMergeLogFilesJobStatus spmergeLogFilesJobStatus = (SPMergeLogFilesJobStatus)base.Properties[typeof(SPMergeLogFilesJobStatus)];
				this.CollectLogFiles(spmergeLogFilesJobStatus);
				this.Progress = 100;
			}
			catch (Exception ex)
			{
				this.FailureMessage = ex.ToString();
				ULS.SendTraceTag(942959723U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMergeLogFilesJobDefinition: Exception occured: {0}", new object[] { this.FailureMessage });
				this.Update();
				throw;
			}
		}

		// Token: 0x060057FA RID: 22522 RVA: 0x002A4CF0 File Offset: 0x002A2EF0
		private void CollectLogFiles(SPMergeLogFilesJobStatus status)
		{
			ULS.SendTraceTag(942959736U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Collect log files");
			SPList logFilesList = SPMergeLogFileUtil.GetLogFilesList();
			SPListItem splistItem = logFilesList.Folders[status.Folder];
			SPFolder folder = splistItem.Folder;
			List<string> list = new List<string>();
			FileStream fileStream = null;
			GZipStream gzipStream = null;
			StreamWriter streamWriter = null;
			bool flag = true;
			try
			{
				ULSLogFileProcessor.Configuration configuration;
				configuration.File = null;
				configuration.Directory = ULSLogFileProcessor.GetTraceDirectory();
				configuration.ContextKey = null;
				configuration.AssembleMessages = false;
				configuration.Filter = status.Filter;
				configuration.ForwardScan = true;
				ULSLogFileProcessor ulslogFileProcessor = new ULSLogFileProcessor(configuration);
				int num = 0;
				DateTime dateTime = DateTime.MinValue;
				string text = "(" + SPServer.Local.Name + ":";
				ULS.SendTraceTag(942959737U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Starting log files collection from {0} to {1}", new object[]
				{
					status.Filter.StartTime.ToString(DateTimeFormatInfo.InvariantInfo),
					status.Filter.EndTime.ToString(DateTimeFormatInfo.InvariantInfo)
				});
				foreach (LogFileEntry logFileEntry in ulslogFileProcessor.GetRecords())
				{
					if (flag)
					{
						flag = false;
						list.Add(Path.GetTempFileName());
						if (streamWriter != null)
						{
							streamWriter.Dispose();
						}
						if (gzipStream != null)
						{
							gzipStream.Dispose();
						}
						if (fileStream != null)
						{
							fileStream.Dispose();
						}
						fileStream = new FileStream(list[list.Count - 1], FileMode.Create);
						gzipStream = new GZipStream(fileStream, CompressionMode.Compress);
						streamWriter = new StreamWriter(gzipStream, Encoding.Unicode);
					}
					streamWriter.WriteLine("{0}{1}\t{2,-40}\t0x{3:X4}\t{4,-30}\t{5,-30}\t{6}\t{7}\t{8}\t{9}", new object[]
					{
						logFileEntry.Timestamp.ToString("MM/dd/yyyy HH:mm:ss.ff", CultureInfo.InvariantCulture),
						logFileEntry.Continuation ? "*" : " ",
						logFileEntry.Process.Replace("(", text),
						logFileEntry.ThreadID,
						logFileEntry.Area,
						logFileEntry.Category,
						logFileEntry.EventID,
						logFileEntry.Level,
						logFileEntry.Message,
						(logFileEntry.Correlation != Guid.Empty) ? logFileEntry.Correlation.ToString() : null
					});
					if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
					{
						dateTime = logFileEntry.Timestamp;
					}
					num = (num + 1) % 1000;
					if (num == 0)
					{
						this.Progress = (int)(5.0 + 90.0 * (logFileEntry.Timestamp - dateTime).TotalSeconds / (status.Filter.EndTime - dateTime).TotalSeconds);
					}
					if (fileStream.Length >= 29900000L)
					{
						flag = true;
					}
				}
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Dispose();
				}
				if (gzipStream != null)
				{
					gzipStream.Dispose();
				}
				if (fileStream != null)
				{
					fileStream.Dispose();
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				string text2 = ((folder.ServerRelativePath != null && folder.ServerRelativePath.DecodedUrl != null) ? folder.ServerRelativePath.DecodedUrl : string.Empty);
				string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}{2}.log.gz", new object[]
				{
					text2,
					SPServer.Local.Name,
					(list.Count == 1) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " ({0})", new object[] { i + 1 })
				});
				ULS.SendTraceTag(942959738U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Upload collected log file to '{0}'", new object[] { text3 });
				FileStream fileStream2;
				fileStream = (fileStream2 = new FileStream(list[i], FileMode.Open));
				try
				{
					folder.Files.Add(SPResourcePath.FromDecodedUrl(text3), fileStream, SPFileCollectionAddParameters.Empty);
				}
				finally
				{
					if (fileStream2 != null)
					{
						((IDisposable)fileStream2).Dispose();
					}
				}
				File.Delete(list[i]);
			}
		}

		// Token: 0x04003582 RID: 13698
		[Persisted]
		private string _failureMessage;

		// Token: 0x04003583 RID: 13699
		[Persisted]
		private int progress;
	}
}
