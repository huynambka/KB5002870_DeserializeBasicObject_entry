using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002612 RID: 9746
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileUrlField : SPMobileBaseTextField
	{
		// Token: 0x17007257 RID: 29271
		// (get) Token: 0x06017B97 RID: 97175 RVA: 0x0090186F File Offset: 0x008FFA6F
		public SPFieldUrl UrlField
		{
			get
			{
				return this.Field as SPFieldUrl;
			}
		}

		// Token: 0x17007258 RID: 29272
		// (get) Token: 0x06017B98 RID: 97176 RVA: 0x0090187C File Offset: 0x008FFA7C
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_urlfieldtextlimit";
			}
		}

		// Token: 0x17007259 RID: 29273
		// (get) Token: 0x06017B99 RID: 97177 RVA: 0x00901883 File Offset: 0x008FFA83
		protected override bool NeedEllipsisRendering
		{
			get
			{
				return this.PageType != PAGETYPE.PAGE_NEWFORM && this.PageType != PAGETYPE.PAGE_EDITFORM && base.NeedEllipsisRendering;
			}
		}

		// Token: 0x06017B9A RID: 97178 RVA: 0x0090189F File Offset: 0x008FFA9F
		protected override MobileControl CreateControlForNew()
		{
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = "http://";
			}
			return this.UrlInputPanel;
		}

		// Token: 0x06017B9B RID: 97179 RVA: 0x009018C4 File Offset: 0x008FFAC4
		protected override MobileControl CreateControlForEdit()
		{
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = this.Url;
				this.DescriptionTextBox.Text = this.Description;
			}
			return this.UrlInputPanel;
		}

		// Token: 0x06017B9C RID: 97180 RVA: 0x009018FC File Offset: 0x008FFAFC
		protected override MobileControl CreateControlAsLink()
		{
			string text = ((!string.IsNullOrEmpty(this.Description)) ? this.Description : this.Url);
			if (this.NeedEllipsisRendering)
			{
				text = SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit);
			}
			if (!string.IsNullOrEmpty(this.LinkUrl))
			{
				this.LinkControl.Text = text;
				this.LinkControl.NavigateUrl = SPHttpUtility.HtmlEncode(this.LinkUrl);
				this.LinkControl.BreakAfter = this.BreakAfter;
				return this.LinkControl;
			}
			return new LiteralText
			{
				Text = text,
				BreakAfter = this.BreakAfter
			};
		}

		// Token: 0x06017B9D RID: 97181 RVA: 0x0090199C File Offset: 0x008FFB9C
		protected override MobileControl CreateControlForSimpleView()
		{
			if (string.IsNullOrEmpty(this.LinkUrl))
			{
				return base.CreateControlForSimpleView();
			}
			string text = ((!string.IsNullOrEmpty(this.Description)) ? this.Description : this.Url);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			this.LinkControl.Text = text;
			this.LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(SPHttpUtility.HtmlEncode(this.LinkUrl));
			return this.LinkControl;
		}

		// Token: 0x06017B9E RID: 97182 RVA: 0x00901A16 File Offset: 0x008FFC16
		protected override bool NeedLinkRendering()
		{
			return true;
		}

		// Token: 0x1700725A RID: 29274
		// (get) Token: 0x06017B9F RID: 97183 RVA: 0x00901A1C File Offset: 0x008FFC1C
		public override object Value
		{
			get
			{
				return new SPFieldUrlValue
				{
					Url = this.Text,
					Description = this.DescriptionTextBox.Text
				};
			}
		}

		// Token: 0x1700725B RID: 29275
		// (get) Token: 0x06017BA0 RID: 97184 RVA: 0x00901A4D File Offset: 0x008FFC4D
		public string Url
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_UrlFieldUrl) && this.UrlFieldValue != null)
				{
					this.m_UrlFieldUrl = this.UrlFieldValue.Url;
				}
				return this.m_UrlFieldUrl;
			}
		}

		// Token: 0x1700725C RID: 29276
		// (get) Token: 0x06017BA1 RID: 97185 RVA: 0x00901A7B File Offset: 0x008FFC7B
		private string LinkUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.Url))
				{
					return string.Empty;
				}
				return SPMobileUtility.TryAppendMobileQueryString(this.Url, true);
			}
		}

		// Token: 0x1700725D RID: 29277
		// (get) Token: 0x06017BA2 RID: 97186 RVA: 0x00901A9C File Offset: 0x008FFC9C
		protected override TextBox TextBoxControl
		{
			get
			{
				if (SPMobileTextDirection.Rtl == SPMobileUtility.GetFieldDirection(this.List, this.Field))
				{
					SPMobileTextBox spmobileTextBox = base.TextBoxControl as SPMobileTextBox;
					if (spmobileTextBox != null)
					{
						spmobileTextBox.Direction = SPMobileTextDirection.Ltr;
					}
				}
				return base.TextBoxControl;
			}
		}

		// Token: 0x1700725E RID: 29278
		// (get) Token: 0x06017BA3 RID: 97187 RVA: 0x00901AD9 File Offset: 0x008FFCD9
		public string Description
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_UrlFieldDescription) && this.UrlFieldValue != null)
				{
					this.m_UrlFieldDescription = this.UrlFieldValue.Description;
				}
				return this.m_UrlFieldDescription;
			}
		}

		// Token: 0x1700725F RID: 29279
		// (get) Token: 0x06017BA4 RID: 97188 RVA: 0x00901B08 File Offset: 0x008FFD08
		internal SPFieldUrlValue UrlFieldValue
		{
			get
			{
				if (this.m_UrlFieldValue == null)
				{
					string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
					object fieldValue = this.Field.GetFieldValue(fieldValueAsText);
					this.m_UrlFieldValue = fieldValue as SPFieldUrlValue;
				}
				return this.m_UrlFieldValue;
			}
		}

		// Token: 0x17007260 RID: 29280
		// (get) Token: 0x06017BA5 RID: 97189 RVA: 0x00901B50 File Offset: 0x008FFD50
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileUrlFieldValidator
					{
						FieldControl = this,
						ControlToValidate = this.TextBoxControl.ID
					};
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x06017BA6 RID: 97190 RVA: 0x00901BAC File Offset: 0x008FFDAC
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null || this.ReadOnly)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			BaseValidator[] array = base.CreateValidators();
			if (array != null)
			{
				arrayList.AddRange(array);
			}
			if (this.RequiredFieldInitialValueValidatorControl != null)
			{
				arrayList.Add(this.RequiredFieldInitialValueValidatorControl);
			}
			BaseValidator[] array2 = null;
			if (arrayList.Count > 0)
			{
				array2 = new BaseValidator[arrayList.Count];
			}
			int num = 0;
			foreach (object obj in arrayList)
			{
				BaseValidator baseValidator = (BaseValidator)obj;
				array2[num++] = baseValidator;
			}
			return array2;
		}

		// Token: 0x17007261 RID: 29281
		// (get) Token: 0x06017BA7 RID: 97191 RVA: 0x00901C64 File Offset: 0x008FFE64
		private RequiredFieldValidator RequiredFieldInitialValueValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldInitialValueValidatorControl == null)
				{
					this.m_RequiredFieldInitialValueValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldInitialValueValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
					this.m_RequiredFieldInitialValueValidatorControl.InitialValue = "http://";
				}
				return this.m_RequiredFieldInitialValueValidatorControl;
			}
		}

		// Token: 0x17007262 RID: 29282
		// (get) Token: 0x06017BA8 RID: 97192 RVA: 0x00901CCE File Offset: 0x008FFECE
		private SPMobileTextBox DescriptionTextBox
		{
			get
			{
				if (this.m_descriptionTextBox == null)
				{
					this.m_descriptionTextBox = new SPMobileTextBox();
				}
				return this.m_descriptionTextBox;
			}
		}

		// Token: 0x17007263 RID: 29283
		// (get) Token: 0x06017BA9 RID: 97193 RVA: 0x00901CEC File Offset: 0x008FFEEC
		internal Panel UrlInputPanel
		{
			get
			{
				if (this.m_UrlInputPanel == null)
				{
					this.m_UrlInputPanel = new Panel
					{
						BreakAfter = this.BreakAfter
					};
					this.m_UrlInputPanel.Controls.Add(this.TextBoxControl);
					this.m_UrlInputPanel.Controls.Add(new SPMobileLabel
					{
						Text = SPResource.GetString("EnterUrlAddress", new object[0])
					});
					this.m_UrlInputPanel.Controls.Add(this.DescriptionTextBox);
					this.m_UrlInputPanel.Controls.Add(new SPMobileLabel
					{
						Text = SPResource.GetString("EnterUrlDescription", new object[0])
					});
				}
				return this.m_UrlInputPanel;
			}
		}

		// Token: 0x0400F2C0 RID: 62144
		private string m_UrlFieldUrl;

		// Token: 0x0400F2C1 RID: 62145
		private string m_UrlFieldDescription;

		// Token: 0x0400F2C2 RID: 62146
		private SPFieldUrlValue m_UrlFieldValue;

		// Token: 0x0400F2C3 RID: 62147
		private SPMobileUrlFieldValidator m_FieldValidator;

		// Token: 0x0400F2C4 RID: 62148
		private RequiredFieldValidator m_RequiredFieldInitialValueValidatorControl;

		// Token: 0x0400F2C5 RID: 62149
		private SPMobileTextBox m_descriptionTextBox;

		// Token: 0x0400F2C6 RID: 62150
		private Panel m_UrlInputPanel;
	}
}
