using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class AsyncResult : IAsyncResult
{
	private Exception _003Cbacking_store_003ETranslationException;

	private object _003Cbacking_store_003EContext;

	private AsyncCallback m_asyncCallback;

	private object m_asyncState;

	private EventWaitHandle m_asyncWaitHandle;

	private volatile bool m_isCompleted;

	public object Context
	{
		get
		{
			return _003Cbacking_store_003EContext;
		}
		set
		{
			_003Cbacking_store_003EContext = value;
		}
	}

	public Exception TranslationException
	{
		get
		{
			return _003Cbacking_store_003ETranslationException;
		}
		set
		{
			_003Cbacking_store_003ETranslationException = value;
		}
	}

	public virtual bool IsCompleted
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_isCompleted;
		}
	}

	public virtual bool CompletedSynchronously
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	public virtual WaitHandle AsyncWaitHandle
	{
		get
		{
			EventWaitHandle asyncWaitHandle = m_asyncWaitHandle;
			if (asyncWaitHandle != null)
			{
				return asyncWaitHandle;
			}
			Monitor.Enter(this);
			try
			{
				if (m_asyncWaitHandle == null)
				{
					m_asyncWaitHandle = new EventWaitHandle(m_isCompleted, EventResetMode.ManualReset);
				}
			}
			finally
			{
				Monitor.Exit(this);
			}
			return m_asyncWaitHandle;
		}
	}

	public virtual object AsyncState => m_asyncState;

	public AsyncResult(AsyncCallback callback, object asyncState)
	{
		m_asyncCallback = callback;
		m_asyncState = asyncState;
		m_asyncWaitHandle = null;
		m_isCompleted = false;
		base._002Ector();
		_003Cbacking_store_003ETranslationException = null;
		_003Cbacking_store_003EContext = null;
	}

	public void Signal()
	{
		Exception ex = null;
		Monitor.Enter(this);
		try
		{
			m_isCompleted = true;
			m_asyncWaitHandle?.Set();
		}
		finally
		{
			Monitor.Exit(this);
		}
		if (m_asyncCallback != null)
		{
			try
			{
				m_asyncCallback(this);
			}
			catch (Exception ex2)
			{
				Log.ShipAssertTag(data: new object[1] { ex2 }, tag: 2363739u, category: Log.Category.MachineTranslation, condition: false, formatString: "Unhandled exception from async callback: {0}");
			}
		}
	}
}
