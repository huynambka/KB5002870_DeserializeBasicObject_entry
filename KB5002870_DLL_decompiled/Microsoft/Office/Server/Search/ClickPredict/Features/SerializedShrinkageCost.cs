namespace Microsoft.Office.Server.Search.ClickPredict.Features;

public class SerializedShrinkageCost
{
	public double ShrinkageDistance { get; private set; }

	public int SerializedSize { get; private set; }

	public SerializedShrinkageCost(double distance, int size)
	{
		ShrinkageDistance = distance;
		SerializedSize = size;
	}
}
