using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200229B RID: 8859
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class BaseTextField : BaseFieldControl
	{
		// Token: 0x17006767 RID: 26471
		// (get) Token: 0x06015C01 RID: 89089 RVA: 0x00854560 File Offset: 0x00852760
		// (set) Token: 0x06015C02 RID: 89090 RVA: 0x0085458A File Offset: 0x0085278A
		public virtual string Text
		{
			get
			{
				this.EnsureChildControls();
				string text = null;
				if (this.textBox != null)
				{
					text = this.textBox.Text;
				}
				return text;
			}
			set
			{
				this.EnsureChildControls();
				if (this.textBox != null)
				{
					this.textBox.Text = value;
				}
			}
		}

		// Token: 0x17006768 RID: 26472
		// (get) Token: 0x06015C03 RID: 89091 RVA: 0x008545A6 File Offset: 0x008527A6
		// (set) Token: 0x06015C04 RID: 89092 RVA: 0x008545DF File Offset: 0x008527DF
		public override string CssClass
		{
			get
			{
				if (this.m_cssClass == null)
				{
					if (this.DisplaySize > 0 || base.IsInInlineEditMode)
					{
						this.m_cssClass = "ms-input";
					}
					else
					{
						this.m_cssClass = "ms-long";
					}
				}
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x17006769 RID: 26473
		// (get) Token: 0x06015C05 RID: 89093 RVA: 0x008545E8 File Offset: 0x008527E8
		// (set) Token: 0x06015C06 RID: 89094 RVA: 0x008545F0 File Offset: 0x008527F0
		public bool HandleTextField
		{
			get
			{
				return this.m_handleTextField;
			}
			set
			{
				this.m_handleTextField = value;
			}
		}

		// Token: 0x1700676A RID: 26474
		// (get) Token: 0x06015C07 RID: 89095 RVA: 0x008545FC File Offset: 0x008527FC
		// (set) Token: 0x06015C08 RID: 89096 RVA: 0x0085465B File Offset: 0x0085285B
		public override object Value
		{
			get
			{
				if (this.Field != null && this.Field.GetType() == typeof(SPFieldDecimal))
				{
					string text = this.Text;
					if (!string.IsNullOrEmpty(text))
					{
						return Convert.ToDecimal(text, CultureInfo.CurrentCulture).ToString(CultureInfo.InvariantCulture);
					}
				}
				return this.Text;
			}
			set
			{
				if (this.Field == null)
				{
					return;
				}
				this.Text = this.Field.GetFieldValueForEdit(value);
			}
		}

		// Token: 0x06015C09 RID: 89097 RVA: 0x00854678 File Offset: 0x00852878
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.textBox != null)
			{
				this.textBox.Focus();
			}
		}

		// Token: 0x06015C0A RID: 89098 RVA: 0x0085469C File Offset: 0x0085289C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			if (this.Field == null)
			{
				return;
			}
			if (!this.HandleTextField)
			{
				return;
			}
			this.textBox = (TextBox)this.TemplateContainer.FindControl("TextField");
			if (this.textBox == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "TextField" }));
			}
			this.textBox.TabIndex = this.TabIndex;
			this.textBox.CssClass = this.CssClass;
			if (!string.IsNullOrEmpty(this.Field.IMEMode))
			{
				this.textBox.Style.Add("ime-mode", this.Field.IMEMode);
			}
			if (string.IsNullOrEmpty(this.textBox.ToolTip))
			{
				this.textBox.ToolTip = base.FieldTitle;
			}
			if (this.DisplaySize > 0)
			{
				this.textBox.Attributes["Size"] = Convert.ToString(this.DisplaySize, CultureInfo.InvariantCulture);
			}
			if (this.Field.Required)
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ControlToValidate = this.textBox.ID;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				string @string = SPResource.GetString("MissingRequiredField", new object[0]);
				requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(@string) + "</span><br/>";
				requiredFieldValidator.ForeColor = Color.Empty;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				requiredFieldValidator.SetFocusOnError = true;
				requiredFieldValidator.EnableClientScript = false;
				this.TemplateContainer.Controls.Add(requiredFieldValidator);
				this.m_validator = requiredFieldValidator;
			}
		}

		// Token: 0x06015C0B RID: 89099 RVA: 0x0085484C File Offset: 0x00852A4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Page.IsPostBack && SPControlMode.New == base.ControlMode && string.Compare(this.Field.InternalName, "Title", StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "Title");
				if (!string.IsNullOrEmpty(value))
				{
					this.Value = value;
				}
			}
		}

		// Token: 0x1700676B RID: 26475
		// (get) Token: 0x06015C0C RID: 89100 RVA: 0x008548B3 File Offset: 0x00852AB3
		internal RequiredFieldValidator RequiredFieldValidator
		{
			get
			{
				return this.m_validator;
			}
		}

		// Token: 0x0400E00A RID: 57354
		protected TextBox textBox;

		// Token: 0x0400E00B RID: 57355
		private RequiredFieldValidator m_validator;

		// Token: 0x0400E00C RID: 57356
		private bool m_handleTextField = true;

		// Token: 0x0400E00D RID: 57357
		private string m_cssClass;
	}
}
