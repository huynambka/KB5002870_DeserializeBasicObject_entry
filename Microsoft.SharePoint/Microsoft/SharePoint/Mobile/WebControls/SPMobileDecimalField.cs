using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002559 RID: 9561
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMobileDecimalField : SPMobileBaseTextField
	{
		// Token: 0x1700707A RID: 28794
		// (get) Token: 0x0601774C RID: 96076 RVA: 0x008F0F20 File Offset: 0x008EF120
		public override object Value
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Text))
				{
					try
					{
						return decimal.Parse(this.Text, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
					}
					catch (FormatException)
					{
						this.FieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberIncorrectFormat", new object[0]);
					}
					catch (OverflowException)
					{
						this.FieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "NumberFieldValueOverflow", new object[0]);
					}
				}
				return null;
			}
		}

		// Token: 0x1700707B RID: 28795
		// (get) Token: 0x0601774D RID: 96077 RVA: 0x008F0FC4 File Offset: 0x008EF1C4
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x1700707C RID: 28796
		// (get) Token: 0x0601774E RID: 96078 RVA: 0x008F0FCC File Offset: 0x008EF1CC
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileDecimalFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
					this.m_FieldValidator.CssClass = "mb-form-field-validate";
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x1700707D RID: 28797
		// (get) Token: 0x0601774F RID: 96079 RVA: 0x008F1064 File Offset: 0x008EF264
		protected override Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
		{
			get
			{
				SPFieldDecimal spfieldDecimal = this.Field as SPFieldDecimal;
				if (spfieldDecimal != null)
				{
					base.TextBoxControl.MaxLength = spfieldDecimal.MaxLength;
				}
				return base.TextBoxControl;
			}
		}

		// Token: 0x0400F1CF RID: 61903
		private SPMobileDecimalFieldValidator m_FieldValidator;
	}
}
