using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using AbsBlobStore;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A81 RID: 6785
	internal class SPBackgroundAbsFileFiller : SPBackgroundFileFiller
	{
		// Token: 0x06010F6B RID: 69483 RVA: 0x00692348 File Offset: 0x00690548
		private static void FillStreamBuffer(SPCoordinatedStreamBuffer streamBuffer, string partitionId, byte[] absInfo, Guid absId, long length, SPDiagnosticsState diagState, string absLocatorId)
		{
			if (absInfo == null)
			{
				ULS.SendTraceTag(17617408U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We have AbsId set in DB, but no AbsInfo");
				throw new ArgumentNullException("absInfo", "We have AbsId set in DB, but no AbsInfo");
			}
			using (new SPAsyncThreadDiagnosticsContext(diagState))
			{
				SecurityContext.RunAsProcess(delegate
				{
					BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
					if (currentContentAbsStore == null)
					{
						ULS.SendTraceTag(4846420U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We have ABSId set in DB, but no ABSstore to read it.");
						throw new InvalidOperationException("We have ABSId set in DB, but no ABSstore to read it.");
					}
					RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), diagState.CorrelationId);
					AbsBlobInfo absBlobInfo;
					if (currentContentAbsStore.IsLocatorInStore(absLocatorId))
					{
						absBlobInfo = AbsBlobInfo.ForGet(absId.ToString(), new MemoryStream(absInfo), new SPBackgroundAbsFileFiller.WriteOnlyStreamFromCoordinatedStreamBuffer(streamBuffer, length), absLocatorId, null);
					}
					else
					{
						Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(partitionId, absLocatorId);
						absBlobInfo = AbsBlobInfo.ForGet(absId.ToString(), new MemoryStream(absInfo), new SPBackgroundAbsFileFiller.WriteOnlyStreamFromCoordinatedStreamBuffer(streamBuffer, length), absLocatorId, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
					}
					currentContentAbsStore.GetBlobs(partitionId, absBlobInfo, requestInfo);
					if (absBlobInfo.Result.ErrorCode != ErrorCodes.Nil)
					{
						if (absBlobInfo.Result.ErrorCode == ErrorCodes.BlobNotFound)
						{
							ULS.PerfmonIncrement(PCID.ABSBlobNotFound, 1L);
						}
						throw new SPException(string.Format("Failed to get blob : {0}", absBlobInfo.Result.ErrorCode), absBlobInfo.Result.Exception);
					}
				});
			}
		}

		// Token: 0x06010F6C RID: 69484 RVA: 0x00692400 File Offset: 0x00690600
		internal SPBackgroundAbsFileFiller(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, Guid guidSiteId, int pageSize, int cbContent, SPCoordinatedStreamBuffer csb, Guid absid, byte[] absInfo, Guid guidDocId, long bsn, string absLoctorId)
			: base(string.Format(CultureInfo.InvariantCulture, "SPBackgroundAbsFileFiller(AbsId={0})", new object[] { Utils.GetShortIdForLog(absid.ToString()) }), parentScope, fillerMgr, diagState, pageSize, csb)
		{
			this.m_SiteId = guidSiteId;
			this.m_DocId = guidDocId;
			this.m_bsn = bsn;
			this.m_AbsInfo = absInfo;
			this.m_AbsId = absid;
			this.m_cbContent = cbContent;
			this.m_AbsLocatorId = absLoctorId;
		}

		// Token: 0x06010F6D RID: 69485 RVA: 0x006924A8 File Offset: 0x006906A8
		private void OnReadComplete(IAsyncResult result)
		{
			using (base.SetDiagnosticsInThread())
			{
				try
				{
					SPBackgroundAbsFileFiller.AsyncFillStreamBuffer asyncDelegate = (SPBackgroundAbsFileFiller.AsyncFillStreamBuffer)result.AsyncState;
					SecurityContext.RunAsProcess(delegate
					{
						asyncDelegate.EndInvoke(result);
					});
					ULS.PerfmonIncrement(PCID.ABSBlobReadSuccess, 1L);
					base.DoNextOperation();
				}
				catch (Exception ex)
				{
					ULS.PerfmonIncrement(PCID.ABSBlobReadFailures, 1L);
					base.RecordException(ex);
				}
			}
		}

		// Token: 0x06010F6E RID: 69486 RVA: 0x006925B8 File Offset: 0x006907B8
		protected override void StartNextFill(SPInterval iNext)
		{
			using (base.SetDiagnosticsInThread())
			{
				if (iNext.Count != (long)this.m_cbContent)
				{
					ULS.SendTraceTag(4846421U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from Azure Blob ,but it seems that we only read {1}.", new object[] { this.m_cbContent, iNext.Count });
					throw new InvalidOperationException("Incomplete Read from Azure blob");
				}
				SecurityContext.RunAsProcess(delegate
				{
					SPBackgroundAbsFileFiller.AsyncFillStreamBuffer asyncFillStreamBuffer = new SPBackgroundAbsFileFiller.AsyncFillStreamBuffer(SPBackgroundAbsFileFiller.FillStreamBuffer);
					AsyncCallback asyncCallback = new AsyncCallback(this.OnReadComplete);
					asyncFillStreamBuffer.BeginInvoke(base.StreamBuffer, this.m_SiteId.ToString(), this.m_AbsInfo, this.m_AbsId, (long)this.m_cbContent, base.DiagnosticsState, this.m_AbsLocatorId, asyncCallback, asyncFillStreamBuffer);
				});
			}
		}

		// Token: 0x06010F6F RID: 69487 RVA: 0x00692654 File Offset: 0x00690854
		protected override void RecordAdditionalInformationForException(Exception e)
		{
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (!SPKillSwitch.IsActivated(new Guid("0c858905-9d20-4e26-856c-6a157d025358"), "3/1/2017", "Add Database Name to logging"))
				{
					SPContentDatabase spdatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(this.m_SiteId);
					dictionary.Add("databasename", (spdatabaseFromSiteId == null) ? "Unknown" : spdatabaseFromSiteId.Name);
				}
				dictionary.Add("siteId", this.m_SiteId);
				dictionary.Add("docId", this.m_DocId);
				dictionary.Add("bsn", this.m_bsn);
				dictionary.Add("absId", this.m_AbsId.ToString().Substring(0, 6));
				dictionary.Add("ExceptionType", e.GetType().FullName);
				dictionary.Add("ExceptionMessage", e.Message);
				string text = string.Empty;
				string text2 = string.Empty;
				if (e.InnerException != null)
				{
					text = e.InnerException.GetType().FullName;
					text2 = e.InnerException.Message;
				}
				dictionary.Add("InnerExceptionType", text);
				dictionary.Add("InnerExceptionMessage", text2);
				SPReliabilityMonitorBase.WriteFailureTag(7946511U, "FailedAbsReadBlob", null, Guid.Empty, SPLogType.Diagnostic, dictionary, null, null, null, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7946512U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", new object[] { ex });
			}
		}

		// Token: 0x0400AE16 RID: 44566
		private byte[] m_AbsInfo;

		// Token: 0x0400AE17 RID: 44567
		private Guid m_AbsId;

		// Token: 0x0400AE18 RID: 44568
		private Guid m_SiteId;

		// Token: 0x0400AE19 RID: 44569
		private Guid m_DocId;

		// Token: 0x0400AE1A RID: 44570
		private long m_bsn;

		// Token: 0x0400AE1B RID: 44571
		private int m_cbContent;

		// Token: 0x0400AE1C RID: 44572
		private string m_AbsLocatorId;

		// Token: 0x02001A82 RID: 6786
		private class WriteOnlyStreamFromCoordinatedStreamBuffer : Stream
		{
			// Token: 0x06010F71 RID: 69489 RVA: 0x006927E8 File Offset: 0x006909E8
			public WriteOnlyStreamFromCoordinatedStreamBuffer(SPCoordinatedStreamBuffer streamBuffer, long length)
			{
				this._streamBuffer = streamBuffer;
				this._length = length;
			}

			// Token: 0x06010F72 RID: 69490 RVA: 0x006927FE File Offset: 0x006909FE
			public override void Flush()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06010F73 RID: 69491 RVA: 0x00692808 File Offset: 0x00690A08
			public override long Seek(long offset, SeekOrigin origin)
			{
				long num;
				switch (origin)
				{
				case SeekOrigin.Begin:
					num = offset;
					break;
				case SeekOrigin.Current:
					num = this.Position + offset;
					break;
				case SeekOrigin.End:
					num = this.Length + offset;
					break;
				default:
					throw new ArgumentException(string.Format("Unknown seek origin {0}", origin));
				}
				if (num < 0L)
				{
					throw new InvalidOperationException("Can't seek to a position that's less than 0.");
				}
				this.Position = num;
				return this.Position;
			}

			// Token: 0x06010F74 RID: 69492 RVA: 0x00692878 File Offset: 0x00690A78
			public override void SetLength(long value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06010F75 RID: 69493 RVA: 0x0069287F File Offset: 0x00690A7F
			public override int Read(byte[] buffer, int offset, int count)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06010F76 RID: 69494 RVA: 0x00692886 File Offset: 0x00690A86
			public override void Write(byte[] buffer, int offset, int count)
			{
				this._streamBuffer.FillAtOffsetFromByteArray(this.Position, buffer, count, offset);
				this.Position += (long)count;
			}

			// Token: 0x1700539C RID: 21404
			// (get) Token: 0x06010F77 RID: 69495 RVA: 0x006928AB File Offset: 0x00690AAB
			public override bool CanRead
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700539D RID: 21405
			// (get) Token: 0x06010F78 RID: 69496 RVA: 0x006928AE File Offset: 0x00690AAE
			public override bool CanSeek
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700539E RID: 21406
			// (get) Token: 0x06010F79 RID: 69497 RVA: 0x006928B1 File Offset: 0x00690AB1
			public override bool CanWrite
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700539F RID: 21407
			// (get) Token: 0x06010F7A RID: 69498 RVA: 0x006928B4 File Offset: 0x00690AB4
			public override long Length
			{
				get
				{
					return this._length;
				}
			}

			// Token: 0x170053A0 RID: 21408
			// (get) Token: 0x06010F7B RID: 69499 RVA: 0x006928BC File Offset: 0x00690ABC
			// (set) Token: 0x06010F7C RID: 69500 RVA: 0x006928C4 File Offset: 0x00690AC4
			public override long Position { get; set; }

			// Token: 0x0400AE1D RID: 44573
			private readonly long _length;

			// Token: 0x0400AE1E RID: 44574
			private SPCoordinatedStreamBuffer _streamBuffer;
		}

		// Token: 0x02001A83 RID: 6787
		// (Invoke) Token: 0x06010F7E RID: 69502
		private delegate void AsyncFillStreamBuffer(SPCoordinatedStreamBuffer streamBuffer, string partitionId, byte[] absInfo, Guid absId, long length, SPDiagnosticsState diagState, string absLocatorId);
	}
}
