namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class TimecardV4Property : IGbwListProperty
{
	private const string c_prefix = "GbwTCSetting$";

	private SPList m_list;

	public string this[string key]
	{
		get
		{
			return (string)m_list.RootFolder.Properties["GbwTCSetting$" + key];
		}
		set
		{
			m_list.RootFolder.Properties["GbwTCSetting$" + key] = value;
		}
	}

	public TimecardV4Property(SPList list)
	{
		m_list = list;
	}

	public void Update()
	{
		m_list.RootFolder.Update();
	}
}
