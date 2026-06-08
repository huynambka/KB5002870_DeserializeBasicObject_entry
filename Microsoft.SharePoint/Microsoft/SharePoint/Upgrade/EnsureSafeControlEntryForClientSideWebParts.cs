using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200321E RID: 12830
	[TargetSchemaVersion("16.0.15.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnsureSafeControlEntryForClientSideWebParts : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA9 RID: 40361
		// (get) Token: 0x0601E863 RID: 125027 RVA: 0x00A83425 File Offset: 0x00A81625
		public override string Description
		{
			get
			{
				return "Add safecontrol entry for Client Side Web Parts";
			}
		}

		// Token: 0x0601E864 RID: 125028 RVA: 0x00A8342C File Offset: 0x00A8162C
		public override void Upgrade()
		{
			XmlDocument appWebConfig = base.AppWebConfig;
			base.Log.InfoTag(21877847U, string.Format(CultureInfo.InvariantCulture, "Adding Client Side Web Part control to web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (appWebConfig.SelectSingleNode("configuration/SharePoint/SafeControls/SafeControl[@Assembly='Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c'][@Namespace='Microsoft.SharePoint.WebPartPages'][@TypeName='ClientSideWebPart']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, "<SafeControl Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" Namespace=\"Microsoft.SharePoint.WebPartPages\" TypeName=\"ClientSideWebPart\" Safe=\"True\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"True\" />");
				base.AppWebConfigModified = true;
			}
		}
	}
}
