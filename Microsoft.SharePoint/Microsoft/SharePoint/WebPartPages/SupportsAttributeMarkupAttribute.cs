using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F4F RID: 12111
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SupportsAttributeMarkupAttribute : Attribute
	{
		// Token: 0x0601D5D4 RID: 120276 RVA: 0x00A10C27 File Offset: 0x00A0EE27
		public SupportsAttributeMarkupAttribute(bool supportsAttributeMarkup)
		{
			this._supportsAttributeMarkup = supportsAttributeMarkup;
		}

		// Token: 0x0601D5D5 RID: 120277 RVA: 0x00A10C36 File Offset: 0x00A0EE36
		public SupportsAttributeMarkupAttribute()
		{
			this._supportsAttributeMarkup = true;
		}

		// Token: 0x17009778 RID: 38776
		// (get) Token: 0x0601D5D6 RID: 120278 RVA: 0x00A10C45 File Offset: 0x00A0EE45
		public bool SupportsAttributeMarkup
		{
			get
			{
				return this._supportsAttributeMarkup;
			}
		}

		// Token: 0x040189F9 RID: 100857
		private bool _supportsAttributeMarkup;
	}
}
