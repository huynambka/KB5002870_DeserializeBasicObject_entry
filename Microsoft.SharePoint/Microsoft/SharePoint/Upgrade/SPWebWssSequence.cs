using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003366 RID: 13158
	[TargetSchemaVersion("16.0.1.0")]
	[ActionBaseType(typeof(SPWebWssAction))]
	[TargetUpgradableObject(typeof(SPWeb))]
	[Phase(0)]
	[Guid("84525563-11A4-4962-BB36-EF464ADAF96C")]
	internal sealed class SPWebWssSequence : SPWebSequence
	{
		// Token: 0x17009F86 RID: 40838
		// (get) Token: 0x0601EDA9 RID: 126377 RVA: 0x00AA0C11 File Offset: 0x00A9EE11
		public override Version SwitchoverVersionFromSiteSequence15
		{
			get
			{
				return new Version("15.0.24.0");
			}
		}

		// Token: 0x17009F87 RID: 40839
		// (get) Token: 0x0601EDAA RID: 126378 RVA: 0x00AA0C1D File Offset: 0x00A9EE1D
		public override Version SwitchoverVersionFromSiteSequence14
		{
			get
			{
				return new Version("4.0.25.0");
			}
		}

		// Token: 0x0601EDAB RID: 126379 RVA: 0x00AA0C29 File Offset: 0x00A9EE29
		public override void PreUpgrade()
		{
			base.PreUpgrade();
		}

		// Token: 0x0601EDAC RID: 126380 RVA: 0x00AA0C31 File Offset: 0x00A9EE31
		public override void Upgrade()
		{
			base.Upgrade();
		}

		// Token: 0x0601EDAD RID: 126381 RVA: 0x00AA0C39 File Offset: 0x00A9EE39
		public override void PostUpgrade()
		{
			base.PostUpgrade();
		}

		// Token: 0x17009F88 RID: 40840
		// (get) Token: 0x0601EDAE RID: 126382 RVA: 0x00AA0C41 File Offset: 0x00A9EE41
		public override bool NeedsUpgrade
		{
			get
			{
				return base.NeedsUpgrade;
			}
		}
	}
}
