namespace Microsoft.Office.Server.Administration;

internal interface ISharedServiceInstance
{
	bool RequiresAdministrationService { get; }

	void Synchronize();
}
