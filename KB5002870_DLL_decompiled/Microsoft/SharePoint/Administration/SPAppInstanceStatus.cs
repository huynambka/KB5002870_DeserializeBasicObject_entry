using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppInstanceStatus", ServerTypeId = "{587A34B9-8227-472E-9821-074AA2E53B60}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
public enum SPAppInstanceStatus
{
	InvalidStatus = 0,
	Installing = 1,
	Canceling = 7,
	Uninstalling = 4,
	Installed = 5,
	Upgrading = 8,
	Initialized = 9,
	UpgradeCanceling = 10,
	Disabling = 11,
	Disabled = 12,
	SecretRolling = 13,
	Recycling = 14,
	Recycled = 15,
	Restoring = 16,
	RestoreCanceling = 17
}
