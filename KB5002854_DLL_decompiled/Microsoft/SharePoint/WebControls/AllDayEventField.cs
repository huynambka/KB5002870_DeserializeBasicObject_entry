using System;
using System.Globalization;
using System.Security.Permissions;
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
public class AllDayEventField : BaseFieldControl
{
	private Label m_descriptionLabel;

	private CheckBox m_checkboxControl;

	private string m_startFieldName;

	private string m_endFieldName;

	private string m_timezoneFieldName;

	protected override string DefaultTemplateName => "AllDayEventField";

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode != SPControlMode.Display && m_checkboxControl.Checked)
			{
				return 1;
			}
			return 0;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			EnsureChildControls();
			bool flag = (bool)value;
			if (!Page.IsPostBack && base.ControlMode == SPControlMode.New && base.List != null && base.List.BaseTemplate == SPListTemplateType.Events)
			{
				bool? flag2 = SPRequestParameterUtility.TryGetValue<bool?>(Context.Request, "CalendarAllday");
				if (flag2.HasValue)
				{
					flag = flag2.Value;
				}
			}
			m_checkboxControl.Checked = flag;
		}
	}

	public override void UpdateFieldValueInItem()
	{
		EnsureChildControls();
		if (m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display && Page.IsPostBack)
		{
			PostBackProcessHelper();
		}
		base.UpdateFieldValueInItem();
	}

	private void PostBackProcessHelper()
	{
	}

	private void SetDateTimeFieldProperties()
	{
		if (base.ControlMode == SPControlMode.Display)
		{
			return;
		}
		int num = 0;
		foreach (Control item in base.FieldControlCollection)
		{
			if (base.ControlMode == SPControlMode.Edit && item is CrossProjectLinkField)
			{
				CrossProjectLinkField crossProjectLinkField = (CrossProjectLinkField)item;
				string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(crossProjectLinkField.Field.Node, "Name", "LinkURL");
				m_checkboxControl.Enabled = !(bool)crossProjectLinkField.Value || ListItem.GetValue(fieldRefAttrValueByType, bThrowException: false) == null;
				num++;
			}
			else
			{
				if (!(item is DateTimeField))
				{
					continue;
				}
				DateTimeField dateTimeField = (DateTimeField)item;
				if ((dateTimeField.Field.InternalName == m_startFieldName || dateTimeField.Field.Id == SPBuiltInFieldId.StartDate || dateTimeField.Field.InternalName == m_endFieldName || dateTimeField.Field.Id == SPBuiltInFieldId.EndDate) && dateTimeField.ControlMode == base.ControlMode)
				{
					bool timeOnly = dateTimeField.TimeOnly;
					object obj = null;
					if (Page.IsPostBack)
					{
						obj = dateTimeField.Value;
					}
					if (obj == null)
					{
						obj = dateTimeField.ItemFieldValue;
					}
					if (obj != null && !(obj is DateTime))
					{
						throw new ArgumentException();
					}
					Control parentControl = SPUtility.GetParentControl(dateTimeField, Type.GetType("Microsoft.SharePoint.WebControls.CompositeField"));
					if (m_checkboxControl.Checked)
					{
						if (dateTimeField.TimeOnly)
						{
							if (parentControl != null)
							{
								parentControl.Visible = false;
							}
						}
						else
						{
							dateTimeField.DateOnly = true;
						}
					}
					else
					{
						if (parentControl != null && !parentControl.Visible)
						{
							parentControl.Visible = true;
						}
						else
						{
							dateTimeField.DateOnly = false;
						}
						if (Page.IsPostBack)
						{
							if (timeOnly && obj != null)
							{
								object itemFieldValue = dateTimeField.ItemFieldValue;
								if (itemFieldValue != null && itemFieldValue is DateTime dateTime)
								{
									DateTime dateTime2 = (DateTime)obj;
									obj = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime2.Hour, dateTime2.Minute, 0, 0, new GregorianCalendar());
								}
							}
							dateTimeField.Value = ((obj == null) ? dateTimeField.ItemFieldValue : obj);
						}
					}
					num++;
				}
				if (num > 2)
				{
					break;
				}
			}
		}
	}

	private void SetStartEndTimeFields()
	{
		if (!m_checkboxControl.Checked || base.ControlMode == SPControlMode.Display)
		{
			return;
		}
		BaseFieldControl baseFieldControl = null;
		int num = 0;
		int hour = 0;
		int minute = 0;
		int second = 0;
		foreach (Control item in base.FieldControlCollection)
		{
			if (!(item is BaseFieldControl))
			{
				continue;
			}
			baseFieldControl = (BaseFieldControl)item;
			if (baseFieldControl is DateTimeField dateTimeField && baseFieldControl.ControlMode == base.ControlMode && (baseFieldControl.Field.InternalName == m_startFieldName || baseFieldControl.Field.InternalName == m_endFieldName))
			{
				DateTime dateTime;
				if (dateTimeField.Visible)
				{
					dateTime = (DateTime)dateTimeField.Value;
				}
				else if (ListItem[dateTimeField.Field.InternalName] != null)
				{
					dateTime = (DateTime)ListItem[dateTimeField.Field.InternalName];
				}
				else
				{
					dateTime = DateTime.UtcNow;
					dateTime = Web.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
				}
				if (dateTimeField.Field.InternalName == m_endFieldName)
				{
					hour = 23;
					minute = 59;
				}
				ListItem[dateTimeField.Field.InternalName] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, hour, minute, second, new GregorianCalendar());
				num++;
				if (num > 1)
				{
					break;
				}
			}
		}
		ListItem[m_timezoneFieldName] = 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.RegisterRequiresControlState(this);
		Page.LoadComplete += OnLoadComplete;
	}

	protected virtual void OnLoadComplete(object sender, EventArgs e)
	{
		if (Field != null && base.ControlMode != SPControlMode.Display)
		{
			SetDateTimeFieldProperties();
		}
	}

	internal void CompleteItemLoad()
	{
		if (Field != null && Page.IsPostBack)
		{
			EnsureChildControls();
			SetStartEndTimeFields();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		EnsureChildControls();
		m_checkboxControl.Focus();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		SPField field = Field;
		if (field == null)
		{
			return;
		}
		m_startFieldName = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "StartDate");
		m_endFieldName = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "EndDate");
		m_timezoneFieldName = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", "TimeZone");
		if (base.ControlMode != SPControlMode.Display)
		{
			base.CreateChildControls();
			base.ItemContext.FormContext.NeedCompleteRecurrence = true;
			m_descriptionLabel = (Label)TemplateContainer.FindControl("AllDayEventFieldDescription");
			if (m_descriptionLabel == null)
			{
				throw new ArgumentException("Corrupted AllDayEventField template.");
			}
			m_checkboxControl = (CheckBox)TemplateContainer.FindControl("AllDayEventField");
			if (m_checkboxControl == null)
			{
				throw new ArgumentException("Corrupted AllDayEventField template.");
			}
			m_checkboxControl.ToolTip = field.Title;
			m_checkboxControl.Visible = true;
			m_checkboxControl.TabIndex = TabIndex;
		}
	}
}
