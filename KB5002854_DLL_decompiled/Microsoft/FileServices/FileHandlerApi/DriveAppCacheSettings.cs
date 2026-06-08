using System;

namespace Microsoft.FileServices.FileHandlerApi;

internal class DriveAppCacheSettings : IDriveAppCacheSettings
{
	public TimeSpan GetCacheDuration()
	{
		return FileHandlerApiConstants.CacheDuration;
	}
}
