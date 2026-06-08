using System;

namespace Microsoft.Office.Access.Server;

internal interface IHostExecutionContext
{
	IDisposable Inherit();
}
