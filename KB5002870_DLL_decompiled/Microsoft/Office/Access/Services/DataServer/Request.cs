using System;
using System.Threading;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class Request : MandatoryDisposeObject
{
	private static int s_nextId;

	private Session m_session;

	private CommandParameter m_parameter;

	private int m_id;

	private bool m_canceled;

	private bool m_timedOut;

	private TimeStamp m_startTime = new TimeStamp();

	private SharedContext m_sharedContext;

	private bool m_disposed;

	private AutoCounter m_performanceCounter;

	private WebMethodBehaviorAttribute m_webMethodBehavior;

	private ExcelServiceBase m_excelServiceBase;

	private Guid m_requestSiteId;

	private bool m_hasOpenItemPermission;

	internal bool IsDisposed => m_disposed;

	internal SharedContext SharedContext
	{
		get
		{
			return m_sharedContext;
		}
		set
		{
			m_sharedContext = value;
		}
	}

	internal Session Session => m_session;

	internal WebMethodBehaviorAttribute WebMethodBehavior => m_webMethodBehavior;

	internal bool CompletedSuccessfully
	{
		get
		{
			if (m_excelServiceBase != null)
			{
				return true;
			}
			return false;
		}
	}

	internal CommandParameter CommandParameter
	{
		get
		{
			return m_parameter;
		}
		set
		{
			m_parameter = value;
		}
	}

	internal bool IsCanceled
	{
		get
		{
			return m_canceled;
		}
		set
		{
			if (m_canceled != value)
			{
				m_canceled = value;
				SharedContext.SetAbortPending();
			}
		}
	}

	internal bool HasTimedOut
	{
		get
		{
			return m_timedOut;
		}
		set
		{
			if (m_timedOut != value)
			{
				m_timedOut = value;
				SharedContext.SetAbortPending();
			}
		}
	}

	internal TimeStamp StartTime => m_startTime;

	internal int Id => m_id;

	internal Guid RequestSiteId => m_requestSiteId;

	internal bool HasOpenItemPermission
	{
		get
		{
			return m_hasOpenItemPermission;
		}
		set
		{
			m_hasOpenItemPermission = value;
		}
	}

	internal ExcelServiceBase ExcelServiceBase => m_excelServiceBase;

	internal Request(Session session, WebMethodBehaviorAttribute webMethodBehavior, Guid requestSiteId)
	{
		Constructed = false;
		m_session = session;
		m_id = GetNextId();
		m_startTime.Stamp();
		m_performanceCounter = CreateRequestAutoCounter();
		m_webMethodBehavior = webMethodBehavior;
		m_requestSiteId = requestSiteId;
		Constructed = true;
	}

	internal static AutoCounter CreateRequestAutoCounter()
	{
		return new AutoCounter(PerfCounter.PerfCounterId.EsEcsAverageRequestTime, PerfCounter.PerfCounterId.EsEcsAverageRequestTimeBase, PerfCounter.PerfCounterId.EsEcsRequestsPerSecond, PerfCounter.PerfCounterId.EsEcsActiveRequests);
	}

	internal static string GetUserNameForTrace()
	{
		return UserPrincipal.CurrentIdentityNameForTrace;
	}

	internal int GetQueryTimeoutInSeconds()
	{
		ITrustedLocation trustedLocation = null;
		if (Session != null)
		{
			trustedLocation = Session.TrustedLocationSettings;
		}
		if (Session == null || trustedLocation == null)
		{
			ULS.SendTraceTag(78624u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Request.GetQueryTimeoutInSeconds: Request {0} does not have a session attached to it.", Id);
			return 30;
		}
		int maxRequestDuration = trustedLocation.MaxRequestDuration;
		if (maxRequestDuration == -1)
		{
			return int.MaxValue;
		}
		TimeSpan age = m_startTime.GetAge();
		TimeSpan timeSpan = TimeSpan.FromSeconds(maxRequestDuration);
		return Math.Max((int)(timeSpan - age).TotalSeconds, 0);
	}

	internal void SetExcelServiceBase(ExcelServiceBase excelServiceBase)
	{
		m_excelServiceBase = excelServiceBase;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (m_disposed)
			{
				return;
			}
			ULS.SendTraceTag(78626u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Request.Dispose: Called. ID={0}", m_id);
			if (disposing)
			{
				if (m_performanceCounter != null)
				{
					m_performanceCounter.Dispose();
					m_performanceCounter = null;
				}
				m_parameter = null;
				m_session = null;
			}
			m_disposed = true;
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private static int GetNextId()
	{
		return Interlocked.Increment(ref s_nextId);
	}
}
