namespace Microsoft.SharePoint.Administration;

internal class BingMapsKey : SPPersistedObject
{
	[Persisted]
	private string bingKey;

	public string BingKey
	{
		get
		{
			return bingKey;
		}
		set
		{
			bingKey = value;
		}
	}

	public BingMapsKey()
	{
	}

	public BingMapsKey(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}
}
