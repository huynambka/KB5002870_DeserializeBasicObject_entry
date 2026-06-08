using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025E5 RID: 9701
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileFieldMetaData : SPMobileComponent
	{
		// Token: 0x170071A3 RID: 29091
		// (get) Token: 0x06017A2E RID: 96814 RVA: 0x008FC60E File Offset: 0x008FA80E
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

		// Token: 0x170071A4 RID: 29092
		// (get) Token: 0x06017A2F RID: 96815 RVA: 0x008FC637 File Offset: 0x008FA837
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

		// Token: 0x170071A5 RID: 29093
		// (get) Token: 0x06017A30 RID: 96816 RVA: 0x008FC660 File Offset: 0x008FA860
		protected bool Required
		{
			get
			{
				if (this.Field == null)
				{
					throw new SPException(SPResource.GetString("FieldNotFound", new object[] { base.FieldName }));
				}
				return this.Field.Required;
			}
		}

		// Token: 0x0400F284 RID: 62084
		private string m_InternalName;

		// Token: 0x0400F285 RID: 62085
		private string m_DisplayName;
	}
}
