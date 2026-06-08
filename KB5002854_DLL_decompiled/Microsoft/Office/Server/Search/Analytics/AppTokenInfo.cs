using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal class AppTokenInfo
{
	internal string AppToken { get; set; }

	internal DateTimeOffset ExpiresOn { get; set; }

	internal DateTimeOffset CreatedTime { get; set; }
}
