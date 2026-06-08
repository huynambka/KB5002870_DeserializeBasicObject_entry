namespace Cobalt.BlobStorage;

public struct BxStoreVersionInfo
{
	public static readonly BxStoreVersionInfo Original = new BxStoreVersionInfo(AggregatorVersionInfo.Original, BxStoreVersion.FlatIndex);

	public static readonly BxStoreVersionInfo Current = new BxStoreVersionInfo(AggregatorVersionInfo.Current, BxStoreVersion.BTree);

	private readonly uint _value;

	public AggregatorVersionInfo AggregatorVersionInfo => new AggregatorVersionInfo(checked((ushort)(0xFFFF & _value)));

	public BxStoreVersion CurrentBxStoreVersion => (BxStoreVersion)(0xFFFF & (_value >> 16));

	public BxStoreVersionInfo(uint value)
	{
		_value = value;
	}

	public BxStoreVersionInfo(AggregatorVersionInfo aggregatorVersionInfo, BxStoreVersion currentBxStoreVersion)
	{
		_value = (uint)((ushort)aggregatorVersionInfo & 0xFFFF) | ((uint)(currentBxStoreVersion & (BxStoreVersion)15u) << 16);
	}

	public static implicit operator uint(BxStoreVersionInfo bxStoreVersionInfo)
	{
		return bxStoreVersionInfo._value;
	}

	public override string ToString()
	{
		return $"Aggregator: [{AggregatorVersionInfo}], BxStore: {CurrentBxStoreVersion}";
	}
}
