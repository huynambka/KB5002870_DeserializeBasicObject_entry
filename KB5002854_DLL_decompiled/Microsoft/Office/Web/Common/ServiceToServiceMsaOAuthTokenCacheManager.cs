using System;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.Async;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

internal class ServiceToServiceMsaOAuthTokenCacheManager
{
	private readonly int _successRefreshInterval;

	private readonly int _failureRefreshInterval;

	private readonly int _minSuccessRefreshInterval;

	private readonly IServiceToServiceMsaOAuthRequestFactory _requestFactory;

	private Task _firstTask;

	protected volatile S2SAuthToken CurrentToken;

	private object _getTokenLock = new object();

	private const int DefaultMinSuccessIntervalSeconds = 600;

	public ServiceToServiceMsaOAuthTokenCacheManager(IServiceToServiceMsaOAuthRequestFactory requestFactory, int successRefreshInterval, int failureRefreshInterval, int minSuccessRefreshInterval = 600)
	{
		if (minSuccessRefreshInterval <= 0)
		{
			throw new ArgumentOutOfRangeException("minSuccessRefreshInterval", "can not be less than min");
		}
		if (successRefreshInterval <= 0)
		{
			throw new ArgumentOutOfRangeException("successRefreshInterval", "Should be more than 0");
		}
		if (failureRefreshInterval <= 0)
		{
			throw new ArgumentOutOfRangeException("failureRefreshInterval", "Should be more than 0");
		}
		_successRefreshInterval = successRefreshInterval;
		_minSuccessRefreshInterval = minSuccessRefreshInterval;
		_failureRefreshInterval = failureRefreshInterval;
		_requestFactory = requestFactory;
	}

	internal async Task<S2SAuthToken> GetCurrentToken()
	{
		if (!HasTokenExpired(CurrentToken))
		{
			return CurrentToken;
		}
		lock (_getTokenLock)
		{
			if (_firstTask == null)
			{
				TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
				_firstTask = tcs.Task;
				AsyncCorrelationHelper.RunInBackground(delegate
				{
					SendRequestToGetNewTokenAndScheduleNextRefresh(tcs);
				});
			}
		}
		await _firstTask;
		bool flag = HasTokenExpired(CurrentToken);
		if (flag)
		{
			Log.TraceTag(8241763u, (LogCategory)840, Log.Level.Error, "There was no valid token in the cache");
		}
		return CurrentToken = (flag ? null : CurrentToken);
	}

	internal static bool HasTokenExpired(S2SAuthToken token)
	{
		if (token == null)
		{
			return true;
		}
		return token.ExpiryTime.CompareTo(DateTime.UtcNow) < 1;
	}

	protected virtual async void SendRequestToGetNewTokenAndScheduleNextRefresh(TaskCompletionSource<object> firstTask)
	{
		while (true)
		{
			await Task.Delay(new TimeSpan(0, 0, await SendRequest(firstTask)));
		}
	}

	internal async Task<int> SendRequest(TaskCompletionSource<object> firstTask)
	{
		S2SAuthToken s2SAuthToken;
		try
		{
			s2SAuthToken = await _requestFactory.Create().ExecuteRequest();
		}
		catch (Exception ex)
		{
			s2SAuthToken = null;
			ExceptionReporting.ReportExceptionTag(8241792u, (LogCategory)840, ex, "failed to create or execute the request");
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		if (s2SAuthToken != null)
		{
			CurrentToken = s2SAuthToken;
		}
		else
		{
			Log.TraceTag(8241793u, (LogCategory)840, Log.Level.Info, "OAuth token request failed");
		}
		firstTask.TrySetResult(null);
		return (s2SAuthToken == null) ? _failureRefreshInterval : Math.Max(Math.Min(_successRefreshInterval, checked((int)CurrentToken.ExpiresIn.TotalSeconds)), _minSuccessRefreshInterval);
	}
}
