using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;
using Cobalt;

namespace AbsBlobStore;

public class BlobWriteOperationContext : BlobOperationContext
{
	private Stream _encryptedStream;

	private readonly Stream _data;

	internal Stream EncryptedStream => _encryptedStream;

	internal Stream Data => _data;

	public BlobWriteOperationContext(RequestInfo requestInfo, Stream data, BlobOperationResult result)
		: base(requestInfo, result)
	{
		CancellationToken = requestInfo.RequestConditions.MaxDurationToken;
		_data = data;
	}

	public override async Task OnPreExecute(int millisecondsDelay, BlobOperationResult result)
	{
		if (CancellationToken.IsCancellationRequested)
		{
			result.PreExecuteErrorCode = ErrorCodes.OperationCancelled;
		}
		await Task.FromResult<object>(null).ConfigureAwait(continueOnCapturedContext: false);
	}

	public override void OnPostExecute(BlobOperationResult result)
	{
	}

	public async Task<Stream> GetEncryptedStreamAsync(DecryptionInfo decryptionInfo, string metricCounterId)
	{
		if (_encryptedStream != null)
		{
			Utils.ResetStream(_encryptedStream);
			return _encryptedStream;
		}
		_encryptedStream = HostServices.Singleton.AllocateTemporaryStream(checked((int)_data.Length));
		HostRequestMetrics metrics = RequestInfo.HostRequestMetrics;
		if (DecryptionInfo.IsNullOrEmpty(decryptionInfo))
		{
			Utils.ResetStream(_data);
			await _data.CopyToAsync(_encryptedStream, 64320, CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			_encryptedStream.Seek(0L, SeekOrigin.Begin);
		}
		else
		{
			using (metrics.GetTimeCounter(RequestInfo.HostRequestId, MetricsType.Encryption, metricCounterId))
			{
				await AbsCrypto.EncryptAsync(_data, _encryptedStream, decryptionInfo, CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return _encryptedStream;
	}

	public async Task<bool> ConsistencyCheck(string resultContentMD5, string inputContentMD5, DecryptionInfo decryptionInfo, string metricCounterId)
	{
		if (resultContentMD5 != inputContentMD5)
		{
			return false;
		}
		if (DecryptionInfo.IsNullOrEmpty(decryptionInfo))
		{
			return true;
		}
		using Stream clearStream = HostServices.Singleton.AllocateTemporaryStream(checked((int)_data.Length));
		HostRequestMetrics metrics = RequestInfo.HostRequestMetrics;
		using (metrics.GetTimeCounter(RequestInfo.HostRequestId, MetricsType.Decryption, metricCounterId))
		{
			await AbsCrypto.DecryptAsync(_encryptedStream, decryptionInfo, clearStream, CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		return Utils.AreEqualStreams(_data, clearStream);
	}

	public sealed override void Dispose()
	{
		checked
		{
			if (!_disposed)
			{
				HostRequestMetrics hostRequestMetrics = RequestInfo.HostRequestMetrics;
				switch (Result.ErrorCode)
				{
				case ErrorCodes.Nil:
					Interlocked.Increment(ref hostRequestMetrics.WriteBlobGroupsSuccessCount);
					break;
				case ErrorCodes.FailedUploadConsistencyCheck:
					Interlocked.Add(ref hostRequestMetrics.WriteBlobsSuccessCount, -2);
					Interlocked.Add(ref hostRequestMetrics.WriteBlobsBytesSuccess, -2 * _data.Length);
					MetricCollector.NumericAdd("AbsBlobStore.WriteBlobsBytesSuccess", -2 * _data.Length);
					break;
				}
				if (_encryptedStream != null)
				{
					_encryptedStream.Dispose();
					_encryptedStream = null;
				}
				_disposed = true;
				base.Dispose();
			}
		}
	}
}
