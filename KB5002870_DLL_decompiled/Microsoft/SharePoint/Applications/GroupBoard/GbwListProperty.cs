namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class GbwListProperty : IGbwListProperty
{
	private const string c_separator = "$";

	private const string c_prefix = "GbwTCSetting$";

	private SPWeb m_web;

	private string m_guid;

	private SPWeb Web => m_web;

	public string this[string key]
	{
		get
		{
			return Web.Properties["GbwTCSetting$" + m_guid + "$" + key];
		}
		set
		{
			Web.Properties["GbwTCSetting$" + m_guid + "$" + key] = value;
		}
	}

	public GbwListProperty(SPList list)
	{
		m_guid = list.ID.ToString("B");
		m_web = list.Lists.Web;
	}

	public void Update()
	{
		Web.Properties.Update();
	}
}
