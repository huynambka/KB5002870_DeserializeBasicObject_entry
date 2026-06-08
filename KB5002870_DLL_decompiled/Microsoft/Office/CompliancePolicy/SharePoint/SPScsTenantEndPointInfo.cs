namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPScsTenantEndPointInfo
{
	public string FarmLabel { get; set; }

	public string SearchFarmId { get; set; }

	public string ScsEndPointUrl { get; set; }

	public SPScsTenantEndPointInfo()
	{
		FarmLabel = string.Empty;
		ScsEndPointUrl = string.Empty;
		SearchFarmId = string.Empty;
	}

	public SPScsTenantEndPointInfo(string farmLabel, string scsEndPointUrl, string searchFarmId)
	{
		FarmLabel = farmLabel;
		ScsEndPointUrl = scsEndPointUrl;
		SearchFarmId = searchFarmId;
	}
}
