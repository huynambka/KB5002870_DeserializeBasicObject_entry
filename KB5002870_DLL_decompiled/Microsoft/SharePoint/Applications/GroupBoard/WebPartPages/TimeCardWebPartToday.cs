using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimeCardWebPartToday : WebControl
{
	private ITimeCard m_timeCard;

	private DateTime m_today;

	private ITemplate m_simpleTemplate;

	private ITemplate m_detailTemplate;

	internal ITimeCard TimeCard
	{
		get
		{
			return m_timeCard;
		}
		set
		{
			m_timeCard = value;
		}
	}

	public DateTime Today
	{
		get
		{
			return m_today;
		}
		set
		{
			m_today = value;
		}
	}

	[TemplateContainer(typeof(TimeCardWebPartTodayContainer))]
	public ITemplate SimpleDayTemplate
	{
		get
		{
			return m_simpleTemplate;
		}
		set
		{
			m_simpleTemplate = value;
		}
	}

	[TemplateContainer(typeof(TimeCardWebPartTodayContainer))]
	public ITemplate DetailDayTemplate
	{
		get
		{
			return m_detailTemplate;
		}
		set
		{
			m_detailTemplate = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		DataBind();
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		ITimeCardSettings timeCardSettings = TimeCardSettings.Create(GroupBoardUtility.TimeCardList.ID);
		ITemplate template = ((!timeCardSettings.CalcDetails) ? SimpleDayTemplate : DetailDayTemplate);
		DateTime today = Today;
		TimeCardWebPartTodayContainer timeCardWebPartTodayContainer = ((!TimeCard.ItemCreated(today)) ? new TimeCardWebPartTodayContainer(today, TimeCard) : new TimeCardWebPartTodayContainer(today, TimeCard, TimeCard.GetItem(today)));
		Controls.Add(timeCardWebPartTodayContainer);
		template.InstantiateIn(timeCardWebPartTodayContainer);
	}
}
