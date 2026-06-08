using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.22.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
internal class EnableUseTaskFriendlySynchronizationContext : SPWebConfigIisSiteAction
{
	private const string appSettingsXPath = "configuration/appSettings";

	private const string useTaskFriendlySynchronizationContextKey = "aspnet:UseTaskFriendlySynchronizationContext";

	private const string useTaskFriendlySynchronizationContextValue = "true";

	private const string useTaskFriendlySynchronizationContextXPath = "configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']";

	public override string Description => "Enables the UseTaskFriendlySynchronizationContext setting.";

	public override void Upgrade()
	{
		EnsureUseTaskFriendlySynchronizationContextEnabled();
	}

	private void EnsureUseTaskFriendlySynchronizationContextEnabled()
	{
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']");
		if (xmlNode == null)
		{
			base.Log.DebugTag(35991958u, "AppSetting UseTaskFriendlySynchronizationContext does not exist, will configure it now...");
			XmlElement xmlElement = base.AppWebConfig.CreateElement("add");
			xmlElement.SetAttribute("key", "aspnet:UseTaskFriendlySynchronizationContext");
			xmlElement.SetAttribute("value", "true");
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/appSettings", base.AppWebConfig, xmlElement);
			base.AppWebConfigModified = true;
		}
		else
		{
			base.Log.DebugTag(35991959u, "AppSetting UseTaskFriendlySynchronizationContext already exists, skip.");
		}
	}
}
