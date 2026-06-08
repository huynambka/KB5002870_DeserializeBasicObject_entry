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

namespace Microsoft.SharePoint
{
	// Token: 0x0200146A RID: 5226
	internal class SPFileStreamManager : Microsoft.SharePoint.CoordinatedStreamBuffer.ISPFileStreamManager, ISPFileStreamReader, ISPFileStreamReaderInterop, ISPFileStreamWriter, ISPFileStreamWriterInterop, IDisposable, Microsoft.SharePoint.CoordinatedStreamBuffer.IClose
	{
		// Token: 0x1700405C RID: 16476
		// (get) Token: 0x0600D2F5 RID: 54005 RVA: 0x0053BCA1 File Offset: 0x00539EA1
		private CobaltStream m_input
		{
			get
			{
				if (this.m_inputContainer != null)
				{
					return this.m_inputContainer.CobaltStream;
				}
				return null;
			}
		}

		// Token: 0x1700405D RID: 16477
		// (get) Token: 0x0600D2F6 RID: 54006 RVA: 0x0053BCB8 File Offset: 0x00539EB8
		private CobaltStream m_output
		{
			get
			{
				if (this.m_outputContainer != null)
				{
					return this.m_outputContainer.CobaltStream;
				}
				return null;
			}
		}

		// Token: 0x1700405E RID: 16478
		// (get) Token: 0x0600D2F7 RID: 54007 RVA: 0x0053BCCF File Offset: 0x00539ECF
		public SPMonitoredScope ScopeForInput
		{
			get
			{
				if (this.m_input == null)
				{
					return null;
				}
				return this.m_input.Scope;
			}
		}

		// Token: 0x1700405F RID: 16479
		// (get) Token: 0x0600D2F8 RID: 54008 RVA: 0x0053BCE6 File Offset: 0x00539EE6
		// (set) Token: 0x0600D2F9 RID: 54009 RVA: 0x0053BCEE File Offset: 0x00539EEE
		private SqlSession SqlSession { get; set; }

		// Token: 0x17004060 RID: 16480
		// (get) Token: 0x0600D2FA RID: 54010 RVA: 0x0053BCF7 File Offset: 0x00539EF7
		public long OutputLength
		{
			get
			{
				if (this.m_output != null)
				{
					return this.m_output.Length;
				}
				return -1L;
			}
		}

		// Token: 0x0600D2FB RID: 54011 RVA: 0x0053BD0F File Offset: 0x00539F0F
		public long GetOutputLength()
		{
			return this.OutputLength;
		}

		// Token: 0x17004061 RID: 16481
		// (get) Token: 0x0600D2FC RID: 54012 RVA: 0x0053BD17 File Offset: 0x00539F17
		internal bool InitedFromNativeCode
		{
			get
			{
				return this.m_initedFromNativeCode;
			}
		}

		// Token: 0x17004062 RID: 16482
		// (get) Token: 0x0600D2FD RID: 54013 RVA: 0x0053BD20 File Offset: 0x00539F20
		internal string UserAgent
		{
			get
			{
				if (this.m_userAgent == null)
				{
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null)
					{
						this.m_userAgent = httpContext.Request.UserAgent;
					}
				}
				if (this.m_userAgent == null)
				{
					ULS.SendTraceTag(3453980U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.VerboseEx, "UserAgent not available, file operations may not be optimized.");
				}
				return this.m_userAgent;
			}
		}

		// Token: 0x17004063 RID: 16483
		// (get) Token: 0x0600D2FE RID: 54014 RVA: 0x0053BD76 File Offset: 0x00539F76
		// (set) Token: 0x0600D2FF RID: 54015 RVA: 0x0053BD7E File Offset: 0x00539F7E
		private HostBlobStoreSchema? TargetHostBlobStoreSchemaOverride { get; set; }

		// Token: 0x0600D300 RID: 54016 RVA: 0x0053BD88 File Offset: 0x00539F88
		public SPFileStreamManager(byte partition, Guid databaseId, RoundtripClientScenario? roundtripScenario = null)
			: this(partition, false, null, databaseId, roundtripScenario)
		{
		}

		// Token: 0x0600D301 RID: 54017 RVA: 0x0053BDA8 File Offset: 0x00539FA8
		public SPFileStreamManager(byte partition, bool initedFromNativeCode, HostBlobStoreSchema? targetHostBlobStoreSchemaOverride, Guid databaseId, RoundtripClientScenario? roundtripScenario = null)
		{
			this.m_databaseId = databaseId;
			this.m_partition = partition;
			this.m_initedFromNativeCode = initedFromNativeCode;
			this.TargetHostBlobStoreSchemaOverride = targetHostBlobStoreSchemaOverride;
			this.m_scope = (initedFromNativeCode ? new SPFileUsageMonitoredScope("SPFileStreamManager_From_Native") : null);
			if (!initedFromNativeCode)
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					this.m_userAgent = httpContext.Request.UserAgent;
				}
			}
			this.m_roundtripScenario = roundtripScenario;
		}

		// Token: 0x0600D302 RID: 54018 RVA: 0x0053BE23 File Offset: 0x0053A023
		public void SetUserAgent(string userAgent)
		{
			this.m_userAgent = userAgent;
		}

		// Token: 0x0600D303 RID: 54019 RVA: 0x0053BE2C File Offset: 0x0053A02C
		public SPFileStreamStore CreateStoreForDoc(SPFile file, SPFileLevel? levelOverride = null)
		{
			return this.CreateStoreForFileStreamStoreHost(new SPFileAsFileStreamStoreDataSource(file, levelOverride));
		}

		// Token: 0x0600D304 RID: 54020 RVA: 0x0053BE3C File Offset: 0x0053A03C
		public SPFileStreamStore CreateStoreForDocVersion(SPFileVersion file)
		{
			SPWeb spweb = ((file.Web != null) ? file.Web : file.File.Web);
			return new SPFileStreamStore(spweb.Site.ContentDatabase.Id, spweb.Site.ID, file.File.ParentId, file.File.UniqueId, file.File.ServerRelativeUrl, SPUtility.GetUrlLeafExtension(file.File.ServerRelativeUrl), file.Length, this.m_partition, file.ID, file.Level, null, true, (long)file.BlobSequenceNumber, -1L, file.StreamSchema, spweb.RbsCollectionId, new int?(spweb.CurrentUser.ID), SPBasePermissions.ViewListItems | SPBasePermissions.Open, spweb.Site.SqlSession, this.m_initedFromNativeCode, spweb.Site.IsSiteKeyEnabled);
		}

		// Token: 0x0600D305 RID: 54021 RVA: 0x0053BF1E File Offset: 0x0053A11E
		internal SPFileStreamStore CreateStoreForFileStreamStoreHost(ISPFileStreamStoreDataSource storeHost)
		{
			return new SPFileStreamStore(this.m_partition, storeHost, this.m_initedFromNativeCode);
		}

		// Token: 0x0600D306 RID: 54022 RVA: 0x0053BF32 File Offset: 0x0053A132
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetStreamDataForRead()
		{
			return this.m_input;
		}

		// Token: 0x0600D307 RID: 54023 RVA: 0x0053BF3A File Offset: 0x0053A13A
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetInputStream()
		{
			return this.m_input;
		}

		// Token: 0x0600D308 RID: 54024 RVA: 0x0053BF44 File Offset: 0x0053A144
		public unsafe void SetInputLockBytes(bool copy, byte* pbData, int cbData)
		{
			SPCoordinatedStreamBuffer spcoordinatedStreamBuffer;
			if (copy)
			{
				spcoordinatedStreamBuffer = SPCoordinatedStreamBufferFactory.CreateEmptyRaw((long)cbData);
				spcoordinatedStreamBuffer.FillAtOffsetFromIntPtr(0L, pbData, (uint)cbData);
				spcoordinatedStreamBuffer.SetFullFileFilled();
			}
			else
			{
				spcoordinatedStreamBuffer = new SPCoordinatedStreamBufferOnNativeMemory(pbData, cbData);
				spcoordinatedStreamBuffer.SetFullFileFilled();
			}
			this.m_inputContainer = this.CreateCobaltStreamContainer(new SPFileStreamStore(this.m_initedFromNativeCode, this.m_databaseId), spcoordinatedStreamBuffer.GetLockBytes(), false, true);
		}

		// Token: 0x0600D309 RID: 54025 RVA: 0x0053BFA4 File Offset: 0x0053A1A4
		public void SetInputLockBytesForRead(ref SPFileInfo fileInfo, SqlSession session, PrefetchResult prefetchResult, IEnumerable<SeedBlob> seedBlobs)
		{
			if (!SPKillSwitch.IsActivated(SPFileStreamManager.LogTargetFileKillSwitch, "6/2/2017", "LogTargetFileKillSwitch"))
			{
				SPInstrumentationScopeShared.LogTargetFile(ref fileInfo);
			}
			if (this.m_input != null)
			{
				this.m_input.Close();
			}
			SPFileStreamStore spfileStreamStore = new SPFileStreamStore(ref fileInfo, this.m_partition, session, this.m_initedFromNativeCode);
			spfileStreamStore.Log("SetInputLockBytesForRead");
			this.m_inputContainer = this.CreateCobaltStreamContainer(spfileStreamStore, IntegrationUtils.CreateEmptyLockBytes(0L, null), false, true);
			this.m_input.ConfigureSeedingBlobs(prefetchResult);
			foreach (SeedBlob seedBlob in seedBlobs)
			{
				this.m_input.AddBlobToPreseedingList(this.m_partition, new SPHostBlob(seedBlob.Bsn, seedBlob.HostBlobId, seedBlob.Data, seedBlob.Type, null));
			}
		}

		// Token: 0x0600D30A RID: 54026 RVA: 0x0053C090 File Offset: 0x0053A290
		internal void SetInputCobaltStream(CobaltStream cs)
		{
			if (this.m_input != null)
			{
				this.m_input.Close();
			}
			this.m_inputContainer = this.CreateCobaltStreamContainer(cs);
		}

		// Token: 0x0600D30B RID: 54027 RVA: 0x0053C0B2 File Offset: 0x0053A2B2
		public void RevokeInputOwnership()
		{
			this.m_inputContainer.RevokeOwnership();
		}

		// Token: 0x0600D30C RID: 54028 RVA: 0x0053C0BF File Offset: 0x0053A2BF
		public void InitializeAndClearOutputStream(long cbContentHint)
		{
			if (this.m_output != null)
			{
				this.m_output.Close();
			}
			this.m_outputContainer = this.CreateEmptyCobaltStreamContainer(cbContentHint);
		}

		// Token: 0x0600D30D RID: 54029 RVA: 0x0053C0E1 File Offset: 0x0053A2E1
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes GetOutputStream()
		{
			return this.m_output;
		}

		// Token: 0x0600D30E RID: 54030 RVA: 0x0053C0E9 File Offset: 0x0053A2E9
		public Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes SetOutputLockBytes(Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes ilbIn)
		{
			if (this.m_output != null)
			{
				this.m_output.Close();
			}
			this.m_outputContainer = this.CreateCobaltStreamContainer(new SPFileStreamStore(this.m_initedFromNativeCode, this.m_databaseId), ilbIn, true, false);
			return this.m_output;
		}

		// Token: 0x0600D30F RID: 54031 RVA: 0x0053C124 File Offset: 0x0053A324
		internal void SetOutputCobaltStream(CobaltStream cs)
		{
			if (this.m_output != null)
			{
				this.m_output.Close();
			}
			this.m_outputContainer = this.CreateCobaltStreamContainer(cs);
		}

		// Token: 0x0600D310 RID: 54032 RVA: 0x0053C146 File Offset: 0x0053A346
		public void TransferOutputToInput()
		{
			this.m_inputContainer = this.m_outputContainer;
			this.m_outputContainer = null;
		}

		// Token: 0x0600D311 RID: 54033 RVA: 0x0053C15B File Offset: 0x0053A35B
		internal SPFileStreamStore GetStoreFromInputLockBytes()
		{
			if (!(this.m_input.GetSPHostBlobStore() is SPFileStreamHostBlobStore))
			{
				return null;
			}
			return (this.m_input.GetSPHostBlobStore() as SPFileStreamHostBlobStore).FileStreamStore;
		}

		// Token: 0x0600D312 RID: 54034 RVA: 0x0053C186 File Offset: 0x0053A386
		public void StartCoherencyCheckOnInput()
		{
			if (this.m_input != null && !this.m_input.SetExtendedCoherencyCheck)
			{
				this.m_input.StartExtendedCoherencyMode();
			}
		}

		// Token: 0x0600D313 RID: 54035 RVA: 0x0053C1A8 File Offset: 0x0053A3A8
		public void StartCoherencyCheckOnInputWithBitsFixUp(bool persistBITSInfo, Guid parentDocId, StorePath serverRelUrl, Guid BITSSessionId, string oldETag, string newETag, bool decrypted, bool emitV2, out string BITSInfo, out string writeValidationToken)
		{
			BITSInfo = null;
			writeValidationToken = null;
			this.m_hashBufStartCoherencyCheck = null;
			this.StartCoherencyCheckOnInput();
			if (this.m_input != null)
			{
				long num;
				this.GenerateHash(out this.m_hashBufStartCoherencyCheck, out num, true, null);
				if (this.m_hashBufStartCoherencyCheck != null)
				{
					byte[] hashFromStreamHash = SPFile.GetHashFromStreamHash(this.m_hashBufStartCoherencyCheck);
					writeValidationToken = Convert.ToBase64String(hashFromStreamHash);
				}
				if (persistBITSInfo)
				{
					BITSInfo = new SPFileBITSStreamInfo(parentDocId, SPResourcePath.FromDecodedUrl(Path.GetFileName(serverRelUrl.strPath)), BITSSessionId, oldETag, newETag, this.m_hashBufStartCoherencyCheck, num, decrypted)
					{
						EmitV2 = emitV2
					}.ToString();
				}
			}
		}

		// Token: 0x0600D314 RID: 54036 RVA: 0x0053C23A File Offset: 0x0053A43A
		public void BindSqlCommand(SqlCommand cmd, SqlSession session)
		{
			if (cmd != null)
			{
				this.m_sqlCommand = cmd;
			}
			if (session != null)
			{
				this.SqlSession = session;
			}
		}

		// Token: 0x0600D315 RID: 54037 RVA: 0x0053C250 File Offset: 0x0053A450
		public void BindDataChunk(bool bindFullStream, int streamOrd, long offset, int dataParamOrd, out int bytesRead)
		{
			bytesRead = 0;
			try
			{
				SqlParameter sqlParameter = this.m_sqlCommand.Parameters[dataParamOrd];
				SqlParameter sqlParameter2 = this.m_sqlCommand.Parameters[dataParamOrd + 1];
				SqlParameter sqlParameter3 = this.m_sqlCommand.Parameters[dataParamOrd + 2];
				HostBlobStore.Blob blob = this.m_cobaltOutput.NewBlobs[streamOrd];
				if (bindFullStream && offset == 0L)
				{
					Stream stream = new StreamFromBytes(blob.Data, default(PositiveInt), false);
					this.m_disposalEscrow.Add(stream);
					bytesRead = (int)stream.Length;
					sqlParameter.Value = stream;
					sqlParameter.Size = ((stream.Length < 8000L) ? ((int)stream.Length) : (-1));
					sqlParameter3.Value = 0;
					sqlParameter2.Value = (long)bytesRead;
				}
				else
				{
					byte[] array = new byte[64320];
					bytesRead = blob.Data.ReadIfPossible(offset, array, 0, array.Length);
					Array.Resize<byte>(ref array, bytesRead);
					sqlParameter.Value = array;
					sqlParameter.Size = -1;
					sqlParameter3.Value = offset;
					sqlParameter2.Value = (long)bytesRead;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(587996U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in BindDataChunk: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x0600D316 RID: 54038 RVA: 0x0053C3CC File Offset: 0x0053A5CC
		public void GenerateStreamHashFromInput(IntPtr pbStreamHash, out int cbStreamHash)
		{
			bool flag;
			this.GenerateStreamHash(this.m_inputContainer, pbStreamHash, out cbStreamHash, out flag);
		}

		// Token: 0x0600D317 RID: 54039 RVA: 0x0053C3EC File Offset: 0x0053A5EC
		private void GenerateStreamHash(CobaltStreamRevokableContainer inputContainer, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
		{
			bHashIsSame = false;
			byte[] array;
			long num;
			this.GenerateHash(out array, out num, false, inputContainer);
			if (array == null)
			{
				cbStreamHash = -1;
				return;
			}
			cbStreamHash = array.Length;
			bHashIsSame = this.m_hashBufStartCoherencyCheck != null && this.m_hashBufStartCoherencyCheck.SequenceEqual<byte>(array);
			Marshal.Copy(array, 0, pbStreamHash, cbStreamHash);
		}

		// Token: 0x0600D318 RID: 54040 RVA: 0x0053C43C File Offset: 0x0053A63C
		private void GenerateHash(out byte[] hash, out long streamLength, bool getStreamLength, CobaltStreamRevokableContainer inputContainer)
		{
			byte[] array = null;
			streamLength = (getStreamLength ? this.m_input.GetStream().Length : 0L);
			this.GenerateXorHash(inputContainer ?? this.m_inputContainer, out array);
			if (array == null)
			{
				hash = null;
				return;
			}
			if (array.Length > 1024)
			{
				throw new InternalBufferOverflowException();
			}
			hash = array;
		}

		// Token: 0x0600D319 RID: 54041 RVA: 0x0053C494 File Offset: 0x0053A694
		private void GenerateXorHash(CobaltStreamRevokableContainer inputContainer, out byte[] xorHash)
		{
			xorHash = null;
			using (ComponentTracer.Create(ComponentId.FsmGenerateXorHash, global::Cobalt.Log.Level.Verbose, "GenerateXorHash", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5306))
			{
				using (SPMonitoredScopeFactory.Create(5837651U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileStreamManager.GenerateXorHash", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter(0),
					new SPSqlQueryCounter(0),
					new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
					new SPCPUCycleCounter(),
					new SPExecutionTimeCounter(500U)
				}))
				{
					try
					{
						bool flag = false;
						byte[] array = null;
						if (inputContainer != null)
						{
							array = inputContainer.CobaltStream.GetFileHash(out flag, DataHashComputeOption.ComputeUnhashedNodes);
						}
						if (!flag || array == null)
						{
							ULS.SendTraceTag(6066590U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed to forcably compute file hash");
						}
						else
						{
							xorHash = new byte[array.Length + 1];
							xorHash[0] = 2;
							Buffer.BlockCopy(array, 0, xorHash, 1, array.Length);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6066591U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in GenerateXorHash: {0}", new object[] { ex });
					}
				}
			}
		}

		// Token: 0x0600D31A RID: 54042 RVA: 0x0053C5DC File Offset: 0x0053A7DC
		public void GetStreamInfo(ref SPFileInfo fileInfo, IntPtr pbExternalId, int streamOrd, out long newBSN, out byte newType, out long newSize, out bool isRbs, out int cbExternalId, out Guid absId, IntPtr pbAbsInfo, out int cbAbsInfo, out bool isInAzure, out string absLocatorId)
		{
			using (ComponentTracer.Create(ComponentId.FsmGetStreamInfo, global::Cobalt.Log.Level.Verbose, "GetStreamInfo", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5368))
			{
				using (new SPMonitoredScope("SPFileStreamManager.GetStreamInfo", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter(0),
					new SPSqlQueryCounter(0),
					new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
					new SPCPUCycleCounter(),
					new SPExecutionTimeCounter(500U)
				}))
				{
					bool flag = false;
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
						HostBlobStore.Blob blob = this.m_cobaltOutput.NewBlobs[streamOrd];
						newBSN = (long)blob.Bsn;
						newType = (byte)IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, this.GetTargetHostBlobStoreSchema());
						newSize = blob.Data.Length;
						AbsBlobInfo absBlobInfo;
						if (this.m_cobaltOutput.BlobsWrittenToAzure != null && this.m_cobaltOutput.BlobsWrittenToAzure.TryGetValue(blob.HostBlobId, out absBlobInfo))
						{
							isInAzure = true;
							absId = new Guid(absBlobInfo.AbsId);
							byte[] absInfoBytes = absBlobInfo.AbsInfoBytes;
							Marshal.Copy(absInfoBytes, 0, pbAbsInfo, absInfoBytes.Length);
							cbAbsInfo = absInfoBytes.Length;
							absLocatorId = absBlobInfo.AbsLocatorId;
							ResourceMonitor.AddAbsBlobWrites(1UL);
						}
						else
						{
							using (Stream stream = new StreamFromBytes(blob.Data, default(PositiveInt), false))
							{
								byte[] array = null;
								SPCoordinatedStreamBufferFactory.WriteRemote(new SPRbsCollectionId(fileInfo.rbsCollectionId), fileInfo.databaseId, stream, ContentStorage.AutoDetect, out flag, out array);
								if (flag)
								{
									isRbs = true;
									cbExternalId = array.Length;
									Marshal.Copy(array, 0, pbExternalId, array.Length);
								}
								else
								{
									isRbs = false;
									cbExternalId = -1;
									ResourceMonitor.AddSqlBlobWrites(1UL);
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(587997U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in GetStreamInfo: {0}", new object[] { ex });
						throw;
					}
				}
			}
		}

		// Token: 0x0600D31B RID: 54043 RVA: 0x0053C850 File Offset: 0x0053AA50
		public void ComputeStreamsToWrite(long putDocOpt, Guid databaseId, ref SPFileInfo fileInfo, out byte newStreamSchema, out long bsnBump, out int newNumStreams, out long totalStreamLength, out bool doFullStreamBind, IntPtr pbStreamHash, out int cbStreamHash, out bool bHashIsSame)
		{
			try
			{
				SPFarm spfarm = SPFarm.Local;
				bHashIsSame = false;
				SPContentDatabase spcontentDatabase = ((spfarm != null) ? ((SPContentDatabase)spfarm.GetObject(databaseId)) : null);
				using (ComponentTracer.Create(ComponentId.FsmComputeStreamsToWrite, global::Cobalt.Log.Level.Verbose, "ComputeStreamsToWrite", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5473))
				{
					using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPFileStreamManager.ComputeStreamsToWrite", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
					{
						new SPRequestUsageCounter(0),
						new SPSqlQueryCounter(),
						new SPMemoryCounter((long)SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile),
						new SPCPUCycleCounter(),
						new SPExecutionTimeCounter(500U)
					}))
					{
						using (ResourceMonitor resourceMonitor = ResourceMonitor.Create(false))
						{
							totalStreamLength = this.m_input.Length;
							if (this.m_input.SetExtendedCoherencyCheck)
							{
								this.m_input.FinishExtendedCoherencyMode();
							}
							if (this.m_input.GetSPHostBlobStore() == null)
							{
								this.m_input.ConfigureReadOnlyeContentPartitionHostBlobStore(fileInfo, this.m_initedFromNativeCode);
							}
							SPFileStreamStore spfileStreamStore = new SPFileStreamStore(ref fileInfo, this.m_partition, this.SqlSession, this.m_initedFromNativeCode);
							CobaltStreamRevokableContainer cobaltStreamRevokableContainer;
							if (IntegrationUtils.AreHostBlobStoresEqual(this.m_input.GetSPHostBlobStore(), new SPFileStreamHostBlobStore(spfileStreamStore, null)))
							{
								cobaltStreamRevokableContainer = this.m_inputContainer;
							}
							else
							{
								cobaltStreamRevokableContainer = this.CreateCobaltStreamContainer(spfileStreamStore, this.m_input, false, false);
							}
							CobaltFilePartition.Schema sourceFileSchema = cobaltStreamRevokableContainer.CobaltStream.GetSPHostBlobStore().SourceFileSchema;
							using (new LogScope(ComponentId.SharePoint, global::Cobalt.Log.Level.Verbose, "Committing CobaltFilePartition"))
							{
								this.m_cobaltOutput = cobaltStreamRevokableContainer.CobaltStream.PullCommitChanges((ulong)(spfileStreamStore.FileExists ? spfileStreamStore.CurrentStoreBSN : 0L));
							}
							if (pbStreamHash != IntPtr.Zero)
							{
								this.GenerateStreamHash(cobaltStreamRevokableContainer, pbStreamHash, out cbStreamHash, out bHashIsSame);
							}
							else
							{
								cbStreamHash = -1;
							}
							try
							{
								CobaltFileMetrics cobaltFileMetrics = cobaltStreamRevokableContainer.CobaltStream.Metrics as CobaltFileMetrics;
								ShreddedSchemaMetrics shreddedSchemaMetrics = ((cobaltFileMetrics != null) ? cobaltFileMetrics.ShreddedCobaltSchema : null);
								GenericFdaShreddingMetrics genericFdaShreddingMetrics = ((shreddedSchemaMetrics != null) ? shreddedSchemaMetrics.GenericFda : null);
								if (this.InitedFromNativeCode)
								{
									uint num = 0U;
									SPSqlQueryCounter monitor = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
									if (monitor != null)
									{
										foreach (SqlQueryData sqlQueryData in monitor.SqlQueries)
										{
											num += (uint)sqlQueryData.NumLogicalReads;
										}
									}
									CellRequestConciseLoggingMetrics cellRequestConciseLoggingMetrics = new CellRequestConciseLoggingMetrics();
									ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
									resourceConsumptionMetrics.SetFromMonitor(resourceMonitor);
									if (genericFdaShreddingMetrics != null)
									{
										cellRequestConciseLoggingMetrics.OldFileSize = new long?((long)genericFdaShreddingMetrics.PreviousFileSize);
										cellRequestConciseLoggingMetrics.NewFileSize = new long?((long)genericFdaShreddingMetrics.NewFileSize);
									}
									string text = null;
									string text2 = null;
									SPContext spcontext = SPContext.Current;
									if (spcontext != null)
									{
										if (spcontext.Web != null && spcontext.Web.CurrentUser != null)
										{
											text = spcontext.Web.CurrentUser.LoginName;
										}
										if (spcontext.HttpRequestContext != null && spcontext.HttpRequestContext.Request != null)
										{
											text2 = spcontext.HttpRequestContext.Request.UserAgent;
										}
									}
									spfarm = SPFarm.Local;
									BuildNumber buildNumber;
									if (spfarm != null && spfarm.BuildVersion != null)
									{
										buildNumber = new BuildNumber(spfarm.BuildVersion.ToString());
									}
									else
									{
										buildNumber = new BuildNumber(SPVersion.FullBuildVersion);
									}
									UserAgentClient userAgentClient;
									if (string.IsNullOrEmpty(text2))
									{
										userAgentClient = UserAgentClient.Known.NotSpecified;
									}
									else
									{
										userAgentClient = UserAgentClient.Get(text2.Replace('/', ' '));
									}
									UserAgent userAgent = new UserAgent(userAgentClient, UserAgentPlatform.Known.NotSpecified, buildNumber);
									ConciseLogEntry conciseLogEntry = ConciseLogEntry.Create(fileInfo.serverRelUrl, (text != null) ? (text + " (NonCobaltOriginated)") : "NativeCodeOriginatedSave", "PutChanges", "**SINGLE ROUNDTRIP**", ConciseLogEntry.FileOperationType.FullFileUpload, "Success", FilePartitionId.Content, 0UL, null, cellRequestConciseLoggingMetrics, resourceConsumptionMetrics, (cobaltFileMetrics != null) ? cobaltFileMetrics.HostBlobStore : null, userAgent, new BuildNumber?(buildNumber), string.Format(CultureInfo.InvariantCulture, "[SiteId: {0}][DocId: {1}][Level: {2}]", new object[] { fileInfo.siteId, fileInfo.docId, fileInfo.level }));
									ULS.SendTraceTag(2402127U, ULSCat.msoulscat_Csi_General, ULSTraceLevel.Medium, UlsLogFormatter.GetMessage(conciseLogEntry));
								}
								if (cobaltFileMetrics != null && cobaltFileMetrics.HostBlobStore != null && this.m_scope != null)
								{
									this.m_scope.CollectData(this.InitedFromNativeCode ? "PUT_From_NonCobalt" : "PUT_From_Cobalt", spfileStreamStore, genericFdaShreddingMetrics, cobaltFileMetrics.HostBlobStore);
								}
								spfileStreamStore.Log("ComputeStreamsToWrite");
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1454080U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Trying to log non cobalt originated save failed: {0}", new object[] { ex });
							}
							SPFileStreamSchema spfileStreamSchema = IntegrationUtils.ConvertToSPSchema(this.m_cobaltOutput.FileSchema, this.m_cobaltOutput.CellSchema, this.GetTargetHostBlobStoreSchema());
							newStreamSchema = (byte)spfileStreamSchema;
							bsnBump = (long)(this.m_cobaltOutput.BsnLast - (ulong)spfileStreamStore.CurrentStoreBSN);
							if (bsnBump < 0L)
							{
								throw SPUtility.GetStandardArgumentException("bsnBump");
							}
							spfileStreamStore.UpdateProperties((long)this.m_cobaltOutput.BsnLast);
							newNumStreams = this.m_cobaltOutput.NewBlobs.Count;
							doFullStreamBind = false;
							if (spfarm != null && !spfarm.ServerDebugFlags.Contains(14) && spcontentDatabase != null && spcontentDatabase.IsSqlAzure)
							{
								doFullStreamBind = true;
							}
							if (spfarm != null)
							{
								ulong num2;
								if ((putDocOpt & 8589934592L) == 0L)
								{
									SPWebApplication webApplication = ((SPContentDatabase)spfarm.GetObject(spfileStreamStore.DatabaseId)).WebApplication;
									num2 = webApplication.GetMaxFileSizeForExtensionInBytes(spfileStreamStore.FileExtension);
								}
								else
								{
									num2 = 2146435072UL;
								}
								if (totalStreamLength > (long)num2)
								{
									throw new SPException(SPResource.GetString("FileTooLargeException", new object[0]), (int)SPWin32ErrorHelper.HresultFromWin32(24U));
								}
							}
						}
					}
				}
				string text3 = null;
				if (this.ShouldWriteToAzure(spfarm, databaseId, totalStreamLength, SPUtility.GetUrlLeafExtension(fileInfo.serverRelUrl), out text3))
				{
					bool flag = SPUtility.GetBoolFromVariantBool(fileInfo.siteHasSiteKeyEnabled);
					if (!SPKillSwitch.IsActivated(new Guid("b7313e1b-20f0-4a08-8683-6cbb21f1c0f5"), "6/18/2017", "SiteKey Enabled on Site"))
					{
						if ((spfarm == null || spcontentDatabase == null || !spcontentDatabase.SupportsNewSiteKeyNotification) && !flag)
						{
							flag = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(fileInfo.siteId);
						}
					}
					else
					{
						flag = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(fileInfo.siteId);
					}
					this.WriteToAzure(fileInfo.siteId, flag);
				}
				else if (text3 != null)
				{
					ULS.SendTraceTag(18093893U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "DirectWrite disabled: {0}", new object[] { text3 });
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(381135U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in ComputeStreamsToWrite: {0}", new object[] { ex2 });
				throw;
			}
		}

		// Token: 0x0600D31C RID: 54044 RVA: 0x0053CFA0 File Offset: 0x0053B1A0
		internal static bool ForceCheckSiteForSiteKeyEnabled(Guid siteId)
		{
			ULS.SendTraceTag(24776979U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "We are checking for sitekey against database");
			AbsHostServices instance = AbsHostServices.Instance;
			return instance != null && instance.IsSiteBYOKEnabled(siteId);
		}

		// Token: 0x0600D31D RID: 54045 RVA: 0x0053CFD8 File Offset: 0x0053B1D8
		public void SetStreams(int tvpParamAddBlobs, int tvpParamDelBlobs, int paramDelAllStreams, int tvpParamMoveBlobsFromContentAlloc)
		{
			using (ComponentTracer.Create(ComponentId.FsmSetStreams, global::Cobalt.Log.Level.Verbose, "SetStreams", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 5782))
			{
				using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(6422784U), ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "SPFileStreamManager.SetStreams", new ISPScopedPerformanceMonitor[]
				{
					new SPRequestUsageCounter(0),
					new SPSqlQueryCounter(0),
					new SPExecutionTimeCounter(500U)
				}))
				{
					try
					{
						if (this.m_cobaltOutput == null)
						{
							throw new InvalidOperationException("Attempting to call SetStream with NULL output.");
						}
						DataTable dataTable = (DataTable)this.m_sqlCommand.Parameters[tvpParamAddBlobs].Value;
						foreach (HostBlobStore.Blob blob in this.m_cobaltOutput.NewBlobs)
						{
							DataRowCollection rows = dataTable.Rows;
							object[] array = new object[6];
							array[2] = (long)blob.Bsn;
							array[3] = (long)blob.HostBlobId;
							array[4] = IntegrationUtils.ConvertBlobTagToSPFileStreamType(blob.Tag, this.GetTargetHostBlobStoreSchema());
							rows.Add(array);
						}
						SqlParameter sqlParameter = this.m_sqlCommand.Parameters[paramDelAllStreams];
						sqlParameter.Value = this.m_cobaltOutput.DeleteAllExistingState;
						DataTable dataTable2 = (DataTable)this.m_sqlCommand.Parameters[tvpParamDelBlobs].Value;
						foreach (ulong num in this.m_cobaltOutput.DeleteBlobs)
						{
							DataRowCollection rows2 = dataTable2.Rows;
							object[] array2 = new object[6];
							array2[3] = num;
							rows2.Add(array2);
						}
						if (tvpParamMoveBlobsFromContentAlloc != -1)
						{
							DataTable dataTable3 = (DataTable)this.m_sqlCommand.Parameters[tvpParamMoveBlobsFromContentAlloc].Value;
							foreach (ulong num2 in this.m_cobaltOutput.BlobsToMoveFromContentAlloc)
							{
								DataRowCollection rows3 = dataTable3.Rows;
								object[] array3 = new object[6];
								array3[3] = num2;
								rows3.Add(array3);
							}
						}
						this.m_cobaltOutput = null;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(381137U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Failed in SetStreams: {0}", new object[] { ex });
						throw;
					}
				}
			}
		}

		// Token: 0x0600D31E RID: 54046 RVA: 0x0053D2F4 File Offset: 0x0053B4F4
		public void BindFileInfoToInput(ref SPFileInfo fileInfo)
		{
			if (this.m_input != null)
			{
				this.m_input.Close();
			}
			SPFileStreamStore spfileStreamStore = new SPFileStreamStore(ref fileInfo, this.m_partition, this.SqlSession, this.m_initedFromNativeCode);
			this.m_inputContainer = this.CreateCobaltStreamContainer(spfileStreamStore);
		}

		// Token: 0x0600D31F RID: 54047 RVA: 0x0053D33C File Offset: 0x0053B53C
		private bool ShouldWriteToAzure(SPFarm farm, Guid databaseId, long fileLength, string fileExtension, out string disabledMessage)
		{
			disabledMessage = null;
			bool flag;
			try
			{
				if (!SPFileStreamStore.IsDirectWriteToAzureEnabled(farm, databaseId, new long?(fileLength), this.m_partition, fileExtension, out disabledMessage))
				{
					flag = false;
				}
				else if (SPFileStreamManager.IsBrowserRequest() && farm.ServerDebugFlags.Contains(6002))
				{
					disabledMessage = "DisableBrowserDirectWriteToAbs=On";
					flag = false;
				}
				else if (this.IsLowLatencyCobaltRequest())
				{
					disabledMessage = "LowLatencyCobaltRequest=True";
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6578910U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "ShouldWriteToAzure failed. {0}", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600D320 RID: 54048 RVA: 0x0053D3E0 File Offset: 0x0053B5E0
		private bool IsLowLatencyCobaltRequest()
		{
			if (this.m_roundtripScenario == null)
			{
				return false;
			}
			RoundtripClientScenario value = this.m_roundtripScenario.Value;
			if (value.RequestSourceProp == RoundtripClientScenario.RequestSource.AutoGenerated)
			{
				return false;
			}
			RoundtripClientScenario.Presence presenceProp = value.PresenceProp;
			return presenceProp == RoundtripClientScenario.Presence.OtherUsersClose;
		}

		// Token: 0x0600D321 RID: 54049 RVA: 0x0053D420 File Offset: 0x0053B620
		private static bool IsBrowserRequest()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return false;
			}
			HttpRequest request = httpContext.Request;
			return !SPUtility.IsNonBrowserRequest(request) && (SPUtility.IsBrowserRequest(request) || SPUtility.IsMobileBrowserRequest(request));
		}

		// Token: 0x0600D322 RID: 54050 RVA: 0x0053D4A4 File Offset: 0x0053B6A4
		private void WriteToAzure(Guid siteId, bool siteHasSiteKeyEnabled)
		{
			try
			{
				Dictionary<ulong, AbsBlobInfo> dictionary = this.m_cobaltOutput.NewBlobs.ToDictionary<HostBlobStore.Blob, ulong, AbsBlobInfo>((HostBlobStore.Blob blob) => blob.HostBlobId, (HostBlobStore.Blob blob) => AbsBlobInfo.ForWrite(new StreamFromBytes(blob.Data, default(PositiveInt), false)));
				SPFileStreamStore.WriteToAzure(siteId, dictionary.Values.ToList<AbsBlobInfo>(), siteHasSiteKeyEnabled);
				this.m_cobaltOutput.BlobsWrittenToAzure = new Dictionary<ulong, AbsBlobInfo>();
				foreach (KeyValuePair<ulong, AbsBlobInfo> keyValuePair in dictionary.Where<KeyValuePair<ulong, AbsBlobInfo>>((KeyValuePair<ulong, AbsBlobInfo> kvp) => kvp.Value.Result.ErrorCode == ErrorCodes.Nil))
				{
					this.m_cobaltOutput.BlobsWrittenToAzure.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6578911U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Failed to write content partition blobs to Azure. {0}", new object[] { ex });
			}
		}

		// Token: 0x0600D323 RID: 54051 RVA: 0x0053D5C8 File Offset: 0x0053B7C8
		private HostBlobStoreSchema GetTargetHostBlobStoreSchema()
		{
			if (this.m_cobaltOutput == null)
			{
				throw new ArgumentException("Must have an output to get the target host blob store schema.");
			}
			if (this.TargetHostBlobStoreSchemaOverride == null)
			{
				return this.m_cobaltOutput.BlobStoreSchema;
			}
			return this.TargetHostBlobStoreSchemaOverride.Value;
		}

		// Token: 0x0600D324 RID: 54052 RVA: 0x0053D614 File Offset: 0x0053B814
		private CobaltStreamRevokableContainer CreateCobaltStreamContainer(SPFileStreamStore spfs)
		{
			CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(new CobaltStream(new SPFileStreamHostBlobStore(spfs, null), this.UserAgent));
			this.m_disposalEscrow.Add(cobaltStreamRevokableContainer);
			return cobaltStreamRevokableContainer;
		}

		// Token: 0x0600D325 RID: 54053 RVA: 0x0053D648 File Offset: 0x0053B848
		private CobaltStreamRevokableContainer CreateCobaltStreamContainer(CobaltStream cs)
		{
			CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(cs);
			this.m_disposalEscrow.Add(cobaltStreamRevokableContainer);
			return cobaltStreamRevokableContainer;
		}

		// Token: 0x0600D326 RID: 54054 RVA: 0x0053D66C File Offset: 0x0053B86C
		private CobaltStreamRevokableContainer CreateCobaltStreamContainer(SPFileStreamStore spfs, Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes ilb, bool copyOnFirstWrite, bool disposeIlb)
		{
			CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(new CobaltStream(new SPFileStreamHostBlobStore(spfs, null), ilb, copyOnFirstWrite, disposeIlb, this.UserAgent));
			this.m_disposalEscrow.Add(cobaltStreamRevokableContainer);
			return cobaltStreamRevokableContainer;
		}

		// Token: 0x0600D327 RID: 54055 RVA: 0x0053D6A4 File Offset: 0x0053B8A4
		private CobaltStreamRevokableContainer CreateEmptyCobaltStreamContainer(long cbLengthHint)
		{
			CobaltStreamRevokableContainer cobaltStreamRevokableContainer = new CobaltStreamRevokableContainer(new CobaltStream(new SPFileStreamHostBlobStore(new SPFileStreamStore(this.m_initedFromNativeCode, this.m_databaseId), null), IntegrationUtils.CreateEmptyLockBytes(cbLengthHint, null), false, true, this.UserAgent));
			this.m_disposalEscrow.Add(cobaltStreamRevokableContainer);
			return cobaltStreamRevokableContainer;
		}

		// Token: 0x0600D328 RID: 54056 RVA: 0x0053D6EF File Offset: 0x0053B8EF
		public void Close()
		{
			this.Dispose();
		}

		// Token: 0x0600D329 RID: 54057 RVA: 0x0053D6F7 File Offset: 0x0053B8F7
		public void Dispose()
		{
			if (this.m_disposalEscrow != null)
			{
				this.m_disposalEscrow.Dispose();
			}
			this.m_disposalEscrow = null;
			if (this.m_scope != null)
			{
				this.m_scope.Dispose();
			}
			this.m_scope = null;
		}

		// Token: 0x040085F8 RID: 34296
		private CobaltStreamRevokableContainer m_inputContainer;

		// Token: 0x040085F9 RID: 34297
		private CobaltStreamRevokableContainer m_outputContainer;

		// Token: 0x040085FA RID: 34298
		private global::Cobalt.DisposalEscrow m_disposalEscrow = new global::Cobalt.DisposalEscrow("SP File Stream Manager");

		// Token: 0x040085FB RID: 34299
		private SPFileUsageMonitoredScope m_scope;

		// Token: 0x040085FC RID: 34300
		private CobaltOutput m_cobaltOutput;

		// Token: 0x040085FD RID: 34301
		private bool m_initedFromNativeCode;

		// Token: 0x040085FE RID: 34302
		private string m_userAgent;

		// Token: 0x040085FF RID: 34303
		private RoundtripClientScenario? m_roundtripScenario;

		// Token: 0x04008600 RID: 34304
		private Guid m_databaseId;

		// Token: 0x04008601 RID: 34305
		private byte m_partition;

		// Token: 0x04008602 RID: 34306
		private SqlCommand m_sqlCommand;

		// Token: 0x04008603 RID: 34307
		private byte[] m_hashBufStartCoherencyCheck;

		// Token: 0x04008604 RID: 34308
		private static readonly Guid LogTargetFileKillSwitch = new Guid("{165CC5B7-054B-410B-8D1B-B63E6FE7B3AA}");
	}
}
