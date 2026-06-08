using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200255F RID: 9567
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileGeolocationField : SPMobileBaseTextField
	{
		// Token: 0x17007090 RID: 28816
		// (get) Token: 0x06017771 RID: 96113 RVA: 0x008F18E3 File Offset: 0x008EFAE3
		public SPFieldGeolocation GeolocationField
		{
			get
			{
				return this.Field as SPFieldGeolocation;
			}
		}

		// Token: 0x06017772 RID: 96114 RVA: 0x008F18F0 File Offset: 0x008EFAF0
		protected override Control CreateControlForNew()
		{
			return this.GeolocationInputPanel;
		}

		// Token: 0x06017773 RID: 96115 RVA: 0x008F18F8 File Offset: 0x008EFAF8
		protected override Control CreateControlForEdit()
		{
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = this.Latitude;
				this.LongitudeTextBox.Text = this.Longitude;
			}
			return this.GeolocationInputPanel;
		}

		// Token: 0x06017774 RID: 96116 RVA: 0x008F1930 File Offset: 0x008EFB30
		protected override Control CreateControlAsLink()
		{
			if (string.IsNullOrEmpty(this.Longitude) || string.IsNullOrEmpty(this.Latitude))
			{
				return new LiteralText
				{
					Text = string.Empty,
					BreakAfter = this.BreakAfter
				};
			}
			if (!SPFieldGeolocation.IsBingMapBlockedInCurrentRegion())
			{
				this.LinkControl.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "GeolocationViewMap", new object[0]);
				this.LinkControl.NavigateUrl = this.GetNavigationUrlForBingMaps();
				return this.LinkControl;
			}
			return new LiteralText
			{
				Text = SPResource.GetString(CultureInfo.CurrentUICulture, "BingMapBlockedInRegionForMobileView", new object[0]),
				BreakAfter = this.BreakAfter
			};
		}

		// Token: 0x06017775 RID: 96117 RVA: 0x008F19E4 File Offset: 0x008EFBE4
		protected override Control CreateControlForSimpleView()
		{
			if (string.IsNullOrEmpty(this.Longitude) || string.IsNullOrEmpty(this.Latitude))
			{
				return base.CreateControlForSimpleView();
			}
			if (!SPFieldGeolocation.IsBingMapBlockedInCurrentRegion())
			{
				this.LinkControl.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "GeolocationViewMap", new object[0]);
				this.LinkControl.NavigateUrl = this.GetNavigationUrlForBingMaps();
				return this.LinkControl;
			}
			return new LiteralText
			{
				Text = SPResource.GetString(CultureInfo.CurrentUICulture, "BingMapBlockedInRegionForMobileView", new object[0]),
				BreakAfter = this.BreakAfter
			};
		}

		// Token: 0x06017776 RID: 96118 RVA: 0x008F1A80 File Offset: 0x008EFC80
		private string GetNavigationUrlForBingMaps()
		{
			string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(this.List.ParentWeb);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(string.Format(CultureInfo.InvariantCulture, "http://dev.virtualearth.net/REST/v1/Imagery/Map/Road/{0},{1}/15?&pp={0},{1};10;&mapVersion=v1&key={2}", new object[] { this.Latitude, this.Longitude, bingMapsKey }));
		}

		// Token: 0x06017777 RID: 96119 RVA: 0x008F1AD2 File Offset: 0x008EFCD2
		protected override bool NeedLinkRendering()
		{
			return true;
		}

		// Token: 0x17007091 RID: 28817
		// (get) Token: 0x06017778 RID: 96120 RVA: 0x008F1AD8 File Offset: 0x008EFCD8
		public override object Value
		{
			get
			{
				double num = 0.0;
				double num2 = 0.0;
				if ((!string.IsNullOrEmpty(this.Text) || !string.IsNullOrEmpty(this.LongitudeTextBox.Text)) && this.ParseDouble(this.Text, out num) && this.ParseDouble(this.LongitudeTextBox.Text, out num2))
				{
					return new SPFieldGeolocationValue(num, num2);
				}
				return null;
			}
		}

		// Token: 0x17007092 RID: 28818
		// (get) Token: 0x06017779 RID: 96121 RVA: 0x008F1B48 File Offset: 0x008EFD48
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

		// Token: 0x17007093 RID: 28819
		// (get) Token: 0x0601777A RID: 96122 RVA: 0x008F1B88 File Offset: 0x008EFD88
		public string Longitude
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Longitude) && this.GeolocationFieldValue != null)
				{
					SPContext context = SPContext.GetContext(this.Context);
					this.m_Longitude = this.GeolocationFieldValue.Longitude.ToString(new CultureInfo((int)context.RegionalSettings.LocaleId).NumberFormat);
				}
				return this.m_Longitude;
			}
		}

		// Token: 0x17007094 RID: 28820
		// (get) Token: 0x0601777B RID: 96123 RVA: 0x008F1BEC File Offset: 0x008EFDEC
		public string Latitude
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Latitude) && this.GeolocationFieldValue != null)
				{
					SPContext context = SPContext.GetContext(this.Context);
					this.m_Latitude = this.GeolocationFieldValue.Latitude.ToString(new CultureInfo((int)context.RegionalSettings.LocaleId).NumberFormat);
				}
				return this.m_Latitude;
			}
		}

		// Token: 0x17007095 RID: 28821
		// (get) Token: 0x0601777C RID: 96124 RVA: 0x008F1C50 File Offset: 0x008EFE50
		internal SPFieldGeolocationValue GeolocationFieldValue
		{
			get
			{
				if (this.m_GeolocationFieldValue == null)
				{
					string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
					object fieldValue = this.Field.GetFieldValue(fieldValueAsText);
					this.m_GeolocationFieldValue = fieldValue as SPFieldGeolocationValue;
				}
				return this.m_GeolocationFieldValue;
			}
		}

		// Token: 0x17007096 RID: 28822
		// (get) Token: 0x0601777D RID: 96125 RVA: 0x008F1C98 File Offset: 0x008EFE98
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileGeolocationFieldValidator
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

		// Token: 0x0601777E RID: 96126 RVA: 0x008F1D24 File Offset: 0x008EFF24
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

		// Token: 0x17007097 RID: 28823
		// (get) Token: 0x0601777F RID: 96127 RVA: 0x008F1DDC File Offset: 0x008EFFDC
		private RequiredFieldValidator RequiredFieldInitialValueValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldInitialValueValidatorControl == null)
				{
					this.m_RequiredFieldInitialValueValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldInitialValueValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]);
					this.m_RequiredFieldInitialValueValidatorControl.CssClass = "mb-form-field-validate";
					this.m_RequiredFieldInitialValueValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_RequiredFieldInitialValueValidatorControl.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_RequiredFieldInitialValueValidatorControl;
			}
		}

		// Token: 0x17007098 RID: 28824
		// (get) Token: 0x06017780 RID: 96128 RVA: 0x008F1E71 File Offset: 0x008F0071
		private SPMobileTextBox LongitudeTextBox
		{
			get
			{
				if (this.m_longitudeTextBox == null)
				{
					this.m_longitudeTextBox = new SPMobileTextBox();
				}
				return this.m_longitudeTextBox;
			}
		}

		// Token: 0x17007099 RID: 28825
		// (get) Token: 0x06017781 RID: 96129 RVA: 0x008F1E8C File Offset: 0x008F008C
		internal Microsoft.SharePoint.Mobile.Controls.Panel GeolocationInputPanel
		{
			get
			{
				if (this.m_GeolocationInputPanel == null)
				{
					this.m_GeolocationInputPanel = new Microsoft.SharePoint.Mobile.Controls.Panel
					{
						BreakAfter = this.BreakAfter
					};
					this.m_GeolocationInputPanel.Controls.Add(new SPMobileLabel
					{
						Text = SPResource.GetString(CultureInfo.CurrentUICulture, "Latitude", new object[0])
					});
					this.m_GeolocationInputPanel.Controls.Add(this.TextBoxControl);
					this.m_GeolocationInputPanel.Controls.Add(new SPMobileLabel
					{
						Text = SPResource.GetString(CultureInfo.CurrentUICulture, "Longitude", new object[0])
					});
					this.m_GeolocationInputPanel.Controls.Add(this.LongitudeTextBox);
				}
				return this.m_GeolocationInputPanel;
			}
		}

		// Token: 0x06017782 RID: 96130 RVA: 0x008F1F54 File Offset: 0x008F0154
		private bool ParseDouble(string numberText, out double number)
		{
			number = 0.0;
			SPContext context = SPContext.GetContext(this.Context);
			IFormatProvider numberFormat = new CultureInfo((int)context.RegionalSettings.LocaleId).NumberFormat;
			bool flag;
			try
			{
				double num = double.Parse(numberText, numberFormat);
				number = num;
				flag = true;
			}
			catch (FormatException ex)
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberIncorrectFormat", new object[0]), ex);
			}
			catch (OverflowException ex2)
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberFieldValueOverflow", new object[0]), ex2);
			}
			return flag;
		}

		// Token: 0x0400F1D7 RID: 61911
		private const string MapUrlFormat = "http://dev.virtualearth.net/REST/v1/Imagery/Map/Road/{0},{1}/15?&pp={0},{1};10;&mapVersion=v1&key={2}";

		// Token: 0x0400F1D8 RID: 61912
		private string m_Longitude;

		// Token: 0x0400F1D9 RID: 61913
		private string m_Latitude;

		// Token: 0x0400F1DA RID: 61914
		private SPFieldGeolocationValue m_GeolocationFieldValue;

		// Token: 0x0400F1DB RID: 61915
		private SPMobileGeolocationFieldValidator m_FieldValidator;

		// Token: 0x0400F1DC RID: 61916
		private RequiredFieldValidator m_RequiredFieldInitialValueValidatorControl;

		// Token: 0x0400F1DD RID: 61917
		private SPMobileTextBox m_longitudeTextBox;

		// Token: 0x0400F1DE RID: 61918
		private Microsoft.SharePoint.Mobile.Controls.Panel m_GeolocationInputPanel;
	}
}
