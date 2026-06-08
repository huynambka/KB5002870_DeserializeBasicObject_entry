using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration;

internal class BlobRecord
{
	public Guid SiteId { get; private set; }

	public Guid AbsId { get; private set; }

	public string AbsLocatorId { get; private set; }

	public int Size { get; private set; }

	public byte Partition { get; private set; }

	public DateTime RowCreatedDateUtc { get; private set; }

	public byte EvalProcessedState { get; private set; }

	public BlobRecord(Guid siteId, Guid absId, string absLocatorId, int size, byte partition, DateTime rowCreatedDateUtc, byte evalProcessedState)
	{
		SiteId = siteId;
		AbsId = absId;
		AbsLocatorId = absLocatorId;
		Size = size;
		Partition = partition;
		RowCreatedDateUtc = rowCreatedDateUtc;
		EvalProcessedState = evalProcessedState;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[Blob, SiteId={0}, AbsId={1}, AbsLocatorId={2}, Size={3}, Partition={4}, RowCreatedDateUtc={5}, EvalProcessState={6}]", SiteId, AbsId, AbsLocatorId, Size, Partition, RowCreatedDateUtc, EvalProcessedState);
	}
}
