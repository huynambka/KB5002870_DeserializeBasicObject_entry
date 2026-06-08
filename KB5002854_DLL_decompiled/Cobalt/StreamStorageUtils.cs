using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.StreamStorage;

namespace Cobalt;

public static class StreamStorageUtils
{
	public static void SetStreamDataUsingFragmentSessionIfNecessary(IStreamStorage streamStorage, Action<IEnumerable<SetStreamData>> directSetStreams, IEnumerable<SetStreamData> streamsToSet, long blockSize)
	{
		List<SetStreamData> list = new List<SetStreamData>();
		List<SetStreamData> list2 = new List<SetStreamData>();
		foreach (SetStreamData item in streamsToSet)
		{
			if (item.Data.Length <= blockSize)
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item);
			}
		}
		directSetStreams(list);
		foreach (SetStreamData item2 in list2)
		{
			SetStreamDataUsingFragmentSession(streamStorage, item2, blockSize);
		}
	}

	private static void SetStreamDataUsingFragmentSession(IStreamStorage streamStorage, SetStreamData setStreamData, long blockSize)
	{
		ArrayGuid sessionId = ArrayGuid.NewGuid();
		streamStorage.CreateStreamUpdateSession(setStreamData.StreamPath, sessionId, setStreamData.CoherencyToken);
		bool flag = false;
		checked
		{
			try
			{
				foreach (Range item in Range.CreateFromFirstAndSize(0, (ulong)setStreamData.Data.Length.Value).AsChunks((ulong)blockSize))
				{
					streamStorage.StreamFragmentUpdate(setStreamData.StreamPath, sessionId, item, setStreamData.Data.GetAsAtom().MakeAtom(item), (ulong)setStreamData.Data.Length.Value, setStreamData.IsDiffGram, setStreamData.CoherencyToken);
				}
				streamStorage.CommitUpdateSession(setStreamData.StreamPath, sessionId, (ulong)setStreamData.Data.Length.Value, setStreamData.CoherencyToken);
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					streamStorage.AbortUpdateSession(setStreamData.StreamPath, sessionId);
				}
			}
		}
	}

	public static void RunOnStreamChunks(Stream stream, long bytesToRead, int chunkSize, int queueLength, Action<Atom> action)
	{
		if (bytesToRead == 0)
		{
			return;
		}
		BlockingCollection<Tuple<Atom, byte[]>> atoms = new BlockingCollection<Tuple<Atom, byte[]>>(queueLength);
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CobaltBinaryReader reader = new CobaltBinaryReader(stream);
		stream = null;
		HashSet<byte[]> buffersToReturn = new HashSet<byte[]>();
		bool needsReturn;
		Task task = HostServices.Current.RunTask(checked(delegate
		{
			long num = bytesToRead;
			try
			{
				Stopwatch stopwatch2 = Stopwatch.StartNew();
				StringBuilder stringBuilder2 = new StringBuilder();
				do
				{
					int num2 = (int)Math.Min(chunkSize, num);
					byte[] byteBuffer = HostServices.Current.GetByteBuffer(num2, out needsReturn);
					if (needsReturn)
					{
						lock (buffersToReturn)
						{
							buffersToReturn.Add(byteBuffer);
						}
					}
					byteBuffer = reader.ReadBytes(byteBuffer, num2);
					num -= num2;
					Atom item4 = Atom.CreateFromAtomSubset(Atom.CreateFromArray(byteBuffer), Range.CreateFromFirstAndSize(0, (ulong)num2));
					atoms.Add(new Tuple<Atom, byte[]>(item4, needsReturn ? byteBuffer : null), cancellationTokenSource.Token);
					stringBuilder2.Append(stopwatch2.ElapsedMilliseconds).Append(";");
				}
				while (num > 0);
				atoms.CompleteAdding();
				Log.WriteTag(36488068u, ComponentId.StreamStorage, Log.Level.Info, "Stream chunk read times: {0}", stringBuilder2);
			}
			catch (Exception)
			{
				cancellationTokenSource.Cancel();
				throw;
			}
		}), cancellationTokenSource.Token);
		bool flag = false;
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				bool flag2;
				Tuple<Atom, byte[]> item;
				using (ComponentTracer.Create(ComponentId.BlockedOnReceivingChunks, new VerbosityMessage(Log.Level.Info, Log.LogFlags.LogElapsedTime, "Waiting for next stream chunk to be available"), "RunOnStreamChunks", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamStorageUtils.cs", 588))
				{
					flag2 = atoms.TryTake(out item, -1, cancellationTokenSource.Token);
				}
				stringBuilder.Append(stopwatch.ElapsedMilliseconds).Append(",");
				if (!flag2)
				{
					break;
				}
				Atom item2 = item.Item1;
				byte[] item3 = item.Item2;
				try
				{
					action(item2);
					if (item3 != null)
					{
						HostServices.Current.ReturnCopyBuffer(item3);
						lock (buffersToReturn)
						{
							buffersToReturn.Remove(item3);
						}
					}
				}
				catch (OperationCanceledException)
				{
					flag = true;
					throw;
				}
				stringBuilder.Append(stopwatch.ElapsedMilliseconds).Append(";");
			}
			Log.WriteTag(36488069u, ComponentId.StreamStorage, Log.Level.Info, "Stream chunk processing times: {0}", stringBuilder);
		}
		catch (OperationCanceledException)
		{
			if (flag)
			{
				cancellationTokenSource.Cancel();
				throw;
			}
			task.GetAwaiter().GetResult();
		}
		catch (Exception)
		{
			cancellationTokenSource.Cancel();
			throw;
		}
		finally
		{
			task.ContinueWith(delegate
			{
				lock (buffersToReturn)
				{
					foreach (byte[] item5 in buffersToReturn)
					{
						HostServices.Current.ReturnCopyBuffer(item5);
					}
				}
			});
		}
	}

	public static void RunOnStreamChunks_UsingStreamDotRead(Stream stream, long bytesToRead, int chunkSize, int queueLength, Action<Atom> action, int maxBytesPerRead = 65536)
	{
		if (bytesToRead == 0)
		{
			return;
		}
		BlockingCollection<Tuple<Atom, byte[]>> atoms = new BlockingCollection<Tuple<Atom, byte[]>>(queueLength);
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		HashSet<byte[]> buffersToReturn = new HashSet<byte[]>();
		bool needsReturn;
		Task task = Task.Run(checked(delegate
		{
			long num = bytesToRead;
			try
			{
				Log.WriteTag(36488070u, ComponentId.StreamStorage, Log.Level.Verbose, "Start reading from input stream");
				StringBuilder stringBuilder = new StringBuilder();
				Stopwatch stopwatch = Stopwatch.StartNew();
				long num2 = 0L;
				int num3 = 0;
				do
				{
					int num4 = (int)Math.Min(chunkSize, num);
					byte[] byteBuffer = HostServices.Current.GetByteBuffer(num4, out needsReturn);
					if (needsReturn)
					{
						lock (buffersToReturn)
						{
							buffersToReturn.Add(byteBuffer);
						}
					}
					long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
					if (num2 != elapsedMilliseconds)
					{
						stringBuilder.AppendFormat("a:{0};", elapsedMilliseconds - num2);
						num2 = elapsedMilliseconds;
					}
					int num5 = 0;
					while (num5 < byteBuffer.Length)
					{
						int num6 = stream.Read(byteBuffer, num5, Math.Min(byteBuffer.Length - num5, maxBytesPerRead));
						if (num6 == 0)
						{
							break;
						}
						num5 += num6;
						num3++;
						elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
						if (elapsedMilliseconds - num2 >= 10)
						{
							stringBuilder.AppendFormat("{0}:{1};", num3, elapsedMilliseconds - num2);
							num2 = elapsedMilliseconds;
						}
					}
					num -= num4;
					Atom item4 = Atom.CreateFromAtomSubset(Atom.CreateFromArray(byteBuffer), Range.CreateFromFirstAndSize(0, (ulong)num4));
					atoms.Add(new Tuple<Atom, byte[]>(item4, needsReturn ? byteBuffer : null), cancellationTokenSource.Token);
					elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
					if (num2 != elapsedMilliseconds)
					{
						stringBuilder.AppendFormat("q:{0};", elapsedMilliseconds - num2);
						num2 = elapsedMilliseconds;
					}
					stringBuilder.Append("|");
				}
				while (num > 0);
				atoms.CompleteAdding();
				Log.WriteTag(36488071u, ComponentId.StreamStorage, Log.Level.Verbose, "Finished reading from input stream. Read times: {0}", stringBuilder.ToString());
			}
			catch (Exception)
			{
				cancellationTokenSource.Cancel();
				throw;
			}
		}), cancellationTokenSource.Token);
		bool flag = false;
		try
		{
			while (true)
			{
				bool flag2;
				Tuple<Atom, byte[]> item;
				using (ComponentTracer.Create(ComponentId.BlockedOnReceivingChunks, new VerbosityMessage(Log.Level.Info, Log.LogFlags.LogElapsedTime, "Waiting for next stream chunk to be available"), "RunOnStreamChunks_UsingStreamDotRead", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\StreamStorage\\StreamStorageUtils.cs", 769))
				{
					flag2 = atoms.TryTake(out item, -1, cancellationTokenSource.Token);
				}
				if (!flag2)
				{
					break;
				}
				Atom item2 = item.Item1;
				byte[] item3 = item.Item2;
				try
				{
					action(item2);
					if (item3 != null)
					{
						HostServices.Current.ReturnCopyBuffer(item3);
						lock (buffersToReturn)
						{
							buffersToReturn.Remove(item3);
						}
					}
				}
				catch (OperationCanceledException)
				{
					flag = true;
					throw;
				}
			}
		}
		catch (OperationCanceledException)
		{
			if (flag)
			{
				cancellationTokenSource.Cancel();
				throw;
			}
			task.GetAwaiter().GetResult();
		}
		catch (Exception)
		{
			cancellationTokenSource.Cancel();
			throw;
		}
		finally
		{
			task.ContinueWith(delegate
			{
				lock (buffersToReturn)
				{
					foreach (byte[] item5 in buffersToReturn)
					{
						HostServices.Current.ReturnCopyBuffer(item5);
					}
				}
			});
		}
	}
}
