using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02000863 RID: 2147
	internal class SPMergeLogFileUtil
	{
		// Token: 0x060057FB RID: 22523 RVA: 0x002A518C File Offset: 0x002A338C
		public SPMergeLogFileUtil(string targetFile, ULSLogFileProcessor.FilterDefinition filter)
		{
			this.m_TargetFile = targetFile;
			this.m_Status = new SPMergeLogFilesJobStatus
			{
				Filter = filter
			};
			this.BadJobs = new Dictionary<string, string>();
		}

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x060057FC RID: 22524 RVA: 0x002A51C5 File Offset: 0x002A33C5
		// (set) Token: 0x060057FD RID: 22525 RVA: 0x002A51CD File Offset: 0x002A33CD
		public int Progress { get; set; }

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x060057FE RID: 22526 RVA: 0x002A51D6 File Offset: 0x002A33D6
		// (set) Token: 0x060057FF RID: 22527 RVA: 0x002A51DE File Offset: 0x002A33DE
		public Exception Error { get; private set; }

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x06005800 RID: 22528 RVA: 0x002A51E7 File Offset: 0x002A33E7
		// (set) Token: 0x06005801 RID: 22529 RVA: 0x002A51EF File Offset: 0x002A33EF
		public Dictionary<string, string> BadJobs { get; private set; }

		// Token: 0x06005802 RID: 22530 RVA: 0x002A51F8 File Offset: 0x002A33F8
		private List<string> DispatchCollectingJobs()
		{
			ULS.SendTraceTag(1714648174U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Create folder and start child jobs");
			SPList logFilesList = SPMergeLogFileUtil.GetLogFilesList();
			string text = null;
			SPListItem splistItem;
			try
			{
				text = Guid.NewGuid().ToString();
				ULS.SendTraceTag(1714648175U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Creating folder '{0}'", new object[] { text });
				splistItem = logFilesList.Folders.Add(logFilesList.RootFolder.ServerRelativePath, SPFileSystemObjectType.Folder, SPResourcePath.FromDecodedUrl(text));
				splistItem.Update();
			}
			catch (SPException)
			{
				ULS.SendTraceTag(1714648176U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Folder already exists");
				foreach (object obj in logFilesList.Folders)
				{
					SPListItem splistItem2 = (SPListItem)obj;
					if (text == splistItem2.Folder.Name)
					{
						this.m_Status.Folder = splistItem2.Folder.UniqueId;
						break;
					}
				}
				splistItem = logFilesList.Folders[this.m_Status.Folder];
				for (int i = 0; i < splistItem.Folder.Files.Count; i++)
				{
					splistItem.Folder.Files[0].Delete();
				}
			}
			this.m_Status.Folder = splistItem.UniqueId;
			this.Progress = 5;
			ULS.SendTraceTag(1714648177U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Starting individual jobs");
			List<string> list = new List<string>();
			int num = 0;
			int count = SPFarm.Local.Servers.Count;
			foreach (SPServer spserver in SPFarm.Local.Servers)
			{
				num++;
				SPTimerServiceInstance value = spserver.ServiceInstances.GetValue<SPTimerServiceInstance>();
				if (value != null)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "CollectLogFiles_{0}_{1}", new object[]
					{
						spserver.Name,
						Environment.TickCount
					});
					list.Add(text2);
					SPMergeLogFilesJobDefinition value2 = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPMergeLogFilesJobDefinition>(text2);
					if (value2 != null)
					{
						ULS.SendTraceTag(1714648178U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMergeLogFile: Job {0} already exists", new object[] { text2 });
						value2.Delete();
					}
					ULS.SendTraceTag(1714648179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Starting job {0} on server {1}", new object[] { text2, spserver.Name });
					SPMergeLogFilesJobDefinition spmergeLogFilesJobDefinition = new SPMergeLogFilesJobDefinition(text2, spserver)
					{
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					};
					spmergeLogFilesJobDefinition.Properties.Add(typeof(SPMergeLogFilesJobStatus), this.m_Status);
					spmergeLogFilesJobDefinition.Update();
				}
				this.Progress = 5 + 25 * num / count;
			}
			return list;
		}

		// Token: 0x06005803 RID: 22531 RVA: 0x002A5554 File Offset: 0x002A3754
		private void MonitorJobs(List<string> jobs)
		{
			DateTime now = DateTime.Now;
			int i = jobs.Count;
			while (i > 0)
			{
				int num = 0;
				i = 0;
				for (int j = 0; j < jobs.Count; j++)
				{
					bool flag = false;
					bool flag2 = false;
					SPMergeLogFilesJobDefinition value = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPMergeLogFilesJobDefinition>(jobs[j]);
					if (value == null)
					{
						num += 100;
					}
					else
					{
						num += value.Progress;
						i++;
						if (value.IsJobCompleted)
						{
							using (IEnumerator<SPJobHistory> enumerator = value.HistoryEntries.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									SPJobHistory spjobHistory = enumerator.Current;
									if (spjobHistory.Status == SPRunningJobStatus.Failed)
									{
										flag = true;
									}
								}
								goto IL_00D0;
							}
							goto IL_00A8;
						}
						goto IL_00A8;
						IL_00D0:
						if (flag || flag2)
						{
							value.Delete();
							this.BadJobs[value.Name] = (flag2 ? SPResource.GetString("JobStartTimeout", new object[]
							{
								value.Name,
								value.Server.Name
							}) : SPResource.GetString("JobFailedError", new object[] { value.Name, value.FailureMessage }));
							goto IL_0150;
						}
						goto IL_0150;
						IL_00A8:
						if (value.Progress == 0 && DateTime.Now > now.AddMinutes(1.0))
						{
							flag2 = true;
							goto IL_00D0;
						}
						goto IL_00D0;
					}
					IL_0150:;
				}
				this.Progress = 30 + 40 * num / (100 * jobs.Count);
				Thread.Sleep(1000);
			}
			if (this.BadJobs.Count == jobs.Count)
			{
				Exception ex = new SPException("None of the collecting jobs finished successfully.");
				throw ex;
			}
			this.Progress = 70;
		}

		// Token: 0x06005804 RID: 22532 RVA: 0x002A5724 File Offset: 0x002A3924
		private void RunMerge()
		{
			ULS.SendTraceTag(1714648180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Merge log files");
			SPList logFilesList = SPMergeLogFileUtil.GetLogFilesList();
			SPListItem splistItem = logFilesList.Folders[this.m_Status.Folder];
			SPFolder folder = splistItem.Folder;
			this.MergeFiles(folder.Files, this.m_TargetFile);
			this.Progress = 95;
			ULS.SendTraceTag(1714648181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Remove individual log files from doc library");
			for (int i = 0; i < folder.Files.Count; i++)
			{
				folder.Files[0].Delete();
			}
			folder.Delete();
		}

		// Token: 0x06005805 RID: 22533 RVA: 0x002A57C8 File Offset: 0x002A39C8
		private void MergeFiles(SPFileCollection files, string path)
		{
			this.Progress = 70;
			using (FileStream fileStream = new FileStream(path, FileMode.Create))
			{
				using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.Unicode))
				{
					ULS.SendTraceTag(1714648182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Initialize work structures before merging {0} files", new object[] { files.Count });
					string[] array = new string[files.Count];
					DateTime[] array2 = new DateTime[files.Count];
					StreamReader[] array3 = new StreamReader[files.Count];
					long num = 0L;
					for (int i = 0; i < files.Count; i++)
					{
						array[i] = null;
						array3[i] = new StreamReader(new GZipStream(files[i].OpenBinaryStream(SPOpenBinaryOptions.SkipVirusScan), CompressionMode.Decompress));
						num += ((GZipStream)array3[i].BaseStream).BaseStream.Length;
						SPMergeLogFileUtil.ReadLine(i, array3, array, array2);
					}
					streamWriter.WriteLine("Timestamp              \tProcess                                 \tTID   \tArea                          \tCategory                      \tEventID\tLevel     \tMessage \tCorrelation");
					int j = files.Count;
					int num2 = j;
					while (j > 0)
					{
						int num3 = 0;
						for (int k = 1; k < files.Count; k++)
						{
							if (array2[k] < array2[num3])
							{
								num3 = k;
							}
						}
						if (!string.IsNullOrEmpty(array[num3]))
						{
							streamWriter.WriteLine(array[num3]);
						}
						if (!SPMergeLogFileUtil.ReadLine(num3, array3, array, array2))
						{
							ULS.SendTraceTag(1714648183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Finished processing stream {0}", new object[] { num3 });
							j--;
						}
						num2 = (num2 + 1) % 1000;
						if (num2 == 0)
						{
							long num4 = 0L;
							foreach (StreamReader streamReader in array3)
							{
								num4 += ((GZipStream)streamReader.BaseStream).BaseStream.Position;
							}
							this.Progress = 70 + (int)(25L * num4 / num);
						}
					}
					ULS.SendTraceTag(1714648184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Finished merging, disposing streams");
					for (int m = 0; m < files.Count; m++)
					{
						array3[m].Dispose();
					}
				}
			}
		}

		// Token: 0x06005806 RID: 22534 RVA: 0x002A5A40 File Offset: 0x002A3C40
		public void Run(object stateInfo)
		{
			try
			{
				this.Progress = 0;
				List<string> list = this.DispatchCollectingJobs();
				this.MonitorJobs(list);
				this.RunMerge();
			}
			catch (Exception ex)
			{
				this.Error = ex;
			}
			finally
			{
				this.Progress = 100;
			}
		}

		// Token: 0x06005807 RID: 22535 RVA: 0x002A5A9C File Offset: 0x002A3C9C
		internal static SPList GetLogFilesList()
		{
			Uri responseUri = SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default);
			SPList splist2;
			using (SPSite spsite = new SPSite(responseUri.AbsoluteUri))
			{
				string @string = SPResource.GetString(SPGlobal.ServerCulture, "DiagnosticsLogsTitle", new object[0]);
				string string2 = SPResource.GetString(SPGlobal.ServerCulture, "DiagnosticsLogsDescription", new object[0]);
				SPList splist;
				try
				{
					splist = spsite.RootWeb.Lists[@string];
				}
				catch (ArgumentException)
				{
					Guid guid = spsite.RootWeb.Lists.Add(@string, string2, SPListTemplateType.DocumentLibrary);
					splist = spsite.RootWeb.Lists[guid];
				}
				splist2 = splist;
			}
			return splist2;
		}

		// Token: 0x06005808 RID: 22536 RVA: 0x002A5B60 File Offset: 0x002A3D60
		private static string GetTimeColumn(string line)
		{
			return line.Substring(0, line.IndexOf('\t') - 1);
		}

		// Token: 0x06005809 RID: 22537 RVA: 0x002A5B74 File Offset: 0x002A3D74
		private static bool ReadLine(int i, StreamReader[] streams, string[] lines, DateTime[] dates)
		{
			lines[i] = streams[i].ReadLine();
			if (!string.IsNullOrEmpty(lines[i]))
			{
				dates[i] = DateTime.Parse(SPMergeLogFileUtil.GetTimeColumn(lines[i]), DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AssumeLocal);
				return true;
			}
			dates[i] = DateTime.MaxValue;
			return false;
		}

		// Token: 0x04003584 RID: 13700
		private SPMergeLogFilesJobStatus m_Status;

		// Token: 0x04003585 RID: 13701
		private string m_TargetFile;
	}
}
