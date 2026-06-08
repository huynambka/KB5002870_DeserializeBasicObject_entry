using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A89 RID: 6793
	internal class SPBackgroundRemoteBlobFileFiller : SPBackgroundFileFiller
	{
		// Token: 0x170053AB RID: 21419
		// (get) Token: 0x06010FA6 RID: 69542 RVA: 0x00693488 File Offset: 0x00691688
		private Stream RBSStream
		{
			get
			{
				Stream stream;
				using (base.SetDiagnosticsInThread())
				{
					if (this.m_stream == null)
					{
						SecurityContext.RunAsProcess(delegate
						{
							this.m_stream = this.m_sessionRbs.OpenBlobStream(this.m_rgbRbsId);
							this.m_stream.Position = this.m_position;
						});
					}
					stream = this.m_stream;
				}
				return stream;
			}
		}

		// Token: 0x06010FA7 RID: 69543 RVA: 0x006934E0 File Offset: 0x006916E0
		internal SPBackgroundRemoteBlobFileFiller(SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int chunkSize, SqlSession session, SPCoordinatedStreamBuffer csb, byte[] rgbRbsId)
			: base(string.Format(CultureInfo.InvariantCulture, "SPBackgroundRemoteBlobFileFiller(rgbRbsId={0})", new object[] { SPUtility.HexStringFromBytes(rgbRbsId) }), parentScope, fillerMgr, diagState, SPBackgroundFileFiller.GetAppropriateByteArraySize(chunkSize), csb)
		{
			this.m_sessionRbs = new SqlRemoteBlobSession(session);
			this.m_rgbRbsId = rgbRbsId;
			this.m_buffer = new byte[SPBackgroundFileFiller.GetAppropriateByteArraySize(chunkSize)];
			this.m_callback = new AsyncCallback(this.OnReadComplete);
			this.m_position = 0L;
		}

		// Token: 0x06010FA8 RID: 69544 RVA: 0x00693570 File Offset: 0x00691770
		public override void Dispose()
		{
			using (base.SetDiagnosticsInThread())
			{
				base.Dispose();
				if (this.m_stream != null)
				{
					SecurityContext.RunAsProcess(delegate
					{
						this.m_stream.Dispose();
					});
				}
			}
		}

		// Token: 0x06010FA9 RID: 69545 RVA: 0x006935D8 File Offset: 0x006917D8
		internal override void Pause()
		{
			using (base.SetDiagnosticsInThread())
			{
				if (!SqlRemoteBlobSession.CanOpenStream())
				{
					try
					{
						if (this.m_stream != null)
						{
							SecurityContext.RunAsProcess(delegate
							{
								this.m_stream.Close();
							});
						}
					}
					finally
					{
						this.m_stream = null;
					}
				}
				base.Pause();
			}
		}

		// Token: 0x06010FAA RID: 69546 RVA: 0x00693684 File Offset: 0x00691884
		private void OnReadComplete(IAsyncResult result)
		{
			using (base.SetDiagnosticsInThread())
			{
				try
				{
					SPInterval spinterval = (SPInterval)result.AsyncState;
					int cbRead = 0;
					SecurityContext.RunAsProcess(delegate
					{
						cbRead = this.RBSStream.EndRead(result);
					});
					if ((long)cbRead != spinterval.Count)
					{
						ULS.SendTraceTag(2487388U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Unable to read full interval from RBS");
						throw new InvalidOperationException();
					}
					if (cbRead == 0)
					{
						this.Pause();
					}
					else
					{
						base.StreamBuffer.FillAtOffsetFromByteArray(this.m_position, this.m_buffer, cbRead, 0);
						this.m_position += (long)cbRead;
						if (result.CompletedSynchronously)
						{
							this.Pause();
						}
					}
					base.DoNextOperation();
				}
				catch (Exception ex)
				{
					base.RecordException(ex);
				}
			}
		}

		// Token: 0x06010FAB RID: 69547 RVA: 0x00693880 File Offset: 0x00691A80
		protected override void StartNextFill(SPInterval iNext)
		{
			using (base.SetDiagnosticsInThread())
			{
				SecurityContext.RunAsProcess(delegate
				{
					if (this.m_position != iNext.OffsetLeft)
					{
						this.RBSStream.Position = iNext.OffsetLeft;
						this.m_position = iNext.OffsetLeft;
					}
					int num;
					if (iNext.OffsetRight - this.m_position > (long)this.m_buffer.Length)
					{
						num = this.m_buffer.Length;
					}
					else
					{
						num = (int)(iNext.OffsetRight - this.m_position);
					}
					this.RBSStream.BeginRead(this.m_buffer, 0, num, this.m_callback, iNext);
				});
			}
		}

		// Token: 0x0400AE39 RID: 44601
		private Stream m_stream;

		// Token: 0x0400AE3A RID: 44602
		private SqlRemoteBlobSession m_sessionRbs;

		// Token: 0x0400AE3B RID: 44603
		private byte[] m_rgbRbsId;

		// Token: 0x0400AE3C RID: 44604
		private byte[] m_buffer;

		// Token: 0x0400AE3D RID: 44605
		private AsyncCallback m_callback;

		// Token: 0x0400AE3E RID: 44606
		private long m_position;
	}
}
