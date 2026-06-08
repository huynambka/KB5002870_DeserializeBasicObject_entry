using Microsoft.Exchange.OAuth.Core;
using Microsoft.Exchange.OAuth.Core.Common;

namespace Microsoft.Office.Server.Search.Administration.Auth;

internal class ProcessSettings : IProcessSettings
{
	public const string RequiredScope = "sites.search.all";

	public string TokenProfiles => "StiUser|StiActAs";

	public string V1AppScopes => "sites.search.all";

	public string V1AppRoles => null;

	public string AllowedAudience => "https://test.sponlinesearch.com|https://prod.sponlinesearch.com";

	public bool ConvertToSidBasedIdentity => false;

	public string ConsumerMailboxApiCallerId => null;

	public bool IsGuestFeatureEnabled => false;

	public bool IsResourceSpecificMsaSupportEnabled => false;

	public string ResourceSpecificSiteId => null;

	public bool IsSapLoadingEnabled => false;

	public string ResourceType => ((object)(OAuthResourceType)3).ToString();

	public string ResourceId => null;

	public string ResourceUrlStem => null;

	public string PartnerResourceUris => "https://test.sponlinesearch.com|https://prod.sponlinesearch.com";

	public bool AcceptUnresolvedIdentities => true;

	public bool AcceptUntrustedSubjects => false;

	public bool IsRunningAtBackEnd => false;

	public bool IsMsaSupportEnabled => false;
}
