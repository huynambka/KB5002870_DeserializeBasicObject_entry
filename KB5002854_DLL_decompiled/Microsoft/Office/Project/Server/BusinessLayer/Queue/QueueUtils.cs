using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal static class QueueUtils
{
	public static bool IsSiteInactive(Guid siteId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		bool result = false;
		try
		{
			SPSite val = new SPSite(siteId, (SPUrlZone)0, SPUserToken.SystemAccount);
			try
			{
				if (!PsiServiceApplication.IsProjectInstanceDataInContentDatabase(val))
				{
					result = true;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException)
		{
			result = true;
		}
		return result;
	}

	public static bool IsSqlReadonlyOrConnectionError(SqlException sqlEx)
	{
		bool flag = sqlEx.IsCommunicationException() || sqlEx.IsReadOnlyException();
		if (!flag)
		{
			ULS.SendTraceTag(1406682u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "encountered sql exception that was not readonly or connection error, number = {0}, exception = {1}", sqlEx.Number, sqlEx);
		}
		return flag;
	}

	public static bool IsSqlReadonlyOrConnectionError(Exception ex)
	{
		if (ex is SqlException sqlEx)
		{
			return IsSqlReadonlyOrConnectionError(sqlEx);
		}
		if (ex is QueueSqlException ex2)
		{
			if (ex2.InnerException is SqlException sqlEx2)
			{
				return IsSqlReadonlyOrConnectionError(sqlEx2);
			}
			return false;
		}
		return false;
	}

	public static void RunActionWithIgnoreExceptionPredicate(Action action, Predicate<Exception> ignoreExceptionPredicate)
	{
		RunActionWithIgnoreExceptionPredicate(action, ignoreExceptionPredicate, out var _);
	}

	public static void RunActionWithIgnoreExceptionPredicate(Action action, Predicate<Exception> ignoreExceptionPredicate, out bool isIgnorableException)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (ignoreExceptionPredicate == null)
		{
			throw new ArgumentNullException("ignoreExceptionPredicate");
		}
		isIgnorableException = false;
		try
		{
			action();
		}
		catch (Exception ex)
		{
			if (ignoreExceptionPredicate(ex))
			{
				ULS.SendTraceTag(1090762u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "caught ignorable exception running action, ignoring, exception = {0}, stack trace = {1}", ex, new StackTrace());
				isIgnorableException = true;
				return;
			}
			ULS.SendTraceTag(2130246u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "rethrowing caught exception: {0}", ex);
			throw;
		}
	}

	public static void RetryActionWithIgnoreExceptionPredicate(Action action, Predicate<Exception> ignoreExceptionPredicate, Func<bool> blockWaitMethod, int maxAttempts, out bool isIgnorableException)
	{
		if (maxAttempts < 0)
		{
			throw new ArgumentException("max attempts cannot be less than zero", "maxAttempts");
		}
		if (blockWaitMethod == null)
		{
			throw new ArgumentNullException("blockWaitMethod");
		}
		isIgnorableException = false;
		int num = 0;
		do
		{
			RunActionWithIgnoreExceptionPredicate(action, ignoreExceptionPredicate, out isIgnorableException);
			num++;
			if (isIgnorableException && blockWaitMethod())
			{
				ULS.SendTraceTag(1090763u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "blockWaitMethod returned true, breaking out of loop");
				break;
			}
			if (maxAttempts > 0 && num >= maxAttempts)
			{
				ULS.SendTraceTag(1090764u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "max attempts = {0}, attempt count = {1}, breaking out of loop", maxAttempts, num);
				break;
			}
		}
		while (isIgnorableException);
	}

	public static void NotifyJobsAvailableToQueueService(IPlatformContext context, int groupCount)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (groupCount <= 0)
		{
			return;
		}
		RetryActionWithIgnoreExceptionPredicate(delegate
		{
			QueueSystem queueSystem = new QueueSystem(context);
			int processingServerCount = queueSystem.GetProcessingServerCount();
			if (processingServerCount >= 10)
			{
				context.Error.SendTraceTag(19953747u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "Not sending {0} job notification to queue for site {1} because {2} servers are already processing jobs (max: {3})", groupCount, context.Site.ID, processingServerCount, 10);
				return;
			}
			using QueueServiceProxy queueServiceProxy = queueSystem.GetQueueServiceProxy();
			queueServiceProxy.NotifyJobAvailable(context.Site.ID, groupCount);
			context.Error.SendTraceTag(1090765u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "successfully sent {0} job notifications to queue for site {1}", groupCount, context.Site.ID);
		}, delegate(Exception ex)
		{
			context.Error.SendTraceTag(2130247u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "failed to send job notification to queue for site {0}, exception {1}", context.Site.ID, ex);
			return ex is EndpointNotFoundException || ex is CommunicationException || ex is SoapException || ex is TargetInvocationException || ex is TimeoutException;
		}, () => false, 3, out var _);
	}

	public static void NotifySiteMoveToQueueService(Guid siteId)
	{
		ULS.SendTraceTag(17183313u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Sending site move notification to queue services for site {0}", siteId);
		ISet<Guid> onlineServerIds = GetOnlineServerIds();
		if (!onlineServerIds.Any())
		{
			return;
		}
		Parallel.ForEach(onlineServerIds, new ParallelOptions
		{
			MaxDegreeOfParallelism = onlineServerIds.Count
		}, delegate(Guid serverId)
		{
			using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(siteId, (SPUrlZone)0);
			ULS.SendTraceTag(17183314u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Sending site move notification to queue services for site {0} for server {1}", siteId, serverId);
			QueueSystem qs = new QueueSystem(context);
			RetryActionWithIgnoreExceptionPredicate(delegate
			{
				using QueueServiceProxy queueServiceProxy = qs.GetQueueServiceProxy(serverId);
				queueServiceProxy.NotifySiteMove(siteId);
			}, delegate(Exception ex)
			{
				ULS.SendTraceTag(17183315u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Monitorable, "Sending site move notification to queue services for site {0} for server {1} failed with exception {2}", siteId, serverId, ex);
				return ex is EndpointNotFoundException || ex is CommunicationException || ex is SoapException || ex is TargetInvocationException || ex is TimeoutException;
			}, () => false, 3, out var _);
		});
	}

	public static ISet<Guid> GetOnlineServerIds()
	{
		return (from server in ((IEnumerable<SPServer>)SPFarm.Local.Servers).Where(delegate(SPServer server)
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Invalid comparison between Unknown and I4
				ProjectQueueServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<ProjectQueueServiceInstance>();
				return (SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0;
			})
			select ((SPPersistedObject)server).Id).ToSet();
	}

	public static Guid GetDerivedCorrelationUid(Guid correlationUid)
	{
		byte[] array = correlationUid.ToByteArray();
		bool flag = (array[10] & 0x80) == 0;
		Guid guid = new Guid((array[3] << 24) | (array[2] << 16) | (array[1] << 8) | array[0], (short)((array[5] << 8) | array[4]), (short)((array[7] << 8) | array[6]), array[8], array[9], flag ? ((byte)(array[15] & 0x7F)) : ((byte)(array[15] | 0x80)), array[14], array[13], array[12], array[11], array[10]);
		if (correlationUid == guid)
		{
			ULS.SendTraceTag(17105613u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "Derived CorrelationUid yields the original correlation for guid = {0}. Is sequential is = {1}", correlationUid, flag ? 1 : 0);
		}
		else
		{
			ULS.SendTraceTag(17105614u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Successfully generated derived CorrelationUid = {0} from original correlation = {1}. Is sequential is = {2}", guid, correlationUid, flag ? 1 : 0);
		}
		return guid;
	}
}
