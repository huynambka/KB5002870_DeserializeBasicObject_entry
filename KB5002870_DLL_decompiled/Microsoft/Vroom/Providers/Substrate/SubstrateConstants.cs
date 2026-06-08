namespace Microsoft.Vroom.Providers.Substrate;

public class SubstrateConstants
{
	public class Headers
	{
		public const string AnchorMailboxHeaderName = "X-AnchorMailbox";

		public const string AuthorizationTokenBearer = "Bearer";

		public const string ExchangeBehaviorHeaderFormat = "exchange.behavior=\"{0}\"";

		public const string PreferHeaderName = "Prefer";

		public const string PreferenceAppliedHeaderName = "Preference-Applied";

		public const string OutlookTimezoneHeaderFormat = ",outlook.timezone=\"{0}\"";

		public const string SkipSecurityTrimmingHeaderValue = "substrate.skip-file-security-trimming";
	}

	public class Request
	{
		internal const string DebugTokenHeaderName = "DebugBearerToken";

		internal const string DebugProxyAddressHeaderName = "DebugProxyAddress";

		internal const int KeepAliveInterval = 2000;

		internal const int KeepAliveTimeout = 1000;

		internal const string RequestIdHeader = "request-id";

		internal const int MaxConcurrentHttpOperations = 100;

		internal const int MaxIdleTimeout = 60000;
	}

	public class Scopes
	{
		internal const string ExoFilesReadAllPermissions = "Files.Read.All";

		internal const string ExoSkipFileSecurityTrimmingPermissions = "Privilege.SkipFileSecurityTrimming";
	}
}
