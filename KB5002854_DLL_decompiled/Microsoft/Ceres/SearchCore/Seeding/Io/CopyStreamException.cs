using System;
using System.IO;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

[Serializable]
internal sealed class CopyStreamException : IOException
{
	public SeedIdentifier ThrownBy { get; private set; }

	public bool DiskCorruption { get; private set; }

	public CopyStreamException(IOException innerException, SeedIdentifier thrownBy, bool diskCorruption = false)
		: base(innerException.Message, innerException)
	{
		ThrownBy = thrownBy;
		DiskCorruption = diskCorruption;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, ThrownBy: {ThrownBy}, Disk_corruption = {DiskCorruption}";
	}

	public bool ThrownBySource()
	{
		return ThrownBy == SeedIdentifier.Source;
	}

	public bool ThrownByTarget()
	{
		return ThrownBy == SeedIdentifier.Target;
	}
}
