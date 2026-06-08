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

namespace Microsoft.SharePoint.Diagnostics;

[Guid("6C8D1CC7-2849-4e8f-B151-CD4C0B87917A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPMergeLogFilesJobDefinition : SPServerJobDefinition
{
	[Persisted]
	private string _failureMessage;

	[Persisted]
	private int progress;

	internal string FailureMessage
	{
		get
		{
			return _failureMessage;
		}
		private set
		{
			_failureMessage = value;
		}
	}

	internal int Progress
	{
		get
		{
			return progress;
		}
		private set
		{
			if (progress != value)
			{
				progress = value;
				Update();
				UpdateProgress(value);
			}
		}
	}

	internal bool IsJobCompleted => SPJobDefinition.JobHasCompleted(base.Id);

	public override string DisplayName => SPResource.GetString("CollectLogsJobTitle", base.Server.DisplayName);

	public override string Description => SPResource.GetString("MergeLogsStartJobDescription");

	public SPMergeLogFilesJobDefinition()
	{
	}

	internal SPMergeLogFilesJobDefinition(string name, SPServer server)
		: base(name, server)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(942959721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Job started");
		try
		{
			Progress = 5;
			SPMergeLogFilesJobStatus status = (SPMergeLogFilesJobStatus)base.Properties[typeof(SPMergeLogFilesJobStatus)];
			CollectLogFiles(status);
			Progress = 100;
		}
		catch (Exception ex)
		{
			FailureMessage = ex.ToString();
			ULS.SendTraceTag(942959723u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMergeLogFilesJobDefinition: Exception occured: {0}", FailureMessage);
			Update();
			throw;
		}
	}

	private void CollectLogFiles(SPMergeLogFilesJobStatus status)
	{
		ULS.SendTraceTag(942959736u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Collect log files");
		SPList logFilesList = SPMergeLogFileUtil.GetLogFilesList();
		SPListItem sPListItem = logFilesList.Folders[status.Folder];
		SPFolder folder = sPListItem.Folder;
		List<string> list = new List<string>();
		FileStream fileStream = null;
		GZipStream gZipStream = null;
		StreamWriter streamWriter = null;
		bool flag = true;
		try
		{
			ULSLogFileProcessor.Configuration config = default(ULSLogFileProcessor.Configuration);
			config.File = null;
			config.Directory = ULSLogFileProcessor.GetTraceDirectory();
			config.ContextKey = null;
			config.AssembleMessages = false;
			config.Filter = status.Filter;
			config.ForwardScan = true;
			ULSLogFileProcessor uLSLogFileProcessor = new ULSLogFileProcessor(config);
			int num = 0;
			DateTime dateTime = DateTime.MinValue;
			string newValue = "(" + SPServer.Local.Name + ":";
			ULS.SendTraceTag(942959737u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Starting log files collection from {0} to {1}", status.Filter.StartTime.ToString(DateTimeFormatInfo.InvariantInfo), status.Filter.EndTime.ToString(DateTimeFormatInfo.InvariantInfo));
			foreach (LogFileEntry record in uLSLogFileProcessor.GetRecords())
			{
				if (flag)
				{
					flag = false;
					list.Add(Path.GetTempFileName());
					streamWriter?.Dispose();
					gZipStream?.Dispose();
					fileStream?.Dispose();
					fileStream = new FileStream(list[list.Count - 1], FileMode.Create);
					gZipStream = new GZipStream(fileStream, CompressionMode.Compress);
					streamWriter = new StreamWriter(gZipStream, Encoding.Unicode);
				}
				streamWriter.WriteLine("{0}{1}\t{2,-40}\t0x{3:X4}\t{4,-30}\t{5,-30}\t{6}\t{7}\t{8}\t{9}", record.Timestamp.ToString("MM/dd/yyyy HH:mm:ss.ff", CultureInfo.InvariantCulture), record.Continuation ? "*" : " ", record.Process.Replace("(", newValue), record.ThreadID, record.Area, record.Category, record.EventID, record.Level, record.Message, (record.Correlation != Guid.Empty) ? record.Correlation.ToString() : null);
				if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
				{
					dateTime = record.Timestamp;
				}
				num = (num + 1) % 1000;
				if (num == 0)
				{
					Progress = (int)(5.0 + 90.0 * (record.Timestamp - dateTime).TotalSeconds / (status.Filter.EndTime - dateTime).TotalSeconds);
				}
				if (fileStream.Length >= 29900000)
				{
					flag = true;
				}
			}
		}
		finally
		{
			streamWriter?.Dispose();
			gZipStream?.Dispose();
			fileStream?.Dispose();
		}
		for (int i = 0; i < list.Count; i++)
		{
			string text = ((folder.ServerRelativePath != null && folder.ServerRelativePath.DecodedUrl != null) ? folder.ServerRelativePath.DecodedUrl : string.Empty);
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}{2}.log.gz", new object[3]
			{
				text,
				SPServer.Local.Name,
				(list.Count == 1) ? string.Empty : string.Format(CultureInfo.InvariantCulture, " ({0})", new object[1] { i + 1 })
			});
			ULS.SendTraceTag(942959738u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMergeLogFilesJobDefinition: Upload collected log file to '{0}'", text2);
			using (fileStream = new FileStream(list[i], FileMode.Open))
			{
				folder.Files.Add(SPResourcePath.FromDecodedUrl(text2), fileStream, SPFileCollectionAddParameters.Empty);
			}
			File.Delete(list[i]);
		}
	}
}
