using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031FE RID: 12798
	[TargetSchemaVersion("4.0.15.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3715.0000")]
	internal class EnsureCommandUIWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D87 RID: 40327
		// (get) Token: 0x0601E7E9 RID: 124905 RVA: 0x00A812F8 File Offset: 0x00A7F4F8
		public override string Description
		{
			get
			{
				return "Ensure Microsoft.Web.CommandUI.dll related configuration in web.config.";
			}
		}

		// Token: 0x0601E7EA RID: 124906 RVA: 0x00A81300 File Offset: 0x00A7F500
		public override void Upgrade()
		{
			base.Log.InfoTag(2467220U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (EnsureCommandUIWebConfig.EnsureCommandUIEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7EB RID: 124907 RVA: 0x00A81354 File Offset: 0x00A7F554
		public static bool EnsureCommandUIEntries(XmlDocument webConfig)
		{
			bool flag = false;
			if (webConfig.SelectSingleNode("configuration/system.web/compilation/assemblies/add[@assembly='Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/assemblies", webConfig, "<add assembly=\"Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />");
				flag = true;
			}
			return flag;
		}

		// Token: 0x04019337 RID: 103223
		private const string CommandUIAssembly = "<add assembly=\"Microsoft.Web.CommandUI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />";
	}
}
