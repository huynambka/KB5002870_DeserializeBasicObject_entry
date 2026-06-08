using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003013 RID: 12307
	[AttributeUsage(AttributeTargets.Property)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RequiresDesignerPermissionAttribute : Attribute
	{
		// Token: 0x17009929 RID: 39209
		// (get) Token: 0x0601DCB7 RID: 122039 RVA: 0x00A4B998 File Offset: 0x00A49B98
		public bool RequiresDesignerPermission
		{
			get
			{
				return this._requiresDesignerPermission;
			}
		}

		// Token: 0x0601DCB8 RID: 122040 RVA: 0x00A4B9A0 File Offset: 0x00A49BA0
		public RequiresDesignerPermissionAttribute()
		{
			this._requiresDesignerPermission = true;
		}

		// Token: 0x0601DCB9 RID: 122041 RVA: 0x00A4B9AF File Offset: 0x00A49BAF
		public RequiresDesignerPermissionAttribute(bool requiresDesignerPermission)
		{
			this._requiresDesignerPermission = requiresDesignerPermission;
		}

		// Token: 0x04018F44 RID: 102212
		private bool _requiresDesignerPermission;
	}
}
