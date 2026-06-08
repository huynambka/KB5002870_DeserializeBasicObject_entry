using System.Threading;

namespace Microsoft.Office.Access.Services.DataServer;

internal interface IThreadPool
{
	void Queue(WaitCallback callback, object callerState, ManagedContextBase context);
}
