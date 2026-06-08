using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A1 RID: 13217
	internal static class EnumFlagsExtensions
	{
		// Token: 0x0601EF44 RID: 126788 RVA: 0x00AABB6C File Offset: 0x00AA9D6C
		public static SyncRestrictedFeatures SetFlag(this SyncRestrictedFeatures target, SyncRestrictedFeatures flag, bool set)
		{
			if (!set)
			{
				return target & ~flag;
			}
			return target | flag;
		}

		// Token: 0x0601EF45 RID: 126789 RVA: 0x00AABB79 File Offset: 0x00AA9D79
		public static SyncKnowledgeFlags SetFlag(this SyncKnowledgeFlags target, SyncKnowledgeFlags flag, bool set)
		{
			if (!set)
			{
				return target & ~flag;
			}
			return target | flag;
		}
	}
}
