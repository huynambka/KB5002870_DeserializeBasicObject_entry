using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal class ManagedContext : ManagedContextBase
{
	private class NativeContextSafeHandle : SafeHandle
	{
		private IntPtr m_nativeContext;

		public override bool IsInvalid => m_nativeContext == IntPtr.Zero;

		internal NativeContextSafeHandle()
			: base(IntPtr.Zero, ownsHandle: true)
		{
			m_nativeContext = IntPtr.Zero;
		}

		protected override bool ReleaseHandle()
		{
			return true;
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	private Request m_request;

	private Session m_session;

	private ExcelServerApp m_excelApp;

	private bool m_setCorrelation;

	private NativeContextSafeHandle m_nativeContext;

	private SharedContext m_sharedContext;

	private TimeStamp m_lastThrottlingEventLogTime = new TimeStamp(stamp: false);

	private string m_collaborationUserId;

	private bool m_ignoreCorrelationId;

	internal new static ManagedContext Current => ManagedContextBase.Current as ManagedContext;

	internal static SessionWorkbook CurrentSessionWorkbook
	{
		get
		{
			SessionWorkbook result = null;
			Session currentSession = CurrentSession;
			if (currentSession != null)
			{
				result = currentSession.SessionWorkbook;
			}
			return result;
		}
	}

	internal static Session CurrentSession
	{
		get
		{
			Session result = null;
			ManagedContext current = Current;
			if (current != null)
			{
				result = current.Session;
			}
			return result;
		}
	}

	internal Request Request => m_request;

	internal Session Session
	{
		get
		{
			return m_session;
		}
		set
		{
			m_session = value;
		}
	}

	internal bool IsAbortPending => SharedContext.IsAbortPending;

	internal bool IgnoreCorrelationId
	{
		get
		{
			return m_ignoreCorrelationId;
		}
		set
		{
			m_ignoreCorrelationId = value;
		}
	}

	internal SharedContext SharedContext => m_sharedContext;

	internal string CollaborationUserId
	{
		get
		{
			return m_collaborationUserId;
		}
		set
		{
			m_collaborationUserId = value;
		}
	}

	private NativeContextSafeHandle NativeContext
	{
		get
		{
			return m_nativeContext;
		}
		set
		{
			m_nativeContext = value;
		}
	}

	private bool HavePrepreparedContext
	{
		get
		{
			if (NativeContext != null)
			{
				return !NativeContext.IsInvalid;
			}
			return false;
		}
	}

	internal ManagedContext(Request request, Session session, ExcelServerApp excelApp, SharedContext sharedContext)
	{
		m_request = request;
		m_excelApp = excelApp;
		m_session = session;
		if (m_request != null && m_session == null)
		{
			m_session = m_request.Session;
		}
		if (sharedContext == null)
		{
			if (m_session == null)
			{
				m_sharedContext = new SharedContext(null, null);
			}
			else
			{
				string workbookUri = null;
				m_sharedContext = new SharedContext(m_session.SessionId, workbookUri);
			}
		}
		else
		{
			m_sharedContext = sharedContext;
		}
		SharedContext.RegisterAbortEvent(SharedContext_OnAbort);
	}

	internal ManagedContext(Session session, ExcelServerApp excelApp, SharedContext sharedContext)
		: this(null, session, excelApp, sharedContext)
	{
	}

	internal ManagedContext(Request request, ExcelServerApp excelApp, SharedContext sharedContext)
		: this(request, null, excelApp, sharedContext)
	{
	}

	internal ManagedContext(Request request, ExcelServerApp excelApp)
		: this(request, null, excelApp, null)
	{
	}

	internal ManagedContext(ManagedContext context)
		: this(context.m_request, context.m_session, context.m_excelApp, context.m_sharedContext)
	{
	}

	internal ManagedContext(ExcelServerApp excelApp, SharedContext sharedContext)
		: this(null, null, excelApp, sharedContext)
	{
	}

	public void ClearAbortable(int index)
	{
		ThrowIfNoRequest();
		SharedContext.ClearAbortable(index);
	}

	public int GetQueryTimeoutInSeconds()
	{
		ThrowIfNoRequest();
		return Request.GetQueryTimeoutInSeconds();
	}

	public int RegisterAbortable(IAbortable abortable, bool needDispose)
	{
		return SharedContext.RegisterAbortable(abortable, needDispose);
	}

	public void NotifyOutOfMemory()
	{
		m_excelApp.MemoryManager.NotifyOutOfResources();
	}

	public bool GetIsAbortPending()
	{
		return SharedContext.IsAbortPending;
	}

	public static string GetString(int id)
	{
		StringManager.StringId id2;
		if (id < 0)
		{
			ULS.ShipAssertTag(78604u, UlsInformation.CalculationServer, false, "Unexpected resource id from xlshared.");
			id2 = StringManager.StringId.InternalError;
		}
		else
		{
			id2 = (StringManager.StringId)id;
		}
		return StringManager.GetString(id2);
	}

	public void SetSiteCollectionMemoryThrottled()
	{
		m_sharedContext.SiteCollectionMemoryThrottled = true;
	}

	public void SetSessionMemoryThrottled()
	{
		m_sharedContext.SessionMemoryThrottled = true;
		if ((!m_lastThrottlingEventLogTime.Stamped || m_lastThrottlingEventLogTime.GetAge().Seconds >= 60) && Session != null)
		{
			ULSEvent.eventAccSrvSessionMemoryExceeded_s.Send(Session.Site.SubscriberId);
			m_lastThrottlingEventLogTime.Stamp();
		}
	}

	[Conditional("DEBUG")]
	internal static void ResetAbortTickCount()
	{
		ManagedContext current = Current;
	}

	internal void SetRequest(Request request)
	{
		if (request.SharedContext == null)
		{
			request.SharedContext = SharedContext;
		}
		m_request = request;
		if (m_request != null && m_session == null)
		{
			m_session = m_request.Session;
		}
	}

	internal override void ExecutionStarted()
	{
	}

	internal override void ExecutionEnded()
	{
	}

	internal override ManagedContextBase Clone()
	{
		return new ManagedContext(this);
	}

	internal override void PreprepareContext()
	{
		if (!HavePrepreparedContext && IsAbortPending)
		{
			SharedContext_OnAbort();
		}
	}

	internal override void OnSetContext()
	{
		SetCorrelationId();
	}

	internal override void OnResetContext()
	{
		RemoveCorrelationId();
	}

	internal void SetCorrelationId()
	{
		if (!IgnoreCorrelationId)
		{
			RemoveCorrelationId();
			if (SharedContext != null && SharedContext.CorrelationId != Guid.Empty)
			{
				ULS.CorrelationStart(SharedContext.CorrelationId);
				m_setCorrelation = true;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (NativeContext != null)
			{
				NativeContext.Dispose();
				NativeContext = null;
			}
			if (SharedContext != null)
			{
				SharedContext.UnregisterAbortEvent(SharedContext_OnAbort);
				m_sharedContext = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private void RemoveCorrelationId()
	{
		if (m_setCorrelation)
		{
			ULS.CorrelationEnd();
			m_setCorrelation = false;
		}
	}

	private void ThrowIfNoRequest()
	{
		if (Request == null)
		{
			throw new InvalidOperationException("There is no Request object present on the context.");
		}
	}

	private void SharedContext_OnAbort()
	{
		NativeContextSafeHandle nativeContext = NativeContext;
	}

	[Conditional("DEBUG")]
	private static void ResetAbortTickCountInternal()
	{
	}
}
