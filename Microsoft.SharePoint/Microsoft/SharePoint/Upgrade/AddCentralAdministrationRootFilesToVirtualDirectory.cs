using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003228 RID: 12840
	[TargetSchemaVersion("16.0.25.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddCentralAdministrationRootFilesToVirtualDirectory : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB3 RID: 40371
		// (get) Token: 0x0601E889 RID: 125065 RVA: 0x00A83E91 File Offset: 0x00A82091
		public override string Description
		{
			get
			{
				return "no-op action, do nothing.";
			}
		}

		// Token: 0x0601E88A RID: 125066 RVA: 0x00A83E98 File Offset: 0x00A82098
		public override void Upgrade()
		{
		}
	}
}
