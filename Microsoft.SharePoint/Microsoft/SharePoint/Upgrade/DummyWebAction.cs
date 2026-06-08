using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003307 RID: 13063
	[TargetSchemaVersion("4.0.25.0")]
	internal class DummyWebAction : SPWebWssAction
	{
		// Token: 0x17009EA3 RID: 40611
		// (get) Token: 0x0601EB34 RID: 125748 RVA: 0x00A8BAE6 File Offset: 0x00A89CE6
		public override string Description
		{
			get
			{
				return "Dummy web action";
			}
		}

		// Token: 0x0601EB35 RID: 125749 RVA: 0x00A8BAED File Offset: 0x00A89CED
		public override void Upgrade()
		{
		}
	}
}
