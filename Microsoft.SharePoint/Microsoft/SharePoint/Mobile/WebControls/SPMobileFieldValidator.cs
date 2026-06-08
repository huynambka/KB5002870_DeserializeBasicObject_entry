using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025DB RID: 9691
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileFieldValidator : BaseValidator, IValidator
	{
		// Token: 0x17007174 RID: 29044
		// (get) Token: 0x060179CE RID: 96718 RVA: 0x008FB54F File Offset: 0x008F974F
		// (set) Token: 0x060179CF RID: 96719 RVA: 0x008FB557 File Offset: 0x008F9757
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

		// Token: 0x17007175 RID: 29045
		// (get) Token: 0x060179D0 RID: 96720 RVA: 0x008FB560 File Offset: 0x008F9760
		protected virtual SPField Field
		{
			get
			{
				return this.FieldControl.Field;
			}
		}

		// Token: 0x060179D1 RID: 96721 RVA: 0x008FB56D File Offset: 0x008F976D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool EvaluateIsValid()
		{
			return true;
		}

		// Token: 0x060179D2 RID: 96722 RVA: 0x008FB570 File Offset: 0x008F9770
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new virtual void Validate()
		{
		}

		// Token: 0x060179D3 RID: 96723 RVA: 0x008FB572 File Offset: 0x008F9772
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.ErrorMessage = SPHttpUtility.HtmlEncode(base.ErrorMessage);
			base.OnPreRender(e);
		}

		// Token: 0x0400F271 RID: 62065
		private SPMobileBaseFieldControl m_FieldControl;
	}
}
