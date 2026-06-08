using System;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

[Flags]
internal enum OperationBehaviorType
{
	ConcurrentRequest = 1,
	OutOfBand = 2
}
