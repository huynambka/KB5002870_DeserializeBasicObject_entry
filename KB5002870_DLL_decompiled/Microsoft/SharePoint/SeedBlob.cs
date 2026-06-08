using Cobalt.Base.IO;

namespace Microsoft.SharePoint;

internal class SeedBlob
{
	public long Bsn { get; private set; }

	public long HostBlobId { get; private set; }

	public Atom Data { get; private set; }

	public SPFileStreamType Type { get; private set; }

	public SeedBlob(long bsn, long hostBlobId, Atom data, SPFileStreamType type)
	{
		Bsn = bsn;
		HostBlobId = hostBlobId;
		Data = data;
		Type = type;
	}
}
