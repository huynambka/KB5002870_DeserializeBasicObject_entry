using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200255B RID: 9563
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileUrlField : SPMobileBaseTextField
	{
		// Token: 0x1700707F RID: 28799
		// (get) Token: 0x06017756 RID: 96086 RVA: 0x008F11DF File Offset: 0x008EF3DF
		public SPFieldUrl UrlField
		{
			get
			{
				return this.Field as SPFieldUrl;
			}
		}

		// Token: 0x17007080 RID: 28800
		// (get) Token: 0x06017757 RID: 96087 RVA: 0x008F11EC File Offset: 0x008EF3EC
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_urlfieldtextlimit";
			}
		}

		// Token: 0x17007081 RID: 28801
		// (get) Token: 0x06017758 RID: 96088 RVA: 0x008F11F3 File Offset: 0x008EF3F3
		protected override bool NeedEllipsisRendering
		{
			get
			{
				return this.PageType != PAGETYPE.PAGE_NEWFORM && this.PageType != PAGETYPE.PAGE_EDITFORM && base.NeedEllipsisRendering;
			}
		}

		// Token: 0x06017759 RID: 96089 RVA: 0x008F1210 File Offset: 0x008EF410
		protected override Control CreateControlForNew()
		{
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = "http://";
			}
			if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue", new object[0]) == "rtl")
			{
				this.TextBoxControl.Attributes.Add("dir", "ltr");
			}
			return this.UrlInputPanel;
		}

		// Token: 0x0601775A RID: 96090 RVA: 0x008F127C File Offset: 0x008EF47C
		protected override Control CreateControlForEdit()
		{
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = this.Url;
				this.DescriptionTextBox.Text = this.Description;
			}
			if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue", new object[0]) == "rtl")
			{
				this.TextBoxControl.Attributes.Add("dir", "ltr");
			}
			return this.UrlInputPanel;
		}

		// Token: 0x0601775B RID: 96091 RVA: 0x008F12FC File Offset: 0x008EF4FC
		protected override Control CreateControlAsLink()
		{
			string text = ((!string.IsNullOrEmpty(this.Description)) ? this.Description : this.Url);
			if (this.NeedEllipsisRendering)
			{
				text = SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit);
			}
			if (!string.IsNullOrEmpty(this.LinkUrl))
			{
				this.LinkControl.Text = text;
				this.LinkControl.NavigateUrl = this.LinkUrl;
				return this.LinkControl;
			}
			return new LiteralText
			{
				Text = text,
				BreakAfter = this.BreakAfter
			};
		}

		// Token: 0x0601775C RID: 96092 RVA: 0x008F1388 File Offset: 0x008EF588
		protected override Control CreateControlForSimpleView()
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
			this.LinkControl.NavigateUrl = this.LinkUrl;
			this.LinkControl.ID = "Field_Name_" + this.InternalName + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			return this.LinkControl;
		}

		// Token: 0x0601775D RID: 96093 RVA: 0x008F1423 File Offset: 0x008EF623
		protected override bool NeedLinkRendering()
		{
			return true;
		}

		// Token: 0x17007082 RID: 28802
		// (get) Token: 0x0601775E RID: 96094 RVA: 0x008F1428 File Offset: 0x008EF628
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

		// Token: 0x17007083 RID: 28803
		// (get) Token: 0x0601775F RID: 96095 RVA: 0x008F1459 File Offset: 0x008EF659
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

		// Token: 0x17007084 RID: 28804
		// (get) Token: 0x06017760 RID: 96096 RVA: 0x008F1487 File Offset: 0x008EF687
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

		// Token: 0x17007085 RID: 28805
		// (get) Token: 0x06017761 RID: 96097 RVA: 0x008F14A8 File Offset: 0x008EF6A8
		protected override Microsoft.SharePoint.Mobile.Controls.TextBox TextBoxControl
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

		// Token: 0x17007086 RID: 28806
		// (get) Token: 0x06017762 RID: 96098 RVA: 0x008F14E5 File Offset: 0x008EF6E5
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

		// Token: 0x17007087 RID: 28807
		// (get) Token: 0x06017763 RID: 96099 RVA: 0x008F1514 File Offset: 0x008EF714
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

		// Token: 0x17007088 RID: 28808
		// (get) Token: 0x06017764 RID: 96100 RVA: 0x008F155C File Offset: 0x008EF75C
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileUrlFieldValidator
					{
						FieldControl = this,
						ControlToValidate = this.TextBoxControl.ID,
						CssClass = "mb-form-field-validate"
					};
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x06017765 RID: 96101 RVA: 0x008F15E8 File Offset: 0x008EF7E8
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null || this.SPReadOnly)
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

		// Token: 0x17007089 RID: 28809
		// (get) Token: 0x06017766 RID: 96102 RVA: 0x008F16A0 File Offset: 0x008EF8A0
		private RequiredFieldValidator RequiredFieldInitialValueValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldInitialValueValidatorControl == null)
				{
					this.m_RequiredFieldInitialValueValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldInitialValueValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]);
					this.m_RequiredFieldInitialValueValidatorControl.InitialValue = "http://";
					this.m_RequiredFieldInitialValueValidatorControl.CssClass = "mb-form-field-validate";
					this.m_RequiredFieldInitialValueValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_RequiredFieldInitialValueValidatorControl.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_RequiredFieldInitialValueValidatorControl;
			}
		}

		// Token: 0x1700708A RID: 28810
		// (get) Token: 0x06017767 RID: 96103 RVA: 0x008F174B File Offset: 0x008EF94B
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

		// Token: 0x1700708B RID: 28811
		// (get) Token: 0x06017768 RID: 96104 RVA: 0x008F1768 File Offset: 0x008EF968
		internal SPMobileControlContainer UrlInputPanel
		{
			get
			{
				if (this.m_UrlInputPanel == null)
				{
					this.m_UrlInputPanel = new SPMobileControlContainer();
					this.m_UrlInputPanel.Controls.Add(this.TextBoxControl);
					SPMobilePanel spmobilePanel = new SPMobilePanel();
					spmobilePanel.CssClass = "mb-form-urlAddress-panel";
					spmobilePanel.Attributes.Add("style", "font-size:12px;");
					spmobilePanel.Controls.Add(new SPMobileLabel
					{
						Text = "(" + SPResource.GetString(CultureInfo.CurrentUICulture, "EnterUrlAddress", new object[0]) + ")"
					});
					this.m_UrlInputPanel.Controls.Add(spmobilePanel);
					this.m_UrlInputPanel.Controls.Add(this.DescriptionTextBox);
					SPMobilePanel spmobilePanel2 = new SPMobilePanel();
					spmobilePanel2.CssClass = "mb-form-urlDescription-panel";
					spmobilePanel2.Attributes.Add("style", "font-size:12px;");
					spmobilePanel2.Controls.Add(new SPMobileLabel
					{
						Text = "(" + SPResource.GetString(CultureInfo.CurrentUICulture, "EnterUrlDescription", new object[0]) + ")"
					});
					this.m_UrlInputPanel.Controls.Add(spmobilePanel2);
				}
				return this.m_UrlInputPanel;
			}
		}

		// Token: 0x0400F1D0 RID: 61904
		private string m_UrlFieldUrl;

		// Token: 0x0400F1D1 RID: 61905
		private string m_UrlFieldDescription;

		// Token: 0x0400F1D2 RID: 61906
		private SPFieldUrlValue m_UrlFieldValue;

		// Token: 0x0400F1D3 RID: 61907
		private SPMobileUrlFieldValidator m_FieldValidator;

		// Token: 0x0400F1D4 RID: 61908
		private RequiredFieldValidator m_RequiredFieldInitialValueValidatorControl;

		// Token: 0x0400F1D5 RID: 61909
		private SPMobileTextBox m_descriptionTextBox;

		// Token: 0x0400F1D6 RID: 61910
		private SPMobileControlContainer m_UrlInputPanel;
	}
}
