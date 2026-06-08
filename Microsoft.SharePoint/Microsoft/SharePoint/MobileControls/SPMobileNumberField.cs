using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200260E RID: 9742
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileNumberField : SPMobileBaseNumberField
	{
		// Token: 0x1700724A RID: 29258
		// (get) Token: 0x06017B7F RID: 97151 RVA: 0x009013A0 File Offset: 0x008FF5A0
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileNumberFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x06017B80 RID: 97152 RVA: 0x00901404 File Offset: 0x008FF604
		private MobileControl AppendPercentSymbol(MobileControl control)
		{
			if (this.NeedEllipsisRendering || this.NumberField == null || !this.NumberField.ShowAsPercentage)
			{
				return control;
			}
			control.BreakAfter = false;
			Label label = new Label();
			label.Text = SPGlobalAdmin.ServerCulture.NumberFormat.PercentSymbol;
			label.BreakAfter = false;
			return new Panel
			{
				Controls = { control, label }
			};
		}

		// Token: 0x06017B81 RID: 97153 RVA: 0x00901478 File Offset: 0x008FF678
		protected override MobileControl CreateControlForNew()
		{
			return this.AppendPercentSymbol(base.CreateControlForNew());
		}

		// Token: 0x06017B82 RID: 97154 RVA: 0x00901486 File Offset: 0x008FF686
		protected override MobileControl CreateControlForEdit()
		{
			return this.AppendPercentSymbol(base.CreateControlForEdit());
		}

		// Token: 0x1700724B RID: 29259
		// (get) Token: 0x06017B83 RID: 97155 RVA: 0x00901494 File Offset: 0x008FF694
		public override object PostValue
		{
			get
			{
				object obj = this.Value;
				if (obj != null && this.NumberField != null && this.NumberField.ShowAsPercentage)
				{
					double num = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
					obj = num / 100.0;
				}
				return obj;
			}
		}

		// Token: 0x0400F2BC RID: 62140
		private SPMobileNumberFieldValidator m_FieldValidator;
	}
}
