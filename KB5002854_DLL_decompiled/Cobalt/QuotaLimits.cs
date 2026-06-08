namespace Cobalt;

public class QuotaLimits
{
	private readonly uint _totalRequestCountQuota;

	private readonly uint _binaryRequestCountQuota;

	private readonly uint _dataElementQuotaInBytes;

	public uint TotalRequestCountQuota => _totalRequestCountQuota;

	public uint BinaryRequestCountQuota => _binaryRequestCountQuota;

	public uint DataElementQuotaInBytes => _dataElementQuotaInBytes;

	public QuotaLimits()
	{
		_totalRequestCountQuota = uint.MaxValue;
		_binaryRequestCountQuota = uint.MaxValue;
		_dataElementQuotaInBytes = uint.MaxValue;
	}

	public QuotaLimits(uint totalRequestCountQuota, uint binaryRequestCountQuota, uint dataElementQuotaInBytes)
	{
		_totalRequestCountQuota = totalRequestCountQuota;
		_binaryRequestCountQuota = binaryRequestCountQuota;
		_dataElementQuotaInBytes = dataElementQuotaInBytes;
	}
}
