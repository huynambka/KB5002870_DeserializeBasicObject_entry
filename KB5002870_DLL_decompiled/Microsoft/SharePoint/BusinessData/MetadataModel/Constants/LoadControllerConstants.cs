using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class LoadControllerConstants
{
	internal const string SpGetSafetyNetConfigs = "proc_ar_GetSafetyNetConfigs";

	internal const string SpSetSafetyNetConfig = "proc_ar_SetSafetyNetConfig";

	internal const string SpRemoveSafetyNetConfig = "proc_ar_RemoveSafetyNetConfig";

	internal const string ParamNameThrottleScope = "ThrottleScope";

	internal const string ParamNameThrottleType = "ThrottleType";

	internal const string ParamNameMaxValue = "MaxValue";

	internal const string ParamNameDefaultValue = "DefaultValue";

	internal const string ParamNameEnabled = "Enabled";

	internal const string ParamNameProxyId = "ProxyId";

	internal const string ColThrottleScope = "ThrottleScope";

	internal const string ColThrottleType = "ThrottleType";

	internal const string ColMax = "Max";

	internal const string ColDefault = "Default";

	internal const string ColEnabled = "Enabled";

	internal const string ColProxyId = "ProxyId";

	internal const string RegistryKeyMax = "Max";

	internal const string RegistryKeyDefault = "Default";

	internal const string RegistryKeyEnabled = "Enabled";
}
