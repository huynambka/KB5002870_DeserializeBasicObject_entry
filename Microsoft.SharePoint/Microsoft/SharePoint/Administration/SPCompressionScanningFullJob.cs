using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200076D RID: 1901
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("97ee1e98-826b-4654-97c0-a0e32d21cbed")]
	internal sealed class SPCompressionScanningFullJob : SPDocumentFullProcessingJob
	{
		// Token: 0x06004A1B RID: 18971 RVA: 0x0024347C File Offset: 0x0024167C
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (db.SupportsBlobRecompressionJob)
			{
				if (!db.EnableCompressionJob)
				{
					ULS.SendTraceTag(33649810U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Compression job has not been enabled on this database");
					return;
				}
				base.Execute(db, jobState);
			}
		}

		// Token: 0x06004A1C RID: 18972 RVA: 0x002434B0 File Offset: 0x002416B0
		public SPCompressionScanningFullJob()
		{
		}

		// Token: 0x06004A1D RID: 18973 RVA: 0x0024352C File Offset: 0x0024172C
		internal SPCompressionScanningFullJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x06004A1E RID: 18974 RVA: 0x002435A8 File Offset: 0x002417A8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPCompressionScanningFullJobTitle", new object[0]);
			}
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x06004A1F RID: 18975 RVA: 0x002435BA File Offset: 0x002417BA
		// (set) Token: 0x06004A20 RID: 18976 RVA: 0x002435C2 File Offset: 0x002417C2
		public string[] Extensions
		{
			get
			{
				return this.ExtensionsToCompress;
			}
			set
			{
				this.ExtensionsToCompress = value;
			}
		}

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x06004A21 RID: 18977 RVA: 0x002435CB File Offset: 0x002417CB
		// (set) Token: 0x06004A22 RID: 18978 RVA: 0x002435D3 File Offset: 0x002417D3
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

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x06004A23 RID: 18979 RVA: 0x002435DC File Offset: 0x002417DC
		// (set) Token: 0x06004A24 RID: 18980 RVA: 0x002435E4 File Offset: 0x002417E4
		public uint CompressionLevel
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

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x06004A25 RID: 18981 RVA: 0x002435ED File Offset: 0x002417ED
		protected override bool GuaranteeReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x002435F0 File Offset: 0x002417F0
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
			foreach (string text in this.ExtensionsToCompress)
			{
				tvpArrayOfStrings.Add(text);
			}
			return spsqlCommand;
		}

		// Token: 0x06004A27 RID: 18983 RVA: 0x00243778 File Offset: 0x00241978
		protected override void Process(SPFileSlim doc, SPContentDatabase database)
		{
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(25523422U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Compression job enabled, but we are unable to get an AbsBlobStore.");
				return;
			}
			BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				return;
			}
			List<AbsBlobInfo> list = new List<AbsBlobInfo>();
			List<long> list2 = new List<long>();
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
									list2.Add(num);
									list.Add(AbsBlobInfo.ForGet(guid.ToString(), new MemoryStream(array), stream));
								}
							}
						}
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
					IList<AbsBlobInfo> list3 = currentContentAbsStore.CompressAndUpload(doc.SiteId.ToString(), list, this.compressionType, this.compressionLevel, ULS.CorrelationGetVisibleID(), this.verifyCompressedBlobs);
					SPStoredProceduresContent.tvpABSStreamDataCompressedUpdate tvpABSStreamDataCompressedUpdate;
					using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_UpdateDocStreamForCompression(out tvpABSStreamDataCompressedUpdate))
					{
						for (int i = 0; i < list3.Count; i++)
						{
							if (list3[i] != null)
							{
								if (list3[i].Result.ErrorCode == ErrorCodes.Nil)
								{
									tvpABSStreamDataCompressedUpdate.Add(doc.SiteId, doc.DocId, list2[i], b, Guid.Parse(list3[i].AbsId), list3[i].AbsInfoBytes, list3[i].AbsLocatorId.ToString(), Guid.Parse(list[i].AbsId), list3[i].CompressedSize);
								}
								else if (list3[i].Result.ErrorCode == ErrorCodes.BlobNotCompressibleError)
								{
									tvpABSStreamDataCompressedUpdate.Add(doc.SiteId, doc.DocId, list2[i], b, Guid.Parse(list[i].AbsId), list[i].AbsInfoBytes, list[i].AbsLocatorId.ToString(), Guid.Parse(list[i].AbsId), new int?((int)list[i].Data.Length));
								}
								else
								{
									ULS.SendTraceTag(25523423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An error occurred attempting to write a compressed blob. Skipping. Error: {0}", new object[] { list3[i].Result.ErrorCode });
								}
								list3[i].Data.Dispose();
							}
							list[i].Data.Dispose();
						}
						database.SqlSession.ExecuteNonQuery(spsqlCommand2);
						list3.Clear();
						list.Clear();
						list2.Clear();
						tvpABSStreamDataCompressedUpdate = null;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25523424U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Hit a sql exception while running compression job. Exception: {0}", new object[] { ex });
				throw ex;
			}
		}

		// Token: 0x06004A28 RID: 18984 RVA: 0x00243BA8 File Offset: 0x00241DA8
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(base.GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", new object[] { database.Name, siteId, docId, histVersion }), ex.ToString());
		}

		// Token: 0x06004A29 RID: 18985 RVA: 0x00243C10 File Offset: 0x00241E10
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(base.GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", new object[] { database.Name, siteId, docId, level }), ex.ToString());
		}

		// Token: 0x04002E19 RID: 11801
		internal const string DefaultName = "job-compression-scanfull";

		// Token: 0x04002E1A RID: 11802
		[Persisted]
		internal int blobBatchSize = 50;

		// Token: 0x04002E1B RID: 11803
		[Persisted]
		internal bool verifyCompressedBlobs = true;

		// Token: 0x04002E1C RID: 11804
		[Persisted]
		internal CompressionInfo.CompressionType compressionType = CompressionInfo.CompressionType.ZStd;

		// Token: 0x04002E1D RID: 11805
		[Persisted]
		internal uint compressionLevel = 3U;

		// Token: 0x04002E1E RID: 11806
		[Persisted]
		internal long minimumFileSize = 10485760L;

		// Token: 0x04002E1F RID: 11807
		[Persisted]
		internal string[] ExtensionsToCompress = new string[] { "pst", "xml", "doc", "pdf", "xls", "txt" };
	}
}
