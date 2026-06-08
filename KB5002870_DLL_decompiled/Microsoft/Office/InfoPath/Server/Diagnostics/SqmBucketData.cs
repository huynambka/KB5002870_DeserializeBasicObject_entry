namespace Microsoft.Office.InfoPath.Server.Diagnostics;

internal struct SqmBucketData<IDTYPE>
{
	public IDTYPE dataPointId;

	public ulong bucketStart;

	public SqmBucketData(IDTYPE id, ulong bucket)
	{
		dataPointId = id;
		bucketStart = bucket;
	}
}
