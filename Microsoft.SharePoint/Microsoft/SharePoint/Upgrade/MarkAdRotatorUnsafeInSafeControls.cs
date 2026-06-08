using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003233 RID: 12851
	[TargetSchemaVersion("16.0.26.10", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class MarkAdRotatorUnsafeInSafeControls : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DBE RID: 40382
		// (get) Token: 0x0601E8AE RID: 125102 RVA: 0x00A84BB7 File Offset: 0x00A82DB7
		public override string Description
		{
			get
			{
				return "Marking System.Web.UI.WebControls.AdRotator as unsafe in SafeControls in web.config";
			}
		}

		// Token: 0x0601E8AF RID: 125103 RVA: 0x00A84BC0 File Offset: 0x00A82DC0
		public override void Upgrade()
		{
			string text = string.Format("<SafeControl Assembly=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"False\" AllowRemoteDesigner=\"False\" SafeAgainstScript=\"False\" />", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "AdRotator");
			XmlDocument appWebConfig = base.AppWebConfig;
			if (appWebConfig.SelectSingleNode(string.Format("configuration/SharePoint/SafeControls/SafeControl[@Assembly='{0}'][@Namespace='{1}'][@TypeName='{2}']", "System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Web.UI.WebControls", "AdRotator")) == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", appWebConfig, text);
				base.AppWebConfigModified = true;
			}
		}
	}
}
