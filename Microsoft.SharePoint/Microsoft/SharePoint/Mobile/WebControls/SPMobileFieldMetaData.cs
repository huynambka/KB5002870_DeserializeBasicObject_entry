using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200252F RID: 9519
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileFieldMetaData : SPMobileComponent
	{
		// Token: 0x17006FD7 RID: 28631
		// (get) Token: 0x0601760C RID: 95756 RVA: 0x008EC3A1 File Offset: 0x008EA5A1
		public virtual string InternalName
		{
			get
			{
				if (this.m_InternalName == null && this.Field != null)
				{
					this.m_InternalName = this.Field.InternalName;
				}
				return this.m_InternalName;
			}
		}

		// Token: 0x17006FD8 RID: 28632
		// (get) Token: 0x0601760D RID: 95757 RVA: 0x008EC3CA File Offset: 0x008EA5CA
		public virtual string DisplayName
		{
			get
			{
				if (this.m_DisplayName == null && this.Field != null)
				{
					this.m_DisplayName = this.Field.Title;
				}
				return this.m_DisplayName;
			}
		}

		// Token: 0x17006FD9 RID: 28633
		// (get) Token: 0x0601760E RID: 95758 RVA: 0x008EC3F4 File Offset: 0x008EA5F4
		protected bool Required
		{
			get
			{
				if (this.Field == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FieldNotFound", new object[] { base.FieldName }));
				}
				return this.Field.Required;
			}
		}

		// Token: 0x0400F190 RID: 61840
		private string m_InternalName;

		// Token: 0x0400F191 RID: 61841
		private string m_DisplayName;
	}
}
