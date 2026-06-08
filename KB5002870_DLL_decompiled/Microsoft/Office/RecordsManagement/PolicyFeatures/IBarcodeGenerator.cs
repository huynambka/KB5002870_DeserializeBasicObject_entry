using System.Drawing;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IBarcodeGenerator
{
	void GetBarcodeValueAndImage(SPListItem spListItem, out string strValue, out Image imBarcode);

	Image GetBarcodeImage(SPListItem spListItem, ref string strValue);

	Image GetSampleBarcodeImage(SPSite spSite);
}
