using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using AbsBlobStore;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

internal class SPFileStreamManager : ISPFileStreamManager, ISPFileStreamReader, ISPFileStreamReaderInterop, ISPFileStreamWriter, ISPFileStreamWriterInterop, IDisposable, IClose
{
	private CobaltStreamRevokableContainer m_inputContainer;

	private CobaltStreamRevokableContainer m_outputContainer;

	private Cobalt.DisposalEscrow m_disposalEscrow = new Cobalt.DisposalEscrow("SP File Stream Manager");

	private SPFileUsageMonitoredScope m_scope;

	private CobaltOutput m_cobaltOutput;

	private bool m_initedFromNativeCode;

	private string m_userAgent;

	private RoundtripClientScenario? m_roundtripScenario;

	private Guid m_databaseId;

	private byte m_partition;

	private SqlCommand m_sqlCommand;

	private byte[] m_hashBufStartCoherencyCheck;

	private static readonly Guid LogTargetFileKillSwitch = new Guid("{165CC5B7-054B-410B-8D1B-B63E6FE7B3AA}");

	private CobaltStream m_input
	{
		get
		{
			if (m_inputContainer != null)
			{
				return m_inputContainer.CobaltStream;
			}
			return null;
		}
	}

	private CobaltStream m_output
	{
		get
		{
			if (m_outputContainer != null)
			{
				return m_outputContainer.CobaltStream;
			}
			return null;
		}
	}

	public SPMonitoredScope ScopeForInput
	{
		get
		{
			if (m_input == null)
			{
				return null;
			}
			return m_input.Scope;
		}
	}

	private SqlSession SqlSession { get; set; }

	public long OutputLength
	{
		get
		{
			if (m_output != null)
			{
				return m_output.Length;
			}
			return -1L;
		}
	}

	internal bool InitedFromNativeCode => m_initedFromNativeCode;

	internal string UserAgent
	{
		get
		{
			if (m_userAgent == null)
			{
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					m_userAgent = current.Request.UserAgent;
				}
			}
			if (m_userAgent == null)
			{
				ULS.SendTraceTag(3453980u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.VerboseEx, "UserAgent not available, file operations may not be optimized.");
			}
			return m_userAgent;
		}
	}

	private HostBlobStoreSchema? TargetHostBlobStoreSchemaOverride { get; set; }

	public long GetOutputLength()
	{
		return OutputLength;
	}

	public SPFileStreamManager(byte partition, Guid databaseId, RoundtripClientScenario? roundtripScenario = null)
		: this(partition, initedFromNativeCode: false, null, databaseId, roundtripScenario)
	{
	}

	public SPFileStreamManager(byte partition, bool initedFromNativeCode, HostBlobStoreSchema? targetHostBlobStoreSchemaOverride, Guid databaseId, RoundtripClientScenario? roundtripScenario = null)
	{
		m_databaseId = databaseId;
		m_partition = partition;
		m_initedFromNativeCode = initedFromNativeCode;
		TargetHostBlobStoreSchemaOverride = targetHostBlobStoreSchemaOverride;
		m_scope = (initedFromNativeCode ? new SPFileUsageMonitoredScope("SPFileStreamManager_From_Native") : null);
		if (!initedFromNativeCode)
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				m_userAgent = current.Request.UserAgent;
			}
		}
		m_roundtripScenario = roundtripScenario;
	}

	public void SetUserAgent(string userAgent)
	{
		m_userAgent = userAgent;
	}

	public SPFileStreamStore CreateStoreForDoc(SPFile file, SPFileLevel? levelOverride = null)
	{
		return CreateStoreForFileStreamStoreHost(new SPFileAsFileStreamStoreDataSource(file, levelOverride));
	}

	public SPFileStreamStore CreateStoreForDocVersion(SPFileVersion file)
	{
		SPWeb sPWeb = ((file.Web != null) ? file.Web : file.File.Web);
		return new SPFileStreamStore(sPWeb.Site.ContentDatabase.Id, sPWeb.Site.ID, file.File.ParentId, file.File.UniqueId, file.File.ServerRelativeUrl, SPUtility.GetUrlLeafExtension(file.File.ServerRelativeUrl), file.Length, m_partition, file.ID, file.Level, null, fileExists: true, (long)file.BlobSequenceNumber, -1L, file.StreamSchema, sPWeb.RbsCollectionId, sPWeb.CurrentUser.ID, SPBasePermissions.ViewListItems | SPBasePermissions.Open, sPWeb.Site.SqlSession, m_initedFromNativeCode, sPWeb.Site.IsSiteKeyEnabled);
	}

	internal SPFileStreamStore CreateStoreForFileStreamStoreHost(ISPFileStreamStoreDataSource storeHost)
	{
		return new SPFileStreamStore(m_partition, storeHost, m_initedFromNativeCode);
	}

	public ILockBytes GetStreamDataForRead()
	{
		return m_input;
	}

	public ILockBytes GetInputStream()
	{
		return m_input;
	}

	public unsafe void SetInputLockBytes(bool copy, byte* pbData, int cbData)
	{
		SPCoordinatedStreamBuffer sPCoordinatedStreamBuffer;
		if (copy)
		{
			sPCoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw(cbData);
			sPCoordinatedStreamBuffer.FillAtOffsetFromIntPtr(0L, pbData, (uint)cbData);
			sPCoordinatedStreamBuffer.SetFullFileFilled();
		}
		else
		{
			sPCoordinatedStreamBuffer = new SPCoordinatedStreamBufferOnNativeMemory(pbData, cbData);
			sPCoordinatedStreamBuffer.SetFullFileFilled();
		}
		m_inputContainer = CreateCobaltStreamContainer(new SPFileStreamStore(m_initedFromNativeCode, m_databaseId), sPCoordinatedStreamBuffer.GetLockBytes(), copyOnFirstWrite: false, disposeIlb: true);
	}

	public void SetInputLockBytesForRead(ref SPFileInfo fileInfo, SqlSession session, PrefetchResult prefetchResult, IEnumerable<SeedBlob> seedBlobs)
	{
		if (!SPKillSwitch.IsActivated(LogTargetFileKillSwitch, "6/2/2017", "LogTargetFileKillSwitch"))
		{
			SPInstrumentationScopeShared.LogTargetFile(ref fileInfo);
		}
		if (m_input != null)
		{
			m_input.Close();
		}
		SPFileStreamStore sPFileStreamStore = new SPFileStreamStore(ref fileInfo, m_partition, session, m_initedFromNativeCode);
		sPFileStreamStore.Log("SetInputLockBytesForRead");
		m_inputContainer = CreateCobaltStreamContainer(sPFileStreamStore, IntegrationUtils.CreateEmptyLockBytes(0L), copyOnFirstWrite: false, disposeIlb: true);
		m_input.ConfigureSeedingBlobs(prefetchResult);
		foreach (SeedBlob seedBlob in seedBlobs)
		{
			m_input.AddBlobToPreseedingList(m_partition, new SPHostBlob(seedBlob.Bsn, seedBlob.HostBlobId, seedBlob.Data, seedBlob.Type));
		}
	}

	internal void SetInputCobaltStream(CobaltStream cs)
	{
		if (m_input != null)
		{
			m_input.Close();
		}
		m_inputContainer = CreateCobaltStreamContainer(cs);
	}

	public void RevokeInputOwnership()
	{
		m_inputContainer.RevokeOwnership();
	}

	public void InitializeAndClearOutputStream(long cbContentHint)
	{
		if (m_output != null)
		{
			m_output.Close();
		}
		m_outputContainer = CreateEmptyCobaltStreamContainer(cbContentHint);
	}

	public ILockBytes GetOutputStream()
	{
		return m_output;
	}

	public ILockBytes SetOutputLockBytes(ILockBytes ilbIn)
	{
		if (m_output != null)
		{
			m_output.Close();
		}
		m_outputContainer = CreateCobaltStreamContainer(new SPFileStreamStore(m_initedFromNativeCode, m_databaseId), ilbIn, copyOnFirstWrite: true, disposeIlb: false);
		return m_output;
	}

	internal void SetOutputCobaltStream(CobaltStream cs)
	{
		if (m_output != null)
		{
			m_output.Close();
		}
		m_outputContainer = CreateCobaltStreamContainer(cs);
	}

	public void TransferOutputToInput()
	{
		m_inputContainer = m_outputContainer;
		m_outputContainer = null;
	}

	internal SPFileStreamStore GetStoreFromInputLockBytes()
	{
		if (!(m_input.GetSPHostBlobStore() is SPFileStreamHostBlobStore))
		{
			return null;
		}
		return (m_input.GetSPHostBlobStore() as SPFileStreamHostBlobStore).FileStreamStore;
	}

	public void StartCoherencyCheckOnInput()
	{
		if (m_input != null && !m_input.SetExtendedCoherencyCheck)
		{
			m_input.StartExtendedCoherencyMode();
		}
	}

	public void StartCoherencyCheckOnInputWithBitsFixUp(bool persistBITSInfo, Guid parentDocId, StorePath serverRelUrl, Guid BITSSessionId, string oldETag, string newETag, bool decrypted, bool emitV2, out string BITSInfo, out string writeValidationToken)
	{
		BITSInfo = null;
		writeValidationToken = null;
		m_hashBufStartCoherencyCheck = null;
		StartCoherencyCheckOnInput();
		if (m_input != null)
		{
			GenerateHash(out m_hashBufStartCoherencyCheck, out var streamLength, getStreamLength: true, null);
			if (m_hashBufStartCoherencyCheck != null)
			{
				byte[] hashFromStreamHash = SPFile.GetHashFromStreamHash(m_hashBufStartCoherencyCheck);
				writeValidationToken = Convert.ToBase64String(hashFromStreamHash);
			}
			if (persistBITSInfo)
			{
				SPFileBITSStreamInfo sPFileBITSStreamInfo = new SPFileBITSStreamInfo(parentDocId, SPResourcePath.FromDecodedUrl(Path.GetFileName(serverRelUrl.strPath)), BITSSessionId, oldETag, newETag, m_hashBufStartCoherencyCheck, streamLength, decrypted);
				sPFileBITSStreamInfo.EmitV2 = emitV2;
				BITSInfo = sPFileBITSStreamInfo.ToString();
			}
		}
	}

	public void BindSqlCommand(SqlCommand cmd, SqlSession session)
	{
		if (cmd != null)
		{
			m_sqlCommand = cmd;
		}
		if (session != null)
		{
			SqlSession = session;
		}
	}

	public void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead)
	{
		bytesRead = 0;
		try
		{
			SqlParameter sqlParameter = m_sqlCommand.Parameters[dataParamOrd];
			SqlParameter sqlParameter2 = m_sqlCommand.Parameters[dataParamOrd + 1];
			SqlParameter sqlParameter3 = m_sqlCommand.Parameters[dataParamOrd + 2];
			HostBlobStore.Blob blob = m_cobaltOutput.NewBlobs[streamOrd];
			if (bindFullStream && offset == 0)
			{
				Stream stream = new StreamFromBytes(blob.Data);
				m_disposalEscrow.Add(stream);
				bytesRead = (int)stream.Length;
				sqlParameter.Value = stream;
				sqlParameter.Size = (int)((stream.Length < 8000) ? stream.Length : (-1));
				sqlParameter3.Value = 0;
				sqlParameter2.Value = (long)bytesRead;
			}
			else
			{
				byte[] array = new byte[64320];
				bytesRead = blob.Data.ReadIfPossible(offset, array, 0, array.Length);
				Array.Resize(ref array, bytesRead);
				sqlParameter.Value = array;
				sqlParameter.Size = -1;
				sqlParameter3.Value = offset;
				sqlParameter2.Value = (long)bytesRead;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(587996u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in BindDataChunk: {0}", ex);
			throw;
		}
	}

	public void GenerateStreamHashFromInput(IntPtr pbStreamHash, out int cbStreamHash)
	{
		GenerateStreamHash(m_inputContainer, pbStreamHash, out cbStreamHash, out var _);
	}

	private void GenerateStreamHash(CobaltStreamRevokableContainer inputContainer, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
	{
		bHashIsSame = false;
		GenerateHash(out var hash, out var _, getStreamLength: false, inputContainer);
		if (hash == null)
		{
			cbStreamHash = -1;
			return;
		}
		cbStreamHash = hash.Length;
		bHashIsSame = m_hashBufStartCoherencyCheck != null && m_hashBufStartCoherencyCheck.SequenceEqual(hash);
		Marshal.Copy(hash, 0, pbStreamHash, cbStreamHash);
	}

	private void GenerateHash(out byte[] hash, out long streamLength, bool getStreamLength, CobaltStreamRevokableContainer inputContainer)
	{
		byte[] xorHash = null;
		streamLength = (getStreamLength ? m_input.GetStream().Length : 0);
		GenerateXorHash(inputContainer ?? m_inputContainer, out xorHash);
		if (xorHash == null)
		{
			hash = null;
			return;
		}
		if (xorHash.Length > 1024)
		{
			throw new InternalBufferOverflowException();
		}
		hash = xorHash;
	}

	private void GenerateXorHash(CobaltStreamRevokableContainer inputContainer, out byte[] xorHash)
	{
		xorHash = null;
		using (ComponentTracer.Create(ComponentId.FsmGenerateXorHash, Cobalt.Log.Level.Verbose, "GenerateXorHash", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5306))
		{
			using (SPMonitoredScopeFactory.Create(5837651u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileStreamManager.GenerateXorHash", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u)))
			{
				try
				{
					bool success = false;
					byte[] array = null;
					if (inputContainer != null)
					{
						array = inputContainer.CobaltStream.GetFileHash(out success, DataHashComputeOption.ComputeUnhashedNodes);
					}
					if (!success || array == null)
					{
						ULS.SendTraceTag(6066590u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to forcably compute file hash");
						return;
					}
					xorHash = new byte[array.Length + 1];
					xorHash[0] = 2;
					Buffer.BlockCopy(array, 0, xorHash, 1, array.Length);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6066591u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in GenerateXorHash: {0}", ex);
				}
			}
		}
	}

	public void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string absLocatorId)
	{
		using (ComponentTracer.Create(ComponentId.FsmGetStreamInfo, Cobalt.Log.Level.Verbose, "GetStreamInfo", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5368))
		{
			using (new SPMonitoredScope("SPFileStreamManager.GetStreamInfo", TraceSeverity.Verbose, new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u)))
			{
				bool bRemote = false;
				isRbs = false;
				cbExternalId = -1;
				isInAzure = false;
				absId = Guid.Empty;
				cbAbsInfo = -1;
				newBSN = -1L;
				newType = 3;
				newSize = -1L;
				absLocatorId = null;
				try
				{
					HostBlobStore.Blob blob = m_cobaltOutput.NewBlobs[streamOrd];
					newBSN = (long)blob.Bsn;
					newType = (byte)IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, GetTargetHostBlobStoreSchema());
					newSize = blob.Data.Length;
					if (m_cobaltOutput.BlobsWrittenToAzure != null && m_cobaltOutput.BlobsWrittenToAzure.TryGetValue(blob.HostBlobId, out var value))
					{
						isInAzure = true;
						absId = new Guid(value.AbsId);
						byte[] absInfoBytes = value.AbsInfoBytes;
						Marshal.Copy(absInfoBytes, 0, pbAbsInfo, absInfoBytes.Length);
						cbAbsInfo = absInfoBytes.Length;
						absLocatorId = value.AbsLocatorId;
						ResourceMonitor.AddAbsBlobWrites(1uL);
						return;
					}
					using Stream data = new StreamFromBytes(blob.Data);
					byte[] binaryId = null;
					SPCoordinatedStreamBufferFactory.WriteRemote(new SPRbsCollectionId(fileInfo.rbsCollectionId), fileInfo.databaseId, data, ContentStorage.AutoDetect, out bRemote, out binaryId);
					if (bRemote)
					{
						isRbs = true;
						cbExternalId = binaryId.Length;
						Marshal.Copy(binaryId, 0, pbExternalId, binaryId.Length);
					}
					else
					{
						isRbs = false;
						cbExternalId = -1;
						ResourceMonitor.AddSqlBlobWrites(1uL);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(587997u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in GetStreamInfo: {0}", ex);
					throw;
				}
			}
		}
	}

	public void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long bsnBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFarm local = SPFarm.Local;
			bHashIsSame = false;
			SPContentDatabase sPContentDatabase = ((local != null) ? ((SPContentDatabase)local.GetObject(databaseId)) : null);
			using (ComponentTracer.Create(ComponentId.FsmComputeStreamsToWrite, Cobalt.Log.Level.Verbose, "ComputeStreamsToWrite", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5473))
			{
				using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("SPFileStreamManager.ComputeStreamsToWrite", TraceSeverity.Verbose, new SPRequestUsageCounter(0), new SPSqlQueryCounter(), new SPMemoryCounter(SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile), new SPCPUCycleCounter(), new SPExecutionTimeCounter(500u));
				using ResourceMonitor monitor = ResourceMonitor.Create();
				totalStreamLength = m_input.Length;
				if (m_input.SetExtendedCoherencyCheck)
				{
					m_input.FinishExtendedCoherencyMode();
				}
				if (m_input.GetSPHostBlobStore() == null)
				{
					m_input.ConfigureReadOnlyeContentPartitionHostBlobStore(fileInfo, m_initedFromNativeCode);
				}
				SPFileStreamStore sPFileStreamStore = new SPFileStreamStore(ref fileInfo, m_partition, SqlSession, m_initedFromNativeCode);
				CobaltStreamRevokableContainer cobaltStreamRevokableContainer = ((!IntegrationUtils.AreHostBlobStoresEqual(m_input.GetSPHostBlobStore(), new SPFileStreamHostBlobStore(sPFileStreamStore))) ? CreateCobaltStreamContainer(sPFileStreamStore, m_input, copyOnFirstWrite: false, disposeIlb: false) : m_inputContainer);
				_ = cobaltStreamRevokableContainer.CobaltStream.GetSPHostBlobStore().SourceFileSchema;
				using (new LogScope(ComponentId.SharePoint, Cobalt.Log.Level.Verbose, "Committing CobaltFilePartition"))
				{
					m_cobaltOutput = cobaltStreamRevokableContainer.CobaltStream.PullCommitChanges((ulong)(sPFileStreamStore.FileExists ? sPFileStreamStore.CurrentStoreBSN : 0));
				}
				if (pbStreamHash != IntPtr.Zero)
				{
					GenerateStreamHash(cobaltStreamRevokableContainer, pbStreamHash, out cbStreamHash, out bHashIsSame);
				}
				else
				{
					cbStreamHash = -1;
				}
				try
				{
					CobaltFileMetrics cobaltFileMetrics = cobaltStreamRevokableContainer.CobaltStream.Metrics as CobaltFileMetrics;
					GenericFdaShreddingMetrics genericFdaShreddingMetrics = (cobaltFileMetrics?.ShreddedCobaltSchema)?.GenericFda;
					if (InitedFromNativeCode)
					{
						uint num = 0u;
						SPSqlQueryCounter monitor2 = sPMonitoredScope.GetMonitor<SPSqlQueryCounter>();
						if (monitor2 != null)
						{
							foreach (SqlQueryData sqlQuery in monitor2.SqlQueries)
							{
								num += (uint)sqlQuery.NumLogicalReads;
							}
						}
						CellRequestConciseLoggingMetrics cellRequestConciseLoggingMetrics = new CellRequestConciseLoggingMetrics();
						ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
						resourceConsumptionMetrics.SetFromMonitor(monitor);
						if (genericFdaShreddingMetrics != null)
						{
							cellRequestConciseLoggingMetrics.OldFileSize = (long)genericFdaShreddingMetrics.PreviousFileSize;
							cellRequestConciseLoggingMetrics.NewFileSize = (long)genericFdaShreddingMetrics.NewFileSize;
						}
						string text = null;
						string text2 = null;
						SPContext current2 = SPContext.Current;
						if (current2 != null)
						{
							if (current2.Web != null && current2.Web.CurrentUser != null)
							{
								text = current2.Web.CurrentUser.LoginName;
							}
							if (current2.HttpRequestContext != null && current2.HttpRequestContext.Request != null)
							{
								text2 = current2.HttpRequestContext.Request.UserAgent;
							}
						}
						local = SPFarm.Local;
						BuildNumber buildNumber = ((!(local != null) || !(local.BuildVersion != null)) ? new BuildNumber(SPVersion.FullBuildVersion) : new BuildNumber(local.BuildVersion.ToString()));
						UserAgentClient clientId = ((!string.IsNullOrEmpty(text2)) ? UserAgentClient.Get(text2.Replace('/', ' ')) : UserAgentClient.Known.NotSpecified);
						UserAgent agent = new UserAgent(clientId, UserAgentPlatform.Known.NotSpecified, buildNumber);
						ConciseLogEntry entry = ConciseLogEntry.Create(fileInfo.serverRelUrl, (text != null) ? (text + " (NonCobaltOriginated)") : "NativeCodeOriginatedSave", "PutChanges", "**SINGLE ROUNDTRIP**", ConciseLogEntry.FileOperationType.FullFileUpload, "Success", FilePartitionId.Content, 0uL, null, cellRequestConciseLoggingMetrics, resourceConsumptionMetrics, cobaltFileMetrics?.HostBlobStore, agent, buildNumber, string.Format(CultureInfo.InvariantCulture, "[SiteId: {0}][DocId: {1}][Level: {2}]", new object[3] { fileInfo.siteId, fileInfo.docId, fileInfo.level }));
						ULS.SendTraceTag(2402127u, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, UlsLogFormatter.GetMessage(entry));
					}
					if (cobaltFileMetrics != null && cobaltFileMetrics.HostBlobStore != null && m_scope != null)
					{
						m_scope.CollectData(InitedFromNativeCode ? "PUT_From_NonCobalt" : "PUT_From_Cobalt", sPFileStreamStore, genericFdaShreddingMetrics, cobaltFileMetrics.HostBlobStore);
					}
					sPFileStreamStore.Log("ComputeStreamsToWrite");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1454080u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Trying to log non cobalt originated save failed: {0}", ex);
				}
				SPFileStreamSchema sPFileStreamSchema = IntegrationUtils.ConvertToSPSchema(m_cobaltOutput.FileSchema, m_cobaltOutput.CellSchema, GetTargetHostBlobStoreSchema());
				newStreamSchema = (byte)sPFileStreamSchema;
				bsnBump = (long)m_cobaltOutput.BsnLast - sPFileStreamStore.CurrentStoreBSN;
				if (bsnBump < 0)
				{
					throw SPUtility.GetStandardArgumentException("bsnBump");
				}
				sPFileStreamStore.UpdateProperties((long)m_cobaltOutput.BsnLast);
				newNumStreams = m_cobaltOutput.NewBlobs.Count;
				doFullStreamBind = false;
				if (local != null && !local.ServerDebugFlags.Contains(14) && sPContentDatabase != null && sPContentDatabase.IsSqlAzure)
				{
					doFullStreamBind = true;
				}
				if (local != null)
				{
					ulong num2;
					if ((putDocOpt & 0x200000000L) == 0)
					{
						SPWebApplication webApplication = ((SPContentDatabase)local.GetObject(sPFileStreamStore.DatabaseId)).WebApplication;
						num2 = webApplication.GetMaxFileSizeForExtensionInBytes(sPFileStreamStore.FileExtension);
					}
					else
					{
						num2 = 2146435072uL;
					}
					if ((ulong)totalStreamLength > num2)
					{
						throw new SPException(SPResource.GetString("FileTooLargeException"), (int)SPWin32ErrorHelper.HresultFromWin32(24u));
					}
				}
			}
			string disabledMessage = null;
			if (ShouldWriteToAzure(local, databaseId, totalStreamLength, SPUtility.GetUrlLeafExtension(fileInfo.serverRelUrl), out disabledMessage))
			{
				bool flag = SPUtility.GetBoolFromVariantBool(fileInfo.siteHasSiteKeyEnabled);
				if (!SPKillSwitch.IsActivated(new Guid("b7313e1b-20f0-4a08-8683-6cbb21f1c0f5"), "6/18/2017", "SiteKey Enabled on Site"))
				{
					if ((local == null || sPContentDatabase == null || !sPContentDatabase.SupportsNewSiteKeyNotification) && !flag)
					{
						flag = ForceCheckSiteForSiteKeyEnabled(fileInfo.siteId);
					}
				}
				else
				{
					flag = ForceCheckSiteForSiteKeyEnabled(fileInfo.siteId);
				}
				WriteToAzure(fileInfo.siteId, flag);
			}
			else if (disabledMessage != null)
			{
				ULS.SendTraceTag(18093893u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "DirectWrite disabled: {0}", disabledMessage);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(381135u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in ComputeStreamsToWrite: {0}", ex2);
			throw;
		}
	}

	internal static bool ForceCheckSiteForSiteKeyEnabled(Guid siteId)
	{
		ULS.SendTraceTag(24776979u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "We are checking for sitekey against database");
		return AbsHostServices.Instance?.IsSiteBYOKEnabled(siteId) ?? false;
	}

	public void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc)
	{
		using (ComponentTracer.Create(ComponentId.FsmSetStreams, Cobalt.Log.Level.Verbose, "SetStreams", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5782))
		{
			using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6422784u), ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileStreamManager.SetStreams", new SPRequestUsageCounter(0), new SPSqlQueryCounter(0), new SPExecutionTimeCounter(500u)))
			{
				try
				{
					if (m_cobaltOutput == null)
					{
						throw new InvalidOperationException("Attempting to call SetStream with NULL output.");
					}
					DataTable dataTable = (DataTable)m_sqlCommand.Parameters[tvpParamAddBlobs].Value;
					foreach (HostBlobStore.Blob newBlob in m_cobaltOutput.NewBlobs)
					{
						dataTable.Rows.Add(null, null, (long)newBlob.Bsn, (long)newBlob.HostBlobId, IntegrationUtils.ConvertBlobTagToSPFileStreamType(newBlob.Tag, GetTargetHostBlobStoreSchema()), null);
					}
					SqlParameter sqlParameter = m_sqlCommand.Parameters[paramDelAllStreams];
					sqlParameter.Value = m_cobaltOutput.DeleteAllExistingState;
					DataTable dataTable2 = (DataTable)m_sqlCommand.Parameters[tvpParamDelBlobs].Value;
					foreach (ulong deleteBlob in m_cobaltOutput.DeleteBlobs)
					{
						dataTable2.Rows.Add(null, null, null, deleteBlob, null, null);
					}
					if (tvpParamMoveBlobsFromContentAlloc != -1)
					{
						DataTable dataTable3 = (DataTable)m_sqlCommand.Parameters[tvpParamMoveBlobsFromContentAlloc].Value;
						foreach (ulong item in m_cobaltOutput.BlobsToMoveFromContentAlloc)
						{
							dataTable3.Rows.Add(null, null, null, item, null, null);
						}
					}
					m_cobaltOutput = null;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(381137u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in SetStreams: {0}", ex);
					throw;
				}
			}
		}
	}

	public void BindFileInfoToInput(ref SPFileInfo fileInfo)
	{
		if (m_input != null)
		{
			m_input.Close();
		}
		SPFileStreamStore spfs = new SPFileStreamStore(ref fileInfo, m_partition, SqlSession, m_initedFromNativeCode);
		m_inputContainer = CreateCobaltStreamContainer(spfs);
	}

	private bool ShouldWriteToAzure(SPFarm farm, Guid databaseId, long fileLength, string fileExtension, out string disabledMessage)
	{
		disabledMessage = null;
		try
		{
			if (!SPFileStreamStore.IsDirectWriteToAzureEnabled(farm, databaseId, fileLength, m_partition, fileExtension, out disabledMessage))
			{
				return false;
			}
			if (IsBrowserRequest() && farm.ServerDebugFlags.Contains(6002))
			{
				disabledMessage = "DisableBrowserDirectWriteToAbs=On";
				return false;
			}
			if (IsLowLatencyCobaltRequest())
			{
				disabledMessage = "LowLatencyCobaltRequest=True";
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6578910u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "ShouldWriteToAzure failed. {0}", ex);
			return false;
		}
	}

	private bool IsLowLatencyCobaltRequest()
	{
		if (!m_roundtripScenario.HasValue)
		{
			return false;
		}
		RoundtripClientScenario value = m_roundtripScenario.Value;
		if (value.RequestSourceProp == RoundtripClientScenario.RequestSource.AutoGenerated)
		{
			return false;
		}
		RoundtripClientScenario.Presence presenceProp = value.PresenceProp;
		return presenceProp == RoundtripClientScenario.Presence.OtherUsersClose;
	}

	private static bool IsBrowserRequest()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return false;
		}
		HttpRequest request = current.Request;
		if (SPUtility.IsNonBrowserRequest(request))
		{
			return false;
		}
		if (!SPUtility.IsBrowserRequest(request))
		{
			return SPUtility.IsMobileBrowserRequest(request);
		}
		return true;
	}

	private void WriteToAzure(Guid siteId, bool siteHasSiteKeyEnabled)
	{
		try
		{
			Dictionary<ulong, AbsBlobInfo> dictionary = m_cobaltOutput.NewBlobs.ToDictionary((HostBlobStore.Blob blob) => blob.HostBlobId, (HostBlobStore.Blob blob) => AbsBlobInfo.ForWrite(new StreamFromBytes(blob.Data)));
			SPFileStreamStore.WriteToAzure(siteId, dictionary.Values.ToList(), siteHasSiteKeyEnabled);
			m_cobaltOutput.BlobsWrittenToAzure = new Dictionary<ulong, AbsBlobInfo>();
			foreach (KeyValuePair<ulong, AbsBlobInfo> item in dictionary.Where((KeyValuePair<ulong, AbsBlobInfo> kvp) => kvp.Value.Result.ErrorCode == ErrorCodes.Nil))
			{
				m_cobaltOutput.BlobsWrittenToAzure.Add(item.Key, item.Value);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6578911u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Failed to write content partition blobs to Azure. {0}", ex);
		}
	}

	private HostBlobStoreSchema GetTargetHostBlobStoreSchema()
	{
		if (m_cobaltOutput == null)
		{
			throw new ArgumentException("Must have an output to get the target host blob store schema.");
		}
		if (!TargetHostBlobStoreSchemaOverride.HasValue)
		{
			return m_cobaltOutput.BlobStoreSchema;
		}
		return TargetHostBlobStoreSchemaOverride.Value;
	}

	private CobaltStreamRevokableContainer CreateCobaltStreamContainer(SPFileStreamStore spfs)
	{
		CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(new CobaltStream(new SPFileStreamHostBlobStore(spfs), UserAgent));
		m_disposalEscrow.Add(cobaltStreamRevokableContainer);
		return cobaltStreamRevokableContainer;
	}

	private CobaltStreamRevokableContainer CreateCobaltStreamContainer(CobaltStream cs)
	{
		CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(cs);
		m_disposalEscrow.Add(cobaltStreamRevokableContainer);
		return cobaltStreamRevokableContainer;
	}

	private CobaltStreamRevokableContainer CreateCobaltStreamContainer(SPFileStreamStore spfs, ILockBytes ilb, bool copyOnFirstWrite, bool disposeIlb)
	{
		CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(new CobaltStream(new SPFileStreamHostBlobStore(spfs), ilb, copyOnFirstWrite, disposeIlb, UserAgent));
		m_disposalEscrow.Add(cobaltStreamRevokableContainer);
		return cobaltStreamRevokableContainer;
	}

	private CobaltStreamRevokableContainer CreateEmptyCobaltStreamContainer(long cbLengthHint)
	{
		CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(new CobaltStream(new SPFileStreamHostBlobStore(new SPFileStreamStore(m_initedFromNativeCode, m_databaseId)), IntegrationUtils.CreateEmptyLockBytes(cbLengthHint), copyOnFirstWrite: false, disposeIlb: true, UserAgent));
		m_disposalEscrow.Add(cobaltStreamRevokableContainer);
		return cobaltStreamRevokableContainer;
	}

	public void Close()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (m_disposalEscrow != null)
		{
			m_disposalEscrow.Dispose();
		}
		m_disposalEscrow = null;
		if (m_scope != null)
		{
			m_scope.Dispose();
		}
		m_scope = null;
	}
}
