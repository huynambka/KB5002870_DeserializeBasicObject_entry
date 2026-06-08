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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyTimeCardRowIterator : WebControl
{
	private ITemplate m_simpleTemplate;

	private ITemplate m_detailTemplate;

	private ITimeCardSettings m_settings;

	private TimeCardContext m_context;

	private ITimeCardRange m_range;

	private ITimeCard m_timeCard;

	public DateTime StartDate => Range.StartDate;

	public DateTime EndDate => Range.EndDate;

	[TemplateContainer(typeof(MyTimeCardRow))]
	public ITemplate SimpleRowTemplate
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

	[TemplateContainer(typeof(MyTimeCardRow))]
	public ITemplate DetailRowTemplate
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

	internal ITimeCardSettings Settings
	{
		get
		{
			if (m_settings == null)
			{
				m_settings = TimeCardSettings.Create(TCList.ID);
			}
			return m_settings;
		}
		set
		{
			m_settings = value;
		}
	}

	protected virtual SPList TCList => GroupBoardUtility.TimeCardList;

	internal TimeCardContext TCContext
	{
		get
		{
			if (m_context == null)
			{
				m_context = new TimeCardContext(SPAlternateUrl.ContextUri.AbsolutePath, HttpContext.Current.Request.QueryString);
			}
			return m_context;
		}
		set
		{
			m_context = value;
		}
	}

	internal ITimeCardRange Range
	{
		get
		{
			if (m_range == null)
			{
				m_range = new ConcreteTimeCardRange(TCContext.QueryDate(), DateOptions, Settings.EndOfMonth);
			}
			return m_range;
		}
		set
		{
			m_range = value;
		}
	}

	internal ITimeCard TimeCard
	{
		get
		{
			if (m_timeCard == null)
			{
				TimeCardQuery timeCardQuery = new TimeCardQuery(m_range.StartDate, m_range.EndDate);
				m_timeCard = new TimeCard(TCList, Holidays.CreateWithViewId(Settings.NonWorkingDaysView), Settings, timeCardQuery.Query);
				m_timeCard.Setup();
			}
			return m_timeCard;
		}
		set
		{
			m_timeCard = value;
		}
	}

	private static DateOptions DateOptions => SPContext.Current.RegionalSettings.DateOptions;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		DataBind();
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.RenderContents(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		ITemplate template = ((!Settings.CalcDetails) ? SimpleRowTemplate : DetailRowTemplate);
		DateTime endDate = EndDate;
		DateTime startDate = StartDate;
		DateOptions dateOptions = DateOptions;
		SimpleDate di = new SimpleDate(startDate.Year, startDate.Month, startDate.Day);
		int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
		string[] daysAbbreviation = dateOptions.GetDaysAbbreviation();
		DateTime dateTime = startDate;
		while (dateTime <= endDate)
		{
			int num2 = (num + 1) % 7;
			SimpleDate di2 = default(SimpleDate);
			SPIntlCal.JulianDayToLocal(dateOptions.CalendarType, num, ref di2, dateOptions.HijriAdjustment);
			MyTimeCardRow myTimeCardRow = ((!TimeCard.ItemCreated(dateTime)) ? new MyTimeCardRow(di2.Day, daysAbbreviation[num2], dateTime, TimeCard) : new MyTimeCardRow(di2.Day, daysAbbreviation[num2], dateTime, TimeCard, TimeCard.GetItem(dateTime)));
			Controls.Add(myTimeCardRow);
			template.InstantiateIn(myTimeCardRow);
			dateTime = dateTime.AddDays(1.0);
			num++;
		}
	}
}
