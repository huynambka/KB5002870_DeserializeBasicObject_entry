namespace Microsoft.Office.SecureStoreService.Server;

internal sealed class SecureStoreServiceConstants
{
	public const string VirtualPath = "SecureStoreService.svc";

	public const string InstallSetupPath = "WebServices\\SecureStore";

	public const string SqlProvisionFile = "Template\\sql\\SecureStoreDb.sql";

	public const string ContentDbSqlProvisionFile = "Template\\sql\\SecureStoreContentDb.sql";

	public const string ContentDbStartSqlProvisionFile = "Template\\sql\\SecureStoreContentDbStart.sql";

	public const string ContentDbStartSqlProvisionFileUnpartitioned = "Template\\sql\\SecureStoreContentDbStartU.sql";

	public const string ContentDbUpdateSqlProvisionFile = "Template\\sql\\SecureStoreContentDbUpdate.sql";

	public const string Version = "1.0.0.0";

	public const string ProxyConfigFile = "proxy.config";

	public const string BindingName = "SecureStoreApplicationBinding";

	public const string ApplicationGuid = "B85F20D0-BDED-4aa9-9449-F0005B4A0482";

	public const string ApplicationClassIdGuid = "3B4573CC-A89D-458c-8AC1-3447531285CC";

	public const string ApplicationProxyGuid = "482523D7-BBF9-4EB7-A113-C4601AF34333";

	public const string ServiceDatabaseGuid = "F65B989F-444E-4AF2-8CAC-1C8F50E378B3";

	public const string ServiceGuid = "5787BB2F-87EF-4764-99F5-0DD20F87FEB5";

	public const string ServiceInstanceGuid = "84C582ED-5773-4E0B-9145-2A39604F7C84";

	public const string ServiceProxyGuid = "A95A4CA4-C6A8-43A5-B9B4-6C2298A103A4";

	public const string SecureServiceStateGuid = "E5CF4F9A-78D5-4c9a-AB8C-416928091CC7";

	public const int KeyByteSize = 32;

	public const int IVByteSize = 16;

	public const int EncryptedKeyByteSize = 48;

	public const int ChecksumByteSize = 96;

	public const string SecureStoreRegistryBase = "SOFTWARE\\Microsoft\\Office Server\\14.0\\SecureStoreService";

	public const int MaxCredentialsLength = 512;
}
