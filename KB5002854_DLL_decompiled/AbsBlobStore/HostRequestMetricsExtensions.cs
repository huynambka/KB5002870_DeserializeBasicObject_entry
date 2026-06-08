using System;
using System.Globalization;
using System.Threading;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

internal static class HostRequestMetricsExtensions
{
	public static AbsExecutionTimeCounter GetTimeCounter(this HostRequestMetrics hostRequestMetrics, Guid requestId, MetricsType type, string extendedInfo = null)
	{
		return hostRequestMetrics.GetTimeCounter(requestId, type, 1, extendedInfo);
	}

	public static AbsBlobsCacheTimer GetTimeCounterForBlobCache(this HostRequestMetrics hostRequestMetrics, Guid requestId, MetricsType type, string extendedInfo = null)
	{
		long threshold = 100000L;
		string description = "Blob Cache Metrics";
		AbsMetricsCounter.UpdateMetrics updateMetricsDel = null;
		return new AbsBlobsCacheTimer(hostRequestMetrics, requestId, updateMetricsDel, description, threshold, type);
	}

	public static AbsExecutionTimeCounter GetTimeCounter(this HostRequestMetrics hostRequestMetrics, Guid requestId, MetricsType type, int operationCount, string extendedInfo = null)
	{
		checked
		{
			string text;
			long threshold;
			AbsMetricsCounter.UpdateMetrics updateMetricsDel;
			switch (type)
			{
			case MetricsType.GetBlobsExecution:
				text = "GetBlobs execution time";
				threshold = 400L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.GetBlobsExecutionTime, x);
				};
				break;
			case MetricsType.GetBlobsElapsed:
				text = "GetBlobs elapsed time";
				threshold = 400 * operationCount;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.GetBlobsElapsedTime, x);
				};
				break;
			case MetricsType.WriteBlobsExecution:
				text = "WriteBlobs execution time";
				threshold = 400L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.WriteBlobsExecutionTime, x);
				};
				break;
			case MetricsType.WriteFarBlobsExecutionTime:
				text = "WriteFarBlobs execution time";
				threshold = 400L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.WriteFarBlobsExecutionTime, x);
				};
				break;
			case MetricsType.WriteBlobsElapsed:
				text = "WriteBlobs elapsed time";
				threshold = 400 * operationCount;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.WriteBlobsElapsedTime, x);
				};
				break;
			case MetricsType.Encryption:
				text = "Encryption execution time";
				threshold = 100L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.EncryptionTime, x);
				};
				break;
			case MetricsType.Decryption:
				text = "Decryption execution time";
				threshold = 100L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.DecryptionTime, x);
				};
				break;
			case MetricsType.DeleteBlobsElapsed:
				text = "DeleteBlobs elapsed time";
				threshold = 400 * operationCount;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.DeleteBlobsElapsedTime, x);
				};
				break;
			case MetricsType.ApplySiteKeyForGetBlob:
				text = "ApplySiteKeyForGetBlob execution time";
				threshold = 100L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.ApplySiteKeyForGetBlobExecutionTime, x);
				};
				break;
			case MetricsType.ApplySiteKeyForWriteBlob:
				text = "ApplySiteKeyForWriteBlob execution time";
				threshold = 100L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.ApplySiteKeyForWriteBlobExecutionTime, x);
				};
				break;
			case MetricsType.SiteKeyConfigLoadForGetBlob:
				text = "SiteKeyConfig load time for GetBlob operation";
				threshold = 400L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.SiteKeyConfigLoadTimeForGetBlob, x);
				};
				break;
			case MetricsType.SiteKeyConfigLoadForWriteBlob:
				text = "SiteKeyConfig load time for WriteBlob operation";
				threshold = 400L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.SiteKeyConfigLoadTimeForWriteBlob, x);
				};
				break;
			case MetricsType.ValidateBlobsElapsed:
				text = "ValidateBlobs elapsed time";
				threshold = 200 * operationCount;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.ValidateBlobsElapsedTime, x);
				};
				break;
			case MetricsType.GetBlobsAwaitTime:
				text = "GetBlob await time";
				threshold = 5L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.GetBlobsAwaitTime, x);
				};
				break;
			case MetricsType.WriteBlobsAwaitTime:
				text = "WriteBlob await time";
				threshold = 5L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.WriteBlobsAwaitTime, x);
				};
				break;
			case MetricsType.GetBlobsFirstByteTime:
				text = "FirstByte latency for read";
				threshold = 5L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.GetBlobsFirstByteTime, x);
				};
				return AbsExecutionTimeCounter.CreateReportOnceTimer(requestId, updateMetricsDel, text, threshold, type);
			case MetricsType.WriteBlobsFirstByteTime:
				text = "FirstByte latency for write";
				threshold = 5L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.WriteBlobsFirstByteTime, x);
				};
				return AbsExecutionTimeCounter.CreateReportOnceTimer(requestId, updateMetricsDel, text, threshold, type);
			case MetricsType.Compression:
				text = "Compression execution time";
				threshold = 100L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.CompressionTime, x);
				};
				break;
			case MetricsType.Decompression:
				text = "Decompression execution time";
				threshold = 100L;
				updateMetricsDel = delegate(long x)
				{
					Interlocked.Add(ref hostRequestMetrics.DecompressionTime, x);
				};
				break;
			default:
				throw new ArgumentOutOfRangeException("type");
			}
			if (!string.IsNullOrEmpty(extendedInfo))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { text, extendedInfo });
			}
			return new AbsExecutionTimeCounter(requestId, updateMetricsDel, text, threshold, type);
		}
	}
}
