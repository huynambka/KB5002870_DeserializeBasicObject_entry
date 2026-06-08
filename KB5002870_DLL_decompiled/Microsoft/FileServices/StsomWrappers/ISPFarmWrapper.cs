using Microsoft.SharePoint.Administration;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFarmWrapper
{
	SPFarm Local { get; }
}
