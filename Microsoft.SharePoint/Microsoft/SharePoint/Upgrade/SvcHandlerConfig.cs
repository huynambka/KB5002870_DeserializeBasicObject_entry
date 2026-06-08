using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F9 RID: 12793
	[TargetSchemaVersion("4.0.10.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2727.1000")]
	internal class SvcHandlerConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D82 RID: 40322
		// (get) Token: 0x0601E7D6 RID: 124886 RVA: 0x00A8081E File Offset: 0x00A7EA1E
		public override string Description
		{
			get
			{
				return "Ensure svc handler related configuration in web.config.";
			}
		}

		// Token: 0x0601E7D7 RID: 124887 RVA: 0x00A80828 File Offset: 0x00A7EA28
		public override void Upgrade()
		{
			base.Log.InfoTag(2467170U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (SvcHandlerConfig.EnsureSvcHandlerRuntimeConfig(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7D8 RID: 124888 RVA: 0x00A8087C File Offset: 0x00A7EA7C
		public static bool EnsureSvcHandlerRuntimeConfig(XmlDocument webConfig)
		{
			bool flag = false;
			if (webConfig.SelectSingleNode("configuration/system.webServer/handlers/remove[@name='svc-Integrated']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<remove name=\"svc-Integrated\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='svc-Integrated']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"svc-Integrated\" path=\"*.svc\" verb=\"*\" type=\"System.ServiceModel.Activation.HttpHandler, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" preCondition=\"integratedMode\" />");
				flag = true;
			}
			return flag;
		}

		// Token: 0x04019335 RID: 103221
		private const string SvcWebServiceHandlerRemoveResource = "<remove name=\"svc-Integrated\" />";

		// Token: 0x04019336 RID: 103222
		private const string SvcWebServiceHandlerResource = "<add name=\"svc-Integrated\" path=\"*.svc\" verb=\"*\" type=\"System.ServiceModel.Activation.HttpHandler, System.ServiceModel.Activation, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" preCondition=\"integratedMode\" />";
	}
}
