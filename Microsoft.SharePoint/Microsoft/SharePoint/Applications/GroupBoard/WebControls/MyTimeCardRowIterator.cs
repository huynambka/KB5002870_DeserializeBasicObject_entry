using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200358F RID: 13711
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyTimeCardRowIterator : WebControl
	{
		// Token: 0x1700A3B3 RID: 41907
		// (get) Token: 0x0601FE0C RID: 130572 RVA: 0x00B0C0F8 File Offset: 0x00B0A2F8
		public DateTime StartDate
		{
			get
			{
				return this.Range.StartDate;
			}
		}

		// Token: 0x1700A3B4 RID: 41908
		// (get) Token: 0x0601FE0D RID: 130573 RVA: 0x00B0C105 File Offset: 0x00B0A305
		public DateTime EndDate
		{
			get
			{
				return this.Range.EndDate;
			}
		}

		// Token: 0x0601FE0E RID: 130574 RVA: 0x00B0C112 File Offset: 0x00B0A312
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x0601FE0F RID: 130575 RVA: 0x00B0C121 File Offset: 0x00B0A321
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.DataBind();
			base.OnPreRender(e);
		}

		// Token: 0x0601FE10 RID: 130576 RVA: 0x00B0C130 File Offset: 0x00B0A330
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.RenderContents(writer);
		}

		// Token: 0x1700A3B5 RID: 41909
		// (get) Token: 0x0601FE11 RID: 130577 RVA: 0x00B0C139 File Offset: 0x00B0A339
		// (set) Token: 0x0601FE12 RID: 130578 RVA: 0x00B0C141 File Offset: 0x00B0A341
		[TemplateContainer(typeof(MyTimeCardRow))]
		public ITemplate SimpleRowTemplate
		{
			get
			{
				return this.m_simpleTemplate;
			}
			set
			{
				this.m_simpleTemplate = value;
			}
		}

		// Token: 0x1700A3B6 RID: 41910
		// (get) Token: 0x0601FE13 RID: 130579 RVA: 0x00B0C14A File Offset: 0x00B0A34A
		// (set) Token: 0x0601FE14 RID: 130580 RVA: 0x00B0C152 File Offset: 0x00B0A352
		[TemplateContainer(typeof(MyTimeCardRow))]
		public ITemplate DetailRowTemplate
		{
			get
			{
				return this.m_detailTemplate;
			}
			set
			{
				this.m_detailTemplate = value;
			}
		}

		// Token: 0x1700A3B7 RID: 41911
		// (get) Token: 0x0601FE15 RID: 130581 RVA: 0x00B0C15B File Offset: 0x00B0A35B
		// (set) Token: 0x0601FE16 RID: 130582 RVA: 0x00B0C181 File Offset: 0x00B0A381
		internal ITimeCardSettings Settings
		{
			get
			{
				if (this.m_settings == null)
				{
					this.m_settings = TimeCardSettings.Create(this.TCList.ID);
				}
				return this.m_settings;
			}
			set
			{
				this.m_settings = value;
			}
		}

		// Token: 0x1700A3B8 RID: 41912
		// (get) Token: 0x0601FE17 RID: 130583 RVA: 0x00B0C18A File Offset: 0x00B0A38A
		protected virtual SPList TCList
		{
			get
			{
				return GroupBoardUtility.TimeCardList;
			}
		}

		// Token: 0x1700A3B9 RID: 41913
		// (get) Token: 0x0601FE18 RID: 130584 RVA: 0x00B0C191 File Offset: 0x00B0A391
		// (set) Token: 0x0601FE19 RID: 130585 RVA: 0x00B0C1C5 File Offset: 0x00B0A3C5
		internal TimeCardContext TCContext
		{
			get
			{
				if (this.m_context == null)
				{
					this.m_context = new TimeCardContext(SPAlternateUrl.ContextUri.AbsolutePath, HttpContext.Current.Request.QueryString);
				}
				return this.m_context;
			}
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x1700A3BA RID: 41914
		// (get) Token: 0x0601FE1A RID: 130586 RVA: 0x00B0C1CE File Offset: 0x00B0A3CE
		// (set) Token: 0x0601FE1B RID: 130587 RVA: 0x00B0C204 File Offset: 0x00B0A404
		internal ITimeCardRange Range
		{
			get
			{
				if (this.m_range == null)
				{
					this.m_range = new ConcreteTimeCardRange(this.TCContext.QueryDate(), MyTimeCardRowIterator.DateOptions, this.Settings.EndOfMonth);
				}
				return this.m_range;
			}
			set
			{
				this.m_range = value;
			}
		}

		// Token: 0x1700A3BB RID: 41915
		// (get) Token: 0x0601FE1C RID: 130588 RVA: 0x00B0C210 File Offset: 0x00B0A410
		// (set) Token: 0x0601FE1D RID: 130589 RVA: 0x00B0C27F File Offset: 0x00B0A47F
		internal ITimeCard TimeCard
		{
			get
			{
				if (this.m_timeCard == null)
				{
					TimeCardQuery timeCardQuery = new TimeCardQuery(this.m_range.StartDate, this.m_range.EndDate);
					this.m_timeCard = new TimeCard(this.TCList, Holidays.CreateWithViewId(this.Settings.NonWorkingDaysView), this.Settings, timeCardQuery.Query);
					this.m_timeCard.Setup();
				}
				return this.m_timeCard;
			}
			set
			{
				this.m_timeCard = value;
			}
		}

		// Token: 0x0601FE1E RID: 130590 RVA: 0x00B0C288 File Offset: 0x00B0A488
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			ITemplate template;
			if (this.Settings.CalcDetails)
			{
				template = this.DetailRowTemplate;
			}
			else
			{
				template = this.SimpleRowTemplate;
			}
			DateTime endDate = this.EndDate;
			DateTime startDate = this.StartDate;
			DateOptions dateOptions = MyTimeCardRowIterator.DateOptions;
			SimpleDate simpleDate = new SimpleDate(startDate.Year, startDate.Month, startDate.Day);
			int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
			string[] daysAbbreviation = dateOptions.GetDaysAbbreviation();
			DateTime dateTime = startDate;
			while (dateTime <= endDate)
			{
				int num2 = (num + 1) % 7;
				SimpleDate simpleDate2 = default(SimpleDate);
				SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, num, ref simpleDate2, dateOptions.HijriAdjustment);
				MyTimeCardRow myTimeCardRow;
				if (this.TimeCard.ItemCreated(dateTime))
				{
					myTimeCardRow = new MyTimeCardRow(simpleDate2.Day, daysAbbreviation[num2], dateTime, this.TimeCard, this.TimeCard.GetItem(dateTime));
				}
				else
				{
					myTimeCardRow = new MyTimeCardRow(simpleDate2.Day, daysAbbreviation[num2], dateTime, this.TimeCard);
				}
				this.Controls.Add(myTimeCardRow);
				template.InstantiateIn(myTimeCardRow);
				dateTime = dateTime.AddDays(1.0);
				num++;
			}
		}

		// Token: 0x1700A3BC RID: 41916
		// (get) Token: 0x0601FE1F RID: 130591 RVA: 0x00B0C3B4 File Offset: 0x00B0A5B4
		private static DateOptions DateOptions
		{
			get
			{
				return SPContext.Current.RegionalSettings.DateOptions;
			}
		}

		// Token: 0x04019FE4 RID: 106468
		private ITemplate m_simpleTemplate;

		// Token: 0x04019FE5 RID: 106469
		private ITemplate m_detailTemplate;

		// Token: 0x04019FE6 RID: 106470
		private ITimeCardSettings m_settings;

		// Token: 0x04019FE7 RID: 106471
		private TimeCardContext m_context;

		// Token: 0x04019FE8 RID: 106472
		private ITimeCardRange m_range;

		// Token: 0x04019FE9 RID: 106473
		private ITimeCard m_timeCard;
	}
}
