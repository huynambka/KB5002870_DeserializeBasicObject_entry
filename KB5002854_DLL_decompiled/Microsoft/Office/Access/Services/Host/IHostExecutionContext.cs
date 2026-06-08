using System;

namespace Microsoft.Office.Access.Services.Host;

internal interface IHostExecutionContext
{
	IDisposable Inherit();
}
