using System;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

[Flags]
internal enum QueueOperationFlags
{
	None = 0,
	ForceAsync = 1,
	AutoDispose = 2
}
