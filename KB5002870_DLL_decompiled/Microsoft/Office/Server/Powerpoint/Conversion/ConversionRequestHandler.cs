using System;
using System.Threading;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal sealed class ConversionRequestHandler : IRequestHandler, IDisposable
{
	private IViewerServer m_viewerServer;

	private AppManagerProxy m_appManagerProxy;

	private ConversionWorkerRequest m_workerRequest;

	private string m_sourceFile;

	private bool m_disposed;

	public ConversionRequestHandler(IViewerServer viewerServer, AppManagerProxy appManagerProxy)
	{
		if (viewerServer == null)
		{
			throw new ArgumentNullException("viewerServer");
		}
		if (appManagerProxy == null)
		{
			throw new ArgumentNullException("appManagerProxy");
		}
		m_viewerServer = viewerServer;
		m_appManagerProxy = appManagerProxy;
	}

	public void Initialize(WorkerRequest request, FileItem fileItem)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		m_workerRequest = (ConversionWorkerRequest)(object)request;
		if (fileItem == null)
		{
			throw new ArgumentNullException("fileItem");
		}
		if (string.IsNullOrEmpty(fileItem.FileName))
		{
			throw new ArgumentException("FileName is null or empty", "fileItem");
		}
		m_appManagerProxy.RegisterInputItem(fileItem);
		m_appManagerProxy.RegisterRequestHandler((IRequestHandler)(object)this);
		m_sourceFile = fileItem.FileName;
	}

	public ConversionResponse Execute()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		m_appManagerProxy.TraceTag(0u, (LogCategory)684, (Level)1, "ConversionRequestHandler::Execute - Processing request {0}", new object[1] { ((WorkerRequest)m_workerRequest).Guid.ToString() });
		if (!(m_viewerServer.OpenDocument(m_workerRequest.ViewFormat, m_sourceFile) != ServerResult.Success))
		{
			int num = 0;
			if (!(m_viewerServer.GetSectionCount(m_workerRequest.ViewFormat, ref num) != ServerResult.Success))
			{
				return new ConversionResponse(m_viewerServer.RenderSections(m_workerRequest.ViewFormat, 0, num));
			}
			return new ConversionResponse(ServerResult.CantCreateDocument);
		}
		return new ConversionResponse(ServerResult.CantOpenDocument);
	}

	public ServerResult ExecuteExtraWork()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ServerResult.Success;
	}

	public void Cleanup()
	{
		m_viewerServer.CloseDocument();
		m_appManagerProxy.UnregisterRequestHandler();
	}

	public void ReportUnManagedUnhandledException(IntPtr exceptionPointers)
	{
		m_viewerServer.ReportUnManagedUnhandledException(exceptionPointers);
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			AppManagerProxy val = Interlocked.Exchange(ref m_appManagerProxy, null);
			if (val != null)
			{
				val.Dispose();
			}
			m_disposed = true;
		}
	}

	public IAppSettings GetSettings()
	{
		return (IAppSettings)(object)((WorkerRequest)m_workerRequest).Settings;
	}

	public bool IsFileTypeEnabled(string fileExtension)
	{
		return ((WorkerRequest)m_workerRequest).IsFileTypeEnabled(fileExtension);
	}
}
