using System;

namespace Microsoft.SharePoint.Client;

public interface IClientServiceMonitoredScope : IDisposable
{
	void LogException(Exception exception);
}
