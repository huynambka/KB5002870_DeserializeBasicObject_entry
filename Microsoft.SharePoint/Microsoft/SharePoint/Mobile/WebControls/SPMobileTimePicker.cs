using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002552 RID: 9554
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMobileTimePicker : Control
	{
		// Token: 0x1700703E RID: 28734
		// (get) Token: 0x060176E7 RID: 95975 RVA: 0x008EF81B File Offset: 0x008EDA1B
		// (set) Token: 0x060176E8 RID: 95976 RVA: 0x008EF823 File Offset: 0x008EDA23
		public virtual SPMobileDateTimeField FieldControl
		{
			get
			{
				return this.m_FieldControl;
			}
			set
			{
				this.m_FieldControl = value;
			}
		}

		// Token: 0x1700703F RID: 28735
		// (get) Token: 0x060176E9 RID: 95977 RVA: 0x008EF82C File Offset: 0x008EDA2C
		// (set) Token: 0x060176EA RID: 95978 RVA: 0x008EF834 File Offset: 0x008EDA34
		public virtual SPFieldDateTime Field
		{
			get
			{
				return this.m_Field;
			}
			set
			{
				this.m_Field = value;
			}
		}

		// Token: 0x060176EB RID: 95979 RVA: 0x008EF83D File Offset: 0x008EDA3D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x17007040 RID: 28736
		// (get) Token: 0x060176EC RID: 95980 RVA: 0x008EF84C File Offset: 0x008EDA4C
		// (set) Token: 0x060176ED RID: 95981 RVA: 0x008EF854 File Offset: 0x008EDA54
		public bool InvalidDateTime
		{
			get
			{
				return this.m_InvalidDateTime;
			}
			set
			{
				this.m_InvalidDateTime = value;
			}
		}

		// Token: 0x17007041 RID: 28737
		// (get) Token: 0x060176EE RID: 95982 RVA: 0x008EF85D File Offset: 0x008EDA5D
		// (set) Token: 0x060176EF RID: 95983 RVA: 0x008EF865 File Offset: 0x008EDA65
		public PAGETYPE PageType
		{
			get
			{
				return this.m_PageType;
			}
			set
			{
				this.m_PageType = value;
			}
		}

		// Token: 0x060176F0 RID: 95984 RVA: 0x008EF870 File Offset: 0x008EDA70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!this.Page.IsPostBack && !this.InvalidDateTime)
			{
				SPContext context = SPContext.GetContext(this.Context);
				DateTime dateTime = Convert.ToDateTime(this.FieldControl.ItemFieldValue, new CultureInfo((int)context.RegionalSettings.LocaleId));
				this.Hour = dateTime.Hour;
				this.Minute = dateTime.Minute;
				if (this.FieldControl.Field.Id == SPBuiltInFieldId.EndDate && this.PageType == PAGETYPE.PAGE_NEWFORM)
				{
					this.Hour++;
				}
			}
			base.OnPreRender(e);
		}

		// Token: 0x060176F1 RID: 95985 RVA: 0x008EF916 File Offset: 0x008EDB16
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.Controls.Add(this.HourSelectionListControl);
			this.Controls.Add(this.MinuteSelectionListControl);
		}

		// Token: 0x17007042 RID: 28738
		// (get) Token: 0x060176F2 RID: 95986 RVA: 0x008EF948 File Offset: 0x008EDB48
		// (set) Token: 0x060176F3 RID: 95987 RVA: 0x008EF968 File Offset: 0x008EDB68
		public virtual int Hour
		{
			get
			{
				int selectedIndex = this.HourSelectionListControl.SelectedIndex;
				if (selectedIndex == -1)
				{
					return 0;
				}
				return selectedIndex;
			}
			set
			{
				if (value < 0 || value >= this.m_DayAsHours)
				{
					value = 0;
				}
				this.HourSelectionListControl.SelectedIndex = value;
			}
		}

		// Token: 0x17007043 RID: 28739
		// (get) Token: 0x060176F4 RID: 95988 RVA: 0x008EF988 File Offset: 0x008EDB88
		// (set) Token: 0x060176F5 RID: 95989 RVA: 0x008EF9B6 File Offset: 0x008EDBB6
		public virtual int Minute
		{
			get
			{
				ListItem selectedItem = this.MinuteSelectionListControl.SelectedItem;
				if (selectedItem != null)
				{
					return Convert.ToInt32(selectedItem.Text, CultureInfo.InvariantCulture);
				}
				return 0;
			}
			set
			{
				if (value < 0 || value >= this.m_HourAsMinutes)
				{
					value = 0;
				}
				this.MinuteSelectionListControl.SelectedIndex = value / this.MinuteMultiple;
			}
		}

		// Token: 0x17007044 RID: 28740
		// (get) Token: 0x060176F6 RID: 95990 RVA: 0x008EF9DB File Offset: 0x008EDBDB
		// (set) Token: 0x060176F7 RID: 95991 RVA: 0x008EF9E3 File Offset: 0x008EDBE3
		public virtual int MinuteMultiple
		{
			get
			{
				return this.m_MinuteMultiple;
			}
			set
			{
				this.m_MinuteMultiple = value;
			}
		}

		// Token: 0x060176F8 RID: 95992 RVA: 0x008EF9EC File Offset: 0x008EDBEC
		protected virtual string[] GetMinutesString()
		{
			int num = this.m_HourAsMinutes / this.MinuteMultiple;
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0:d2}", new object[] { this.MinuteMultiple * i });
				array[i] = text;
			}
			return array;
		}

		// Token: 0x17007045 RID: 28741
		// (get) Token: 0x060176F9 RID: 95993 RVA: 0x008EFA4C File Offset: 0x008EDC4C
		protected virtual DropDownList HourSelectionListControl
		{
			get
			{
				if (this.m_HourSelectionListControl == null)
				{
					this.m_HourSelectionListControl = new DropDownList();
					SPContext context = SPContext.GetContext(this.Context);
					SPCalendarType calendarType = this.Field.CalendarType;
					DateOptions dateOptions = SPMobileUtility.GetDateOptions(context, calendarType);
					this.m_HourSelectionListControl.DataSource = dateOptions.GetHoursString(context.RegionalSettings.Time24, false);
					this.m_HourSelectionListControl.DataBind();
					this.m_HourSelectionListControl.ID = this.FieldControl.InternalName + "_HourSelection";
					this.m_HourSelectionListControl.CssClass = "mb-list-HourSelection";
				}
				return this.m_HourSelectionListControl;
			}
		}

		// Token: 0x17007046 RID: 28742
		// (get) Token: 0x060176FA RID: 95994 RVA: 0x008EFAF0 File Offset: 0x008EDCF0
		protected virtual DropDownList MinuteSelectionListControl
		{
			get
			{
				if (this.m_MinuteSelectionListControl == null)
				{
					this.m_MinuteSelectionListControl = new DropDownList();
					this.m_MinuteSelectionListControl.DataSource = this.GetMinutesString();
					this.m_MinuteSelectionListControl.DataBind();
					this.m_MinuteSelectionListControl.ID = this.FieldControl.InternalName + "_MinuteSelection";
					this.m_MinuteSelectionListControl.CssClass = "mb-list-MinuteSelection";
				}
				return this.m_MinuteSelectionListControl;
			}
		}

		// Token: 0x0400F1B6 RID: 61878
		private int m_DayAsHours = 24;

		// Token: 0x0400F1B7 RID: 61879
		private int m_HourAsMinutes = 60;

		// Token: 0x0400F1B8 RID: 61880
		private SPMobileDateTimeField m_FieldControl;

		// Token: 0x0400F1B9 RID: 61881
		private SPFieldDateTime m_Field;

		// Token: 0x0400F1BA RID: 61882
		private bool m_InvalidDateTime;

		// Token: 0x0400F1BB RID: 61883
		private PAGETYPE m_PageType;

		// Token: 0x0400F1BC RID: 61884
		private int m_MinuteMultiple = 5;

		// Token: 0x0400F1BD RID: 61885
		private DropDownList m_HourSelectionListControl;

		// Token: 0x0400F1BE RID: 61886
		private DropDownList m_MinuteSelectionListControl;
	}
}
