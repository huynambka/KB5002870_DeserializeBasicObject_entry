using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003225 RID: 12837
	[TargetSchemaVersion("16.0.22.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnableUseTaskFriendlySynchronizationContext : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB0 RID: 40368
		// (get) Token: 0x0601E87E RID: 125054 RVA: 0x00A83B90 File Offset: 0x00A81D90
		public override string Description
		{
			get
			{
				return "Enables the UseTaskFriendlySynchronizationContext setting.";
			}
		}

		// Token: 0x0601E87F RID: 125055 RVA: 0x00A83B97 File Offset: 0x00A81D97
		public override void Upgrade()
		{
			this.EnsureUseTaskFriendlySynchronizationContextEnabled();
		}

		// Token: 0x0601E880 RID: 125056 RVA: 0x00A83BA0 File Offset: 0x00A81DA0
		private void EnsureUseTaskFriendlySynchronizationContextEnabled()
		{
			if (base.AppWebConfig.SelectSingleNode("configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']") == null)
			{
				base.Log.DebugTag(35991958U, "AppSetting UseTaskFriendlySynchronizationContext does not exist, will configure it now...");
				XmlElement xmlElement = base.AppWebConfig.CreateElement("add");
				xmlElement.SetAttribute("key", "aspnet:UseTaskFriendlySynchronizationContext");
				xmlElement.SetAttribute("value", "true");
				SPUtility.AppendXmlElementToXmlDocument("configuration/appSettings", base.AppWebConfig, xmlElement);
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(35991959U, "AppSetting UseTaskFriendlySynchronizationContext already exists, skip.");
		}

		// Token: 0x04019355 RID: 103253
		private const string appSettingsXPath = "configuration/appSettings";

		// Token: 0x04019356 RID: 103254
		private const string useTaskFriendlySynchronizationContextKey = "aspnet:UseTaskFriendlySynchronizationContext";

		// Token: 0x04019357 RID: 103255
		private const string useTaskFriendlySynchronizationContextValue = "true";

		// Token: 0x04019358 RID: 103256
		private const string useTaskFriendlySynchronizationContextXPath = "configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']";
	}
}
