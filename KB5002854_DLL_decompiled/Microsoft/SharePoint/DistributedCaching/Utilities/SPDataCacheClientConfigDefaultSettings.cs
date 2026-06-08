using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

internal class SPDataCacheClientConfigDefaultSettings
{
	internal const int ChannelOpenTimeOut = 3000;

	internal const int RequestTimeout = 3000;

	internal const int ChannelInitializationTimeout = 60000;

	internal const int ConnectionBufferSize = 131072;

	internal const long MaxBufferPoolSize = 268435456L;

	internal const int MaxBufferSize = 8388608;

	internal const int MaxOutputDelay = 2;

	internal const int ReceiveTimeout = 60000;

	internal const long MaxQueueLength = 10000L;

	internal const int PollInterval = 300;

	internal const int ObjectCount = 10000;

	internal const int InvalidationPolicy = 0;

	internal const int DefaultTimeout = 300;

	internal const int ProtectionLevel = 0;

	internal const int SecurityMode = 0;

	internal const int MaxBulkGetLimit = 2000;

	internal static int MaxConnectionsToServer = Environment.ProcessorCount;
}
