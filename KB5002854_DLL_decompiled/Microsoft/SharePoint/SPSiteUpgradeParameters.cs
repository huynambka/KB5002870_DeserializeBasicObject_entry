namespace Microsoft.SharePoint;

internal sealed class SPSiteUpgradeParameters
{
	public SPSiteUpgradeType UpgradeType { get; set; }

	public bool QueueOnly { get; set; }

	public bool ConsoleOutput { get; set; }

	public bool ThrowIfUpgradeNotNeeded { get; set; }

	public bool SendEmail { get; set; }

	public bool CheckConcurrentSiteUpgradeSession { get; set; }

	public byte Priority { get; set; }

	public bool SkipPreChecks { get; set; }
}
