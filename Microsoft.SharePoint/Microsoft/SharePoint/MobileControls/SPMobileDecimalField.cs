using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002610 RID: 9744
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMobileDecimalField : SPMobileBaseTextField
	{
		// Token: 0x17007252 RID: 29266
		// (get) Token: 0x06017B8D RID: 97165 RVA: 0x009015F4 File Offset: 0x008FF7F4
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
						this.FieldValidatorControl.ErrorMessage = SPResource.GetString("NumberIncorrectFormat", new object[0]);
					}
					catch (OverflowException)
					{
						this.FieldValidatorControl.ErrorMessage = SPResource.GetString("NumberFieldValueOverflow", new object[0]);
					}
				}
				return null;
			}
		}

		// Token: 0x17007253 RID: 29267
		// (get) Token: 0x06017B8E RID: 97166 RVA: 0x0090168C File Offset: 0x008FF88C
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_singlelinetextfieldtextlimit";
			}
		}

		// Token: 0x17007254 RID: 29268
		// (get) Token: 0x06017B8F RID: 97167 RVA: 0x00901694 File Offset: 0x008FF894
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileDecimalFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x17007255 RID: 29269
		// (get) Token: 0x06017B90 RID: 97168 RVA: 0x009016F8 File Offset: 0x008FF8F8
		protected override TextBox TextBoxControl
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

		// Token: 0x0400F2BF RID: 62143
		private SPMobileDecimalFieldValidator m_FieldValidator;
	}
}
