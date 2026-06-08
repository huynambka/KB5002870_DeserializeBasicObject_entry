using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031FF RID: 12799
	[TargetSchemaVersion("4.0.16.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3816.1000")]
	internal class DefaultProxyConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D88 RID: 40328
		// (get) Token: 0x0601E7ED RID: 124909 RVA: 0x00A8138D File Offset: 0x00A7F58D
		public override string Description
		{
			get
			{
				return "Ensure defaultproxy configuration in web.config.";
			}
		}

		// Token: 0x0601E7EE RID: 124910 RVA: 0x00A81394 File Offset: 0x00A7F594
		public override void Upgrade()
		{
			base.Log.InfoTag(2467221U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0} for DefaultProxy", new object[] { base.AppWebConfigPath }));
			if (base.AppWebConfig.SelectSingleNode("configuration/system.net") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration", base.AppWebConfig, "<system.net>\r\n        <defaultProxy/>\r\n    </system.net>");
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x04019338 RID: 103224
		private const string DefaultProxy = "<system.net>\r\n        <defaultProxy/>\r\n    </system.net>";
	}
}
