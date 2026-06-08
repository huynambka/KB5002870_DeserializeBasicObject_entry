using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034FA RID: 13562
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListDateRangeLabel : SPMobileComponent
	{
		// Token: 0x1700A2A6 RID: 41638
		// (get) Token: 0x0601F9AE RID: 129454 RVA: 0x00AF7AF5 File Offset: 0x00AF5CF5
		// (set) Token: 0x0601F9AF RID: 129455 RVA: 0x00AF7AFD File Offset: 0x00AF5CFD
		[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
		public ITemplate AllDayCrossTemplate
		{
			get
			{
				return this.m_AllDayCrossTemplate;
			}
			set
			{
				this.m_AllDayCrossTemplate = value;
			}
		}

		// Token: 0x1700A2A7 RID: 41639
		// (get) Token: 0x0601F9B0 RID: 129456 RVA: 0x00AF7B06 File Offset: 0x00AF5D06
		// (set) Token: 0x0601F9B1 RID: 129457 RVA: 0x00AF7B0E File Offset: 0x00AF5D0E
		[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
		public ITemplate AllDaySameTemplate
		{
			get
			{
				return this.m_AllDaySameTemplate;
			}
			set
			{
				this.m_AllDaySameTemplate = value;
			}
		}

		// Token: 0x1700A2A8 RID: 41640
		// (get) Token: 0x0601F9B2 RID: 129458 RVA: 0x00AF7B17 File Offset: 0x00AF5D17
		// (set) Token: 0x0601F9B3 RID: 129459 RVA: 0x00AF7B1F File Offset: 0x00AF5D1F
		[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
		public ITemplate SameDayTemplate
		{
			get
			{
				return this.m_SameDayTemplate;
			}
			set
			{
				this.m_SameDayTemplate = value;
			}
		}

		// Token: 0x1700A2A9 RID: 41641
		// (get) Token: 0x0601F9B4 RID: 129460 RVA: 0x00AF7B28 File Offset: 0x00AF5D28
		// (set) Token: 0x0601F9B5 RID: 129461 RVA: 0x00AF7B30 File Offset: 0x00AF5D30
		[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
		public ITemplate CrossDayTemplate
		{
			get
			{
				return this.m_CrossDayTemplate;
			}
			set
			{
				this.m_CrossDayTemplate = value;
			}
		}

		// Token: 0x0601F9B6 RID: 129462 RVA: 0x00AF7B39 File Offset: 0x00AF5D39
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.DataBind();
		}

		// Token: 0x0601F9B7 RID: 129463 RVA: 0x00AF7B48 File Offset: 0x00AF5D48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			DateOptions dateOptions = this.DateOptions;
			bool flag = this.StartDate == DateTime.MinValue;
			bool flag2 = this.EndDate == DateTime.MinValue;
			if (dateOptions == null || flag || flag2)
			{
				return;
			}
			this.Controls.Clear();
			CultureInfo cultureInfo = new CultureInfo((int)this.LocaleId);
			string text = this.StartDate.ToString(this.DateFormatString, cultureInfo);
			string text2 = this.EndDate.ToString(this.DateFormatString, cultureInfo);
			SPMobileGroupBoardEventListDateRangeContainer spmobileGroupBoardEventListDateRangeContainer;
			ITemplate template;
			if (this.AllDayEvent)
			{
				if (this.StartDate.Date == this.EndDate.Date)
				{
					spmobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListAllDaySameContainer();
					template = this.AllDaySameTemplate;
				}
				else
				{
					spmobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListAllDayCrossContainer(text, text2);
					template = this.AllDayCrossTemplate;
				}
			}
			else
			{
				bool time = this.Time24;
				string timeStringFromPattern = dateOptions.GetTimeStringFromPattern(this.StartDate, time);
				string timeStringFromPattern2 = dateOptions.GetTimeStringFromPattern(this.EndDate, time);
				if (this.StartDate.Date == this.EndDate.Date)
				{
					spmobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListSameDayContainer(timeStringFromPattern, timeStringFromPattern2);
					template = this.SameDayTemplate;
				}
				else
				{
					spmobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListCrossDayContainer(text, timeStringFromPattern, text2, timeStringFromPattern2);
					template = this.CrossDayTemplate;
				}
			}
			template.InstantiateIn(spmobileGroupBoardEventListDateRangeContainer);
			this.Controls.Add(spmobileGroupBoardEventListDateRangeContainer);
		}

		// Token: 0x1700A2AA RID: 41642
		// (get) Token: 0x0601F9B8 RID: 129464 RVA: 0x00AF7CB8 File Offset: 0x00AF5EB8
		protected virtual bool Time24
		{
			get
			{
				return this.RegionalSettings.Time24;
			}
		}

		// Token: 0x1700A2AB RID: 41643
		// (get) Token: 0x0601F9B9 RID: 129465 RVA: 0x00AF7CD2 File Offset: 0x00AF5ED2
		protected virtual uint LocaleId
		{
			get
			{
				return this.RegionalSettings.LocaleId;
			}
		}

		// Token: 0x1700A2AC RID: 41644
		// (get) Token: 0x0601F9BA RID: 129466 RVA: 0x00AF7CE0 File Offset: 0x00AF5EE0
		protected virtual DateOptions DateOptions
		{
			get
			{
				return GroupBoardUtility.CreateDateOptions(this.RegionalSettings);
			}
		}

		// Token: 0x1700A2AD RID: 41645
		// (get) Token: 0x0601F9BB RID: 129467 RVA: 0x00AF7CFC File Offset: 0x00AF5EFC
		protected virtual DateTime StartDate
		{
			get
			{
				string text = "EventDate";
				return GroupBoardMobileUtility.GetDateTimeFieldValue(this.Item, text);
			}
		}

		// Token: 0x1700A2AE RID: 41646
		// (get) Token: 0x0601F9BC RID: 129468 RVA: 0x00AF7D1C File Offset: 0x00AF5F1C
		protected virtual DateTime EndDate
		{
			get
			{
				string text = "EndDate";
				return GroupBoardMobileUtility.GetDateTimeFieldValue(this.Item, text);
			}
		}

		// Token: 0x1700A2AF RID: 41647
		// (get) Token: 0x0601F9BD RID: 129469 RVA: 0x00AF7D3C File Offset: 0x00AF5F3C
		protected virtual bool AllDayEvent
		{
			get
			{
				string text = "fAllDayEvent";
				return SPMobileUtility.GetBooleanFieldValue(this.Item, text);
			}
		}

		// Token: 0x1700A2B0 RID: 41648
		// (get) Token: 0x0601F9BE RID: 129470 RVA: 0x00AF7D5B File Offset: 0x00AF5F5B
		protected virtual string DateFormatString
		{
			get
			{
				return GroupBoardUtility.GetShortDateFormatString(this.RegionalSettings);
			}
		}

		// Token: 0x04019E1D RID: 106013
		private ITemplate m_AllDayCrossTemplate;

		// Token: 0x04019E1E RID: 106014
		private ITemplate m_AllDaySameTemplate;

		// Token: 0x04019E1F RID: 106015
		private ITemplate m_SameDayTemplate;

		// Token: 0x04019E20 RID: 106016
		private ITemplate m_CrossDayTemplate;
	}
}
