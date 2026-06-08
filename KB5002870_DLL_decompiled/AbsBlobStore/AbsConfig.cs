using System;
using System.IO;

namespace AbsBlobStore;

public abstract class AbsConfig
{
	internal abstract string Partition { get; }

	internal abstract void Deserialize(Guid requestId, Stream stream);

	internal abstract Stream Serialize();
}
