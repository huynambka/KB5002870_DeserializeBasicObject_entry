using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal static class ObjectCompilationEngine
{
	private const string CompilationPropertyKey = "compilation";

	private const int SleepTimeBeforeRetry = 1000;

	internal static readonly TimeSpan AllowedIdleTime = new TimeSpan(0, 5, 0);

	private static CompilationQueue s_compilationJobs = new CompilationQueue();

	private static int s_dequeueThreadCreated;

	public static void CompileObjects(SPWeb web)
	{
		CompileObjects(web, elevatePrivilege: false);
	}

	public static void CompileObjectsInThread(SPWeb web)
	{
		CompileObjectsInThread(web, forceRecompile: false);
	}

	public static void CompileObjectsInThread(SPWeb web, bool forceRecompile)
	{
		if (web == null)
		{
			throw new AccessArgumentException(new ArgumentException("web"));
		}
		ULS.SendTraceTag(5275667u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.CompileObjectsInThread: Compiling objects in web '{0}'. Force Compilation = '{1}'", web.Url, forceRecompile);
		if (HasDesignPermission(web))
		{
			CompilationJob compilationJob = new CompilationJob(new Uri(web.Url), web.CurrentUser, ULS.CorrelationGet());
			compilationJob.ForceRecompile = forceRecompile;
			if (compilationJob.TryGetLock(web))
			{
				compilationJob.Start(null);
				return;
			}
			ULS.SendTraceTag(1718563639u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ObjectCompilationEngine.CompileObjectsInThread: Failed to get lock for compilation job. Job url = '{0}'. Current User = '{1}'.", web.Url, StringUtilities.ToScrubUserName(((SPPrincipal)web.CurrentUser).Name));
			return;
		}
		throw new CompilationException(AccessServerMessageId.NotMemberOfRole);
	}

	internal static AccessServerObjectStatus ParseCompilationProperty(SPWeb web)
	{
		if (((StringDictionary)(object)web.Properties).ContainsKey("compilation"))
		{
			try
			{
				return (AccessServerObjectStatus)Enum.Parse(typeof(AccessServerObjectStatus), ((StringDictionary)(object)web.Properties)["compilation"]);
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1718775862u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "ObjectCompilationEngine.ParseCompilationProperty: Failed to parse the compilation web property. Property: '{0}'.", ((StringDictionary)(object)web.Properties)["compilation"]);
			}
		}
		ULS.SendTraceTag(1718775863u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ObjectCompilationEngine.ParseCompilationProperty: Compilation web property missing; assuming site is compiled.");
		return AccessServerObjectStatus.Compiled;
	}

	internal static void UpdateCompilationProperty(SPWeb web, AccessServerObjectStatus status)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		try
		{
			web.AllProperties["compilation"] = status.ToString();
			web.AllowUnsafeUpdates = true;
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				web.Update();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static bool HasIncompatibleCompileVersion(SPWeb web)
	{
		if (!VersioningUtilities.HasSupportedCompileVersion(web))
		{
			ULS.SendTraceTag(1731355235u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.EnsureCompileVersion: Detected incompatible server compile version. Site: '{0}'.", web.Url);
			if (web.CurrentUser.UserToken != null)
			{
				CompileObjects(web, elevatePrivilege: true);
			}
			else
			{
				ULS.SendTraceTag(1731355236u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ObjectCompilationEngine.EnsureCompileVersion: Anonymous user access after server upgrade. Compilation job is not triggered.");
			}
			return true;
		}
		return false;
	}

	internal static void ThrowForCompilation(SPWeb web)
	{
		switch (ParseCompilationProperty(web))
		{
		case AccessServerObjectStatus.Compiling:
			throw new CompilationException(AccessServerMessageId.CompilationInProgress);
		case AccessServerObjectStatus.CompileFailed:
			throw new CompilationException(AccessServerMessageId.CompilationFailed);
		case AccessServerObjectStatus.Compiled:
			break;
		}
	}

	private static void CompileObjects(SPWeb web, bool elevatePrivilege)
	{
		if (web == null)
		{
			throw new AccessArgumentException(new ArgumentException("web"));
		}
		if (elevatePrivilege || HasDesignPermission(web))
		{
			CompilationJob compilationJob = new CompilationJob(new Uri(web.Url), web.CurrentUser, ULS.CorrelationGet(), elevatePrivilege);
			if (compilationJob.TryGetLock(web))
			{
				s_compilationJobs.Enqueue(compilationJob);
				ULS.SendTraceTag(1701276213u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.CompileObjects: Add a new CompilationJob to the queue. Job url = '{0}'. Current User = '{1}'. Queue size = {2}.", web.Url, StringUtilities.ToScrubUserName(((SPPrincipal)web.CurrentUser).Name), s_compilationJobs.Count);
				EnsureDequeueingThreadRunning();
			}
			else
			{
				ULS.SendTraceTag(5275668u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ObjectCompilationEngine.CompileObjects: Failed to acquire a lock for the web. Compilation job not queued. Web url = '{0}'. Current User = '{1}'.", web.Url, StringUtilities.ToScrubUserName(((SPPrincipal)web.CurrentUser).Name));
			}
			return;
		}
		throw new CompilationException(AccessServerMessageId.NotMemberOfRole);
	}

	private static void EnsureDequeueingThreadRunning()
	{
		if (Interlocked.CompareExchange(ref s_dequeueThreadCreated, 1, 0) == 0)
		{
			ULS.SendTraceTag(1701276215u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.EnsureDequeueingThreadRunning: Starting dequeueing thread.");
			AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);
			ThreadPool.QueueUserWorkItem(DequeueCallBack, autoResetEvent);
			autoResetEvent.WaitOne();
			ULS.SendTraceTag(1701276216u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.EnsureDequeueingThreadRunning: Dequeueing thread successfully started.");
		}
	}

	private static void DequeueCallBack(object autoEvent)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		try
		{
			ULS.SendTraceTag(1701276217u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.DequeueCallBack: Start processing compilation job queue.");
			((AutoResetEvent)autoEvent).Set();
			while (true)
			{
				CompilationJob compilationJob = null;
				try
				{
					compilationJob = s_compilationJobs.Dequeue();
					ULS.SendTraceTag(1701276464u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ObjectCompilationEngine.DequeueCallBack: Dequeued job. Site: '{0}'. User: '{1}'.", compilationJob.Uri.AbsoluteUri, compilationJob.UserName);
					SPSite val = new SPSite(compilationJob.Uri.AbsoluteUri, compilationJob.UserToken);
					try
					{
						SPWeb val2 = val.OpenWeb();
						try
						{
							if (compilationJob.TryGetLock(val2))
							{
								ULS.SendTraceTag(1701276466u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ObjectCompilationEngine.DequeueCallBack: Starting compilation job for site '{0}' for user '{1}'.", val2.Url, StringUtilities.ToScrubUserName(((SPPrincipal)val2.CurrentUser).Name));
								SPThreadPool.QueueUserWorkItemWithUserToken((WaitCallback)compilationJob.Start, (object)null, compilationJob.UserToken);
								continue;
							}
							if (s_compilationJobs.Count == 0)
							{
								Thread.Sleep(1000);
							}
							ULS.SendTraceTag(1701276467u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.DequeueCallBack: Add compilation job for site '{0}' for user '{1}' back to job queue.", val2.Url, StringUtilities.ToScrubUserName(((SPPrincipal)val2.CurrentUser).Name));
							s_compilationJobs.Enqueue(compilationJob);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					string text = string.Empty;
					if (compilationJob != null)
					{
						text = string.Format(CultureInfo.InvariantCulture, " Job site: '{0}', user: '{1}'.", new object[2]
						{
							compilationJob.Uri.AbsoluteUri,
							compilationJob.UserName
						});
					}
					if (CompilationJob.ShouldCancelCompilation(ex))
					{
						ULS.SendTraceTag(1701276468u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.DequeueCallBack: Cannot start job.{0} Exception: {1}", text, ex);
					}
					else
					{
						ULS.SendExceptionTag(1701276470u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "ObjectCompilationEngine.DequeueCallBack: Failed due to exception.{0}", text);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			if (ex2 is ThreadAbortException)
			{
				ULS.SendTraceTag(1701276472u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ObjectCompilationEngine.DequeueCallBack: Caught ThreadAbortException. Thread abort. Number of job left in the queue: {0}.", s_compilationJobs.Count);
			}
			else
			{
				ULS.SendExceptionTag(1701276473u, ULSCat.msoulscat_ACCSRV14_Publish, ex2, "ObjectCompilationEngine.DequeueCallBack: Thread abort. Number of job left in the queue: {0}.", s_compilationJobs.Count);
			}
		}
		finally
		{
			Interlocked.Exchange(ref s_dequeueThreadCreated, 0);
		}
	}

	private static bool HasDesignPermission(SPWeb web)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I8
		return (long)(((SPSecurableObject)web).EffectiveBasePermissions & 0x800) != 0;
	}
}
