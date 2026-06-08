using System;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common.RequestPipe;

public interface ISandboxedWorker
{
	Guid Guid { get; }

	void NotifyNewChildProcessInWorker(Process childProcess);
}
