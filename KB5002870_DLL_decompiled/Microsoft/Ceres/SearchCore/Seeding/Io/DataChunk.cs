using System.Globalization;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class DataChunk
{
	internal byte[] Buffer { get; private set; }

	internal int AlignedPosition { get; set; }

	internal int AlignedLength { get; set; }

	internal int WantedPosition { get; set; }

	internal int WantedLength { get; set; }

	internal DataChunk(byte[] buffer, int position, int length)
	{
		Buffer = buffer;
		AlignedPosition = (WantedPosition = position);
		AlignedLength = (WantedLength = length);
	}

	internal DataChunk(byte[] buffer, int alignedPosition, int alignedLength, int wantedPosition, int wantedLength)
	{
		Buffer = buffer;
		AlignedPosition = alignedPosition;
		AlignedLength = alignedLength;
		WantedPosition = wantedPosition;
		WantedLength = wantedLength;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Chunk[{0}, {1}, {2}, {3}]", AlignedPosition, AlignedLength, WantedPosition, WantedLength);
	}
}
