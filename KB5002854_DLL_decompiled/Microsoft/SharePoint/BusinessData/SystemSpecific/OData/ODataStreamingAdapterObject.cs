using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.Data.OData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ODataStreamingAdapterObject : IStreamingAdapterObject, IDisposable
{
	private IBCSODataResponse odataResponseMsg;

	private IConnectionManager connectionManager;

	private ODataConnection odataConnection;

	private bool explicitlyManaged;

	private Stream stream;

	private bool disposed;

	public ODataStreamingAdapterObject(IBCSODataResponse response, IConnectionManager manager, ODataConnection connection, bool connectionExplicitlyManaged)
	{
		odataResponseMsg = response;
		connectionManager = manager;
		odataConnection = connection;
		explicitlyManaged = connectionExplicitlyManaged;
		stream = ((IODataResponseMessage)odataResponseMsg).GetStream();
	}

	~ODataStreamingAdapterObject()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public Stream GetStream()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		return stream;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			if (stream != null)
			{
				stream.Dispose();
				stream = null;
			}
			if (odataResponseMsg != null)
			{
				odataResponseMsg.Dispose();
				odataResponseMsg = null;
			}
			if (!explicitlyManaged)
			{
				connectionManager.CloseConnection((object)odataConnection);
			}
		}
		disposed = true;
	}
}
