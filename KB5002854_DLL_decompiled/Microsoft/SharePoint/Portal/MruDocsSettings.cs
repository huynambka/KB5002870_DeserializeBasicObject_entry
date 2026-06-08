using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal;

public class MruDocsSettings : SPPersistedObject
{
	private const string PersistedObjectName = "MruDocsSettings";

	[Persisted]
	private string dataProviderAssemblyName;

	[Persisted]
	private string dataProviderTypeName;

	[Persisted]
	private int cacheExpiryTimeInSecs;

	public static MruDocsSettings Instance
	{
		get
		{
			MruDocsSettings mruDocsSettings = null;
			mruDocsSettings = ((SPPersistedObject)SPFarm.Local).GetChild<MruDocsSettings>("MruDocsSettings");
			if ((SPPersistedObject)(object)mruDocsSettings == (SPPersistedObject)null)
			{
				mruDocsSettings = new MruDocsSettings("MruDocsSettings", (SPPersistedObject)(object)SPFarm.Local);
			}
			return mruDocsSettings;
		}
	}

	public string MruDocsDataProviderAssemblyName
	{
		get
		{
			return dataProviderAssemblyName;
		}
		set
		{
			dataProviderAssemblyName = value;
		}
	}

	public string MruDocsDataProviderTypeName
	{
		get
		{
			return dataProviderTypeName;
		}
		set
		{
			dataProviderTypeName = value;
		}
	}

	public int MruDocsWebpartCacheExpiryTimeInSecs
	{
		get
		{
			return cacheExpiryTimeInSecs;
		}
		set
		{
			cacheExpiryTimeInSecs = value;
		}
	}

	public MruDocsSettings()
	{
	}

	private MruDocsSettings(string name, SPPersistedObject parent)
		: base(name, parent)
	{
		cacheExpiryTimeInSecs = 900;
	}
}
