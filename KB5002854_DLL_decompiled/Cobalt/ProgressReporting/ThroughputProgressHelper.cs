using System;

namespace Cobalt.ProgressReporting;

public class ThroughputProgressHelper
{
	private readonly Progress _progress;

	private readonly string _operationText;

	private long _transferredSoFar;

	private long? _totalToTransfer;

	private readonly MovingAverageCalculator _bytesPerSecAverageCalculator;

	private readonly MovingAverageCalculator _requestLatencyAverageCalculator;

	public ThroughputProgressHelper(Progress progress, string operationText, long? totalToTransfer)
	{
		_progress = progress ?? Progress.Nil;
		_operationText = operationText;
		_totalToTransfer = totalToTransfer;
		_bytesPerSecAverageCalculator = new MovingAverageCalculator(20);
		_requestLatencyAverageCalculator = new MovingAverageCalculator(20);
	}

	public void SetTotalToTransfer(long totalToTransfer)
	{
		_totalToTransfer = totalToTransfer;
	}

	public void Update(long transferredInBytes, TimeSpan time)
	{
		checked
		{
			_transferredSoFar += transferredInBytes;
		}
		long num = checked(transferredInBytes * 1000) / checked((long)Math.Max(1.0, time.TotalMilliseconds));
		_bytesPerSecAverageCalculator.Add(num);
		_requestLatencyAverageCalculator.Add(time.TotalMilliseconds);
		long? num2 = (_totalToTransfer.HasValue ? new long?(checked(_totalToTransfer.Value - _transferredSoFar) / Math.Max(1L, checked((long)_bytesPerSecAverageCalculator.Average))) : ((long?)null));
		checked
		{
			string text = $"[{new ByteSize(num)} /sec, {new ByteSize((long)_bytesPerSecAverageCalculator.Average)} /sec average]";
			string text2 = $"[{(long)time.TotalMilliseconds} msec latency, {(long)_requestLatencyAverageCalculator.Average} msec average latency]";
			if (_totalToTransfer.HasValue)
			{
				_progress.DescriptiveProgress = $"{new ByteSize(_transferredSoFar)} of {new ByteSize(_totalToTransfer.Value)} ({TimeSpan.FromSeconds(num2.Value)} remaining)  {text} {text2}";
				_progress.WorkDone = new CustomWorkValue(_totalToTransfer.Value, Math.Min(_transferredSoFar, _totalToTransfer.Value));
			}
			else
			{
				_progress.DescriptiveProgress = $"{new ByteSize(_transferredSoFar)} {_operationText}  {text} {text2}";
			}
			_progress.CancellationToken.ThrowIfCancellationRequested();
		}
	}
}
