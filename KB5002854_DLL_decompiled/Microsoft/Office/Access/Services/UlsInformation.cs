using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class UlsInformation
{
	internal static ULSCat CalculationServer = ULSCat.msoulscat_ACCSRV_Data;

	internal static ULSCat Management = ULSCat.msoulscat_ACCSRV_Administration;

	internal static ULSCat Wfe = ULSCat.msoulscat_ACCSRV_WFE;
}
