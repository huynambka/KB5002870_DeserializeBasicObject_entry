using System;

namespace AbsBlobStore;

public class AbsLocatorPair
{
	public string SourceLocatorId { get; private set; }

	public string TargetLocatorId { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid AbsId { get; private set; }

	public byte Partition { get; private set; }

	public AbsLocatorPair(string sourceLocatorId, string targetLocatorId, Guid siteId, Guid absBlobId, byte partition)
	{
		if (string.IsNullOrEmpty(sourceLocatorId))
		{
			throw new ArgumentNullException("sourceLocatorId");
		}
		if (string.IsNullOrEmpty(targetLocatorId))
		{
			throw new ArgumentNullException("targetLocatorId");
		}
		AbsLocator absLocator = new AbsLocator(targetLocatorId);
		if (absLocator.FailedToPopulate || absLocator.FailedToPopulateOld)
		{
			throw new ArgumentException("targetLocator has failed to be populated");
		}
		SourceLocatorId = sourceLocatorId;
		TargetLocatorId = targetLocatorId;
		SiteId = siteId;
		AbsId = absBlobId;
		Partition = partition;
	}
}
