using System;

namespace Microsoft.SharePoint;

public sealed class SPMaxSPRequestResourcesScope : IDisposable
{
	private int m_previousValue;

	public SPMaxSPRequestResourcesScope(int maxSPRequestResources)
	{
		m_previousValue = SPRequestManager.MaxSPRequestsInThread;
		SPRequestManager.MaxSPRequestsInThread = maxSPRequestResources;
	}

	public void Dispose()
	{
		SPRequestManager.MaxSPRequestsInThread = m_previousValue;
	}
}
