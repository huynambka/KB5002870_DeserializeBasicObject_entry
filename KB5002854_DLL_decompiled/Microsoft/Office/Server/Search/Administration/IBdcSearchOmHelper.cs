using System;

namespace Microsoft.Office.Server.Search.Administration;

internal interface IBdcSearchOmHelper
{
	Uri BuildStartAddress(string searchApplicationName, string bdcApplicationName);

	void ParseStartAddress(Uri startAddress, out string searchApplicationName, out string bdcApplicationName);

	void SetBdcThreadContext(string searchAppName);
}
