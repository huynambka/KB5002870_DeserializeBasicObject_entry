using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200324E RID: 12878
	[TargetSchemaVersion("15.0.1.0")]
	internal class DummyUpgrader : SPPrejoinedFarmAction
	{
		// Token: 0x17009DDA RID: 40410
		// (get) Token: 0x0601E907 RID: 125191 RVA: 0x00A86658 File Offset: 0x00A84858
		public override string Description
		{
			get
			{
				return "Dummy upgrade action.";
			}
		}

		// Token: 0x0601E908 RID: 125192 RVA: 0x00A8665F File Offset: 0x00A8485F
		public override void Upgrade()
		{
			base.Log.InfoTag(2458432U, "Finished dummy upgrade action.");
		}
	}
}
