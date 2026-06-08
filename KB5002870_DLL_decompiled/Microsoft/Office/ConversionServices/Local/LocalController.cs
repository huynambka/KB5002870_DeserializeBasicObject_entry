using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Microsoft.Office.ConversionServices.Local.Environment;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.Office.Word.Server.Local;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Local;

internal sealed class LocalController : IFormattable, IDisposable
{
	private ConversionServiceApplicationHost m_serviceHost;

	private AppManager m_workerProcessManager;

	private LocalAppWorkerProcessManagerEnvironment m_environment;

	private Guid m_id = Guid.NewGuid();

	private int m_assignedItemCount;

	private bool m_disposed;

	private Dictionary<int, Process> m_localWorkerProcesses;

	private int m_CurrentSyncConversionRequests;

	private ImmediateConversionManager m_immediateConversionManager;

	internal Guid InstanceId => m_id;

	internal AppManager WorkerProcessManager => m_workerProcessManager;

	internal ImmediateConversionManager ImmediateConversionManager => m_immediateConversionManager;

	internal ConversionServiceApplicationHost ServiceHost => m_serviceHost;

	internal int AssignedItemCount => m_assignedItemCount;

	internal int IncrementCurrentSyncConversionRequests()
	{
		int num = Interlocked.Increment(ref m_CurrentSyncConversionRequests);
		Log.TraceTag(1832286769u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Total number of sync jobs now increased to {1}", this, num);
		return num;
	}

	internal void DecrementCurrentSyncConversionRequests()
	{
		Log.TraceTag(1832286770u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Total number of sync jobs now decreased to {1}", this, Interlocked.Decrement(ref m_CurrentSyncConversionRequests));
	}

	internal LocalController(ConversionServiceApplicationHost serviceHost)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		Log.TraceTag(1832020595u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Initializing", this);
		m_serviceHost = serviceHost;
		m_immediateConversionManager = new ImmediateConversionManager(this);
		m_localWorkerProcesses = new Dictionary<int, Process>(serviceHost.ServiceApp.TotalActiveProcesses * 2);
		Log.TraceTag(1832020596u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Initializing local worker environment", this);
		m_environment = new Microsoft.Office.Word.Server.Local.LocalAppWorkerProcessManagerEnvironment(serviceHost.ServiceApp, m_id);
		Log.TraceTag(1832020597u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Initializing local worker process manager", this);
		m_workerProcessManager = new AppManager((IAppManagerEnvironment)m_environment);
		RegisterMessageTypes();
		Log.TraceTag(1832020598u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Initialized", this);
	}

	internal void RegisterLocalWorkerProcess(int id)
	{
		if (m_localWorkerProcesses.ContainsKey(id))
		{
			return;
		}
		lock (m_localWorkerProcesses)
		{
			if (!m_localWorkerProcesses.ContainsKey(id))
			{
				Process processById = Process.GetProcessById(id);
				processById.EnableRaisingEvents = true;
				processById.Exited += LocalWorkerProcess_Exited;
				m_localWorkerProcesses.Add(processById.Id, processById);
			}
		}
	}

	internal int?[] BatchGetStatus(Ucid[] ucids, out byte[][] outputStreamsInBytes)
	{
		WaitHandle[] waitHandles = m_immediateConversionManager.BatchGetWaitHandles(ucids);
		WaitHandle.WaitAll(waitHandles, Constants.ImmediateJobBatchGetStatusInterval);
		return m_immediateConversionManager.BatchGetStatus(ucids, out outputStreamsInBytes);
	}

	private bool WaitOnHandle(Ucid ucid, TimeSpan waitTime)
	{
		Log.TraceTag(80093u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Get wait handle {1}", this, ucid);
		ManualResetEvent waitHandle = m_immediateConversionManager.GetWaitHandle(ucid);
		if (waitHandle == null)
		{
			Exception ex = new NullReferenceException();
			Log.SendExceptionTag(80094u, Log.Category.SyncJob, ex, "{0:T}: Sync job is lost {1}", this, ucid);
			throw ex;
		}
		Log.TraceTag(80095u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Wait on this event for Constants.ImmediateJobWaitDefault seconds {1}", this, ucid);
		return waitHandle.WaitOne(waitTime);
	}

	internal Result? CheckJobStatus(Ucid ucid, TimeSpan waitTime)
	{
		if (WaitOnHandle(ucid, waitTime))
		{
			ImmediateConversionState immediateConversionState = m_immediateConversionManager.GetImmediateConversionState(ucid);
			if (immediateConversionState == null)
			{
				Exception ex = new NullReferenceException();
				Log.SendExceptionTag(80096u, Log.Category.SyncJob, ex, "{0:T}: Sync job is lost {1}", this, ucid);
				throw ex;
			}
			if (!immediateConversionState.ErrorCode.HasValue)
			{
				Log.TraceTag(80097u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job succeeded {1}", this, ucid);
			}
			else
			{
				Log.TraceTag(80098u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job failed {1}", this, ucid);
			}
			return immediateConversionState.ErrorCode;
		}
		Log.TraceTag(80099u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job in progress {1}", this, ucid);
		return Result.NotFailed;
	}

	private void LocalWorkerProcess_Exited(object sender, EventArgs e)
	{
		Dictionary<int, Process> localWorkerProcesses = m_localWorkerProcesses;
		ConversionServiceApplicationHost serviceHost = m_serviceHost;
		Process process = (Process)sender;
		Log.TraceTag(1832020599u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Local worker process exited: {1:X} ({1}); exit time = {2}", this, process.Id, process.ExitTime);
		localWorkerProcesses?.Remove(process.Id);
		if (serviceHost != null)
		{
			DirectoryInfo tempDirectory = serviceHost.TempDirectory;
			if (tempDirectory != null)
			{
				string path = Path.Combine(tempDirectory.FullName, process.Id.ToString("X"));
				serviceHost.SafeDeleteDirectory(new DirectoryInfo(path), recursive: true, noLogging: false);
			}
		}
	}

	private static void RegisterMessageTypes()
	{
		List<Type> knownTypes = EnvironmentInitAdapter.GetKnownTypes();
		MessageList.RegisterMessages(knownTypes);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (string.Equals(format, "T", StringComparison.Ordinal))
		{
			return string.Concat("Local Controller", " '", m_id, "'");
		}
		return this.ToFixedTraceString(format, "Local Controller", formatProvider);
	}

	private void Dispose(bool managed)
	{
		if (m_disposed)
		{
			return;
		}
		if (managed)
		{
			if (m_workerProcessManager != null)
			{
				((BaseSandboxManager)(object)m_workerProcessManager).Dispose();
				m_workerProcessManager = null;
			}
			if (m_localWorkerProcesses != null)
			{
				foreach (int key in m_localWorkerProcesses.Keys)
				{
					string path = Path.Combine(m_serviceHost.TempDirectory.FullName, key.ToString("X"));
					m_serviceHost.SafeDeleteDirectory(new DirectoryInfo(path), recursive: true, noLogging: true);
				}
				m_localWorkerProcesses = null;
			}
			m_serviceHost = null;
			m_environment = null;
		}
		m_disposed = true;
	}

	void IDisposable.Dispose()
	{
		Dispose(managed: true);
		GC.SuppressFinalize(this);
	}

	internal int AddAssignedItems(int count)
	{
		return Interlocked.Add(ref m_assignedItemCount, count);
	}

	internal int RemoveAssignedItem()
	{
		return Interlocked.Decrement(ref m_assignedItemCount);
	}

	internal Result? BeginConvert(Ucid ucid, string inputFile, string outputFile, string inputWebUrl, string outputWebUrl, byte[] userToken, ConversionJobSettings jobSettings, Guid? partitionId, IConversionUser conversionUser)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_011d: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		using (new Correlator(ucid))
		{
			Log.TraceTag(81920u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: BeginConvert: {1}", this, ucid);
			Result? result = null;
			Stopwatch stopwatch = Log.StartPerfStopwatch();
			DirectoryInfo requestTempDirectory = GetRequestTempDirectory();
			string extension = Path.GetExtension(inputFile);
			string extension2 = Path.GetExtension(outputFile);
			string tempFileName = m_serviceHost.GetTempFileName(requestTempDirectory, extension);
			string tempFileName2 = m_serviceHost.GetTempFileName(requestTempDirectory, extension2);
			LocalConversionItem localConversionItem = new LocalConversionItem(ucid, userToken, jobSettings, partitionId, inputFile, outputFile, inputWebUrl, outputWebUrl, tempFileName, tempFileName2);
			conversionUser.RegisterItem(isStream: false, localConversionItem, partitionId);
			m_serviceHost.ServiceApp.AddWorkerSettings(localConversionItem);
			localConversionItem.AddWorkerSetting("TempDirectory", m_serviceHost.TempDirectory.FullName);
			try
			{
				localConversionItem.DownloadInputFile();
			}
			catch (FileNotFoundException)
			{
				conversionUser.OnDownloadFailed(localConversionItem, Result.FileNotFoundInSharepointLibrary, null, new SPException());
				return Result.FileNotFoundInSharepointLibrary;
			}
			catch (UnauthorizedAccessException exc)
			{
				conversionUser.OnDownloadFailed(localConversionItem, Result.InsufficientPermissionsOnDownload, exc, new SPException());
				return Result.InsufficientPermissionsOnDownload;
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				if (ex3.ErrorCode == -2146893033)
				{
					conversionUser.OnDownloadFailed(localConversionItem, Result.UserTokenExpiredBeforeDownload, null, ex3);
					return Result.UserTokenExpiredBeforeUpload;
				}
				if (ex3.ErrorCode == -2130247151)
				{
					conversionUser.OnDownloadFailed(localConversionItem, Result.FileNotFoundInSharepointLibrary, null, ex3);
					return Result.FileNotFoundInSharepointLibrary;
				}
				conversionUser.OnDownloadFailed(localConversionItem, Result.InputFileCouldNotBeDownloaded, null, ex3);
				return Result.InputFileCouldNotBeDownloaded;
			}
			catch (Exception exc2)
			{
				conversionUser.OnDownloadFailed(localConversionItem, Result.InputFileCouldNotBeDownloaded, exc2, new SPException());
				throw;
			}
			result = BeginConvertCore(localConversionItem, conversionUser);
			Log.TraceTag(1832020787u, conversionUser.LogCategory, Log.Level.Info, "{0:T}: In Progress: <{1}> downloaded and queued locally", this, localConversionItem.InputFile);
			Log.SqmDataPointSafely2(SQM.AddTo2WideStream, SQMDP.DATAID_WORDSERVICESINTENDEDFORMAT, (uint)WordServiceFormats.GetSaveFormatFromExtension(extension), (uint)WordServiceFormats.GetSaveFormatFromExtension(extension2));
			stopwatch.Stop();
			Log.TraceTag(1832020788u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: BeginConvert complete: {1}; time = {2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	internal Result? BeginStreamConvert(Ucid ucid, byte[] inputStreamInBytes, out string outputTempFile, ConversionJobSettings jobSettings, Guid? partitionId, string openFormat, IConversionUser conversionUser)
	{
		using (new Correlator(ucid))
		{
			Log.TraceTag(104408u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: BeginStreamConvert: {1}", this, ucid);
			Result? result = null;
			Stopwatch stopwatch = Log.StartPerfStopwatch();
			DirectoryInfo requestTempDirectory = GetRequestTempDirectory();
			string extension = ".doc";
			string defaultExtension = WordServiceFormats.GetDefaultExtension(jobSettings.OutputFormat);
			string tempFileName = m_serviceHost.GetTempFileName(requestTempDirectory, extension);
			outputTempFile = m_serviceHost.GetTempFileName(requestTempDirectory, defaultExtension);
			LocalConversionItem localConversionItem = new LocalConversionItem(ucid, null, jobSettings, partitionId, null, null, null, null, tempFileName, outputTempFile);
			localConversionItem.InputFileSize = inputStreamInBytes.Length;
			conversionUser.RegisterItem(isStream: true, localConversionItem, partitionId);
			StreamUtil.SaveStreamBytesToFile(tempFileName, inputStreamInBytes);
			m_serviceHost.ServiceApp.AddWorkerSettings(localConversionItem);
			localConversionItem.AddWorkerSetting("TempDirectory", m_serviceHost.TempDirectory.FullName);
			result = BeginConvertCore(localConversionItem, conversionUser);
			Log.TraceTag(104411u, conversionUser.LogCategory, Log.Level.Info, "{0:T}: In Progress: <{1}> downloaded and queued locally", this, ucid);
			Log.SqmDataPointSafely2(SQM.AddTo2WideStream, SQMDP.DATAID_WORDSERVICESINTENDEDFORMAT, (uint)WordServiceFormats.GetSaveFormatFromExtension(extension), (uint)WordServiceFormats.GetSaveFormatFromExtension(defaultExtension));
			stopwatch.Stop();
			Log.TraceTag(104412u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: BeginStreamConvert complete: {1}; time = {2:N} ms", this, ucid, stopwatch.ElapsedMilliseconds);
			return result;
		}
	}

	private Result? BeginConvertCore(LocalConversionItem convertRequest, IConversionUser conversionUser)
	{
		Log.TraceTag(1832020789u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: Sending {1} to worker process manager; local request id = {2}", this, convertRequest.Ucid, ((ConversionSession)convertRequest).Guid);
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		convertRequest.CreateLocalWorkerRequest();
		Result? result = conversionUser.BeginProcessRequest(convertRequest);
		stopwatch.Stop();
		Log.TraceTag(1832020790u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: Sent {1} to worker process manager; time = {2:N} ms; local request id = {3}", this, convertRequest.Ucid, stopwatch.ElapsedMilliseconds, ((ConversionSession)convertRequest).Guid);
		return result;
	}

	internal void OnDownloadFailedCore(LocalConversionItem request, Result messageId, IConversionUser conversionUser)
	{
		Log.TraceTag(1832020791u, conversionUser.LogCategory, Log.Level.Info, "{0:T}: Failure: <{1}> could not be downloaded ({2})", this, request.InputFile, messageId);
		Log.TraceTag(1832020792u, conversionUser.LogCategory, Log.Level.Verbose, "{0:T}: Updating state of {1:T} to failed.", this, request);
		conversionUser.UpdateFailedItem(request.Ucid, messageId, messageId.IsRetryable());
		CleanupRequestTempDirectory(request, noLogging: true);
		ServiceHost.ServiceApp.ReportCompletedConversion(request, messageId);
	}

	internal void OnSyncStreamConvertComplete(IAsyncResult asyncResult)
	{
		Log.TraceTag(104413u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: OnSyncStreamConvertComplete", this);
		IConversionUser conversionUser = new SyncStreamConversionUser(this);
		OnConvertCompleteCore(asyncResult, conversionUser);
		DecrementCurrentSyncConversionRequests();
	}

	internal void OnSyncConvertComplete(IAsyncResult asyncResult)
	{
		Log.TraceTag(1832286818u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: OnSyncConvertComplete", this);
		IConversionUser conversionUser = new SyncConversionUser(this);
		OnConvertCompleteCore(asyncResult, conversionUser);
		DecrementCurrentSyncConversionRequests();
	}

	internal void OnConvertComplete(IAsyncResult asyncResult)
	{
		Log.TraceTag(1832020834u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: OnConvertComplete", this);
		IConversionUser conversionUser = new TimerJobConversionUser(this);
		OnConvertCompleteCore(asyncResult, conversionUser);
		RemoveAssignedItem();
		Log.TraceTag(1832020836u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Removed assigned item; item count = {1}", this, m_assignedItemCount);
	}

	private void OnConvertCompleteCore(IAsyncResult asyncResult, IConversionUser conversionUser)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		LocalConversionItem localConversionItem = (LocalConversionItem)asyncResult.AsyncState;
		using (new Correlator(localConversionItem.Ucid))
		{
			ConversionResponse val;
			try
			{
				val = m_workerProcessManager.EndProcessRequest(asyncResult);
				Log.TraceTag(26019802u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Convertion Completed with status {1}", this, val.ErrorCode);
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1849374u, Log.Category.Generic, exc, "{0:T}: Unexpected exception from worker process manager", this);
				val = new ConversionResponse(ConversionResult.UnknownError);
			}
			Result? result = null;
			if (val.IsErrorResponse)
			{
				result = ResultHelper.GetResultFromWacPipeError(val.ErrorCode);
			}
			if (localConversionItem.ConversionStopwatch != null)
			{
				localConversionItem.ConversionStopwatch.Stop();
			}
			Log.TraceTag(1832020835u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Worker process returned {1}; local request id = {2}", this, (!result.HasValue) ? "success" : result.ToString(), ((ConversionSession)localConversionItem).Guid);
			if (!result.HasValue)
			{
				result = conversionUser.UploadOutputFile(localConversionItem);
			}
			conversionUser.UpdateItem(result, localConversionItem);
			ServiceHost.ServiceApp.ReportCompletedConversion(localConversionItem, result);
			conversionUser.CleanupRequestTempDirectory(localConversionItem, noLogging: false);
			conversionUser.SetWaitHandle(localConversionItem.Ucid);
		}
		stopwatch.Stop();
		Log.TraceTag(1832020839u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: OnConvertComplete complete: {1}; time = {2:N} ms; item count = {3}", this, localConversionItem.Ucid, stopwatch.ElapsedMilliseconds, m_assignedItemCount);
	}

	internal DirectoryInfo GetRequestTempDirectory()
	{
		bool created;
		return m_serviceHost.EnsureTempDir(m_serviceHost.TempDirectory.FullName, Path.GetRandomFileName(), inheritPermissions: true, out created);
	}

	internal void RemoveDeadJobs()
	{
		m_immediateConversionManager.RemoveDeadJobs();
	}

	internal void CleanupRequestTempDirectory(LocalConversionItem request, bool noLogging)
	{
		m_serviceHost.SafeDeleteFile(request.InputTempFile, noLogging);
		m_serviceHost.SafeDeleteFile(request.OutputTempFile, noLogging);
		m_serviceHost.SafeDeleteDirectory(new DirectoryInfo(Path.GetDirectoryName(request.InputTempFile)), recursive: true, noLogging: true);
	}

	internal void CleanupRequestTempDirectoryAndRecord(Ucid ucid)
	{
		m_immediateConversionManager.CleanupRequestTempDirectoryAndRecord(ucid);
	}

	internal Result? UploadOutputFile(LocalConversionItem request)
	{
		//IL_00a4: Expected O, but got Unknown
		Log.TraceTag(1832020840u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: OnConvertComplete", this);
		try
		{
			request.UploadOutputFile();
			Log.TraceTag(26019803u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Output file uploaded", this);
		}
		catch (UnauthorizedAccessException ex)
		{
			Log.TraceTag(2143074u, Log.Category.SaveDocument, Log.Level.Warning, "{0:T}: Access denied uploading output file: {1}", request, ex);
			return Result.InsufficientPermissionsOnUpload;
		}
		catch (ReadOnlyException)
		{
			return Result.OutputFileReadOnly;
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (ex4.ErrorCode == -2146893033)
			{
				Log.TraceTag(1832020842u, Log.Category.SaveDocument, Log.Level.Warning, "{0:T}: User token has expired before the output file could be uploaded.", request);
				return Result.UserTokenExpiredBeforeUpload;
			}
			Log.TraceTag(2143075u, Log.Category.SaveDocument, Log.Level.Error, "{0:T}: Error uploading output file to Sharepoint document library: {1}", request, ex4);
			return Result.ConvertedFileCouldNotBeUploaded;
		}
		catch (Exception ex5)
		{
			Log.TraceTag(2143104u, Log.Category.SaveDocument, Log.Level.Error, "{0:T}: Error uploading output file: {1}", request, ex5);
			return Result.ConvertedFileCouldNotBeUploaded;
		}
		return null;
	}
}
