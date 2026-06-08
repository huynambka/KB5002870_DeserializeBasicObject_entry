using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPStrategicImpactValidation : PDPValidation
{
	public static PDPStrategicImpactValidation GetInstance(SPListItem pdpItem)
	{
		StrategicImpactPart[] webParts = PDPValidation.GetWebParts<StrategicImpactPart>(pdpItem);
		if (webParts == null || webParts.Length == 0)
		{
			return null;
		}
		return new PDPStrategicImpactValidation(pdpItem.Name, PDPSharePointItem.GetDisplayName(pdpItem));
	}

	protected PDPStrategicImpactValidation(string pdpAspName, string pdpTitle)
		: base(pdpAspName, pdpTitle)
	{
	}

	public void HandleInvalidStrategicImpactDriver(string driverName)
	{
		AddInvalidItem(driverName);
	}
}
