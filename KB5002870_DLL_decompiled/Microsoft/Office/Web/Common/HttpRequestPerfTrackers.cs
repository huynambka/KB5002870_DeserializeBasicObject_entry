using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class HttpRequestPerfTrackers
{
	public PerfCounterId Timer { get; private set; }

	public PerfCounterId TimerBase { get; private set; }

	public PerfCounterId InitiationCounter { get; private set; }

	public PerfCounterId FailureCounter { get; private set; }

	public BaseDocument BaseDoc { get; private set; }

	public bool EnableRequestLogging { get; private set; }

	public string UserSessionId { get; private set; }

	public string SessionIdForHostRequestLogging
	{
		get
		{
			if (BaseDoc == null && EnableRequestLogging)
			{
				return UserSessionId;
			}
			if (BaseDoc != null && BaseDoc.IsHostRequestLoggingActivated)
			{
				return BaseDoc.SessionId;
			}
			return null;
		}
	}

	public HttpRequestPerfTrackers(PerfCounterId timer, PerfCounterId timerBase, PerfCounterId initiation, PerfCounterId failure)
	{
		Timer = timer;
		TimerBase = timerBase;
		InitiationCounter = initiation;
		FailureCounter = failure;
	}

	public HttpRequestPerfTrackers(PerfCounterId timer, PerfCounterId timerBase, PerfCounterId initiation, PerfCounterId failure, BaseDocument baseDoc)
		: this(timer, timerBase, initiation, failure)
	{
		BaseDoc = baseDoc;
	}

	public HttpRequestPerfTrackers(PerfCounterId timer, PerfCounterId timerBase, PerfCounterId initiation, PerfCounterId failure, bool enableRequestLogging, string userSessionId)
		: this(timer, timerBase, initiation, failure)
	{
		EnableRequestLogging = enableRequestLogging;
		UserSessionId = userSessionId;
	}
}
