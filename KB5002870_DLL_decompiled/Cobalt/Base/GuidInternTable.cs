namespace Cobalt.Base;

public class GuidInternTable
{
	public ByteArrayInternTable ByteArrayInternTable { get; private set; }

	public InternTable<byte[], string> GuidStringInternTable { get; private set; }

	public GuidInternTable(bool synchronize, int maxNumberOfGuids)
	{
		ByteArrayInternTable = new ByteArrayInternTable(synchronize, maxNumberOfGuids, collectMetrics: true);
		GuidStringInternTable = InternTable<byte[], string>.Create(synchronize, maxNumberOfGuids, null, collectMetrics: true);
	}
}
