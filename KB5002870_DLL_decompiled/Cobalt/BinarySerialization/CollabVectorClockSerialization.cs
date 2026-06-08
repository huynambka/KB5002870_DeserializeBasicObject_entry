using System.Linq;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.CollabVectorClockSerialization;

namespace Cobalt.BinarySerialization;

public static class CollabVectorClockSerialization
{
	public const uint StreamObjectType = 162u;

	public static void Serialize(CollabVectorClock collabVectorClock, StreamObjectWriter streamObjectWriter)
	{
		if (collabVectorClock == null || !collabVectorClock.Any())
		{
			return;
		}
		CollabVectorClockSO streamObject = new CollabVectorClockSO();
		streamObjectWriter.Write(streamObject);
		foreach (ClockData item in collabVectorClock)
		{
			ClockDataSerialization.Serialize(item, streamObjectWriter);
		}
		streamObjectWriter.WriteEnd(streamObject);
	}

	public static CollabVectorClock Deserialize(StreamObjectParser parser)
	{
		CollabVectorClock collabVectorClock = new CollabVectorClock();
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 162u);
		streamObjectParser.SeekNext<CollabVectorClockSO>(162u);
		while (streamObjectParser.MoveNext())
		{
			uint typeIdOfCurrent = streamObjectParser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 163)
			{
				collabVectorClock.Add(ClockDataSerialization.Deserialize(streamObjectParser));
			}
		}
		return collabVectorClock;
	}
}
