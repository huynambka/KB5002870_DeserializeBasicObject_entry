using System;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002152 RID: 8530
	internal static class StorePathFactory
	{
		// Token: 0x06014DDF RID: 85471 RVA: 0x0080A24C File Offset: 0x0080844C
		internal static void ConvertUnsafe(string url, out StorePath storePath)
		{
			storePath.strPath = url;
		}
	}
}
