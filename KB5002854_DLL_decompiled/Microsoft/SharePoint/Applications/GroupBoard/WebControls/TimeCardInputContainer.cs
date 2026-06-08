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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TimeCardInputContainer : WebControl, INamingContainer
{
	private DateTime m_date;

	private SPItem m_item;

	private ITimeCard m_timeCard;

	private bool m_dirty;

	private Dictionary<string, HtmlControl> m_ctrlCache;

	public DateTime Date => m_date;

	public bool IsHoliday => m_timeCard.IsHoliday(m_date);

	public abstract string UpdateJSFuncExpression { get; }

	public string this[string index]
	{
		get
		{
			EnsureItem();
			if (string.IsNullOrEmpty((string)m_item[index]))
			{
				if (index == "Break")
				{
					if (IsHoliday)
					{
						return string.Empty;
					}
					return m_timeCard.DefaultBreakTime.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			}
			return (string)m_item[index];
		}
	}

	public Dictionary<string, HtmlControl> CtrlCache
	{
		get
		{
			if (m_ctrlCache == null)
			{
				m_ctrlCache = new Dictionary<string, HtmlControl>();
			}
			return m_ctrlCache;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	internal TimeCardInputContainer(DateTime date, ITimeCard timeCard, SPItem item)
	{
		m_date = date;
		m_timeCard = timeCard;
		m_item = item;
	}

	private void EnsureItem()
	{
		if (m_item == null)
		{
			m_item = m_timeCard.CreateItem(m_date);
		}
	}

	internal T GetControl<T>(string idName) where T : HtmlControl
	{
		if (CtrlCache.ContainsKey(idName))
		{
			return (T)CtrlCache[idName];
		}
		EnsureChildControls();
		CtrlCache[idName] = (HtmlControl)FindControl(idName);
		return (T)CtrlCache[idName];
	}

	internal virtual void OnChangeText(object sender, EventArgs args, string fieldName, string idName)
	{
		EnsureItem();
		m_dirty = true;
		m_item[fieldName] = GetControl<HtmlInputText>(idName).Value;
	}

	internal virtual void OnChangeHidden(object sender, EventArgs args, string fieldName, string idName)
	{
		EnsureItem();
		m_dirty = true;
		m_item[fieldName] = GetControl<HtmlInputHidden>(idName).Value;
	}

	internal virtual void OnChangeSelect(object sender, EventArgs args, string fieldName, string idName)
	{
		EnsureItem();
		m_dirty = true;
		HtmlSelect control = GetControl<HtmlSelect>(idName);
		m_item[fieldName] = control.Items[control.SelectedIndex].Text;
	}

	private void UpdateItem()
	{
		if (m_dirty)
		{
			GroupBoardUtility.Assert(m_item != null);
			m_item.Update();
			m_dirty = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDataBinding(EventArgs e)
	{
		UpdateItem();
		base.OnDataBinding(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		UpdateItem();
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.RenderContents(writer);
	}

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

	private void InitSelect(string selectId, string fieldName)
	{
		HtmlSelect control = GetControl<HtmlSelect>(selectId);
		EnsureItem();
		if (!string.IsNullOrEmpty((string)m_item[fieldName]))
		{
			SelectText(control, (string)m_item[fieldName]);
		}
	}

	private void InitVacation()
	{
		InitSelect("Vacation", "Vacation");
	}

	private void InitPatternOfVacation()
	{
		InitSelect("PatternOfVacation", "NumberOfVacation");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		TimeCardEventContext timeCardEventContext = null;
		timeCardEventContext = new TimeCardEventContext(this, "Start", "Start");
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
		InitVacation();
		InitPatternOfVacation();
	}
}
