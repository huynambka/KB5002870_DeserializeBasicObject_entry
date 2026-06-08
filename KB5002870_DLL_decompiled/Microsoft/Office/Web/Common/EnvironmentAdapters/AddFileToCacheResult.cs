namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class AddFileToCacheResult
{
	private CacheFile _cacheFile;

	public CacheFile FileAdded => _cacheFile;

	public AddFileToCacheResult(CacheFile cacheFile)
	{
		_cacheFile = cacheFile;
	}
}
