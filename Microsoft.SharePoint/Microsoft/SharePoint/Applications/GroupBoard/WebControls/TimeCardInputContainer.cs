using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200358D RID: 13709
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class TimeCardInputContainer : WebControl, INamingContainer
	{
		// Token: 0x0601FDF0 RID: 130544 RVA: 0x00B0BBFA File Offset: 0x00B09DFA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.EnsureChildControls();
		}

		// Token: 0x0601FDF1 RID: 130545 RVA: 0x00B0BC09 File Offset: 0x00B09E09
		internal TimeCardInputContainer(DateTime date, ITimeCard timeCard, SPItem item)
		{
			this.m_date = date;
			this.m_timeCard = timeCard;
			this.m_item = item;
		}

		// Token: 0x1700A3AA RID: 41898
		// (get) Token: 0x0601FDF2 RID: 130546 RVA: 0x00B0BC26 File Offset: 0x00B09E26
		public DateTime Date
		{
			get
			{
				return this.m_date;
			}
		}

		// Token: 0x1700A3AB RID: 41899
		// (get) Token: 0x0601FDF3 RID: 130547 RVA: 0x00B0BC2E File Offset: 0x00B09E2E
		public bool IsHoliday
		{
			get
			{
				return this.m_timeCard.IsHoliday(this.m_date);
			}
		}

		// Token: 0x1700A3AC RID: 41900
		// (get) Token: 0x0601FDF4 RID: 130548
		public abstract string UpdateJSFuncExpression { get; }

		// Token: 0x0601FDF5 RID: 130549 RVA: 0x00B0BC41 File Offset: 0x00B09E41
		private void EnsureItem()
		{
			if (this.m_item == null)
			{
				this.m_item = this.m_timeCard.CreateItem(this.m_date);
			}
		}

		// Token: 0x1700A3AD RID: 41901
		public string this[string index]
		{
			get
			{
				this.EnsureItem();
				if (!string.IsNullOrEmpty((string)this.m_item[index]))
				{
					return (string)this.m_item[index];
				}
				if (!(index == "Break"))
				{
					return string.Empty;
				}
				if (this.IsHoliday)
				{
					return string.Empty;
				}
				return this.m_timeCard.DefaultBreakTime.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700A3AE RID: 41902
		// (get) Token: 0x0601FDF7 RID: 130551 RVA: 0x00B0BCD7 File Offset: 0x00B09ED7
		public Dictionary<string, HtmlControl> CtrlCache
		{
			get
			{
				if (this.m_ctrlCache == null)
				{
					this.m_ctrlCache = new Dictionary<string, HtmlControl>();
				}
				return this.m_ctrlCache;
			}
		}

		// Token: 0x0601FDF8 RID: 130552 RVA: 0x00B0BCF4 File Offset: 0x00B09EF4
		internal T GetControl<T>(string idName) where T : HtmlControl
		{
			if (this.CtrlCache.ContainsKey(idName))
			{
				return (T)((object)this.CtrlCache[idName]);
			}
			this.EnsureChildControls();
			this.CtrlCache[idName] = (HtmlControl)this.FindControl(idName);
			return (T)((object)this.CtrlCache[idName]);
		}

		// Token: 0x0601FDF9 RID: 130553 RVA: 0x00B0BD50 File Offset: 0x00B09F50
		internal virtual void OnChangeText(object sender, EventArgs args, string fieldName, string idName)
		{
			this.EnsureItem();
			this.m_dirty = true;
			this.m_item[fieldName] = this.GetControl<HtmlInputText>(idName).Value;
		}

		// Token: 0x0601FDFA RID: 130554 RVA: 0x00B0BD78 File Offset: 0x00B09F78
		internal virtual void OnChangeHidden(object sender, EventArgs args, string fieldName, string idName)
		{
			this.EnsureItem();
			this.m_dirty = true;
			this.m_item[fieldName] = this.GetControl<HtmlInputHidden>(idName).Value;
		}

		// Token: 0x0601FDFB RID: 130555 RVA: 0x00B0BDA0 File Offset: 0x00B09FA0
		internal virtual void OnChangeSelect(object sender, EventArgs args, string fieldName, string idName)
		{
			this.EnsureItem();
			this.m_dirty = true;
			HtmlSelect control = this.GetControl<HtmlSelect>(idName);
			this.m_item[fieldName] = control.Items[control.SelectedIndex].Text;
		}

		// Token: 0x0601FDFC RID: 130556 RVA: 0x00B0BDE5 File Offset: 0x00B09FE5
		private void UpdateItem()
		{
			if (this.m_dirty)
			{
				GroupBoardUtility.Assert(this.m_item != null);
				this.m_item.Update();
				this.m_dirty = false;
			}
		}

		// Token: 0x0601FDFD RID: 130557 RVA: 0x00B0BE12 File Offset: 0x00B0A012
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnDataBinding(EventArgs e)
		{
			this.UpdateItem();
			base.OnDataBinding(e);
		}

		// Token: 0x0601FDFE RID: 130558 RVA: 0x00B0BE21 File Offset: 0x00B0A021
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.UpdateItem();
			base.OnPreRender(e);
		}

		// Token: 0x0601FDFF RID: 130559 RVA: 0x00B0BE30 File Offset: 0x00B0A030
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.RenderContents(writer);
		}

		// Token: 0x0601FE00 RID: 130560 RVA: 0x00B0BE3C File Offset: 0x00B0A03C
		private static void SelectText(HtmlSelect select, string text)
		{
			ListItem listItem = select.Items.FindByText(text);
			if (listItem != null)
			{
				ListItem listItem2 = select.Items[select.SelectedIndex];
				GroupBoardUtility.Assert(listItem2 != null);
				if (listItem != listItem2)
				{
					listItem.Selected = true;
					listItem2.Selected = false;
				}
			}
		}

		// Token: 0x0601FE01 RID: 130561 RVA: 0x00B0BE8C File Offset: 0x00B0A08C
		private void InitSelect(string selectId, string fieldName)
		{
			HtmlSelect control = this.GetControl<HtmlSelect>(selectId);
			this.EnsureItem();
			if (!string.IsNullOrEmpty((string)this.m_item[fieldName]))
			{
				TimeCardInputContainer.SelectText(control, (string)this.m_item[fieldName]);
			}
		}

		// Token: 0x0601FE02 RID: 130562 RVA: 0x00B0BED6 File Offset: 0x00B0A0D6
		private void InitVacation()
		{
			this.InitSelect("Vacation", "Vacation");
		}

		// Token: 0x0601FE03 RID: 130563 RVA: 0x00B0BEE8 File Offset: 0x00B0A0E8
		private void InitPatternOfVacation()
		{
			this.InitSelect("PatternOfVacation", "NumberOfVacation");
		}

		// Token: 0x0601FE04 RID: 130564 RVA: 0x00B0BEFC File Offset: 0x00B0A0FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			TimeCardEventContext timeCardEventContext = new TimeCardEventContext(this, "Start", "Start");
			timeCardEventContext.RegisterTextEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "Out", "Out");
			timeCardEventContext.RegisterTextEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "In", "In");
			timeCardEventContext.RegisterTextEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "End", "End");
			timeCardEventContext.RegisterTextEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "Break", "Break");
			timeCardEventContext.RegisterTextEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "Vacation", "Vacation");
			timeCardEventContext.RegisterSelectEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "PatternOfVacation", "NumberOfVacation");
			timeCardEventContext.RegisterSelectEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "WorkingHourHiddenText", "ScheduledWork");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "OvertimeWorkHiddenText", "Overtime");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "LateNightWorkHiddenText", "NightWork");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "LateWorkHiddenText", "Late");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "EarlyWorkHiddenText", "LeaveEarly");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "PrivateOutOfOfficeHiddenText", "Oof");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "HolidayWorkHiddenText", "HolidayWork");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "HolidayAndLateNightWorkHiddenText", "HolidayNightWork");
			timeCardEventContext.RegisterHiddenEventHandler();
			timeCardEventContext = new TimeCardEventContext(this, "Comments", "Comments");
			timeCardEventContext.RegisterTextEventHandler();
			this.InitVacation();
			this.InitPatternOfVacation();
		}

		// Token: 0x04019FDD RID: 106461
		private DateTime m_date;

		// Token: 0x04019FDE RID: 106462
		private SPItem m_item;

		// Token: 0x04019FDF RID: 106463
		private ITimeCard m_timeCard;

		// Token: 0x04019FE0 RID: 106464
		private bool m_dirty;

		// Token: 0x04019FE1 RID: 106465
		private Dictionary<string, HtmlControl> m_ctrlCache;
	}
}
