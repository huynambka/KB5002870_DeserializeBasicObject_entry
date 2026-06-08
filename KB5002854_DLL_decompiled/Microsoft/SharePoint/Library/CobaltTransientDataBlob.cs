using System;
using System.IO;

namespace Microsoft.SharePoint.Library;

internal abstract class CobaltTransientDataBlob
{
	internal abstract Guid PartitionId { get; }

	internal abstract void SerializeBlob(Stream serializeTo);

	internal abstract void DeserializeBlob(Stream serializeFrom);

	internal virtual void OnWriteBlob()
	{
	}
}
