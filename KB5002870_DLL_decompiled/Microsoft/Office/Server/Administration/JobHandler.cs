using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Administration;

internal sealed class JobHandler
{
	private const int MAX_TRIES = 5;

	private const int INITIAL_BACKOFF = 60000;

	private const long MAX_TIME = 86400000L;

	private JobScheduler m_Parent;

	private ScheduledJob m_Job;

	private JobHandler(JobScheduler scheduler, ScheduledJob job)
	{
		m_Parent = scheduler;
		m_Job = job;
		ThreadPool.QueueUserWorkItem(Execute);
	}

	internal static void HandleJob(JobScheduler scheduler, ScheduledJob job)
	{
		new JobHandler(scheduler, job);
	}

	private void Execute(object state)
	{
		try
		{
			IntPtr intPtr = IntPtr.Zero;
			Microsoft.Office.Server.Security.SecurityContext securityContext = null;
			try
			{
				ULS.SendTraceTag(913336689u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Executing {{{0}}} job", m_Job.DisplayName);
				NTAccount nTAccount = new NTAccount(m_Parent.TargetApplication.UserName);
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
				if (securityIdentifier.IsWellKnown(WellKnownSidType.NetworkServiceSid) || securityIdentifier.IsWellKnown(WellKnownSidType.LocalServiceSid) || securityIdentifier.IsWellKnown(WellKnownSidType.LocalSystemSid))
				{
					ULS.SendTraceTag(909522554u, ULSCat.msoulscat_jobhandler_cs, ULSTraceLevel.Verbose, "Using self to execute the {{{0}}} job", m_Job.DisplayName);
				}
				else
				{
					intPtr = WindowsSecurity.GetUserTokenFromCredentials(m_Parent.TargetApplication.UserName, m_Parent.TargetApplication.Password);
					ULS.SendTraceTag(913336690u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Impersonating the srp admin identity {{{0}}} to execute the {{{1}}} job", m_Parent.TargetApplication.UserName, m_Job.DisplayName);
					securityContext = Microsoft.Office.Server.Security.SecurityContext.Impersonate(intPtr);
				}
				int num = 0;
				int num2 = 60000;
				long num3 = 0L;
				double num4 = 60000.0;
				bool flag = false;
				bool flag2 = false;
				do
				{
					try
					{
						num = checked(num + 1);
						ULS.SendTraceTag(913336691u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Executing {{{0}}} job - Try {{{1}}}", m_Job.DisplayName, num);
						UpdatePerfmonData();
						m_Job.Execute();
						flag = true;
						flag2 = false;
						ULS.SendTraceTag(913336692u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "{{{0}}} job executed successfully on try {{{1}}}", m_Job.DisplayName, num);
					}
					catch (Exception ex)
					{
						DateTime dateTime = DateTime.MaxValue;
						if (m_Job.Schedule != null && !(m_Job.Schedule is SPOneTimeSchedule))
						{
							dateTime = m_Job.NextOccurrenceFromNow;
						}
						num4 = dateTime.Subtract(DateTime.UtcNow).TotalSeconds;
						flag2 = num < 5 && num3 <= 86400000 && (double)(num2 / 1000) < num4;
						if (flag2)
						{
							ULS.SendTraceTag(909522785u, ULSCat.msoulscat_jobhandler_cs, ULSTraceLevel.Verbose, "{{{0}}} job failed on try {{{1}}}. Will try again in {{{2}}} seconds. Exception: {3}", m_Job.DisplayName, num, num2 / 1000, ex.ToString());
							ULSEvent.eventOSrvJobHandlerFailedWillRetry_sdss.Send(m_Job.DisplayName, num2 / 1000, ex.Message, ex.ToString());
							Thread.Sleep(num2);
							checked
							{
								num3 += num2;
								num2 *= 2;
							}
						}
						else
						{
							ULS.SendTraceTag(913336693u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "{{{0}}} job failed on try {{{1}}}. Exception: {2}", m_Job.DisplayName, num, ex.ToString());
						}
					}
				}
				while (flag2);
				if (!flag)
				{
					ULS.SendTraceTag(913336694u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "{{{0}}} job failed after {{{1}}} tries and {{{2}}} second(s). Will not try again", m_Job.DisplayName, num, num3 / 1000);
					checked
					{
						ULSEvent.eventOSrvJobHandlerFailedWontRetry_sdd.Send(m_Job.DisplayName, num, (int)unchecked(num3 / 1000));
					}
				}
			}
			catch (Exception ex2)
			{
				ULSEvent.eventOSrvSharedResourceProviderTimerServiceJobFailed_sss.Send(m_Job.DisplayName, ex2.Message, ex2.ToString());
			}
			finally
			{
				securityContext?.Dispose();
				if (IntPtr.Zero != intPtr && !NativeMethods.CloseHandle(intPtr))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(913336696u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "CloseHandle() failed with error code: {{{0}}}", lastWin32Error);
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(913336697u, ULSCat.msoulscat_OSRV_SharedServices, ex3);
		}
	}

	private void UpdatePerfmonData()
	{
		try
		{
			ULS.PerfmonInstanceEvent(m_Parent.TargetApplication.PerfmonInstanceHandle, PCID.SspJobExecuteRate);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913336698u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Could not record SspJobExecuteRate perf counter. {0}", ex.ToString());
		}
	}
}
