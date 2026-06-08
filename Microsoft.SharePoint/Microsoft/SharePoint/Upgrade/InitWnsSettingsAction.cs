using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B0 RID: 12976
	[TargetSchemaVersion("16.0.35.0")]
	internal class InitWnsSettingsAction : SPWebApplicationAction
	{
		// Token: 0x17009E41 RID: 40513
		// (get) Token: 0x0601EA3C RID: 125500 RVA: 0x00A89106 File Offset: 0x00A87306
		public override string Description
		{
			get
			{
				return "Creates an instance of SPWnsConfigurationSettings and initializes it.";
			}
		}

		// Token: 0x0601EA3D RID: 125501 RVA: 0x00A89110 File Offset: 0x00A87310
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (SPWnsConfigurationSettings.UseWebPushFramework)
			{
				wssWebApplication.InitWnsSettings();
			}
		}
	}
}
