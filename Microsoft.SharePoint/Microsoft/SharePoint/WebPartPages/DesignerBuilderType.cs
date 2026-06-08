using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DF9 RID: 11769
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DesignerBuilderType
	{
		// Token: 0x04017C76 RID: 97398
		public const string File = "file";

		// Token: 0x04017C77 RID: 97399
		public const string Date = "date";

		// Token: 0x04017C78 RID: 97400
		public const string Color = "color";

		// Token: 0x04017C79 RID: 97401
		public const string Font = "font";

		// Token: 0x04017C7A RID: 97402
		public const string Picture = "picture";

		// Token: 0x04017C7B RID: 97403
		public const string String = "string";
	}
}
