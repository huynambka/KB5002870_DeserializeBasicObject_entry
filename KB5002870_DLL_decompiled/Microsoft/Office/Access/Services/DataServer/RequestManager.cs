using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.BackgroundTasks;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class RequestManager
{
	private const int TotalOperationCount = 100;

	private const int CatastrophicErrorCount = 50;

	private bool m_assertedOnOrphans;

	private bool m_assertedOnTimeout;

	private Dictionary<int, Request> m_requests;

	private EcsReaderWriterLock m_readerWriterLock;

	private ExcelServerApp m_app;

	private FailureQualityAssurance m_failureAssurance;

	internal int Count => m_requests.Count;

	private static TimeSpan RequestTimeoutCleanupPollInterval => TimeSpan.FromMilliseconds(5000.0);

	private bool AssertedOnOrphans
	{
		get
		{
			return m_assertedOnOrphans;
		}
		set
		{
			m_assertedOnOrphans = value;
		}
	}

	private bool AssertedOnTimeout
	{
		get
		{
			return m_assertedOnTimeout;
		}
		set
		{
			m_assertedOnTimeout = value;
		}
	}

	internal RequestManager(ExcelServerApp app)
	{
		m_requests = new Dictionary<int, Request>();
		m_readerWriterLock = new EcsReaderWriterLock();
		m_app = app;
		PerfCounter.Set(PerfCounter.PerfCounterId.EsEcsActiveRequests, 0L);
		m_failureAssurance = new FailureQualityAssurance(50, 100, "RequestManager failed cleanup too many times.", "RequestManager");
	}

	internal void Add(Request request)
	{
		ExceptionHelper.VerifyArgumentNonNull(request, "request");
		m_readerWriterLock.AcquireWriterLock(540000);
		try
		{
			m_requests.Add(request.Id, request);
		}
		finally
		{
			m_readerWriterLock.ReleaseWriterLock();
		}
	}

	internal void Remove(Request request)
	{
		m_readerWriterLock.AcquireWriterLock(540000);
		try
		{
			m_requests.Remove(request.Id);
		}
		finally
		{
			m_readerWriterLock.ReleaseWriterLock();
		}
	}

	internal void Init()
	{
		m_app.BackgroundTaskManager.RegisterTask("RequestManager.RequestTimeoutCleanup", PerformRequestTimeouts);
		m_app.BackgroundTaskManager.RegisterTask("RequestManager.OrphanRequestCheck", PerformProblematicRequestChecks, TaskModel.Dedicated);
	}

	private static void DumpRequestInfo(IList<Request> requests, string desc)
	{
		if (requests.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(78627u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Dumping list of requests for {0}", desc);
		foreach (Request request in requests)
		{
			string text = ((request.CommandParameter == null) ? null : request.CommandParameter.WorkbookId);
			ULS.SendTraceTag(78656u, UlsInformation.CalculationServer, ULSTraceLevel.High, "Request ID: {0}, Start Time: {1}, Workbook ID:", request.Id, request.StartTime.ToString(), text);
		}
	}

	private TimeSpan PerformProblematicRequestChecks()
	{
		try
		{
			ULS.SendTraceTag(78657u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "RequestManager.PerformProblematicRequestChecks: Looking for orphaned requests.");
			List<Request> list = new List<Request>();
			List<Request> list2 = new List<Request>();
			using (AutoReaderWriterLock autoReaderWriterLock = new AutoReaderWriterLock(m_readerWriterLock))
			{
				autoReaderWriterLock.AcquireReaderLock(540000);
				foreach (KeyValuePair<int, Request> request in m_requests)
				{
					Request value = request.Value;
					if (value != null)
					{
						Session session = value.Session;
						ITrustedLocation trustedLocation = null;
						if (session != null)
						{
							trustedLocation = session.TrustedLocationSettings;
						}
						bool flag = value.IsDisposed || session == null || session.IsDisposed;
						bool flag2 = false;
						if (!flag && trustedLocation != null && trustedLocation.MaxRequestDuration != -1 && value.StartTime.HasExpired(trustedLocation.MaxRequestDuration * 2))
						{
							flag2 = true;
						}
						if (flag2)
						{
							list2.Add(value);
						}
						if (flag)
						{
							list.Add(value);
						}
					}
				}
				if (ULS.ShouldTrace(UlsInformation.CalculationServer, ULSTraceLevel.Medium))
				{
					DumpRequestInfo(list, "Positively Orphaned Requests");
					DumpRequestInfo(list2, "Requests which have been alive for too long");
				}
			}
			if (!AssertedOnOrphans && list.Count > 0)
			{
				HelperMethods.SendWatsonOnInvalidAssertionTag(0u, UlsInformation.CalculationServer, assertion: false, "Found some orphaned requests.");
				AssertedOnOrphans = true;
			}
			if (!AssertedOnTimeout && list2.Count > 0)
			{
				HelperMethods.SendWatsonOnInvalidAssertionTag(0u, UlsInformation.CalculationServer, assertion: false, "Found timed out requests that are still active.");
				AssertedOnTimeout = true;
			}
			ULS.SendTraceTag(78658u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "RequestManager.PerformProblematicRequestChecks: Finished looking for orphaned requests.");
		}
		catch (Exception ex)
		{
			if (ExceptionHelper.IsUnrecoverable(ex))
			{
				throw;
			}
			ULS.SendTraceTag(78659u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "RequestManager.PerformProblematicRequestChecks: An error occurred while trying to fidnd orphan requests. Error was: {0}.", ex);
		}
		return TimeSpan.FromSeconds(300.0);
	}

	private TimeSpan PerformRequestTimeouts()
	{
		m_readerWriterLock.AcquireReaderLock(540000);
		try
		{
			foreach (KeyValuePair<int, Request> request in m_requests)
			{
				Request value = request.Value;
				Session session = value.Session;
				ITrustedLocation trustedLocation = null;
				if (session != null)
				{
					trustedLocation = session.TrustedLocationSettings;
				}
				if (session == null || trustedLocation == null)
				{
					ULS.SendTraceTag(78661u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "RequestManager.PerformRequestTimeouts: Request {0} does not have a session attached to it and will be timed out.", value.Id);
				}
				else if (trustedLocation.MaxRequestDuration != -1 && value.StartTime.HasExpired(trustedLocation.MaxRequestDuration) && !value.HasTimedOut)
				{
					value.HasTimedOut = true;
					SQM.DpIncrementOne(SQMDP.DATAID_EXCELSERVER_SESSION_REQUESTSEXCEEDINGMAXDURATION);
					ULS.SendTraceTag(78662u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "RequestManager.PerformRequestTimeouts: Request corresponding to SessionId={0} is being marked for timeout.", session.SessionId);
				}
			}
			m_failureAssurance.Success();
		}
		catch (Exception e)
		{
			if (ExceptionHelper.IsUnrecoverable(e))
			{
				throw;
			}
			m_failureAssurance.Fail(e);
			throw;
		}
		finally
		{
			m_readerWriterLock.ReleaseReaderLock();
		}
		return RequestTimeoutCleanupPollInterval;
	}
}
