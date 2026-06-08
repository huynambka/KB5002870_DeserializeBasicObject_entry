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

namespace Microsoft.SharePoint.Administration;

[Guid("a51b9b79-364e-4eb4-ac14-5e66d07e6477")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPCompressionScanningInfoFullJob : SPDocumentFullProcessingJob
{
	internal const string DefaultName = "job-compressioninfo-scanfull";

	[Persisted]
	internal int blobBatchSize = 50;

	[Persisted]
	internal bool verifyCompressedBlobs = true;

	[Persisted]
	internal CompressionInfo.CompressionType compressionType = CompressionInfo.CompressionType.ZStd;

	[Persisted]
	internal int compressionLevel = 3;

	[Persisted]
	internal long minimumFileSize = 10485760L;

	[Persisted]
	internal string[] extensions = new string[6] { "pst", "xml", "doc", "pdf", "xls", "txt" };

	public override string DisplayName => "Compression Info Scraping Job";

	public string[] Extensions
	{
		get
		{
			return extensions;
		}
		set
		{
			extensions = value;
		}
	}

	public int BlobBatchSize
	{
		get
		{
			return blobBatchSize;
		}
		set
		{
			blobBatchSize = value;
		}
	}

	public int CompressionLevel
	{
		get
		{
			return compressionLevel;
		}
		set
		{
			compressionLevel = value;
		}
	}

	protected override bool GuaranteeReadOnly => true;

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (db.SupportsBlobRecompressionJob)
		{
			base.Execute(db, jobState);
		}
	}

	public SPCompressionScanningInfoFullJob()
	{
	}

	internal SPCompressionScanningInfoFullJob(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	protected override SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues)
	{
		bool flag = nextValues != null && nextValues.Count != 0;
		SPStoredProceduresContent.tvpArrayOfStrings CompressibleExtensions;
		SPSqlCommand result = ((!database.SupportsFilteringDocsForCompressionByMinSize) ? SPStoredProceduresContent.proc_GetAllDocsForCompressionScan(flag ? ((Guid)nextValues[0]) : Guid.Empty, flag ? ((byte[])nextValues[1]) : new byte[0], flag ? ((Guid)nextValues[2]) : Guid.Empty, flag ? ((Guid)nextValues[3]) : Guid.Empty, (byte)(flag ? ((byte)nextValues[4]) : 0), base.FetchLimit, out CompressibleExtensions) : SPStoredProceduresContent.proc_GetAllDocsForCompressionScanV2(flag ? ((Guid)nextValues[0]) : Guid.Empty, flag ? ((byte[])nextValues[1]) : new byte[0], flag ? ((Guid)nextValues[2]) : Guid.Empty, flag ? ((Guid)nextValues[3]) : Guid.Empty, (byte)(flag ? ((byte)nextValues[4]) : 0), base.FetchLimit, minimumFileSize, out CompressibleExtensions));
		string[] array = extensions;
		foreach (string stringValue in array)
		{
			CompressibleExtensions.Add(stringValue);
		}
		return result;
	}

	protected override void Process(SPFileSlim doc, SPContentDatabase database)
	{
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(36513037u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Compression info job enabled, but we are unable to get an AbsBlobStore.");
			return;
		}
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			return;
		}
		List<AbsBlobInfo> list = new List<AbsBlobInfo>();
		byte value = 0;
		long value2 = 0L;
		try
		{
			while (true)
			{
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocStreamBlobsforDoc(blobBatchSize, doc.SiteId, doc.DocId, value, value2))
				{
					using (SqlDataReader sqlDataReader = database.ReadOnlyIntentSqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess))
					{
						if (!sqlDataReader.HasRows)
						{
							break;
						}
						while (sqlDataReader.Read())
						{
							value = (byte)sqlDataReader["Partition"];
							value2 = (long)sqlDataReader["BSN"];
							Guid guid = (Guid)sqlDataReader["AbsId"];
							byte[] buffer = (byte[])sqlDataReader["ABSInfo"];
							string absLocatorId = (string)sqlDataReader["ABSLocatorId"];
							if (currentContentAbsStore.IsLocatorInStore(absLocatorId))
							{
								Stream data = AbsBlobStore.HostServices.Singleton.AllocateTemporaryStream(0);
								list.Add(AbsBlobInfo.ForGet(guid.ToString(), new MemoryStream(buffer), data));
							}
						}
					}
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
				}
				RequestInfo requestInfo = new RequestInfo(null, ULS.CorrelationGetVisibleID());
				currentContentAbsStore.GetBlobs(doc.SiteId.ToString(), list, requestInfo);
				string text = Path.GetExtension(doc.ServerRelativeUrl).TrimStart('.');
				string fileExtension = text.Substring(0, Math.Min(5, text.Length));
				Stream stream = new MemoryStream();
				long num = 0L;
				long num2 = 0L;
				for (int i = 0; i < list.Count; i++)
				{
					stream.SetLength(0L);
					Stream data2 = list[i].Data;
					if (compressionType == CompressionInfo.CompressionType.ZLib)
					{
						AbsCompression.ZLibCompressAsync(data2, stream, compressionLevel, CancellationToken.None).Wait();
					}
					else
					{
						AbsCompression.ZStdCompress(data2, stream, compressionLevel);
					}
					num2 += data2.Length;
					num += stream.Length;
					data2.Dispose();
				}
				stream.Dispose();
				logDataToSLAPI(database.Server, database.DisplayName, fileExtension, num2, num, compressionType.ToString(), compressionLevel);
				list.Clear();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36513038u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Hit a sql exception while running compression info collection job. Exception: {0}", ex);
			throw;
		}
	}

	private void logDataToSLAPI(string serverName, string databaseName, string fileExtension, long totalUncompressedSize, long totalCompressedSize, string _compressionType, int _compressionLevel)
	{
		CompressionInfoLog compressionInfoLog = new CompressionInfoLog(serverName, databaseName, fileExtension, totalUncompressedSize, totalCompressedSize, _compressionType, _compressionLevel);
		compressionInfoLog.WriteLog();
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
	{
		ULSEvent.eventWSS_ScanFailureOnFile.Send(GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", database.Name, siteId, docId, histVersion), ex.ToString());
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
	{
		ULSEvent.eventWSS_ScanFailureOnFile.Send(GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", database.Name, siteId, docId, level), ex.ToString());
	}
}
