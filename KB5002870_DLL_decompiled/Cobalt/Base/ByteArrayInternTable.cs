using Cobalt.AllMetrics;

namespace Cobalt.Base;

public class ByteArrayInternTable
{
	private readonly InternTable<byte[], byte[]> _table;

	public ReferenceGuidHashTableMetrics Metrics => _table.Metrics;

	public bool IsCollectingMetrics => _table.IsCollectingMetrics;

	public ByteArrayInternTable(bool synchronize, int maxNumberOfEntries = 0, bool collectMetrics = false)
	{
		_table = InternTable<byte[], byte[]>.Create(synchronize, maxNumberOfEntries, ByteArrayEqualityComparer.Singleton, collectMetrics);
	}

	public byte[] TryGetByteArray(byte[] array)
	{
		if (array == null)
		{
			return null;
		}
		if (array.Length == 0)
		{
			return ByteArrayUtils.EmptyByteArray;
		}
		return _table.TryGet(array);
	}

	public byte[] AddByteArray(byte[] array)
	{
		if (array == null)
		{
			return null;
		}
		if (array.Length == 0)
		{
			return ByteArrayUtils.EmptyByteArray;
		}
		return _table.Add(array, array);
	}
}
