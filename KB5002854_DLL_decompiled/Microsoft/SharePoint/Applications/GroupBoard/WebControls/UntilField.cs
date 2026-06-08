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
public class UntilField : DateTimeField
{
	private CheckBox m_until;

	private DateTimeControl m_dateTimeControl;

	protected override string DefaultTemplateName => "GroupBoardUntilField";

	public override object Value
	{
		get
		{
			EnsureChildControls();
			SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
			if (!m_until.Checked || m_dateTimeControl.IsDateEmpty)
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
				m_until.Checked = true;
			}
			else
			{
				selectedDate = DateTime.UtcNow;
				m_until.Checked = false;
			}
			m_dateTimeControl.SelectedDate = selectedDate;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (m_until != null && !m_until.Checked)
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
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), "page_ready_until_field"))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "page_ready_until_field", GroupBoardUtility.GetPageReadyScript("SPUntil", m_until.ClientID));
			}
			if (!m_until.Checked)
			{
				m_dateTimeControl.Enabled = false;
				DateTime utcNow = DateTime.UtcNow;
				DateTime selectedDate = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute - utcNow.Minute % 5, 0).AddMinutes(30.0);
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
			m_until = (CheckBox)TemplateContainer.FindControl("chkUntil");
			if (m_until == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "chkUntil"));
			}
			m_until.Attributes["onclick"] = "Whereabouts_ToggleDateTimeControl('SPUntil','" + m_until.ClientID + "');";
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
		if (m_until.Checked)
		{
			if (m_dateTimeControl.IsDateEmpty && m_dateTimeControl.SelectedDate != DateTime.MaxValue)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("WAUntilFieldValidateErrorMessage");
				return;
			}
			object obj = null;
			foreach (Control item in base.ItemContext.FormContext.FieldControlCollection)
			{
				if (item is DateTimeField dateTimeField && dateTimeField.Field.InternalName == "From")
				{
					obj = dateTimeField.Value;
					break;
				}
			}
			if (obj != null && Value != null)
			{
				DateTime dateTime = (DateTime)obj;
				DateTime dateTime2 = (DateTime)Value;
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
