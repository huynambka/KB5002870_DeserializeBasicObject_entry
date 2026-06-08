using System;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.ConversionServices.Local;

[DataContract]
internal sealed class LocalWorkerRequest : WorkerRequest
{
	internal LocalWorkerRequest(Guid requestId, IAppSettings appSettings)
	{
		((WorkerRequest)this).Guid = requestId;
		((WorkerRequest)this).Settings = appSettings as AppSettings;
	}

	public sealed override IRequestHandler GetRequestHandler(IAppServerHost appServerHost, AppManagerProxy appManagerProxy)
	{
		if (appServerHost == null)
		{
			throw new ArgumentNullException("appServerHost");
		}
		if (appManagerProxy == null)
		{
			throw new ArgumentNullException("appManagerProxy");
		}
		IServer server = appServerHost.GetServer();
		IViewerServer viewerServer = (IViewerServer)(object)((server is IViewerServer) ? server : null);
		return (IRequestHandler)(object)new LocalWorkerRequestHandler(viewerServer, appManagerProxy);
	}

	public override bool IsFileTypeEnabled(string fileExtension)
	{
		return true;
	}
}
