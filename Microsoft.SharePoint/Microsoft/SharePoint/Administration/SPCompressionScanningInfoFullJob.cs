using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200076E RID: 1902
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("a51b9b79-364e-4eb4-ac14-5e66d07e6477")]
	internal sealed class SPCompressionScanningInfoFullJob : SPDocumentFullProcessingJob
	{
		// Token: 0x06004A2A RID: 18986 RVA: 0x00243C75 File Offset: 0x00241E75
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (db.SupportsBlobRecompressionJob)
			{
				base.Execute(db, jobState);
			}
		}

		// Token: 0x06004A2B RID: 18987 RVA: 0x00243C88 File Offset: 0x00241E88
		public SPCompressionScanningInfoFullJob()
		{
		}

		// Token: 0x06004A2C RID: 18988 RVA: 0x00243D04 File Offset: 0x00241F04
		internal SPCompressionScanningInfoFullJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x06004A2D RID: 18989 RVA: 0x00243D80 File Offset: 0x00241F80
		public override string DisplayName
		{
			get
			{
				return "Compression Info Scraping Job";
			}
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x06004A2E RID: 18990 RVA: 0x00243D87 File Offset: 0x00241F87
		// (set) Token: 0x06004A2F RID: 18991 RVA: 0x00243D8F File Offset: 0x00241F8F
		public string[] Extensions
		{
			get
			{
				return this.extensions;
			}
			set
			{
				this.extensions = value;
			}
		}

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x06004A30 RID: 18992 RVA: 0x00243D98 File Offset: 0x00241F98
		// (set) Token: 0x06004A31 RID: 18993 RVA: 0x00243DA0 File Offset: 0x00241FA0
		public int BlobBatchSize
		{
			get
			{
				return this.blobBatchSize;
			}
			set
			{
				this.blobBatchSize = value;
			}
		}

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x06004A32 RID: 18994 RVA: 0x00243DA9 File Offset: 0x00241FA9
		// (set) Token: 0x06004A33 RID: 18995 RVA: 0x00243DB1 File Offset: 0x00241FB1
		public int CompressionLevel
		{
			get
			{
				return this.compressionLevel;
			}
			set
			{
				this.compressionLevel = value;
			}
		}

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x06004A34 RID: 18996 RVA: 0x00243DBA File Offset: 0x00241FBA
		protected override bool GuaranteeReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004A35 RID: 18997 RVA: 0x00243DC0 File Offset: 0x00241FC0
		protected override SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues)
		{
			bool flag = nextValues != null && nextValues.Count != 0;
			SPStoredProceduresContent.tvpArrayOfStrings tvpArrayOfStrings;
			SPSqlCommand spsqlCommand;
			if (database.SupportsFilteringDocsForCompressionByMinSize)
			{
				spsqlCommand = SPStoredProceduresContent.proc_GetAllDocsForCompressionScanV2(new Guid?(flag ? ((Guid)nextValues[0]) : Guid.Empty), flag ? ((byte[])nextValues[1]) : new byte[0], new Guid?(flag ? ((Guid)nextValues[2]) : Guid.Empty), new Guid?(flag ? ((Guid)nextValues[3]) : Guid.Empty), new byte?(flag ? ((byte)nextValues[4]) : 0), new long?(base.FetchLimit), new long?(this.minimumFileSize), out tvpArrayOfStrings);
			}
			else
			{
				spsqlCommand = SPStoredProceduresContent.proc_GetAllDocsForCompressionScan(new Guid?(flag ? ((Guid)nextValues[0]) : Guid.Empty), flag ? ((byte[])nextValues[1]) : new byte[0], new Guid?(flag ? ((Guid)nextValues[2]) : Guid.Empty), new Guid?(flag ? ((Guid)nextValues[3]) : Guid.Empty), new byte?(flag ? ((byte)nextValues[4]) : 0), new long?(base.FetchLimit), out tvpArrayOfStrings);
			}
			foreach (string text in this.extensions)
			{
				tvpArrayOfStrings.Add(text);
			}
			return spsqlCommand;
		}

		// Token: 0x06004A36 RID: 18998 RVA: 0x00243F48 File Offset: 0x00242148
		protected override void Process(SPFileSlim doc, SPContentDatabase database)
		{
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(36513037U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Compression info job enabled, but we are unable to get an AbsBlobStore.");
				return;
			}
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				return;
			}
			List<AbsBlobInfo> list = new List<AbsBlobInfo>();
			byte b = 0;
			long num = 0L;
			try
			{
				for (;;)
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocStreamBlobsforDoc(new int?(this.blobBatchSize), new Guid?(doc.SiteId), new Guid?(doc.DocId), new byte?(b), new long?(num)))
					{
						using (SqlDataReader sqlDataReader = database.ReadOnlyIntentSqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
						{
							if (!sqlDataReader.HasRows)
							{
								break;
							}
							while (sqlDataReader.Read())
							{
								b = (byte)sqlDataReader["Partition"];
								num = (long)sqlDataReader["BSN"];
								Guid guid = (Guid)sqlDataReader["AbsId"];
								byte[] array = (byte[])sqlDataReader["ABSInfo"];
								string text = (string)sqlDataReader["ABSLocatorId"];
								if (currentContentAbsStore.IsLocatorInStore(text))
								{
									Stream stream = HostServices.Singleton.AllocateTemporaryStream(0);
									list.Add(AbsBlobInfo.ForGet(guid.ToString(), new MemoryStream(array), stream));
								}
							}
						}
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
					RequestInfo requestInfo = new RequestInfo(null, ULS.CorrelationGetVisibleID());
					currentContentAbsStore.GetBlobs(doc.SiteId.ToString(), list, requestInfo);
					string text2 = Path.GetExtension(doc.ServerRelativeUrl).TrimStart(new char[] { '.' });
					string text3 = text2.Substring(0, Math.Min(5, text2.Length));
					Stream stream2 = new MemoryStream();
					long num2 = 0L;
					long num3 = 0L;
					for (int i = 0; i < list.Count; i++)
					{
						stream2.SetLength(0L);
						Stream data = list[i].Data;
						if (this.compressionType == CompressionInfo.CompressionType.ZLib)
						{
							AbsCompression.ZLibCompressAsync(data, stream2, this.compressionLevel, CancellationToken.None).Wait();
						}
						else
						{
							AbsCompression.ZStdCompress(data, stream2, this.compressionLevel);
						}
						num3 += data.Length;
						num2 += stream2.Length;
						data.Dispose();
					}
					stream2.Dispose();
					this.logDataToSLAPI(database.Server, database.DisplayName, text3, num3, num2, this.compressionType.ToString(), this.compressionLevel);
					list.Clear();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36513038U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Hit a sql exception while running compression info collection job. Exception: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06004A37 RID: 18999 RVA: 0x00244264 File Offset: 0x00242464
		private void logDataToSLAPI(string serverName, string databaseName, string fileExtension, long totalUncompressedSize, long totalCompressedSize, string _compressionType, int _compressionLevel)
		{
			CompressionInfoLog compressionInfoLog = new CompressionInfoLog(serverName, databaseName, fileExtension, totalUncompressedSize, totalCompressedSize, _compressionType, _compressionLevel);
			compressionInfoLog.WriteLog();
		}

		// Token: 0x06004A38 RID: 19000 RVA: 0x00244288 File Offset: 0x00242488
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(base.GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", new object[] { database.Name, siteId, docId, histVersion }), ex.ToString());
		}

		// Token: 0x06004A39 RID: 19001 RVA: 0x002442F0 File Offset: 0x002424F0
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(base.GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", new object[] { database.Name, siteId, docId, level }), ex.ToString());
		}

		// Token: 0x04002E20 RID: 11808
		internal const string DefaultName = "job-compressioninfo-scanfull";

		// Token: 0x04002E21 RID: 11809
		[Persisted]
		internal int blobBatchSize = 50;

		// Token: 0x04002E22 RID: 11810
		[Persisted]
		internal bool verifyCompressedBlobs = true;

		// Token: 0x04002E23 RID: 11811
		[Persisted]
		internal CompressionInfo.CompressionType compressionType = CompressionInfo.CompressionType.ZStd;

		// Token: 0x04002E24 RID: 11812
		[Persisted]
		internal int compressionLevel = 3;

		// Token: 0x04002E25 RID: 11813
		[Persisted]
		internal long minimumFileSize = 10485760L;

		// Token: 0x04002E26 RID: 11814
		[Persisted]
		internal string[] extensions = new string[] { "pst", "xml", "doc", "pdf", "xls", "txt" };
	}
}
