using Microsoft.Exchange.OAuth.Core;
using Microsoft.Exchange.OAuth.Core.Common;

namespace Microsoft.Office.Server.Search.Administration.Auth;

public class ChameleonProcessSettings : IProcessSettings
{
	public const string RequiredRole = "Directory.Write.All";

	public string TokenProfiles => "V1AppOnly";

	public string V1AppScopes => null;

	public string V1AppRoles => "Directory.Write.All";

	public string AllowedAudience => "https://searchdog-admin-9436.test.sponlinesearch.com";

	public bool ConvertToSidBasedIdentity => false;

	public string ConsumerMailboxApiCallerId => null;

	public bool IsGuestFeatureEnabled => false;

	public bool IsResourceSpecificMsaSupportEnabled => false;

	public string ResourceSpecificSiteId => null;

	public bool IsSapLoadingEnabled => false;

	public string ResourceType => ((object)(OAuthResourceType)3).ToString();

	public string ResourceId => null;

	public string ResourceUrlStem => null;

	public string PartnerResourceUris => "https://searchdog-admin-9436.test.sponlinesearch.com";

	public bool AcceptUnresolvedIdentities => true;

	public bool AcceptUntrustedSubjects => false;

	public bool IsRunningAtBackEnd => false;

	public bool IsMsaSupportEnabled => false;
}
