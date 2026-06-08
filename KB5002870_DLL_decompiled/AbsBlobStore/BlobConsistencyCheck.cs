using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

internal class BlobConsistencyCheck : IBlobConsistencyCheck
{
	public async Task<BlobConsistencyCheckResult> Check(string resultMd5, string inputContentMd5, DecryptionInfo decryptionInfo, string metricCounterId, Stream encryptedStream, Stream data, RequestInfo requestInfo, CancellationToken token, string selectionKey, BlobOperationResult outResult)
	{
		if (!Md5Check(resultMd5, inputContentMd5))
		{
			if (outResult != null)
			{
				outResult.ErrorCode = ErrorCodes.ContentMD5Mismatch;
			}
			return BlobConsistencyCheckResult.Fail;
		}
		if (!ShouldCheck(selectionKey))
		{
			return BlobConsistencyCheckResult.Md5CheckOnly;
		}
		Interlocked.Increment(ref requestInfo.HostRequestMetrics.WriteConsistencyCheckCount);
		if (await VerifyEncryption(decryptionInfo, metricCounterId, encryptedStream, data, requestInfo, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			return BlobConsistencyCheckResult.Pass;
		}
		if (outResult != null)
		{
			outResult.ErrorCode = ErrorCodes.FailedUploadConsistencyCheck;
		}
		return BlobConsistencyCheckResult.Fail;
	}

	protected virtual bool Md5Check(string resultMd5, string inputContentMd5)
	{
		if (resultMd5 == null || inputContentMd5 == null)
		{
			return false;
		}
		return resultMd5 == inputContentMd5;
	}

	protected virtual async Task<bool> VerifyEncryption(DecryptionInfo decryptionInfo, string metricCounterId, Stream encryptedStream, Stream data, RequestInfo requestInfo, CancellationToken token)
	{
		if (DecryptionInfo.IsNullOrEmpty(decryptionInfo))
		{
			return true;
		}
		using Stream clearStream = HostServices.Singleton.AllocateTemporaryStream(checked((int)data.Length));
		HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
		using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.Decryption, metricCounterId))
		{
			await AbsCrypto.DecryptAsync(encryptedStream, decryptionInfo, clearStream, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		return Utils.AreEqualStreams(data, clearStream);
	}

	private static bool ShouldCheck(string selectionKey)
	{
		return selectionKey.StartsWith("00", StringComparison.OrdinalIgnoreCase);
	}
}
