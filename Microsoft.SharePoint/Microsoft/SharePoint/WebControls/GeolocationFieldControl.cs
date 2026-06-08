using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022BA RID: 8890
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class GeolocationFieldControl : BaseFieldControl
	{
		// Token: 0x170067CD RID: 26573
		// (get) Token: 0x06015D18 RID: 89368 RVA: 0x0085C5E8 File Offset: 0x0085A7E8
		// (set) Token: 0x06015D19 RID: 89369 RVA: 0x0085C680 File Offset: 0x0085A880
		internal virtual double? Latitude
		{
			get
			{
				this.EnsureChildControls();
				double num;
				if (base.ControlMode == SPControlMode.Display)
				{
					object itemFieldValue = this.ItemFieldValue;
					if (itemFieldValue == null)
					{
						return null;
					}
					if (itemFieldValue is SPFieldGeolocationValue)
					{
						return new double?(((SPFieldGeolocationValue)this.ItemFieldValue).Latitude);
					}
				}
				else if (this.m_latitudeBox != null && !string.IsNullOrEmpty(this.m_latitudeBox.Text.Trim()) && this.ParseDouble(this.m_latitudeBox.Text.Trim(), out num))
				{
					return new double?(num);
				}
				return null;
			}
			set
			{
				this.EnsureChildControls();
				if (value != null)
				{
					if (base.ControlMode != SPControlMode.Display)
					{
						if (this.m_latitudeBox != null)
						{
							this.m_latitudeBox.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
							return;
						}
					}
					else if (this.m_latitudeLabel != null)
					{
						this.m_latitudeLabel.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
					}
				}
			}
		}

		// Token: 0x170067CE RID: 26574
		// (get) Token: 0x06015D1A RID: 89370 RVA: 0x0085C700 File Offset: 0x0085A900
		// (set) Token: 0x06015D1B RID: 89371 RVA: 0x0085C798 File Offset: 0x0085A998
		internal virtual double? Longitude
		{
			get
			{
				this.EnsureChildControls();
				double num;
				if (base.ControlMode == SPControlMode.Display)
				{
					object itemFieldValue = this.ItemFieldValue;
					if (itemFieldValue == null)
					{
						return null;
					}
					if (itemFieldValue is SPFieldGeolocationValue)
					{
						return new double?(((SPFieldGeolocationValue)this.ItemFieldValue).Longitude);
					}
				}
				else if (this.m_longitudeBox != null && !string.IsNullOrEmpty(this.m_longitudeBox.Text.Trim()) && this.ParseDouble(this.m_longitudeBox.Text.Trim(), out num))
				{
					return new double?(num);
				}
				return null;
			}
			set
			{
				this.EnsureChildControls();
				if (value != null)
				{
					if (base.ControlMode != SPControlMode.Display)
					{
						if (this.m_longitudeBox != null)
						{
							this.m_longitudeBox.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
							return;
						}
					}
					else if (this.m_longitudeLabel != null)
					{
						this.m_longitudeLabel.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
					}
				}
			}
		}

		// Token: 0x170067CF RID: 26575
		// (get) Token: 0x06015D1C RID: 89372 RVA: 0x0085C816 File Offset: 0x0085AA16
		// (set) Token: 0x06015D1D RID: 89373 RVA: 0x0085C84F File Offset: 0x0085AA4F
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

		// Token: 0x170067D0 RID: 26576
		// (get) Token: 0x06015D1E RID: 89374 RVA: 0x0085C858 File Offset: 0x0085AA58
		protected override string DefaultTemplateName
		{
			get
			{
				return "GeolocationField";
			}
		}

		// Token: 0x170067D1 RID: 26577
		// (get) Token: 0x06015D1F RID: 89375 RVA: 0x0085C85F File Offset: 0x0085AA5F
		public override string DisplayTemplateName
		{
			get
			{
				return "GeolocationFieldDisplay";
			}
		}

		// Token: 0x170067D2 RID: 26578
		// (get) Token: 0x06015D20 RID: 89376 RVA: 0x0085C868 File Offset: 0x0085AA68
		// (set) Token: 0x06015D21 RID: 89377 RVA: 0x0085C8C8 File Offset: 0x0085AAC8
		public override object Value
		{
			get
			{
				if (this.Latitude != null && this.Longitude != null)
				{
					return new SPFieldGeolocationValue
					{
						Latitude = this.Latitude.Value,
						Longitude = this.Longitude.Value
					};
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					SPFieldGeolocationValue spfieldGeolocationValue = value as SPFieldGeolocationValue;
					if (spfieldGeolocationValue == null)
					{
						string text = value as string;
						spfieldGeolocationValue = new SPFieldGeolocationValue(text);
						if (spfieldGeolocationValue == null)
						{
							throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt", new object[0]));
						}
					}
					this.Longitude = new double?(spfieldGeolocationValue.Longitude);
					this.Latitude = new double?(spfieldGeolocationValue.Latitude);
				}
			}
		}

		// Token: 0x06015D22 RID: 89378 RVA: 0x0085C935 File Offset: 0x0085AB35
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (base.ControlMode != SPControlMode.Display && this.m_longitudeBox != null)
			{
				this.m_longitudeBox.Focus();
			}
		}

		// Token: 0x06015D23 RID: 89379 RVA: 0x0085C962 File Offset: 0x0085AB62
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x06015D24 RID: 89380 RVA: 0x0085C96C File Offset: 0x0085AB6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if ((SPFieldGeolocation)this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				this.m_longitudeLabel = (Label)this.TemplateContainer.FindControl("GeolocationFieldLongitudeDisplay");
				this.m_latitudeLabel = (Label)this.TemplateContainer.FindControl("GeolocationFieldLatitudeDisplay");
				if (this.m_longitudeLabel == null || this.m_latitudeLabel == null)
				{
					throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidControlTemplate", new object[] { "GeolocationFieldDisplay" }));
				}
				this.Value = this.ItemFieldValue;
				return;
			}
			else
			{
				this.m_longitudeBox = (TextBox)this.TemplateContainer.FindControl("GeolocationFieldLongitude");
				this.m_latitudeBox = (TextBox)this.TemplateContainer.FindControl("GeolocationFieldLatitude");
				if (this.m_longitudeBox == null || this.m_latitudeBox == null)
				{
					throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidControlTemplate", new object[] { "GeolocationField" }));
				}
				this.m_latitudeBox.TabIndex = this.TabIndex;
				this.m_longitudeBox.TabIndex = this.TabIndex;
				this.m_longitudeBox.CssClass = this.CssClass;
				this.m_latitudeBox.CssClass = this.CssClass;
				if (string.IsNullOrEmpty(this.m_longitudeBox.ToolTip))
				{
					this.m_longitudeBox.ToolTip = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "URLFieldDescriptionToolTip", new object[0]);
				}
				if (string.IsNullOrEmpty(this.m_latitudeBox.ToolTip))
				{
					this.m_latitudeBox.ToolTip = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "URLFieldDescriptionToolTip", new object[0]);
				}
				if (this.DisplaySize > 0)
				{
					string text = Convert.ToString(this.DisplaySize, CultureInfo.InvariantCulture);
					this.m_longitudeBox.Attributes["Size"] = text;
					this.m_latitudeBox.Attributes["Size"] = text;
				}
				if (!string.IsNullOrEmpty(this.Field.IMEMode))
				{
					this.m_longitudeBox.Style.Add("ime-mode", this.Field.IMEMode);
					this.m_latitudeBox.Style.Add("ime-mode", this.Field.IMEMode);
				}
				if (this.Field.Required)
				{
					RequiredFieldValidator requiredFieldValidator = this.CreateRequiredFieldValidator(this.m_latitudeBox);
					this.TemplateContainer.Controls.Add(requiredFieldValidator);
					RequiredFieldValidator requiredFieldValidator2 = this.CreateRequiredFieldValidator(this.m_longitudeBox);
					this.TemplateContainer.Controls.Add(requiredFieldValidator2);
				}
				return;
			}
		}

		// Token: 0x06015D25 RID: 89381 RVA: 0x0085CC30 File Offset: 0x0085AE30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			if ((SPFieldGeolocation)this.Field == null)
			{
				return;
			}
			this.ValidateInputValues();
		}

		// Token: 0x06015D26 RID: 89382 RVA: 0x0085CC68 File Offset: 0x0085AE68
		private RequiredFieldValidator CreateRequiredFieldValidator(Control control)
		{
			RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
			requiredFieldValidator.ControlToValidate = control.ID;
			requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
			requiredFieldValidator.ForeColor = Color.Empty;
			requiredFieldValidator.CssClass = "ms-formvalidation";
			string @string = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "MissingRequiredField", new object[0]);
			requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(@string) + "</span><br/>";
			requiredFieldValidator.SetFocusOnError = true;
			requiredFieldValidator.EnableClientScript = false;
			return requiredFieldValidator;
		}

		// Token: 0x06015D27 RID: 89383 RVA: 0x0085CCEC File Offset: 0x0085AEEC
		private void ValidateInputValues()
		{
			if (((this.Latitude != null && this.Longitude == null) || (this.Latitude == null && this.Longitude != null)) && base.IsValid && !this.Field.Required)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "GeolocationAllValues", new object[0]);
			}
		}

		// Token: 0x06015D28 RID: 89384 RVA: 0x0085CD78 File Offset: 0x0085AF78
		private bool ParseDouble(string numberText, out double number)
		{
			number = 0.0;
			bool flag;
			try
			{
				double num = double.Parse(numberText, Thread.CurrentThread.CurrentCulture);
				number = num;
				flag = true;
			}
			catch (FormatException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberIncorrectFormat", new object[0]);
				flag = false;
			}
			catch (OverflowException)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberFieldValueOverflow", new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0400E064 RID: 57444
		protected TextBox m_latitudeBox;

		// Token: 0x0400E065 RID: 57445
		protected TextBox m_longitudeBox;

		// Token: 0x0400E066 RID: 57446
		protected Label m_longitudeLabel;

		// Token: 0x0400E067 RID: 57447
		protected Label m_latitudeLabel;

		// Token: 0x0400E068 RID: 57448
		private string m_cssClass;
	}
}
