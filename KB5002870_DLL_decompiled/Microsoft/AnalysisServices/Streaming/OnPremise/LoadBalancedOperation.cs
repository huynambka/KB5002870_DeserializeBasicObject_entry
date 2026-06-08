using System;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public class LoadBalancedOperation : IDisposable
{
	private IDisposable keepAliveToken;

	private Server server;

	public Server Server => server;

	public LoadBalancedOperation(Server server)
	{
		keepAliveToken = server.KeepAlive();
		this.server = server;
	}

	~LoadBalancedOperation()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && keepAliveToken != null)
		{
			keepAliveToken.Dispose();
			keepAliveToken = null;
		}
	}

	internal void EndKeepAlive()
	{
		if (keepAliveToken != null)
		{
			keepAliveToken.Dispose();
			keepAliveToken = null;
		}
	}
}
