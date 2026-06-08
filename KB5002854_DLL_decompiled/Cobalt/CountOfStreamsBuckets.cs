namespace Cobalt;

public class CountOfStreamsBuckets
{
	private static readonly long[] Buckets = new long[7] { 1L, 5L, 10L, 50L, 100L, 500L, 1000L };

	public static string GetBucket(long? countOfStreams)
	{
		return GetBucket((!countOfStreams.HasValue) ? 0 : countOfStreams.Value);
	}

	public static string GetBucket(long countOFStreams)
	{
		int i;
		for (i = 0; i < Buckets.Length && countOFStreams > Buckets[i]; i = checked(i + 1))
		{
		}
		long num = ((i < Buckets.Length) ? Buckets[i] : long.MaxValue);
		return string.Format("{0}", (num != long.MaxValue) ? ("0 - " + num) : "All");
	}
}
