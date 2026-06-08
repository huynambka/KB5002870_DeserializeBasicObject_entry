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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GeolocationFieldControl : BaseFieldControl
{
	protected TextBox m_latitudeBox;

	protected TextBox m_longitudeBox;

	protected Label m_longitudeLabel;

	protected Label m_latitudeLabel;

	private string m_cssClass;

	internal virtual double? Latitude
	{
		get
		{
			EnsureChildControls();
			double number;
			if (base.ControlMode == SPControlMode.Display)
			{
				object itemFieldValue = ItemFieldValue;
				if (itemFieldValue == null)
				{
					return null;
				}
				if (itemFieldValue is SPFieldGeolocationValue)
				{
					return ((SPFieldGeolocationValue)ItemFieldValue).Latitude;
				}
			}
			else if (m_latitudeBox != null && !string.IsNullOrEmpty(m_latitudeBox.Text.Trim()) && ParseDouble(m_latitudeBox.Text.Trim(), out number))
			{
				return number;
			}
			return null;
		}
		set
		{
			EnsureChildControls();
			if (!value.HasValue)
			{
				return;
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				if (m_latitudeBox != null)
				{
					m_latitudeBox.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
				}
			}
			else if (m_latitudeLabel != null)
			{
				m_latitudeLabel.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
			}
		}
	}

	internal virtual double? Longitude
	{
		get
		{
			EnsureChildControls();
			double number;
			if (base.ControlMode == SPControlMode.Display)
			{
				object itemFieldValue = ItemFieldValue;
				if (itemFieldValue == null)
				{
					return null;
				}
				if (itemFieldValue is SPFieldGeolocationValue)
				{
					return ((SPFieldGeolocationValue)ItemFieldValue).Longitude;
				}
			}
			else if (m_longitudeBox != null && !string.IsNullOrEmpty(m_longitudeBox.Text.Trim()) && ParseDouble(m_longitudeBox.Text.Trim(), out number))
			{
				return number;
			}
			return null;
		}
		set
		{
			EnsureChildControls();
			if (!value.HasValue)
			{
				return;
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				if (m_longitudeBox != null)
				{
					m_longitudeBox.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
				}
			}
			else if (m_longitudeLabel != null)
			{
				m_longitudeLabel.Text = value.Value.ToString(Thread.CurrentThread.CurrentCulture);
			}
		}
	}

	public override string CssClass
	{
		get
		{
			if (m_cssClass == null)
			{
				if (DisplaySize > 0 || base.IsInInlineEditMode)
				{
					m_cssClass = "ms-input";
				}
				else
				{
					m_cssClass = "ms-long";
				}
			}
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	protected override string DefaultTemplateName => "GeolocationField";

	public override string DisplayTemplateName => "GeolocationFieldDisplay";

	public override object Value
	{
		get
		{
			if (Latitude.HasValue && Longitude.HasValue)
			{
				SPFieldGeolocationValue sPFieldGeolocationValue = new SPFieldGeolocationValue();
				sPFieldGeolocationValue.Latitude = Latitude.Value;
				sPFieldGeolocationValue.Longitude = Longitude.Value;
				return sPFieldGeolocationValue;
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			SPFieldGeolocationValue sPFieldGeolocationValue = value as SPFieldGeolocationValue;
			if (sPFieldGeolocationValue == null)
			{
				string fieldValue = value as string;
				sPFieldGeolocationValue = new SPFieldGeolocationValue(fieldValue);
				if (sPFieldGeolocationValue == null)
				{
					throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt"));
				}
			}
			Longitude = sPFieldGeolocationValue.Longitude;
			Latitude = sPFieldGeolocationValue.Latitude;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (base.ControlMode != SPControlMode.Display && m_longitudeBox != null)
			{
				m_longitudeBox.Focus();
			}
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldGeolocation sPFieldGeolocation = (SPFieldGeolocation)Field;
		if (sPFieldGeolocation == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode == SPControlMode.Display)
		{
			m_longitudeLabel = (Label)TemplateContainer.FindControl("GeolocationFieldLongitudeDisplay");
			m_latitudeLabel = (Label)TemplateContainer.FindControl("GeolocationFieldLatitudeDisplay");
			if (m_longitudeLabel == null || m_latitudeLabel == null)
			{
				throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidControlTemplate", "GeolocationFieldDisplay"));
			}
			Value = ItemFieldValue;
			return;
		}
		m_longitudeBox = (TextBox)TemplateContainer.FindControl("GeolocationFieldLongitude");
		m_latitudeBox = (TextBox)TemplateContainer.FindControl("GeolocationFieldLatitude");
		if (m_longitudeBox == null || m_latitudeBox == null)
		{
			throw new ArgumentException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidControlTemplate", "GeolocationField"));
		}
		m_latitudeBox.TabIndex = TabIndex;
		m_longitudeBox.TabIndex = TabIndex;
		m_longitudeBox.CssClass = CssClass;
		m_latitudeBox.CssClass = CssClass;
		if (string.IsNullOrEmpty(m_longitudeBox.ToolTip))
		{
			m_longitudeBox.ToolTip = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "URLFieldDescriptionToolTip");
		}
		if (string.IsNullOrEmpty(m_latitudeBox.ToolTip))
		{
			m_latitudeBox.ToolTip = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "URLFieldDescriptionToolTip");
		}
		if (DisplaySize > 0)
		{
			string value = Convert.ToString(DisplaySize, CultureInfo.InvariantCulture);
			m_longitudeBox.Attributes["Size"] = value;
			m_latitudeBox.Attributes["Size"] = value;
		}
		if (!string.IsNullOrEmpty(Field.IMEMode))
		{
			m_longitudeBox.Style.Add("ime-mode", Field.IMEMode);
			m_latitudeBox.Style.Add("ime-mode", Field.IMEMode);
		}
		if (Field.Required)
		{
			RequiredFieldValidator child = CreateRequiredFieldValidator(m_latitudeBox);
			TemplateContainer.Controls.Add(child);
			RequiredFieldValidator child2 = CreateRequiredFieldValidator(m_longitudeBox);
			TemplateContainer.Controls.Add(child2);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			SPFieldGeolocation sPFieldGeolocation = (SPFieldGeolocation)Field;
			if (sPFieldGeolocation != null)
			{
				ValidateInputValues();
			}
		}
	}

	private RequiredFieldValidator CreateRequiredFieldValidator(Control control)
	{
		RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
		requiredFieldValidator.ControlToValidate = control.ID;
		requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
		requiredFieldValidator.ForeColor = Color.Empty;
		requiredFieldValidator.CssClass = "ms-formvalidation";
		string valueToEncode = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "MissingRequiredField");
		requiredFieldValidator.ErrorMessage = "<span role=\"alert\" >" + SPHttpUtility.HtmlEncode(valueToEncode) + "</span><br/>";
		requiredFieldValidator.SetFocusOnError = true;
		requiredFieldValidator.EnableClientScript = false;
		return requiredFieldValidator;
	}

	private void ValidateInputValues()
	{
		if (((Latitude.HasValue && !Longitude.HasValue) || (!Latitude.HasValue && Longitude.HasValue)) && base.IsValid && !Field.Required)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "GeolocationAllValues");
		}
	}

	private bool ParseDouble(string numberText, out double number)
	{
		number = 0.0;
		try
		{
			double num = double.Parse(numberText, Thread.CurrentThread.CurrentCulture);
			number = num;
			return true;
		}
		catch (FormatException)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberIncorrectFormat");
			return false;
		}
		catch (OverflowException)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString(Thread.CurrentThread.CurrentCulture, "NumberFieldValueOverflow");
			return false;
		}
	}
}
