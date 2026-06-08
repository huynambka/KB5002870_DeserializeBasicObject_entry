using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002616 RID: 9750
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileGeolocationField : SPMobileBaseTextField
	{
		// Token: 0x1700726A RID: 29290
		// (get) Token: 0x06017BB5 RID: 97205 RVA: 0x00901FF1 File Offset: 0x009001F1
		public SPFieldGeolocation GeolocationField
		{
			get
			{
				return this.Field as SPFieldGeolocation;
			}
		}

		// Token: 0x06017BB6 RID: 97206 RVA: 0x00901FFE File Offset: 0x009001FE
		protected override MobileControl CreateControlForNew()
		{
			return this.GeolocationInputPanel;
		}

		// Token: 0x06017BB7 RID: 97207 RVA: 0x00902006 File Offset: 0x00900206
		protected override MobileControl CreateControlForEdit()
		{
			if (!this.Page.IsPostBack)
			{
				this.TextBoxControl.Text = this.Latitude;
				this.LongitudeTextBox.Text = this.Longitude;
			}
			return this.GeolocationInputPanel;
		}

		// Token: 0x06017BB8 RID: 97208 RVA: 0x00902040 File Offset: 0x00900240
		protected override MobileControl CreateControlAsLink()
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

		// Token: 0x06017BB9 RID: 97209 RVA: 0x009020F4 File Offset: 0x009002F4
		protected override MobileControl CreateControlForSimpleView()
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

		// Token: 0x06017BBA RID: 97210 RVA: 0x00902190 File Offset: 0x00900390
		private string GetNavigationUrlForBingMaps()
		{
			string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(this.List.ParentWeb);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(string.Format(CultureInfo.InvariantCulture, "http://dev.virtualearth.net/REST/v1/Imagery/Map/Road/{0},{1}/15?&pp={0},{1};10;&mapVersion=v1&key={2}", new object[] { this.Latitude, this.Longitude, bingMapsKey }));
		}

		// Token: 0x06017BBB RID: 97211 RVA: 0x009021E2 File Offset: 0x009003E2
		protected override bool NeedLinkRendering()
		{
			return true;
		}

		// Token: 0x1700726B RID: 29291
		// (get) Token: 0x06017BBC RID: 97212 RVA: 0x009021E8 File Offset: 0x009003E8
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

		// Token: 0x1700726C RID: 29292
		// (get) Token: 0x06017BBD RID: 97213 RVA: 0x00902258 File Offset: 0x00900458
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

		// Token: 0x1700726D RID: 29293
		// (get) Token: 0x06017BBE RID: 97214 RVA: 0x00902298 File Offset: 0x00900498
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

		// Token: 0x1700726E RID: 29294
		// (get) Token: 0x06017BBF RID: 97215 RVA: 0x009022FC File Offset: 0x009004FC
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

		// Token: 0x1700726F RID: 29295
		// (get) Token: 0x06017BC0 RID: 97216 RVA: 0x00902360 File Offset: 0x00900560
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

		// Token: 0x17007270 RID: 29296
		// (get) Token: 0x06017BC1 RID: 97217 RVA: 0x009023A8 File Offset: 0x009005A8
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileGeolocationFieldValidator
					{
						FieldControl = this,
						ControlToValidate = this.TextBoxControl.ID
					};
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x06017BC2 RID: 97218 RVA: 0x009023FC File Offset: 0x009005FC
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null)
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

		// Token: 0x17007271 RID: 29297
		// (get) Token: 0x06017BC3 RID: 97219 RVA: 0x009024AC File Offset: 0x009006AC
		private RequiredFieldValidator RequiredFieldInitialValueValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldInitialValueValidatorControl == null)
				{
					this.m_RequiredFieldInitialValueValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldInitialValueValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]);
				}
				return this.m_RequiredFieldInitialValueValidatorControl;
			}
		}

		// Token: 0x17007272 RID: 29298
		// (get) Token: 0x06017BC4 RID: 97220 RVA: 0x0090250B File Offset: 0x0090070B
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

		// Token: 0x17007273 RID: 29299
		// (get) Token: 0x06017BC5 RID: 97221 RVA: 0x00902528 File Offset: 0x00900728
		internal Panel GeolocationInputPanel
		{
			get
			{
				if (this.m_GeolocationInputPanel == null)
				{
					this.m_GeolocationInputPanel = new Panel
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

		// Token: 0x06017BC6 RID: 97222 RVA: 0x009025F0 File Offset: 0x009007F0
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

		// Token: 0x0400F2C8 RID: 62152
		private const string MapUrlFormat = "http://dev.virtualearth.net/REST/v1/Imagery/Map/Road/{0},{1}/15?&pp={0},{1};10;&mapVersion=v1&key={2}";

		// Token: 0x0400F2C9 RID: 62153
		private string m_Longitude;

		// Token: 0x0400F2CA RID: 62154
		private string m_Latitude;

		// Token: 0x0400F2CB RID: 62155
		private SPFieldGeolocationValue m_GeolocationFieldValue;

		// Token: 0x0400F2CC RID: 62156
		private SPMobileGeolocationFieldValidator m_FieldValidator;

		// Token: 0x0400F2CD RID: 62157
		private RequiredFieldValidator m_RequiredFieldInitialValueValidatorControl;

		// Token: 0x0400F2CE RID: 62158
		private SPMobileTextBox m_longitudeTextBox;

		// Token: 0x0400F2CF RID: 62159
		private Panel m_GeolocationInputPanel;
	}
}
