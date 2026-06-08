namespace Microsoft.Office.Web.Common;

public interface IServerFarmHealthResult
{
	OfficeServiceType ServiceType { get; set; }

	int CountOfHealtyMachines { get; }

	int CountOfMachines { get; }

	bool HasMachineMissing { get; }
}
