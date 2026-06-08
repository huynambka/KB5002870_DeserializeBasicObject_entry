using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F8 RID: 12792
	[TargetSchemaVersion("4.0.9.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2526.1000")]
	internal class ClientServerRuntimeConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D81 RID: 40321
		// (get) Token: 0x0601E7D2 RID: 124882 RVA: 0x00A8071E File Offset: 0x00A7E91E
		public override string Description
		{
			get
			{
				return "Ensure Microsoft.SharePoint.Client related configuration in web.config.";
			}
		}

		// Token: 0x0601E7D3 RID: 124883 RVA: 0x00A80728 File Offset: 0x00A7E928
		public override void Upgrade()
		{
			base.Log.InfoTag(2467169U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (ClientServerRuntimeConfig.EnsureClientServerRuntimeConfig(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7D4 RID: 124884 RVA: 0x00A8077C File Offset: 0x00A7E97C
		public static bool EnsureClientServerRuntimeConfig(XmlDocument webConfig)
		{
			bool flag = false;
			if (webConfig.SelectSingleNode("configuration/configSections/sectionGroup[@name='microsoft.sharepoint.client']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/configSections", webConfig, string.Format(CultureInfo.InvariantCulture, "<sectionGroup name=\"microsoft.sharepoint.client\" >\r\n      <section name=\"serverRuntime\" type=\"{0}\" />\r\n    </sectionGroup>", new object[] { typeof(ClientServiceServerRuntimeSection).AssemblyQualifiedName }));
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/microsoft.sharepoint.client") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration", webConfig, string.Format(CultureInfo.InvariantCulture, "<microsoft.sharepoint.client>\r\n        <serverRuntime>\r\n          <hostTypes>\r\n            <add type=\"{0}\" />\r\n          </hostTypes>\r\n        </serverRuntime>\r\n    </microsoft.sharepoint.client>", new object[] { typeof(SPClientServiceHost).AssemblyQualifiedName }));
				flag = true;
			}
			return flag;
		}

		// Token: 0x04019333 RID: 103219
		private const string ClientSectionGroup = "<sectionGroup name=\"microsoft.sharepoint.client\" >\r\n      <section name=\"serverRuntime\" type=\"{0}\" />\r\n    </sectionGroup>";

		// Token: 0x04019334 RID: 103220
		private const string ClientHostTypes = "<microsoft.sharepoint.client>\r\n        <serverRuntime>\r\n          <hostTypes>\r\n            <add type=\"{0}\" />\r\n          </hostTypes>\r\n        </serverRuntime>\r\n    </microsoft.sharepoint.client>";
	}
}
