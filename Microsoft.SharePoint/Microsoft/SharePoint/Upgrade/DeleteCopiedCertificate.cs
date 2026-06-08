using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E8 RID: 13032
	[TargetSchemaVersion("16.0.3.0")]
	internal class DeleteCopiedCertificate : SPServerAction
	{
		// Token: 0x17009E81 RID: 40577
		// (get) Token: 0x0601EAE0 RID: 125664 RVA: 0x00A8AF09 File Offset: 0x00A89109
		public override string Description
		{
			get
			{
				return "Delete copied certificate.";
			}
		}

		// Token: 0x0601EAE1 RID: 125665 RVA: 0x00A8AF10 File Offset: 0x00A89110
		public override void Upgrade()
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPOdlConfiguration child = local.GetChild<SPOdlConfiguration>();
				if (child != null)
				{
					child.DeleteCopiedCertificate();
				}
			}
		}
	}
}
