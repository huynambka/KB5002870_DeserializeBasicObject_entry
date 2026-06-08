using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Common;

public class DiagnosticsRequest
{
	public DebugMode DebugMode { get; set; }

	public string TdsMachineName { get; set; }

	public string OAuthTokenOverride { get; set; }

	public BasicCredential BasicCredential { get; set; }

	public string SpoMyToken { get; set; }

	public string SpoMySiteUrl { get; set; }

	public IList<string> EmailAddresses { get; set; }

	public bool ShouldEmitXapDebugSpew { get; set; }

	public bool ShouldEmitXapPluginResponses { get; set; }
}
