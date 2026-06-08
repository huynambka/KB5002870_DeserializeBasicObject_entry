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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002056 RID: 8278
	internal static class SPHttpIOUtility
	{
		// Token: 0x060145D3 RID: 83411 RVA: 0x007E09D8 File Offset: 0x007DEBD8
		internal static void WriteStreamToResponse(Stream strm, HttpContext context, long offset, long cbLength)
		{
			using (new SPMonitoredScope("WriteStreamToHttpResponse", 1000U, new ISPScopedPerformanceMonitor[0]))
			{
				HttpServerUtility server = context.Server;
				HttpRequest request = context.Request;
				HttpResponse response = context.Response;
				try
				{
					if (cbLength != 0L)
					{
						SPHttpIOUtility.ServerScriptTimeoutExtender serverScriptTimeoutExtender = new SPHttpIOUtility.ServerScriptTimeoutExtender(server);
						bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseQueryStringParametersForDownload);
						bool flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseOutputBufferingForDownload);
						if (flag && request.QueryString["_bo"] != null)
						{
							flag2 = request.QueryString["_bo"] == "1";
						}
						response.BufferOutput = flag2;
						bool flag3 = false;
						if (!SPKillSwitch.IsActivated(SPHttpIOUtility.CobaltStreamCopyKillswitchId, "12/06/2017", "Use cobalt StreamCopy for download") && SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableCobaltStreamCopy))
						{
							flag3 = true;
						}
						string text = request.QueryString["_wm"];
						if (flag && text != null)
						{
							string text2;
							if ((text2 = text) != null)
							{
								if (text2 == "asyncwrite")
								{
									SPHttpIOUtility.WriteStreamToResponseInternalAsyncWrite(strm, context, offset, cbLength, serverScriptTimeoutExtender);
									goto IL_01A3;
								}
								if (text2 == "asyncread")
								{
									SPHttpIOUtility.WriteStreamToResponseInternalAsyncRead(strm, context, offset, cbLength, serverScriptTimeoutExtender);
									goto IL_01A3;
								}
								if (text2 == "streamcopy")
								{
									SPHttpIOUtility.WriteStreamToResponseInternalWithStreamCopy(strm, context, offset, cbLength, serverScriptTimeoutExtender, false);
									goto IL_01A3;
								}
								if (text2 == "prefetch")
								{
									SPHttpIOUtility.WriteStreamToResponseInternalWithStreamCopy(strm, context, offset, cbLength, serverScriptTimeoutExtender, true);
									goto IL_01A3;
								}
							}
							SPHttpIOUtility.WriteStreamToResponseInternalSynchronously(strm, context, offset, cbLength, serverScriptTimeoutExtender);
						}
						else if (!SPKillSwitch.IsActivated(SPHttpIOUtility.DownloadPipeliningKillswitchId, "11/03/2017", "Pipeline read/write in downloads"))
						{
							if (flag3)
							{
								SPHttpIOUtility.WriteStreamToResponseInternalWithStreamCopy(strm, context, offset, cbLength, serverScriptTimeoutExtender, false);
							}
							else
							{
								SPHttpIOUtility.WriteStreamToResponseInternalAsyncWrite(strm, context, offset, cbLength, serverScriptTimeoutExtender);
							}
						}
						else
						{
							SPHttpIOUtility.WriteStreamToResponseInternalSynchronously(strm, context, offset, cbLength, serverScriptTimeoutExtender);
						}
						IL_01A3:;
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

		// Token: 0x060145D4 RID: 83412 RVA: 0x007E0C90 File Offset: 0x007DEE90
		internal static void WriteFileToResponse(SPFile file, HttpContext context, long offset, long length)
		{
			using (new SPMonitoredScope("WriteFileToResponse", 1000U, new ISPScopedPerformanceMonitor[0]))
			{
				HttpRequest request = context.Request;
				HttpServerUtility server = context.Server;
				HttpResponse response = context.Response;
				Stream outputStream = response.OutputStream;
				response.BufferOutput = request.QueryString["_bo"] == "1";
				bool logWriteEvent = request.QueryString["_lw"] == "1";
				int num;
				if (!int.TryParse(request.QueryString["_ir"], out num))
				{
					num = 3;
				}
				int num2;
				if (!int.TryParse(request.QueryString["_lr"], out num2))
				{
					num2 = 1;
				}
				int num3;
				if (!int.TryParse(request.QueryString["_mr"], out num3))
				{
					num3 = 8;
				}
				int num4;
				if (!int.TryParse(request.QueryString["_bs"], out num4))
				{
					num4 = 8388608;
				}
				double num5;
				if (!double.TryParse(request.QueryString["_sf"], out num5))
				{
					num5 = 0.4;
				}
				using (SPHttpIOUtility.ParallelStreamCopyManager parallelStreamCopyManager = new SPHttpIOUtility.ParallelStreamCopyManager(file, offset, length, (long)num4, num, num2, num3, num5))
				{
					Func<bool> func = () => response.IsClientConnected;
					SPHttpIOUtility.ServerScriptTimeoutExtender extender = new SPHttpIOUtility.ServerScriptTimeoutExtender(server);
					long bytesCopied = 0L;
					SPHttpIOUtility.BlockWroteAction blockWroteAction = delegate(int blockIndex, long blockOffset, long blockLength, int readDuration, int writeDuration, int readersCount, double readerCountEstimate)
					{
						extender.ExtendScriptTimeout();
						bytesCopied += length;
						if (logWriteEvent)
						{
							ULS.SendTraceTag(22419279U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "WriteFileToResponse: wrote block-{0}, read-{1}ms, write-{2}ms, readers-{3}, readers estimate: {4:0.0}", new object[] { blockIndex, readDuration, writeDuration, readersCount, readerCountEstimate });
						}
					};
					parallelStreamCopyManager.WriteToStream(outputStream, func, blockWroteAction);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "BWTC", bytesCopied);
				}
			}
		}

		// Token: 0x060145D5 RID: 83413 RVA: 0x007E0EFC File Offset: 0x007DF0FC
		private static void WriteStreamToResponseInternalAsyncWrite(Stream strm, HttpContext context, long offset, long cbLength, SPHttpIOUtility.ServerScriptTimeoutExtender scriptTimeoutExtender)
		{
			HttpResponse response = context.Response;
			HttpRequest request = context.Request;
			Stream strmOut = response.OutputStream;
			Stopwatch stopwatch = new Stopwatch();
			Stopwatch stopwatch2 = new Stopwatch();
			long num = 0L;
			bool flag = true;
			long num2 = 0L;
			Task<long> task = null;
			using (ReusableBuffer reusableBuffer = new ReusableBuffer(null))
			{
				using (ReusableBuffer reusableBuffer2 = new ReusableBuffer(null))
				{
					byte[] buffer = reusableBuffer.Buffer;
					byte[] writeBuffer = reusableBuffer2.Buffer;
					int? blockSizeFromQueryString = SPHttpIOUtility.GetBlockSizeFromQueryString(context.Request);
					int num3 = ((blockSizeFromQueryString != null) ? blockSizeFromQueryString.Value : buffer.Length);
					strm.Position = offset;
					int num4 = buffer.Length;
					SPWebService contentService = SPWebService.ContentService;
					if (null != contentService)
					{
						num4 = contentService.TransmitBufferSize;
					}
					int num5 = SPHttpIOUtility.GetBlockSizeFromQueryString(context.Request) ?? num4;
					Stopwatch stopwatch3 = new Stopwatch();
					Stopwatch stopwatch4 = new Stopwatch();
					IDictionary items = context.Items;
					while (cbLength > 0L)
					{
						try
						{
							int cb = 0;
							stopwatch3.Start();
							if (flag)
							{
								stopwatch.Start();
								SPHttpIOUtility.AddOncePerfStatValue(items, "FRD");
								cb = strm.Read(buffer, 0, (int)Math.Min((long)num3, cbLength));
								stopwatch.Stop();
							}
							else
							{
								stopwatch.Start();
								cb = strm.Read(buffer, 0, (int)Math.Min((long)num5, cbLength));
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
							SPUtility.Swap<byte[]>(ref buffer, ref writeBuffer);
							if (cb <= 0)
							{
								break;
							}
							if (!response.IsClientConnected)
							{
								break;
							}
							if (!flag)
							{
								task = Task.Run<long>(() => SPHttpIOUtility.WriteStreamAsyncWithTimings(strmOut, writeBuffer, 0, cb));
								num += (long)cb;
							}
							else
							{
								stopwatch4.Start();
								stopwatch2.Start();
								using (ComponentTracer.Create(ComponentId.ResponseTransmission, "WriteStreamToResponseInternalAsyncWrite", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPHttpIOUtility.cs", 727))
								{
									SPHttpIOUtility.AddOncePerfStatValue(items, "FWD");
									strmOut.Write(writeBuffer, 0, cb);
								}
								num += (long)cb;
								stopwatch2.Stop();
								stopwatch4.Stop();
								flag = false;
							}
							cbLength -= (long)cb;
							ULS.SendTraceTag(34669463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WriteStreamToResponseInternalAsyncWrite: Loop write {0}ms, loop read {1}ms", new object[] { stopwatch4.ElapsedMilliseconds, stopwatch3.ElapsedMilliseconds });
							stopwatch4.Reset();
							stopwatch3.Reset();
							scriptTimeoutExtender.ExtendScriptTimeout();
						}
						catch
						{
							if (task != null)
							{
								task.Wait();
							}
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
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "AWD", num2);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "NWD", stopwatch2.ElapsedMilliseconds);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "CRD", stopwatch.ElapsedMilliseconds);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "BWTC", num);
					ULS.SendTraceTag(22344330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalAsyncWrite: Async write {0}ms, async nonoverlapped write {1}ms, sync read {2}ms", new object[] { num2, stopwatch2.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds });
				}
			}
		}

		// Token: 0x060145D6 RID: 83414 RVA: 0x007E1478 File Offset: 0x007DF678
		private static void WriteStreamToResponseInternalAsyncRead(Stream strm, HttpContext context, long offset, long cbLength, SPHttpIOUtility.ServerScriptTimeoutExtender scriptTimeoutExtender)
		{
			HttpResponse response = context.Response;
			Stream outputStream = response.OutputStream;
			Stopwatch stopwatch = new Stopwatch();
			Stopwatch stopwatch2 = new Stopwatch();
			long num = 0L;
			long num2 = 0L;
			using (ReusableBuffer reusableBuffer = new ReusableBuffer(null))
			{
				using (ReusableBuffer reusableBuffer2 = new ReusableBuffer(null))
				{
					byte[] readBuffer = reusableBuffer.Buffer;
					byte[] buffer = reusableBuffer2.Buffer;
					strm.Position = offset;
					Task<SPHttpIOUtility.AsyncReadResult> task = Task.Run<SPHttpIOUtility.AsyncReadResult>(() => SPHttpIOUtility.ReadStreamAsyncWithTimings(strm, readBuffer, 0, (int)Math.Min((long)readBuffer.Length, cbLength)));
					while (cbLength > 0L && response.IsClientConnected)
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
						SPUtility.Swap<byte[]>(ref readBuffer, ref buffer);
						if ((long)bytesRead < cbLength)
						{
							task = Task.Run<SPHttpIOUtility.AsyncReadResult>(() => SPHttpIOUtility.ReadStreamAsyncWithTimings(strm, readBuffer, 0, (int)Math.Min((long)readBuffer.Length, cbLength - (long)bytesRead)));
						}
						stopwatch2.Start();
						outputStream.Write(buffer, 0, bytesRead);
						stopwatch2.Stop();
						num2 += (long)bytesRead;
						cbLength -= (long)bytesRead;
						scriptTimeoutExtender.ExtendScriptTimeout();
					}
					task.Wait();
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "RWD", stopwatch2.ElapsedMilliseconds);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "CRD", num);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "NRD", stopwatch.ElapsedMilliseconds);
					SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "BWTC", num2);
					ULS.SendTraceTag(22344331U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalAsyncRead: Async read {0}ms, async nonoverlapped read {1}ms, sync write {2}ms", new object[] { num, stopwatch.ElapsedMilliseconds, stopwatch2.ElapsedMilliseconds });
				}
			}
		}

		// Token: 0x060145D7 RID: 83415 RVA: 0x007E1744 File Offset: 0x007DF944
		private static void WriteStreamToResponseInternalWithStreamCopy(Stream strm, HttpContext context, long offset, long cbLength, SPHttpIOUtility.ServerScriptTimeoutExtender scriptTimeoutExtender, bool prefetch = false)
		{
			HttpResponse response = context.Response;
			Stream outputStream = response.OutputStream;
			StreamCopy.CopyStreamPollAction copyStreamPollAction = delegate(long bytesCopiedSoFar)
			{
				scriptTimeoutExtender.ExtendScriptTimeout();
			};
			Func<bool> func = () => response.IsClientConnected;
			int? blockSizeFromQueryString = SPHttpIOUtility.GetBlockSizeFromQueryString(context.Request);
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
				if (prefetch && !SPKillSwitch.IsActivated(SPHttpIOUtility.CobaltStreamCopyPrefetchKillswitchId, "02/02/2018", "Use cobalt StreamCopy with prefetch for download"))
				{
					copyResult = StreamCopy.CopyStreamParallelPrefetch(strm, outputStream, cbLength, true, 8, func, blockSizeFromQueryString, null);
					ULS.SendTraceTag(35734040U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalWithStreamCopy: StreamCopy.CopyStreamParallelPrefetch takes {0}ms, writeWaitDuration {1}ms", new object[]
					{
						stopwatch2.ElapsedMilliseconds,
						copyResult.WriteWaitDuration.Milliseconds
					});
				}
				else
				{
					copyResult = StreamCopy.CopyStreamAsync(strm, outputStream, cbLength, true, true, false, true, copyStreamPollAction, func, 0, blockSizeFromQueryString, null).GetAwaiter().GetResult();
					ULS.SendTraceTag(22344332U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalWithStreamCopy: StreamCopy.CopyStreamAsync takes {0}ms", new object[] { stopwatch2.ElapsedMilliseconds });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(33645644U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalWithStreamCopy: Exception performing stream copy StreamCopy {0}", new object[] { ex });
			}
			stopwatch2.Stop();
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "FRD", num + (long)copyResult.FirstByteReadDuration.Milliseconds);
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "FWD", num + (long)copyResult.FirstByteWrittenDuration.Milliseconds);
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "CRD", (long)copyResult.ReadDuration.Milliseconds);
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "RWD", (long)copyResult.WriteDuration.Milliseconds);
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "BWTC", copyResult.BytesActuallyCopied);
		}

		// Token: 0x060145D8 RID: 83416 RVA: 0x007E1978 File Offset: 0x007DFB78
		private static void WriteStreamToResponseInternalSynchronously(Stream strm, HttpContext context, long offset, long cbLength, SPHttpIOUtility.ServerScriptTimeoutExtender scriptTimeoutExtender)
		{
			HttpRequest request = context.Request;
			HttpResponse response = context.Response;
			Stream outputStream = response.OutputStream;
			Stopwatch stopwatch = new Stopwatch();
			Stopwatch stopwatch2 = new Stopwatch();
			long num = 0L;
			strm.Position = offset;
			using (ReusableBuffer reusableBuffer = new ReusableBuffer(null))
			{
				byte[] buffer = reusableBuffer.Buffer;
				int num2 = buffer.Length;
				SPWebService contentService = SPWebService.ContentService;
				if (null != contentService)
				{
					num2 = contentService.TransmitBufferSize;
				}
				int num3 = SPHttpIOUtility.GetBlockSizeFromQueryString(context.Request) ?? num2;
				IDictionary items = context.Items;
				while (cbLength > 0L)
				{
					stopwatch.Start();
					SPHttpIOUtility.AddOncePerfStatValue(items, "FRD");
					int num4 = strm.Read(buffer, 0, (int)Math.Min((long)num3, cbLength));
					stopwatch.Stop();
					if (num4 <= 0 || !response.IsClientConnected)
					{
						break;
					}
					stopwatch2.Start();
					using (ComponentTracer.Create(ComponentId.ResponseTransmission, "WriteStreamToResponseInternalSynchronously", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\SPHttpIOUtility.cs", 1020))
					{
						SPHttpIOUtility.AddOncePerfStatValue(items, "FWD");
						outputStream.Write(buffer, 0, num4);
					}
					num += (long)num4;
					stopwatch2.Stop();
					cbLength -= (long)num4;
					scriptTimeoutExtender.ExtendScriptTimeout();
				}
			}
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "RWD", stopwatch2.ElapsedMilliseconds);
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "CRD", stopwatch.ElapsedMilliseconds);
			SPHttpIOUtility.IncreaseFileIOPerfStatValue(context.Items, "BWTC", num);
			ULS.SendTraceTag(22344333U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteStreamToResponseInternalSynchronously: Sync write: {0}ms, sync read {1}ms", new object[] { stopwatch2.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds });
		}

		// Token: 0x060145D9 RID: 83417 RVA: 0x007E1B68 File Offset: 0x007DFD68
		private static long WriteStreamAsyncWithTimings(Stream strm, byte[] buffer, int offset, int length)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			strm.Write(buffer, offset, length);
			stopwatch.Stop();
			return stopwatch.ElapsedMilliseconds;
		}

		// Token: 0x060145DA RID: 83418 RVA: 0x007E1B98 File Offset: 0x007DFD98
		private static SPHttpIOUtility.AsyncReadResult ReadStreamAsyncWithTimings(Stream strm, byte[] buffer, int offset, int length)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			int num = strm.Read(buffer, offset, length);
			stopwatch.Stop();
			return new SPHttpIOUtility.AsyncReadResult
			{
				Duration = stopwatch.ElapsedMilliseconds,
				BytesRead = num
			};
		}

		// Token: 0x060145DB RID: 83419 RVA: 0x007E1BDC File Offset: 0x007DFDDC
		private static void IncreaseFileIOPerfStatValue(IDictionary dict, string key, long amountToIncrease)
		{
			long num = (dict[key] as long?) ?? 0L;
			dict[key] = num + amountToIncrease;
		}

		// Token: 0x060145DC RID: 83420 RVA: 0x007E1C20 File Offset: 0x007DFE20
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

		// Token: 0x060145DD RID: 83421 RVA: 0x007E1C5C File Offset: 0x007DFE5C
		private static int? GetBlockSizeFromQueryString(HttpRequest request)
		{
			int num;
			if (int.TryParse(request.QueryString["_bs"], out num))
			{
				num = Math.Max(1024, Math.Min(num, 8388608));
				return new int?(num);
			}
			return null;
		}

		// Token: 0x0400D51F RID: 54559
		private static readonly Guid SendResponseStatsToPodsKillswtichId = new Guid("290de7ab-023d-435c-a3f9-e59a073e5b95");

		// Token: 0x0400D520 RID: 54560
		private static readonly Guid DownloadPipeliningKillswitchId = new Guid("2aefd1b2-1b42-49f0-a03d-2f2a5f062824");

		// Token: 0x0400D521 RID: 54561
		private static readonly Guid CobaltStreamCopyKillswitchId = new Guid("2383EE96-AC93-434D-9DFA-621897704A7B");

		// Token: 0x0400D522 RID: 54562
		private static readonly Guid CobaltStreamCopyPrefetchKillswitchId = new Guid("137348B3-D7C7-49B8-8D9A-2704B6FDDFB3");

		// Token: 0x02002057 RID: 8279
		private class ServerScriptTimeoutExtender
		{
			// Token: 0x060145DF RID: 83423 RVA: 0x007E1CE6 File Offset: 0x007DFEE6
			public ServerScriptTimeoutExtender(HttpServerUtility server)
			{
				this.m_server = server;
				this.m_timeoutOriginal = server.ScriptTimeout;
				this.m_startTime = DateTime.UtcNow;
			}

			// Token: 0x060145E0 RID: 83424 RVA: 0x007E1D0C File Offset: 0x007DFF0C
			public void ExtendScriptTimeout()
			{
				if (!SPFarm.CheckFlag(ServerDebugFlags.DisableDownloadAspxDynamicTimeout))
				{
					TimeSpan timeSpan = DateTime.UtcNow - this.m_startTime;
					this.m_server.ScriptTimeout = this.m_timeoutOriginal + Convert.ToInt32(timeSpan.TotalSeconds);
				}
			}

			// Token: 0x0400D523 RID: 54563
			private HttpServerUtility m_server;

			// Token: 0x0400D524 RID: 54564
			private int m_timeoutOriginal;

			// Token: 0x0400D525 RID: 54565
			private DateTime m_startTime;
		}

		// Token: 0x02002058 RID: 8280
		private class ParallelStreamCopyManager : IDisposable
		{
			// Token: 0x060145E1 RID: 83425 RVA: 0x007E1D54 File Offset: 0x007DFF54
			public ParallelStreamCopyManager(SPFile file, long offset, long length, long blockSize, int initialReaders, int leastReaders, int mostReaders, double readerCountSmoothingFactor)
			{
				if (file == null)
				{
					throw new ArgumentNullException("file");
				}
				if (offset < 0L || offset >= file.Length)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				if (length <= 0L || length > file.Length - offset)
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
				if (blockSize < 65536L || blockSize > (long)ReusableBuffer.BufferSizeInBytes)
				{
					throw new ArgumentOutOfRangeException("blockSize");
				}
				this.m_file = file;
				this.m_offset = offset;
				this.m_length = length;
				this.m_blockSize = blockSize;
				this.m_totalBlocks = (int)((length % blockSize == 0L) ? (length / blockSize) : (length / blockSize + 1L));
				this.m_mostReaders = mostReaders;
				this.m_leastReaders = leastReaders;
				this.m_blockToRead = 0;
				this.m_blockToWrite = 0;
				this.m_readers = new Queue<SPHttpIOUtility.Reader>();
				this.m_readerCountEstimate = new SPHttpIOUtility.WeightedMovingAverage((double)initialReaders, readerCountSmoothingFactor);
				this.m_streamPool = new SPHttpIOUtility.ReusableSPFileStreamPool(file);
				ULS.SendTraceTag(22419278U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "ParallelStreamCopyManager: offset-{0}, len-{1}, block size-{2}, initial readers-{3}, least readers-{4}, most readers-{5}, factor-{6}", new object[] { offset, length, blockSize, initialReaders, leastReaders, mostReaders, readerCountSmoothingFactor });
			}

			// Token: 0x060145E2 RID: 83426 RVA: 0x007E1F14 File Offset: 0x007E0114
			public void WriteToStream(Stream strmOut, Func<bool> isDestStreamStillValid, SPHttpIOUtility.BlockWroteAction onBlockWrote)
			{
				int num = this.GetNumOfNewReadersToStart();
				for (int i = 0; i < num; i++)
				{
					this.PushNewReader();
				}
				while (this.m_blockToWrite < this.m_totalBlocks && isDestStreamStillValid())
				{
					using (SPHttpIOUtility.Reader reader = this.WaitForAndPopNextReader())
					{
						if (!isDestStreamStillValid())
						{
							break;
						}
						int bytesRead = reader.BytesRead;
						if ((long)bytesRead != reader.BytesToRead)
						{
							throw new Exception("Cannot read requested number of bytes from source stream");
						}
						num = this.GetNumOfNewReadersToStart();
						for (int j = 0; j < num; j++)
						{
							this.PushNewReader();
						}
						int num2 = SPHttpIOUtility.ParallelStreamCopyManager.WriteInternal(strmOut, reader.Buffer, reader.BytesRead);
						this.m_readerCountEstimate.Update((double)reader.Duration * 1.1 / (double)num2);
						if (onBlockWrote != null)
						{
							onBlockWrote(this.m_blockToWrite, reader.Offset, reader.BytesToRead, reader.Duration, num2, this.m_readers.Count, this.m_readerCountEstimate.Value);
						}
						this.m_blockToWrite++;
					}
				}
			}

			// Token: 0x060145E3 RID: 83427 RVA: 0x007E203C File Offset: 0x007E023C
			public void Dispose()
			{
				foreach (SPHttpIOUtility.Reader reader in this.m_readers)
				{
					reader.Dispose();
				}
				this.m_streamPool.Dispose();
			}

			// Token: 0x060145E4 RID: 83428 RVA: 0x007E209C File Offset: 0x007E029C
			private int GetNumOfNewReadersToStart()
			{
				int num = (int)Math.Round(this.m_readerCountEstimate.Value);
				int num2 = Math.Max(num, this.m_leastReaders) - this.m_readers.Count;
				num2 = Math.Min(num2, this.m_totalBlocks - this.m_blockToRead);
				return Math.Min(num2, this.m_mostReaders - this.m_readers.Count);
			}

			// Token: 0x060145E5 RID: 83429 RVA: 0x007E2118 File Offset: 0x007E0318
			private void PushNewReader()
			{
				SPHttpIOUtility.Reader reader = new SPHttpIOUtility.Reader();
				this.m_readers.Enqueue(reader);
				reader.Offset = (long)this.m_blockToRead * this.m_blockSize;
				reader.BytesToRead = ((this.m_blockToRead == this.m_totalBlocks - 1) ? (this.m_length - this.m_blockSize * (long)(this.m_totalBlocks - 1)) : this.m_blockSize);
				reader.SourceStream = this.m_streamPool.OpenStream();
				reader.Buffer = new ReusableBuffer(null);
				reader.Task = Task.Run(delegate
				{
					SPHttpIOUtility.ParallelStreamCopyManager.ReadInternal(reader);
				});
				this.m_blockToRead++;
			}

			// Token: 0x060145E6 RID: 83430 RVA: 0x007E21F4 File Offset: 0x007E03F4
			private SPHttpIOUtility.Reader WaitForAndPopNextReader()
			{
				if (this.m_readers.Count == 0)
				{
					throw new Exception("Attempt to wait for next task, but there is not task to wait.");
				}
				SPHttpIOUtility.Reader reader = this.m_readers.Peek();
				reader.Task.Wait();
				return this.m_readers.Dequeue();
			}

			// Token: 0x060145E7 RID: 83431 RVA: 0x007E223C File Offset: 0x007E043C
			private static void ReadInternal(SPHttpIOUtility.Reader reader)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				reader.SourceStream.Position = reader.Offset;
				int num = reader.SourceStream.Read(reader.Buffer.Buffer, 0, (int)reader.BytesToRead);
				stopwatch.Stop();
				reader.BytesRead = num;
				reader.Duration = (int)stopwatch.ElapsedMilliseconds;
			}

			// Token: 0x060145E8 RID: 83432 RVA: 0x007E229C File Offset: 0x007E049C
			private static int WriteInternal(Stream stream, ReusableBuffer buffer, int length)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				stream.Write(buffer.Buffer, 0, length);
				stopwatch.Stop();
				return (int)stopwatch.ElapsedMilliseconds;
			}

			// Token: 0x0400D526 RID: 54566
			private readonly SPFile m_file;

			// Token: 0x0400D527 RID: 54567
			private readonly long m_offset;

			// Token: 0x0400D528 RID: 54568
			private readonly long m_length;

			// Token: 0x0400D529 RID: 54569
			private readonly long m_blockSize;

			// Token: 0x0400D52A RID: 54570
			private readonly int m_totalBlocks;

			// Token: 0x0400D52B RID: 54571
			private readonly int m_leastReaders;

			// Token: 0x0400D52C RID: 54572
			private readonly int m_mostReaders;

			// Token: 0x0400D52D RID: 54573
			private int m_blockToRead;

			// Token: 0x0400D52E RID: 54574
			private int m_blockToWrite;

			// Token: 0x0400D52F RID: 54575
			private Queue<SPHttpIOUtility.Reader> m_readers;

			// Token: 0x0400D530 RID: 54576
			private SPHttpIOUtility.WeightedMovingAverage m_readerCountEstimate;

			// Token: 0x0400D531 RID: 54577
			private SPHttpIOUtility.ReusableSPFileStreamPool m_streamPool;
		}

		// Token: 0x02002059 RID: 8281
		private class Reader : IDisposable
		{
			// Token: 0x170061B1 RID: 25009
			// (get) Token: 0x060145E9 RID: 83433 RVA: 0x007E22CA File Offset: 0x007E04CA
			// (set) Token: 0x060145EA RID: 83434 RVA: 0x007E22D2 File Offset: 0x007E04D2
			public Task Task { get; set; }

			// Token: 0x170061B2 RID: 25010
			// (get) Token: 0x060145EB RID: 83435 RVA: 0x007E22DB File Offset: 0x007E04DB
			// (set) Token: 0x060145EC RID: 83436 RVA: 0x007E22E3 File Offset: 0x007E04E3
			public SPHttpIOUtility.ReusableSPFileStream SourceStream { get; set; }

			// Token: 0x170061B3 RID: 25011
			// (get) Token: 0x060145ED RID: 83437 RVA: 0x007E22EC File Offset: 0x007E04EC
			// (set) Token: 0x060145EE RID: 83438 RVA: 0x007E22F4 File Offset: 0x007E04F4
			public long Offset { get; set; }

			// Token: 0x170061B4 RID: 25012
			// (get) Token: 0x060145EF RID: 83439 RVA: 0x007E22FD File Offset: 0x007E04FD
			// (set) Token: 0x060145F0 RID: 83440 RVA: 0x007E2305 File Offset: 0x007E0505
			public long BytesToRead { get; set; }

			// Token: 0x170061B5 RID: 25013
			// (get) Token: 0x060145F1 RID: 83441 RVA: 0x007E230E File Offset: 0x007E050E
			// (set) Token: 0x060145F2 RID: 83442 RVA: 0x007E2316 File Offset: 0x007E0516
			public ReusableBuffer Buffer { get; set; }

			// Token: 0x170061B6 RID: 25014
			// (get) Token: 0x060145F3 RID: 83443 RVA: 0x007E231F File Offset: 0x007E051F
			// (set) Token: 0x060145F4 RID: 83444 RVA: 0x007E2327 File Offset: 0x007E0527
			public int BytesRead { get; set; }

			// Token: 0x170061B7 RID: 25015
			// (get) Token: 0x060145F5 RID: 83445 RVA: 0x007E2330 File Offset: 0x007E0530
			// (set) Token: 0x060145F6 RID: 83446 RVA: 0x007E2338 File Offset: 0x007E0538
			public int Duration { get; set; }

			// Token: 0x060145F7 RID: 83447 RVA: 0x007E2341 File Offset: 0x007E0541
			public void Dispose()
			{
				if (this.Task != null)
				{
					this.Task.Wait();
				}
				if (this.Buffer != null)
				{
					this.Buffer.Dispose();
				}
				if (this.SourceStream != null)
				{
					this.SourceStream.Dispose();
				}
			}
		}

		// Token: 0x0200205A RID: 8282
		private class ReusableSPFileStreamPool : IDisposable
		{
			// Token: 0x060145F9 RID: 83449 RVA: 0x007E2384 File Offset: 0x007E0584
			public ReusableSPFileStreamPool(SPFile file)
			{
				this.m_file = file;
			}

			// Token: 0x060145FA RID: 83450 RVA: 0x007E23AC File Offset: 0x007E05AC
			public SPHttpIOUtility.ReusableSPFileStream OpenStream()
			{
				Stream stream;
				if (this.m_idleStreams.Count > 0)
				{
					stream = this.m_idleStreams.Dequeue();
				}
				else
				{
					stream = this.m_file.OpenBinaryStream((SPOpenBinaryOptions)128);
				}
				this.m_busyStreams.Add(stream);
				return new SPHttpIOUtility.ReusableSPFileStream(stream, this);
			}

			// Token: 0x060145FB RID: 83451 RVA: 0x007E23FC File Offset: 0x007E05FC
			public void RecycleStream(Stream stream)
			{
				this.m_idleStreams.Enqueue(stream);
				this.m_busyStreams.Remove(stream);
			}

			// Token: 0x060145FC RID: 83452 RVA: 0x007E2418 File Offset: 0x007E0618
			public void Dispose()
			{
				foreach (Stream stream in this.m_idleStreams)
				{
					stream.Dispose();
				}
				if (this.m_busyStreams.Count > 0)
				{
					throw new Exception("Attempt to dispose stream pool while streams are still busy");
				}
			}

			// Token: 0x0400D539 RID: 54585
			private readonly SPFile m_file;

			// Token: 0x0400D53A RID: 54586
			private readonly HashSet<Stream> m_busyStreams = new HashSet<Stream>();

			// Token: 0x0400D53B RID: 54587
			private readonly Queue<Stream> m_idleStreams = new Queue<Stream>();
		}

		// Token: 0x0200205B RID: 8283
		private class ReusableSPFileStream : IDisposable
		{
			// Token: 0x060145FD RID: 83453 RVA: 0x007E2484 File Offset: 0x007E0684
			public ReusableSPFileStream(Stream stream, SPHttpIOUtility.ReusableSPFileStreamPool pool)
			{
				this.m_stream = stream;
				this.m_pool = pool;
			}

			// Token: 0x170061B8 RID: 25016
			// (get) Token: 0x060145FE RID: 83454 RVA: 0x007E249A File Offset: 0x007E069A
			// (set) Token: 0x060145FF RID: 83455 RVA: 0x007E24A7 File Offset: 0x007E06A7
			public long Position
			{
				get
				{
					return this.m_stream.Position;
				}
				set
				{
					this.m_stream.Position = value;
				}
			}

			// Token: 0x06014600 RID: 83456 RVA: 0x007E24B5 File Offset: 0x007E06B5
			public int Read(byte[] buffer, int offset, int length)
			{
				return this.m_stream.Read(buffer, offset, length);
			}

			// Token: 0x06014601 RID: 83457 RVA: 0x007E24C5 File Offset: 0x007E06C5
			public void Dispose()
			{
				this.m_pool.RecycleStream(this.m_stream);
			}

			// Token: 0x0400D53C RID: 54588
			private readonly Stream m_stream;

			// Token: 0x0400D53D RID: 54589
			private readonly SPHttpIOUtility.ReusableSPFileStreamPool m_pool;
		}

		// Token: 0x0200205C RID: 8284
		private class WeightedMovingAverage
		{
			// Token: 0x170061B9 RID: 25017
			// (get) Token: 0x06014602 RID: 83458 RVA: 0x007E24D8 File Offset: 0x007E06D8
			// (set) Token: 0x06014603 RID: 83459 RVA: 0x007E24E0 File Offset: 0x007E06E0
			public double Value { get; private set; }

			// Token: 0x06014604 RID: 83460 RVA: 0x007E24E9 File Offset: 0x007E06E9
			public WeightedMovingAverage(double initialValue, double factor)
			{
				this.Value = initialValue;
				this.m_factor = factor;
			}

			// Token: 0x06014605 RID: 83461 RVA: 0x007E24FF File Offset: 0x007E06FF
			public void Update(double newValue)
			{
				this.Value = this.Value * (1.0 - this.m_factor) + newValue * this.m_factor;
			}

			// Token: 0x0400D53E RID: 54590
			private readonly double m_factor;
		}

		// Token: 0x0200205D RID: 8285
		// (Invoke) Token: 0x06014607 RID: 83463
		private delegate void BlockWroteAction(int blockIndex, long offset, long length, int readDuration, int writeDuration, int readersCount, double readerCountEstimate);

		// Token: 0x0200205E RID: 8286
		private class AsyncReadResult
		{
			// Token: 0x170061BA RID: 25018
			// (get) Token: 0x0601460A RID: 83466 RVA: 0x007E2527 File Offset: 0x007E0727
			// (set) Token: 0x0601460B RID: 83467 RVA: 0x007E252F File Offset: 0x007E072F
			public long Duration { get; set; }

			// Token: 0x170061BB RID: 25019
			// (get) Token: 0x0601460C RID: 83468 RVA: 0x007E2538 File Offset: 0x007E0738
			// (set) Token: 0x0601460D RID: 83469 RVA: 0x007E2540 File Offset: 0x007E0740
			public int BytesRead { get; set; }
		}
	}
}
