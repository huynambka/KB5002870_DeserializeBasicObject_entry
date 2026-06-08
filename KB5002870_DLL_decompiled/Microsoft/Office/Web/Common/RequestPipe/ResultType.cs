using System;

namespace Microsoft.Office.Web.Common.RequestPipe;

[Flags]
public enum ResultType
{
	FrameworkResult = 0x10000,
	ServerResult = 0x20000
}
