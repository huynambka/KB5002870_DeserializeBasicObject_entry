using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

internal class SPUpgradeLogFileBase : IDisposable
{
	private static int s_defaultMaxBufferTime = 1000;

	private static int s_defaultMaxBufferLines = 256;

	private Guid m_sessionId;

	private string m_fileName;

	protected Stream m_LogStream;

	private StreamWriter m_LogStreamWriter;

	private Stopwatch m_flushTimer;

	private int m_maxBufferTime;

	private int m_maxBufferLines;

	private ConcurrentQueue<string> m_logLines;

	private bool m_hadData;

	public string Name => m_fileName;

	public Guid SessionId => m_sessionId;

	protected virtual Stream LogStream
	{
		get
		{
			return m_LogStream;
		}
		set
		{
			m_LogStream = value;
		}
	}

	private StreamWriter Writer
	{
		get
		{
			if (m_LogStreamWriter == null)
			{
				m_LogStreamWriter = new StreamWriter(LogStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true));
			}
			return m_LogStreamWriter;
		}
	}

	private Stopwatch FlushTimer => m_flushTimer;

	public int BufferTime
	{
		get
		{
			return m_maxBufferTime;
		}
		set
		{
			m_maxBufferTime = value;
		}
	}

	public int BufferLines
	{
		get
		{
			return m_maxBufferLines;
		}
		set
		{
			m_maxBufferLines = value;
		}
	}

	protected virtual bool TimeToFlush
	{
		get
		{
			if (!FlushTimer.IsRunning)
			{
				FlushTimer.Restart();
			}
			if (FlushTimer.ElapsedMilliseconds <= BufferTime)
			{
				return LogLines.Count > BufferLines;
			}
			return true;
		}
	}

	private ConcurrentQueue<string> LogLines => m_logLines;

	public bool HadData
	{
		get
		{
			string result = null;
			m_hadData = m_hadData || LogLines.TryPeek(out result);
			return m_hadData;
		}
		protected set
		{
			m_hadData = value;
		}
	}

	public SPUpgradeLogFileBase(Guid sessionId, string fileName)
	{
		m_sessionId = sessionId;
		m_fileName = fileName;
		m_LogStream = null;
		m_LogStreamWriter = null;
		m_flushTimer = new Stopwatch();
		m_logLines = new ConcurrentQueue<string>();
		m_maxBufferTime = s_defaultMaxBufferTime;
		m_maxBufferLines = s_defaultMaxBufferLines;
		m_hadData = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Dispose()
	{
		lock (this)
		{
			Flush();
			if (m_LogStreamWriter != null)
			{
				m_LogStreamWriter.Dispose();
				m_LogStreamWriter = null;
			}
			if (m_LogStream != null)
			{
				m_LogStream.Dispose();
				m_LogStream = null;
			}
		}
	}

	public void Log(string strLine)
	{
		LogLines.Enqueue(strLine);
		Flush(force: false);
	}

	public void Flush()
	{
		Flush(force: true);
	}

	protected virtual void FlushInternal()
	{
		Writer.Flush();
		LogStream.Flush();
	}

	public void Flush(bool force)
	{
		if (!force && !TimeToFlush)
		{
			return;
		}
		lock (this)
		{
			string result = null;
			bool flag = false;
			while (LogLines.TryDequeue(out result))
			{
				HadData = true;
				flag = true;
				Writer.WriteLine(result);
			}
			try
			{
				if (flag)
				{
					FlushInternal();
				}
				FlushTimer.Restart();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2142738u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in flushing upgrade log {0}: {1}", Name, ex.ToString());
			}
		}
	}
}
