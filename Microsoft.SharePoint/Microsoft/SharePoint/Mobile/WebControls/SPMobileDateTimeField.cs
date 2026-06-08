using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002537 RID: 9527
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileDateTimeField : SPMobileBaseTextField
	{
		// Token: 0x17006FF8 RID: 28664
		// (get) Token: 0x06017658 RID: 95832 RVA: 0x008ED623 File Offset: 0x008EB823
		protected virtual SPFieldDateTime DateTimeField
		{
			get
			{
				return this.Field as SPFieldDateTime;
			}
		}

		// Token: 0x17006FF9 RID: 28665
		// (get) Token: 0x06017659 RID: 95833 RVA: 0x008ED630 File Offset: 0x008EB830
		public virtual CultureInfo CalendarCulture
		{
			get
			{
				if (this.RegionalSettings != null)
				{
					return SPMobileDateTimeCommon.GetCalendarCulture(this.RegionalSettings);
				}
				return null;
			}
		}

		// Token: 0x17006FFA RID: 28666
		// (get) Token: 0x0601765A RID: 95834 RVA: 0x008ED648 File Offset: 0x008EB848
		public virtual string DateFormatPattern
		{
			get
			{
				if (this.CalendarCulture == null)
				{
					return string.Empty;
				}
				DateTimeFormatInfo dateTimeFormat = this.CalendarCulture.DateTimeFormat;
				return SPMobileDateTimeCommon.GetDateFormatPattern(dateTimeFormat);
			}
		}

		// Token: 0x17006FFB RID: 28667
		// (get) Token: 0x0601765B RID: 95835 RVA: 0x008ED678 File Offset: 0x008EB878
		public override object Value
		{
			get
			{
				string text = this.TextBoxControl.Text;
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				object obj = SPMobileDateTimeCommon.ParseNumbers(text, (int)this.RegionalSettings.LocaleId, this.CurrentCalendarType);
				if (obj is DateTime && this.TimePickerControl != null)
				{
					obj = ((DateTime)obj).AddHours((double)this.TimePickerControl.Hour);
					obj = ((DateTime)obj).AddMinutes((double)this.TimePickerControl.Minute);
				}
				return obj;
			}
		}

		// Token: 0x17006FFC RID: 28668
		// (get) Token: 0x0601765C RID: 95836 RVA: 0x008ED704 File Offset: 0x008EB904
		public override bool SPReadOnly
		{
			get
			{
				SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(this.Item);
				return recurrenceEventType == SPRecurrenceEventType.Event_Excp_Delete || recurrenceEventType == SPRecurrenceEventType.Event_Recurring || SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext);
			}
		}

		// Token: 0x17006FFD RID: 28669
		// (get) Token: 0x0601765D RID: 95837 RVA: 0x008ED73C File Offset: 0x008EB93C
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.SPReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileDateTimeFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
					this.m_FieldValidator.CssClass = "mb-form-field-validate";
					this.m_FieldValidator.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_FieldValidator.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x0601765E RID: 95838 RVA: 0x008ED7D4 File Offset: 0x008EB9D4
		protected override Control CreateControlForNew()
		{
			if (this.Field == null)
			{
				return null;
			}
			if (this.SPReadOnly)
			{
				return this.CreateControlForDisplay();
			}
			if (!this.Page.IsPostBack)
			{
				object obj = this.ItemFieldValue;
				if (this.PageType == PAGETYPE.PAGE_NEWFORM)
				{
					if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Date"))
					{
						obj = GroupBoardMobileUtility.GetCurrentDate();
					}
					if (this.Field.Id == SPBuiltInFieldId.EndDate && obj is DateTime && this.ItemFieldValue is DateTime)
					{
						DateTime dateTime = (DateTime)this.ItemFieldValue;
						DateTime dateTime2 = dateTime.AddHours(1.0);
						if (!dateTime.Date.Equals(dateTime2.Date))
						{
							obj = ((DateTime)obj).AddDays(1.0);
						}
					}
				}
				string text = SPMobileDateTimeCommon.FormatDate(obj, this.Web, true, this.CurrentCalendarType);
				string text2 = "#VALUE!";
				bool flag = !string.IsNullOrEmpty(text) && !text.Equals(text2);
				if (flag && obj is DateTime)
				{
					this.TextBoxControl.Text = SPMobileDateTimeCommon.FormatDateForEdit((DateTime)obj, this.RegionalSettings, this.CurrentCalendarType);
				}
				else if (this.TimePickerControl != null)
				{
					this.TimePickerControl.InvalidDateTime = true;
				}
			}
			this.TextBoxControl.Numeric = true;
			this.TextBoxControl.BreakAfter = true;
			string text3 = "(" + SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDateFormat", new object[0]) + ")";
			this.LabelControl.Text = string.Format(this.CalendarCulture, text3, new object[] { this.DateFormatPattern });
			this.LabelControl.BreakAfter = true;
			Microsoft.SharePoint.Mobile.Controls.Panel panel = new Microsoft.SharePoint.Mobile.Controls.Panel();
			panel.BreakAfter = this.BreakAfter;
			panel.Controls.Add(this.TextBoxControl);
			SPMobilePanel spmobilePanel = new SPMobilePanel();
			spmobilePanel.CssClass = "mb-form-dateFormat-panel";
			spmobilePanel.Attributes.Add("style", "font-size:12px;");
			spmobilePanel.Controls.Add(this.LabelControl);
			panel.Controls.Add(spmobilePanel);
			if (this.TimePickerControl != null)
			{
				panel.Controls.Add(this.TimePickerControl);
			}
			return panel;
		}

		// Token: 0x0601765F RID: 95839 RVA: 0x008EDA38 File Offset: 0x008EBC38
		protected override Control CreateControlForEdit()
		{
			Control control = null;
			if (this.Item != null)
			{
				control = this.CreateControlForNew();
			}
			return control;
		}

		// Token: 0x17006FFE RID: 28670
		// (get) Token: 0x06017660 RID: 95840 RVA: 0x008EDA57 File Offset: 0x008EBC57
		internal SPCalendarType CurrentCalendarType
		{
			get
			{
				return SPMobileDateTimeCommon.GetCalendarType(this.DateTimeField);
			}
		}

		// Token: 0x06017661 RID: 95841 RVA: 0x008EDA64 File Offset: 0x008EBC64
		protected override Microsoft.SharePoint.Mobile.Controls.Label CreateControlAsLabel()
		{
			bool flag = this.DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			string text = SPMobileDateTimeCommon.FormatDate(this.ItemFieldValue, this.Web, flag, this.CurrentCalendarType);
			this.LabelControl.Text = (this.NeedEllipsisRendering ? SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit) : text);
			if (!this.IsView)
			{
				this.LabelControl.BreakAfter = true;
			}
			else
			{
				switch (SPMobileUtility.GetViewMode())
				{
				case SPMobilePageViewMode.Simple:
					this.LabelControl.BreakAfter = false;
					break;
				case SPMobilePageViewMode.Detail:
					this.LabelControl.BreakAfter = true;
					break;
				case SPMobilePageViewMode.Thumbnail:
					this.LabelControl.BreakAfter = true;
					break;
				default:
					this.LabelControl.BreakAfter = this.BreakAfter;
					break;
				}
			}
			return this.LabelControl;
		}

		// Token: 0x06017662 RID: 95842 RVA: 0x008EDB2C File Offset: 0x008EBD2C
		protected override Control CreateControlForSimpleView()
		{
			bool flag = this.DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			string text = SPMobileDateTimeCommon.FormatDate(this.ItemFieldValue, this.Web, flag, this.CurrentCalendarType);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString("MobileListItemNoTitle", new object[0]);
			}
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			this.LinkControl.Text = text;
			this.LinkControl.NavigateUrl = dispFormUrl;
			this.LinkControl.ID = "Field_" + this.InternalName + "_" + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			return this.LinkControl;
		}

		// Token: 0x17006FFF RID: 28671
		// (get) Token: 0x06017663 RID: 95843 RVA: 0x008EDBF0 File Offset: 0x008EBDF0
		protected virtual bool AllDayEvent
		{
			get
			{
				string text = "fAllDayEvent";
				if (SPMobileUtility.IsValidField(this.Item, text))
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					return Convert.ToBoolean(this.ListItem[text], invariantCulture);
				}
				return false;
			}
		}

		// Token: 0x17007000 RID: 28672
		// (get) Token: 0x06017664 RID: 95844 RVA: 0x008EDC2C File Offset: 0x008EBE2C
		internal virtual SPMobileTimePicker TimePickerControl
		{
			get
			{
				if (this.m_TimePickerControl == null && this.DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateTime && !this.AllDayEvent)
				{
					this.m_TimePickerControl = new SPMobileTimePicker();
					this.m_TimePickerControl.FieldControl = this;
					this.m_TimePickerControl.Field = this.Field as SPFieldDateTime;
					this.m_TimePickerControl.PageType = this.PageType;
				}
				return this.m_TimePickerControl;
			}
		}

		// Token: 0x0400F19E RID: 61854
		private SPMobileDateTimeFieldValidator m_FieldValidator;

		// Token: 0x0400F19F RID: 61855
		private SPMobileTimePicker m_TimePickerControl;
	}
}
