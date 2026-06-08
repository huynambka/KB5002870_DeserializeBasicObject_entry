using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002329 RID: 9001
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RecurrenceField : BaseFieldControl
	{
		// Token: 0x17006956 RID: 26966
		// (get) Token: 0x06016155 RID: 90453 RVA: 0x0087024E File Offset: 0x0086E44E
		protected override string DefaultTemplateName
		{
			get
			{
				return "RecurrenceField";
			}
		}

		// Token: 0x17006957 RID: 26967
		// (get) Token: 0x06016156 RID: 90454 RVA: 0x00870255 File Offset: 0x0086E455
		// (set) Token: 0x06016157 RID: 90455 RVA: 0x00870280 File Offset: 0x0086E480
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode != SPControlMode.Display && this.m_checkboxControl.Checked)
				{
					return -1;
				}
				return 0;
			}
			set
			{
				if (value != null)
				{
					this.EnsureChildControls();
					if ((bool)value)
					{
						this.m_checkboxControl.Checked = true;
						return;
					}
					this.m_checkboxControl.Checked = false;
				}
			}
		}

		// Token: 0x06016158 RID: 90456 RVA: 0x008702AC File Offset: 0x0086E4AC
		public override void UpdateFieldValueInItem()
		{
			this.EnsureChildControls();
			if (this.m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display && this.Page.IsPostBack)
			{
				this.PostBackProcessHelper(false);
			}
			base.UpdateFieldValueInItem();
		}

		// Token: 0x06016159 RID: 90457 RVA: 0x008702E4 File Offset: 0x0086E4E4
		private void PostBackProcessHelper(bool bDeleteInstance)
		{
			this.ListItem.SetExtraInfo("NewForms", "1", "NewForms#");
			if (this.m_bInstanceItem)
			{
				this.ListItem.SetExtraInfo(bDeleteInstance ? "DeletedException:fRecurrence" : "NewModify:fRecurrence", "TRUE", "RecurrencePattern#");
				this.ListItem.SetExtraInfo("Type:fRecurrence", 5.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
				return;
			}
			if (this.m_bExceptionItem)
			{
				this.ListItem.SetExtraInfo("Modify:fRecurrence", "TRUE", "RecurrencePattern#");
				this.ListItem.SetExtraInfo("Type:fRecurrence", 4.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
				return;
			}
			this.ListItem.SetExtraInfo("Type:fRecurrence", 1.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			this.ListItem.SetExtraInfo("EndDateRangeType:fRecurrence", this.m_recurrenceData.EndDateRangeType.ToString(CultureInfo.InvariantCulture), "RecurrencePattern#");
			if (!string.IsNullOrEmpty(this.m_oldRecurrenceData))
			{
				this.ListItem.SetExtraInfo("Old_" + this.m_recurDataFieldName + ":fRecurrence", this.m_oldRecurrenceData, "RecurrencePattern#");
			}
			if (!string.IsNullOrEmpty(this.m_oldStartDate))
			{
				this.ListItem.SetExtraInfo("oldStartDate:fRecurrence", this.m_oldStartDate, "RecurrencePattern#");
			}
			if (!string.IsNullOrEmpty(this.m_oldAllDayEventFlag))
			{
				this.ListItem.SetExtraInfo("oldAllDayEventFlag:fRecurrence", this.m_oldAllDayEventFlag, "RecurrencePattern#");
			}
		}

		// Token: 0x0601615A RID: 90458 RVA: 0x0087047C File Offset: 0x0086E67C
		private void SetDateTimeFieldProperties()
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			int num = 0;
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (control is AllDayEventField)
				{
					object obj2 = null;
					if (this.Page.IsPostBack)
					{
						obj2 = ((AllDayEventField)control).Value;
						if (obj2 != null)
						{
							this.m_recurrenceData.AllDayEvent = 1 == (int)obj2;
						}
					}
					if (obj2 == null)
					{
						obj2 = ((AllDayEventField)control).ItemFieldValue;
						if (obj2 != null)
						{
							this.m_recurrenceData.AllDayEvent = (bool)obj2;
						}
					}
					num++;
				}
				else if (control is DateTimeField)
				{
					DateTimeField dateTimeField = (DateTimeField)control;
					if ((dateTimeField.Field.InternalName == this.m_startFieldName || dateTimeField.Field.InternalName == this.m_endFieldName) && dateTimeField.ControlMode == base.ControlMode)
					{
						SPField field = dateTimeField.Field;
						if (!this.m_bInstanceItem && !this.m_bExceptionItem)
						{
							bool dateOnly = dateTimeField.DateOnly;
							object obj3 = null;
							if (this.Page.IsPostBack)
							{
								obj3 = dateTimeField.Value;
							}
							if (obj3 == null)
							{
								obj3 = dateTimeField.ItemFieldValue;
							}
							if (obj3 != null && !(obj3 is DateTime))
							{
								throw new ArgumentException();
							}
							if (obj3 != null && this.m_checkboxControl.Checked)
							{
								if (!(obj3 is DateTime))
								{
									throw new ArgumentException();
								}
								if (field.InternalName == this.m_startFieldName)
								{
									this.m_recurrenceData.StartDate = (DateTime)obj3;
								}
								else
								{
									if (!(field.InternalName == this.m_endFieldName))
									{
										throw new ArgumentException();
									}
									this.m_recurrenceData.EndDate = (DateTime)obj3;
								}
								num++;
							}
							Control parentControl = SPUtility.GetParentControl(dateTimeField, Type.GetType("Microsoft.SharePoint.WebControls.CompositeField"));
							if (this.m_checkboxControl.Checked)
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
								if (this.Page.IsPostBack)
								{
									if (dateOnly && obj3 != null)
									{
										object itemFieldValue = dateTimeField.ItemFieldValue;
										if (itemFieldValue != null && itemFieldValue is DateTime)
										{
											DateTime dateTime = (DateTime)itemFieldValue;
											DateTime dateTime2 = (DateTime)obj3;
											obj3 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, dateTime.Hour, dateTime.Minute, 0, 0, new GregorianCalendar());
										}
									}
									dateTimeField.Value = obj3;
								}
							}
						}
						if (this.m_checkboxControl.Checked && this.m_recurrenceData.Calendar == SPCalendarType.None && ((SPFieldDateTime)dateTimeField.Field).CalendarType != SPCalendarType.None)
						{
							this.m_recurrenceData.Calendar = ((SPFieldDateTime)dateTimeField.Field).CalendarType;
						}
					}
					if (num > 2)
					{
						break;
					}
				}
			}
		}

		// Token: 0x0601615B RID: 90459 RVA: 0x008707B8 File Offset: 0x0086E9B8
		private void SetRecurrenceFields()
		{
			if (this.m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display)
			{
				DateTime dateTime = default(DateTime);
				DateTime dateTime2 = default(DateTime);
				DateTime dateTime3 = default(DateTime);
				DateTime dateTime4 = default(DateTime);
				DateTime dateTime5 = default(DateTime);
				bool flag = false;
				bool flag2 = false;
				int num = 0;
				foreach (object obj in base.FieldControlCollection)
				{
					Control control = (Control)obj;
					BaseFieldControl baseFieldControl = control as BaseFieldControl;
					if (baseFieldControl != null)
					{
						AllDayEventField allDayEventField = baseFieldControl as AllDayEventField;
						if (allDayEventField != null)
						{
							object value = allDayEventField.Value;
							if (value != null)
							{
								this.m_recurrenceData.AllDayEvent = 1 == (int)value;
							}
							num++;
						}
						else
						{
							DateTimeField dateTimeField = baseFieldControl as DateTimeField;
							if (dateTimeField != null && baseFieldControl.ControlMode == base.ControlMode && (baseFieldControl.Field.InternalName == this.m_startFieldName || baseFieldControl.Field.InternalName == this.m_endFieldName))
							{
								if (dateTimeField.Visible)
								{
									dateTimeField.DateOnly = false;
									dateTimeField.TimeOnly = true;
									dateTime5 = (DateTime)dateTimeField.Value;
								}
								else if (this.ListItem[dateTimeField.Field.InternalName] != null)
								{
									dateTime5 = (DateTime)this.ListItem[dateTimeField.Field.InternalName];
								}
								else
								{
									dateTime5 = DateTime.UtcNow;
									dateTime5 = base.ItemContext.RegionalSettings.TimeZone.UTCToLocalTime(dateTime5);
								}
								if (dateTimeField.Field.InternalName == this.m_startFieldName)
								{
									dateTime = this.m_recurrenceData.StartDate;
									dateTime3 = dateTime5;
									this.ListItem[this.m_startFieldName] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime3.Hour, dateTime3.Minute, 0, new GregorianCalendar());
									flag = true;
									base.ItemContext.SetFields.Add(this.m_startFieldName);
									num++;
								}
								else if (dateTimeField.Field.InternalName == this.m_endFieldName)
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
					}
				}
				if (!flag)
				{
					throw new ArgumentException();
				}
				if (this.m_recurrenceData.EndDateSetByUser)
				{
					dateTime2 = this.m_recurrenceData.EndDate;
					this.ListItem[this.m_endFieldName] = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, flag2 ? dateTime4.Hour : dateTime3.Hour, flag2 ? dateTime4.Minute : dateTime3.Minute, 0, new GregorianCalendar());
				}
				else
				{
					this.ListItem[this.m_endFieldName] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, flag2 ? dateTime4.Hour : dateTime3.Hour, flag2 ? dateTime4.Minute : dateTime3.Minute, 0, new GregorianCalendar());
				}
				base.ItemContext.SetFields.Add(this.m_endFieldName);
				this.m_recurrenceData.EndDate = (DateTime)this.ListItem[this.m_endFieldName];
				string value2 = this.m_recurrenceData.Value;
				if (string.IsNullOrEmpty(value2))
				{
					this.ListItem[this.m_recurDataFieldName] = this.m_oldRecurrenceData;
				}
				else
				{
					this.ListItem[this.m_recurDataFieldName] = value2;
				}
				if (!this.m_recurrenceData.AllDayEvent)
				{
					this.ListItem[this.m_timezoneFieldName] = this.m_recurrenceData.TimeZoneID;
				}
				if (this.ListItem[this.m_uidFieldName] == null)
				{
					this.ListItem[this.m_uidFieldName] = Guid.NewGuid();
				}
				else
				{
					this.ListItem[this.m_uidFieldName] = this.ListItem[this.m_uidFieldName];
				}
			}
			if (base.ControlMode == SPControlMode.New)
			{
				if (!this.m_checkboxControl.Checked)
				{
					this.ListItem[this.m_eventTypeFieldName] = SPRecurrenceEventType.Event_Single;
				}
				else
				{
					this.ListItem[this.m_eventTypeFieldName] = SPRecurrenceEventType.Event_Recurring;
				}
				base.ItemContext.SetFields.Add(this.m_eventTypeFieldName);
			}
			if (base.ControlMode == SPControlMode.Edit && this.Page.IsPostBack)
			{
				this.ListItem[this.m_uidFieldName] = this.ListItem[this.m_uidFieldName];
				this.ListItem[this.m_durationFieldName] = this.ListItem[this.m_durationFieldName];
				this.ListItem[this.m_eventTypeFieldName] = this.ListItem[this.m_eventTypeFieldName];
				if (!this.m_checkboxControl.Checked)
				{
					this.ListItem[this.m_recurDataFieldName] = null;
					this.ListItem[this.m_timezoneFieldName] = null;
				}
			}
		}

		// Token: 0x0601615C RID: 90460 RVA: 0x00870D3C File Offset: 0x0086EF3C
		private void SetExceptionsFields(bool bDeleteInstance)
		{
			if ((this.m_bInstanceItem || this.m_bExceptionItem) && base.ControlMode == SPControlMode.Display && this.Page.IsPostBack)
			{
				this.PostBackProcessHelper(bDeleteInstance);
				if (this.m_bInstanceItem)
				{
					if (bDeleteInstance)
					{
						foreach (object obj in base.FieldControlCollection)
						{
							Control control = (Control)obj;
							BaseFieldControl baseFieldControl = control as BaseFieldControl;
							if (baseFieldControl.Field != null && !baseFieldControl.Field.Hidden && baseFieldControl.Field.Type != SPFieldType.Attachments && !baseFieldControl.Field.ReadOnlyField)
							{
								this.ListItem[baseFieldControl.Field.InternalName] = this.ListItem[baseFieldControl.Field.InternalName];
							}
						}
					}
					string text = (string)this.ListItem[this.m_recurDataFieldName];
					this.ListItem[this.m_recurDataFieldName] = text;
					this.ListItem[this.m_uidFieldName] = this.ListItem[this.m_uidFieldName];
					this.ListItem[this.m_timezoneFieldName] = this.ListItem[this.m_timezoneFieldName];
					this.ListItem["owshiddenversion"] = this.ListItem["owshiddenversion"];
					string text2 = (bDeleteInstance ? SPResource.GetString("TitlePrefixForDeletedException", new object[0]) : "");
					text2 += (string)this.ListItem["Title"];
					this.ListItem["Title"] = text2;
					this.ListItem[this.m_masterSeriesIDFieldName] = SPUtility.GetID(base.RecurrenceID, SPUtility.SPItemIdType.MasterSeriesId);
					int id = this.ListItem.ID;
					DateTime dateTime = SPUtility.CreateDateTimeFromISO8601DateTimeString(this.ListItem.RecurrenceID.Substring(this.ListItem.RecurrenceID.LastIndexOf('.') + 1));
					this.ListItem[this.m_recurrenceID] = base.ItemContext.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
				}
			}
		}

		// Token: 0x0601615D RID: 90461 RVA: 0x00870F98 File Offset: 0x0086F198
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.RegisterRequiresControlState(this);
			this.Page.LoadComplete += this.OnLoadComplete;
		}

		// Token: 0x0601615E RID: 90462 RVA: 0x00870FC5 File Offset: 0x0086F1C5
		protected virtual void OnLoadComplete(object sender, EventArgs e)
		{
			if (base.ControlMode != SPControlMode.Display)
			{
				this.SetDateTimeFieldProperties();
			}
		}

		// Token: 0x0601615F RID: 90463 RVA: 0x00870FD8 File Offset: 0x0086F1D8
		private string BuildBlockScript(bool needWarning)
		{
			if (!needWarning)
			{
				return null;
			}
			return "function PreSaveAction() { return confirm(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("DeleteExceptionWarning", new object[0])) + "\");} ";
		}

		// Token: 0x06016160 RID: 90464 RVA: 0x00871010 File Offset: 0x0086F210
		internal void CompleteItemLoad()
		{
			if (this.Field != null && this.Page.IsPostBack)
			{
				this.EnsureChildControls();
				this.SetRecurrenceFields();
				this.SetExceptionsFields(false);
				this.Focus();
			}
		}

		// Token: 0x06016161 RID: 90465 RVA: 0x00871040 File Offset: 0x0086F240
		internal void DeleteInstanceItem()
		{
			if (this.Field != null && this.Page.IsPostBack)
			{
				this.EnsureChildControls();
				this.SetExceptionsFields(true);
			}
		}

		// Token: 0x06016162 RID: 90466 RVA: 0x00871064 File Offset: 0x0086F264
		internal void DeleteExceptionItem()
		{
			if (this.Field != null && this.Page.IsPostBack)
			{
				this.EnsureChildControls();
				this.ListItem[this.m_eventTypeFieldName] = 3;
				this.ListItem["Title"] = SPResource.GetString("TitlePrefixForDeletedException", new object[0]) + this.ListItem["Title"];
			}
		}

		// Token: 0x06016163 RID: 90467 RVA: 0x008710D8 File Offset: 0x0086F2D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			this.EnsureChildControls();
			this.m_checkboxControl.Focus();
		}

		// Token: 0x06016164 RID: 90468 RVA: 0x008710EC File Offset: 0x0086F2EC
		private void GetFieldName(string fldRefType, out string strFldName)
		{
			string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "ID", fldRefType);
			if (fieldRefAttrValueByType == null || fieldRefAttrValueByType.Length == 0 || base.List == null)
			{
				strFldName = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", fldRefType);
				return;
			}
			strFldName = base.List.Fields[new Guid(fieldRefAttrValueByType)].InternalName;
		}

		// Token: 0x06016165 RID: 90469 RVA: 0x0087115C File Offset: 0x0086F35C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			SPField field = this.Field;
			if (field == null)
			{
				return;
			}
			if (this.ListItem != null)
			{
				this.m_bInstanceItem = this.ListItem.IsInstanceId;
				this.m_bExceptionItem = this.ListItem.IsExceptionId;
				this.m_bDeletedExceptionItem = this.ListItem.IsDeletedExceptionId;
			}
			this.GetFieldName("StartDate", out this.m_startFieldName);
			this.GetFieldName("EndDate", out this.m_endFieldName);
			this.GetFieldName("RecurData", out this.m_recurDataFieldName);
			this.GetFieldName("EventType", out this.m_eventTypeFieldName);
			this.GetFieldName("Duration", out this.m_durationFieldName);
			this.GetFieldName("TimeZone", out this.m_timezoneFieldName);
			this.GetFieldName("UID", out this.m_uidFieldName);
			this.GetFieldName("MasterSeriesItemID", out this.m_masterSeriesIDFieldName);
			this.GetFieldName("RecurrenceId", out this.m_recurrenceID);
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			object obj = this.ListItem[this.m_startFieldName];
			if (obj != null)
			{
				this.m_oldStartDate = SPUtility.CreateISO8601DateTimeFromSystemDateTime((DateTime)obj);
			}
			this.m_oldRecurrenceData = (string)this.ListItem[this.m_recurDataFieldName];
			object value = this.ListItem.GetValue("fAllDayEvent", false);
			if (value != null)
			{
				this.m_oldAllDayEventFlag = value.ToString();
			}
			base.CreateChildControls();
			base.ItemContext.FormContext.NeedCompleteRecurrence = true;
			if (base.ControlMode == SPControlMode.Edit && (this.m_bInstanceItem || this.m_bExceptionItem || this.m_bDeletedExceptionItem))
			{
				base.ControlMode = SPControlMode.Display;
			}
			this.m_descriptionLabel = (Label)this.TemplateContainer.FindControl("RecurrenceFieldDescription");
			if (this.m_descriptionLabel == null)
			{
				throw new ArgumentException("Corrupted RecurrenceField template.");
			}
			this.m_descriptionLabel.Visible = this.m_bInstanceItem || this.m_bExceptionItem;
			this.m_checkboxControl = (CheckBox)this.TemplateContainer.FindControl("RecurrenceField");
			if (this.m_checkboxControl == null)
			{
				throw new ArgumentException("Corrupted RecurrenceField template.");
			}
			this.m_checkboxControl.ToolTip = field.Title;
			this.m_checkboxControl.TabIndex = this.TabIndex;
			this.m_checkboxControl.Visible = !this.m_bInstanceItem && !this.m_bExceptionItem;
			this.m_recurrenceData = (RecurrenceDataControl)this.TemplateContainer.FindControl("RecurrenceDataField");
			this.m_recurrenceData.Visible = false;
			this.m_recurrenceData.ItemContext = base.ItemContext;
		}

		// Token: 0x06016166 RID: 90470 RVA: 0x008713F0 File Offset: 0x0086F5F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			if (this.m_checkboxControl.Visible && this.m_checkboxControl.Checked && base.ControlMode == SPControlMode.Edit)
			{
				this.m_recurrenceData.Visible = true;
				this.m_recurrenceData.Value = (string)this.ListItem[this.m_recurDataFieldName];
				if (!string.IsNullOrEmpty(this.m_timezoneFieldName))
				{
					object obj = this.ListItem[this.m_timezoneFieldName];
					if (obj != null)
					{
						this.m_recurrenceData.TimeZoneID = (int)obj;
					}
				}
			}
			if (this.m_checkboxControl.Visible && this.m_checkboxControl.Checked)
			{
				this.m_recurrenceData.Visible = true;
			}
			else
			{
				this.m_recurrenceData.Visible = false;
			}
			string text = this.BuildBlockScript((base.ControlMode == SPControlMode.Edit && !string.IsNullOrEmpty(this.m_oldRecurrenceData)) || (!this.m_checkboxControl.Checked && !string.IsNullOrEmpty(this.m_oldRecurrenceData)));
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(RecurrenceField), "RecurrenceFieldScriptBlock_wssv3", text);
			if (this.Page.IsPostBack)
			{
				string text2 = this.Page.Request.Params.Get("__EVENTTARGET");
				if (!string.IsNullOrEmpty(text2))
				{
					Control control = this.Page.FindControl(text2);
					if (control != null)
					{
						control.Focus();
					}
				}
			}
			base.OnPreRender(e);
		}

		// Token: 0x06016167 RID: 90471 RVA: 0x00871564 File Offset: 0x0086F764
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (!base.IsValid)
			{
				return;
			}
			if (this.m_checkboxControl.Visible && this.m_checkboxControl.Checked)
			{
				base.IsValid = this.m_recurrenceData.IsValid;
				base.ErrorMessage = this.m_recurrenceData.ErrorMessage;
			}
		}

		// Token: 0x0400E25B RID: 57947
		private Label m_descriptionLabel;

		// Token: 0x0400E25C RID: 57948
		private CheckBox m_checkboxControl;

		// Token: 0x0400E25D RID: 57949
		private RecurrenceDataControl m_recurrenceData;

		// Token: 0x0400E25E RID: 57950
		private bool m_bInstanceItem;

		// Token: 0x0400E25F RID: 57951
		private bool m_bExceptionItem;

		// Token: 0x0400E260 RID: 57952
		private bool m_bDeletedExceptionItem;

		// Token: 0x0400E261 RID: 57953
		private string m_oldStartDate;

		// Token: 0x0400E262 RID: 57954
		private string m_oldRecurrenceData;

		// Token: 0x0400E263 RID: 57955
		private string m_oldAllDayEventFlag;

		// Token: 0x0400E264 RID: 57956
		private string m_startFieldName;

		// Token: 0x0400E265 RID: 57957
		private string m_endFieldName;

		// Token: 0x0400E266 RID: 57958
		private string m_recurDataFieldName;

		// Token: 0x0400E267 RID: 57959
		private string m_eventTypeFieldName;

		// Token: 0x0400E268 RID: 57960
		private string m_durationFieldName;

		// Token: 0x0400E269 RID: 57961
		private string m_timezoneFieldName;

		// Token: 0x0400E26A RID: 57962
		private string m_uidFieldName;

		// Token: 0x0400E26B RID: 57963
		private string m_masterSeriesIDFieldName;

		// Token: 0x0400E26C RID: 57964
		private string m_recurrenceID;
	}
}
