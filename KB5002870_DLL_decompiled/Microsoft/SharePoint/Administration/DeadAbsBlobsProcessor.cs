using System;

namespace Microsoft.SharePoint.Administration;

internal class DeadAbsBlobsProcessor
{
	private IDeadAbsBlobsDbHelper _dbHelper;

	private IDeadAbsBlobsAbsHelper _absHelper;

	private Func<bool> _shouldStopProcessing;

	private long _maxIterations;

	private long _maxJobRunTimeMinutes;

	private BlobEvalRequest _request;

	public long IterationCount { get; private set; }

	public ulong DeadBlobCount { get; private set; }

	public ulong DeadBlobSize { get; private set; }

	public ulong SkippedBlobCount { get; private set; }

	public ulong SkippedBlobSize { get; private set; }

	public ulong ClearedBlobCount { get; private set; }

	public ulong ClearedBlobSize { get; private set; }

	public DeadAbsBlobsProcessor(IDeadAbsBlobsDbHelper dbHelper, IDeadAbsBlobsAbsHelper absHelper, Func<bool> shouldStopProcessing, long maxIterations, int maxJobRunTimeMinutes, BlobEvalRequest request)
	{
		_dbHelper = dbHelper;
		_absHelper = absHelper;
		_shouldStopProcessing = shouldStopProcessing;
		_maxIterations = maxIterations;
		_maxJobRunTimeMinutes = maxJobRunTimeMinutes;
		_request = request;
	}

	public void Process()
	{
		bool flag = true;
		DateTime dateTime = DateTime.UtcNow + TimeSpan.FromMinutes(_maxJobRunTimeMinutes);
		while (flag && !_shouldStopProcessing() && IterationCount < _maxIterations && DateTime.UtcNow < dateTime)
		{
			BlobEvalResult blobEvalResult = _dbHelper.EvalDeadBlobs(_request);
			if (_absHelper.SendAzureJobsMessage(blobEvalResult.DeadBlobs))
			{
				_dbHelper.ClearDeadBlobs(blobEvalResult.DeadBlobs);
			}
			_dbHelper.ProcessSkippedBlobs(blobEvalResult.SkippedBlobs);
			_dbHelper.ProcessClearedBlobs(blobEvalResult.ClearedBlobs);
			flag = blobEvalResult.HasMoreBlobs;
			DeadBlobCount += (ulong)blobEvalResult.DeadBlobCount;
			DeadBlobSize += blobEvalResult.DeadBlobSize;
			SkippedBlobCount += (ulong)blobEvalResult.SkippedBlobCount;
			SkippedBlobSize += blobEvalResult.SkippedBlobSize;
			ClearedBlobCount += (ulong)blobEvalResult.ClearedBlobCount;
			ClearedBlobSize += blobEvalResult.ClearedBlobSize;
			IterationCount++;
		}
	}
}
