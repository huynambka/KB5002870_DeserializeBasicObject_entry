using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SPDataLeakagePreventionStatusInfoPropertyNames
{
	public const string ContainsConfidentialInfo = "ContainsConfidentialInfo";

	public const string ContainsConfidentialInfoLearnMoreUrl = "ContainsConfidentialInfoLearnMoreUrl";

	public const string ExternalSharingTipsEnabled = "ExternalSharingTipsEnabled";

	public const string ExternalSharingTipsLearnMoreUrl = "ExternalSharingTipsLearnMoreUrl";
}
