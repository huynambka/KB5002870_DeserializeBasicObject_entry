namespace Microsoft.SharePoint.WebControls;

internal sealed class ModuleLinkResultCache : BaseModuleLinkResultCache<ModuleLinkCacheValue>
{
	private static ModuleLinkResultCache s_instance;

	public static ModuleLinkResultCache Instance
	{
		get
		{
			if (s_instance == null)
			{
				s_instance = new ModuleLinkResultCache();
			}
			return s_instance;
		}
	}
}
