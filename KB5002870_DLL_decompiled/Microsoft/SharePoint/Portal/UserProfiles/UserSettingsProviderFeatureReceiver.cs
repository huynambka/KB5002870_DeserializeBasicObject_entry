using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal class UserSettingsProviderFeatureReceiver : SPUserSettingsProviderFeatureReceiver
{
	private static Guid s_UserProfileUserSettingsProvider = new Guid("234BF0ED-70DB-4158-A332-4DFD683B4148");

	public override Guid UserSettingsProviderIdentifier => s_UserProfileUserSettingsProvider;

	public override string UserSettingsProviderDisplayName => StringResourceManager.GetString((LocStringId)2079);

	public override string UserSettingsProviderAssemblyName => typeof(UserProfileUserSettingsProvider).Assembly.FullName;

	public override string UserSettingsProviderTypeName => typeof(UserProfileUserSettingsProvider).FullName;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		((SPUserSettingsProviderFeatureReceiver)this).FeatureActivated(properties);
	}
}
