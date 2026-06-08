using System;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class Killswitches
{
	internal static readonly Guid SecureStoreServiceRemovePartialStateCheckKillSwitch = new Guid("48f084ba-9d18-4a32-8710-835c7167507a");

	internal static readonly Guid SecureStoreServiceStopUsingServiceDbKillSwitch = new Guid("8ef894a7-502e-4bfc-9f63-86871747a9b5");
}
