using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Serializable]
public class CBSRequestMessage
{
	private Guid m_olapDatabaseUid;

	private string m_ASServerName;

	private string m_ASDBName;

	private string m_ASDatabaseDescription;

	private string m_ASExtraNetAddress;

	private int m_iRangeChoice;

	private int m_iPastNum;

	private int m_iPastUnit;

	private int m_iNextNum;

	private int m_iNextUnit;

	private DateTime m_dtFromDate;

	private DateTime m_dtToDate;

	private bool m_bHighPriority;

	public Guid cbsSettingUid
	{
		get
		{
			return m_olapDatabaseUid;
		}
		set
		{
			m_olapDatabaseUid = value;
		}
	}

	public string ASServerName
	{
		get
		{
			return m_ASServerName;
		}
		set
		{
			m_ASServerName = value;
		}
	}

	public string ASDBName
	{
		get
		{
			return m_ASDBName;
		}
		set
		{
			m_ASDBName = value;
		}
	}

	public string ASDatabaseDescription
	{
		get
		{
			return m_ASDatabaseDescription;
		}
		set
		{
			m_ASDatabaseDescription = value;
		}
	}

	public string ASExtraNetAddress
	{
		get
		{
			return m_ASExtraNetAddress;
		}
		set
		{
			m_ASExtraNetAddress = value;
		}
	}

	public int iRangeChoice
	{
		get
		{
			return m_iRangeChoice;
		}
		set
		{
			m_iRangeChoice = value;
		}
	}

	public int iPastNum
	{
		get
		{
			return m_iPastNum;
		}
		set
		{
			m_iPastNum = value;
		}
	}

	public int iPastUnit
	{
		get
		{
			return m_iPastUnit;
		}
		set
		{
			m_iPastUnit = value;
		}
	}

	public int iNextNum
	{
		get
		{
			return m_iNextNum;
		}
		set
		{
			m_iNextNum = value;
		}
	}

	public int iNextUnit
	{
		get
		{
			return m_iNextUnit;
		}
		set
		{
			m_iNextUnit = value;
		}
	}

	public DateTime dtFromDate
	{
		get
		{
			return m_dtFromDate;
		}
		set
		{
			m_dtFromDate = value;
		}
	}

	public DateTime dtToDate
	{
		get
		{
			return m_dtToDate;
		}
		set
		{
			m_dtToDate = value;
		}
	}

	public bool bHighPriority
	{
		get
		{
			return m_bHighPriority;
		}
		set
		{
			m_bHighPriority = value;
		}
	}

	public void ValidateRequest()
	{
		switch (m_iRangeChoice)
		{
		case 2:
			if (m_dtFromDate >= m_dtToDate)
			{
				throw new ArgumentException("The date range is invalid. The start date is after the end date");
			}
			break;
		case 0:
		case 1:
			break;
		}
	}

	public override string ToString()
	{
		return string.Concat("Setting UID=", cbsSettingUid, " ASServerName=", ASServerName, " ASDBName=", ASDBName, " ASExtraNetAddress=", ASExtraNetAddress, " RangeChoice=", iRangeChoice, " PastNum=", iPastNum, " PastUnit=", iPastUnit, " NextNum=", iNextNum, " NextUnit=", iNextUnit, " FromDate=", dtFromDate, " ToDate=", dtToDate, " HighPriority=", bHighPriority);
	}
}
