using System;
using System.Threading;
using Cobalt.Base;

namespace Cobalt;

public static class ExceptionRetry
{
	private const int MaxTries = 5;

	private static readonly int[] SleepTimes = new int[5] { 10, 200, 400, 1000, 2000 };

	private static readonly Guid MaxRetries3KillSwitchId = new Guid("{499cb4a5-fac7-45b9-ac6e-39da2dbe3d13}");

	private static readonly Guid MaxRetries2KillSwitchId = new Guid("{aca9aec9-049f-4f93-8d91-d5d8ffd38827}");

	public static void RetryTransientExceptions(Action action, bool allowRetry = true, Action actionBeforeRetry = null)
	{
		int num = ((!allowRetry) ? 1 : 5);
		if (!KillSwitch.IsActive(MaxRetries3KillSwitchId, "5/10/2018", "SNAP_FileStore_MaxRetries3KillSwitchId"))
		{
			num = ((!allowRetry) ? 1 : Math.Min(3, 5));
		}
		else if (!KillSwitch.IsActive(MaxRetries2KillSwitchId, "5/10/2018", "SNAP_FileStore_MaxRetries2KillSwitchId"))
		{
			num = ((!allowRetry) ? 1 : Math.Min(2, 5));
		}
		int num2 = 0;
		checked
		{
			bool flag;
			do
			{
				flag = false;
				num2++;
				try
				{
					action();
				}
				catch (ErrorException ex)
				{
					if (num2 >= num || !ex.Error.ErrorValue.GetErrorInfo().HasFlag(ErrorInfo.Transient))
					{
						Log.WriteTag(19752915u, ComponentId.Cobalt, Log.Level.Info, "RetryTransientExceptions: Try #{0}. Exceeded retry threshold. Re-throwing. Exception: {1}", num2, ex);
						throw;
					}
					int num3 = SleepTimes[num2 - 1];
					Log.WriteTag(19752916u, ComponentId.Cobalt, Log.Level.Info, "RetryTransientExceptions: Try #{0}. Retrying after {1} msec. Exception: {1}", num2, num3, ex);
					flag = true;
					Thread.Sleep(num3);
					actionBeforeRetry?.Invoke();
				}
			}
			while (flag);
		}
	}

	public static T RetryTransientExceptions<T>(Func<T> action, bool allowRetry = true, Action actionBeforeRetry = null)
	{
		int num = ((!allowRetry) ? 1 : 5);
		if (!KillSwitch.IsActive(MaxRetries3KillSwitchId, "5/10/2018", "SNAP_FileStore_MaxRetries3KillSwitchId"))
		{
			num = ((!allowRetry) ? 1 : Math.Min(3, 5));
		}
		else if (!KillSwitch.IsActive(MaxRetries2KillSwitchId, "5/10/2018", "SNAP_FileStore_MaxRetries2KillSwitchId"))
		{
			num = ((!allowRetry) ? 1 : Math.Min(2, 5));
		}
		int num2 = 0;
		checked
		{
			while (true)
			{
				try
				{
					num2++;
					return action();
				}
				catch (ErrorException ex)
				{
					if (num2 >= num || !ex.Error.ErrorValue.GetErrorInfo().HasFlag(ErrorInfo.Transient))
					{
						Log.WriteTag(19752917u, ComponentId.Cobalt, Log.Level.Info, "RetryTransientExceptions: Try #{0}. Exceeded retry threshold. Re-throwing. Exception: {1}", num2, ex);
						throw;
					}
					int num3 = SleepTimes[num2 - 1];
					Log.WriteTag(19752918u, ComponentId.Cobalt, Log.Level.Info, "RetryTransientExceptions: Try #{0}. Retrying after {1} msec. Exception: {1}", num2, num3, ex);
					Thread.Sleep(num3);
					actionBeforeRetry?.Invoke();
				}
			}
		}
	}
}
