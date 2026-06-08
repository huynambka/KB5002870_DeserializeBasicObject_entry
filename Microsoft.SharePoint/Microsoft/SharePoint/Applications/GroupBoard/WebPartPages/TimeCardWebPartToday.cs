using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x0200359C RID: 13724
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class TimeCardWebPartToday : WebControl
	{
		// Token: 0x1700A3E3 RID: 41955
		// (get) Token: 0x0601FE96 RID: 130710 RVA: 0x00B0EC69 File Offset: 0x00B0CE69
		// (set) Token: 0x0601FE97 RID: 130711 RVA: 0x00B0EC71 File Offset: 0x00B0CE71
		internal ITimeCard TimeCard
		{
			get
			{
				return this.m_timeCard;
			}
			set
			{
				this.m_timeCard = value;
			}
		}

		// Token: 0x1700A3E4 RID: 41956
		// (get) Token: 0x0601FE98 RID: 130712 RVA: 0x00B0EC7A File Offset: 0x00B0CE7A
		// (set) Token: 0x0601FE99 RID: 130713 RVA: 0x00B0EC82 File Offset: 0x00B0CE82
		public DateTime Today
		{
			get
			{
				return this.m_today;
			}
			set
			{
				this.m_today = value;
			}
		}

		// Token: 0x0601FE9A RID: 130714 RVA: 0x00B0EC8B File Offset: 0x00B0CE8B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.EnsureChildControls();
		}

		// Token: 0x0601FE9B RID: 130715 RVA: 0x00B0EC9A File Offset: 0x00B0CE9A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.DataBind();
			base.OnPreRender(e);
		}

		// Token: 0x1700A3E5 RID: 41957
		// (get) Token: 0x0601FE9C RID: 130716 RVA: 0x00B0ECA9 File Offset: 0x00B0CEA9
		// (set) Token: 0x0601FE9D RID: 130717 RVA: 0x00B0ECB1 File Offset: 0x00B0CEB1
		[TemplateContainer(typeof(TimeCardWebPartTodayContainer))]
		public ITemplate SimpleDayTemplate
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

		// Token: 0x1700A3E6 RID: 41958
		// (get) Token: 0x0601FE9E RID: 130718 RVA: 0x00B0ECBA File Offset: 0x00B0CEBA
		// (set) Token: 0x0601FE9F RID: 130719 RVA: 0x00B0ECC2 File Offset: 0x00B0CEC2
		[TemplateContainer(typeof(TimeCardWebPartTodayContainer))]
		public ITemplate DetailDayTemplate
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

		// Token: 0x0601FEA0 RID: 130720 RVA: 0x00B0ECCC File Offset: 0x00B0CECC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			ITimeCardSettings timeCardSettings = TimeCardSettings.Create(GroupBoardUtility.TimeCardList.ID);
			ITemplate template;
			if (timeCardSettings.CalcDetails)
			{
				template = this.DetailDayTemplate;
			}
			else
			{
				template = this.SimpleDayTemplate;
			}
			DateTime today = this.Today;
			TimeCardWebPartTodayContainer timeCardWebPartTodayContainer;
			if (this.TimeCard.ItemCreated(today))
			{
				timeCardWebPartTodayContainer = new TimeCardWebPartTodayContainer(today, this.TimeCard, this.TimeCard.GetItem(today));
			}
			else
			{
				timeCardWebPartTodayContainer = new TimeCardWebPartTodayContainer(today, this.TimeCard);
			}
			this.Controls.Add(timeCardWebPartTodayContainer);
			template.InstantiateIn(timeCardWebPartTodayContainer);
		}

		// Token: 0x0401A00B RID: 106507
		private ITimeCard m_timeCard;

		// Token: 0x0401A00C RID: 106508
		private DateTime m_today;

		// Token: 0x0401A00D RID: 106509
		private ITemplate m_simpleTemplate;

		// Token: 0x0401A00E RID: 106510
		private ITemplate m_detailTemplate;
	}
}
