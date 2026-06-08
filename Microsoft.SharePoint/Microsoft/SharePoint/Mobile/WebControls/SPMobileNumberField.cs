using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002557 RID: 9559
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileNumberField : SPMobileBaseNumberField
	{
		// Token: 0x17007072 RID: 28786
		// (get) Token: 0x0601773E RID: 96062 RVA: 0x008F0C64 File Offset: 0x008EEE64
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileNumberFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
					this.m_FieldValidator.CssClass = "mb-form-field-validate";
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x0601773F RID: 96063 RVA: 0x008F0CFC File Offset: 0x008EEEFC
		private Control AppendPercentSymbol(Control control)
		{
			if (this.NeedEllipsisRendering || this.NumberField == null || !this.NumberField.ShowAsPercentage)
			{
				return control;
			}
			Microsoft.SharePoint.Mobile.Controls.Label label = new Microsoft.SharePoint.Mobile.Controls.Label();
			label.Text = SPGlobalAdmin.ServerCulture.NumberFormat.PercentSymbol;
			label.BreakAfter = false;
			return new SPMobileControlContainer
			{
				Controls = { control, label }
			};
		}

		// Token: 0x06017740 RID: 96064 RVA: 0x008F0D69 File Offset: 0x008EEF69
		protected override Control CreateControlForNew()
		{
			return this.AppendPercentSymbol(base.CreateControlForNew());
		}

		// Token: 0x06017741 RID: 96065 RVA: 0x008F0D77 File Offset: 0x008EEF77
		protected override Control CreateControlForEdit()
		{
			return this.AppendPercentSymbol(base.CreateControlForEdit());
		}

		// Token: 0x17007073 RID: 28787
		// (get) Token: 0x06017742 RID: 96066 RVA: 0x008F0D88 File Offset: 0x008EEF88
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

		// Token: 0x0400F1CC RID: 61900
		private SPMobileNumberFieldValidator m_FieldValidator;
	}
}
