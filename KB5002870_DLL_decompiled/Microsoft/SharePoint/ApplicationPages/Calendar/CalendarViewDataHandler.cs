using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class CalendarViewDataHandler
{
	private string m_viewData;

	private string m_viewType;

	private XElement m_viewDataElement;

	private string m_titleFieldName = string.Empty;

	private string m_subHeadingFieldName = string.Empty;

	private XElement ViewDataElement
	{
		get
		{
			if (m_viewDataElement == null)
			{
				m_viewDataElement = XElement.Load(new StringReader(m_viewData));
			}
			return m_viewDataElement;
		}
	}

	public string TitleFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(m_titleFieldName))
			{
				string typeValue = string.Empty;
				switch (m_viewType)
				{
				case "day":
				case "daygroup":
					typeValue = "CalendarDayTitle";
					break;
				case "week":
				case "weekgroup":
					typeValue = "CalendarWeekTitle";
					break;
				case "month":
					typeValue = "CalendarMonthTitle";
					break;
				}
				m_titleFieldName = GetFieldName(ViewDataElement, typeValue);
				if (string.IsNullOrEmpty(m_titleFieldName))
				{
					m_titleFieldName = "Title";
				}
			}
			return m_titleFieldName;
		}
	}

	public string SubHeadingFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(m_subHeadingFieldName))
			{
				string typeValue = string.Empty;
				switch (m_viewType)
				{
				case "day":
				case "daygroup":
					typeValue = "CalendarDayLocation";
					break;
				case "week":
				case "weekgroup":
					typeValue = "CalendarWeekLocation";
					break;
				}
				m_subHeadingFieldName = GetFieldName(ViewDataElement, typeValue);
			}
			return m_subHeadingFieldName;
		}
	}

	public CalendarViewDataHandler(string viewData, string viewType)
	{
		if (!string.IsNullOrEmpty(viewData))
		{
			m_viewData = viewData;
		}
		else
		{
			m_viewData = string.Empty;
		}
		m_viewType = viewType;
	}

	private string GetFieldName(XElement viewData, string typeValue)
	{
		XElement xElement = (from fieldRef in viewData.Elements()
			where fieldRef.Attribute("Type").Value == typeValue
			select fieldRef).FirstOrDefault();
		string result = string.Empty;
		if (xElement != null)
		{
			result = xElement.Attribute("Name").Value;
		}
		return result;
	}
}
