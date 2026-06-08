using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query;

public static class TaskTimeout
{
	private static readonly Guid SearchTaskTimeoutKillSwitch = new Guid("CF7DA7A0-836E-46D0-A637-BB7AF8ADB625");

	public static TResult TimeoutAndRetry<TResult>(Func<TResult> function, int timeout, int numRetries) where TResult : class, IDisposable
	{
		TResult delayedResult = null;
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		try
		{
			SPServiceContext serviceContext = SPServiceContext.Current;
			for (int i = 0; i < numRetries; i++)
			{
				Task<TResult> task = Task<TResult>.Factory.StartNew(delegate
				{
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					//IL_001a: Expected O, but got Unknown
					if (serviceContext != (SPServiceContext)null)
					{
						SPServiceContextScope val3 = new SPServiceContextScope(serviceContext);
						try
						{
							return function();
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					return function();
				});
				try
				{
					if ((!SPKillSwitch.IsActivated(SearchTaskTimeoutKillSwitch, "10/12/2016", "SearchTaskTimeoutKillSwitch") && task.Wait(timeout, cancellationTokenSource.Token)) || task.Wait(timeout))
					{
						if (i > 0)
						{
							ULS.SendTraceTag(17106509u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Slow task finished after {0} retries with {1} ms timeout", i, timeout);
						}
						TResult result = task.Result;
						task.Dispose();
						TResult val = Interlocked.CompareExchange(ref delayedResult, result, null);
						if (val == null || SPKillSwitch.IsActivated(SearchTaskTimeoutKillSwitch, "10/12/2016", "SearchTaskTimeoutKillSwitch"))
						{
							return result;
						}
						result?.Dispose();
						return val;
					}
				}
				catch (OperationCanceledException)
				{
					ULS.SendTraceTag(20473554u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Task cancelled by a previously executing task");
				}
				task.ContinueWith(delegate(Task<TResult> delayedTask)
				{
					if (delayedTask.IsCompleted)
					{
						TResult result2 = delayedTask.Result;
						if (result2 != null)
						{
							if (!SPKillSwitch.IsActivated(SearchTaskTimeoutKillSwitch, "10/12/2016", "SearchTaskTimeoutKillSwitch") && Interlocked.CompareExchange(ref delayedResult, result2, null) == null)
							{
								try
								{
									cancellationTokenSource.Cancel();
								}
								catch (ObjectDisposedException)
								{
									result2.Dispose();
									ULS.SendTraceTag(20473555u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Task already timed out");
								}
							}
							else
							{
								result2.Dispose();
							}
						}
					}
					delayedTask.Dispose();
				});
				TResult val2 = Interlocked.CompareExchange(ref delayedResult, null, null);
				if (val2 != null)
				{
					return val2;
				}
			}
			throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, "TaskTimeout: Task execution timed out after {0} attempts at {1} ms", new object[2] { numRetries, timeout }));
		}
		finally
		{
			cancellationTokenSource.Dispose();
		}
	}

	public static SecureStoreCredentialCollection GetRestrictedCredentialsTimeout(this ISecureStoreProvider provider, string appName, int timeout, int retries)
	{
		try
		{
			return TaskTimeout.TimeoutAndRetry<SecureStoreCredentialCollection>((Func<SecureStoreCredentialCollection>)(() => provider.GetRestrictedCredentials(appName)), timeout, retries);
		}
		catch (AggregateException ex)
		{
			throw Extensions.PreserveStackTrace(ex.InnerException);
		}
	}

	public static SecureStoreCredentialCollection GetRestrictedCredentialsTimeout(this ISecureStoreProvider provider, string appName, int timeout)
	{
		try
		{
			return TaskTimeout.TimeoutAndRetry<SecureStoreCredentialCollection>((Func<SecureStoreCredentialCollection>)(() => provider.GetRestrictedCredentials(appName)), timeout / 3, 3);
		}
		catch (AggregateException ex)
		{
			throw Extensions.PreserveStackTrace(ex.InnerException);
		}
	}

	public static SecureStoreCredentialCollection GetCredentialsTimeout(this ISecureStoreProvider provider, string appName, int timeout, int retries)
	{
		try
		{
			return TaskTimeout.TimeoutAndRetry<SecureStoreCredentialCollection>((Func<SecureStoreCredentialCollection>)(() => provider.GetRestrictedCredentials(appName)), timeout, retries);
		}
		catch (AggregateException ex)
		{
			throw Extensions.PreserveStackTrace(ex.InnerException);
		}
	}

	public static SecureStoreCredentialCollection GetCredentialsTimeout(this ISecureStoreProvider provider, string appName, int timeout)
	{
		try
		{
			return TaskTimeout.TimeoutAndRetry<SecureStoreCredentialCollection>((Func<SecureStoreCredentialCollection>)(() => provider.GetRestrictedCredentials(appName)), timeout / 3, 3);
		}
		catch (AggregateException ex)
		{
			throw Extensions.PreserveStackTrace(ex.InnerException);
		}
	}
}
