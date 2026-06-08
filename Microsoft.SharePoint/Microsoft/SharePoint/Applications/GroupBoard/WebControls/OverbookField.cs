using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003591 RID: 13713
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class OverbookField : BaseFieldControl
	{
		// Token: 0x1700A3C0 RID: 41920
		// (get) Token: 0x0601FE2B RID: 130603 RVA: 0x00B0C799 File Offset: 0x00B0A999
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardOverbookField";
			}
		}

		// Token: 0x0601FE2C RID: 130604 RVA: 0x00B0C7A4 File Offset: 0x00B0A9A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsInInlineEditMode)
			{
				this.Visible = false;
				return;
			}
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if (this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.m_btnCheckOverbook = (Button)this.TemplateContainer.FindControl("btnCheckOverbook");
			this.m_lblNoBooking = (Label)this.TemplateContainer.FindControl("lblNoBooking");
			if (this.m_btnCheckOverbook == null || this.m_lblNoBooking == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "btnCheckOverbook or lblNoBooking" }));
			}
			this.m_btnCheckOverbook.Click += delegate(object sender, EventArgs e)
			{
			};
		}

		// Token: 0x0601FE2D RID: 130605 RVA: 0x00B0C878 File Offset: 0x00B0AA78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid || base.IsInInlineEditMode)
			{
				return;
			}
			base.Validate();
			if (base.IsValid)
			{
				bool flag = this.IsOverbook();
				if (flag)
				{
					base.IsValid = false;
					this.m_lblNoBooking.Visible = false;
					base.ErrorMessage = SPResource.GetString("OverbookResourceSchedule", new object[0]);
					return;
				}
				this.m_lblNoBooking.Visible = true;
			}
		}

		// Token: 0x0601FE2E RID: 130606 RVA: 0x00B0C8F0 File Offset: 0x00B0AAF0
		private bool IsOverbook()
		{
			SPItem spitem = this.BuildSPItem();
			if (spitem == null)
			{
				return false;
			}
			if (base.ItemContext.FormContext.FormMode == SPControlMode.New)
			{
				return OverbookChecker.IsOverbook(base.ItemContext.List, spitem, this.IsRecurrence);
			}
			string text;
			if (base.ItemContext.RecurrenceID == null)
			{
				text = base.ItemContext.ItemId.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				text = base.ItemContext.RecurrenceID;
			}
			return OverbookChecker.IsOverbook(base.ItemContext.List, text, spitem, this.IsRecurrence);
		}

		// Token: 0x0601FE2F RID: 130607 RVA: 0x00B0C984 File Offset: 0x00B0AB84
		private static DateTime GetBeginOfTargetDate(DateTime dtTarget)
		{
			DateTime dateTime = new DateTime(dtTarget.Ticks);
			dateTime = dateTime.AddHours((double)(-(double)dateTime.Hour));
			dateTime = dateTime.AddMinutes((double)(-(double)dateTime.Minute));
			dateTime = dateTime.AddSeconds((double)(-(double)dateTime.Second));
			return dateTime;
		}

		// Token: 0x0601FE30 RID: 130608 RVA: 0x00B0C9D4 File Offset: 0x00B0ABD4
		private SPItem BuildSPItem()
		{
			if (base.ControlMode != SPControlMode.New && base.ControlMode != SPControlMode.Edit)
			{
				return null;
			}
			if (this.IsRecurrence && !this.RecurrenceDataControl.IsValid)
			{
				return null;
			}
			ExpandedCalendarItem expandedCalendarItem = new ExpandedCalendarItem(base.Item);
			if (this.IsRecurrence)
			{
				RecurrenceField recurrenceField = this.RecurrenceField;
				recurrenceField.UpdateFieldValueInItem();
				recurrenceField.CompleteItemLoad();
				RecurrenceDataControl recurrenceDataControl = this.RecurrenceDataControl;
				if (recurrenceDataControl.Visible)
				{
					expandedCalendarItem["RecurrenceData"] = recurrenceDataControl.Value;
					expandedCalendarItem["EventType"] = 1;
				}
			}
			DateTimeField dateTimeField = null;
			DateTimeField dateTimeField2 = null;
			bool flag = false;
			bool flag2 = false;
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (!(control is RecurrenceField))
				{
					DateTimeField dateTimeField3 = control as DateTimeField;
					if (dateTimeField3 != null)
					{
						if (dateTimeField3.Field.InternalName == "EventDate")
						{
							dateTimeField = dateTimeField3;
						}
						else if (dateTimeField3.Field.InternalName == "EndDate")
						{
							dateTimeField2 = dateTimeField3;
						}
					}
					else
					{
						UserField userField = control as UserField;
						if (userField != null)
						{
							if (userField.Field.InternalName == "ParticipantsPicker")
							{
								string text = (string)userField.Value;
								expandedCalendarItem["ParticipantsPicker"] = text;
							}
						}
						else
						{
							FacilitiesField facilitiesField = control as FacilitiesField;
							if (facilitiesField != null)
							{
								if (facilitiesField.Field.InternalName == "Facilities")
								{
									SPFieldLookupValueCollection spfieldLookupValueCollection = (SPFieldLookupValueCollection)facilitiesField.Value;
									if (spfieldLookupValueCollection.Count == 0)
									{
										return null;
									}
									flag2 = true;
									expandedCalendarItem["Facilities"] = spfieldLookupValueCollection;
								}
							}
							else
							{
								AllDayEventField allDayEventField = control as AllDayEventField;
								if (allDayEventField != null && (int)allDayEventField.Value == 1)
								{
									flag = true;
								}
							}
						}
					}
				}
			}
			if (!flag2)
			{
				return null;
			}
			if (dateTimeField != null && dateTimeField2 != null)
			{
				DateTime dateTime;
				DateTime dateTime2;
				if (!dateTimeField.Visible || !dateTimeField2.Visible)
				{
					dateTime = this.WindowStart;
					dateTime2 = this.WindowEnd;
				}
				else
				{
					if (dateTimeField.Value == null || dateTimeField2.Value == null)
					{
						return null;
					}
					dateTime = (DateTime)dateTimeField.Value;
					dateTime2 = (DateTime)dateTimeField2.Value;
				}
				if (flag)
				{
					dateTime = OverbookField.GetBeginOfTargetDate(dateTime);
					dateTime2 = OverbookField.GetBeginOfTargetDate(dateTime2).AddDays(1.0).AddSeconds(-1.0);
				}
				if (this.IsRecurrence)
				{
					SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
					DateTime dateTime3 = timeZone.UTCToLocalTime(this.WindowStart);
					DateTime dateTime4 = timeZone.UTCToLocalTime(this.WindowEnd);
					DateTime dateTime5 = new DateTime(dateTime3.Year, dateTime3.Month, dateTime3.Day, dateTime.Hour, dateTime.Minute, 0, 0, new GregorianCalendar());
					DateTime dateTime6 = new DateTime(dateTime4.Year, dateTime4.Month, dateTime4.Day, dateTime2.Hour, dateTime2.Minute, 0, 0, new GregorianCalendar());
					expandedCalendarItem["EventDate"] = dateTime5;
					expandedCalendarItem["EndDate"] = dateTime6;
				}
				else
				{
					expandedCalendarItem["EventDate"] = dateTime;
					expandedCalendarItem["EndDate"] = dateTime2;
				}
			}
			return expandedCalendarItem;
		}

		// Token: 0x1700A3C1 RID: 41921
		// (get) Token: 0x0601FE31 RID: 130609 RVA: 0x00B0CD70 File Offset: 0x00B0AF70
		public RecurrenceField RecurrenceField
		{
			get
			{
				if (this.m_RecurrenceField != null)
				{
					return this.m_RecurrenceField;
				}
				foreach (object obj in base.FieldControlCollection)
				{
					Control control = (Control)obj;
					this.m_RecurrenceField = control as RecurrenceField;
					if (this.m_RecurrenceField != null)
					{
						break;
					}
				}
				return this.m_RecurrenceField;
			}
		}

		// Token: 0x1700A3C2 RID: 41922
		// (get) Token: 0x0601FE32 RID: 130610 RVA: 0x00B0CDEC File Offset: 0x00B0AFEC
		private bool IsRecurrence
		{
			get
			{
				RecurrenceField recurrenceField = this.RecurrenceField;
				recurrenceField.UpdateFieldValueInItem();
				RecurrenceDataControl recurrenceDataControl = (RecurrenceDataControl)recurrenceField.TemplateContainer.FindControl("RecurrenceDataField");
				return recurrenceDataControl.Visible;
			}
		}

		// Token: 0x1700A3C3 RID: 41923
		// (get) Token: 0x0601FE33 RID: 130611 RVA: 0x00B0CE28 File Offset: 0x00B0B028
		private RecurrenceDataControl RecurrenceDataControl
		{
			get
			{
				if (this.m_recurDataControl == null)
				{
					RecurrenceField recurrenceField = this.RecurrenceField;
					this.m_recurDataControl = (RecurrenceDataControl)recurrenceField.TemplateContainer.FindControl("RecurrenceDataField");
				}
				return this.m_recurDataControl;
			}
		}

		// Token: 0x1700A3C4 RID: 41924
		// (get) Token: 0x0601FE34 RID: 130612 RVA: 0x00B0CE68 File Offset: 0x00B0B068
		public DateTime WindowStart
		{
			get
			{
				if (this.m_windowStart == null)
				{
					Control control = this.RecurrenceDataControl.Controls[0];
					this.m_windowStart = (DateTimeControl)control.FindControl("windowStart");
				}
				return this.m_windowStart.SelectedDate;
			}
		}

		// Token: 0x1700A3C5 RID: 41925
		// (get) Token: 0x0601FE35 RID: 130613 RVA: 0x00B0CEB0 File Offset: 0x00B0B0B0
		public DateTime WindowEnd
		{
			get
			{
				if (this.m_windowEnd == null)
				{
					Control control = this.RecurrenceDataControl.Controls[0];
					this.m_windowEnd = (DateTimeControl)control.FindControl("windowEnd");
				}
				if (!this.RecurrenceDataControl.EndDateSetByUser)
				{
					return this.m_windowEnd.SelectedDate.AddYears(20);
				}
				return this.m_windowEnd.SelectedDate;
			}
		}

		// Token: 0x04019FEE RID: 106478
		private Button m_btnCheckOverbook;

		// Token: 0x04019FEF RID: 106479
		private Label m_lblNoBooking;

		// Token: 0x04019FF0 RID: 106480
		private RecurrenceField m_RecurrenceField;

		// Token: 0x04019FF1 RID: 106481
		private RecurrenceDataControl m_recurDataControl;

		// Token: 0x04019FF2 RID: 106482
		private DateTimeControl m_windowStart;

		// Token: 0x04019FF3 RID: 106483
		private DateTimeControl m_windowEnd;
	}
}
