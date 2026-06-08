using System;

namespace Microsoft.FileServices.FileHandlerApi;

internal interface IDriveAppCacheSettings
{
	TimeSpan GetCacheDuration();
}
