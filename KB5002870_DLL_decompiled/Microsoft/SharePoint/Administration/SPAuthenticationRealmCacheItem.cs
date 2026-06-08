namespace Microsoft.SharePoint.Administration;

internal sealed class SPAuthenticationRealmCacheItem
{
	private string m_Realm;

	public string Realm
	{
		get
		{
			return m_Realm;
		}
		private set
		{
			m_Realm = value;
		}
	}

	public SPAuthenticationRealmCacheItem(string realm)
	{
		Realm = realm;
	}
}
