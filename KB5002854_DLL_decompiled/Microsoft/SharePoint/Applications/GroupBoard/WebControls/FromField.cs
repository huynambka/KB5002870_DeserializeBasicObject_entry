using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FromField : DateTimeField
{
	private CheckBox m_from;

	private DateTimeControl m_dateTimeControl;

	protected override string DefaultTemplateName => "GroupBoardFromField";

	public override object Value
	{
		get
		{
			EnsureChildControls();
			SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
			if (!m_from.Checked || m_dateTimeControl.IsDateEmpty)
			{
				return null;
			}
			if (m_dateTimeControl.SelectedDate == DateTime.MaxValue)
			{
				return null;
			}
			DateTime selectedDate = m_dateTimeControl.SelectedDate;
			return timeZone.UTCToLocalTime(selectedDate);
		}
		set
		{
			EnsureChildControls();
			SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
			DateTime selectedDate;
			if (value != null)
			{
				selectedDate = timeZone.LocalTimeToUTC((DateTime)value);
				m_from.Checked = true;
			}
			else
			{
				selectedDate = DateTime.UtcNow;
				m_from.Checked = false;
			}
			m_dateTimeControl.SelectedDate = selectedDate;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (m_from != null && !m_from.Checked)
		{
			Page.Validators.Remove(m_dateTimeControl);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.ControlMode != SPControlMode.Display)
		{
			GroupBoardUtility.RegisterGroupBoardScript(Web, Page);
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), "page_ready_from_field"))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "page_ready_from_field", GroupBoardUtility.GetPageReadyScript("SPFrom", m_from.ClientID));
			}
			if (!m_from.Checked)
			{
				m_dateTimeControl.Enabled = false;
				DateTime utcNow = DateTime.UtcNow;
				DateTime selectedDate = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute - utcNow.Minute % 5, 0);
				m_dateTimeControl.SelectedDate = selectedDate;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldDateTime sPFieldDateTime = (SPFieldDateTime)Field;
		if (sPFieldDateTime == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display)
		{
			m_from = (CheckBox)TemplateContainer.FindControl("chkFrom");
			if (m_from == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "chkFrom"));
			}
			m_from.Attributes["onclick"] = "Whereabouts_ToggleDateTimeControl('SPFrom','" + m_from.ClientID + "');";
			m_dateTimeControl = (DateTimeControl)TemplateContainer.FindControl("DateTimeField");
			if (m_dateTimeControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "DateTimeField"));
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid)
		{
			return;
		}
		if (m_from.Checked)
		{
			if (m_dateTimeControl.IsDateEmpty && m_dateTimeControl.SelectedDate != DateTime.MaxValue)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("WAFromFieldValidateErrorMessage");
				return;
			}
			object obj = null;
			foreach (Control item in base.ItemContext.FormContext.FieldControlCollection)
			{
				if (item is DateTimeField dateTimeField && dateTimeField.Field.InternalName == "Until")
				{
					obj = dateTimeField.Value;
					break;
				}
			}
			if (obj != null && Value != null)
			{
				DateTime dateTime = (DateTime)Value;
				DateTime dateTime2 = (DateTime)obj;
				if (dateTime > dateTime2)
				{
					base.IsValid = false;
					base.ErrorMessage = SPResource.GetString("WAFromUntilFieldValidateErrorMessage");
					return;
				}
			}
		}
		base.Validate();
	}
}
