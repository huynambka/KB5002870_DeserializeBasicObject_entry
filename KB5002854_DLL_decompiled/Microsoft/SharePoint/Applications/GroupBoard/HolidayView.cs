namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class HolidayView
{
	private string m_title;

	private string m_id;

	public string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	public string Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	public HolidayView(string id, string title)
	{
		m_id = id;
		m_title = title;
	}
}
