using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

public enum AllowExternalData
{
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_ALLOWEXTERNALDATA_NONE)]
	None,
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_ALLOWEXTERNALDATA_DCL)]
	Dcl,
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_TRUSTEDLOCATION_ALLOWEXTERNALDATA_DCL_EMBEDDED)]
	DclAndEmbedded
}
