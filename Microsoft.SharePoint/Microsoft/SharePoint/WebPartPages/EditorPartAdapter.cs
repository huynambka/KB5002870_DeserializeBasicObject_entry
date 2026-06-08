using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D9F RID: 11679
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class EditorPartAdapter : EditorPart
	{
		// Token: 0x0601C52A RID: 116010 RVA: 0x009A7A68 File Offset: 0x009A5C68
		public sealed override bool ApplyChanges()
		{
			return this.ApplyChangesInternal();
		}

		// Token: 0x0601C52B RID: 116011
		protected abstract bool ApplyChangesInternal();
	}
}
