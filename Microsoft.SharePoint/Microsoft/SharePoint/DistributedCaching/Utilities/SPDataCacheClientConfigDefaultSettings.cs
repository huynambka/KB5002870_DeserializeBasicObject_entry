using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A26 RID: 6694
	internal class SPDataCacheClientConfigDefaultSettings
	{
		// Token: 0x0400ACC2 RID: 44226
		internal const int ChannelOpenTimeOut = 3000;

		// Token: 0x0400ACC3 RID: 44227
		internal const int RequestTimeout = 3000;

		// Token: 0x0400ACC4 RID: 44228
		internal const int ChannelInitializationTimeout = 60000;

		// Token: 0x0400ACC5 RID: 44229
		internal const int ConnectionBufferSize = 131072;

		// Token: 0x0400ACC6 RID: 44230
		internal const long MaxBufferPoolSize = 268435456L;

		// Token: 0x0400ACC7 RID: 44231
		internal const int MaxBufferSize = 8388608;

		// Token: 0x0400ACC8 RID: 44232
		internal const int MaxOutputDelay = 2;

		// Token: 0x0400ACC9 RID: 44233
		internal const int ReceiveTimeout = 60000;

		// Token: 0x0400ACCA RID: 44234
		internal const long MaxQueueLength = 10000L;

		// Token: 0x0400ACCB RID: 44235
		internal const int PollInterval = 300;

		// Token: 0x0400ACCC RID: 44236
		internal const int ObjectCount = 10000;

		// Token: 0x0400ACCD RID: 44237
		internal const int InvalidationPolicy = 0;

		// Token: 0x0400ACCE RID: 44238
		internal const int DefaultTimeout = 300;

		// Token: 0x0400ACCF RID: 44239
		internal const int ProtectionLevel = 0;

		// Token: 0x0400ACD0 RID: 44240
		internal const int SecurityMode = 0;

		// Token: 0x0400ACD1 RID: 44241
		internal const int MaxBulkGetLimit = 2000;

		// Token: 0x0400ACD2 RID: 44242
		internal static int MaxConnectionsToServer = Environment.ProcessorCount;
	}
}
