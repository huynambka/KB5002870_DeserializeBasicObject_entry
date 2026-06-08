using System;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003221 RID: 12833
	[TargetSchemaVersion("16.0.18.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class DisableUseTaskFriendlySynchronizationContext : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DAC RID: 40364
		// (get) Token: 0x0601E86D RID: 125037 RVA: 0x00A835B8 File Offset: 0x00A817B8
		public override string Description
		{
			get
			{
				return "Disables the UseTaskFriendlySynchronizationContext setting.";
			}
		}

		// Token: 0x0601E86E RID: 125038 RVA: 0x00A835BF File Offset: 0x00A817BF
		public override void Upgrade()
		{
			this.EnsureUseTaskFriendlySynchronizationContextDisabled();
		}

		// Token: 0x0601E86F RID: 125039 RVA: 0x00A835C8 File Offset: 0x00A817C8
		private void EnsureUseTaskFriendlySynchronizationContextDisabled()
		{
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']");
			if (xmlNode == null)
			{
				base.Log.DebugTag(22581976U, "AppSetting UseTaskFriendlySynchronizationContext does not exist, skip.");
				return;
			}
			base.Log.DebugTag(22581974U, "AppSetting UseTaskFriendlySynchronizationContext exists, will disable it now...");
			XmlNode xmlNode2 = base.AppWebConfig.SelectSingleNode("configuration/appSettings");
			if (xmlNode2 != null)
			{
				xmlNode2.RemoveChild(xmlNode);
				base.AppWebConfigModified = true;
				return;
			}
			base.Log.DebugTag(22581975U, "AppSetting AppSettings root not found!");
		}

		// Token: 0x04019350 RID: 103248
		private const string appSettingsXPath = "configuration/appSettings";

		// Token: 0x04019351 RID: 103249
		private const string useTaskFriendlySynchronizationContextKey = "aspnet:UseTaskFriendlySynchronizationContext";

		// Token: 0x04019352 RID: 103250
		private const string useTaskFriendlySynchronizationContextValue = "true";

		// Token: 0x04019353 RID: 103251
		private const string useTaskFriendlySynchronizationContextXPath = "configuration/appSettings/add[@key='aspnet:UseTaskFriendlySynchronizationContext']";
	}
}
