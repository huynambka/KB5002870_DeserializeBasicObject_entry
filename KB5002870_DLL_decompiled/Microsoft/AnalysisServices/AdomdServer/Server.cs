using System;
using System.Globalization;
using System.Threading;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Server
{
	private EventHandler SessionOpenedEventHandler;

	private EventHandler SessionClosingEventHandler;

	private string m_mpServerFullNameStr;

	private CultureInfo m_mpServerCultureInfo;

	private object m_mpCriticalSection;

	public unsafe CultureInfo Culture
	{
		get
		{
			//IL_0033: Expected I, but got I8
			CultureInfo mpServerCultureInfo = m_mpServerCultureInfo;
			if (mpServerCultureInfo != null)
			{
				return mpServerCultureInfo;
			}
			Monitor.Enter(m_mpCriticalSection);
			try
			{
				if (m_mpServerCultureInfo == null)
				{
					PFICollation* ptr = global::_003CModule_003E.PFGetInvariantCollation();
					m_mpServerCultureInfo = new CultureInfo((int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ptr + 24)))((nint)ptr));
				}
			}
			finally
			{
				Monitor.Exit(m_mpCriticalSection);
			}
			return m_mpServerCultureInfo;
		}
	}

	public unsafe string Name
	{
		get
		{
			string mpServerFullNameStr = m_mpServerFullNameStr;
			if (mpServerFullNameStr != null)
			{
				return mpServerFullNameStr;
			}
			Monitor.Enter(m_mpCriticalSection);
			try
			{
				if (m_mpServerFullNameStr == null)
				{
					m_mpServerFullNameStr = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)global::_003CModule_003E.PFGlobal_002EGetServerInstanceFullName(global::_003CModule_003E.PFGlobal_002EGetMainGlobal(global::_003CModule_003E.g_Global))));
				}
			}
			finally
			{
				Monitor.Exit(m_mpCriticalSection);
			}
			return m_mpServerFullNameStr;
		}
	}

	public event EventHandler SessionClosing
	{
		add
		{
			Monitor.Enter(m_mpCriticalSection);
			try
			{
				SessionClosingEventHandler = (EventHandler)Delegate.Combine(SessionClosingEventHandler, value);
			}
			finally
			{
				Monitor.Exit(m_mpCriticalSection);
			}
		}
		remove
		{
			Monitor.Enter(m_mpCriticalSection);
			try
			{
				SessionClosingEventHandler = (EventHandler)Delegate.Remove(SessionClosingEventHandler, value);
			}
			finally
			{
				Monitor.Exit(m_mpCriticalSection);
			}
		}
	}

	public event EventHandler SessionOpened
	{
		add
		{
			Monitor.Enter(m_mpCriticalSection);
			try
			{
				SessionOpenedEventHandler = (EventHandler)Delegate.Combine(SessionOpenedEventHandler, value);
			}
			finally
			{
				Monitor.Exit(m_mpCriticalSection);
			}
		}
		remove
		{
			Monitor.Enter(m_mpCriticalSection);
			try
			{
				SessionOpenedEventHandler = (EventHandler)Delegate.Remove(SessionOpenedEventHandler, value);
			}
			finally
			{
				Monitor.Exit(m_mpCriticalSection);
			}
		}
	}

	internal Server()
	{
		m_mpServerFullNameStr = null;
		m_mpServerCultureInfo = null;
		m_mpCriticalSection = new object();
	}

	internal void raise_SessionOpenedEvent(string assemblyName, EventArgs e)
	{
		Delegate[] array = null;
		Monitor.Enter(m_mpCriticalSection);
		try
		{
			EventHandler sessionOpenedEventHandler = SessionOpenedEventHandler;
			if (sessionOpenedEventHandler != null)
			{
				array = sessionOpenedEventHandler.GetInvocationList();
			}
		}
		finally
		{
			Monitor.Exit(m_mpCriticalSection);
		}
		if (array != null)
		{
			PXMGDOMEventInfo in_mpEventInfo = new PXMGDOMEventInfo(0, assemblyName);
			PXMGDOMUtils.CallDelegatesAndHandleExceptions(array, this, e, in_mpEventInfo);
		}
	}

	internal void raise_SessionClosingEvent(string assemblyName, EventArgs e)
	{
		Delegate[] array = null;
		Monitor.Enter(m_mpCriticalSection);
		try
		{
			EventHandler sessionClosingEventHandler = SessionClosingEventHandler;
			if (sessionClosingEventHandler != null)
			{
				array = sessionClosingEventHandler.GetInvocationList();
			}
		}
		finally
		{
			Monitor.Exit(m_mpCriticalSection);
		}
		if (array != null)
		{
			PXMGDOMEventInfo in_mpEventInfo = new PXMGDOMEventInfo(1, assemblyName);
			PXMGDOMUtils.CallDelegatesAndHandleExceptions(array, this, e, in_mpEventInfo);
		}
	}
}
