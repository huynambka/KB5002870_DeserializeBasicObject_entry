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

namespace Microsoft.SharePoint.FileStore;

internal class BlobReader
{
	public class GetBlobsResult
	{
		public IList<BlobReadResult> Blobs { get; private set; }

		public bool OverQuota { get; private set; }

		public GetBlobsResult(IList<BlobReadResult> blobs, bool overQuota)
		{
			Blobs = blobs;
			OverQuota = overQuota;
		}
	}

	public class BlobReadResult
	{
		public Atom BlobData { get; private set; }

		public SPDocumentStreamResult DocumentStreamResult { get; private set; }

		public BlobReadResult(Atom blobData, SPDocumentStreamResult documentStreamResult)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			BlobData = blobData;
			DocumentStreamResult = documentStreamResult;
		}
	}

	private static class SqlBlobReader
	{
		public static async Task<IList<Tuple<SqlBlobLocator, Atom>>> Read(SqlSession sqlSession, SPDiagnosticsState diagState, IList<SqlBlobLocator> sqlBlobLocators)
		{
			int maxParallel = ((SPWebService.ContentService != null) ? SPWebService.ContentService.SPFileStoreSettings.MaxPerRequestParallelSqlBlobReads : 10);
			return await ReadBlobsFromLocators(diagState, maxParallel, sqlBlobLocators, (SqlBlobLocator locator, SPDiagnosticsState diag, SemaphoreSlim semaphore) => GetBlobData(sqlSession, diag, locator, semaphore));
		}

		private static async Task<Atom> GetBlobData(SqlSession sqlSession, SPDiagnosticsState diagState, SqlBlobLocator sqlBlobLocator, SemaphoreSlim semaphore)
		{
			bool takenSemaphore = false;
			try
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					byte[] readBuffer = new byte[64320];
					await semaphore.WaitAsync();
					takenSemaphore = true;
					AtomBuilder atomBuilder = null;
					foreach (Cobalt.Range chunkRange in Cobalt.Range.CreateFromFirstAndSize(0, (ulong)sqlBlobLocator.InputBlobLength).AsChunks(64320uL))
					{
						Guid? siteId = sqlBlobLocator.SiteId;
						Guid? parentId = sqlBlobLocator.ParentId;
						Guid? docId = sqlBlobLocator.DocId;
						ValueType level = ((!sqlBlobLocator.Level.HasValue) ? ((ValueType)(byte?)null) : ((ValueType)sqlBlobLocator.Level));
						byte? partition = sqlBlobLocator.Partition;
						long? bSN = sqlBlobLocator.BlobBsn;
						Cobalt.Range range = chunkRange;
						int? offset = (int)range.Min + 1;
						Cobalt.Range range2 = chunkRange;
						SPSqlCommand cmd = SPStoredProceduresContent.proc_ReadStream(siteId, parentId, docId, (byte?)level, partition, bSN, offset, (int)range2.Length);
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
								using SqlDataReader sqlDataReader = asyncSession.EndExecuteReader(asyncResult);
								if (!sqlDataReader.Read())
								{
									ULS.SendTraceTag(22398732u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Detected an attempt to read a file which has been updated or removed.");
									if (!AsyncSqlSession.BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
									{
										throw new Cobalt.ErrorException(ErrorValue.StoreBusyRetryLater, SPConstants.BlobConcurrencyExceptionMessage);
									}
									throw new InvalidOperationException(SPConstants.BlobConcurrencyExceptionMessage);
								}
								long bytes = sqlDataReader.GetBytes(0, 0L, null, 0, 0);
								Cobalt.Range range3 = chunkRange;
								if (bytes != (long)range3.Length)
								{
									ULSCat msoulscat_WSS_Files = ULSCat.msoulscat_WSS_Files;
									object[] array = new object[2];
									Cobalt.Range range4 = chunkRange;
									array[0] = range4.Length;
									array[1] = bytes;
									ULS.SendTraceTag(22398733u, msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the database, but it seems that we only read {1}.", array);
									throw new InvalidOperationException("Incomplete Read from Datasource");
								}
								using (new PushContext(Context.Global, disposeContext: false))
								{
									if (atomBuilder == null)
									{
										atomBuilder = new AtomBuilder(sqlBlobLocator.InputBlobLength);
									}
									int num2;
									for (long num = 0L; num < bytes; num += num2)
									{
										int length = (int)Math.Min(readBuffer.Length, bytes - num);
										num2 = (int)sqlDataReader.GetBytes(0, num, readBuffer, 0, length);
										atomBuilder.WriteBytes(readBuffer, 0, num2);
									}
								}
								taskCompletionSource.SetResult(0);
							}
						}, cmd, behavior, diagState, null);
						await taskCompletionSource.Task;
					}
					ResourceMonitor.AddSqlBlobReads(1uL);
					Atom data = ((atomBuilder != null) ? atomBuilder.FinishBuild() : Atom.Empty);
					if (data.Length != sqlBlobLocator.InputBlobLength)
					{
						ULS.SendTraceTag(22398734u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the database, but it seems that we only read {1}.", data.Length, sqlBlobLocator.InputBlobLength);
						throw new InvalidOperationException("Incomplete Read from Datasource");
					}
					return data;
				}
			}
			catch (Exception e)
			{
				sqlBlobLocator.LogFailure(e);
				throw;
			}
			finally
			{
				if (takenSemaphore)
				{
					semaphore.Release();
				}
			}
		}
	}

	private static class AbsBlobReader
	{
		public static async Task<IList<Tuple<AbsBlobLocator, Atom>>> Read(SPDiagnosticsState diagState, Guid siteId, Guid correlationId, IList<AbsBlobLocator> absBlobLocators)
		{
			List<Tuple<AbsBlobLocator, Atom>> results = new List<Tuple<AbsBlobLocator, Atom>>();
			List<AbsBlobInfo> blobInfos = new List<AbsBlobInfo>(absBlobLocators.Count);
			List<AtomBuilder> atomBuilders = new List<AtomBuilder>(absBlobLocators.Count);
			BlobStore store;
			using (new SPAsyncThreadDiagnosticsContext(diagState))
			{
				store = AbsHostServices.GetCurrentContentAbsStore();
				if (store == null)
				{
					ULS.SendTraceTag(22398735u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "ABS blobs exist, but no ABS store is available");
					throw new InvalidOperationException("ABS blobs exist, but not ABS store is available");
				}
				foreach (AbsBlobLocator absBlobLocator2 in absBlobLocators)
				{
					AtomBuilder atomBuilder = new AtomBuilder();
					blobInfos.Add(absBlobLocator2.GetAbsBlobInfo(store, atomBuilder));
					atomBuilders.Add(atomBuilder);
				}
			}
			await store.GetBlobsAsync(requestInfo: new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), correlationId), partitionKey: siteId.ToString(), blobInfos: blobInfos);
			using (new SPAsyncThreadDiagnosticsContext(diagState))
			{
				using (new PushContext(Context.Global, disposeContext: false))
				{
					AbsBlobInfo absBlobInfo = null;
					for (int i = 0; i < absBlobLocators.Count; i++)
					{
						AbsBlobLocator absBlobLocator = absBlobLocators[i];
						AbsBlobInfo absBlobInfo2 = blobInfos[i];
						AtomBuilder atomBuilder2 = atomBuilders[i];
						if (absBlobInfo2.Result.ErrorCode != ErrorCodes.Nil)
						{
							if (absBlobInfo2.Result.ErrorCode == ErrorCodes.BlobNotFound)
							{
								ULS.PerfmonIncrement(PCID.ABSBlobNotFound, 1L);
							}
							ULS.PerfmonIncrement(PCID.ABSBlobReadFailures, 1L);
							absBlobLocator.LogFailure(absBlobInfo2.Result.Exception);
							if (absBlobInfo == null)
							{
								absBlobInfo = absBlobInfo2;
							}
						}
						else
						{
							Atom atom = atomBuilder2.FinishBuild();
							if (atom.Length != absBlobLocator.DocumentStreamResult.cbContent)
							{
								ULS.SendTraceTag(22398736u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the ABS, but it seems that we only read {1} [Blob={2}]", atom.Length, absBlobLocator.DocumentStreamResult.cbContent, absBlobInfo2.ExtendedInfoForLog);
								throw new InvalidOperationException("Incomplete Read from Datasource");
							}
							ULS.PerfmonIncrement(PCID.ABSBlobReadSuccess, 1L);
							results.Add(new Tuple<AbsBlobLocator, Atom>(absBlobLocator, atom));
						}
						ResourceMonitor.AddAbsBlobReads(1uL);
					}
					if (absBlobInfo != null)
					{
						throw new SPException($"Failed to get [Blob={absBlobInfo.ExtendedInfoForLog}] [ErrorCode={absBlobInfo.Result.ErrorCode}] Exception {absBlobInfo.Result.Exception}");
					}
					return results;
				}
			}
		}
	}

	private static class RbsBlobReader
	{
		public static Task<IList<Tuple<RbsBlobLocator, Atom>>> Read(SqlSession sqlSession, SPDiagnosticsState diagState, IList<RbsBlobLocator> rbsBlobLocators)
		{
			int maxParallelReads = ((SPWebService.ContentService != null) ? SPWebService.ContentService.SPFileStoreSettings.MaxPerRequestParallelRbsBlobReads : 10);
			return ReadBlobsFromLocators(diagState, maxParallelReads, rbsBlobLocators, (RbsBlobLocator locator, SPDiagnosticsState diag, SemaphoreSlim semaphore) => GetBlobData(sqlSession, diag, locator, semaphore));
		}

		private static async Task<Atom> GetBlobData(SqlSession sqlSession, SPDiagnosticsState diagState, RbsBlobLocator rbsBlobLocator, SemaphoreSlim semaphore)
		{
			SqlRemoteBlobSession sessionRbs = null;
			Stream stream = null;
			bool takenSemaphore = false;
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
				using (new PushContext(Context.Global, disposeContext: false))
				{
					AtomBuilder atomBuilder = new AtomBuilder();
					using (CallContext.PauseForThreadSwitch())
					{
						await stream.CopyToAsync(atomBuilder);
					}
					return atomBuilder.FinishBuild();
				}
			}
			catch (Exception e)
			{
				rbsBlobLocator.LogFailure(e);
				throw;
			}
			finally
			{
				if (takenSemaphore)
				{
					semaphore.Release();
				}
				stream?.Dispose();
			}
		}
	}

	private abstract class BlobLocator
	{
		public SPDocumentStreamResult DocumentStreamResult { get; private set; }

		protected abstract string FailureTagName { get; }

		protected abstract uint FailureTag { get; }

		protected abstract uint LoggingFailureTag { get; }

		public static BlobLocator Get(SqlDataReader dataReader, bool getHash = false, Guid? parentId = null, SPFileLevel? level = null)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			object[] array = new object[14];
			int values = dataReader.GetValues(array);
			SPDocumentStreamResult documentStreamResultsFromSql = GetDocumentStreamResultsFromSql(array, values, getHash);
			return Get(documentStreamResultsFromSql, array, values, parentId, level);
		}

		public static BlobLocator Get(SPDocumentStreamResult stmResult, object[] row, int countOfColumns, Guid? parentId, SPFileLevel? level)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			countOfColumns = ((countOfColumns >= 0) ? countOfColumns : row.Length);
			object obj = row[8];
			Atom atom = ((obj is DBNull) ? null : ((!(obj is byte[] array)) ? new AtomFromChunkedByteArray((SPChunkedArray<byte>)obj) : Atom.CreateFromArray(array)));
			byte[] byteArrayFromObject = GetByteArrayFromObject(row[9]);
			if (byteArrayFromObject != null)
			{
				return new RbsBlobLocator(stmResult, byteArrayFromObject);
			}
			if (countOfColumns > 10)
			{
				object obj2 = row[10];
				if (!(obj2 is DBNull))
				{
					Guid absId = (Guid)obj2;
					byte[] byteArrayFromObject2 = GetByteArrayFromObject(row[11]);
					string absLocatorId = null;
					if (countOfColumns >= 13)
					{
						object obj3 = row[13];
						if (!(obj3 is DBNull) && obj3 != null)
						{
							absLocatorId = obj3.ToString();
						}
					}
					return new AbsBlobLocator(stmResult, stmResult.siteId, absId, byteArrayFromObject2, absLocatorId);
				}
			}
			if (atom == null || atom.Length != stmResult.cbContent)
			{
				return new SqlBlobLocator(stmResult, stmResult.siteId, stmResult.docId, parentId, level, stmResult.partition, stmResult.bsn, stmResult.cbContent);
			}
			return new InlineBlobLocator(stmResult, atom);
		}

		protected BlobLocator(SPDocumentStreamResult documentStreamResult)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			DocumentStreamResult = documentStreamResult;
		}

		public void LogFailure(Exception e)
		{
			if (e != null && e.Message == SPConstants.BlobConcurrencyExceptionMessage)
			{
				ULS.SendTraceTag(22398737u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "BlobReader failed because the file was updated during the read: {0}", e.ToString());
				return;
			}
			ULS.SendTraceTag(22398738u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "BlobReader caught exception: {0}", e.ToString());
			if (Environment.HasShutdownStarted)
			{
				ULS.SendTraceTag(22398739u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Shutdown started during BlobReader operation");
			}
			LogReliabilityMonitorTelemetry(e);
		}

		private void LogReliabilityMonitorTelemetry(Exception exception)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("siteId", DocumentStreamResult.siteId);
				dictionary.Add("docId", DocumentStreamResult.docId);
				dictionary.Add("partition", DocumentStreamResult.partition);
				dictionary.Add("bsn", DocumentStreamResult.bsn);
				Dictionary<string, object> dictionary2 = dictionary;
				if (exception != null)
				{
					dictionary2.Add("ExceptionType", exception.GetType().FullName);
					dictionary2.Add("ExceptionMessage", exception.Message);
				}
				AddReliabilityMonitorProperties(dictionary2);
				SPReliabilityMonitorBase.WriteFailureTag(FailureTag, FailureTagName, null, Guid.Empty, SPLogType.Diagnostic, dictionary2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(LoggingFailureTag, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", ex);
			}
		}

		protected virtual void AddReliabilityMonitorProperties(IDictionary<string, object> properties)
		{
		}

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

	private class SqlBlobLocator : BlobLocator
	{
		public Guid SiteId { get; private set; }

		public Guid DocId { get; private set; }

		public Guid? ParentId { get; private set; }

		public SPFileLevel? Level { get; private set; }

		public byte Partition { get; private set; }

		public long BlobBsn { get; private set; }

		public int InputBlobLength { get; private set; }

		protected override string FailureTagName => "FailedSQLReadBlob";

		protected override uint FailureTag => TaggingUtilities.ReserveTag(22398740u);

		protected override uint LoggingFailureTag => TaggingUtilities.ReserveTag(22398741u);

		public SqlBlobLocator(SPDocumentStreamResult result, Guid siteId, Guid docId, Guid? parentId, SPFileLevel? level, byte partition, long blobBsn, int inputBlobLength)
			: base(result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			SiteId = siteId;
			DocId = docId;
			ParentId = parentId;
			Level = level;
			Partition = partition;
			BlobBsn = blobBsn;
			InputBlobLength = inputBlobLength;
		}
	}

	private class InlineBlobLocator : BlobLocator
	{
		public Atom Data { get; private set; }

		protected override string FailureTagName => "FailedSQLReadBlob";

		protected override uint FailureTag => TaggingUtilities.ReserveTag(22398742u);

		protected override uint LoggingFailureTag => TaggingUtilities.ReserveTag(22398743u);

		public InlineBlobLocator(SPDocumentStreamResult result, Atom data)
			: base(result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Data = data;
		}
	}

	private class AbsBlobLocator : BlobLocator
	{
		private bool _isLocalBlob;

		public Guid SiteId { get; private set; }

		public Guid AbsId { get; private set; }

		public byte[] AbsInfo { get; private set; }

		public string AbsLocatorId { get; private set; }

		protected override string FailureTagName => "FailedABSReadBlob";

		protected override uint FailureTag => TaggingUtilities.ReserveTag(22398744u);

		protected override uint LoggingFailureTag => TaggingUtilities.ReserveTag(22398745u);

		public AbsBlobLocator(SPDocumentStreamResult result, Guid siteId, Guid absId, byte[] absInfo, string absLocatorId)
			: base(result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			SiteId = siteId;
			AbsInfo = absInfo;
			AbsId = absId;
			AbsLocatorId = absLocatorId;
		}

		public AbsBlobInfo GetAbsBlobInfo(BlobStore store, AtomBuilder atomBuilder)
		{
			if (store.IsLocatorInStore(AbsLocatorId))
			{
				_isLocalBlob = true;
				return AbsBlobInfo.ForGet(AbsId.ToString(), new MemoryStream(AbsInfo), atomBuilder, AbsLocatorId, null);
			}
			_isLocalBlob = false;
			Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(SiteId.ToString(), AbsLocatorId);
			return AbsBlobInfo.ForGet(AbsId.ToString(), new MemoryStream(AbsInfo), atomBuilder, AbsLocatorId, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
		}

		protected override void AddReliabilityMonitorProperties(IDictionary<string, object> properties)
		{
			properties.Add("absId", AbsBlobStore.Utils.GetShortIdForLog(AbsId.ToString()));
			properties.Add("absLocatorId", AbsLocatorId);
			SPContentDatabase sPDatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(SiteId);
			properties.Add("databasename", (sPDatabaseFromSiteId == null) ? "Unknown" : sPDatabaseFromSiteId.Name);
			properties.Add("isLocalBlob", _isLocalBlob);
		}
	}

	private class RbsBlobLocator : BlobLocator
	{
		public byte[] RbsId { get; private set; }

		protected override string FailureTagName => "FailedRBSReadBlob";

		protected override uint FailureTag => TaggingUtilities.ReserveTag(22398747u);

		protected override uint LoggingFailureTag => TaggingUtilities.ReserveTag(22398748u);

		public RbsBlobLocator(SPDocumentStreamResult result, byte[] rbsId)
			: base(result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if (!SqlRemoteBlobsAssembly.Installed)
			{
				ULS.SendTraceTag(22398746u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A file is stored in SQL remote blob storage, but required software is not on the web front end.");
				throw new Win32Exception(1003);
			}
			RbsId = rbsId;
		}
	}

	public class AtomFromChunkedByteArray : Atom
	{
		private readonly SPChunkedArray<byte> _array;

		public override long Length => _array.Length;

		public AtomFromChunkedByteArray(SPChunkedArray<byte> array)
		{
			_array = array;
		}

		public override int Read(Cobalt.Range rangeToRead, byte[] buffer, int offset)
		{
			if (rangeToRead.First > int.MaxValue)
			{
				return 0;
			}
			int num = (int)rangeToRead.First;
			if (num >= _array.Length)
			{
				return 0;
			}
			int val = (int)Math.Min(rangeToRead.Length, 2147483647uL);
			SPArrayChunk<byte> chunk = _array.GetChunk(SPChunkedArray<byte>.GetChunkIndex(num));
			int offsetInChunk = SPChunkedArray<byte>.GetOffsetInChunk(num);
			val = Math.Min(val, chunk.Length - offsetInChunk);
			Buffer.BlockCopy(chunk.ArrayChunk, offsetInChunk, buffer, offset, val);
			return val;
		}
	}

	public static async Task<IList<BlobReadResult>> GetBlobsFromReaderAsync(SqlSession sqlSession, SPDiagnosticsState diagState, IList<object[]> rows, Guid? forDocId, Guid? parentId, Guid correlationId, SPFileLevel? level)
	{
		List<BlobLocator> locators = new List<BlobLocator>();
		using (new SPAsyncThreadDiagnosticsContext(diagState))
		{
			foreach (object[] row in rows)
			{
				SPDocumentStreamResult documentStreamResultsFromSql = GetDocumentStreamResultsFromSql(row, -1, getHash: false);
				if (!forDocId.HasValue || !(forDocId != documentStreamResultsFromSql.docId))
				{
					BlobLocator item = BlobLocator.Get(documentStreamResultsFromSql, row, -1, parentId, level);
					locators.Add(item);
				}
			}
		}
		return await ReadBlobsFromLocators(sqlSession, diagState, locators, correlationId);
	}

	public static IList<BlobReadResult> GetBlobsFromReader(SqlSession sqlSession, SPDiagnosticsState diagState, IList<object[]> rows, Guid? forDocId, Guid? parentId, SPFileLevel? level)
	{
		Guid correlationId = ULS.CorrelationGetVisibleID();
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.FileStoreBlobReader, "BlobReader.GetBlobsFromReader"))
		{
			return Task.Run(async () => await GetBlobsFromReaderAsync(sqlSession, diagState, rows, forDocId, parentId, correlationId, level)).GetAwaiter().GetResult();
		}
	}

	public static async Task<GetBlobsResult> GetBlobsFromReaderAsync(SqlSession sqlSession, SPSqlCommand command, CommandBehavior behavior, SPDiagnosticsState diagState, Guid correlationId, long? quotaInBytes = null)
	{
		List<BlobLocator> locators = new List<BlobLocator>();
		long sumOfReadBlobBytes = 0L;
		using (new SPAsyncThreadDiagnosticsContext(diagState))
		{
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command, behavior);
			while (sqlDataReader.Read())
			{
				BlobLocator blobLocator = BlobLocator.Get(sqlDataReader);
				locators.Add(blobLocator);
				sumOfReadBlobBytes += blobLocator.DocumentStreamResult.cbContent;
				if (locators.Count > 0 && quotaInBytes.HasValue && quotaInBytes.Value < sumOfReadBlobBytes)
				{
					break;
				}
			}
		}
		return new GetBlobsResult(await ReadBlobsFromLocators(sqlSession, diagState, locators, correlationId), quotaInBytes.HasValue && quotaInBytes <= sumOfReadBlobBytes);
	}

	public static GetBlobsResult GetBlobsFromReader(SqlSession sqlSession, SPSqlCommand command, CommandBehavior behavior, SPDiagnosticsState diagState, long? quotaInBytes = null)
	{
		Guid correlationId = ULS.CorrelationGetVisibleID();
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.FileStoreBlobReader, "BlobReader.GetBlobsFromReader"))
		{
			return Task.Run(async () => await GetBlobsFromReaderAsync(sqlSession, command, behavior, diagState, correlationId, quotaInBytes)).GetAwaiter().GetResult();
		}
	}

	private static async Task<IList<BlobReadResult>> ReadBlobsFromLocators(SqlSession sqlSession, SPDiagnosticsState diagState, IList<BlobLocator> locators, Guid correlationId)
	{
		InlineBlobLocator[] inlineLocators = locators.OfType<InlineBlobLocator>().ToArray();
		SqlBlobLocator[] sqlLocators = locators.OfType<SqlBlobLocator>().ToArray();
		RbsBlobLocator[] rbsLocators = locators.OfType<RbsBlobLocator>().ToArray();
		Dictionary<Guid, List<AbsBlobLocator>> abslocatorsBySiteId = new Dictionary<Guid, List<AbsBlobLocator>>();
		foreach (AbsBlobLocator item in locators.OfType<AbsBlobLocator>())
		{
			if (!abslocatorsBySiteId.TryGetValue(item.SiteId, out var value))
			{
				value = new List<AbsBlobLocator>();
				abslocatorsBySiteId.Add(item.SiteId, value);
			}
			value.Add(item);
		}
		if (inlineLocators.Length + sqlLocators.Length + rbsLocators.Length + abslocatorsBySiteId.Values.Aggregate(0, (int acc, List<AbsBlobLocator> x) => acc + x.Count) != locators.Count)
		{
			throw new Cobalt.MissingCodeException();
		}
		Task<IList<Tuple<SqlBlobLocator, Atom>>> sqlRead = SqlBlobReader.Read(sqlSession, diagState, sqlLocators);
		Task<IList<Tuple<RbsBlobLocator, Atom>>> rbsRead = RbsBlobReader.Read(sqlSession, diagState, rbsLocators);
		List<Task<IList<Tuple<AbsBlobLocator, Atom>>>> absReads = abslocatorsBySiteId.Select((KeyValuePair<Guid, List<AbsBlobLocator>> kv) => AbsBlobReader.Read(diagState, kv.Key, correlationId, kv.Value)).ToList();
		await Task.WhenAll(new Task[2] { sqlRead, rbsRead }.Concat(absReads));
		List<BlobReadResult> results = new List<BlobReadResult>();
		results.AddRange(inlineLocators.Select((InlineBlobLocator x) => new BlobReadResult(x.Data, x.DocumentStreamResult)));
		results.AddRange(sqlRead.Result.Select((Tuple<SqlBlobLocator, Atom> x) => new BlobReadResult(x.Item2, x.Item1.DocumentStreamResult)));
		results.AddRange(rbsRead.Result.Select((Tuple<RbsBlobLocator, Atom> x) => new BlobReadResult(x.Item2, x.Item1.DocumentStreamResult)));
		results.AddRange(absReads.SelectMany((Task<IList<Tuple<AbsBlobLocator, Atom>>> y) => y.Result.Select((Tuple<AbsBlobLocator, Atom> x) => new BlobReadResult(x.Item2, x.Item1.DocumentStreamResult))));
		if (locators.Count != results.Count)
		{
			throw new Cobalt.CatastrophicBugException();
		}
		return results;
	}

	private static async Task<IList<Tuple<TLocator, Atom>>> ReadBlobsFromLocators<TLocator>(SPDiagnosticsState diagState, int maxParallelReads, IList<TLocator> blobLocators, Func<TLocator, SPDiagnosticsState, SemaphoreSlim, Task<Atom>> getBlobFunc) where TLocator : BlobLocator
	{
		using SemaphoreSlim semaphore = new SemaphoreSlim(maxParallelReads);
		List<Task<Atom>> tasks = new List<Task<Atom>>();
		foreach (TLocator blobLocator in blobLocators)
		{
			tasks.Add(getBlobFunc(blobLocator, diagState, semaphore));
		}
		await Task.WhenAll(tasks);
		List<Tuple<TLocator, Atom>> results = new List<Tuple<TLocator, Atom>>();
		for (int i = 0; i < blobLocators.Count; i++)
		{
			TLocator item = blobLocators[i];
			Task<Atom> task = tasks[i];
			results.Add(new Tuple<TLocator, Atom>(item, task.Result));
		}
		return results;
	}

	private static SPDocumentStreamResult GetDocumentStreamResultsFromSql(object[] row, int countOfColumns, bool getHash)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (countOfColumns < 0)
		{
			countOfColumns = row.Length;
		}
		getHash = getHash && countOfColumns > 12;
		SPDocumentStreamResult result = new SPDocumentStreamResult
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
			result.streamId = -1L;
		}
		else
		{
			result.streamId = (long)obj;
		}
		object obj2 = row[0];
		if (obj2 is DBNull)
		{
			result.expiryUTC = -1L;
		}
		else
		{
			result.expiryUTC = ((DateTime)obj2).Ticks;
		}
		result.hexStreamHash = null;
		if (getHash)
		{
			object obj3 = row[12];
			if (!(obj3 is DBNull))
			{
				result.hexStreamHash = obj3.ToString();
			}
		}
		return result;
	}
}
