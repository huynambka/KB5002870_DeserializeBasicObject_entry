using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Seeding;

namespace Microsoft.Ceres.SearchCore.Seeding;

internal sealed class SeedStatus
{
	private readonly long total;

	private long completed;

	private SeedChunkInfo currentChunk;

	private long currentChunkProgress;

	private readonly Action<int> updateProgress;

	private readonly int ulsHandle;

	private readonly DateTime startTime;

	private TimeSpan minDelay = TimeSpan.FromSeconds(5.0);

	private DateTime lastProgressUpdate = DateTime.MinValue;

	private IList<SeedChunkInfo> CompletedChunks { get; set; }

	internal int CurrentProgress { get; private set; }

	public SeedStatus(ISnapshot snapshot, Action<int> updateProgress, int ulsHandle)
	{
		total = snapshot.ApproximateSize;
		this.updateProgress = updateProgress;
		CompletedChunks = new List<SeedChunkInfo>();
		this.ulsHandle = ulsHandle;
		startTime = DateTime.UtcNow;
	}

	internal void SetMinDelay(TimeSpan newMinDelay)
	{
		minDelay = newMinDelay;
	}

	internal void ChunkStarted(SeedChunkInfo chunk)
	{
		if (chunk != currentChunk)
		{
			currentChunk = chunk;
			currentChunkProgress = 0L;
		}
	}

	internal void ChunkProgress(long chunkProgress)
	{
		if (chunkProgress > currentChunkProgress)
		{
			Update(chunkProgress - currentChunkProgress);
			currentChunkProgress = chunkProgress;
		}
	}

	internal void ChunkCompleted()
	{
		if (currentChunk != null)
		{
			CompletedChunks.Add(currentChunk);
			Update(currentChunk.Size - currentChunkProgress);
			currentChunk = null;
		}
	}

	private void Update(long delta)
	{
		completed += delta;
		int num = Math.Min(99, (int)((double)completed * 99.0 / (double)total));
		if (CurrentProgress != num && (minDelay == TimeSpan.Zero || lastProgressUpdate + minDelay < DateTime.UtcNow))
		{
			if (updateProgress != null)
			{
				updateProgress(num);
			}
			long num2 = completed >> 20;
			TimeSpan timeSpan = DateTime.UtcNow - startTime;
			CurrentProgress = num;
			ULS.PerfmonInstanceSet(ulsHandle, (PCIDBase)(object)PCID.CompletedPercentage, (long)num);
			ULS.PerfmonInstanceSet(ulsHandle, (PCIDBase)(object)PCID.CompletedVolume, num2);
			ULS.PerfmonInstanceSet(ulsHandle, (PCIDBase)(object)PCID.ProgressSpeed, (long)((double)num2 / timeSpan.TotalSeconds));
			lastProgressUpdate = DateTime.UtcNow;
		}
	}
}
