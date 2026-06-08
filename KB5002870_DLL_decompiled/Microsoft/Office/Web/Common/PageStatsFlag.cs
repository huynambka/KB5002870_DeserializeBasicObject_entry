using System;

namespace Microsoft.Office.Web.Common;

[Flags]
public enum PageStatsFlag
{
	None = 0,
	ShowOnClient = 1,
	CollectOnClient = 2,
	CollectOnServer = 4,
	CollectFromHost = 8,
	WriteToUls = 0x10
}
