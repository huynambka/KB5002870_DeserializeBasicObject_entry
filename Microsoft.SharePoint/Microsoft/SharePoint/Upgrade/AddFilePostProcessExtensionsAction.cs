using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032AC RID: 12972
	[TargetSchemaVersion("16.0.31.0")]
	internal class AddFilePostProcessExtensionsAction : SPWebApplicationAction
	{
		// Token: 0x17009E3D RID: 40509
		// (get) Token: 0x0601EA30 RID: 125488 RVA: 0x00A890C2 File Offset: 0x00A872C2
		public override string Description
		{
			get
			{
				return "Add office docx and pptx to the supported file post processing extensions";
			}
		}

		// Token: 0x0601EA31 RID: 125489 RVA: 0x00A890C9 File Offset: 0x00A872C9
		public override void Upgrade()
		{
		}
	}
}
