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

namespace Microsoft.SharePoint.Administration;

[Guid("97ee1e98-826b-4654-97c0-a0e32d21cbed")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPCompressionScanningFullJob : SPDocumentFullProcessingJob
{
	internal const string DefaultName = "job-compression-scanfull";

	[Persisted]
	internal int blobBatchSize = 50;

	[Persisted]
	internal bool verifyCompressedBlobs = true;

	[Persisted]
	internal CompressionInfo.CompressionType compressionType = CompressionInfo.CompressionType.ZStd;

	[Persisted]
	internal uint compressionLevel = 3u;

	[Persisted]
	internal long minimumFileSize = 10485760L;

	[Persisted]
	internal string[] ExtensionsToCompress = new string[6] { "pst", "xml", "doc", "pdf", "xls", "txt" };

	public override string DisplayName => SPResource.GetString("SPCompressionScanningFullJobTitle");

	public string[] Extensions
	{
		get
		{
			return ExtensionsToCompress;
		}
		set
		{
			ExtensionsToCompress = value;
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

	public uint CompressionLevel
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
			if (!db.EnableCompressionJob)
			{
				ULS.SendTraceTag(33649810u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Compression job has not been enabled on this database");
			}
			else
			{
				base.Execute(db, jobState);
			}
		}
	}

	public SPCompressionScanningFullJob()
	{
	}

	internal SPCompressionScanningFullJob(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	protected override SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues)
	{
		bool flag = nextValues != null && nextValues.Count != 0;
		SPStoredProceduresContent.tvpArrayOfStrings CompressibleExtensions;
		SPSqlCommand result = ((!database.SupportsFilteringDocsForCompressionByMinSize) ? SPStoredProceduresContent.proc_GetAllDocsForCompressionScan(flag ? ((Guid)nextValues[0]) : Guid.Empty, flag ? ((byte[])nextValues[1]) : new byte[0], flag ? ((Guid)nextValues[2]) : Guid.Empty, flag ? ((Guid)nextValues[3]) : Guid.Empty, (byte)(flag ? ((byte)nextValues[4]) : 0), base.FetchLimit, out CompressibleExtensions) : SPStoredProceduresContent.proc_GetAllDocsForCompressionScanV2(flag ? ((Guid)nextValues[0]) : Guid.Empty, flag ? ((byte[])nextValues[1]) : new byte[0], flag ? ((Guid)nextValues[2]) : Guid.Empty, flag ? ((Guid)nextValues[3]) : Guid.Empty, (byte)(flag ? ((byte)nextValues[4]) : 0), base.FetchLimit, minimumFileSize, out CompressibleExtensions));
		string[] extensionsToCompress = ExtensionsToCompress;
		foreach (string stringValue in extensionsToCompress)
		{
			CompressibleExtensions.Add(stringValue);
		}
		return result;
	}

	protected override void Process(SPFileSlim doc, SPContentDatabase database)
	{
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(25523422u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "ABS Compression job enabled, but we are unable to get an AbsBlobStore.");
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
			while (true)
			{
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocStreamBlobsforDoc(blobBatchSize, doc.SiteId, doc.DocId, b, num))
				{
					using (SqlDataReader sqlDataReader = database.ReadOnlyIntentSqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess))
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
							byte[] buffer = (byte[])sqlDataReader["ABSInfo"];
							string absLocatorId = (string)sqlDataReader["ABSLocatorId"];
							if (currentContentAbsStore.IsLocatorInStore(absLocatorId))
							{
								Stream data = AbsBlobStore.HostServices.Singleton.AllocateTemporaryStream(0);
								list2.Add(num);
								list.Add(AbsBlobInfo.ForGet(guid.ToString(), new MemoryStream(buffer), data));
							}
						}
					}
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
				}
				IList<AbsBlobInfo> list3 = currentContentAbsStore.CompressAndUpload(doc.SiteId.ToString(), list, compressionType, compressionLevel, ULS.CorrelationGetVisibleID(), verifyCompressedBlobs);
				SPStoredProceduresContent.tvpABSStreamDataCompressedUpdate CompressedBlobs;
				using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_UpdateDocStreamForCompression(out CompressedBlobs);
				for (int i = 0; i < list3.Count; i++)
				{
					if (list3[i] != null)
					{
						if (list3[i].Result.ErrorCode == ErrorCodes.Nil)
						{
							CompressedBlobs.Add(doc.SiteId, doc.DocId, list2[i], b, Guid.Parse(list3[i].AbsId), list3[i].AbsInfoBytes, list3[i].AbsLocatorId.ToString(), Guid.Parse(list[i].AbsId), list3[i].CompressedSize);
						}
						else if (list3[i].Result.ErrorCode == ErrorCodes.BlobNotCompressibleError)
						{
							CompressedBlobs.Add(doc.SiteId, doc.DocId, list2[i], b, Guid.Parse(list[i].AbsId), list[i].AbsInfoBytes, list[i].AbsLocatorId.ToString(), Guid.Parse(list[i].AbsId), (int)list[i].Data.Length);
						}
						else
						{
							ULS.SendTraceTag(25523423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An error occurred attempting to write a compressed blob. Skipping. Error: {0}", list3[i].Result.ErrorCode);
						}
						list3[i].Data.Dispose();
					}
					list[i].Data.Dispose();
				}
				database.SqlSession.ExecuteNonQuery(sPSqlCommand2);
				list3.Clear();
				list.Clear();
				list2.Clear();
				CompressedBlobs = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25523424u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Hit a sql exception while running compression job. Exception: {0}", ex);
			throw ex;
		}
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
