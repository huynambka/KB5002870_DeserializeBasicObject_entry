using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032FE RID: 13054
	[TargetSchemaVersion("16.0.1.1")]
	internal class SupportV2VFromSp2016ToSp2019 : SPSubscriptionSettingsDatabaseAction
	{
		// Token: 0x17009E9D RID: 40605
		// (get) Token: 0x0601EB21 RID: 125729 RVA: 0x00A8BA60 File Offset: 0x00A89C60
		public override string Description
		{
			get
			{
				return "Support V2V from SP2016 to SP2019.";
			}
		}

		// Token: 0x0601EB22 RID: 125730 RVA: 0x00A8BA67 File Offset: 0x00A89C67
		public override void Upgrade()
		{
		}
	}
}
