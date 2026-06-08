using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032B3 RID: 12979
	[TargetSchemaVersion("16.0.38.0")]
	internal class AddFilePostProcessExtensionsAction1 : SPWebApplicationAction
	{
		// Token: 0x17009E44 RID: 40516
		// (get) Token: 0x0601EA45 RID: 125509 RVA: 0x00A8918D File Offset: 0x00A8738D
		public override string Description
		{
			get
			{
				return "Add video files to the supported file post processing extensions";
			}
		}

		// Token: 0x0601EA46 RID: 125510 RVA: 0x00A89194 File Offset: 0x00A87394
		public override void Upgrade()
		{
		}
	}
}
