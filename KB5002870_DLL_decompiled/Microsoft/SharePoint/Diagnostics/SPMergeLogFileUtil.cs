using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal class SPMergeLogFileUtil
{
	private SPMergeLogFilesJobStatus m_Status;

	private string m_TargetFile;

	public int Progress { get; set; }

	public Exception Error { get; private set; }

	public Dictionary<string, string> BadJobs { get; private set; }

	public SPMergeLogFileUtil(string targetFile, ULSLogFileProcessor.FilterDefinition filter)
	{
		m_TargetFile = targetFile;
		m_Status = new SPMergeLogFilesJobStatus
		{
			Filter = filter
		};
		BadJobs = new Dictionary<string, string>();
	}

	private List<string> DispatchCollectingJobs()
	{
		ULS.SendTraceTag(1714648174u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Create folder and start child jobs");
		SPList logFilesList = GetLogFilesList();
		string text = null;
		SPListItem sPListItem;
		try
		{
			text = Guid.NewGuid().ToString();
			ULS.SendTraceTag(1714648175u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Creating folder '{0}'", text);
			sPListItem = logFilesList.Folders.Add(logFilesList.RootFolder.ServerRelativePath, SPFileSystemObjectType.Folder, SPResourcePath.FromDecodedUrl(text));
			sPListItem.Update();
		}
		catch (SPException)
		{
			ULS.SendTraceTag(1714648176u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Folder already exists");
			foreach (SPListItem folder in logFilesList.Folders)
			{
				if (text == folder.Folder.Name)
				{
					m_Status.Folder = folder.Folder.UniqueId;
					break;
				}
			}
			sPListItem = logFilesList.Folders[m_Status.Folder];
			for (int i = 0; i < sPListItem.Folder.Files.Count; i++)
			{
				sPListItem.Folder.Files[0].Delete();
			}
		}
		m_Status.Folder = sPListItem.UniqueId;
		Progress = 5;
		ULS.SendTraceTag(1714648177u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Starting individual jobs");
		List<string> list = new List<string>();
		int num = 0;
		int count = SPFarm.Local.Servers.Count;
		foreach (SPServer server in SPFarm.Local.Servers)
		{
			num++;
			SPTimerServiceInstance value = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
			if (value != null)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "CollectLogFiles_{0}_{1}", new object[2]
				{
					server.Name,
					Environment.TickCount
				});
				list.Add(text2);
				SPMergeLogFilesJobDefinition value2 = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPMergeLogFilesJobDefinition>(text2);
				if (value2 != null)
				{
					ULS.SendTraceTag(1714648178u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMergeLogFile: Job {0} already exists", text2);
					value2.Delete();
				}
				ULS.SendTraceTag(1714648179u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Starting job {0} on server {1}", text2, server.Name);
				SPMergeLogFilesJobDefinition sPMergeLogFilesJobDefinition = new SPMergeLogFilesJobDefinition(text2, server);
				sPMergeLogFilesJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				SPMergeLogFilesJobDefinition sPMergeLogFilesJobDefinition2 = sPMergeLogFilesJobDefinition;
				sPMergeLogFilesJobDefinition2.Properties.Add(typeof(SPMergeLogFilesJobStatus), m_Status);
				sPMergeLogFilesJobDefinition2.Update();
			}
			Progress = 5 + 25 * num / count;
		}
		return list;
	}

	private void MonitorJobs(List<string> jobs)
	{
		DateTime now = DateTime.Now;
		int num = jobs.Count;
		while (num > 0)
		{
			int num2 = 0;
			num = 0;
			for (int i = 0; i < jobs.Count; i++)
			{
				bool flag = false;
				bool flag2 = false;
				SPMergeLogFilesJobDefinition value = SPFarm.Local.TimerService.JobDefinitions.GetValue<SPMergeLogFilesJobDefinition>(jobs[i]);
				if (value == null)
				{
					num2 += 100;
					continue;
				}
				num2 += value.Progress;
				num++;
				if (value.IsJobCompleted)
				{
					foreach (SPJobHistory historyEntry in value.HistoryEntries)
					{
						if (historyEntry.Status == SPRunningJobStatus.Failed)
						{
							flag = true;
						}
					}
				}
				else if (value.Progress == 0 && DateTime.Now > now.AddMinutes(1.0))
				{
					flag2 = true;
				}
				if (flag || flag2)
				{
					value.Delete();
					BadJobs[value.Name] = (flag2 ? SPResource.GetString("JobStartTimeout", value.Name, value.Server.Name) : SPResource.GetString("JobFailedError", value.Name, value.FailureMessage));
				}
			}
			Progress = 30 + 40 * num2 / (100 * jobs.Count);
			Thread.Sleep(1000);
		}
		if (BadJobs.Count == jobs.Count)
		{
			Exception ex = new SPException("None of the collecting jobs finished successfully.");
			throw ex;
		}
		Progress = 70;
	}

	private void RunMerge()
	{
		ULS.SendTraceTag(1714648180u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Merge log files");
		SPList logFilesList = GetLogFilesList();
		SPListItem sPListItem = logFilesList.Folders[m_Status.Folder];
		SPFolder folder = sPListItem.Folder;
		MergeFiles(folder.Files, m_TargetFile);
		Progress = 95;
		ULS.SendTraceTag(1714648181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Remove individual log files from doc library");
		for (int i = 0; i < folder.Files.Count; i++)
		{
			folder.Files[0].Delete();
		}
		folder.Delete();
	}

	private void MergeFiles(SPFileCollection files, string path)
	{
		Progress = 70;
		using FileStream stream = new FileStream(path, FileMode.Create);
		using StreamWriter streamWriter = new StreamWriter(stream, Encoding.Unicode);
		ULS.SendTraceTag(1714648182u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Initialize work structures before merging {0} files", files.Count);
		string[] array = new string[files.Count];
		DateTime[] array2 = new DateTime[files.Count];
		StreamReader[] array3 = new StreamReader[files.Count];
		long num = 0L;
		for (int i = 0; i < files.Count; i++)
		{
			array[i] = null;
			array3[i] = new StreamReader(new GZipStream(files[i].OpenBinaryStream(SPOpenBinaryOptions.SkipVirusScan), CompressionMode.Decompress));
			num += ((GZipStream)array3[i].BaseStream).BaseStream.Length;
			ReadLine(i, array3, array, array2);
		}
		streamWriter.WriteLine("Timestamp              \tProcess                                 \tTID   \tArea                          \tCategory                      \tEventID\tLevel     \tMessage \tCorrelation");
		int num2 = files.Count;
		int num3 = num2;
		while (num2 > 0)
		{
			int num4 = 0;
			for (int j = 1; j < files.Count; j++)
			{
				if (array2[j] < array2[num4])
				{
					num4 = j;
				}
			}
			if (!string.IsNullOrEmpty(array[num4]))
			{
				streamWriter.WriteLine(array[num4]);
			}
			if (!ReadLine(num4, array3, array, array2))
			{
				ULS.SendTraceTag(1714648183u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFile: Finished processing stream {0}", num4);
				num2--;
			}
			num3 = (num3 + 1) % 1000;
			if (num3 == 0)
			{
				long num5 = 0L;
				StreamReader[] array4 = array3;
				foreach (StreamReader streamReader in array4)
				{
					num5 += ((GZipStream)streamReader.BaseStream).BaseStream.Position;
				}
				Progress = 70 + (int)(25 * num5 / num);
			}
		}
		ULS.SendTraceTag(1714648184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Finished merging, disposing streams");
		for (int l = 0; l < files.Count; l++)
		{
			array3[l].Dispose();
		}
	}

	public void Run(object stateInfo)
	{
		try
		{
			Progress = 0;
			List<string> jobs = DispatchCollectingJobs();
			MonitorJobs(jobs);
			RunMerge();
		}
		catch (Exception error)
		{
			Error = error;
		}
		finally
		{
			Progress = 100;
		}
	}

	internal static SPList GetLogFilesList()
	{
		Uri responseUri = SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default);
		using SPSite sPSite = new SPSite(responseUri.AbsoluteUri);
		string text = SPResource.GetString(SPGlobal.ServerCulture, "DiagnosticsLogsTitle");
		string description = SPResource.GetString(SPGlobal.ServerCulture, "DiagnosticsLogsDescription");
		try
		{
			return sPSite.RootWeb.Lists[text];
		}
		catch (ArgumentException)
		{
			Guid uniqueID = sPSite.RootWeb.Lists.Add(text, description, SPListTemplateType.DocumentLibrary);
			return sPSite.RootWeb.Lists[uniqueID];
		}
	}

	private static string GetTimeColumn(string line)
	{
		return line.Substring(0, line.IndexOf('\t') - 1);
	}

	private static bool ReadLine(int i, StreamReader[] streams, string[] lines, DateTime[] dates)
	{
		lines[i] = streams[i].ReadLine();
		if (!string.IsNullOrEmpty(lines[i]))
		{
			ref DateTime reference = ref dates[i];
			reference = DateTime.Parse(GetTimeColumn(lines[i]), DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AssumeLocal);
			return true;
		}
		ref DateTime reference2 = ref dates[i];
		reference2 = DateTime.MaxValue;
		return false;
	}
}
