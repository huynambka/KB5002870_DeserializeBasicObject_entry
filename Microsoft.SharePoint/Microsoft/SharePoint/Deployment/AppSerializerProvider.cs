using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001767 RID: 5991
	internal sealed class AppSerializerProvider
	{
		// Token: 0x0600F82F RID: 63535 RVA: 0x0060E76D File Offset: 0x0060C96D
		public static IAppSerializer GetAppSerializer()
		{
			return new AppSerializer();
		}
	}
}
