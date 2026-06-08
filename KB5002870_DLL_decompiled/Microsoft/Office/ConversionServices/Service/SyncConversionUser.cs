using System;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class SyncConversionUser : IConversionUser
{
	private LocalController m_localController;

	public ULSCatBase LogCategory => Log.Category.SyncJob;

	internal SyncConversionUser(LocalController localController)
	{
		m_localController = localController;
	}

	public Result? BeginProcessRequest(LocalConversionItem convertRequest)
	{
		Log.TraceTag(1835481208u, Log.Category.SyncJob, Log.Level.Info, "{0:T}: Sync job conversion starts", convertRequest);
		convertRequest.IsSyncJob = true;
		m_localController.WorkerProcessManager.BeginProcessRequest((ConversionSession)(object)convertRequest, (AsyncCallback)m_localController.OnSyncConvertComplete, (object)convertRequest);
		Result? result = m_localController.CheckJobStatus(convertRequest.Ucid, Constants.ImmediateJobWaitDefault);
		Result? result2 = result;
		if (result2.GetValueOrDefault() != Result.NotFailed || !result2.HasValue)
		{
			m_localController.ImmediateConversionManager.MarkJobFinished(convertRequest.Ucid, DateTime.Now, result);
			if (!result.HasValue)
			{
				Log.TraceTag(81947u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job conversion completed successfully", convertRequest);
			}
			else
			{
				Log.TraceTag(81948u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job conversion failed", convertRequest);
			}
		}
		else
		{
			Log.TraceTag(81949u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job conversion takes too long. Don't wait anymore. Check its status later", convertRequest);
		}
		return result;
	}

	public void RegisterItem(bool isStream, LocalConversionItem convertRequest, Guid? partitionId)
	{
		Log.TraceTag(104463u, Log.Category.SyncJob, Log.Level.Info, "Register a sync job {0}", convertRequest.Ucid);
		m_localController.ImmediateConversionManager.Register(isStream, convertRequest, partitionId);
	}

	public void OnDownloadFailed(LocalConversionItem request, Result messageId, Exception exc, SPException spExc)
	{
		switch (messageId)
		{
		case Result.FileNotFoundInSharepointLibrary:
			Log.TraceTag(1835481392u, Log.Category.SyncJob, Log.Level.Warning, "{0:T}: Input file was not found.", request);
			break;
		case Result.InsufficientPermissionsOnDownload:
			Log.TraceTag(2143114u, Log.Category.SyncJob, Log.Level.Warning, "{0:T}: Access denied downloading input file: {1}", request, exc);
			break;
		case Result.UserTokenExpiredBeforeDownload:
			Log.TraceTag(1835481394u, Log.Category.SyncJob, Log.Level.Warning, "{0:T}: User's user token has expired before input file could be downloaded.", request);
			break;
		case Result.InputFileCouldNotBeDownloaded:
			Log.TraceTag(2143115u, Log.Category.SyncJob, Log.Level.Error, "{0:T}: Error downloading input file to temp file: {1}", request, spExc);
			break;
		}
		m_localController.DecrementCurrentSyncConversionRequests();
		m_localController.OnDownloadFailedCore(request, messageId, this);
	}

	public void UpdateFailedItem(Ucid ucid, Result messageId, bool allowMoreAttempts)
	{
		Log.TraceTag(1835481396u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync job conversion failed {1}", ucid, messageId);
		m_localController.ImmediateConversionManager.MarkJobFinished(ucid, DateTime.Now, messageId);
	}

	public void UpdateItem(Result? resultCode, LocalConversionItem request)
	{
		if (!resultCode.HasValue)
		{
			Log.TraceTag(1835481397u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Success: <{1}> uploaded to <{2}>", m_localController, request.InputFile, request.OutputFile);
		}
		else
		{
			Log.TraceTag(1835481398u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Failure: <{1}> not uploaded to <{2}> ({3})", m_localController, request.InputFile, request.OutputFile, resultCode);
		}
		m_localController.ImmediateConversionManager.MarkJobFinished(request.Ucid, DateTime.Now, resultCode);
	}

	public void SetWaitHandle(Ucid ucid)
	{
		m_localController.ImmediateConversionManager.SetWaitHandle(ucid);
	}

	public Result? UploadOutputFile(LocalConversionItem request)
	{
		return m_localController.UploadOutputFile(request);
	}

	public void CleanupRequestTempDirectory(LocalConversionItem request, bool noLogging)
	{
		m_localController.CleanupRequestTempDirectory(request, noLogging);
	}
}
