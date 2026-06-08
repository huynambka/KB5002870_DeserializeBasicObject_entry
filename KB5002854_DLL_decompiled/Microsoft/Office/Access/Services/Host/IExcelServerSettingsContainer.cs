namespace Microsoft.Office.Access.Services.Host;

internal interface IExcelServerSettingsContainer
{
	EncryptedConnectionMode RequireEncryptedUserConnection { get; }

	bool TerminateProcessOnAccessViolation { get; }

	int MaxSiteCollectionAnonymousSessions { get; }

	int MaxUnusedObjectAge { get; }

	int MemoryCacheThreshold { get; }
}
