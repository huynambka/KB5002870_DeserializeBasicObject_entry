using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class LocalMonthInfo
{
	private string m_startDateUtc;

	private string m_endDateUtc;

	private string m_localMonthName;

	private int m_localMonthNumber;

	private string m_localYearName;

	private int m_localYearNumber;

	private string m_localMonthYearString;

	internal string StartDateUtc
	{
		get
		{
			return m_startDateUtc;
		}
		set
		{
			m_startDateUtc = value;
		}
	}

	internal string EndDateUtc
	{
		get
		{
			return m_endDateUtc;
		}
		set
		{
			m_endDateUtc = value;
		}
	}

	internal string LocalMonthName
	{
		get
		{
			return m_localMonthName;
		}
		set
		{
			m_localMonthName = value;
		}
	}

	internal int LocalMonthNumber
	{
		get
		{
			return m_localMonthNumber;
		}
		set
		{
			m_localMonthNumber = value;
		}
	}

	internal string LocalYearName
	{
		get
		{
			return m_localYearName;
		}
		set
		{
			m_localYearName = value;
		}
	}

	internal int LocalYearNumber
	{
		get
		{
			return m_localYearNumber;
		}
		set
		{
			m_localYearNumber = value;
		}
	}

	internal string LocalMonthYearString
	{
		get
		{
			return m_localMonthYearString;
		}
		set
		{
			m_localMonthYearString = value;
		}
	}
}
