namespace Microsoft.Office.Web.Common;

public class ServerFarmHealthResult : IServerFarmHealthResult
{
	public OfficeServiceType ServiceType { get; set; }

	public int CountOfHealtyMachines { get; set; }

	public int CountOfMachines { get; set; }

	public bool HasMachineMissing { get; set; }
}
