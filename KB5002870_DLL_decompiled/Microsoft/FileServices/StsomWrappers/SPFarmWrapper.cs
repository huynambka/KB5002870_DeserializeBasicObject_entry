using Microsoft.SharePoint.Administration;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFarmWrapper : ISPFarmWrapper
{
	public static ISPFarmWrapper Instance { get; internal set; }

	public SPFarm Local => SPFarm.Local;

	static SPFarmWrapper()
	{
		Instance = new SPFarmWrapper();
	}
}
