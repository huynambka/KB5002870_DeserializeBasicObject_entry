using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal sealed class SignalsFilter
{
	public bool SendModified { get; set; }

	public bool SendViewed { get; set; }

	public bool SendOneNote { get; set; }

	public bool SendPageViewed { get; set; }

	public bool SendClientViewSignaled { get; set; }

	public bool SkipMissingUserAgent { get; set; }

	public Dictionary<string, List<string>> ExcludedUserAgents { get; set; }
}
