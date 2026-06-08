using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026BE RID: 9918
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileFieldValidator : BaseValidator, IValidator
	{
		// Token: 0x170073BD RID: 29629
		// (get) Token: 0x06017EC8 RID: 97992 RVA: 0x0090CAE7 File Offset: 0x0090ACE7
		// (set) Token: 0x06017EC9 RID: 97993 RVA: 0x0090CAEF File Offset: 0x0090ACEF
		public virtual SPMobileBaseFieldControl FieldControl
		{
			get
			{
				return this.m_FieldControl;
			}
			set
			{
				this.m_FieldControl = value;
			}
		}

		// Token: 0x170073BE RID: 29630
		// (get) Token: 0x06017ECA RID: 97994 RVA: 0x0090CAF8 File Offset: 0x0090ACF8
		protected virtual SPField Field
		{
			get
			{
				return this.FieldControl.Field;
			}
		}

		// Token: 0x06017ECB RID: 97995 RVA: 0x0090CB05 File Offset: 0x0090AD05
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool EvaluateIsValid()
		{
			return true;
		}

		// Token: 0x06017ECC RID: 97996 RVA: 0x0090CB08 File Offset: 0x0090AD08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new virtual void Validate()
		{
		}

		// Token: 0x0400F35E RID: 62302
		private SPMobileBaseFieldControl m_FieldControl;
	}
}
