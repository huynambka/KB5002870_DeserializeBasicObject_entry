using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.RBSWrapper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x020010CE RID: 4302
	internal class BlobReader
	{
		// Token: 0x0600AD4B RID: 44363 RVA: 0x0045A0BC File Offset: 0x004582BC
		public static async Task<IList<BlobReader.BlobReadResult>> GetBlobsFromReaderAsync(SqlSession sqlSession, SPDiagnosticsState diagState, IList<object[]> rows, Guid? forDocId, Guid? parentId, Guid correlationId, SPFileLevel? level)
		{
			List<BlobReader.BlobLocator> locators = new List<BlobReader.BlobLocator>();
			using (new SPAsyncThreadDiagnosticsContext(diagState))
			{
				foreach (object[] array in rows)
				{
					SPDocumentStreamResult documentStreamResultsFromSql = BlobReader.GetDocumentStreamResultsFromSql(array, -1, false);
					if (forDocId == null || !(forDocId != documentStreamResultsFromSql.docId))
					{
						BlobReader.BlobLocator blobLocator = BlobReader.BlobLocator.Get(documentStreamResultsFromSql, array, -1, parentId, level);
						locators.Add(blobLocator);
					}
				}
			}
			return await BlobReader.ReadBlobsFromLocators(sqlSession, diagState, locators, correlationId);
		}

		// Token: 0x0600AD4C RID: 44364 RVA: 0x0045A2A4 File Offset: 0x004584A4
		public static IList<BlobReader.BlobReadResult> GetBlobsFromReader(SqlSession sqlSession, SPDiagnosticsState diagState, IList<object[]> rows, Guid? forDocId, Guid? parentId, SPFileLevel? level)
		{
			Guid correlationId = ULS.CorrelationGetVisibleID();
			IList<BlobReader.BlobReadResult> result;
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.FileStoreBlobReader, "BlobReader.GetBlobsFromReader", new object[0]))
			{
				result = Task.Run<IList<BlobReader.BlobReadResult>>(async () => await BlobReader.GetBlobsFromReaderAsync(sqlSession, diagState, rows, forDocId, parentId, correlationId, level)).GetAwaiter().GetResult();
			}
			return result;
		}

		// Token: 0x0600AD4D RID: 44365 RVA: 0x0045A584 File Offset: 0x00458784
		public static async Task<BlobReader.GetBlobsResult> GetBlobsFromReaderAsync(SqlSession sqlSession, SPSqlCommand command, CommandBehavior behavior, SPDiagnosticsState diagState, Guid correlationId, long? quotaInBytes = null)
		{
			List<BlobReader.BlobLocator> locators = new List<BlobReader.BlobLocator>();
			long sumOfReadBlobBytes = 0L;
			using (new SPAsyncThreadDiagnosticsContext(diagState))
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command, behavior))
				{
					while (sqlDataReader.Read())
					{
						BlobReader.BlobLocator blobLocator = BlobReader.BlobLocator.Get(sqlDataReader, false, null, null);
						locators.Add(blobLocator);
						sumOfReadBlobBytes += (long)blobLocator.DocumentStreamResult.cbContent;
						if (locators.Count > 0 && quotaInBytes != null && quotaInBytes.Value < sumOfReadBlobBytes)
						{
							break;
						}
					}
				}
			}
			return new BlobReader.GetBlobsResult(await BlobReader.ReadBlobsFromLocators(sqlSession, diagState, locators, correlationId), quotaInBytes != null && quotaInBytes <= sumOfReadBlobBytes);
		}

		// Token: 0x0600AD4E RID: 44366 RVA: 0x0045A754 File Offset: 0x00458954
		public static BlobReader.GetBlobsResult GetBlobsFromReader(SqlSession sqlSession, SPSqlCommand command, CommandBehavior behavior, SPDiagnosticsState diagState, long? quotaInBytes = null)
		{
			Guid correlationId = ULS.CorrelationGetVisibleID();
			BlobReader.GetBlobsResult result;
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.FileStoreBlobReader, "BlobReader.GetBlobsFromReader", new object[0]))
			{
				result = Task.Run<BlobReader.GetBlobsResult>(async () => await BlobReader.GetBlobsFromReaderAsync(sqlSession, command, behavior, diagState, correlationId, quotaInBytes)).GetAwaiter().GetResult();
			}
			return result;
		}

		// Token: 0x0600AD4F RID: 44367 RVA: 0x0045AC7C File Offset: 0x00458E7C
		private static async Task<IList<BlobReader.BlobReadResult>> ReadBlobsFromLocators(SqlSession sqlSession, SPDiagnosticsState diagState, IList<BlobReader.BlobLocator> locators, Guid correlationId)
		{
			BlobReader.InlineBlobLocator[] inlineLocators = locators.OfType<BlobReader.InlineBlobLocator>().ToArray<BlobReader.InlineBlobLocator>();
			BlobReader.SqlBlobLocator[] sqlLocators = locators.OfType<BlobReader.SqlBlobLocator>().ToArray<BlobReader.SqlBlobLocator>();
			BlobReader.RbsBlobLocator[] rbsLocators = locators.OfType<BlobReader.RbsBlobLocator>().ToArray<BlobReader.RbsBlobLocator>();
			Dictionary<Guid, List<BlobReader.AbsBlobLocator>> abslocatorsBySiteId = new Dictionary<Guid, List<BlobReader.AbsBlobLocator>>();
			foreach (BlobReader.AbsBlobLocator absBlobLocator in locators.OfType<BlobReader.AbsBlobLocator>())
			{
				List<BlobReader.AbsBlobLocator> list;
				if (!abslocatorsBySiteId.TryGetValue(absBlobLocator.SiteId, out list))
				{
					list = new List<BlobReader.AbsBlobLocator>();
					abslocatorsBySiteId.Add(absBlobLocator.SiteId, list);
				}
				list.Add(absBlobLocator);
			}
			if (inlineLocators.Length + sqlLocators.Length + rbsLocators.Length + abslocatorsBySiteId.Values.Aggregate(0, (int acc, List<BlobReader.AbsBlobLocator> x) => acc + x.Count) != locators.Count)
			{
				throw new global::Cobalt.MissingCodeException();
			}
			Task<IList<Tuple<BlobReader.SqlBlobLocator, Atom>>> sqlRead = BlobReader.SqlBlobReader.Read(sqlSession, diagState, sqlLocators);
			Task<IList<Tuple<BlobReader.RbsBlobLocator, Atom>>> rbsRead = BlobReader.RbsBlobReader.Read(sqlSession, diagState, rbsLocators);
			List<Task<IList<Tuple<BlobReader.AbsBlobLocator, Atom>>>> absReads = abslocatorsBySiteId.Select<KeyValuePair<Guid, List<BlobReader.AbsBlobLocator>>, Task<IList<Tuple<BlobReader.AbsBlobLocator, Atom>>>>((KeyValuePair<Guid, List<BlobReader.AbsBlobLocator>> kv) => BlobReader.AbsBlobReader.Read(diagState, kv.Key, correlationId, kv.Value)).ToList<Task<IList<Tuple<BlobReader.AbsBlobLocator, Atom>>>>();
			await Task.WhenAll(new Task[] { sqlRead, rbsRead }.Concat<Task>(absReads));
			List<BlobReader.BlobReadResult> results = new List<BlobReader.BlobReadResult>();
			results.AddRange(inlineLocators.Select<BlobReader.InlineBlobLocator, BlobReader.BlobReadResult>((BlobReader.InlineBlobLocator x) => new BlobReader.BlobReadResult(x.Data, x.DocumentStreamResult)));
			results.AddRange(sqlRead.Result.Select<Tuple<BlobReader.SqlBlobLocator, Atom>, BlobReader.BlobReadResult>((Tuple<BlobReader.SqlBlobLocator, Atom> x) => new BlobReader.BlobReadResult(x.Item2, x.Item1.DocumentStreamResult)));
			results.AddRange(rbsRead.Result.Select<Tuple<BlobReader.RbsBlobLocator, Atom>, BlobReader.BlobReadResult>((Tuple<BlobReader.RbsBlobLocator, Atom> x) => new BlobReader.BlobReadResult(x.Item2, x.Item1.DocumentStreamResult)));
			results.AddRange(absReads.SelectMany<Task<IList<Tuple<BlobReader.AbsBlobLocator, Atom>>>, BlobReader.BlobReadResult>((Task<IList<Tuple<BlobReader.AbsBlobLocator, Atom>>> y) => y.Result.Select<Tuple<BlobReader.AbsBlobLocator, Atom>, BlobReader.BlobReadResult>((Tuple<BlobReader.AbsBlobLocator, Atom> x) => new BlobReader.BlobReadResult(x.Item2, x.Item1.DocumentStreamResult))));
			if (locators.Count != results.Count)
			{
				throw new global::Cobalt.CatastrophicBugException();
			}
			return results;
		}

		// Token: 0x0600AD50 RID: 44368 RVA: 0x0045AEE8 File Offset: 0x004590E8
		private static async Task<IList<Tuple<TLocator, Atom>>> ReadBlobsFromLocators<TLocator>(SPDiagnosticsState diagState, int maxParallelReads, IList<TLocator> blobLocators, Func<TLocator, SPDiagnosticsState, SemaphoreSlim, Task<Atom>> getBlobFunc) where TLocator : BlobReader.BlobLocator
		{
			IList<Tuple<TLocator, Atom>> list;
			using (SemaphoreSlim semaphore = new SemaphoreSlim(maxParallelReads))
			{
				List<Task<Atom>> tasks = new List<Task<Atom>>();
				foreach (TLocator tlocator in blobLocators)
				{
					tasks.Add(getBlobFunc(tlocator, diagState, semaphore));
				}
				await Task.WhenAll<Atom>(tasks);
				List<Tuple<TLocator, Atom>> results = new List<Tuple<TLocator, Atom>>();
				for (int i = 0; i < blobLocators.Count; i++)
				{
					TLocator tlocator2 = blobLocators[i];
					Task<Atom> task = tasks[i];
					results.Add(new Tuple<TLocator, Atom>(tlocator2, task.Result));
				}
				list = results;
			}
			return list;
		}

		// Token: 0x0600AD51 RID: 44369 RVA: 0x0045AF48 File Offset: 0x00459148
		private static SPDocumentStreamResult GetDocumentStreamResultsFromSql(object[] row, int countOfColumns, bool getHash)
		{
			if (countOfColumns < 0)
			{
				countOfColumns = row.Length;
			}
			getHash = getHash && countOfColumns > 12;
			SPDocumentStreamResult spdocumentStreamResult = new SPDocumentStreamResult
			{
				bsn = (long)row[4],
				docId = (Guid)row[1],
				cbContent = (int)row[7],
				partition = (byte)row[3],
				siteId = (Guid)row[2],
				type = (byte)row[6]
			};
			object obj = row[5];
			if (obj is DBNull)
			{
				spdocumentStreamResult.streamId = -1L;
			}
			else
			{
				spdocumentStreamResult.streamId = (long)obj;
			}
			object obj2 = row[0];
			if (obj2 is DBNull)
			{
				spdocumentStreamResult.expiryUTC = -1L;
			}
			else
			{
				spdocumentStreamResult.expiryUTC = ((DateTime)obj2).Ticks;
			}
			spdocumentStreamResult.hexStreamHash = null;
			if (getHash)
			{
				object obj3 = row[12];
				if (!(obj3 is DBNull))
				{
					spdocumentStreamResult.hexStreamHash = obj3.ToString();
				}
			}
			return spdocumentStreamResult;
		}

		// Token: 0x020010CF RID: 4303
		public class GetBlobsResult
		{
			// Token: 0x0600AD59 RID: 44377 RVA: 0x0045B04F File Offset: 0x0045924F
			public GetBlobsResult(IList<BlobReader.BlobReadResult> blobs, bool overQuota)
			{
				this.Blobs = blobs;
				this.OverQuota = overQuota;
			}

			// Token: 0x17003464 RID: 13412
			// (get) Token: 0x0600AD5A RID: 44378 RVA: 0x0045B065 File Offset: 0x00459265
			// (set) Token: 0x0600AD5B RID: 44379 RVA: 0x0045B06D File Offset: 0x0045926D
			public IList<BlobReader.BlobReadResult> Blobs { get; private set; }

			// Token: 0x17003465 RID: 13413
			// (get) Token: 0x0600AD5C RID: 44380 RVA: 0x0045B076 File Offset: 0x00459276
			// (set) Token: 0x0600AD5D RID: 44381 RVA: 0x0045B07E File Offset: 0x0045927E
			public bool OverQuota { get; private set; }
		}

		// Token: 0x020010D0 RID: 4304
		public class BlobReadResult
		{
			// Token: 0x0600AD5E RID: 44382 RVA: 0x0045B087 File Offset: 0x00459287
			public BlobReadResult(Atom blobData, SPDocumentStreamResult documentStreamResult)
			{
				this.BlobData = blobData;
				this.DocumentStreamResult = documentStreamResult;
			}

			// Token: 0x17003466 RID: 13414
			// (get) Token: 0x0600AD5F RID: 44383 RVA: 0x0045B09D File Offset: 0x0045929D
			// (set) Token: 0x0600AD60 RID: 44384 RVA: 0x0045B0A5 File Offset: 0x004592A5
			public Atom BlobData { get; private set; }

			// Token: 0x17003467 RID: 13415
			// (get) Token: 0x0600AD61 RID: 44385 RVA: 0x0045B0AE File Offset: 0x004592AE
			// (set) Token: 0x0600AD62 RID: 44386 RVA: 0x0045B0B6 File Offset: 0x004592B6
			public SPDocumentStreamResult DocumentStreamResult { get; private set; }
		}

		// Token: 0x020010D1 RID: 4305
		private static class SqlBlobReader
		{
			// Token: 0x0600AD63 RID: 44387 RVA: 0x0045B20C File Offset: 0x0045940C
			public static async Task<IList<Tuple<BlobReader.SqlBlobLocator, Atom>>> Read(SqlSession sqlSession, SPDiagnosticsState diagState, IList<BlobReader.SqlBlobLocator> sqlBlobLocators)
			{
				int maxParallel = ((SPWebService.ContentService != null) ? SPWebService.ContentService.SPFileStoreSettings.MaxPerRequestParallelSqlBlobReads : 10);
				return await BlobReader.ReadBlobsFromLocators<BlobReader.SqlBlobLocator>(diagState, maxParallel, sqlBlobLocators, (BlobReader.SqlBlobLocator locator, SPDiagnosticsState diag, SemaphoreSlim semaphore) => BlobReader.SqlBlobReader.GetBlobData(sqlSession, diag, locator, semaphore));
			}

			// Token: 0x0600AD64 RID: 44388 RVA: 0x0045BA60 File Offset: 0x00459C60
			private static async Task<Atom> GetBlobData(SqlSession sqlSession, SPDiagnosticsState diagState, BlobReader.SqlBlobLocator sqlBlobLocator, SemaphoreSlim semaphore)
			{
				bool takenSemaphore = false;
				Atom atom;
				try
				{
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
					{
						byte[] readBuffer = new byte[64320];
						await semaphore.WaitAsync();
						takenSemaphore = true;
						AtomBuilder atomBuilder = null;
						using (IEnumerator<global::Cobalt.Range> enumerator = global::Cobalt.Range.CreateFromFirstAndSize(0, (ulong)((long)sqlBlobLocator.InputBlobLength)).AsChunks(64320UL).GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								BlobReader.SqlBlobReader.<>c__DisplayClass44 CS$<>8__locals3 = new BlobReader.SqlBlobReader.<>c__DisplayClass44();
								CS$<>8__locals3.chunkRange = enumerator.Current;
								Guid? guid = new Guid?(sqlBlobLocator.SiteId);
								Guid? parentId = sqlBlobLocator.ParentId;
								Guid? guid2 = new Guid?(sqlBlobLocator.DocId);
								byte? b;
								if (sqlBlobLocator.Level != null)
								{
									SPFileLevel? level = sqlBlobLocator.Level;
									b = ((level != null) ? new byte?((byte)level.GetValueOrDefault()) : null);
								}
								else
								{
									b = null;
								}
								byte? b2 = new byte?(sqlBlobLocator.Partition);
								long? num = new long?(sqlBlobLocator.BlobBsn);
								global::Cobalt.Range chunkRange = CS$<>8__locals3.chunkRange;
								int? num2 = new int?((int)chunkRange.Min + 1);
								global::Cobalt.Range chunkRange2 = CS$<>8__locals3.chunkRange;
								SPSqlCommand cmd = SPStoredProceduresContent.proc_ReadStream(guid, parentId, guid2, b, b2, num, num2, new int?((int)chunkRange2.Length));
								TaskCompletionSource<int> taskCompletionSource = new TaskCompletionSource<int>();
								CommandBehavior behavior = CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection;
								if (!DeveloperDashboard.IsEnabled && !SPSqlIoMonitor.Enabled)
								{
									behavior |= CommandBehavior.SingleResult | CommandBehavior.SingleRow;
								}
								AsyncSqlSession asyncSession = new AsyncSqlSession(sqlSession, taskCompletionSource);
								asyncSession.BeginExecuteReader(null, delegate(IAsyncResult asyncResult)
								{
									using (new SPAsyncThreadDiagnosticsContext(diagState))
									{
										using (SqlDataReader sqlDataReader = asyncSession.EndExecuteReader(asyncResult))
										{
											if (!sqlDataReader.Read())
											{
												ULS.SendTraceTag(22398732U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Detected an attempt to read a file which has been updated or removed.");
												if (!AsyncSqlSession.BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
												{
													throw new global::Cobalt.ErrorException(ErrorValue.StoreBusyRetryLater, SPConstants.BlobConcurrencyExceptionMessage, 0U);
												}
												throw new InvalidOperationException(SPConstants.BlobConcurrencyExceptionMessage);
											}
											else
											{
												long bytes = sqlDataReader.GetBytes(0, 0L, null, 0, 0);
												ulong num3 = (ulong)bytes;
												global::Cobalt.Range chunkRange3 = CS$<>8__locals3.chunkRange;
												if (num3 != chunkRange3.Length)
												{
													uint num4 = 22398733U;
													ULSCatBase msoulscat_WSS_Files = ULSCat.msoulscat_WSS_Files;
													ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
													string text = "We expected to read {0} bytes from the database, but it seems that we only read {1}.";
													object[] array = new object[2];
													object[] array2 = array;
													int num5 = 0;
													global::Cobalt.Range chunkRange4 = CS$<>8__locals3.chunkRange;
													array2[num5] = chunkRange4.Length;
													array[1] = bytes;
													ULS.SendTraceTag(num4, msoulscat_WSS_Files, ulstraceLevel, text, array);
													throw new InvalidOperationException("Incomplete Read from Datasource");
												}
												using (new PushContext(Context.Global, false))
												{
													if (atomBuilder == null)
													{
														atomBuilder = new AtomBuilder(sqlBlobLocator.InputBlobLength);
													}
													int num8;
													for (long num6 = 0L; num6 < bytes; num6 += (long)num8)
													{
														int num7 = (int)Math.Min((long)readBuffer.Length, bytes - num6);
														num8 = (int)sqlDataReader.GetBytes(0, num6, readBuffer, 0, num7);
														atomBuilder.WriteBytes(readBuffer, 0, num8);
													}
												}
												taskCompletionSource.SetResult(0);
											}
										}
									}
								}, cmd, behavior, diagState, null);
								await taskCompletionSource.Task;
							}
						}
						ResourceMonitor.AddSqlBlobReads(1UL);
						Atom data = ((atomBuilder != null) ? atomBuilder.FinishBuild(null) : Atom.Empty);
						if (data.Length != (long)sqlBlobLocator.InputBlobLength)
						{
							ULS.SendTraceTag(22398734U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the database, but it seems that we only read {1}.", new object[] { data.Length, sqlBlobLocator.InputBlobLength });
							throw new InvalidOperationException("Incomplete Read from Datasource");
						}
						atom = data;
					}
				}
				catch (Exception ex)
				{
					sqlBlobLocator.LogFailure(ex);
					throw;
				}
				finally
				{
					if (takenSemaphore)
					{
						semaphore.Release();
					}
				}
				return atom;
			}
		}

		// Token: 0x020010D2 RID: 4306
		private static class AbsBlobReader
		{
			// Token: 0x0600AD65 RID: 44389 RVA: 0x0045BEE8 File Offset: 0x0045A0E8
			public static async Task<IList<Tuple<BlobReader.AbsBlobLocator, Atom>>> Read(SPDiagnosticsState diagState, Guid siteId, Guid correlationId, IList<BlobReader.AbsBlobLocator> absBlobLocators)
			{
				List<Tuple<BlobReader.AbsBlobLocator, Atom>> results = new List<Tuple<BlobReader.AbsBlobLocator, Atom>>();
				List<AbsBlobInfo> blobInfos = new List<AbsBlobInfo>(absBlobLocators.Count);
				List<AtomBuilder> atomBuilders = new List<AtomBuilder>(absBlobLocators.Count);
				BlobStore store;
				using (new SPAsyncThreadDiagnosticsContext(diagState))
				{
					store = AbsHostServices.GetCurrentContentAbsStore();
					if (store == null)
					{
						ULS.SendTraceTag(22398735U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "ABS blobs exist, but no ABS store is available");
						throw new InvalidOperationException("ABS blobs exist, but not ABS store is available");
					}
					foreach (BlobReader.AbsBlobLocator absBlobLocator in absBlobLocators)
					{
						AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
						blobInfos.Add(absBlobLocator.GetAbsBlobInfo(store, atomBuilder));
						atomBuilders.Add(atomBuilder);
					}
				}
				RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), correlationId);
				await store.GetBlobsAsync(siteId.ToString(), blobInfos, requestInfo);
				IList<Tuple<BlobReader.AbsBlobLocator, Atom>> list;
				using (new SPAsyncThreadDiagnosticsContext(diagState))
				{
					using (new PushContext(Context.Global, false))
					{
						AbsBlobInfo absBlobInfo = null;
						for (int i = 0; i < absBlobLocators.Count; i++)
						{
							BlobReader.AbsBlobLocator absBlobLocator2 = absBlobLocators[i];
							AbsBlobInfo absBlobInfo2 = blobInfos[i];
							AtomBuilder atomBuilder2 = atomBuilders[i];
							if (absBlobInfo2.Result.ErrorCode != ErrorCodes.Nil)
							{
								if (absBlobInfo2.Result.ErrorCode == ErrorCodes.BlobNotFound)
								{
									ULS.PerfmonIncrement(PCID.ABSBlobNotFound, 1L);
								}
								ULS.PerfmonIncrement(PCID.ABSBlobReadFailures, 1L);
								absBlobLocator2.LogFailure(absBlobInfo2.Result.Exception);
								if (absBlobInfo == null)
								{
									absBlobInfo = absBlobInfo2;
								}
							}
							else
							{
								Atom atom = atomBuilder2.FinishBuild(null);
								if (atom.Length != (long)absBlobLocator2.DocumentStreamResult.cbContent)
								{
									ULS.SendTraceTag(22398736U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the ABS, but it seems that we only read {1} [Blob={2}]", new object[]
									{
										atom.Length,
										absBlobLocator2.DocumentStreamResult.cbContent,
										absBlobInfo2.ExtendedInfoForLog
									});
									throw new InvalidOperationException("Incomplete Read from Datasource");
								}
								ULS.PerfmonIncrement(PCID.ABSBlobReadSuccess, 1L);
								results.Add(new Tuple<BlobReader.AbsBlobLocator, Atom>(absBlobLocator2, atom));
							}
							ResourceMonitor.AddAbsBlobReads(1UL);
						}
						if (absBlobInfo != null)
						{
							throw new SPException(string.Format("Failed to get [Blob={0}] [ErrorCode={1}] Exception {2}", absBlobInfo.ExtendedInfoForLog, absBlobInfo.Result.ErrorCode, absBlobInfo.Result.Exception));
						}
						list = results;
					}
				}
				return list;
			}
		}

		// Token: 0x020010D3 RID: 4307
		private static class RbsBlobReader
		{
			// Token: 0x0600AD66 RID: 44390 RVA: 0x0045BF60 File Offset: 0x0045A160
			public static Task<IList<Tuple<BlobReader.RbsBlobLocator, Atom>>> Read(SqlSession sqlSession, SPDiagnosticsState diagState, IList<BlobReader.RbsBlobLocator> rbsBlobLocators)
			{
				int num = ((SPWebService.ContentService != null) ? SPWebService.ContentService.SPFileStoreSettings.MaxPerRequestParallelRbsBlobReads : 10);
				return BlobReader.ReadBlobsFromLocators<BlobReader.RbsBlobLocator>(diagState, num, rbsBlobLocators, (BlobReader.RbsBlobLocator locator, SPDiagnosticsState diag, SemaphoreSlim semaphore) => BlobReader.RbsBlobReader.GetBlobData(sqlSession, diag, locator, semaphore));
			}

			// Token: 0x0600AD67 RID: 44391 RVA: 0x0045C340 File Offset: 0x0045A540
			private static async Task<Atom> GetBlobData(SqlSession sqlSession, SPDiagnosticsState diagState, BlobReader.RbsBlobLocator rbsBlobLocator, SemaphoreSlim semaphore)
			{
				SqlRemoteBlobSession sessionRbs = null;
				Stream stream = null;
				bool takenSemaphore = false;
				Atom atom;
				try
				{
					await semaphore.WaitAsync();
					takenSemaphore = true;
					using (new SPAsyncThreadDiagnosticsContext(diagState))
					{
						SecurityContext.RunAsProcess(delegate
						{
							sessionRbs = new SqlRemoteBlobSession(sqlSession);
						});
						stream = sessionRbs.OpenBlobStream(rbsBlobLocator.RbsId);
					}
					using (new PushContext(Context.Global, false))
					{
						AtomBuilder atomBuilder = new AtomBuilder(default(PositiveInt));
						using (CallContext.PauseForThreadSwitch())
						{
							await stream.CopyToAsync(atomBuilder);
						}
						atom = atomBuilder.FinishBuild(null);
					}
				}
				catch (Exception ex)
				{
					rbsBlobLocator.LogFailure(ex);
					throw;
				}
				finally
				{
					if (takenSemaphore)
					{
						semaphore.Release();
					}
					if (stream != null)
					{
						stream.Dispose();
					}
				}
				return atom;
			}
		}

		// Token: 0x020010D4 RID: 4308
		private abstract class BlobLocator
		{
			// Token: 0x0600AD68 RID: 44392 RVA: 0x0045C3A0 File Offset: 0x0045A5A0
			public static BlobReader.BlobLocator Get(SqlDataReader dataReader, bool getHash = false, Guid? parentId = null, SPFileLevel? level = null)
			{
				object[] array = new object[14];
				int values = dataReader.GetValues(array);
				SPDocumentStreamResult documentStreamResultsFromSql = BlobReader.GetDocumentStreamResultsFromSql(array, values, getHash);
				return BlobReader.BlobLocator.Get(documentStreamResultsFromSql, array, values, parentId, level);
			}

			// Token: 0x0600AD69 RID: 44393 RVA: 0x0045C3D0 File Offset: 0x0045A5D0
			public static BlobReader.BlobLocator Get(SPDocumentStreamResult stmResult, object[] row, int countOfColumns, Guid? parentId, SPFileLevel? level)
			{
				countOfColumns = ((countOfColumns >= 0) ? countOfColumns : row.Length);
				object obj = row[8];
				Atom atom;
				if (obj is DBNull)
				{
					atom = null;
				}
				else
				{
					byte[] array = obj as byte[];
					if (array != null)
					{
						atom = Atom.CreateFromArray(array);
					}
					else
					{
						atom = new BlobReader.AtomFromChunkedByteArray((SPChunkedArray<byte>)obj);
					}
				}
				byte[] byteArrayFromObject = BlobReader.BlobLocator.GetByteArrayFromObject(row[9]);
				if (byteArrayFromObject != null)
				{
					return new BlobReader.RbsBlobLocator(stmResult, byteArrayFromObject);
				}
				if (countOfColumns > 10)
				{
					object obj2 = row[10];
					if (!(obj2 is DBNull))
					{
						Guid guid = (Guid)obj2;
						byte[] byteArrayFromObject2 = BlobReader.BlobLocator.GetByteArrayFromObject(row[11]);
						string text = null;
						if (countOfColumns >= 13)
						{
							object obj3 = row[13];
							if (!(obj3 is DBNull) && obj3 != null)
							{
								text = obj3.ToString();
							}
						}
						return new BlobReader.AbsBlobLocator(stmResult, stmResult.siteId, guid, byteArrayFromObject2, text);
					}
				}
				if (atom == null || atom.Length != (long)stmResult.cbContent)
				{
					return new BlobReader.SqlBlobLocator(stmResult, stmResult.siteId, stmResult.docId, parentId, level, stmResult.partition, stmResult.bsn, stmResult.cbContent);
				}
				return new BlobReader.InlineBlobLocator(stmResult, atom);
			}

			// Token: 0x0600AD6A RID: 44394 RVA: 0x0045C4D4 File Offset: 0x0045A6D4
			protected BlobLocator(SPDocumentStreamResult documentStreamResult)
			{
				this.DocumentStreamResult = documentStreamResult;
			}

			// Token: 0x17003468 RID: 13416
			// (get) Token: 0x0600AD6B RID: 44395 RVA: 0x0045C4E3 File Offset: 0x0045A6E3
			// (set) Token: 0x0600AD6C RID: 44396 RVA: 0x0045C4EB File Offset: 0x0045A6EB
			public SPDocumentStreamResult DocumentStreamResult { get; private set; }

			// Token: 0x0600AD6D RID: 44397 RVA: 0x0045C4F4 File Offset: 0x0045A6F4
			public void LogFailure(Exception e)
			{
				if (e != null && e.Message == SPConstants.BlobConcurrencyExceptionMessage)
				{
					ULS.SendTraceTag(22398737U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BlobReader failed because the file was updated during the read: {0}", new object[] { e.ToString() });
					return;
				}
				ULS.SendTraceTag(22398738U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "BlobReader caught exception: {0}", new object[] { e.ToString() });
				if (Environment.HasShutdownStarted)
				{
					ULS.SendTraceTag(22398739U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Shutdown started during BlobReader operation");
				}
				this.LogReliabilityMonitorTelemetry(e);
			}

			// Token: 0x0600AD6E RID: 44398 RVA: 0x0045C58C File Offset: 0x0045A78C
			private void LogReliabilityMonitorTelemetry(Exception exception)
			{
				try
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>
					{
						{
							"siteId",
							this.DocumentStreamResult.siteId
						},
						{
							"docId",
							this.DocumentStreamResult.docId
						},
						{
							"partition",
							this.DocumentStreamResult.partition
						},
						{
							"bsn",
							this.DocumentStreamResult.bsn
						}
					};
					if (exception != null)
					{
						dictionary.Add("ExceptionType", exception.GetType().FullName);
						dictionary.Add("ExceptionMessage", exception.Message);
					}
					this.AddReliabilityMonitorProperties(dictionary);
					SPReliabilityMonitorBase.WriteFailureTag(this.FailureTag, this.FailureTagName, null, Guid.Empty, SPLogType.Diagnostic, dictionary, null, null, null, null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(this.LoggingFailureTag, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", new object[] { ex });
				}
			}

			// Token: 0x0600AD6F RID: 44399 RVA: 0x0045C694 File Offset: 0x0045A894
			protected virtual void AddReliabilityMonitorProperties(IDictionary<string, object> properties)
			{
			}

			// Token: 0x17003469 RID: 13417
			// (get) Token: 0x0600AD70 RID: 44400
			protected abstract string FailureTagName { get; }

			// Token: 0x1700346A RID: 13418
			// (get) Token: 0x0600AD71 RID: 44401
			protected abstract uint FailureTag { get; }

			// Token: 0x1700346B RID: 13419
			// (get) Token: 0x0600AD72 RID: 44402
			protected abstract uint LoggingFailureTag { get; }

			// Token: 0x0600AD73 RID: 44403 RVA: 0x0045C698 File Offset: 0x0045A898
			private static byte[] GetByteArrayFromObject(object valueAsObject)
			{
				if (valueAsObject is DBNull)
				{
					return null;
				}
				byte[] array = valueAsObject as byte[];
				if (array == null)
				{
					array = ((SPChunkedArray<byte>)valueAsObject).ToArray();
				}
				return array;
			}
		}

		// Token: 0x020010D5 RID: 4309
		private class SqlBlobLocator : BlobReader.BlobLocator
		{
			// Token: 0x0600AD74 RID: 44404 RVA: 0x0045C6C6 File Offset: 0x0045A8C6
			public SqlBlobLocator(SPDocumentStreamResult result, Guid siteId, Guid docId, Guid? parentId, SPFileLevel? level, byte partition, long blobBsn, int inputBlobLength)
				: base(result)
			{
				this.SiteId = siteId;
				this.DocId = docId;
				this.ParentId = parentId;
				this.Level = level;
				this.Partition = partition;
				this.BlobBsn = blobBsn;
				this.InputBlobLength = inputBlobLength;
			}

			// Token: 0x1700346C RID: 13420
			// (get) Token: 0x0600AD75 RID: 44405 RVA: 0x0045C705 File Offset: 0x0045A905
			// (set) Token: 0x0600AD76 RID: 44406 RVA: 0x0045C70D File Offset: 0x0045A90D
			public Guid SiteId { get; private set; }

			// Token: 0x1700346D RID: 13421
			// (get) Token: 0x0600AD77 RID: 44407 RVA: 0x0045C716 File Offset: 0x0045A916
			// (set) Token: 0x0600AD78 RID: 44408 RVA: 0x0045C71E File Offset: 0x0045A91E
			public Guid DocId { get; private set; }

			// Token: 0x1700346E RID: 13422
			// (get) Token: 0x0600AD79 RID: 44409 RVA: 0x0045C727 File Offset: 0x0045A927
			// (set) Token: 0x0600AD7A RID: 44410 RVA: 0x0045C72F File Offset: 0x0045A92F
			public Guid? ParentId { get; private set; }

			// Token: 0x1700346F RID: 13423
			// (get) Token: 0x0600AD7B RID: 44411 RVA: 0x0045C738 File Offset: 0x0045A938
			// (set) Token: 0x0600AD7C RID: 44412 RVA: 0x0045C740 File Offset: 0x0045A940
			public SPFileLevel? Level { get; private set; }

			// Token: 0x17003470 RID: 13424
			// (get) Token: 0x0600AD7D RID: 44413 RVA: 0x0045C749 File Offset: 0x0045A949
			// (set) Token: 0x0600AD7E RID: 44414 RVA: 0x0045C751 File Offset: 0x0045A951
			public byte Partition { get; private set; }

			// Token: 0x17003471 RID: 13425
			// (get) Token: 0x0600AD7F RID: 44415 RVA: 0x0045C75A File Offset: 0x0045A95A
			// (set) Token: 0x0600AD80 RID: 44416 RVA: 0x0045C762 File Offset: 0x0045A962
			public long BlobBsn { get; private set; }

			// Token: 0x17003472 RID: 13426
			// (get) Token: 0x0600AD81 RID: 44417 RVA: 0x0045C76B File Offset: 0x0045A96B
			// (set) Token: 0x0600AD82 RID: 44418 RVA: 0x0045C773 File Offset: 0x0045A973
			public int InputBlobLength { get; private set; }

			// Token: 0x17003473 RID: 13427
			// (get) Token: 0x0600AD83 RID: 44419 RVA: 0x0045C77C File Offset: 0x0045A97C
			protected override string FailureTagName
			{
				get
				{
					return "FailedSQLReadBlob";
				}
			}

			// Token: 0x17003474 RID: 13428
			// (get) Token: 0x0600AD84 RID: 44420 RVA: 0x0045C783 File Offset: 0x0045A983
			protected override uint FailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398740U);
				}
			}

			// Token: 0x17003475 RID: 13429
			// (get) Token: 0x0600AD85 RID: 44421 RVA: 0x0045C78F File Offset: 0x0045A98F
			protected override uint LoggingFailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398741U);
				}
			}
		}

		// Token: 0x020010D6 RID: 4310
		private class InlineBlobLocator : BlobReader.BlobLocator
		{
			// Token: 0x0600AD86 RID: 44422 RVA: 0x0045C79B File Offset: 0x0045A99B
			public InlineBlobLocator(SPDocumentStreamResult result, Atom data)
				: base(result)
			{
				this.Data = data;
			}

			// Token: 0x17003476 RID: 13430
			// (get) Token: 0x0600AD87 RID: 44423 RVA: 0x0045C7AB File Offset: 0x0045A9AB
			// (set) Token: 0x0600AD88 RID: 44424 RVA: 0x0045C7B3 File Offset: 0x0045A9B3
			public Atom Data { get; private set; }

			// Token: 0x17003477 RID: 13431
			// (get) Token: 0x0600AD89 RID: 44425 RVA: 0x0045C7BC File Offset: 0x0045A9BC
			protected override string FailureTagName
			{
				get
				{
					return "FailedSQLReadBlob";
				}
			}

			// Token: 0x17003478 RID: 13432
			// (get) Token: 0x0600AD8A RID: 44426 RVA: 0x0045C7C3 File Offset: 0x0045A9C3
			protected override uint FailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398742U);
				}
			}

			// Token: 0x17003479 RID: 13433
			// (get) Token: 0x0600AD8B RID: 44427 RVA: 0x0045C7CF File Offset: 0x0045A9CF
			protected override uint LoggingFailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398743U);
				}
			}
		}

		// Token: 0x020010D7 RID: 4311
		private class AbsBlobLocator : BlobReader.BlobLocator
		{
			// Token: 0x0600AD8C RID: 44428 RVA: 0x0045C7DB File Offset: 0x0045A9DB
			public AbsBlobLocator(SPDocumentStreamResult result, Guid siteId, Guid absId, byte[] absInfo, string absLocatorId)
				: base(result)
			{
				this.SiteId = siteId;
				this.AbsInfo = absInfo;
				this.AbsId = absId;
				this.AbsLocatorId = absLocatorId;
			}

			// Token: 0x1700347A RID: 13434
			// (get) Token: 0x0600AD8D RID: 44429 RVA: 0x0045C802 File Offset: 0x0045AA02
			// (set) Token: 0x0600AD8E RID: 44430 RVA: 0x0045C80A File Offset: 0x0045AA0A
			public Guid SiteId { get; private set; }

			// Token: 0x1700347B RID: 13435
			// (get) Token: 0x0600AD8F RID: 44431 RVA: 0x0045C813 File Offset: 0x0045AA13
			// (set) Token: 0x0600AD90 RID: 44432 RVA: 0x0045C81B File Offset: 0x0045AA1B
			public Guid AbsId { get; private set; }

			// Token: 0x1700347C RID: 13436
			// (get) Token: 0x0600AD91 RID: 44433 RVA: 0x0045C824 File Offset: 0x0045AA24
			// (set) Token: 0x0600AD92 RID: 44434 RVA: 0x0045C82C File Offset: 0x0045AA2C
			public byte[] AbsInfo { get; private set; }

			// Token: 0x1700347D RID: 13437
			// (get) Token: 0x0600AD93 RID: 44435 RVA: 0x0045C835 File Offset: 0x0045AA35
			// (set) Token: 0x0600AD94 RID: 44436 RVA: 0x0045C83D File Offset: 0x0045AA3D
			public string AbsLocatorId { get; private set; }

			// Token: 0x0600AD95 RID: 44437 RVA: 0x0045C848 File Offset: 0x0045AA48
			public AbsBlobInfo GetAbsBlobInfo(BlobStore store, AtomBuilder atomBuilder)
			{
				if (store.IsLocatorInStore(this.AbsLocatorId))
				{
					this._isLocalBlob = true;
					return AbsBlobInfo.ForGet(this.AbsId.ToString(), new MemoryStream(this.AbsInfo), atomBuilder, this.AbsLocatorId, null);
				}
				this._isLocalBlob = false;
				Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(this.SiteId.ToString(), this.AbsLocatorId);
				return AbsBlobInfo.ForGet(this.AbsId.ToString(), new MemoryStream(this.AbsInfo), atomBuilder, this.AbsLocatorId, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
			}

			// Token: 0x0600AD96 RID: 44438 RVA: 0x0045C8F8 File Offset: 0x0045AAF8
			protected override void AddReliabilityMonitorProperties(IDictionary<string, object> properties)
			{
				properties.Add("absId", global::AbsBlobStore.Utils.GetShortIdForLog(this.AbsId.ToString()));
				properties.Add("absLocatorId", this.AbsLocatorId);
				SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(this.SiteId);
				properties.Add("databasename", (spdatabaseFromSiteId == null) ? "Unknown" : spdatabaseFromSiteId.Name);
				properties.Add("isLocalBlob", this._isLocalBlob);
			}

			// Token: 0x1700347E RID: 13438
			// (get) Token: 0x0600AD97 RID: 44439 RVA: 0x0045C97D File Offset: 0x0045AB7D
			protected override string FailureTagName
			{
				get
				{
					return "FailedABSReadBlob";
				}
			}

			// Token: 0x1700347F RID: 13439
			// (get) Token: 0x0600AD98 RID: 44440 RVA: 0x0045C984 File Offset: 0x0045AB84
			protected override uint FailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398744U);
				}
			}

			// Token: 0x17003480 RID: 13440
			// (get) Token: 0x0600AD99 RID: 44441 RVA: 0x0045C990 File Offset: 0x0045AB90
			protected override uint LoggingFailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398745U);
				}
			}

			// Token: 0x040063A6 RID: 25510
			private bool _isLocalBlob;
		}

		// Token: 0x020010D8 RID: 4312
		private class RbsBlobLocator : BlobReader.BlobLocator
		{
			// Token: 0x0600AD9A RID: 44442 RVA: 0x0045C99C File Offset: 0x0045AB9C
			public RbsBlobLocator(SPDocumentStreamResult result, byte[] rbsId)
				: base(result)
			{
				if (!SqlRemoteBlobsAssembly.Installed)
				{
					ULS.SendTraceTag(22398746U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A file is stored in SQL remote blob storage, but required software is not on the web front end.");
					throw new Win32Exception(1003);
				}
				this.RbsId = rbsId;
			}

			// Token: 0x17003481 RID: 13441
			// (get) Token: 0x0600AD9B RID: 44443 RVA: 0x0045C9D4 File Offset: 0x0045ABD4
			// (set) Token: 0x0600AD9C RID: 44444 RVA: 0x0045C9DC File Offset: 0x0045ABDC
			public byte[] RbsId { get; private set; }

			// Token: 0x17003482 RID: 13442
			// (get) Token: 0x0600AD9D RID: 44445 RVA: 0x0045C9E5 File Offset: 0x0045ABE5
			protected override string FailureTagName
			{
				get
				{
					return "FailedRBSReadBlob";
				}
			}

			// Token: 0x17003483 RID: 13443
			// (get) Token: 0x0600AD9E RID: 44446 RVA: 0x0045C9EC File Offset: 0x0045ABEC
			protected override uint FailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398747U);
				}
			}

			// Token: 0x17003484 RID: 13444
			// (get) Token: 0x0600AD9F RID: 44447 RVA: 0x0045C9F8 File Offset: 0x0045ABF8
			protected override uint LoggingFailureTag
			{
				get
				{
					return TaggingUtilities.ReserveTag(22398748U);
				}
			}
		}

		// Token: 0x020010D9 RID: 4313
		public class AtomFromChunkedByteArray : Atom
		{
			// Token: 0x0600ADA0 RID: 44448 RVA: 0x0045CA04 File Offset: 0x0045AC04
			public AtomFromChunkedByteArray(SPChunkedArray<byte> array)
			{
				this._array = array;
			}

			// Token: 0x0600ADA1 RID: 44449 RVA: 0x0045CA14 File Offset: 0x0045AC14
			public override int Read(global::Cobalt.Range rangeToRead, byte[] buffer, int offset)
			{
				if (rangeToRead.First > 2147483647UL)
				{
					return 0;
				}
				int num = (int)rangeToRead.First;
				if (num >= this._array.Length)
				{
					return 0;
				}
				int num2 = (int)Math.Min(rangeToRead.Length, 2147483647UL);
				SPArrayChunk<byte> chunk = this._array.GetChunk(SPChunkedArray<byte>.GetChunkIndex(num));
				int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(num);
				num2 = Math.Min(num2, chunk.Length - offsetInChunk);
				Buffer.BlockCopy(chunk.ArrayChunk, offsetInChunk, buffer, offset, num2);
				return num2;
			}

			// Token: 0x17003485 RID: 13445
			// (get) Token: 0x0600ADA2 RID: 44450 RVA: 0x0045CA97 File Offset: 0x0045AC97
			public override long Length
			{
				get
				{
					return (long)this._array.Length;
				}
			}

			// Token: 0x040063AC RID: 25516
			private readonly SPChunkedArray<byte> _array;
		}
	}
}
