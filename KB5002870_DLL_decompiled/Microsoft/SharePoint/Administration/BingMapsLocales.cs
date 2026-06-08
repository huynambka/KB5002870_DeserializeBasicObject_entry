namespace Microsoft.SharePoint.Administration;

internal class BingMapsLocales : SPPersistedObject
{
	[Persisted]
	private bool blockBingMapsInAllLocales;

	public bool BlockBingMapsInAllLocales
	{
		get
		{
			return blockBingMapsInAllLocales;
		}
		set
		{
			blockBingMapsInAllLocales = value;
		}
	}

	public BingMapsLocales()
	{
		BlockBingMapsInAllLocales = false;
	}

	public BingMapsLocales(string name, SPPersistedObject parent)
		: base(name, parent)
	{
		BlockBingMapsInAllLocales = false;
	}
}
