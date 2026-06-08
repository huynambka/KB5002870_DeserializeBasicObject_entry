using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class TopologyConstants
{
	internal const string SharePointConfigurationKeyName = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	internal const string WebServerExtensionsKeyName = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0";

	internal const string WssKeyName = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

	internal const string ConfigDbKeyName = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\Secure\\ConfigDb";

	internal const string ConfigDbDsnValueName = "dsn";

	internal const string InstallScriptPath = "SPSSiteScripts\\";

	internal const int SiteNameMaxLength = 128;

	internal const int SitePathMaxLength = 255;

	internal const int NameMaxLength = 128;

	internal const int DisplayNameMaxLength = 128;

	internal const int UrlMaxLength = 255;

	internal const int ServerAddressMaxLength = 128;

	internal const int ServiceInstanceMaxLength = 128;

	internal const int ConnectionStringMaxLength = 384;

	internal const int MailAddressMaxLength = 128;

	internal const int VersionMaxLength = 64;

	internal const int VServerFriendlyNameMaxLength = 64;

	internal const int MappedUrlPrefixMaxLength = 256;

	internal const int CharsetEncodingMaxLength = 128;

	internal const int DeletedConcurrencyError = 50002;

	internal const int UpdatedConcurrencyError = 50003;

	internal const int NotLockOwnerError = 50004;

	internal const int DatabaseCapacityError = 50005;

	internal const int DuplicateNoZoneUrlError = 50101;

	internal const int DuplicateIntranetUrlError = 50102;

	internal const int DuplicateExtranetUrlError = 50103;

	internal const int DuplicateCustomUrlError = 50104;

	internal const int PortalZoneMaxValue = 4;

	internal const string EmptyGuidArgumentExceptionMessage = "Value cannot be Guid.Empty.";

	internal const string InvalidObjectIdArgumentExceptionMessage = "Value does not have a valid object identifier. (Guid.Empty)";
}
