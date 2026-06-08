using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200260A RID: 9738
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMobileTimePicker : MobileControl
	{
		// Token: 0x17007220 RID: 29216
		// (get) Token: 0x06017B33 RID: 97075 RVA: 0x00900247 File Offset: 0x008FE447
		// (set) Token: 0x06017B34 RID: 97076 RVA: 0x0090024F File Offset: 0x008FE44F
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

		// Token: 0x17007221 RID: 29217
		// (get) Token: 0x06017B35 RID: 97077 RVA: 0x00900258 File Offset: 0x008FE458
		// (set) Token: 0x06017B36 RID: 97078 RVA: 0x00900260 File Offset: 0x008FE460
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

		// Token: 0x06017B37 RID: 97079 RVA: 0x00900269 File Offset: 0x008FE469
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x17007222 RID: 29218
		// (get) Token: 0x06017B38 RID: 97080 RVA: 0x00900278 File Offset: 0x008FE478
		// (set) Token: 0x06017B39 RID: 97081 RVA: 0x00900280 File Offset: 0x008FE480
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

		// Token: 0x17007223 RID: 29219
		// (get) Token: 0x06017B3A RID: 97082 RVA: 0x00900289 File Offset: 0x008FE489
		// (set) Token: 0x06017B3B RID: 97083 RVA: 0x00900291 File Offset: 0x008FE491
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

		// Token: 0x06017B3C RID: 97084 RVA: 0x0090029C File Offset: 0x008FE49C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!base.MobilePage.IsPostBack && !this.InvalidDateTime)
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

		// Token: 0x06017B3D RID: 97085 RVA: 0x00900342 File Offset: 0x008FE542
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.Controls.Add(this.HourSelectionListControl);
			this.Controls.Add(this.MinuteSelectionListControl);
		}

		// Token: 0x17007224 RID: 29220
		// (get) Token: 0x06017B3E RID: 97086 RVA: 0x00900374 File Offset: 0x008FE574
		// (set) Token: 0x06017B3F RID: 97087 RVA: 0x00900394 File Offset: 0x008FE594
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

		// Token: 0x17007225 RID: 29221
		// (get) Token: 0x06017B40 RID: 97088 RVA: 0x009003B2 File Offset: 0x008FE5B2
		// (set) Token: 0x06017B41 RID: 97089 RVA: 0x009003BF File Offset: 0x008FE5BF
		public virtual bool HourBreakAfter
		{
			get
			{
				return this.HourSelectionListControl.BreakAfter;
			}
			set
			{
				this.HourSelectionListControl.BreakAfter = value;
			}
		}

		// Token: 0x17007226 RID: 29222
		// (get) Token: 0x06017B42 RID: 97090 RVA: 0x009003D0 File Offset: 0x008FE5D0
		// (set) Token: 0x06017B43 RID: 97091 RVA: 0x009003FE File Offset: 0x008FE5FE
		public virtual int Minute
		{
			get
			{
				MobileListItem selection = this.MinuteSelectionListControl.Selection;
				if (selection != null)
				{
					return Convert.ToInt32(selection.Text, CultureInfo.InvariantCulture);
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

		// Token: 0x17007227 RID: 29223
		// (get) Token: 0x06017B44 RID: 97092 RVA: 0x00900423 File Offset: 0x008FE623
		// (set) Token: 0x06017B45 RID: 97093 RVA: 0x00900430 File Offset: 0x008FE630
		public virtual bool MinuteBreakAfter
		{
			get
			{
				return this.MinuteSelectionListControl.BreakAfter;
			}
			set
			{
				this.MinuteSelectionListControl.BreakAfter = value;
			}
		}

		// Token: 0x17007228 RID: 29224
		// (get) Token: 0x06017B46 RID: 97094 RVA: 0x0090043E File Offset: 0x008FE63E
		// (set) Token: 0x06017B47 RID: 97095 RVA: 0x00900446 File Offset: 0x008FE646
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

		// Token: 0x06017B48 RID: 97096 RVA: 0x00900450 File Offset: 0x008FE650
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

		// Token: 0x17007229 RID: 29225
		// (get) Token: 0x06017B49 RID: 97097 RVA: 0x009004B0 File Offset: 0x008FE6B0
		protected virtual SelectionList HourSelectionListControl
		{
			get
			{
				if (this.m_HourSelectionListControl == null)
				{
					this.m_HourSelectionListControl = new SelectionList();
					SPContext context = SPContext.GetContext(this.Context);
					SPCalendarType calendarType = this.Field.CalendarType;
					DateOptions dateOptions = SPMobileUtility.GetDateOptions(context, calendarType);
					this.m_HourSelectionListControl.DataSource = dateOptions.GetHoursString(context.RegionalSettings.Time24, false);
					this.m_HourSelectionListControl.DataBind();
					this.m_HourSelectionListControl.ID = this.FieldControl.InternalName + "_HourSelection";
				}
				return this.m_HourSelectionListControl;
			}
		}

		// Token: 0x1700722A RID: 29226
		// (get) Token: 0x06017B4A RID: 97098 RVA: 0x00900540 File Offset: 0x008FE740
		protected virtual SelectionList MinuteSelectionListControl
		{
			get
			{
				if (this.m_MinuteSelectionListControl == null)
				{
					this.m_MinuteSelectionListControl = new SelectionList();
					this.m_MinuteSelectionListControl.DataSource = this.GetMinutesString();
					this.m_MinuteSelectionListControl.DataBind();
					this.m_MinuteSelectionListControl.ID = this.FieldControl.InternalName + "_MinuteSelection";
				}
				return this.m_MinuteSelectionListControl;
			}
		}

		// Token: 0x0400F2AC RID: 62124
		private int m_DayAsHours = 24;

		// Token: 0x0400F2AD RID: 62125
		private int m_HourAsMinutes = 60;

		// Token: 0x0400F2AE RID: 62126
		private SPMobileDateTimeField m_FieldControl;

		// Token: 0x0400F2AF RID: 62127
		private SPFieldDateTime m_Field;

		// Token: 0x0400F2B0 RID: 62128
		private bool m_InvalidDateTime;

		// Token: 0x0400F2B1 RID: 62129
		private PAGETYPE m_PageType;

		// Token: 0x0400F2B2 RID: 62130
		private int m_MinuteMultiple = 5;

		// Token: 0x0400F2B3 RID: 62131
		private SelectionList m_HourSelectionListControl;

		// Token: 0x0400F2B4 RID: 62132
		private SelectionList m_MinuteSelectionListControl;
	}
}
