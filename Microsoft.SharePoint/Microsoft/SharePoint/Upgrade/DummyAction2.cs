using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F0 RID: 12528
	[TargetSchemaVersion("15.0.1.0")]
	internal class DummyAction2 : SPConfigurationDatabaseAction2
	{
		// Token: 0x17009BA1 RID: 39841
		// (get) Token: 0x0601E472 RID: 124018 RVA: 0x00A78949 File Offset: 0x00A76B49
		public override string Description
		{
			get
			{
				return "Dummy action.";
			}
		}

		// Token: 0x0601E473 RID: 124019 RVA: 0x00A78950 File Offset: 0x00A76B50
		public override void Upgrade()
		{
		}
	}
}
