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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardEventListDateRangeLabel : SPMobileComponent
{
	private ITemplate m_AllDayCrossTemplate;

	private ITemplate m_AllDaySameTemplate;

	private ITemplate m_SameDayTemplate;

	private ITemplate m_CrossDayTemplate;

	[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
	public ITemplate AllDayCrossTemplate
	{
		get
		{
			return m_AllDayCrossTemplate;
		}
		set
		{
			m_AllDayCrossTemplate = value;
		}
	}

	[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
	public ITemplate AllDaySameTemplate
	{
		get
		{
			return m_AllDaySameTemplate;
		}
		set
		{
			m_AllDaySameTemplate = value;
		}
	}

	[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
	public ITemplate SameDayTemplate
	{
		get
		{
			return m_SameDayTemplate;
		}
		set
		{
			m_SameDayTemplate = value;
		}
	}

	[TemplateContainer(typeof(SPMobileGroupBoardEventListDateRangeContainer))]
	public ITemplate CrossDayTemplate
	{
		get
		{
			return m_CrossDayTemplate;
		}
		set
		{
			m_CrossDayTemplate = value;
		}
	}

	protected virtual bool Time24 => RegionalSettings.Time24;

	protected virtual uint LocaleId => RegionalSettings.LocaleId;

	protected virtual DateOptions DateOptions => GroupBoardUtility.CreateDateOptions(RegionalSettings);

	protected virtual DateTime StartDate
	{
		get
		{
			string internalName = "EventDate";
			return GroupBoardMobileUtility.GetDateTimeFieldValue(Item, internalName);
		}
	}

	protected virtual DateTime EndDate
	{
		get
		{
			string internalName = "EndDate";
			return GroupBoardMobileUtility.GetDateTimeFieldValue(Item, internalName);
		}
	}

	protected virtual bool AllDayEvent
	{
		get
		{
			string fieldName = "fAllDayEvent";
			return SPMobileUtility.GetBooleanFieldValue(Item, fieldName);
		}
	}

	protected virtual string DateFormatString => GroupBoardUtility.GetShortDateFormatString(RegionalSettings);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		DataBind();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		DateOptions dateOptions = DateOptions;
		bool flag = StartDate == DateTime.MinValue;
		bool flag2 = EndDate == DateTime.MinValue;
		if (dateOptions == null || flag || flag2)
		{
			return;
		}
		Controls.Clear();
		SPMobileGroupBoardEventListDateRangeContainer sPMobileGroupBoardEventListDateRangeContainer = null;
		CultureInfo cultureInfo = new CultureInfo((int)LocaleId);
		string startDate = StartDate.ToString(DateFormatString, cultureInfo);
		string endDate = EndDate.ToString(DateFormatString, cultureInfo);
		ITemplate template;
		if (AllDayEvent)
		{
			if (StartDate.Date == EndDate.Date)
			{
				sPMobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListAllDaySameContainer();
				template = AllDaySameTemplate;
			}
			else
			{
				sPMobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListAllDayCrossContainer(startDate, endDate);
				template = AllDayCrossTemplate;
			}
		}
		else
		{
			bool time = Time24;
			string timeStringFromPattern = dateOptions.GetTimeStringFromPattern(StartDate, time);
			string timeStringFromPattern2 = dateOptions.GetTimeStringFromPattern(EndDate, time);
			if (StartDate.Date == EndDate.Date)
			{
				sPMobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListSameDayContainer(timeStringFromPattern, timeStringFromPattern2);
				template = SameDayTemplate;
			}
			else
			{
				sPMobileGroupBoardEventListDateRangeContainer = new SPMobileGroupBoardEventListCrossDayContainer(startDate, timeStringFromPattern, endDate, timeStringFromPattern2);
				template = CrossDayTemplate;
			}
		}
		template.InstantiateIn(sPMobileGroupBoardEventListDateRangeContainer);
		Controls.Add(sPMobileGroupBoardEventListDateRangeContainer);
	}
}
