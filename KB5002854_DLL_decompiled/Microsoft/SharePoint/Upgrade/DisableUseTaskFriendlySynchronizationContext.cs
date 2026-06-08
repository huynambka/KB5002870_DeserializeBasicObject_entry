using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.18.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class DisableUseTaskFriendlySynchronizationContext : SPWebConfigIisSiteAction
{
	private const string appSettingsXPath = "configuration/appSettings";

	private const string useTaskFriendlySynchronizationContextKey = "aspnet:UseTaskFriendlySynchronizationContext";

	private const string useTaskFriendlySynchronizationContextValue = "true";

	private const string useTaskFriendlySynchronizationContextXPath = "configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']";

	public override string Description => "Disables the UseTaskFriendlySynchronizationContext setting.";

	public override void Upgrade()
	{
		EnsureUseTaskFriendlySynchronizationContextDisabled();
	}

	private void EnsureUseTaskFriendlySynchronizationContextDisabled()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']");
		if (xmlNode != null)
		{
			base.Log.DebugTag(22581974u, "AppSetting UseTaskFriendlySynchronizationContext exists, will disable it now...");
			XmlNode xmlNode2 = base.AppWebConfig.SelectSingleNode("configuration/appSettings");
			if (xmlNode2 != null)
			{
				xmlNode2.RemoveChild(xmlNode);
				base.AppWebConfigModified = true;
			}
			else
			{
				base.Log.DebugTag(22581975u, "AppSetting AppSettings root not found!");
			}
		}
		else
		{
			base.Log.DebugTag(22581976u, "AppSetting UseTaskFriendlySynchronizationContext does not exist, skip.");
		}
	}
}
