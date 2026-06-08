using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

internal class OneTargetApplicationType
{
	internal string displayName;

	internal TargetApplicationType appType;

	internal OneTargetApplicationType(string name, TargetApplicationType type)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		displayName = name;
		appType = type;
	}
}
