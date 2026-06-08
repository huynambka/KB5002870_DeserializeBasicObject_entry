using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DF8 RID: 11768
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class BrowserBuilderType
	{
		// Token: 0x04017C74 RID: 97396
		public const string NoBuilder = "MSO_NoBuilder";

		// Token: 0x04017C75 RID: 97397
		public const string Dynamic = "MSO_DynamicBuilder";
	}
}
