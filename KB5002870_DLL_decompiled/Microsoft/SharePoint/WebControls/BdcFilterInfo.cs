namespace Microsoft.SharePoint.WebControls;

public class BdcFilterInfo
{
	private string m_sName;

	private string m_sDisplayName;

	private string m_sFilterType;

	private string m_sValue;

	public string Name
	{
		get
		{
			return m_sName;
		}
		set
		{
			m_sName = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return m_sDisplayName;
		}
		set
		{
			m_sDisplayName = value;
		}
	}

	public string FilterType
	{
		get
		{
			return m_sFilterType;
		}
		set
		{
			m_sFilterType = value;
		}
	}

	public string Value
	{
		get
		{
			return m_sValue;
		}
		set
		{
			m_sValue = value;
		}
	}
}
