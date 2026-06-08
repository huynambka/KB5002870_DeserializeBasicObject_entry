using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Cobalt.PerformanceTracing;
using Cobalt.ProgressReporting;

namespace Cobalt.Base.IO;

public static class StreamCopy
{
	public class CopyResult
	{
		public long BytesActuallyCopied;

		public TimeSpan FirstByteReadDuration;

		public TimeSpan FirstByteWrittenDuration;

		public TimeSpan WriteDuration;

		public TimeSpan ReadDuration;

		public TimeSpan WriteWaitDuration;
	}

	public delegate void CopyStreamPollAction(long bytesCopiedSoFar);

	public static void CopyTo(this Stream source, Bytes dest)
	{
		source.OurCopyTo(new StreamFromBytes(dest));
	}

	public static long OurCopyTo(Stream source, Stream dest, long maxBytesToCopy = long.MaxValue, bool mustCopyExactCountOfBytes = false, bool overlapped = false, bool destLengthOptimization = false, CopyStreamPollAction onPoll = null, Func<bool> isDestStreamStillValid = null, int countOfBytesToWriteFirstTimeNonOverlapped = 0, int? blockSizeOverride = null, Progress progress = null)
	{
		return CopyStreamAsync(source, dest, maxBytesToCopy, mustCopyExactCountOfBytes, overlapped, destLengthOptimization, synchronous: true, onPoll, isDestStreamStillValid, countOfBytesToWriteFirstTimeNonOverlapped, blockSizeOverride, new AsyncArgs(progress)).GetAwaiter().GetResult().BytesActuallyCopied;
	}

	public static async Task<CopyResult> CopyStreamAsync(Stream source, Stream dest, long maxBytesToCopy = long.MaxValue, bool mustCopyExactCountOfBytes = false, bool overlapped = false, bool destLengthOptimization = false, bool synchronous = false, CopyStreamPollAction onPoll = null, Func<bool> isDestStreamStillValid = null, int countOfBytesToWriteFirstTimeNonOverlapped = 0, int? blockSizeOverride = null, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		CopyResult result = new CopyResult();
		Stopwatch firstReadWatch = new Stopwatch();
		firstReadWatch.Start();
		Stopwatch firstWriteWatch = new Stopwatch();
		firstWriteWatch.Start();
		Stopwatch readWatch = new Stopwatch();
		Stopwatch writeWatch = new Stopwatch();
		checked
		{
			using (CallContext.Set(asyncArgs))
			{
				using (ComponentTracer.Create(ComponentId.StreamCopy, "CopyStreamAsync", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\StreamCopy.cs", 144))
				{
					using Progress progress = Progress.Ensure(asyncArgs.Progress, "Copying");
					if (dest is AtomBuilder destAsAtomBuilder && maxBytesToCopy == long.MaxValue)
					{
						long num = destAsAtomBuilder.AppendStream(source);
						if (mustCopyExactCountOfBytes && num != maxBytesToCopy)
						{
							throw new EndOfStreamException();
						}
						result.BytesActuallyCopied = num;
						return result;
					}
					long? countOfBytesThatWillBeCopied = null;
					if (source.CanSeek)
					{
						countOfBytesThatWillBeCopied = Math.Min(source.Length - source.Position, maxBytesToCopy);
						if (mustCopyExactCountOfBytes && countOfBytesThatWillBeCopied != maxBytesToCopy)
						{
							throw new EndOfStreamException();
						}
						if (countOfBytesThatWillBeCopied <= 0)
						{
							return result;
						}
					}
					using ReusableBuffer reusableBuffer1 = new ReusableBuffer(countOfBytesThatWillBeCopied);
					using ReusableBuffer reusableBuffer2 = (overlapped ? new ReusableBuffer(countOfBytesThatWillBeCopied) : null);
					long? setDestLengthOnFailure = null;
					long? destPosition = null;
					if (destLengthOptimization && countOfBytesThatWillBeCopied.HasValue && dest.CanSeek && dest != Stream.Null)
					{
						setDestLengthOnFailure = dest.Length;
						long num2 = dest.Position + countOfBytesThatWillBeCopied.Value;
						if (num2 > dest.Length)
						{
							dest.SetLength(num2);
						}
						destPosition = dest.Position;
					}
					byte[] readBuffer = reusableBuffer1.Buffer;
					byte[] writeBuffer = (overlapped ? reusableBuffer2.Buffer : reusableBuffer1.Buffer);
					long bytesActuallyCopied = 0L;
					bool isFirstWrite = true;
					Task asyncWriteTask = null;
					long bytesRemainingInInput = maxBytesToCopy;
					try
					{
						while (true)
						{
							if (asyncArgs.IsCancellationRequested)
							{
								throw new OperationCanceledException();
							}
							int countOfBytesToRead = ((isFirstWrite && countOfBytesToWriteFirstTimeNonOverlapped > 0) ? countOfBytesToWriteFirstTimeNonOverlapped : (blockSizeOverride.HasValue ? blockSizeOverride.Value : readBuffer.Length));
							int countOfBytesReadFromInput;
							if (bytesRemainingInInput > 0)
							{
								if (firstReadWatch.IsRunning)
								{
									result.FirstByteReadDuration = firstReadWatch.Elapsed;
								}
								firstReadWatch.Stop();
								readWatch.Start();
								if (synchronous)
								{
									countOfBytesReadFromInput = source.Read(readBuffer, 0, (int)Math.Min(countOfBytesToRead, bytesRemainingInInput));
								}
								else
								{
									using (CallContext.PauseForThreadSwitch())
									{
										countOfBytesReadFromInput = await source.ReadAsync(readBuffer, 0, (int)Math.Min(countOfBytesToRead, bytesRemainingInInput));
									}
								}
								readWatch.Stop();
							}
							else
							{
								countOfBytesReadFromInput = 0;
							}
							bytesRemainingInInput -= countOfBytesReadFromInput;
							if (asyncWriteTask != null)
							{
								writeWatch.Start();
								if (synchronous)
								{
									asyncWriteTask.Wait();
								}
								else
								{
									using (CallContext.PauseForThreadSwitch())
									{
										await asyncWriteTask;
									}
								}
								asyncWriteTask = null;
								writeWatch.Stop();
							}
							Utils.Swap(ref readBuffer, ref writeBuffer);
							if (countOfBytesReadFromInput <= 0 || (isDestStreamStillValid != null && !isDestStreamStillValid()))
							{
								break;
							}
							if (firstWriteWatch.IsRunning)
							{
								result.FirstByteWrittenDuration = firstWriteWatch.Elapsed;
							}
							firstWriteWatch.Stop();
							if (!overlapped || (isFirstWrite && countOfBytesToWriteFirstTimeNonOverlapped > 0))
							{
								writeWatch.Start();
								if (synchronous)
								{
									dest.Write(writeBuffer, 0, countOfBytesReadFromInput);
								}
								else
								{
									using (CallContext.PauseForThreadSwitch())
									{
										await dest.WriteAsync(writeBuffer, 0, countOfBytesReadFromInput);
									}
								}
								bytesActuallyCopied += countOfBytesReadFromInput;
								writeWatch.Stop();
							}
							else
							{
								writeWatch.Start();
								asyncWriteTask = ((!synchronous) ? dest.WriteAsync(writeBuffer, 0, countOfBytesReadFromInput) : Task.Run(delegate
								{
									dest.Write(writeBuffer, 0, countOfBytesReadFromInput);
								}));
								bytesActuallyCopied += countOfBytesReadFromInput;
								writeWatch.Stop();
							}
							isFirstWrite = false;
							onPoll?.Invoke(bytesActuallyCopied);
							if (source.CanSeek)
							{
								progress.WorkDone = new CustomWorkValue(source.Length, source.Position);
							}
							else
							{
								progress.Tickle();
							}
						}
					}
					catch (Exception)
					{
						if (asyncWriteTask != null)
						{
							writeWatch.Start();
							asyncWriteTask.Wait();
							writeWatch.Stop();
						}
						if (setDestLengthOnFailure.HasValue)
						{
							long val = destPosition.Value + bytesActuallyCopied;
							dest.SetLength(Math.Max(val, setDestLengthOnFailure.Value));
						}
						throw;
					}
					if (asyncWriteTask != null)
					{
						throw new CatastrophicBugException();
					}
					if (mustCopyExactCountOfBytes && maxBytesToCopy != bytesActuallyCopied)
					{
						throw new EndOfStreamException();
					}
					result.ReadDuration = readWatch.Elapsed;
					result.WriteDuration = writeWatch.Elapsed;
					result.BytesActuallyCopied = bytesActuallyCopied;
					return result;
				}
			}
		}
	}

	public static CopyResult CopyStreamParallelPrefetch(Stream source, Stream dest, long maxBytesToCopy = long.MaxValue, bool mustCopyExactCountOfBytes = false, int maxNumberOfPrefetchBlocks = 0, Func<bool> isDestStreamStillValid = null, int? blockSizeOverride = null, AsyncArgs asyncArgs = null)
	{
		asyncArgs = asyncArgs ?? AsyncArgs.Empty;
		CopyResult copyResult = new CopyResult();
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		Stopwatch stopwatch3 = new Stopwatch();
		Stopwatch stopwatch4 = new Stopwatch();
		Stopwatch writeWaitWatch = new Stopwatch();
		stopwatch.Start();
		stopwatch2.Start();
		checked
		{
			using (CallContext.Set(asyncArgs))
			{
				using (ComponentTracer.Create(ComponentId.StreamCopy, "CopyStreamParallelPrefetch", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\StreamCopy.cs", 407))
				{
					using (Progress.Ensure(asyncArgs.Progress, "Copying"))
					{
						BlockingCollection<ReusableBuffer> bufferQueue = new BlockingCollection<ReusableBuffer>(maxNumberOfPrefetchBlocks);
						try
						{
							long bytesActuallyCopied = 0L;
							long bytesRemainingInInput = maxBytesToCopy;
							long bytesRemainingToWrite = maxBytesToCopy;
							if (asyncArgs.IsCancellationRequested)
							{
								throw new OperationCanceledException();
							}
							if (bytesRemainingInInput > 0)
							{
								ReusableBuffer reusableBuffer = new ReusableBuffer();
								int count = (int)Math.Min(bytesRemainingInInput, blockSizeOverride.HasValue ? blockSizeOverride.Value : reusableBuffer.Buffer.Length);
								if (stopwatch.IsRunning)
								{
									copyResult.FirstByteReadDuration = stopwatch.Elapsed;
								}
								stopwatch.Stop();
								stopwatch3.Start();
								int num = source.Read(reusableBuffer.Buffer, 0, count);
								stopwatch3.Stop();
								bytesRemainingInInput -= num;
								stopwatch4.Start();
								dest.Write(reusableBuffer.Buffer, 0, count);
								stopwatch4.Stop();
								bytesActuallyCopied += num;
								bytesRemainingToWrite -= num;
							}
							Task task = null;
							try
							{
								task = Task.Run(delegate
								{
									while (bytesRemainingInInput > 0 || bufferQueue.Count > 0)
									{
										writeWaitWatch.Start();
										ReusableBuffer reusableBuffer3 = bufferQueue.Take();
										writeWaitWatch.Stop();
										int num4 = (int)Math.Min(bytesRemainingToWrite, blockSizeOverride.HasValue ? blockSizeOverride.Value : reusableBuffer3.Buffer.Length);
										dest.Write(reusableBuffer3.Buffer, 0, num4);
										bytesActuallyCopied += num4;
										bytesRemainingToWrite -= num4;
										reusableBuffer3.Dispose();
									}
								});
								int num2;
								for (; bytesRemainingInInput > 0; bytesRemainingInInput -= num2)
								{
									num2 = 0;
									ReusableBuffer reusableBuffer2 = new ReusableBuffer();
									int num3 = (blockSizeOverride.HasValue ? blockSizeOverride.Value : reusableBuffer2.Buffer.Length);
									stopwatch3.Start();
									num2 = source.Read(reusableBuffer2.Buffer, 0, (int)Math.Min(num3, bytesRemainingInInput));
									stopwatch3.Stop();
									bufferQueue.Add(reusableBuffer2);
								}
								if (task != null)
								{
									stopwatch4.Start();
									task.Wait();
									stopwatch4.Stop();
								}
							}
							catch (Exception)
							{
								if (task != null)
								{
									stopwatch4.Start();
									task.Wait();
									stopwatch4.Stop();
								}
								throw;
							}
							copyResult.ReadDuration = stopwatch3.Elapsed;
							copyResult.WriteDuration = stopwatch4.Elapsed;
							copyResult.WriteWaitDuration = writeWaitWatch.Elapsed;
							copyResult.BytesActuallyCopied = bytesActuallyCopied;
							return copyResult;
						}
						finally
						{
							if (bufferQueue != null)
							{
								((IDisposable)bufferQueue).Dispose();
							}
						}
					}
				}
			}
		}
	}
}
