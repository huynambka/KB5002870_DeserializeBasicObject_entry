namespace Microsoft.SharePoint.WebControls;

internal sealed class LiteModuleLinkResultCache : BaseModuleLinkResultCache<LiteModuleLinkCacheValue>
{
	private static LiteModuleLinkResultCache s_instance;

	public static LiteModuleLinkResultCache Instance
	{
		get
		{
			if (s_instance == null)
			{
				s_instance = new LiteModuleLinkResultCache();
			}
			return s_instance;
		}
	}
}
