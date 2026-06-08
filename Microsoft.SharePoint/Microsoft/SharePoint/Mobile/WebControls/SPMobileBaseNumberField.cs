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
	// Token: 0x02002547 RID: 9543
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseNumberField : SPMobileBaseTextField
	{
		// Token: 0x17007014 RID: 28692
		// (get) Token: 0x0601769E RID: 95902 RVA: 0x008EE634 File Offset: 0x008EC834
		protected virtual SPFieldNumber NumberField
		{
			get
			{
				return this.Field as SPFieldNumber;
			}
		}

		// Token: 0x17007015 RID: 28693
		// (get) Token: 0x0601769F RID: 95903 RVA: 0x008EE644 File Offset: 0x008EC844
		// (set) Token: 0x060176A0 RID: 95904 RVA: 0x008EE6A0 File Offset: 0x008EC8A0
		public override object Value
		{
			get
			{
				if (string.IsNullOrEmpty(this.Text))
				{
					return null;
				}
				double num;
				try
				{
					num = this.ParseValue(this.Text);
				}
				catch (FormatException)
				{
					return null;
				}
				catch (OverflowException)
				{
					return null;
				}
				return num;
			}
			set
			{
				if (value != null)
				{
					SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
					if (spfieldNumber == null)
					{
						return;
					}
					this.Text = spfieldNumber.GetFieldValueForEdit(value);
				}
			}
		}

		// Token: 0x17007016 RID: 28694
		// (get) Token: 0x060176A1 RID: 95905 RVA: 0x008EE6D0 File Offset: 0x008EC8D0
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileBaseNumberFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
					this.m_FieldValidator.CssClass = "mb-form-field-validate";
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x17007017 RID: 28695
		// (get) Token: 0x060176A2 RID: 95906 RVA: 0x008EE768 File Offset: 0x008EC968
		protected override Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
		{
			get
			{
				if (base.TextBoxControl != null && this.NumberField != null)
				{
					base.TextBoxControl.MaxLength = 19;
				}
				return base.TextBoxControl;
			}
		}

		// Token: 0x060176A3 RID: 95907 RVA: 0x008EE78D File Offset: 0x008EC98D
		internal virtual double ParseValue(string numberString)
		{
			if (string.IsNullOrEmpty(numberString))
			{
				throw new ArgumentNullException("numberString");
			}
			return double.Parse(numberString, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
		}

		// Token: 0x0400F1AC RID: 61868
		private SPMobileBaseNumberFieldValidator m_FieldValidator;
	}
}
