namespace Microsoft.SharePoint.FileSync;

internal class QuotaStateRange
{
	public long EndRangeInBytes { get; private set; }

	public double QuotaNearingPercentage { get; private set; }

	public QuotaStateRange(long endRange, double nearingPercentage)
	{
		EndRangeInBytes = endRange;
		QuotaNearingPercentage = nearingPercentage;
	}
}
