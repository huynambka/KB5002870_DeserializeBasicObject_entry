using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.CollabVectorClockSerialization;

namespace Cobalt.BinarySerialization;

public static class ClockDataSerialization
{
	public const uint StreamObjectType = 163u;

	public static void Serialize(ClockData clockData, StreamObjectWriter streamObjectWriter)
	{
		ClockDataSO clockDataSO = new ClockDataSO();
		clockDataSO.ClientId = clockData.ClientId;
		clockDataSO.ClockPrefix = clockData.ClockPrefix;
		clockDataSO.ClockValue = clockData.ClockValue;
		clockDataSO.LastModified = clockData.LastModified;
		ClockDataSO streamObject = clockDataSO;
		streamObjectWriter.Write(streamObject);
		streamObjectWriter.WriteEnd(streamObject);
	}

	public static ClockData Deserialize(StreamObjectParser parser)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 163u);
		ClockDataSO clockDataSO = streamObjectParser.SeekNext<ClockDataSO>(163u);
		ClockData clockData = new ClockData();
		clockData.ClientId = clockDataSO.ClientId;
		clockData.ClockPrefix = clockDataSO.ClockPrefix;
		clockData.ClockValue = clockDataSO.ClockValue;
		clockData.LastModified = clockDataSO.LastModified;
		ClockData result = clockData;
		streamObjectParser.MoveToEnd();
		return result;
	}
}
