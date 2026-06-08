using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Http;
using System.Web;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal interface IDelveApiContext
{
	HttpContext RequestContext { get; }

	Uri ApiRootUrl { get; }

	NameValueCollection RequestHttpHeaders { get; }

	bool IsOriginalRequestThread { get; }

	Uri SharePointServerUrl { get; }

	Uri ExchangeServerUrl { get; }

	Uri AzureActiveDirectoryServerUrl { get; }

	Uri YammerApiUrl { get; }

	IFlightConfiguration FlightConfiguration { get; }

	string UserDisplayName { get; }

	string UserName { get; }

	string UserPrincipalName { get; }

	Guid SiteSubscriptionId { get; }

	Guid UserAadObjectId { get; }

	string ClientType { get; }

	string ClientTypeScenario { get; set; }

	string ClientVersion { get; }

	string LatestKnownClientVersion { get; }

	ClientPlatform ClientPlatform { get; }

	string RawClientType { get; }

	bool EdogFwdOverride { get; }

	bool ForceProdDiscoveryOverride { get; }

	bool LegacyExoPreviewAddressOverride { get; }

	TargetPlatform ProfileImagesTargetPlatformOverride { get; }

	bool NoQueryThreadsOverride { get; }

	bool OlsLocalhostOverride { get; }

	bool OlsModifiedBoardOverride { get; }

	bool OlsRelatedPeopleOverride { get; }

	HashSet<string> RequestOverrideFlags { get; }

	string DiscoveryServiceAccessToken { get; }

	string EwsAccessToken { get; }

	string ExoAccessS2SToken { get; }

	string AzureActiveDirectoryAccessToken { get; }

	IDataAccessFactory DataAccessFactory { get; }

	string DelveOfficeGraphBasicAuthHeader { get; }

	HostFabric Fabric { get; }

	void ValidateHeader(HttpRequestMessage request, bool throwIfPlatformHeaderMissing);
}
