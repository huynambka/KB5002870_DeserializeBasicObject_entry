using System;

namespace Microsoft.Ceres.SearchCore.Seeding;

[Serializable]
internal sealed class SnapshotTransferException : Exception
{
	public SnapshotTransferException(string message)
		: base(message)
	{
	}
}
