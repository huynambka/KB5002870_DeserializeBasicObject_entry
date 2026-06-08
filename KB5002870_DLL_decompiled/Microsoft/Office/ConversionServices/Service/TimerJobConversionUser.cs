using System;
using System.Data.SqlClient;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class TimerJobConversionUser : IConversionUser
{
	private LocalController m_localController;

	public ULSCatBase LogCategory => Log.Category.TimerJob;

	internal TimerJobConversionUser(LocalController localController)
	{
		m_localController = localController;
	}

	public Result? BeginProcessRequest(LocalConversionItem convertRequest)
	{
		Log.TraceTag(1835481399u, Log.Category.TimerJob, Log.Level.Info, "Timer job conversion starts", convertRequest);
		m_localController.WorkerProcessManager.BeginProcessRequest((ConversionSession)(object)convertRequest, (AsyncCallback)m_localController.OnConvertComplete, (object)convertRequest);
		return null;
	}

	public void RegisterItem(bool isStream, LocalConversionItem convertRequest, Guid? partitionId)
	{
	}

	public void OnDownloadFailed(LocalConversionItem request, Result messageId, Exception exc, SPException spExc)
	{
		switch (messageId)
		{
		case Result.FileNotFoundInSharepointLibrary:
			Log.TraceTag(1835481400u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Input file was not found.", request);
			break;
		case Result.InsufficientPermissionsOnDownload:
			Log.TraceTag(2143116u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: Access denied downloading input file: {1}", request, exc);
			break;
		case Result.UserTokenExpiredBeforeDownload:
			Log.TraceTag(1835481441u, Log.Category.TimerJob, Log.Level.Warning, "{0:T}: User's user token has expired before input file could be downloaded.", request);
			break;
		case Result.InputFileCouldNotBeDownloaded:
			Log.TraceTag(2143117u, Log.Category.TimerJob, Log.Level.Error, "{0:T}: Error downloading input file to temp file: {1}", request, spExc);
			break;
		}
		m_localController.OnDownloadFailedCore(request, messageId, this);
		int num = m_localController.RemoveAssignedItem();
		Log.TraceTag(1061986u, LogCategory, Log.Level.Verbose, "{0:T}: Removed assigned item; item count = {1}", m_localController, num);
	}

	public void UpdateFailedItem(Ucid ucid, Result messageId, bool allowMoreAttempts)
	{
		Log.TraceTag(1835481443u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Timer job conversion failed", ucid);
		try
		{
			m_localController.ServiceHost.ServiceApp.Database.UpdateFailedItem(ucid, messageId, allowMoreAttempts);
		}
		catch (FaultException<ReadOnlyFault>)
		{
			Log.TraceTag(1859662u, Log.Category.TimerJob, Log.Level.Info, "{0:T}: Item could not be updated due to read-only database", ucid);
		}
		catch (SqlException ex2)
		{
			Log.TraceTag(1859663u, Log.Category.TimerJob, Log.Level.Error, "{0:T}: Item could not be updated due to SqlException {1}", ucid, ex2);
		}
	}

	public void UpdateItem(Result? resultCode, LocalConversionItem request)
	{
		try
		{
			if (!resultCode.HasValue)
			{
				Log.TraceTag(1835481444u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Success: <{1}> uploaded to <{2}>", m_localController, request.InputFile, request.OutputFile);
				m_localController.ServiceHost.ServiceApp.Database.UpdateSucceededItem(request.Ucid);
			}
			else
			{
				Log.TraceTag(1835481445u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Failure: <{1}> not uploaded to <{2}> ({3})", m_localController, request.InputFile, request.OutputFile, resultCode);
				m_localController.ServiceHost.ServiceApp.Database.UpdateFailedItem(request.Ucid, resultCode.Value, resultCode.Value.IsRetryable());
			}
		}
		catch (FaultException<ReadOnlyFault>)
		{
			Log.TraceTag(1859664u, Log.Category.SaveDocument, Log.Level.Info, "{0:T}: Item with input <{1}> and output <{2}> could not be updated due to read-only database", m_localController, request.InputFile, request.OutputFile);
		}
		catch (SqlException ex2)
		{
			Log.TraceTag(1859665u, Log.Category.SaveDocument, Log.Level.Error, "{0:T}: Item with input <{1}> and output <{2}> could not be updated due to SqlException {3}", m_localController, request.InputFile, request.OutputFile, ex2);
		}
	}

	public void SetWaitHandle(Ucid ucid)
	{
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
