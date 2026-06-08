using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B0 RID: 9136
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPCalendarContainer : RenderingTemplateContainer, ISPCalendarSettings
	{
		// Token: 0x0601667C RID: 91772 RVA: 0x00894124 File Offset: 0x00892324
		private DateOptions getDateOptions()
		{
			if (this.m_DateOptions == null)
			{
				this.m_DateOptions = new DateOptions(this.LocaleId.ToString(), this.CalendarType, this.WorkWeek, this.FirstDayOfWeek.ToString(), this.HijriAdjustment.ToString(), this.TimeZoneSpan.ToString(), this.SelectedDate);
			}
			return this.m_DateOptions;
		}

		// Token: 0x0601667D RID: 91773 RVA: 0x0089419C File Offset: 0x0089239C
		private DateOptions getAlternateDateOptions()
		{
			if (this.m_AlternateDateOptions == null)
			{
				this.m_AlternateDateOptions = new DateOptions(this.LocaleId.ToString(CultureInfo.InvariantCulture), this.AlternateCalendarType, this.WorkWeek, this.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), this.HijriAdjustment.ToString(CultureInfo.InvariantCulture), this.TimeZoneSpan.ToString(), this.SelectedDate);
			}
			return this.m_AlternateDateOptions;
		}

		// Token: 0x0601667E RID: 91774 RVA: 0x00894221 File Offset: 0x00892421
		public SPCalendarContainer(object obj)
		{
			if (obj is SPWeb)
			{
				this.m_Web = (SPWeb)obj;
			}
			this.m_Obj = obj;
		}

		// Token: 0x0601667F RID: 91775 RVA: 0x00894244 File Offset: 0x00892444
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.m_spContext = SPContext.GetContext(this.Context);
		}

		// Token: 0x17006B31 RID: 27441
		// (get) Token: 0x06016680 RID: 91776 RVA: 0x0089425E File Offset: 0x0089245E
		public new object DataItem
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Obj;
			}
		}

		// Token: 0x17006B32 RID: 27442
		// (get) Token: 0x06016681 RID: 91777 RVA: 0x00894266 File Offset: 0x00892466
		// (set) Token: 0x06016682 RID: 91778 RVA: 0x0089426E File Offset: 0x0089246E
		public string ListName
		{
			get
			{
				return this.m_ListName;
			}
			set
			{
				this.m_ListName = value;
			}
		}

		// Token: 0x17006B33 RID: 27443
		// (get) Token: 0x06016683 RID: 91779 RVA: 0x00894277 File Offset: 0x00892477
		// (set) Token: 0x06016684 RID: 91780 RVA: 0x0089427F File Offset: 0x0089247F
		public string ViewName
		{
			get
			{
				return this.m_ViewGuid;
			}
			set
			{
				this.m_ViewGuid = value;
			}
		}

		// Token: 0x17006B34 RID: 27444
		// (get) Token: 0x06016685 RID: 91781 RVA: 0x00894288 File Offset: 0x00892488
		public string Url
		{
			get
			{
				return SPAlternateUrl.ContextUri.ToString();
			}
		}

		// Token: 0x17006B35 RID: 27445
		// (get) Token: 0x06016686 RID: 91782 RVA: 0x00894294 File Offset: 0x00892494
		// (set) Token: 0x06016687 RID: 91783 RVA: 0x0089429C File Offset: 0x0089249C
		public string NewItemFormUrl
		{
			get
			{
				return this.m_strNewItemFormUrl;
			}
			set
			{
				this.m_strNewItemFormUrl = value;
			}
		}

		// Token: 0x17006B36 RID: 27446
		// (get) Token: 0x06016688 RID: 91784 RVA: 0x008942A5 File Offset: 0x008924A5
		// (set) Token: 0x06016689 RID: 91785 RVA: 0x008942AD File Offset: 0x008924AD
		public string EditItemFormUrl
		{
			get
			{
				return this.m_strEditItemFormUrl;
			}
			set
			{
				this.m_strEditItemFormUrl = value;
			}
		}

		// Token: 0x17006B37 RID: 27447
		// (get) Token: 0x0601668A RID: 91786 RVA: 0x008942B6 File Offset: 0x008924B6
		// (set) Token: 0x0601668B RID: 91787 RVA: 0x008942BE File Offset: 0x008924BE
		public string DisplayItemFormUrl
		{
			get
			{
				return this.m_strDisplayItemFormUrl;
			}
			set
			{
				this.m_strDisplayItemFormUrl = value;
			}
		}

		// Token: 0x17006B38 RID: 27448
		// (get) Token: 0x0601668C RID: 91788 RVA: 0x008942C7 File Offset: 0x008924C7
		// (set) Token: 0x0601668D RID: 91789 RVA: 0x008942CF File Offset: 0x008924CF
		public string SelectedDate
		{
			get
			{
				return this.m_SelectedDate;
			}
			set
			{
				this.m_SelectedDate = value;
			}
		}

		// Token: 0x17006B39 RID: 27449
		// (get) Token: 0x0601668E RID: 91790 RVA: 0x008942D8 File Offset: 0x008924D8
		// (set) Token: 0x0601668F RID: 91791 RVA: 0x008942E0 File Offset: 0x008924E0
		public string ViewType
		{
			get
			{
				return this.m_ViewTypeString;
			}
			set
			{
				this.m_ViewTypeString = value;
			}
		}

		// Token: 0x17006B3A RID: 27450
		// (get) Token: 0x06016690 RID: 91792 RVA: 0x008942E9 File Offset: 0x008924E9
		public string Direction
		{
			get
			{
				return SPResource.GetString("DirectionDirValue", new object[0]);
			}
		}

		// Token: 0x17006B3B RID: 27451
		// (get) Token: 0x06016691 RID: 91793 RVA: 0x008942FB File Offset: 0x008924FB
		public int LocaleId
		{
			get
			{
				if (this.m_spContext != null)
				{
					return (int)this.m_spContext.RegionalSettings.LocaleId;
				}
				return 1033;
			}
		}

		// Token: 0x17006B3C RID: 27452
		// (get) Token: 0x06016692 RID: 91794 RVA: 0x0089431C File Offset: 0x0089251C
		public TimeSpan TimeZoneSpan
		{
			get
			{
				if (this.m_spContext != null)
				{
					return SPUtility.GetTimeSpanFromTimeZone(this.m_spContext.RegionalSettings.TimeZone);
				}
				return default(TimeSpan);
			}
		}

		// Token: 0x17006B3D RID: 27453
		// (get) Token: 0x06016693 RID: 91795 RVA: 0x00894350 File Offset: 0x00892550
		public SPCalendarType CalendarType
		{
			get
			{
				if (this.m_spContext != null)
				{
					return (SPCalendarType)this.m_spContext.RegionalSettings.CalendarType;
				}
				return SPCalendarType.None;
			}
		}

		// Token: 0x17006B3E RID: 27454
		// (get) Token: 0x06016694 RID: 91796 RVA: 0x0089436C File Offset: 0x0089256C
		public SPCalendarType AlternateCalendarType
		{
			get
			{
				if (this.m_spContext != null)
				{
					return (SPCalendarType)this.m_spContext.RegionalSettings.AlternateCalendarType;
				}
				return SPCalendarType.None;
			}
		}

		// Token: 0x17006B3F RID: 27455
		// (get) Token: 0x06016695 RID: 91797 RVA: 0x00894388 File Offset: 0x00892588
		public bool Time24
		{
			get
			{
				return this.m_spContext != null && this.m_spContext.RegionalSettings.Time24;
			}
		}

		// Token: 0x17006B40 RID: 27456
		// (get) Token: 0x06016696 RID: 91798 RVA: 0x008943A4 File Offset: 0x008925A4
		public int FirstDayOfWeek
		{
			get
			{
				if (this.m_spContext != null)
				{
					return (int)this.m_spContext.RegionalSettings.FirstDayOfWeek;
				}
				return 0;
			}
		}

		// Token: 0x17006B41 RID: 27457
		// (get) Token: 0x06016697 RID: 91799 RVA: 0x008943C0 File Offset: 0x008925C0
		public string WorkWeek
		{
			get
			{
				if (this.m_spContext != null)
				{
					return SPUtility.BitsToString(this.m_spContext.RegionalSettings.WorkDays, 7);
				}
				return "0111110";
			}
		}

		// Token: 0x17006B42 RID: 27458
		// (get) Token: 0x06016698 RID: 91800 RVA: 0x008943E6 File Offset: 0x008925E6
		public short WorkDayStartHour
		{
			get
			{
				return (this.m_spContext == null) ? 8 : (this.m_spContext.RegionalSettings.WorkDayStartHour / 60);
			}
		}

		// Token: 0x17006B43 RID: 27459
		// (get) Token: 0x06016699 RID: 91801 RVA: 0x00894407 File Offset: 0x00892607
		public short WorkDayEndHour
		{
			get
			{
				return (this.m_spContext == null) ? 17 : (this.m_spContext.RegionalSettings.WorkDayEndHour / 60);
			}
		}

		// Token: 0x17006B44 RID: 27460
		// (get) Token: 0x0601669A RID: 91802 RVA: 0x00894429 File Offset: 0x00892629
		public int HijriAdjustment
		{
			get
			{
				if (this.m_spContext != null)
				{
					return (int)this.m_spContext.RegionalSettings.AdjustHijriDays;
				}
				return 0;
			}
		}

		// Token: 0x17006B45 RID: 27461
		// (get) Token: 0x0601669B RID: 91803 RVA: 0x00894448 File Offset: 0x00892648
		public string ExpandedWeeks
		{
			get
			{
				string text = SPUtility.GetExpandedWeeks(this.Context.Request);
				if (string.IsNullOrEmpty(text))
				{
					text = (string)this.Context.Items["ExpandedWeeks"];
				}
				return text;
			}
		}

		// Token: 0x17006B46 RID: 27462
		// (get) Token: 0x0601669C RID: 91804 RVA: 0x0089448C File Offset: 0x0089268C
		private SPCalendarNavigationProperty NavigationProperty
		{
			get
			{
				if (this.m_navigation == null)
				{
					this.m_navigation = new SPCalendarNavigationProperty(this.getDateOptions(), this.getAlternateDateOptions(), this.CalendarType, this.AlternateCalendarType, this.Direction, this.ViewType, this.SelectedDate);
				}
				return this.m_navigation;
			}
		}

		// Token: 0x17006B47 RID: 27463
		// (get) Token: 0x0601669D RID: 91805 RVA: 0x008944DC File Offset: 0x008926DC
		public string HeaderDate
		{
			get
			{
				return this.NavigationProperty.HeaderDate;
			}
		}

		// Token: 0x17006B48 RID: 27464
		// (get) Token: 0x0601669E RID: 91806 RVA: 0x008944E9 File Offset: 0x008926E9
		public string PreviousDate
		{
			get
			{
				return SPHttpUtility.EcmaScriptStringLiteralEncode(this.NavigationProperty.PreviousDate);
			}
		}

		// Token: 0x17006B49 RID: 27465
		// (get) Token: 0x0601669F RID: 91807 RVA: 0x008944FB File Offset: 0x008926FB
		public string PreviousDateVisible
		{
			get
			{
				if (!string.IsNullOrEmpty(this.PreviousDate))
				{
					return "visible";
				}
				return "hidden";
			}
		}

		// Token: 0x17006B4A RID: 27466
		// (get) Token: 0x060166A0 RID: 91808 RVA: 0x00894515 File Offset: 0x00892715
		public string NextDate
		{
			get
			{
				return SPHttpUtility.EcmaScriptStringLiteralEncode(this.NavigationProperty.NextDate);
			}
		}

		// Token: 0x17006B4B RID: 27467
		// (get) Token: 0x060166A1 RID: 91809 RVA: 0x00894527 File Offset: 0x00892727
		public string NextDateVisible
		{
			get
			{
				if (!string.IsNullOrEmpty(this.NextDate))
				{
					return "visible";
				}
				return "hidden";
			}
		}

		// Token: 0x17006B4C RID: 27468
		// (get) Token: 0x060166A2 RID: 91810 RVA: 0x00894541 File Offset: 0x00892741
		// (set) Token: 0x060166A3 RID: 91811 RVA: 0x00894549 File Offset: 0x00892749
		public string ChromeWidth
		{
			get
			{
				return this.m_chromeWidth;
			}
			set
			{
				this.m_chromeWidth = value;
			}
		}

		// Token: 0x17006B4D RID: 27469
		// (get) Token: 0x060166A4 RID: 91812 RVA: 0x00894552 File Offset: 0x00892752
		// (set) Token: 0x060166A5 RID: 91813 RVA: 0x0089455A File Offset: 0x0089275A
		public string ChromeHeight
		{
			get
			{
				return this.m_chromeHeight;
			}
			set
			{
				this.m_chromeHeight = value;
			}
		}

		// Token: 0x17006B4E RID: 27470
		// (get) Token: 0x060166A6 RID: 91814 RVA: 0x00894563 File Offset: 0x00892763
		// (set) Token: 0x060166A7 RID: 91815 RVA: 0x0089456B File Offset: 0x0089276B
		public string Qualifier
		{
			get
			{
				return this.m_qualifier;
			}
			set
			{
				this.m_qualifier = value;
			}
		}

		// Token: 0x0400E562 RID: 58722
		private SPWeb m_Web;

		// Token: 0x0400E563 RID: 58723
		private object m_Obj;

		// Token: 0x0400E564 RID: 58724
		private string m_SelectedDate;

		// Token: 0x0400E565 RID: 58725
		private string m_ViewTypeString;

		// Token: 0x0400E566 RID: 58726
		private string m_ViewGuid;

		// Token: 0x0400E567 RID: 58727
		private string m_ListName;

		// Token: 0x0400E568 RID: 58728
		private DateOptions m_DateOptions;

		// Token: 0x0400E569 RID: 58729
		private DateOptions m_AlternateDateOptions;

		// Token: 0x0400E56A RID: 58730
		private SPContext m_spContext;

		// Token: 0x0400E56B RID: 58731
		private string m_strNewItemFormUrl;

		// Token: 0x0400E56C RID: 58732
		private string m_strDisplayItemFormUrl;

		// Token: 0x0400E56D RID: 58733
		private string m_strEditItemFormUrl;

		// Token: 0x0400E56E RID: 58734
		private string m_chromeWidth;

		// Token: 0x0400E56F RID: 58735
		private string m_chromeHeight;

		// Token: 0x0400E570 RID: 58736
		private string m_qualifier;

		// Token: 0x0400E571 RID: 58737
		private SPCalendarNavigationProperty m_navigation;
	}
}
