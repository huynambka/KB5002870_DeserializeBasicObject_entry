using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025ED RID: 9709
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDateTimeField : SPMobileBaseTextField
	{
		// Token: 0x170071C6 RID: 29126
		// (get) Token: 0x06017A7E RID: 96894 RVA: 0x008FD8DA File Offset: 0x008FBADA
		protected virtual SPFieldDateTime DateTimeField
		{
			get
			{
				return this.Field as SPFieldDateTime;
			}
		}

		// Token: 0x170071C7 RID: 29127
		// (get) Token: 0x06017A7F RID: 96895 RVA: 0x008FD8E7 File Offset: 0x008FBAE7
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

		// Token: 0x170071C8 RID: 29128
		// (get) Token: 0x06017A80 RID: 96896 RVA: 0x008FD900 File Offset: 0x008FBB00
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

		// Token: 0x170071C9 RID: 29129
		// (get) Token: 0x06017A81 RID: 96897 RVA: 0x008FD930 File Offset: 0x008FBB30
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

		// Token: 0x170071CA RID: 29130
		// (get) Token: 0x06017A82 RID: 96898 RVA: 0x008FD9BC File Offset: 0x008FBBBC
		public override bool ReadOnly
		{
			get
			{
				SPRecurrenceEventType recurrenceEventType = SPMobileUtility.GetRecurrenceEventType(this.Item);
				return recurrenceEventType == SPRecurrenceEventType.Event_Excp_Delete || recurrenceEventType == SPRecurrenceEventType.Event_Recurring || SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext) || base.ReadOnly;
			}
		}

		// Token: 0x170071CB RID: 29131
		// (get) Token: 0x06017A83 RID: 96899 RVA: 0x008FD9F8 File Offset: 0x008FBBF8
		protected override SPMobileFieldValidator FieldValidatorControl
		{
			get
			{
				if (this.m_FieldValidator == null && !this.ReadOnly && (this.PageType == PAGETYPE.PAGE_NEWFORM || this.PageType == PAGETYPE.PAGE_EDITFORM))
				{
					this.m_FieldValidator = new SPMobileDateTimeFieldValidator();
					this.m_FieldValidator.FieldControl = this;
					this.m_FieldValidator.ControlToValidate = this.TextBoxControl.ID;
				}
				return this.m_FieldValidator;
			}
		}

		// Token: 0x06017A84 RID: 96900 RVA: 0x008FDA5C File Offset: 0x008FBC5C
		protected override MobileControl CreateControlForNew()
		{
			if (this.Field == null)
			{
				return null;
			}
			if (this.ReadOnly)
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
			string @string = SPResource.GetString("MobileDateFormat", new object[0]);
			this.LabelControl.Text = string.Format(this.CalendarCulture, @string, new object[] { this.DateFormatPattern });
			this.LabelControl.BreakAfter = true;
			Panel panel = new Panel();
			panel.BreakAfter = this.BreakAfter;
			panel.Controls.Add(this.TextBoxControl);
			panel.Controls.Add(this.LabelControl);
			if (this.TimePickerControl != null)
			{
				this.TimePickerControl.HourBreakAfter = false;
				this.TimePickerControl.MinuteBreakAfter = false;
				panel.Controls.Add(this.TimePickerControl);
			}
			return panel;
		}

		// Token: 0x06017A85 RID: 96901 RVA: 0x008FDC8C File Offset: 0x008FBE8C
		protected override MobileControl CreateControlForEdit()
		{
			MobileControl mobileControl = null;
			if (this.Item != null)
			{
				mobileControl = this.CreateControlForNew();
			}
			return mobileControl;
		}

		// Token: 0x170071CC RID: 29132
		// (get) Token: 0x06017A86 RID: 96902 RVA: 0x008FDCAB File Offset: 0x008FBEAB
		internal SPCalendarType CurrentCalendarType
		{
			get
			{
				return SPMobileDateTimeCommon.GetCalendarType(this.DateTimeField);
			}
		}

		// Token: 0x06017A87 RID: 96903 RVA: 0x008FDCB8 File Offset: 0x008FBEB8
		protected override MobileControl CreateControlAsLabel()
		{
			bool flag = this.DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			string text = SPMobileDateTimeCommon.FormatDate(this.ItemFieldValue, this.Web, flag, this.CurrentCalendarType);
			this.LabelControl.Text = (this.NeedEllipsisRendering ? SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit) : text);
			this.LabelControl.BreakAfter = this.BreakAfter;
			return this.LabelControl;
		}

		// Token: 0x06017A88 RID: 96904 RVA: 0x008FDD28 File Offset: 0x008FBF28
		protected override MobileControl CreateControlForSimpleView()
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
			this.LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
			return this.LinkControl;
		}

		// Token: 0x170071CD RID: 29133
		// (get) Token: 0x06017A89 RID: 96905 RVA: 0x008FDDC4 File Offset: 0x008FBFC4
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

		// Token: 0x170071CE RID: 29134
		// (get) Token: 0x06017A8A RID: 96906 RVA: 0x008FDE00 File Offset: 0x008FC000
		internal virtual SPMobileTimePicker TimePickerControl
		{
			get
			{
				if (this.m_TimePickerControl == null && this.DateTimeField.DisplayFormat == SPDateTimeFieldFormatType.DateTime && !this.AllDayEvent)
				{
					this.m_TimePickerControl = new SPMobileTimePicker();
					this.m_TimePickerControl.FieldControl = this;
					this.m_TimePickerControl.Field = this.Field as SPFieldDateTime;
					this.m_TimePickerControl.BreakAfter = false;
					this.m_TimePickerControl.PageType = this.PageType;
				}
				return this.m_TimePickerControl;
			}
		}

		// Token: 0x0400F292 RID: 62098
		private SPMobileDateTimeFieldValidator m_FieldValidator;

		// Token: 0x0400F293 RID: 62099
		private SPMobileTimePicker m_TimePickerControl;
	}
}
