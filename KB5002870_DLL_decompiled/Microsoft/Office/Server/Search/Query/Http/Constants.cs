using System;

namespace Microsoft.Office.Server.Search.Query.Http;

public static class Constants
{
	public static class HeaderNames
	{
		public const string ClientMachine = "X-SP-ClientMachine";

		public const string SiteId = "X-SP-SiteId";

		public const string WebId = "X-SP-WebId";

		public const string SubscriptionId = "X-SP-SubscriptionId";

		public const string RealmId = "X-SP-RealmId";

		public const string TokenType = "X-SP-TokenType";

		public const string RedirectTypeHeader = "X-SP-RedirectType";

		public const string RedirectTypePrimaryFarm = "PrimaryFarm";

		public const string RedirectTypeTenant = "Tenant";

		public const string Authorization = "Authorization";

		public const string ContentEncoding = "Content-Encoding";

		public const string AcceptEncoding = "Accept-Encoding";
	}

	public static class ContentTypes
	{
		public const string applicationBondCompactSerialized = "application/bond-compact-serialized";

		public const string applicationBondSimpleSerialized = "application/bond-simple-serialized";

		public const string applicationBond = "application/bond";

		public const string applicationSoapXml = "application/soap+xml";

		public const string applicationOctetStream = "application/octet-stream";

		public const string applicationJson = "application/json";
	}

	internal static class MicrosoftTenant
	{
		public static readonly Guid AadObjectId = Guid.Parse("72f988bf-86f1-41af-91ab-2d7cd011db47");

		public static readonly Guid PartitionId = Guid.Parse("ec63b09b-9748-47ba-9018-beeadd405204");

		public static readonly Guid TopLevelSiteId = Guid.Parse("c5bc4bcc-1a63-4f39-8175-4f789765c0ed");

		public static readonly Guid TopLevelWebId = Guid.Parse("97b22820-0d64-44e4-8290-017aad80869d");
	}

	internal static class KillSwitches
	{
		internal static readonly Guid HttpClientConnectionGroupName = new Guid("B713E605-2015-4BFB-A6CC-0B96AF17FCC4");

		internal static readonly Guid HttpImsClientRedirectionHandler = new Guid("5F7F4CDA-B69A-4807-922C-0425AC5BA84F");

		internal static readonly Guid ChameleonClientRedirectionHandler = new Guid("14A62264-0F67-4B62-B00B-81566B869E59");

		internal static readonly Guid HttpClientDnsRefreshTimeout = new Guid("CA84B49E-87F4-4540-9038-9ECA1849D711");

		internal static readonly Guid BootstrapTokenClaimsIdentity = new Guid("BA3B922D-2C3F-4351-A2A4-B16D4B25A128");

		internal static readonly Guid ChameleonFacadeTenantRoutingOverride = new Guid("03b7eac9-6b38-46ba-bf4a-82243d0d896e");

		internal static readonly Guid SearchFarmLabelIsStringInTenantStore = new Guid("F20DBF65-239B-4B35-BE05-2AB7DFD6DDD6");
	}

	public static class RedirectionInfo
	{
		public enum RequestType
		{
			Admin,
			Query
		}

		public const string SearchFarmLabelName = "SearchFarmLabel";

		public const string TrailingSearchFarmLabelValue = "_FederatedSearch";

		public const string InstanceIdName = "";

		public const int NumRedirectionTries = 5;

		public const string QueryEndpointTemplate = "https://{0}{1}/query";

		public const string AdminEndpointTemplate = "https://{0}-sa{1}/api/chameleon";
	}

	internal static class DatacenterInfo
	{
		public const string EnvironmentProperty = "Deployment_TargetEnvironment";

		public const string EnvironmentSubTypeProperty = "Deployment_TargetEnvironmentSubtype";

		public const string DatacenterEnvironmentValue = "DataCenter";

		public const string EDogEnvironmentValue = "EDog";

		public const string DDogEnvironmentValue = "DDog";

		public const string TestEnvironment = "test";

		public const string ProdEnvironment = "prod";
	}

	public const int MaxQueryInputSize = 2097152;

	public const int DefaultHttpImsRequestTimeout = 60000;

	public const string GzipEncoding = "gzip";

	public const string EndpointCorrelationIdHeader = "SPRequestGuid";

	public const string EndpointTimingsHeader = "Endpoint-Timings";

	public const string RequestHandlerHostHeader = "Request-Handler-Host";

	public const string QueryCorrelationIdHeader = "SPResponseGuid";

	public const string SerializationMethodHeader = "Query-Serialization";

	public const string AcceptHeader = "Accept";

	public const string ContentTypeHeader = "Content-Type";

	public const string ExtraPayloadHeader = "Extra-Payload";

	public const string WwwAuthenticateHeader = "WWW-Authenticate";

	public const string XFastPrimaryFarmHeader = "X-Fast-PrimaryFarm";

	public const string LocationHeader = "Location";

	public const string SerializationMethodDataContract = "datacontract";

	public const string SerializationMethodBond = "bond";

	public const string SerializationMethodJson = "json";

	public const string QueryCorrelationId = "CorrelationId";

	public const string QueryGroupIds = "QueryGroupIds";

	public const string PrincipalClaims = "PrincipalClaims";

	public const string GroupIdClaims = "GroupIdClaims";

	public const string RouteKeyParameter = "key";

	public const string RouteKeyDomain = ".sponlinesearch.com";

	public const string HttpOkDescription = "OK";

	public const string HttpNotFoundDescription = "Not Found";

	public const string HttpInternalServerErrorDescription = "Internal Server Error";

	public const int SearchServiceApplicationFaultHttpStatusCode = 520;

	public const string FASTSearchAppId = "d021bb27-ea8a-490c-b71e-ab17f94b9e71";

	public const string SPEvoTokenType = "EVO";

	public const string ChameleonUnknownMethod = "unknown";

	public const string ChameleonParsedRequest = "X-Chameleon-Request";

	public const string ChameleonAuthenticatedPrincipal = "AuthenticatedPrincipal";

	public const string ChameleonActorPrincipal = "ActorPrincipal";

	public const string ChameleonBootstrapToken = "BootstrapToken";

	public static readonly Guid ChameleonClaimsPrincipalKillSwitch = new Guid("6a1f6937-8e1c-400b-99bd-726e3347a8a5");

	public static readonly Guid HeartbeatTenant = new Guid("e9654f11-1c7d-4321-b106-173fb2f7f423");

	public static readonly Guid DefaultTenant = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");

	public static readonly SearchScope HeartbeatScope = new SearchScope(HeartbeatTenant, Guid.Empty, Guid.Empty);

	public static readonly Guid NonExistingTenant = new Guid("58BE5E6E-87E8-40B0-861F-68EE456D0743");

	public static readonly SearchScope NotAuthenticatedScope = new SearchScope(NonExistingTenant, Guid.Empty, Guid.Empty);
}
