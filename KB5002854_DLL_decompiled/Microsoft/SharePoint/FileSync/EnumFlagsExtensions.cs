namespace Microsoft.SharePoint.FileSync;

internal static class EnumFlagsExtensions
{
	public static SyncRestrictedFeatures SetFlag(this SyncRestrictedFeatures target, SyncRestrictedFeatures flag, bool set)
	{
		if (!set)
		{
			return target & ~flag;
		}
		return target | flag;
	}

	public static SyncKnowledgeFlags SetFlag(this SyncKnowledgeFlags target, SyncKnowledgeFlags flag, bool set)
	{
		if (!set)
		{
			return target & ~flag;
		}
		return target | flag;
	}
}
