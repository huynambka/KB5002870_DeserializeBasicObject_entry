using System;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class SyncStreamConversionUser : IConversionUser
{
	private LocalController m_localController;

	public ULSCatBase LogCategory => Log.Category.SyncJob;

	internal SyncStreamConversionUser(LocalController localController)
	{
		m_localController = localController;
	}

	public Result? BeginProcessRequest(LocalConversionItem convertRequest)
	{
		Log.TraceTag(104464u, Log.Category.SyncJob, Log.Level.Info, "{0:T}: Sync Stream job conversion starts", convertRequest);
		convertRequest.IsSyncJob = true;
		m_localController.WorkerProcessManager.BeginProcessRequest((ConversionSession)(object)convertRequest, (AsyncCallback)m_localController.OnSyncStreamConvertComplete, (object)convertRequest);
		Result? result = m_localController.CheckJobStatus(convertRequest.Ucid, Constants.ImmediateJobWaitDefault);
		Result? result2 = result;
		if (result2.GetValueOrDefault() != Result.NotFailed || !result2.HasValue)
		{
			m_localController.ImmediateConversionManager.MarkJobFinished(convertRequest.Ucid, DateTime.Now, result);
			if (!result.HasValue)
			{
				Log.TraceTag(104465u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync Stream job conversion completed successfully", convertRequest);
			}
			else
			{
				Log.TraceTag(104466u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync Stream job conversion failed", convertRequest);
			}
		}
		else
		{
			Log.TraceTag(104467u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync Stream job conversion takes too long. Don't wait anymore. Check its status later", convertRequest);
		}
		return result;
	}

	public void RegisterItem(bool isStream, LocalConversionItem convertRequest, Guid? partitionId)
	{
		Log.TraceTag(104468u, Log.Category.SyncJob, Log.Level.Info, "Register a sync stream job {0}", convertRequest.Ucid);
		m_localController.ImmediateConversionManager.Register(isStream, convertRequest, partitionId);
	}

	public void OnDownloadFailed(LocalConversionItem request, Result messageId, Exception exc, SPException spExc)
	{
	}

	public void UpdateFailedItem(Ucid ucid, Result messageId, bool allowMoreAttempts)
	{
		Log.TraceTag(104469u, Log.Category.SyncJob, Log.Level.Verbose, "{0:T}: Sync stream job conversion failed {1}", ucid, messageId);
		m_localController.ImmediateConversionManager.MarkJobFinished(ucid, DateTime.Now, messageId);
	}

	public void UpdateItem(Result? resultCode, LocalConversionItem request)
	{
		if (!resultCode.HasValue)
		{
			Log.TraceTag(104470u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Success: uploaded for ucid: {1}", m_localController, request.Ucid);
		}
		else
		{
			Log.TraceTag(104471u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Failure: not uploaded for ucid: <{1}> ({2})", m_localController, request.Ucid, resultCode);
		}
		m_localController.ImmediateConversionManager.MarkJobFinished(request.Ucid, DateTime.Now, resultCode);
	}

	public void SetWaitHandle(Ucid ucid)
	{
		m_localController.ImmediateConversionManager.SetWaitHandle(ucid);
	}

	public Result? UploadOutputFile(LocalConversionItem request)
	{
		return null;
	}

	public void CleanupRequestTempDirectory(LocalConversionItem request, bool noLogging)
	{
	}
}
