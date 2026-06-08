using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using AbsBlobStore;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPBackgroundAbsFileFiller : SPBackgroundFileFiller
{
	private class WriteOnlyStreamFromCoordinatedStreamBuffer : Stream
	{
		private readonly long _length;

		private SPCoordinatedStreamBuffer _streamBuffer;

		public override bool CanRead => false;

		public override bool CanSeek => true;

		public override bool CanWrite => true;

		public override long Length => _length;

		public override long Position { get; set; }

		public WriteOnlyStreamFromCoordinatedStreamBuffer(SPCoordinatedStreamBuffer streamBuffer, long length)
		{
			_streamBuffer = streamBuffer;
			_length = length;
		}

		public override void Flush()
		{
			throw new NotImplementedException();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			long num = origin switch
			{
				SeekOrigin.Begin => offset, 
				SeekOrigin.Current => Position + offset, 
				SeekOrigin.End => Length + offset, 
				_ => throw new ArgumentException($"Unknown seek origin {origin}"), 
			};
			if (num < 0)
			{
				throw new InvalidOperationException("Can't seek to a position that's less than 0.");
			}
			Position = num;
			return Position;
		}

		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			_streamBuffer.FillAtOffsetFromByteArray(Position, buffer, count, offset);
			Position += count;
		}
	}

	private delegate void AsyncFillStreamBuffer(SPCoordinatedStreamBuffer streamBuffer, string partitionId, byte[] absInfo, Guid absId, long length, SPDiagnosticsState diagState, string absLocatorId);

	private byte[] m_AbsInfo;

	private Guid m_AbsId;

	private Guid m_SiteId;

	private Guid m_DocId;

	private long m_bsn;

	private int m_cbContent;

	private string m_AbsLocatorId;

	private static void FillStreamBuffer(SPCoordinatedStreamBuffer streamBuffer, string partitionId, byte[] absInfo, Guid absId, long length, SPDiagnosticsState diagState, string absLocatorId)
	{
		if (absInfo == null)
		{
			ULS.SendTraceTag(17617408u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We have AbsId set in DB, but no AbsInfo");
			throw new ArgumentNullException("absInfo", "We have AbsId set in DB, but no AbsInfo");
		}
		using (new SPAsyncThreadDiagnosticsContext(diagState))
		{
			SecurityContext.RunAsProcess(delegate
			{
				BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					ULS.SendTraceTag(4846420u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We have ABSId set in DB, but no ABSstore to read it.");
					throw new InvalidOperationException("We have ABSId set in DB, but no ABSstore to read it.");
				}
				RequestInfo requestInfo = new RequestInfo(AbsHostServices.Instance.GetRequestConditions(), diagState.CorrelationId);
				AbsBlobInfo absBlobInfo;
				if (currentContentAbsStore.IsLocatorInStore(absLocatorId))
				{
					absBlobInfo = AbsBlobInfo.ForGet(absId.ToString(), new MemoryStream(absInfo), new WriteOnlyStreamFromCoordinatedStreamBuffer(streamBuffer, length), absLocatorId, null);
				}
				else
				{
					Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = AbsHostServices.GetTemporaryReadCredentialsFromDatabase(partitionId, absLocatorId);
					absBlobInfo = AbsBlobInfo.ForGet(absId.ToString(), new MemoryStream(absInfo), new WriteOnlyStreamFromCoordinatedStreamBuffer(streamBuffer, length), absLocatorId, temporaryReadCredentialsFromDatabase.Item1, temporaryReadCredentialsFromDatabase.Item2);
				}
				currentContentAbsStore.GetBlobs(partitionId, absBlobInfo, requestInfo);
				if (absBlobInfo.Result.ErrorCode != ErrorCodes.Nil)
				{
					if (absBlobInfo.Result.ErrorCode == ErrorCodes.BlobNotFound)
					{
						ULS.PerfmonIncrement(PCID.ABSBlobNotFound, 1L);
					}
					throw new SPException($"Failed to get blob : {absBlobInfo.Result.ErrorCode}", absBlobInfo.Result.Exception);
				}
			});
		}
	}

	internal SPBackgroundAbsFileFiller(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, Guid guidSiteId, int pageSize, int cbContent, SPCoordinatedStreamBuffer csb, Guid absid, byte[] absInfo, Guid guidDocId, long bsn, string absLoctorId)
		: base(string.Format(CultureInfo.InvariantCulture, "SPBackgroundAbsFileFiller(AbsId={0})", new object[1] { Utils.GetShortIdForLog(absid.ToString()) }), parentScope, fillerMgr, diagState, pageSize, csb)
	{
		m_SiteId = guidSiteId;
		m_DocId = guidDocId;
		m_bsn = bsn;
		m_AbsInfo = absInfo;
		m_AbsId = absid;
		m_cbContent = cbContent;
		m_AbsLocatorId = absLoctorId;
	}

	private void OnReadComplete(IAsyncResult result)
	{
		using (SetDiagnosticsInThread())
		{
			try
			{
				AsyncFillStreamBuffer asyncDelegate = (AsyncFillStreamBuffer)result.AsyncState;
				SecurityContext.RunAsProcess(delegate
				{
					asyncDelegate.EndInvoke(result);
				});
				ULS.PerfmonIncrement(PCID.ABSBlobReadSuccess, 1L);
				DoNextOperation();
			}
			catch (Exception e)
			{
				ULS.PerfmonIncrement(PCID.ABSBlobReadFailures, 1L);
				RecordException(e);
			}
		}
	}

	protected override void StartNextFill(SPInterval iNext)
	{
		using (SetDiagnosticsInThread())
		{
			if (iNext.Count != m_cbContent)
			{
				ULS.SendTraceTag(4846421u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from Azure Blob ,but it seems that we only read {1}.", m_cbContent, iNext.Count);
				throw new InvalidOperationException("Incomplete Read from Azure blob");
			}
			SecurityContext.RunAsProcess(delegate
			{
				AsyncFillStreamBuffer asyncFillStreamBuffer = FillStreamBuffer;
				AsyncCallback callback = OnReadComplete;
				asyncFillStreamBuffer.BeginInvoke(base.StreamBuffer, m_SiteId.ToString(), m_AbsInfo, m_AbsId, m_cbContent, base.DiagnosticsState, m_AbsLocatorId, callback, asyncFillStreamBuffer);
			});
		}
	}

	protected override void RecordAdditionalInformationForException(Exception e)
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (!SPKillSwitch.IsActivated(new Guid("0c858905-9d20-4e26-856c-6a157d025358"), "3/1/2017", "Add Database Name to logging"))
			{
				SPContentDatabase sPDatabaseFromSiteId = AbsHostServices.GetSPDatabaseFromSiteId(m_SiteId);
				dictionary.Add("databasename", (sPDatabaseFromSiteId == null) ? "Unknown" : sPDatabaseFromSiteId.Name);
			}
			dictionary.Add("siteId", m_SiteId);
			dictionary.Add("docId", m_DocId);
			dictionary.Add("bsn", m_bsn);
			dictionary.Add("absId", m_AbsId.ToString().Substring(0, 6));
			dictionary.Add("ExceptionType", e.GetType().FullName);
			dictionary.Add("ExceptionMessage", e.Message);
			string value = string.Empty;
			string value2 = string.Empty;
			if (e.InnerException != null)
			{
				value = e.InnerException.GetType().FullName;
				value2 = e.InnerException.Message;
			}
			dictionary.Add("InnerExceptionType", value);
			dictionary.Add("InnerExceptionMessage", value2);
			SPReliabilityMonitorBase.WriteFailureTag(7946511u, "FailedAbsReadBlob", null, Guid.Empty, SPLogType.Diagnostic, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7946512u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unable to send SLAPI {0}", ex);
		}
	}
}
