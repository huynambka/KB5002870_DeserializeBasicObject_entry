using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.ConversionServices.Local;

internal sealed class LocalWorkerRequestHandler : IRequestHandler, IFormattable, IDisposable
{
	private bool m_disposed;

	private IViewerServer m_viewerServer;

	private AppManagerProxy m_appManagerProxy;

	private LocalWorkerRequest m_workerRequest;

	private string m_inputFile;

	internal LocalWorkerRequestHandler(IViewerServer viewerServer, AppManagerProxy appManagerProxy)
	{
		m_viewerServer = viewerServer;
		m_appManagerProxy = appManagerProxy;
	}

	void IRequestHandler.Initialize(WorkerRequest request, FileItem fileItem)
	{
		m_workerRequest = (LocalWorkerRequest)(object)request;
		m_inputFile = fileItem.FileName;
		m_appManagerProxy.RegisterInputItem(fileItem);
		m_appManagerProxy.RegisterRequestHandler((IRequestHandler)(object)this);
	}

	ConversionResponse IRequestHandler.Execute()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		Log.TraceTag(1832020845u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Opening document", this);
		stopwatch.Start();
		ServerResult val = m_viewerServer.OpenDocument((ViewFormat)5, m_inputFile);
		stopwatch.Stop();
		Log.TraceTag(1832020846u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Open complete: {1}; time = {2:N} ms", this, val.ServerResultCode, stopwatch.ElapsedMilliseconds);
		if (!(val != ServerResult.Success))
		{
			stopwatch.Reset();
			Log.TraceTag(1832020847u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Saving document", this);
			stopwatch.Start();
			val = m_viewerServer.RenderSections(GetOutputFormat(), 0, 0);
			stopwatch.Stop();
			Log.TraceTag(1832020848u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Save complete: {1}; time = {2:N} ms", this, val.ServerResultCode, stopwatch.ElapsedMilliseconds);
			return new ConversionResponse(val);
		}
		return new ConversionResponse(val);
	}

	ServerResult IRequestHandler.ExecuteExtraWork()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ServerResult.Success;
	}

	void IRequestHandler.Cleanup()
	{
		m_viewerServer.CloseDocument();
		m_appManagerProxy.UnregisterRequestHandler();
		m_workerRequest = null;
	}

	void IRequestHandler.ReportUnManagedUnhandledException(IntPtr exceptionPointers)
	{
		m_viewerServer.ReportUnManagedUnhandledException(exceptionPointers);
	}

	IAppSettings IRequestHandler.GetSettings()
	{
		return (IAppSettings)(object)((WorkerRequest)m_workerRequest).Settings;
	}

	bool IRequestHandler.IsFileTypeEnabled(string fileExtension)
	{
		return true;
	}

	private ViewFormat GetOutputFormat()
	{
		string value = null;
		if (((WorkerRequest)m_workerRequest).Settings.TryGetValue("outputFile", ref value))
		{
			string text = Path.GetExtension(value).ToLowerInvariant();
			if (text == ".rtf")
			{
				return (ViewFormat)9;
			}
		}
		return (ViewFormat)5;
	}

	private void Dispose(bool managed)
	{
		if (m_disposed)
		{
			return;
		}
		if (managed)
		{
			if (m_appManagerProxy != null)
			{
				m_appManagerProxy.Dispose();
				m_appManagerProxy = null;
			}
			m_viewerServer = null;
			m_workerRequest = null;
		}
		m_disposed = true;
	}

	void IDisposable.Dispose()
	{
		Dispose(managed: true);
		GC.SuppressFinalize(this);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (string.Equals(format, "T", StringComparison.Ordinal))
		{
			if (m_workerRequest == null)
			{
				return "Request Handler";
			}
			return string.Format(formatProvider, "Request {0}", new object[1] { ((WorkerRequest)m_workerRequest).Guid });
		}
		return ToString();
	}
}
