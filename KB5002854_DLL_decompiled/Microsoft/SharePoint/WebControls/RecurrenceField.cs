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
public class RecurrenceField : BaseFieldControl
{
	private Label m_descriptionLabel;

	private CheckBox m_checkboxControl;

	private RecurrenceDataControl m_recurrenceData;

	private bool m_bInstanceItem;

	private bool m_bExceptionItem;

	private bool m_bDeletedExceptionItem;

	private string m_oldStartDate;

	private string m_oldRecurrenceData;

	private string m_oldAllDayEventFlag;

	private string m_startFieldName;

	private string m_endFieldName;

	private string m_recurDataFieldName;

	private string m_eventTypeFieldName;

	private string m_durationFieldName;

	private string m_timezoneFieldName;

	private string m_uidFieldName;

	private string m_masterSeriesIDFieldName;

	private string m_recurrenceID;

	protected override string DefaultTemplateName => "RecurrenceField";

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode != SPControlMode.Display && m_checkboxControl.Checked)
			{
				return -1;
			}
			return 0;
		}
		set
		{
			if (value != null)
			{
				EnsureChildControls();
				if ((bool)value)
				{
					m_checkboxControl.Checked = true;
				}
				else
				{
					m_checkboxControl.Checked = false;
				}
			}
		}
	}

	public override void UpdateFieldValueInItem()
	{
		EnsureChildControls();
		if (m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display && Page.IsPostBack)
		{
			PostBackProcessHelper(bDeleteInstance: false);
		}
		base.UpdateFieldValueInItem();
	}

	private void PostBackProcessHelper(bool bDeleteInstance)
	{
		ListItem.SetExtraInfo("NewForms", "1", "NewForms#");
		if (m_bInstanceItem)
		{
			ListItem.SetExtraInfo(bDeleteInstance ? "DeletedException:fRecurrence" : "NewModify:fRecurrence", "TRUE", "RecurrencePattern#");
			ListItem.SetExtraInfo("Type:fRecurrence", 5.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			return;
		}
		if (m_bExceptionItem)
		{
			ListItem.SetExtraInfo("Modify:fRecurrence", "TRUE", "RecurrencePattern#");
			ListItem.SetExtraInfo("Type:fRecurrence", 4.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			return;
		}
		ListItem.SetExtraInfo("Type:fRecurrence", 1.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
		ListItem.SetExtraInfo("EndDateRangeType:fRecurrence", m_recurrenceData.EndDateRangeType.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
		if (!string.IsNullOrEmpty(m_oldRecurrenceData))
		{
			ListItem.SetExtraInfo("Old_" + m_recurDataFieldName + ":fRecurrence", m_oldRecurrenceData, "RecurrencePattern#");
		}
		if (!string.IsNullOrEmpty(m_oldStartDate))
		{
			ListItem.SetExtraInfo("oldStartDate:fRecurrence", m_oldStartDate, "RecurrencePattern#");
		}
		if (!string.IsNullOrEmpty(m_oldAllDayEventFlag))
		{
			ListItem.SetExtraInfo("oldAllDayEventFlag:fRecurrence", m_oldAllDayEventFlag, "RecurrencePattern#");
		}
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
			if (item is AllDayEventField)
			{
				object obj = null;
				if (Page.IsPostBack)
				{
					obj = ((AllDayEventField)item).Value;
					if (obj != null)
					{
						m_recurrenceData.AllDayEvent = ((1 == (int)obj) ? true : false);
					}
				}
				if (obj == null)
				{
					obj = ((AllDayEventField)item).ItemFieldValue;
					if (obj != null)
					{
						m_recurrenceData.AllDayEvent = (bool)obj;
					}
				}
				num++;
			}
			else
			{
				if (!(item is DateTimeField))
				{
					continue;
				}
				DateTimeField dateTimeField = (DateTimeField)item;
				if ((dateTimeField.Field.InternalName == m_startFieldName || dateTimeField.Field.InternalName == m_endFieldName) && dateTimeField.ControlMode == base.ControlMode)
				{
					SPField field = dateTimeField.Field;
					if (!m_bInstanceItem && !m_bExceptionItem)
					{
						bool dateOnly = dateTimeField.DateOnly;
						object obj2 = null;
						if (Page.IsPostBack)
						{
							obj2 = dateTimeField.Value;
						}
						if (obj2 == null)
						{
							obj2 = dateTimeField.ItemFieldValue;
						}
						if (obj2 != null && !(obj2 is DateTime))
						{
							throw new ArgumentException();
						}
						if (obj2 != null && m_checkboxControl.Checked)
						{
							if (!(obj2 is DateTime))
							{
								throw new ArgumentException();
							}
							if (field.InternalName == m_startFieldName)
							{
								m_recurrenceData.StartDate = (DateTime)obj2;
							}
							else
							{
								if (!(field.InternalName == m_endFieldName))
								{
									throw new ArgumentException();
								}
								m_recurrenceData.EndDate = (DateTime)obj2;
							}
							num++;
						}
						Control parentControl = SPUtility.GetParentControl(dateTimeField, Type.GetType("Microsoft.SharePoint.WebControls.CompositeField"));
						if (m_checkboxControl.Checked)
						{
							if (dateTimeField.DateOnly)
							{
								if (parentControl != null)
								{
									parentControl.Visible = false;
								}
							}
							else
							{
								dateTimeField.TimeOnly = true;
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
								dateTimeField.TimeOnly = false;
							}
							if (Page.IsPostBack)
							{
								if (dateOnly && obj2 != null)
								{
									object itemFieldValue = dateTimeField.ItemFieldValue;
									if (itemFieldValue != null && itemFieldValue is DateTime dateTime)
									{
										DateTime dateTime2 = (DateTime)obj2;
										obj2 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, dateTime.Hour, dateTime.Minute, 0, 0, new GregorianCalendar());
									}
								}
								dateTimeField.Value = obj2;
							}
						}
					}
					if (m_checkboxControl.Checked && m_recurrenceData.Calendar == SPCalendarType.None && ((SPFieldDateTime)dateTimeField.Field).CalendarType != SPCalendarType.None)
					{
						m_recurrenceData.Calendar = ((SPFieldDateTime)dateTimeField.Field).CalendarType;
					}
				}
				if (num > 2)
				{
					break;
				}
			}
		}
	}

	private void SetRecurrenceFields()
	{
		if (m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display)
		{
			DateTime dateTime = default(DateTime);
			DateTime dateTime2 = default(DateTime);
			DateTime dateTime3 = default(DateTime);
			DateTime dateTime4 = default(DateTime);
			DateTime dateTime5 = default(DateTime);
			bool flag = false;
			bool flag2 = false;
			int num = 0;
			foreach (Control item in base.FieldControlCollection)
			{
				if (!(item is BaseFieldControl baseFieldControl))
				{
					continue;
				}
				if (baseFieldControl is AllDayEventField { Value: var value })
				{
					if (value != null)
					{
						m_recurrenceData.AllDayEvent = ((1 == (int)value) ? true : false);
					}
					num++;
				}
				else if (baseFieldControl is DateTimeField dateTimeField && baseFieldControl.ControlMode == base.ControlMode && (baseFieldControl.Field.InternalName == m_startFieldName || baseFieldControl.Field.InternalName == m_endFieldName))
				{
					if (dateTimeField.Visible)
					{
						dateTimeField.DateOnly = false;
						dateTimeField.TimeOnly = true;
						dateTime5 = (DateTime)dateTimeField.Value;
					}
					else if (ListItem[dateTimeField.Field.InternalName] != null)
					{
						dateTime5 = (DateTime)ListItem[dateTimeField.Field.InternalName];
					}
					else
					{
						dateTime5 = DateTime.UtcNow;
						dateTime5 = base.ItemContext.RegionalSettings.TimeZone.UTCToLocalTime(dateTime5);
					}
					if (dateTimeField.Field.InternalName == m_startFieldName)
					{
						dateTime = m_recurrenceData.StartDate;
						dateTime3 = dateTime5;
						ListItem[m_startFieldName] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime3.Hour, dateTime3.Minute, 0, new GregorianCalendar());
						flag = true;
						base.ItemContext.SetFields.Add(m_startFieldName);
						num++;
					}
					else if (dateTimeField.Field.InternalName == m_endFieldName)
					{
						dateTime4 = dateTime5;
						flag2 = true;
						num++;
					}
					if (num > 2)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				throw new ArgumentException();
			}
			if (m_recurrenceData.EndDateSetByUser)
			{
				dateTime2 = m_recurrenceData.EndDate;
				ListItem[m_endFieldName] = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, flag2 ? dateTime4.Hour : dateTime3.Hour, flag2 ? dateTime4.Minute : dateTime3.Minute, 0, new GregorianCalendar());
			}
			else
			{
				ListItem[m_endFieldName] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, flag2 ? dateTime4.Hour : dateTime3.Hour, flag2 ? dateTime4.Minute : dateTime3.Minute, 0, new GregorianCalendar());
			}
			base.ItemContext.SetFields.Add(m_endFieldName);
			m_recurrenceData.EndDate = (DateTime)ListItem[m_endFieldName];
			string value2 = m_recurrenceData.Value;
			if (string.IsNullOrEmpty(value2))
			{
				ListItem[m_recurDataFieldName] = m_oldRecurrenceData;
			}
			else
			{
				ListItem[m_recurDataFieldName] = value2;
			}
			if (!m_recurrenceData.AllDayEvent)
			{
				ListItem[m_timezoneFieldName] = m_recurrenceData.TimeZoneID;
			}
			if (ListItem[m_uidFieldName] == null)
			{
				ListItem[m_uidFieldName] = Guid.NewGuid();
			}
			else
			{
				ListItem[m_uidFieldName] = ListItem[m_uidFieldName];
			}
		}
		if (base.ControlMode == SPControlMode.New)
		{
			if (!m_checkboxControl.Checked)
			{
				ListItem[m_eventTypeFieldName] = SPRecurrenceEventType.Event_Single;
			}
			else
			{
				ListItem[m_eventTypeFieldName] = SPRecurrenceEventType.Event_Recurring;
			}
			base.ItemContext.SetFields.Add(m_eventTypeFieldName);
		}
		if (base.ControlMode == SPControlMode.Edit && Page.IsPostBack)
		{
			ListItem[m_uidFieldName] = ListItem[m_uidFieldName];
			ListItem[m_durationFieldName] = ListItem[m_durationFieldName];
			ListItem[m_eventTypeFieldName] = ListItem[m_eventTypeFieldName];
			if (!m_checkboxControl.Checked)
			{
				ListItem[m_recurDataFieldName] = null;
				ListItem[m_timezoneFieldName] = null;
			}
		}
	}

	private void SetExceptionsFields(bool bDeleteInstance)
	{
		if ((!m_bInstanceItem && !m_bExceptionItem) || base.ControlMode != SPControlMode.Display || !Page.IsPostBack)
		{
			return;
		}
		PostBackProcessHelper(bDeleteInstance);
		if (!m_bInstanceItem)
		{
			return;
		}
		if (bDeleteInstance)
		{
			foreach (Control item in base.FieldControlCollection)
			{
				BaseFieldControl baseFieldControl = item as BaseFieldControl;
				if (baseFieldControl.Field != null && !baseFieldControl.Field.Hidden && baseFieldControl.Field.Type != SPFieldType.Attachments && !baseFieldControl.Field.ReadOnlyField)
				{
					ListItem[baseFieldControl.Field.InternalName] = ListItem[baseFieldControl.Field.InternalName];
				}
			}
		}
		string value = (string)ListItem[m_recurDataFieldName];
		ListItem[m_recurDataFieldName] = value;
		ListItem[m_uidFieldName] = ListItem[m_uidFieldName];
		ListItem[m_timezoneFieldName] = ListItem[m_timezoneFieldName];
		ListItem["owshiddenversion"] = ListItem["owshiddenversion"];
		string text = (bDeleteInstance ? SPResource.GetString("TitlePrefixForDeletedException") : "");
		text += (string)ListItem["Title"];
		ListItem["Title"] = text;
		ListItem[m_masterSeriesIDFieldName] = SPUtility.GetID(base.RecurrenceID, SPUtility.SPItemIdType.MasterSeriesId);
		_ = ListItem.ID;
		DateTime date = SPUtility.CreateDateTimeFromISO8601DateTimeString(ListItem.RecurrenceID.Substring(ListItem.RecurrenceID.LastIndexOf('.') + 1));
		ListItem[m_recurrenceID] = base.ItemContext.RegionalSettings.TimeZone.UTCToLocalTime(date);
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
		if (base.ControlMode != SPControlMode.Display)
		{
			SetDateTimeFieldProperties();
		}
	}

	private string BuildBlockScript(bool needWarning)
	{
		if (!needWarning)
		{
			return null;
		}
		return "function PreSaveAction() { return confirm(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("DeleteExceptionWarning")) + "\");} ";
	}

	internal void CompleteItemLoad()
	{
		if (Field != null && Page.IsPostBack)
		{
			EnsureChildControls();
			SetRecurrenceFields();
			SetExceptionsFields(bDeleteInstance: false);
			Focus();
		}
	}

	internal void DeleteInstanceItem()
	{
		if (Field != null && Page.IsPostBack)
		{
			EnsureChildControls();
			SetExceptionsFields(bDeleteInstance: true);
		}
	}

	internal void DeleteExceptionItem()
	{
		if (Field != null && Page.IsPostBack)
		{
			EnsureChildControls();
			ListItem[m_eventTypeFieldName] = 3;
			ListItem["Title"] = SPResource.GetString("TitlePrefixForDeletedException") + ListItem["Title"];
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		EnsureChildControls();
		m_checkboxControl.Focus();
	}

	private void GetFieldName(string fldRefType, out string strFldName)
	{
		string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "ID", fldRefType);
		if (fieldRefAttrValueByType == null || fieldRefAttrValueByType.Length == 0 || base.List == null)
		{
			strFldName = SPGlobal.GetFieldRefAttrValueByType(Field.Node, "Name", fldRefType);
		}
		else
		{
			strFldName = base.List.Fields[new Guid(fieldRefAttrValueByType)].InternalName;
		}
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
		if (ListItem != null)
		{
			m_bInstanceItem = ListItem.IsInstanceId;
			m_bExceptionItem = ListItem.IsExceptionId;
			m_bDeletedExceptionItem = ListItem.IsDeletedExceptionId;
		}
		GetFieldName("StartDate", out m_startFieldName);
		GetFieldName("EndDate", out m_endFieldName);
		GetFieldName("RecurData", out m_recurDataFieldName);
		GetFieldName("EventType", out m_eventTypeFieldName);
		GetFieldName("Duration", out m_durationFieldName);
		GetFieldName("TimeZone", out m_timezoneFieldName);
		GetFieldName("UID", out m_uidFieldName);
		GetFieldName("MasterSeriesItemID", out m_masterSeriesIDFieldName);
		GetFieldName("RecurrenceId", out m_recurrenceID);
		if (base.ControlMode != SPControlMode.Display)
		{
			object obj = ListItem[m_startFieldName];
			if (obj != null)
			{
				m_oldStartDate = SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)obj);
			}
			m_oldRecurrenceData = (string)ListItem[m_recurDataFieldName];
			object value = ListItem.GetValue("fAllDayEvent", bThrowException: false);
			if (value != null)
			{
				m_oldAllDayEventFlag = value.ToString();
			}
			base.CreateChildControls();
			base.ItemContext.FormContext.NeedCompleteRecurrence = true;
			if (base.ControlMode == SPControlMode.Edit && (m_bInstanceItem || m_bExceptionItem || m_bDeletedExceptionItem))
			{
				base.ControlMode = SPControlMode.Display;
			}
			m_descriptionLabel = (Label)TemplateContainer.FindControl("RecurrenceFieldDescription");
			if (m_descriptionLabel == null)
			{
				throw new ArgumentException("Corrupted RecurrenceField template.");
			}
			m_descriptionLabel.Visible = m_bInstanceItem || m_bExceptionItem;
			m_checkboxControl = (CheckBox)TemplateContainer.FindControl("RecurrenceField");
			if (m_checkboxControl == null)
			{
				throw new ArgumentException("Corrupted RecurrenceField template.");
			}
			m_checkboxControl.ToolTip = field.Title;
			m_checkboxControl.TabIndex = TabIndex;
			m_checkboxControl.Visible = !m_bInstanceItem && !m_bExceptionItem;
			m_recurrenceData = (RecurrenceDataControl)TemplateContainer.FindControl("RecurrenceDataField");
			m_recurrenceData.Visible = false;
			m_recurrenceData.ItemContext = base.ItemContext;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (base.ControlMode == SPControlMode.Display)
		{
			return;
		}
		if (m_checkboxControl.Visible && m_checkboxControl.Checked && base.ControlMode == SPControlMode.Edit)
		{
			m_recurrenceData.Visible = true;
			m_recurrenceData.Value = (string)ListItem[m_recurDataFieldName];
			if (!string.IsNullOrEmpty(m_timezoneFieldName))
			{
				object obj = ListItem[m_timezoneFieldName];
				if (obj != null)
				{
					m_recurrenceData.TimeZoneID = (int)obj;
				}
			}
		}
		if (m_checkboxControl.Visible && m_checkboxControl.Checked)
		{
			m_recurrenceData.Visible = true;
		}
		else
		{
			m_recurrenceData.Visible = false;
		}
		string script = BuildBlockScript((base.ControlMode == SPControlMode.Edit && !string.IsNullOrEmpty(m_oldRecurrenceData)) || (!m_checkboxControl.Checked && !string.IsNullOrEmpty(m_oldRecurrenceData)));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RecurrenceField), "RecurrenceFieldScriptBlock_wssv3", script);
		if (Page.IsPostBack)
		{
			string text = Page.Request.Params.Get("__EVENTTARGET");
			if (!string.IsNullOrEmpty(text))
			{
				Page.FindControl(text)?.Focus();
			}
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			if (base.IsValid && m_checkboxControl.Visible && m_checkboxControl.Checked)
			{
				base.IsValid = m_recurrenceData.IsValid;
				base.ErrorMessage = m_recurrenceData.ErrorMessage;
			}
		}
	}
}
