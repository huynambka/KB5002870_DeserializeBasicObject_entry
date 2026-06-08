using System;
using System.Threading;

namespace Microsoft.Office.Project.Server.Services;

internal interface IExecProcess : IDisposable
{
	EventWaitHandle NamedEvent { get; }

	WaitHandle WaitHandle { get; }

	bool Signaled { get; }

	int WaitHandleIndex { get; set; }

	Guid SAGuid { get; }

	string ServiceName { get; }

	string ServiceAppName { get; }

	string ExecPath { get; }

	void Start();

	void Stop();
}
