using System;
using System.Data.SqlClient;
using System.Threading;

namespace Microsoft.SharePoint.Diagnostics;

internal class SqlTraceStreamer : IDisposable
{
	private SqlTraceEvent currentEvent;

	private SqlTraceHelper connection;

	private SqlTraceOnEvent eventHandler;

	private SqlDataReader mySqlReader;

	private Thread workerThread;

	private bool isTracing;

	private ReaderWriterLockSlim m_Lock = new ReaderWriterLockSlim();

	internal bool IsTracing => isTracing;

	internal int TraceId => connection.TraceID;

	internal void OnEvent(SqlTraceOnEvent handler)
	{
		eventHandler = handler;
	}

	public void Dispose()
	{
		if (m_Lock != null)
		{
			m_Lock.Dispose();
			m_Lock = null;
		}
		if (connection != null)
		{
			connection.Dispose();
			connection = null;
		}
		GC.SuppressFinalize(this);
	}

	internal SqlTraceStreamer()
	{
		eventHandler = DefaultHandler;
	}

	internal void Init(SqlTraceParameters parameters)
	{
		connection = new SqlTraceHelper(parameters);
		connection.Connect();
		connection.CreateTrace();
	}

	private static bool DefaultHandler(SqlTraceEvent sqlTraceEvent)
	{
		return true;
	}

	internal SqlTraceEvent GetNextEvent()
	{
		SqlTraceEvent sqlTraceEvent = null;
		byte[] array = null;
		int num = 0;
		while (true)
		{
			mySqlReader.Read();
			num = mySqlReader.GetInt32(1);
			array = new byte[num];
			mySqlReader.GetBytes(2, 0L, array, 0, num);
			switch ((SqlTraceColumns)mySqlReader.GetInt32(0))
			{
			case SqlTraceColumns.U65530:
				break;
			case SqlTraceColumns.StartEvent:
				if (currentEvent != null)
				{
					sqlTraceEvent = currentEvent;
					currentEvent = new SqlTraceEvent((SqlTraceEvents)array[0]);
					return sqlTraceEvent;
				}
				currentEvent = new SqlTraceEvent((SqlTraceEvents)array[0]);
				break;
			case SqlTraceColumns.EndEvent:
				sqlTraceEvent = currentEvent;
				currentEvent = null;
				return sqlTraceEvent;
			case SqlTraceColumns.EndOfTrace:
				return null;
			default:
				if (currentEvent != null)
				{
					currentEvent[mySqlReader.GetInt32(0)] = array;
				}
				break;
			}
		}
	}

	private void DoIt()
	{
		try
		{
			if (connection == null)
			{
				return;
			}
			isTracing = true;
			mySqlReader = connection.StartAsyncTraceListener();
			SqlTraceEvent nextEvent;
			for (nextEvent = GetNextEvent(); nextEvent == null; nextEvent = GetNextEvent())
			{
			}
			bool flag = true;
			while (nextEvent != null && isTracing)
			{
				if (m_Lock.TryEnterReadLock(10000))
				{
					try
					{
						if (isTracing)
						{
							flag = eventHandler(nextEvent);
						}
					}
					finally
					{
						m_Lock.ExitReadLock();
					}
				}
				if (flag)
				{
					nextEvent = GetNextEvent();
					continue;
				}
				break;
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch
		{
		}
	}

	internal bool Start()
	{
		if (connection == null)
		{
			return false;
		}
		isTracing = connection.StartAsyncTrace();
		if (isTracing)
		{
			ThreadStart start = DoIt;
			workerThread = new Thread(start);
			workerThread.IsBackground = true;
			workerThread.Start();
			Thread.Sleep(0);
		}
		return isTracing;
	}

	internal bool Stop()
	{
		try
		{
			if (connection != null && !connection.IsStopped && m_Lock.TryEnterReadLock(10000))
			{
				try
				{
					isTracing = !connection.StopTrace();
				}
				finally
				{
					m_Lock.ExitReadLock();
				}
			}
			if (workerThread != null && m_Lock.TryEnterWriteLock(10000))
			{
				try
				{
					workerThread.Abort();
					workerThread = null;
				}
				finally
				{
					m_Lock.ExitWriteLock();
				}
			}
		}
		catch
		{
		}
		return !isTracing;
	}
}
