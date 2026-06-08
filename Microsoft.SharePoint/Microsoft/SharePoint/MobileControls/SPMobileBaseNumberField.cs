using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002600 RID: 9728
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseNumberField : SPMobileBaseTextField
	{
		// Token: 0x1700720D RID: 29197
		// (get) Token: 0x06017B03 RID: 97027 RVA: 0x008FF6A4 File Offset: 0x008FD8A4
		protected virtual SPFieldNumber NumberField
		{
			get
			{
				return this.Field as SPFieldNumber;
			}
		}

		// Token: 0x1700720E RID: 29198
		// (get) Token: 0x06017B04 RID: 97028 RVA: 0x008FF6B4 File Offset: 0x008FD8B4
		// (set) Token: 0x06017B05 RID: 97029 RVA: 0x008FF710 File Offset: 0x008FD910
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

		// Token: 0x1700720F RID: 29199
		// (get) Token: 0x06017B06 RID: 97030 RVA: 0x008FF740 File Offset: 0x008FD940
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileBaseNumberFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x17007210 RID: 29200
		// (get) Token: 0x06017B07 RID: 97031 RVA: 0x008FF7A2 File Offset: 0x008FD9A2
		protected override TextBox TextBoxControl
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

		// Token: 0x06017B08 RID: 97032 RVA: 0x008FF7C7 File Offset: 0x008FD9C7
		internal virtual double ParseValue(string numberString)
		{
			if (string.IsNullOrEmpty(numberString))
			{
				throw new ArgumentNullException("numberString");
			}
			return double.Parse(numberString, NumberStyles.Any, Thread.CurrentThread.CurrentCulture);
		}

		// Token: 0x0400F2AB RID: 62123
		private SPMobileBaseNumberFieldValidator m_FieldValidator;
	}
}
