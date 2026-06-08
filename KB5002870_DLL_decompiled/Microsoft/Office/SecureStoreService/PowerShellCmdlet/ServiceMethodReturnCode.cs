namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

internal class ServiceMethodReturnCode
{
	internal const uint AccessDenied = 2u;

	internal const uint NotSupported = 1u;

	internal const uint PathNotFound = 9u;

	internal const uint ServiceLogonFailed = 15u;

	internal const uint ServiceRequestTimeout = 7u;

	internal const uint UnknownFailure = 8u;
}
