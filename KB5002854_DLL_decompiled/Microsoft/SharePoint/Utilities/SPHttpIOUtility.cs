using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal static class SPHttpIOUtility
{
	private class ServerScriptTimeoutExtender
	{
		private HttpServerUtility m_server;

		private int m_timeoutOriginal;

		private DateTime m_startTime;

		public ServerScriptTimeoutExtender(HttpServerUtility server)
		{
			m_server = server;
			m_timeoutOriginal = server.ScriptTimeout;
			m_startTime = DateTime.UtcNow;
		}

		public void ExtendScriptTimeout()
		{
			if (!SPFarm.CheckFlag((ServerDebugFlags)32011))
			{
				TimeSpan timeSpan = DateTime.UtcNow - m_startTime;
				m_server.ScriptTimeout = m_timeoutOriginal + Convert.ToInt32(timeSpan.TotalSeconds);
			}
		}
	}

	private class ParallelStreamCopyManager : IDisposable
	{
		private readonly SPFile m_file;

		private readonly long m_offset;

		private readonly long m_length;

		private readonly long m_blockSize;

		private readonly int m_totalBlocks;

		private readonly int m_leastReaders;

		private readonly int m_mostReaders;

		private int m_blockToRead;

		private int m_blockToWrite;

		private Queue<Reader> m_readers;

		private WeightedMovingAverage m_readerCountEstimate;

		private ReusableSPFileStreamPool m_streamPool;

		public ParallelStreamCopyManager(SPFile file, long offset, long length, long blockSize, int initialReaders, int leastReaders, int mostReaders, double readerCountSmoothingFactor)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (offset < 0 || offset >= file.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (length <= 0 || length > file.Length - offset)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			if (leastReaders < 1 || leastReaders > 16)
			{
				throw new ArgumentOutOfRangeException("leastReaders");
			}
			if (mostReaders < leastReaders || mostReaders > 16)
			{
				throw new ArgumentOutOfRangeException("mostReaders");
			}
			if (initialReaders < leastReaders || initialReaders > mostReaders)
			{
				throw new ArgumentOutOfRangeException("initialReaders");
			}
			if (readerCountSmoothingFactor < 0.01 || readerCountSmoothingFactor > 0.99)
			{
				throw new ArgumentOutOfRangeException("readerCountSmoothingFactor");
			}
			if (blockSize < 65536 || blockSize > ReusableBuffer.BufferSizeInBytes)
			{
				throw new ArgumentOutOfRangeException("blockSize");
			}
			m_file = file;
			m_offset = offset;
			m_length = length;
			m_blockSize = blockSize;
			m_totalBlocks = (int)((length % blockSize == 0) ? (length / blockSize) : (length / blockSize + 1));
			m_mostReaders = mostReaders;
			m_leastReaders = leastReaders;
			m_blockToRead = 0;
			m_blockToWrite = 0;
			m_readers = new Queue<Reader>();
			m_readerCountEstimate = new WeightedMovingAverage(initialReaders, readerCountSmoothingFactor);
			m_streamPool = new ReusableSPFileStreamPool(file);
			ULS.SendTraceTag(22419278u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ParallelStreamCopyManager: offset-{0}, len-{1}, block size-{2}, initial readers-{3}, least readers-{4}, most readers-{5}, factor-{6}", offset, length, blockSize, initialReaders, leastReaders, mostReaders, readerCountSmoothingFactor);
		}

		public void WriteToStream(Stream strmOut, Func<bool> isDestStreamStillValid, BlockWroteAction onBlockWrote)
		{
			int numOfNewReadersToStart = GetNumOfNewReadersToStart();
			for (int i = 0; i < numOfNewReadersToStart; i++)
			{
				PushNewReader();
			}
			while (m_blockToWrite < m_totalBlocks && isDestStreamStillValid())
			{
				using Reader reader = WaitForAndPopNextReader();
				if (!isDestStreamStillValid())
				{
					break;
				}
				int bytesRead = reader.BytesRead;
				if (bytesRead != reader.BytesToRead)
				{
					throw new Exception("Cannot read requested number of bytes from source stream");
				}
				numOfNewReadersToStart = GetNumOfNewReadersToStart();
				for (int j = 0; j < numOfNewReadersToStart; j++)
				{
					PushNewReader();
				}
				int num = WriteInternal(strmOut, reader.Buffer, reader.BytesRead);
				m_readerCountEstimate.Update((double)reader.Duration * 1.1 / (double)num);
				onBlockWrote?.Invoke(m_blockToWrite, reader.Offset, reader.BytesToRead, reader.Duration, num, m_readers.Count, m_readerCountEstimate.Value);
				m_blockToWrite++;
			}
		}

		public void Dispose()
		{
			foreach (Reader reader in m_readers)
			{
				reader.Dispose();
			}
			m_streamPool.Dispose();
		}

		private int GetNumOfNewReadersToStart()
		{
			int val = (int)Math.Round(m_readerCountEstimate.Value);
			int val2 = Math.Max(val, m_leastReaders) - m_readers.Count;
			val2 = Math.Min(val2, m_totalBlocks - m_blockToRead);
			return Math.Min(val2, m_mostReaders - m_readers.Count);
		}

		private void PushNewReader()
		{
			Reader reader = new Reader();
			m_readers.Enqueue(reader);
			reader.Offset = m_blockToRead * m_blockSize;
			reader.BytesToRead = ((m_blockToRead == m_totalBlocks - 1) ? (m_length - m_blockSize * (m_totalBlocks - 1)) : m_blockSize);
			reader.SourceStream = m_streamPool.OpenStream();
			reader.Buffer = new ReusableBuffer();
			reader.Task = Task.Run(delegate
			{
				ReadInternal(reader);
			});
			m_blockToRead++;
		}

		private Reader WaitForAndPopNextReader()
		{
			if (m_readers.Count == 0)
			{
				throw new Exception("Attempt to wait for next task, but there is not task to wait.");
			}
			Reader reader = m_readers.Peek();
			reader.Task.Wait();
			return m_readers.Dequeue();
		}

		private static void ReadInternal(Reader reader)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			reader.SourceStream.Position = reader.Offset;
			int bytesRead = reader.SourceStream.Read(reader.Buffer.Buffer, 0, (int)reader.BytesToRead);
			stopwatch.Stop();
			reader.BytesRead = bytesRead;
			reader.Duration = (int)stopwatch.ElapsedMilliseconds;
		}

		private static int WriteInternal(Stream stream, ReusableBuffer buffer, int length)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			stream.Write(buffer.Buffer, 0, length);
			stopwatch.Stop();
			return (int)stopwatch.ElapsedMilliseconds;
		}
	}

	private class Reader : IDisposable
	{
		public Task Task { get; set; }

		public ReusableSPFileStream SourceStream { get; set; }

		public long Offset { get; set; }

		public long BytesToRead { get; set; }

		public ReusableBuffer Buffer { get; set; }

		public int BytesRead { get; set; }

		public int Duration { get; set; }

		public void Dispose()
		{
			if (Task != null)
			{
				Task.Wait();
			}
			if (Buffer != null)
			{
				Buffer.Dispose();
			}
			if (SourceStream != null)
			{
				SourceStream.Dispose();
			}
		}
	}

	private class ReusableSPFileStreamPool : IDisposable
	{
		private readonly SPFile m_file;

		private readonly HashSet<Stream> m_busyStreams = new HashSet<Stream>();

		private readonly Queue<Stream> m_idleStreams = new Queue<Stream>();

		public ReusableSPFileStreamPool(SPFile file)
		{
			m_file = file;
		}

		public ReusableSPFileStream OpenStream()
		{
			Stream stream = null;
			stream = ((m_idleStreams.Count <= 0) ? m_file.OpenBinaryStream((SPOpenBinaryOptions)128) : m_idleStreams.Dequeue());
			m_busyStreams.Add(stream);
			return new ReusableSPFileStream(stream, this);
		}

		public void RecycleStream(Stream stream)
		{
			m_idleStreams.Enqueue(stream);
			m_busyStreams.Remove(stream);
		}

		public void Dispose()
		{
			foreach (Stream idleStream in m_idleStreams)
			{
				idleStream.Dispose();
			}
			if (m_busyStreams.Count > 0)
			{
				throw new Exception("Attempt to dispose stream pool while streams are still busy");
			}
		}
	}

	private class ReusableSPFileStream : IDisposable
	{
		private readonly Stream m_stream;

		private readonly ReusableSPFileStreamPool m_pool;

		public long Position
		{
			get
			{
				return m_stream.Position;
			}
			set
			{
				m_stream.Position = value;
			}
		}

		public ReusableSPFileStream(Stream stream, ReusableSPFileStreamPool pool)
		{
			m_stream = stream;
			m_pool = pool;
		}

		public int Read(byte[] buffer, int offset, int length)
		{
			return m_stream.Read(buffer, offset, length);
		}

		public void Dispose()
		{
			m_pool.RecycleStream(m_stream);
		}
	}

	private class WeightedMovingAverage
	{
		private readonly double m_factor;

		public double Value { get; private set; }

		public WeightedMovingAverage(double initialValue, double factor)
		{
			Value = initialValue;
			m_factor = factor;
		}

		public void Update(double newValue)
		{
			Value = Value * (1.0 - m_factor) + newValue * m_factor;
		}
	}

	private delegate void BlockWroteAction(int blockIndex, long offset, long length, int readDuration, int writeDuration, int readersCount, double readerCountEstimate);

	private class AsyncReadResult
	{
		public long Duration { get; set; }

		public int BytesRead { get; set; }
	}

	private static readonly Guid SendResponseStatsToPodsKillswtichId = new Guid("290de7ab-023d-435c-a3f9-e59a073e5b95");

	private static readonly Guid DownloadPipeliningKillswitchId = new Guid("2aefd1b2-1b42-49f0-a03d-2f2a5f062824");

	private static readonly Guid CobaltStreamCopyKillswitchId = new Guid("2383EE96-AC93-434D-9DFA-621897704A7B");

	private static readonly Guid CobaltStreamCopyPrefetchKillswitchId = new Guid("137348B3-D7C7-49B8-8D9A-2704B6FDDFB3");

	internal static void WriteStreamToResponse(Stream strm, HttpContext context, long offset, long cbLength)
	{
		using (new SPMonitoredScope("WriteStreamToHttpResponse", 1000u))
		{
			HttpServerUtility server = context.Server;
			HttpRequest request = context.Request;
			HttpResponse response = context.Response;
			try
			{
				if (cbLength == 0)
				{
					return;
				}
				ServerScriptTimeoutExtender scriptTimeoutExtender = new ServerScriptTimeoutExtender(server);
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseQueryStringParametersForDownload);
				bool bufferOutput = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseOutputBufferingForDownload);
				if (flag && request.QueryString["_bo"] != null)
				{
					bufferOutput = request.QueryString["_bo"] == "1";
				}
				response.BufferOutput = bufferOutput;
				bool flag2 = false;
				if (!SPKillSwitch.IsActivated(CobaltStreamCopyKillswitchId, "12/06/2017", "Use cobalt StreamCopy for download") && SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableCobaltStreamCopy))
				{
					flag2 = true;
				}
				string text = request.QueryString["_wm"];
				if (flag && text != null)
				{
					switch (text)
					{
					case "asyncwrite":
						WriteStreamToResponseInternalAsyncWrite(strm, context, offset, cbLength, scriptTimeoutExtender);
						break;
					case "asyncread":
						WriteStreamToResponseInternalAsyncRead(strm, context, offset, cbLength, scriptTimeoutExtender);
						break;
					case "streamcopy":
						WriteStreamToResponseInternalWithStreamCopy(strm, context, offset, cbLength, scriptTimeoutExtender);
						break;
					case "prefetch":
						WriteStreamToResponseInternalWithStreamCopy(strm, context, offset, cbLength, scriptTimeoutExtender, prefetch: true);
						break;
					default:
						WriteStreamToResponseInternalSynchronously(strm, context, offset, cbLength, scriptTimeoutExtender);
						break;
					}
				}
				else if (!SPKillSwitch.IsActivated(DownloadPipeliningKillswitchId, "11/03/2017", "Pipeline read/write in downloads"))
				{
					if (flag2)
					{
						WriteStreamToResponseInternalWithStreamCopy(strm, context, offset, cbLength, scriptTimeoutExtender);
					}
					else
					{
						WriteStreamToResponseInternalAsyncWrite(strm, context, offset, cbLength, scriptTimeoutExtender);
					}
				}
				else
				{
					WriteStreamToResponseInternalSynchronously(strm, context, offset, cbLength, scriptTimeoutExtender);
				}
			}
			catch
			{
				response.Clear();
				response.Close();
				throw;
			}
		}
	}

	internal static void WriteFileToResponse(SPFile file, HttpContext context, long offset, long length)
	{
		using (new SPMonitoredScope("WriteFileToResponse", 1000u))
		{
			HttpRequest request = context.Request;
			HttpServerUtility server = context.Server;
			HttpResponse response = context.Response;
			Stream outputStream = response.OutputStream;
			response.BufferOutput = request.QueryString["_bo"] == "1";
			bool logWriteEvent = request.QueryString["_lw"] == "1";
			if (!int.TryParse(request.QueryString["_ir"], out var result))
			{
				result = 3;
			}
			if (!int.TryParse(request.QueryString["_lr"], out var result2))
			{
				result2 = 1;
			}
			if (!int.TryParse(request.QueryString["_mr"], out var result3))
			{
				result3 = 8;
			}
			if (!int.TryParse(request.QueryString["_bs"], out var result4))
			{
				result4 = 8388608;
			}
			if (!double.TryParse(request.QueryString["_sf"], out var result5))
			{
				result5 = 0.4;
			}
			using ParallelStreamCopyManager parallelStreamCopyManager = new ParallelStreamCopyManager(file, offset, length, result4, result, result2, result3, result5);
			Func<bool> isDestStreamStillValid = () => response.IsClientConnected;
			ServerScriptTimeoutExtender extender = new ServerScriptTimeoutExtender(server);
			long bytesCopied = 0L;
			BlockWroteAction onBlockWrote = delegate(int blockIndex, long blockOffset, long blockLength, int readDuration, int writeDuration, int readersCount, double readerCountEstimate)
			{
				extender.ExtendScriptTimeout();
				bytesCopied += length;
				if (logWriteEvent)
				{
					ULS.SendTraceTag(22419279u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "WriteFileToResponse: wrote block-{0}, read-{1}ms, write-{2}ms, readers-{3}, readers estimate: {4:0.0}", blockIndex, readDuration, writeDuration, readersCount, readerCountEstimate);
				}
			};
			parallelStreamCopyManager.WriteToStream(outputStream, isDestStreamStillValid, onBlockWrote);
			IncreaseFileIOPerfStatValue(context.Items, "BWTC", bytesCopied);
		}
	}

	private static void WriteStreamToResponseInternalAsyncWrite(Stream strm, HttpContext context, long offset, long cbLength, ServerScriptTimeoutExtender scriptTimeoutExtender)
	{
		HttpResponse response = context.Response;
		_ = context.Request;
		Stream strmOut = response.OutputStream;
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		long num = 0L;
		bool flag = true;
		long num2 = 0L;
		Task<long> task = null;
		using ReusableBuffer reusableBuffer = new ReusableBuffer();
		using ReusableBuffer reusableBuffer2 = new ReusableBuffer();
		byte[] a = reusableBuffer.Buffer;
		byte[] writeBuffer = reusableBuffer2.Buffer;
		int? blockSizeFromQueryString = GetBlockSizeFromQueryString(context.Request);
		int num3 = (blockSizeFromQueryString.HasValue ? blockSizeFromQueryString.Value : a.Length);
		strm.Position = offset;
		int num4 = a.Length;
		SPWebService contentService = SPWebService.ContentService;
		if (null != contentService)
		{
			num4 = contentService.TransmitBufferSize;
		}
		int num5 = GetBlockSizeFromQueryString(context.Request) ?? num4;
		Stopwatch stopwatch3 = new Stopwatch();
		Stopwatch stopwatch4 = new Stopwatch();
		IDictionary items = context.Items;
		while (cbLength > 0)
		{
			try
			{
				int cb = 0;
				stopwatch3.Start();
				if (flag)
				{
					stopwatch.Start();
					AddOncePerfStatValue(items, "FRD");
					cb = strm.Read(a, 0, (int)Math.Min(num3, cbLength));
					stopwatch.Stop();
				}
				else
				{
					stopwatch.Start();
					cb = strm.Read(a, 0, (int)Math.Min(num5, cbLength));
					stopwatch.Stop();
				}
				stopwatch3.Stop();
				stopwatch4.Start();
				if (task != null)
				{
					stopwatch2.Start();
					using (ComponentTracer.Create(ComponentId.ResponseTransmission, "WriteStreamToResponseInternalAsyncWrite", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPHttpIOUtility.cs", 692))
					{
						task.Wait();
					}
					stopwatch2.Stop();
					num2 += task.Result;
					task = null;
				}
				stopwatch4.Stop();
				SPUtility.Swap(ref a, ref writeBuffer);
				if (cb <= 0 || !response.IsClientConnected)
				{
					break;
				}
				if (!flag)
				{
					task = Task.Run(() => WriteStreamAsyncWithTimings(strmOut, writeBuffer, 0, cb));
					num += cb;
				}
				else
				{
					stopwatch4.Start();
					stopwatch2.Start();
					using (ComponentTracer.Create(ComponentId.ResponseTransmission, "WriteStreamToResponseInternalAsyncWrite", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPHttpIOUtility.cs", 727))
					{
						AddOncePerfStatValue(items, "FWD");
						strmOut.Write(writeBuffer, 0, cb);
					}
					num += cb;
					stopwatch2.Stop();
					stopwatch4.Stop();
					flag = false;
				}
				cbLength -= cb;
				ULS.SendTraceTag(34669463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WriteStreamToResponseInternalAsyncWrite: Loop write {0}ms, loop read {1}ms", stopwatch4.ElapsedMilliseconds, stopwatch3.ElapsedMilliseconds);
				stopwatch4.Reset();
				stopwatch3.Reset();
				scriptTimeoutExtender.ExtendScriptTimeout();
				continue;
			}
			catch
			{
				task?.Wait();
				throw;
			}
		}
		if (task != null)
		{
			stopwatch2.Start();
			using (ComponentTracer.Create(ComponentId.ResponseTransmission, "WriteStreamToResponseInternalAsyncWrite", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPHttpIOUtility.cs", 778))
			{
				task.Wait();
			}
			num2 += task.Result;
			stopwatch2.Stop();
		}
		IncreaseFileIOPerfStatValue(context.Items, "AWD", num2);
		IncreaseFileIOPerfStatValue(context.Items, "NWD", stopwatch2.ElapsedMilliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "CRD", stopwatch.ElapsedMilliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "BWTC", num);
		ULS.SendTraceTag(22344330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalAsyncWrite: Async write {0}ms, async nonoverlapped write {1}ms, sync read {2}ms", num2, stopwatch2.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds);
	}

	private static void WriteStreamToResponseInternalAsyncRead(Stream strm, HttpContext context, long offset, long cbLength, ServerScriptTimeoutExtender scriptTimeoutExtender)
	{
		HttpResponse response = context.Response;
		Stream outputStream = response.OutputStream;
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		long num = 0L;
		long num2 = 0L;
		using ReusableBuffer reusableBuffer = new ReusableBuffer();
		using ReusableBuffer reusableBuffer2 = new ReusableBuffer();
		byte[] readBuffer = reusableBuffer.Buffer;
		byte[] b = reusableBuffer2.Buffer;
		strm.Position = offset;
		Task<AsyncReadResult> task = Task.Run(() => ReadStreamAsyncWithTimings(strm, readBuffer, 0, (int)Math.Min(readBuffer.Length, cbLength)));
		while (cbLength > 0 && response.IsClientConnected)
		{
			stopwatch.Start();
			task.Wait();
			stopwatch.Stop();
			num += task.Result.Duration;
			int bytesRead = task.Result.BytesRead;
			if (bytesRead == 0 || !response.IsClientConnected)
			{
				break;
			}
			SPUtility.Swap(ref readBuffer, ref b);
			if (bytesRead < cbLength)
			{
				task = Task.Run(() => ReadStreamAsyncWithTimings(strm, readBuffer, 0, (int)Math.Min(readBuffer.Length, cbLength - bytesRead)));
			}
			stopwatch2.Start();
			outputStream.Write(b, 0, bytesRead);
			stopwatch2.Stop();
			num2 += bytesRead;
			cbLength -= bytesRead;
			scriptTimeoutExtender.ExtendScriptTimeout();
		}
		task.Wait();
		IncreaseFileIOPerfStatValue(context.Items, "RWD", stopwatch2.ElapsedMilliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "CRD", num);
		IncreaseFileIOPerfStatValue(context.Items, "NRD", stopwatch.ElapsedMilliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "BWTC", num2);
		ULS.SendTraceTag(22344331u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalAsyncRead: Async read {0}ms, async nonoverlapped read {1}ms, sync write {2}ms", num, stopwatch.ElapsedMilliseconds, stopwatch2.ElapsedMilliseconds);
	}

	private static void WriteStreamToResponseInternalWithStreamCopy(Stream strm, HttpContext context, long offset, long cbLength, ServerScriptTimeoutExtender scriptTimeoutExtender, bool prefetch = false)
	{
		HttpResponse response = context.Response;
		Stream outputStream = response.OutputStream;
		StreamCopy.CopyStreamPollAction onPoll = delegate
		{
			scriptTimeoutExtender.ExtendScriptTimeout();
		};
		Func<bool> isDestStreamStillValid = () => response.IsClientConnected;
		int? blockSizeFromQueryString = GetBlockSizeFromQueryString(context.Request);
		long num = 0L;
		Stopwatch stopwatch = (Stopwatch)context.Items["requestTimelineMs"];
		if (stopwatch != null)
		{
			num = stopwatch.ElapsedMilliseconds;
		}
		Stopwatch stopwatch2 = Stopwatch.StartNew();
		strm.Position = offset;
		StreamCopy.CopyResult copyResult = new StreamCopy.CopyResult();
		try
		{
			if (prefetch && !SPKillSwitch.IsActivated(CobaltStreamCopyPrefetchKillswitchId, "02/02/2018", "Use cobalt StreamCopy with prefetch for download"))
			{
				copyResult = StreamCopy.CopyStreamParallelPrefetch(strm, outputStream, cbLength, mustCopyExactCountOfBytes: true, 8, isDestStreamStillValid, blockSizeFromQueryString);
				ULS.SendTraceTag(35734040u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalWithStreamCopy: StreamCopy.CopyStreamParallelPrefetch takes {0}ms, writeWaitDuration {1}ms", stopwatch2.ElapsedMilliseconds, copyResult.WriteWaitDuration.Milliseconds);
			}
			else
			{
				copyResult = StreamCopy.CopyStreamAsync(strm, outputStream, cbLength, mustCopyExactCountOfBytes: true, overlapped: true, destLengthOptimization: false, synchronous: true, onPoll, isDestStreamStillValid, 0, blockSizeFromQueryString).GetAwaiter().GetResult();
				ULS.SendTraceTag(22344332u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalWithStreamCopy: StreamCopy.CopyStreamAsync takes {0}ms", stopwatch2.ElapsedMilliseconds);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33645644u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalWithStreamCopy: Exception performing stream copy StreamCopy {0}", ex);
		}
		stopwatch2.Stop();
		IncreaseFileIOPerfStatValue(context.Items, "FRD", num + copyResult.FirstByteReadDuration.Milliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "FWD", num + copyResult.FirstByteWrittenDuration.Milliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "CRD", copyResult.ReadDuration.Milliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "RWD", copyResult.WriteDuration.Milliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "BWTC", copyResult.BytesActuallyCopied);
	}

	private static void WriteStreamToResponseInternalSynchronously(Stream strm, HttpContext context, long offset, long cbLength, ServerScriptTimeoutExtender scriptTimeoutExtender)
	{
		_ = context.Request;
		HttpResponse response = context.Response;
		Stream outputStream = response.OutputStream;
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		long num = 0L;
		strm.Position = offset;
		using (ReusableBuffer reusableBuffer = new ReusableBuffer())
		{
			byte[] buffer = reusableBuffer.Buffer;
			int num2 = buffer.Length;
			SPWebService contentService = SPWebService.ContentService;
			if (null != contentService)
			{
				num2 = contentService.TransmitBufferSize;
			}
			int num3 = GetBlockSizeFromQueryString(context.Request) ?? num2;
			IDictionary items = context.Items;
			while (cbLength > 0)
			{
				stopwatch.Start();
				AddOncePerfStatValue(items, "FRD");
				int num4 = strm.Read(buffer, 0, (int)Math.Min(num3, cbLength));
				stopwatch.Stop();
				if (num4 > 0 && response.IsClientConnected)
				{
					stopwatch2.Start();
					using (ComponentTracer.Create(ComponentId.ResponseTransmission, "WriteStreamToResponseInternalSynchronously", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPHttpIOUtility.cs", 1020))
					{
						AddOncePerfStatValue(items, "FWD");
						outputStream.Write(buffer, 0, num4);
					}
					num += num4;
					stopwatch2.Stop();
					cbLength -= num4;
					scriptTimeoutExtender.ExtendScriptTimeout();
					continue;
				}
				break;
			}
		}
		IncreaseFileIOPerfStatValue(context.Items, "RWD", stopwatch2.ElapsedMilliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "CRD", stopwatch.ElapsedMilliseconds);
		IncreaseFileIOPerfStatValue(context.Items, "BWTC", num);
		ULS.SendTraceTag(22344333u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalSynchronously: Sync write: {0}ms, sync read {1}ms", stopwatch2.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds);
	}

	private static long WriteStreamAsyncWithTimings(Stream strm, byte[] buffer, int offset, int length)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		strm.Write(buffer, offset, length);
		stopwatch.Stop();
		return stopwatch.ElapsedMilliseconds;
	}

	private static AsyncReadResult ReadStreamAsyncWithTimings(Stream strm, byte[] buffer, int offset, int length)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		int bytesRead = strm.Read(buffer, offset, length);
		stopwatch.Stop();
		AsyncReadResult asyncReadResult = new AsyncReadResult();
		asyncReadResult.Duration = stopwatch.ElapsedMilliseconds;
		asyncReadResult.BytesRead = bytesRead;
		return asyncReadResult;
	}

	private static void IncreaseFileIOPerfStatValue(IDictionary dict, string key, long amountToIncrease)
	{
		long num = (dict[key] as long?) ?? 0;
		dict[key] = num + amountToIncrease;
	}

	private static void AddOncePerfStatValue(IDictionary dict, string key)
	{
		if (!dict.Contains(key))
		{
			Stopwatch stopwatch = (Stopwatch)dict["requestTimelineMs"];
			if (stopwatch != null)
			{
				dict[key] = stopwatch.ElapsedMilliseconds;
			}
		}
	}

	private static int? GetBlockSizeFromQueryString(HttpRequest request)
	{
		if (int.TryParse(request.QueryString["_bs"], out var result))
		{
			return Math.Max(1024, Math.Min(result, 8388608));
		}
		return null;
	}
}
