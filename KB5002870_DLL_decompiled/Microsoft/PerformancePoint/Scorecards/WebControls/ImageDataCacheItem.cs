using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

internal class ImageDataCacheItem
{
	public byte[] ImageData;

	public string ContentType;

	public DateTime LastModified;

	public bool IsBuiltIn;
}
