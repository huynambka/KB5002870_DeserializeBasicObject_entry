using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

public enum LocationType
{
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_TYPE_SHAREPOINT)]
	SharePoint,
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_TYPE_UNC)]
	Unc,
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_TYPE_HTTP)]
	Http
}
