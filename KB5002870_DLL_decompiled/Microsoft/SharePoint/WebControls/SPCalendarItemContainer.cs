using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarItemContainer : RenderingTemplateContainer
{
	private object m_Obj;

	private string m_strDateTime;

	private string m_strDivCssClass;

	private bool m_bDataBind;

	private int m_tabIndex;

	private string m_MultiLineBreak = string.Empty;

	private bool m_bRecurrenceException;

	private bool m_bRecurrence;

	private string m_strRecurEvent = SPResource.GetString("CalendarRecurEventAltText");

	private string m_strExcepEvent = SPResource.GetString("CalendarExceEventAltText");

	public new bool DataBinding
	{
		get
		{
			return m_bDataBind;
		}
		set
		{
			m_bDataBind = value;
		}
	}

	public new object DataItem
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Obj;
		}
	}

	public string DateTimeString
	{
		get
		{
			return m_strDateTime;
		}
		set
		{
			m_strDateTime = value;
		}
	}

	public string DivClass
	{
		get
		{
			return m_strDivCssClass;
		}
		set
		{
			m_strDivCssClass = value;
		}
	}

	public int TabIndex
	{
		get
		{
			return m_tabIndex;
		}
		set
		{
			m_tabIndex = value;
		}
	}

	public string MultiLineBreak
	{
		get
		{
			return m_MultiLineBreak;
		}
		set
		{
			m_MultiLineBreak = value;
		}
	}

	public string ExceptionExtension
	{
		get
		{
			if (!m_bRecurrenceException)
			{
				return "";
			}
			return "Ex";
		}
	}

	public string ToolTip
	{
		get
		{
			if (!m_bRecurrence)
			{
				return "";
			}
			if (!m_bRecurrenceException)
			{
				return m_strRecurEvent;
			}
			return m_strExcepEvent;
		}
	}

	public bool IsRecurrenceException
	{
		get
		{
			return m_bRecurrenceException;
		}
		set
		{
			m_bRecurrenceException = value;
		}
	}

	public string RecurrenceIconVisible
	{
		get
		{
			if (!m_bRecurrence)
			{
				return "ms-cal-hidden";
			}
			return "";
		}
	}

	public bool IsRecurrence
	{
		get
		{
			return m_bRecurrence;
		}
		set
		{
			m_bRecurrence = value;
		}
	}

	public SPCalendarItemContainer(object obj)
	{
		m_Obj = obj;
		if (m_Obj is ISPCalendarItem iSPCalendarItem)
		{
			m_bRecurrence = iSPCalendarItem.IsRecurrence;
			m_bRecurrenceException = iSPCalendarItem.IsRecurrenceException;
		}
	}
}
