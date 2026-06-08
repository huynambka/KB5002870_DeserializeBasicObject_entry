namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

internal class SsoUpgradeConstants
{
	internal const int ApplicationAlreadyExists = -2140995400;

	internal const string ApplicationNameFormat = "{0}_({1})";

	internal const string ClaimIssuer = "http://www.w3.org/2001/XMLSchema#SID";

	internal const string ClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid";

	internal const int DefaultTicketTimeout = 2;

	internal const int HashIteration = 100000;

	internal const string ServiceLogonPropertyName = "StartName";

	internal const string WmiDisabledStatus = "Disabled";

	internal const string WmiNamespace = "root\\cimv2";

	internal const string WmiServicePath = "Win32_Service.Name='SSOSrv'";

	internal const string WmiSetServiceStatusCommand = "ChangeStartMode";

	internal const string WmiStopServiceCommand = "StopService";
}
