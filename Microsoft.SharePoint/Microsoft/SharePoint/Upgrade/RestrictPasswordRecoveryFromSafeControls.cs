using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200322D RID: 12845
	[TargetSchemaVersion("16.0.26.4", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class RestrictPasswordRecoveryFromSafeControls : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB8 RID: 40376
		// (get) Token: 0x0601E899 RID: 125081 RVA: 0x00A84242 File Offset: 0x00A82442
		public override string Description
		{
			get
			{
				return "Adding System.Web.UI.WebControls.PasswordRecovery restriction in SafeControls in web.config";
			}
		}

		// Token: 0x0601E89A RID: 125082 RVA: 0x00A8424C File Offset: 0x00A8244C
		public override void Upgrade()
		{
			string text = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "PasswordRecovery");
			XmlDocument appWebConfig = base.AppWebConfig;
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "PasswordRecovery")) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text);
				base.AppWebConfigModified = true;
			}
		}
	}
}
