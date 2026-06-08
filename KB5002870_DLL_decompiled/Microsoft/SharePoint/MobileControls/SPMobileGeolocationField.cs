using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileGeolocationField : SPMobileBaseTextField
{
	private const string MapUrlFormat = "http://dev.virtualearth.net/REST/v1/Imagery/Map/Road/{0},{1}/15?&pp={0},{1};10;&mapVersion=v1&key={2}";

	private string m_Longitude;

	private string m_Latitude;

	private SPFieldGeolocationValue m_GeolocationFieldValue;

	private SPMobileGeolocationFieldValidator m_FieldValidator;

	private RequiredFieldValidator m_RequiredFieldInitialValueValidatorControl;

	private SPMobileTextBox m_longitudeTextBox;

	private Panel m_GeolocationInputPanel;

	public SPFieldGeolocation GeolocationField => Field as SPFieldGeolocation;

	public override object Value
	{
		get
		{
			double number = 0.0;
			double number2 = 0.0;
			if ((!string.IsNullOrEmpty(Text) || !string.IsNullOrEmpty(LongitudeTextBox.Text)) && ParseDouble(Text, out number) && ParseDouble(LongitudeTextBox.Text, out number2))
			{
				return new SPFieldGeolocationValue(number, number2);
			}
			return null;
		}
	}

	protected override TextBox TextBoxControl
	{
		get
		{
			if (SPMobileTextDirection.Rtl == SPMobileUtility.GetFieldDirection(List, Field) && base.TextBoxControl is SPMobileTextBox sPMobileTextBox)
			{
				sPMobileTextBox.Direction = SPMobileTextDirection.Ltr;
			}
			return base.TextBoxControl;
		}
	}

	public string Longitude
	{
		get
		{
			if (string.IsNullOrEmpty(m_Longitude) && GeolocationFieldValue != null)
			{
				SPContext context = SPContext.GetContext(Context);
				m_Longitude = GeolocationFieldValue.Longitude.ToString(new CultureInfo((int)context.RegionalSettings.LocaleId).NumberFormat);
			}
			return m_Longitude;
		}
	}

	public string Latitude
	{
		get
		{
			if (string.IsNullOrEmpty(m_Latitude) && GeolocationFieldValue != null)
			{
				SPContext context = SPContext.GetContext(Context);
				m_Latitude = GeolocationFieldValue.Latitude.ToString(new CultureInfo((int)context.RegionalSettings.LocaleId).NumberFormat);
			}
			return m_Latitude;
		}
	}

	internal SPFieldGeolocationValue GeolocationFieldValue
	{
		get
		{
			if (m_GeolocationFieldValue == null)
			{
				string fieldValueAsText = Field.GetFieldValueAsText(ItemFieldValue);
				object fieldValue = Field.GetFieldValue(fieldValueAsText);
				m_GeolocationFieldValue = fieldValue as SPFieldGeolocationValue;
			}
			return m_GeolocationFieldValue;
		}
	}

	protected override SPMobileFieldValidator FieldValidatorControl
	{
		get
		{
			if (m_FieldValidator == null && (PageType == PAGETYPE.PAGE_NEWFORM || PageType == PAGETYPE.PAGE_EDITFORM))
			{
				m_FieldValidator = new SPMobileGeolocationFieldValidator
				{
					FieldControl = this,
					ControlToValidate = TextBoxControl.ID
				};
			}
			return m_FieldValidator;
		}
	}

	private RequiredFieldValidator RequiredFieldInitialValueValidatorControl
	{
		get
		{
			if (base.Required && m_RequiredFieldInitialValueValidatorControl == null)
			{
				m_RequiredFieldInitialValueValidatorControl = new RequiredFieldValidator();
				m_RequiredFieldInitialValueValidatorControl.ControlToValidate = ValidationControlId;
				m_RequiredFieldInitialValueValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField");
			}
			return m_RequiredFieldInitialValueValidatorControl;
		}
	}

	private SPMobileTextBox LongitudeTextBox
	{
		get
		{
			if (m_longitudeTextBox == null)
			{
				m_longitudeTextBox = new SPMobileTextBox();
			}
			return m_longitudeTextBox;
		}
	}

	internal Panel GeolocationInputPanel
	{
		get
		{
			if (m_GeolocationInputPanel == null)
			{
				m_GeolocationInputPanel = new Panel
				{
					BreakAfter = BreakAfter
				};
				m_GeolocationInputPanel.Controls.Add(new SPMobileLabel
				{
					Text = SPResource.GetString(CultureInfo.CurrentUICulture, "Latitude")
				});
				m_GeolocationInputPanel.Controls.Add(TextBoxControl);
				m_GeolocationInputPanel.Controls.Add(new SPMobileLabel
				{
					Text = SPResource.GetString(CultureInfo.CurrentUICulture, "Longitude")
				});
				m_GeolocationInputPanel.Controls.Add(LongitudeTextBox);
			}
			return m_GeolocationInputPanel;
		}
	}

	protected override MobileControl CreateControlForNew()
	{
		return GeolocationInputPanel;
	}

	protected override MobileControl CreateControlForEdit()
	{
		if (!Page.IsPostBack)
		{
			TextBoxControl.Text = Latitude;
			LongitudeTextBox.Text = Longitude;
		}
		return GeolocationInputPanel;
	}

	protected override MobileControl CreateControlAsLink()
	{
		if (!string.IsNullOrEmpty(Longitude) && !string.IsNullOrEmpty(Latitude))
		{
			if (!SPFieldGeolocation.IsBingMapBlockedInCurrentRegion())
			{
				LinkControl.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "GeolocationViewMap");
				LinkControl.NavigateUrl = GetNavigationUrlForBingMaps();
				return LinkControl;
			}
			LiteralText literalText = new LiteralText();
			literalText.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "BingMapBlockedInRegionForMobileView");
			literalText.BreakAfter = BreakAfter;
			return literalText;
		}
		LiteralText literalText2 = new LiteralText();
		literalText2.Text = string.Empty;
		literalText2.BreakAfter = BreakAfter;
		return literalText2;
	}

	protected override MobileControl CreateControlForSimpleView()
	{
		if (string.IsNullOrEmpty(Longitude) || string.IsNullOrEmpty(Latitude))
		{
			return base.CreateControlForSimpleView();
		}
		if (!SPFieldGeolocation.IsBingMapBlockedInCurrentRegion())
		{
			LinkControl.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "GeolocationViewMap");
			LinkControl.NavigateUrl = GetNavigationUrlForBingMaps();
			return LinkControl;
		}
		LiteralText literalText = new LiteralText();
		literalText.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "BingMapBlockedInRegionForMobileView");
		literalText.BreakAfter = BreakAfter;
		return literalText;
	}

	private string GetNavigationUrlForBingMaps()
	{
		string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(List.ParentWeb);
		return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(string.Format(CultureInfo.InvariantCulture, "http://dev.virtualearth.net/REST/v1/Imagery/Map/Road/{0},{1}/15?&pp={0},{1};10;&mapVersion=v1&key={2}", new object[3] { Latitude, Longitude, bingMapsKey }));
	}

	protected override bool NeedLinkRendering()
	{
		return true;
	}

	protected override BaseValidator[] CreateValidators()
	{
		if (Field == null)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		BaseValidator[] array = base.CreateValidators();
		if (array != null)
		{
			arrayList.AddRange(array);
		}
		if (RequiredFieldInitialValueValidatorControl != null)
		{
			arrayList.Add(RequiredFieldInitialValueValidatorControl);
		}
		BaseValidator[] array2 = null;
		if (arrayList.Count > 0)
		{
			array2 = new BaseValidator[arrayList.Count];
		}
		int num = 0;
		foreach (BaseValidator item in arrayList)
		{
			array2[num++] = item;
		}
		return array2;
	}

	private bool ParseDouble(string numberText, out double number)
	{
		number = 0.0;
		SPContext context = SPContext.GetContext(Context);
		IFormatProvider numberFormat = new CultureInfo((int)context.RegionalSettings.LocaleId).NumberFormat;
		try
		{
			double num = double.Parse(numberText, numberFormat);
			number = num;
			return true;
		}
		catch (FormatException innerException)
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberIncorrectFormat"), innerException);
		}
		catch (OverflowException innerException2)
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberFieldValueOverflow"), innerException2);
		}
	}
}
