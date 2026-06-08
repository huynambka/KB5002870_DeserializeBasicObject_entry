using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200307F RID: 12415
	internal class SPUpgradeLogFileBase : IDisposable
	{
		// Token: 0x0601E03E RID: 122942 RVA: 0x00A5FD30 File Offset: 0x00A5DF30
		public SPUpgradeLogFileBase(Guid sessionId, string fileName)
		{
			this.m_sessionId = sessionId;
			this.m_fileName = fileName;
			this.m_LogStream = null;
			this.m_LogStreamWriter = null;
			this.m_flushTimer = new Stopwatch();
			this.m_logLines = new ConcurrentQueue<string>();
			this.m_maxBufferTime = SPUpgradeLogFileBase.s_defaultMaxBufferTime;
			this.m_maxBufferLines = SPUpgradeLogFileBase.s_defaultMaxBufferLines;
			this.m_hadData = false;
		}

		// Token: 0x17009A6D RID: 39533
		// (get) Token: 0x0601E03F RID: 122943 RVA: 0x00A5FD92 File Offset: 0x00A5DF92
		public string Name
		{
			get
			{
				return this.m_fileName;
			}
		}

		// Token: 0x17009A6E RID: 39534
		// (get) Token: 0x0601E040 RID: 122944 RVA: 0x00A5FD9A File Offset: 0x00A5DF9A
		public Guid SessionId
		{
			get
			{
				return this.m_sessionId;
			}
		}

		// Token: 0x17009A6F RID: 39535
		// (get) Token: 0x0601E041 RID: 122945 RVA: 0x00A5FDA2 File Offset: 0x00A5DFA2
		// (set) Token: 0x0601E042 RID: 122946 RVA: 0x00A5FDAA File Offset: 0x00A5DFAA
		protected virtual Stream LogStream
		{
			get
			{
				return this.m_LogStream;
			}
			set
			{
				this.m_LogStream = value;
			}
		}

		// Token: 0x17009A70 RID: 39536
		// (get) Token: 0x0601E043 RID: 122947 RVA: 0x00A5FDB3 File Offset: 0x00A5DFB3
		private StreamWriter Writer
		{
			get
			{
				if (this.m_LogStreamWriter == null)
				{
					this.m_LogStreamWriter = new StreamWriter(this.LogStream, new UTF8Encoding(true, true));
				}
				return this.m_LogStreamWriter;
			}
		}

		// Token: 0x17009A71 RID: 39537
		// (get) Token: 0x0601E044 RID: 122948 RVA: 0x00A5FDDB File Offset: 0x00A5DFDB
		private Stopwatch FlushTimer
		{
			get
			{
				return this.m_flushTimer;
			}
		}

		// Token: 0x17009A72 RID: 39538
		// (get) Token: 0x0601E045 RID: 122949 RVA: 0x00A5FDE3 File Offset: 0x00A5DFE3
		// (set) Token: 0x0601E046 RID: 122950 RVA: 0x00A5FDEB File Offset: 0x00A5DFEB
		public int BufferTime
		{
			get
			{
				return this.m_maxBufferTime;
			}
			set
			{
				this.m_maxBufferTime = value;
			}
		}

		// Token: 0x17009A73 RID: 39539
		// (get) Token: 0x0601E047 RID: 122951 RVA: 0x00A5FDF4 File Offset: 0x00A5DFF4
		// (set) Token: 0x0601E048 RID: 122952 RVA: 0x00A5FDFC File Offset: 0x00A5DFFC
		public int BufferLines
		{
			get
			{
				return this.m_maxBufferLines;
			}
			set
			{
				this.m_maxBufferLines = value;
			}
		}

		// Token: 0x17009A74 RID: 39540
		// (get) Token: 0x0601E049 RID: 122953 RVA: 0x00A5FE08 File Offset: 0x00A5E008
		protected virtual bool TimeToFlush
		{
			get
			{
				if (!this.FlushTimer.IsRunning)
				{
					this.FlushTimer.Restart();
				}
				return this.FlushTimer.ElapsedMilliseconds > (long)this.BufferTime || this.LogLines.Count > this.BufferLines;
			}
		}

		// Token: 0x17009A75 RID: 39541
		// (get) Token: 0x0601E04A RID: 122954 RVA: 0x00A5FE56 File Offset: 0x00A5E056
		private ConcurrentQueue<string> LogLines
		{
			get
			{
				return this.m_logLines;
			}
		}

		// Token: 0x0601E04B RID: 122955 RVA: 0x00A5FE60 File Offset: 0x00A5E060
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Dispose()
		{
			lock (this)
			{
				this.Flush();
				if (this.m_LogStreamWriter != null)
				{
					this.m_LogStreamWriter.Dispose();
					this.m_LogStreamWriter = null;
				}
				if (this.m_LogStream != null)
				{
					this.m_LogStream.Dispose();
					this.m_LogStream = null;
				}
			}
		}

		// Token: 0x17009A76 RID: 39542
		// (get) Token: 0x0601E04C RID: 122956 RVA: 0x00A5FED0 File Offset: 0x00A5E0D0
		// (set) Token: 0x0601E04D RID: 122957 RVA: 0x00A5FF03 File Offset: 0x00A5E103
		public bool HadData
		{
			get
			{
				string text = null;
				this.m_hadData = this.m_hadData || this.LogLines.TryPeek(out text);
				return this.m_hadData;
			}
			protected set
			{
				this.m_hadData = value;
			}
		}

		// Token: 0x0601E04E RID: 122958 RVA: 0x00A5FF0C File Offset: 0x00A5E10C
		public void Log(string strLine)
		{
			this.LogLines.Enqueue(strLine);
			this.Flush(false);
		}

		// Token: 0x0601E04F RID: 122959 RVA: 0x00A5FF21 File Offset: 0x00A5E121
		public void Flush()
		{
			this.Flush(true);
		}

		// Token: 0x0601E050 RID: 122960 RVA: 0x00A5FF2A File Offset: 0x00A5E12A
		protected virtual void FlushInternal()
		{
			this.Writer.Flush();
			this.LogStream.Flush();
		}

		// Token: 0x0601E051 RID: 122961 RVA: 0x00A5FF44 File Offset: 0x00A5E144
		public void Flush(bool force)
		{
			if (force || this.TimeToFlush)
			{
				lock (this)
				{
					string text = null;
					bool flag2 = false;
					while (this.LogLines.TryDequeue(out text))
					{
						this.HadData = true;
						flag2 = true;
						this.Writer.WriteLine(text);
					}
					try
					{
						if (flag2)
						{
							this.FlushInternal();
						}
						this.FlushTimer.Restart();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2142738U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in flushing upgrade log {0}: {1}", new object[]
						{
							this.Name,
							ex.ToString()
						});
					}
				}
			}
		}

		// Token: 0x0401917D RID: 102781
		private static int s_defaultMaxBufferTime = 1000;

		// Token: 0x0401917E RID: 102782
		private static int s_defaultMaxBufferLines = 256;

		// Token: 0x0401917F RID: 102783
		private Guid m_sessionId;

		// Token: 0x04019180 RID: 102784
		private string m_fileName;

		// Token: 0x04019181 RID: 102785
		protected Stream m_LogStream;

		// Token: 0x04019182 RID: 102786
		private StreamWriter m_LogStreamWriter;

		// Token: 0x04019183 RID: 102787
		private Stopwatch m_flushTimer;

		// Token: 0x04019184 RID: 102788
		private int m_maxBufferTime;

		// Token: 0x04019185 RID: 102789
		private int m_maxBufferLines;

		// Token: 0x04019186 RID: 102790
		private ConcurrentQueue<string> m_logLines;

		// Token: 0x04019187 RID: 102791
		private bool m_hadData;
	}
}
