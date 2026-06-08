namespace Cobalt;

public class StreamSizeBuckets
{
	private static readonly ulong[] Buckets = new ulong[9] { 204800uL, 1048576uL, 5242880uL, 10485760uL, 52428800uL, 262144000uL, 1073741824uL, 2147483648uL, 5368709120uL };

	public static string GetBucket(long? size)
	{
		return GetBucket((!size.HasValue) ? 0 : checked((ulong)size.Value));
	}

	public static string GetBucket(ulong size)
	{
		int i;
		for (i = 0; i < Buckets.Length && size > Buckets[i]; i = checked(i + 1))
		{
		}
		ulong num = ((i < Buckets.Length) ? Buckets[i] : ulong.MaxValue);
		return string.Format("{0}", (num != ulong.MaxValue) ? ("0 - " + new ByteSize(num).ToString()) : "All");
	}
}
