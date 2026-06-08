using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class MsodsThrottlingManager : IThrottlingManager
{
	internal class GlobalContext
	{
		private DateTime until;

		private int tenants;

		internal DateTime Until => until;

		internal GlobalContext()
		{
			until = Initial;
			tenants = 0;
		}

		internal bool RecordFailure(DateTime until)
		{
			tenants++;
			if (tenants > 5)
			{
				if (until > this.until)
				{
					this.until = until;
				}
				return true;
			}
			return false;
		}

		internal void RecordSuccessful(DateTime now)
		{
			tenants = 0;
			if (now < until)
			{
				until = now;
			}
		}
	}

	internal class LocalContext
	{
		private GlobalContext globalContext;

		private bool throttled;

		private DateTime until;

		internal DateTime Until
		{
			get
			{
				DateTime dateTime = globalContext.Until;
				if (until > dateTime)
				{
					return until;
				}
				return dateTime;
			}
		}

		internal LocalContext(string service, string contextKey)
		{
			globalContext = GetGlobalContext(service, contextKey);
			throttled = false;
			until = Initial;
		}

		internal DateTime RecordFailure(string retryAfter, DateTime now)
		{
			DateTime result = GetUntil(now, retryAfter);
			if (!throttled)
			{
				throttled = true;
				globalContext.RecordFailure(result);
			}
			until = result;
			return result;
		}

		internal void RecordSuccessful(DateTime now)
		{
			if (until > now)
			{
				until = now;
			}
			throttled = false;
			globalContext.RecordSuccessful(now);
		}

		internal void ClearLocalThrottling()
		{
			throttled = false;
		}
	}

	private class ThrottlingManagerLock
	{
	}

	private const int MaxRetryAfterSeconds = 900;

	private const int DefaultRetryAfterSeconds = 60;

	private const int PermanentErrorTimeLimit = 60;

	private const int MaxThrottledTenants = 5;

	private static readonly DateTime Initial = DateTime.UtcNow;

	private static readonly ThrottlingManagerLock GlobalThrottlingManagerLock = new ThrottlingManagerLock();

	private static readonly IDictionary<string, GlobalContext> GlobalContexts = new Dictionary<string, GlobalContext>();

	private readonly LocalContext throttled;

	private readonly LocalContext unavailable;

	private readonly string serviceName;

	public MsodsThrottlingManager(string serviceName)
	{
		this.serviceName = serviceName;
		throttled = new LocalContext(serviceName, "throttled");
		unavailable = new LocalContext(serviceName, "unavailable");
	}

	public void CheckThrottle()
	{
		CheckThrottle(DateTime.UtcNow);
	}

	public void RecordThrottle(string retryAfter)
	{
		RecordThrottle(retryAfter, DateTime.UtcNow);
	}

	public void RecordUnavailable(string retryAfter)
	{
		RecordUnavailable(retryAfter, DateTime.UtcNow);
	}

	public void RecordSuccessful()
	{
		RecordSuccessful(DateTime.UtcNow);
	}

	internal static GlobalContext GetGlobalContext(string service, string contextKey)
	{
		lock (GlobalThrottlingManagerLock)
		{
			string key = service + "-" + contextKey;
			if (!GlobalContexts.TryGetValue(key, out var value))
			{
				value = new GlobalContext();
				GlobalContexts[key] = value;
			}
			return value;
		}
	}

	internal static DateTime GetUntil(DateTime now, string retryAfter)
	{
		if (retryAfter == null)
		{
			return now.AddSeconds(60.0);
		}
		if (!int.TryParse(retryAfter, out var result))
		{
			ULS.SendTraceTag(35780116u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Invalid format of Retry-After header in graph API response (expected integer number of seconds)");
			result = 60;
		}
		if (result > 900)
		{
			ULS.SendTraceTag(35780117u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Invalid value for Retry-After header in graph API response (exceeds maximum number of seconds)");
			result = 900;
		}
		return now.AddSeconds(result);
	}

	internal void ThrowFailure(DateTime now, DateTime until, string message)
	{
		int num = (int)(until - now).TotalSeconds;
		bool flag = num > 60;
		message = string.Format("{0} service {1} until {2:o} (processing error: {3})", serviceName, message, until, flag ? "permanent" : "transient");
		ULS.SendTraceTag(35780118u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, message);
		if (flag)
		{
			throw new DirectoryUnavailableException(message);
		}
		throw new DirectoryTemporarilyUnavailableException(message);
	}

	internal void CheckThrottle(DateTime now)
	{
		string text = null;
		DateTime dateTime = now;
		lock (GlobalThrottlingManagerLock)
		{
			DateTime until = throttled.Until;
			if (until > dateTime)
			{
				dateTime = until;
				text = "throttled";
			}
			else
			{
				throttled.ClearLocalThrottling();
			}
			until = unavailable.Until;
			if (until > dateTime)
			{
				dateTime = until;
				text = "unavailable";
			}
			else
			{
				unavailable.ClearLocalThrottling();
			}
		}
		if (text != null)
		{
			ThrowFailure(now, dateTime, text);
		}
	}

	internal void RecordThrottle(string retryAfter, DateTime now)
	{
		DateTime until;
		lock (GlobalThrottlingManagerLock)
		{
			until = throttled.RecordFailure(retryAfter, now);
		}
		ThrowFailure(now, until, "throttled");
	}

	internal void RecordUnavailable(string retryAfter, DateTime now)
	{
		DateTime until;
		lock (GlobalThrottlingManagerLock)
		{
			until = unavailable.RecordFailure(retryAfter, now);
		}
		ThrowFailure(now, until, "unavailable");
	}

	internal void RecordSuccessful(DateTime now)
	{
		lock (GlobalThrottlingManagerLock)
		{
			throttled.RecordSuccessful(now);
			unavailable.RecordSuccessful(now);
		}
	}
}
