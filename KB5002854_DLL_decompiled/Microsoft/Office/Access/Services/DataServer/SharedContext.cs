using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SharedContext
{
	internal delegate void MethodInvoker();

	private sealed class AbortableEntry
	{
		private bool m_needDispose;

		private IAbortable m_abortable;

		internal IAbortable Abortable
		{
			get
			{
				return m_abortable;
			}
			set
			{
				m_abortable = value;
			}
		}

		internal bool NeedDispose
		{
			get
			{
				return m_needDispose;
			}
			set
			{
				m_needDispose = value;
			}
		}

		internal AbortableEntry(IAbortable abortable, bool needDispose)
		{
			Abortable = abortable;
			NeedDispose = needDispose;
		}
	}

	private bool m_siteCollectionMemoryThrottled;

	private bool m_sessionMemoryThrottled;

	private bool m_abortPending;

	private bool m_autoSave;

	private List<AbortableEntry> m_abortables = new List<AbortableEntry>();

	private LockInfo m_abortablesLock = new LockInfo();

	private Guid m_correlationId;

	private string m_throttledSiteCollectionId;

	private LockInfo m_eventLock = new LockInfo();

	private SessionId m_sessionId;

	private string m_workbookUri;

	private int m_id;

	public string ThrottledSiteCollectionId
	{
		get
		{
			return m_throttledSiteCollectionId;
		}
		set
		{
			m_throttledSiteCollectionId = value;
		}
	}

	internal string SessionId
	{
		get
		{
			if (m_sessionId != null)
			{
				return m_sessionId.ToString();
			}
			return string.Empty;
		}
	}

	internal bool IsAutoSave
	{
		get
		{
			return m_autoSave;
		}
		set
		{
			m_autoSave = value;
		}
	}

	internal string WorkbookUri
	{
		get
		{
			if (!string.IsNullOrEmpty(m_workbookUri))
			{
				return m_workbookUri;
			}
			return string.Empty;
		}
		set
		{
			m_workbookUri = value;
		}
	}

	internal Guid CorrelationId
	{
		get
		{
			return m_correlationId;
		}
		set
		{
			m_correlationId = value;
		}
	}

	internal bool SiteCollectionMemoryThrottled
	{
		get
		{
			return m_siteCollectionMemoryThrottled;
		}
		set
		{
			m_siteCollectionMemoryThrottled = value;
		}
	}

	internal bool SessionMemoryThrottled
	{
		get
		{
			return m_sessionMemoryThrottled;
		}
		set
		{
			m_sessionMemoryThrottled = value;
		}
	}

	internal bool IsAbortPending => m_abortPending;

	private event MethodInvoker OnAbort;

	internal SharedContext(SessionId sessionId, string workbookUri)
	{
		Initialize(sessionId, workbookUri);
		m_id = MandatoryDisposeObject.ConstructorCode(typeof(SharedContext));
	}

	~SharedContext()
	{
		ULS.SendTraceTag(79121u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharedContext.~SharedContext: SessionId={0}, WorkbookUri={1}", SessionId, WorkbookUri);
		ULS.SendTraceTag(79122u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "SharedContext.~SharedContext: SharedContext with id={0} finalizing now.", m_id);
		TryBlock tryBlock = delegate
		{
			foreach (AbortableEntry abortable in m_abortables)
			{
				if (abortable != null && (abortable.NeedDispose && abortable.Abortable is IDisposable disposable))
				{
					disposable.Dispose();
				}
			}
		};
		ULS.SendWatsonOnExceptionTag(79124u, UlsInformation.CalculationServer, string.Concat(GetType(), ": Error in finalizer."), fRethrowException: false, tryBlock, null, null);
	}

	internal void Initialize(SessionId sessionId, string workbookUri)
	{
		m_sessionId = sessionId;
		m_workbookUri = workbookUri;
	}

	internal void RegisterAbortEvent(MethodInvoker method)
	{
		ExcelServerLock.TryEnter(m_eventLock);
		try
		{
			OnAbort += method;
		}
		finally
		{
			ExcelServerLock.Exit(m_eventLock);
		}
	}

	internal void UnregisterAbortEvent(MethodInvoker method)
	{
		ExcelServerLock.TryEnter(m_eventLock);
		try
		{
			OnAbort -= method;
		}
		finally
		{
			ExcelServerLock.Exit(m_eventLock);
		}
	}

	internal void SetAbortPending()
	{
		if (m_abortPending)
		{
			return;
		}
		m_abortPending = true;
		ExcelServerLock.TryEnter(m_eventLock);
		MethodInvoker methodInvoker = null;
		try
		{
			if (this.OnAbort != null)
			{
				methodInvoker = (MethodInvoker)this.OnAbort.Clone();
			}
		}
		finally
		{
			ExcelServerLock.Exit(m_eventLock);
		}
		methodInvoker?.Invoke();
		CancelAbortables();
	}

	internal int RegisterAbortable(IAbortable abortable, bool needDispose)
	{
		ExcelServerLock.TryEnter(m_abortablesLock);
		try
		{
			m_abortables.Add(new AbortableEntry(abortable, needDispose));
			if (IsAbortPending)
			{
				abortable.Abort();
			}
			return m_abortables.Count - 1;
		}
		finally
		{
			ExcelServerLock.Exit(m_abortablesLock);
		}
	}

	internal void ClearAbortable(int index)
	{
		ExcelServerLock.TryEnter(m_abortablesLock);
		try
		{
			AbortableEntry abortableEntry = m_abortables[index];
			if (abortableEntry != null && abortableEntry.NeedDispose)
			{
				IDisposable disposable = abortableEntry.Abortable as IDisposable;
				disposable.Dispose();
			}
			m_abortables[index] = null;
		}
		finally
		{
			ExcelServerLock.Exit(m_abortablesLock);
		}
	}

	private void CancelAbortables()
	{
		ExcelServerLock.TryEnter(m_abortablesLock);
		try
		{
			foreach (AbortableEntry abortable in m_abortables)
			{
				abortable?.Abortable.Abort();
			}
		}
		finally
		{
			ExcelServerLock.Exit(m_abortablesLock);
		}
	}
}
