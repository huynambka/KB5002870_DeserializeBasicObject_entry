using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class SPBackgroundRemoteBlobFileFiller : SPBackgroundFileFiller
{
	private Stream m_stream;

	private SqlRemoteBlobSession m_sessionRbs;

	private byte[] m_rgbRbsId;

	private byte[] m_buffer;

	private AsyncCallback m_callback;

	private long m_position;

	private Stream RBSStream
	{
		get
		{
			using (SetDiagnosticsInThread())
			{
				if (m_stream == null)
				{
					SecurityContext.RunAsProcess(delegate
					{
						m_stream = m_sessionRbs.OpenBlobStream(m_rgbRbsId);
						m_stream.Position = m_position;
					});
				}
				return m_stream;
			}
		}
	}

	internal SPBackgroundRemoteBlobFileFiller(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int chunkSize, SqlSession session, SPCoordinatedStreamBuffer csb, byte[] rgbRbsId)
		: base(string.Format(CultureInfo.InvariantCulture, "SPBackgroundRemoteBlobFileFiller(rgbRbsId={0})", new object[1] { SPUtility.HexStringFromBytes(rgbRbsId) }), parentScope, fillerMgr, diagState, SPBackgroundFileFiller.GetAppropriateByteArraySize(chunkSize), csb)
	{
		m_sessionRbs = new SqlRemoteBlobSession(session);
		m_rgbRbsId = rgbRbsId;
		m_buffer = new byte[SPBackgroundFileFiller.GetAppropriateByteArraySize(chunkSize)];
		m_callback = OnReadComplete;
		m_position = 0L;
	}

	public override void Dispose()
	{
		using (SetDiagnosticsInThread())
		{
			base.Dispose();
			if (m_stream != null)
			{
				SecurityContext.RunAsProcess(delegate
				{
					m_stream.Dispose();
				});
			}
		}
	}

	internal override void Pause()
	{
		using (SetDiagnosticsInThread())
		{
			if (!SqlRemoteBlobSession.CanOpenStream())
			{
				try
				{
					if (m_stream != null)
					{
						SecurityContext.RunAsProcess(delegate
						{
							m_stream.Close();
						});
					}
				}
				finally
				{
					m_stream = null;
				}
			}
			base.Pause();
		}
	}

	private void OnReadComplete(IAsyncResult result)
	{
		using (SetDiagnosticsInThread())
		{
			try
			{
				SPInterval sPInterval = (SPInterval)result.AsyncState;
				int cbRead = 0;
				SecurityContext.RunAsProcess(delegate
				{
					cbRead = RBSStream.EndRead(result);
				});
				if (cbRead != sPInterval.Count)
				{
					ULS.SendTraceTag(2487388u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Unable to read full interval from RBS");
					throw new InvalidOperationException();
				}
				if (cbRead == 0)
				{
					Pause();
				}
				else
				{
					base.StreamBuffer.FillAtOffsetFromByteArray(m_position, m_buffer, cbRead, 0);
					m_position += cbRead;
					if (result.CompletedSynchronously)
					{
						Pause();
					}
				}
				DoNextOperation();
			}
			catch (Exception e)
			{
				RecordException(e);
			}
		}
	}

	protected override void StartNextFill(SPInterval iNext)
	{
		using (SetDiagnosticsInThread())
		{
			SecurityContext.RunAsProcess(delegate
			{
				int num = 0;
				if (m_position != iNext.OffsetLeft)
				{
					RBSStream.Position = iNext.OffsetLeft;
					m_position = iNext.OffsetLeft;
				}
				num = (int)((iNext.OffsetRight - m_position <= m_buffer.Length) ? (iNext.OffsetRight - m_position) : m_buffer.Length);
				RBSStream.BeginRead(m_buffer, 0, num, m_callback, iNext);
			});
		}
	}
}
